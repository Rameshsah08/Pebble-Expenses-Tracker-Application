// ============================================================================
// AiAssistantService.cs
// Service: the "Ask AI" chatbot. Talks to Ollama — a large language model (LLM)
// running locally on the user's own computer — through its HTTP API:
//   GET  /api/tags  → list the installed models
//   POST /api/chat  → send the conversation, receive the reply word by word
// Each question includes a short summary of the user's money data so the AI
// can answer questions like "How much have I spent on groceries?".
// Settings (server address and model) are saved with Preferences.
// ============================================================================

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using expenses_tracker.Models;

namespace expenses_tracker.Services;

public class AiAssistantService
{
    private const string UrlKey = "ask_ai_server_url";
    private const string ModelKey = "ask_ai_model";
    private const int HistoryLimit = 20;   // messages sent back to the model as memory

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromMinutes(10) };
    private readonly ExpenseStore _store;
    private readonly AuthService _auth;
    private CancellationTokenSource? _cts;

    public event Action? Changed;

    // Receives the store and auth services from MAUI, loads settings and clears the chat on logout.
    public AiAssistantService(ExpenseStore store, AuthService auth)
    {
        _store = store;
        _auth = auth;

        try
        {
            ServerUrl = Preferences.Default.Get(UrlKey, DefaultUrl);
            Model = Preferences.Default.Get(ModelKey, "");
        }
        catch
        {
            ServerUrl = DefaultUrl;
            Model = "";
        }

        // Privacy: forget the conversation when the user logs out.
        _auth.Changed += () =>
        {
            if (!_auth.IsLoggedIn) Clear();
        };
    }

    // ================= State shown in the panel =================

    // The conversation shown in the panel.
    public List<ChatMessage> Messages { get; } = new();
    // True while the AI is writing an answer.
    public bool IsBusy { get; private set; }
    // Last error to show to the user (null when none).
    public string? Error { get; private set; }
    // Address of the Ollama server.
    public string ServerUrl { get; private set; }
    // Name of the model used for answers.
    public string Model { get; private set; }
    // Models installed in Ollama (filled by RefreshModelsAsync).
    public List<string> AvailableModels { get; private set; } = new();

    /// <summary>
    /// Where Ollama is by default. The Android emulator reaches the Mac through
    /// the special address 10.0.2.2; everything else uses localhost.
    /// </summary>
    public static string DefaultUrl
    {
        get
        {
            try
            {
                if (DeviceInfo.Current.Platform == DevicePlatform.Android &&
                    DeviceInfo.Current.DeviceType == DeviceType.Virtual)
                    return "http://10.0.2.2:11434";
            }
            catch { }
            return "http://localhost:11434";
        }
    }

    // Server address without a trailing slash.
    private string BaseUrl => ServerUrl.TrimEnd('/');

    // ================= Settings =================

    // Saves the server address and model, and remembers them with Preferences.
    public void SaveSettings(string serverUrl, string model)
    {
        ServerUrl = string.IsNullOrWhiteSpace(serverUrl) ? DefaultUrl : serverUrl.Trim();
        Model = (model ?? "").Trim();
        try
        {
            Preferences.Default.Set(UrlKey, ServerUrl);
            Preferences.Default.Set(ModelKey, Model);
        }
        catch { }
        Changed?.Invoke();
    }

    /// <summary>Asks Ollama which models are installed. Returns an error message, or null when OK.</summary>
    public async Task<string?> RefreshModelsAsync(string? serverUrl = null)
    {
        var url = (serverUrl ?? ServerUrl).Trim().TrimEnd('/');
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            var json = await _http.GetStringAsync($"{url}/api/tags", timeout.Token);
            using var doc = JsonDocument.Parse(json);

            AvailableModels = doc.RootElement.GetProperty("models").EnumerateArray()
                .Select(m => m.GetProperty("name").GetString() ?? "")
                .Where(n => n.Length > 0)
                .ToList();

            if (AvailableModels.Count == 0)
                return "Ollama is running but has no models. In Terminal run: ollama pull llama3.2";

            if (!AvailableModels.Contains(Model))
                Model = AvailableModels[0];

            Changed?.Invoke();
            return null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ConnectionHelp(url);
        }
        catch (Exception ex)
        {
            return $"Unexpected reply from Ollama: {ex.Message}";
        }
    }

    // ================= Chat =================

    /// <summary>Sends a question and streams the AI's answer into the conversation.</summary>
    public async Task SendAsync(string text)
    {
        text = (text ?? "").Trim();
        if (text.Length == 0 || IsBusy) return;

        Error = null;
        Messages.Add(new ChatMessage(ChatMessage.User, text));
        var reply = new ChatMessage(ChatMessage.Assistant, "");
        Messages.Add(reply);
        IsBusy = true;
        Changed?.Invoke();

        _cts = new CancellationTokenSource();
        try
        {
            // Pick a model automatically the first time.
            if (string.IsNullOrEmpty(Model))
            {
                var modelError = await RefreshModelsAsync();
                if (modelError is not null) throw new InvalidOperationException(modelError);
            }

            var payload = new
            {
                model = Model,
                stream = true,
                messages = BuildMessages(reply),
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/api/chat")
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"),
            };
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, _cts.Token);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException(ReadOllamaError(body, response.StatusCode));
            }

            // Ollama streams one JSON object per line, each holding the next piece of text.
            using var stream = await response.Content.ReadAsStreamAsync(_cts.Token);
            using var reader = new StreamReader(stream);
            while (await reader.ReadLineAsync(_cts.Token) is string line)
            {
                if (line.Length == 0) continue;
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;

                if (root.TryGetProperty("error", out var err))
                    throw new InvalidOperationException(err.GetString());

                if (root.TryGetProperty("message", out var msg) && msg.TryGetProperty("content", out var piece))
                {
                    reply.Content += piece.GetString();
                    Changed?.Invoke();
                }

                if (root.TryGetProperty("done", out var done) && done.GetBoolean())
                    break;
            }
        }
        catch (OperationCanceledException) when (_cts?.IsCancellationRequested == true)
        {
            reply.Content += reply.Content.Length == 0 ? "(stopped)" : " …(stopped)";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Error = ConnectionHelp(BaseUrl);
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }
        finally
        {
            if (reply.Content.Length == 0) Messages.Remove(reply);
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
            Changed?.Invoke();
        }
    }

    /// <summary>Stops the answer that is being written.</summary>
    public void Stop() => _cts?.Cancel();

    /// <summary>Starts a new, empty conversation.</summary>
    public void Clear()
    {
        _cts?.Cancel();
        Messages.Clear();
        Error = null;
        Changed?.Invoke();
    }

    // ================= Prompt building =================

    /// <summary>System instructions + app data + the recent conversation (without the empty reply).</summary>
    private List<object> BuildMessages(ChatMessage pendingReply)
    {
        var list = new List<object> { new { role = "system", content = BuildSystemPrompt() } };
        foreach (var m in Messages.Where(m => m != pendingReply).TakeLast(HistoryLimit))
            list.Add(new { role = m.Role, content = m.Content });
        return list;
    }

    /// <summary>Tells the model who it is, how the app works, and a summary of the user's data.</summary>
    private string BuildSystemPrompt()
    {
        var gb = Formatter.Gb;
        var s = _store;
        var sb = new StringBuilder();

        sb.AppendLine("You are \"Ask AI\", the friendly assistant inside Pebble, a personal living-expenses app.");
        sb.AppendLine("Help the user understand their spending and budget, give practical everyday money-saving tips,");
        sb.AppendLine("and explain how to use the app. Keep answers short: a few sentences or bullet points. Use £.");
        sb.AppendLine("Only use the data below for facts about the user. If something isn't in the data, say so.");
        sb.AppendLine("Don't give regulated financial advice (investments, loans, tax). Banking in Pebble is simulated.");
        sb.AppendLine();
        sb.AppendLine("HOW THE APP WORKS:");
        sb.AppendLine("- Home: summary cards (spent, budget with an edit pencil, card balance), 6-month chart, top categories.");
        sb.AppendLine("- Set budget: Home → Set budget, or Wallet → Edit budget. A budget is set per month.");
        sb.AppendLine("- Wallet: virtual Pebble card, Add money from the linked bank, To bank, Freeze/Unfreeze, card activity.");
        sb.AppendLine("- Tap to pay: purple button in the middle of the bottom bar. Enter shop + amount, tap. Approved payments become expenses.");
        sb.AppendLine("- Expenses: search, filter by month/category, delete with the ⋯ menu (card payments are refunded).");
        sb.AppendLine("- Add expense: Home → Add manually, or Expenses → Add expense. Every expense is taken from the Pebble card balance.");
        sb.AppendLine("- Reports: spending by category, budget ring, comparison with last month.");
        sb.AppendLine("- Scan receipt: Home → Scan a receipt. Forgot password: log out, then 'Forgot username or password?'.");
        sb.AppendLine();
        sb.AppendLine($"USER DATA (now: {AppClock.Now.ToString("dddd d MMMM yyyy, HH:mm", gb)}):");
        sb.AppendLine($"- First name: {_auth.FirstName}");
        sb.AppendLine($"- Month: {s.MonthName} ({s.DaysLeft} days left including today)");
        sb.AppendLine($"- Budget: {(s.Budget is decimal b ? Formatter.Money(b) : "not set")}");
        sb.AppendLine($"- Spent this month: {Formatter.Money(s.MonthSpent)} in {s.TransactionCount} transactions");
        if (s.HasBudget)
        {
            sb.AppendLine($"- Left in budget: {Formatter.Money(s.BudgetLeft)} ({s.BudgetUsedPercent}% used)");
            sb.AppendLine($"- Safe to spend per day for the rest of the month: {Formatter.Money(s.SafeDailySpend)}");
        }
        sb.AppendLine($"- Pebble card balance: {Formatter.Money(s.Balance)}{(s.Card.Frozen ? " (card is FROZEN)" : "")}");
        sb.AppendLine($"- Bank linked: {(s.Bank is null ? "no" : "yes")}");
        sb.AppendLine($"- Spent last month ({s.LastMonthShort}): {Formatter.Money(s.LastMonthSpent)}");

        sb.AppendLine("- Spending by category this month:");
        if (s.CategoryBreakdown.Count == 0) sb.AppendLine("  (none yet)");
        foreach (var c in s.CategoryBreakdown)
            sb.AppendLine($"  {c.Label}: {Formatter.Money(c.Value)} ({c.Percent}%)");

        sb.AppendLine("- Latest expenses:");
        var latest = s.Sorted.Take(15).ToList();
        if (latest.Count == 0) sb.AppendLine("  (none yet)");
        foreach (var e in latest)
            sb.AppendLine($"  {e.Date.ToString("d MMM yyyy", CultureInfo.InvariantCulture)} · {e.Merchant} · {e.Category} · {Formatter.Money(e.Amount)} · {(e.PaidWith == Expense.PaidByCard ? "Pebble card" : "cash/other")}");

        return sb.ToString();
    }

    // ================= Error messages =================

    // Message explaining how to fix a connection problem.
    private static string ConnectionHelp(string url) =>
        $"Can’t reach Ollama at {url}. Check that Ollama is running on your computer (open the Ollama app, " +
        "or run “ollama serve” in Terminal). On the Android emulator the address is http://10.0.2.2:11434; " +
        "on a real phone use your computer’s Wi-Fi IP address and start Ollama with OLLAMA_HOST=0.0.0.0.";

    // Turns an Ollama error reply into a friendly message.
    private string ReadOllamaError(string body, HttpStatusCode status)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var e))
            {
                var message = e.GetString() ?? "";
                return status == HttpStatusCode.NotFound
                    ? $"Model “{Model}” isn’t installed. Pick another in ⚙ settings, or run: ollama pull {Model}"
                    : $"Ollama error: {message}";
            }
        }
        catch { }
        return $"Ollama returned an error ({(int)status}).";
    }
}
