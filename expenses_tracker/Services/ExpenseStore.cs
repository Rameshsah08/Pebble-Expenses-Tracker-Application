// ============================================================================
// ExpenseStore.cs
// Service: all money data — expenses, categories, budgets, bank, card,
// wallet — plus every figure shown on screen.
// Data file: expenses_tracker-data.json in the app's private folder.
// ============================================================================

using System.Text.Json;
using Microsoft.Maui.Storage;
using expenses_tracker.Models;

namespace expenses_tracker.Services;

/// <summary>
/// The app's "bank": expenses, monthly budgets, the linked bank account, the Pebble card and
/// its balance. Works out every figure shown on screen and saves everything to a JSON file in
/// the app's private folder (the full bank account number goes to SecureStorage instead).
///
/// NOTE: money movements are simulated — nothing here talks to a real bank.
/// </summary>
public class ExpenseStore
{
    private const string AccountNumberKey = "pebble_linked_account_number";
    private static readonly string[] Palette = { "purple", "orange", "blue", "mint", "rose", "violet" };

    private readonly string _filePath;
    private readonly JsonSerializerOptions _json = new() { WriteIndented = true };

    public event Action? Changed;

    public List<Expense> Expenses { get; private set; } = new();
    public List<string> Categories { get; private set; } = new();

    /// <summary>Budget per month, keyed "yyyy-MM".</summary>
    public Dictionary<string, decimal> Budgets { get; private set; } = new();

    /// <summary>Every movement on the card balance.</summary>
    public List<WalletEntry> Wallet { get; private set; } = new();

    public LinkedBank? Bank { get; private set; }
    public VirtualCard Card { get; private set; } = new();

    public ExpenseStore()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "expenses_tracker-data.json");
        Load();
    }

    // ================= Month =================

    public DateTime MonthStart => new(AppClock.Today.Year, AppClock.Today.Month, 1);
    public string MonthName => MonthStart.ToString("MMMM yyyy", Formatter.Gb);
    public string MonthShort => MonthStart.ToString("MMMM", Formatter.Gb);
    public string LastMonthShort => MonthStart.AddMonths(-1).ToString("MMMM", Formatter.Gb);
    public string NextMonthShort => MonthStart.AddMonths(1).ToString("MMMM", Formatter.Gb);
    public int DaysInMonth => DateTime.DaysInMonth(MonthStart.Year, MonthStart.Month);
    public int DaysLeft => DaysInMonth - AppClock.Today.Day + 1;

    /// <summary>Called by the live clock at midnight: re-draws every screen so the
    /// date, "this month" figures and budget move to the new day / month.</summary>
    public void RefreshForNewDay() => Changed?.Invoke();

    private static string KeyFor(DateTime month) => month.ToString("yyyy-MM");
    private static bool InMonth(DateTime date, DateTime month) => date.Year == month.Year && date.Month == month.Month;

    // ================= Spending figures =================

    public IEnumerable<Expense> Sorted =>
        Expenses.OrderByDescending(e => e.Date.Date).ThenByDescending(e => e.CreatedAt);

    public List<Expense> MonthExpenses => Expenses.Where(e => InMonth(e.Date, MonthStart)).ToList();

    public decimal SpentIn(DateTime month) => Expenses.Where(e => InMonth(e.Date, month)).Sum(e => e.Amount);
    public decimal MonthSpent => SpentIn(MonthStart);
    public decimal LastMonthSpent => SpentIn(MonthStart.AddMonths(-1));

    public int TransactionCount => MonthExpenses.Count;
    public decimal LargestExpense => MonthExpenses.Select(e => e.Amount).DefaultIfEmpty(0).Max();
    public decimal DailyAverage => Math.Round(MonthSpent / Math.Max(1, AppClock.Today.Day), 2);

    /// <summary>Spending change vs last month, e.g. ("up", "8.4%"). Null when there's nothing to compare.</summary>
    public (string Direction, string Text)? MonthChange
    {
        get
        {
            var last = LastMonthSpent;
            if (last <= 0) return null;
            var pct = (MonthSpent - last) / last * 100;
            return (pct >= 0 ? "up" : "down", $"{Math.Abs(pct):0.#}%");
        }
    }

    public IReadOnlyList<CategorySummary> CategoryBreakdown =>
        MonthExpenses
            .GroupBy(e => e.Category)
            .Select(g => (Label: g.Key, Total: g.Sum(e => e.Amount)))
            .OrderByDescending(x => x.Total)
            .Select(x => new CategorySummary(x.Label, x.Total, ShareOfMonth(x.Total), ColorFor(x.Label)))
            .ToList();

    public IReadOnlyList<CategorySummary> TopCategories => CategoryBreakdown.Take(4).ToList();

    public int ShareOfMonth(decimal value) =>
        MonthSpent == 0 ? 0 : (int)Math.Round(value / MonthSpent * 100);

    /// <summary>Totals for the last six months, oldest first (for the line chart).</summary>
    public IReadOnlyList<(string Label, decimal Total)> LastSixMonths =>
        Enumerable.Range(0, 6)
            .Select(i => MonthStart.AddMonths(i - 5))
            .Select(m => (m.ToString("MMM", Formatter.Gb), SpentIn(m)))
            .ToList();

    public IEnumerable<Expense> Search(string? text, string? category, bool thisMonthOnly)
    {
        var query = Sorted;
        if (thisMonthOnly)
            query = query.Where(e => InMonth(e.Date, MonthStart));
        if (!string.IsNullOrWhiteSpace(category) && category != "All categories")
            query = query.Where(e => e.Category == category);
        if (!string.IsNullOrWhiteSpace(text))
        {
            var t = text.Trim();
            query = query.Where(e =>
                e.Merchant.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                e.Category.Contains(t, StringComparison.OrdinalIgnoreCase));
        }
        return query;
    }

    // ================= Budget =================

    public decimal? Budget => Budgets.TryGetValue(KeyFor(MonthStart), out var b) ? b : null;
    public bool HasBudget => Budget is not null;
    private decimal BudgetOrZero => Budget ?? 0;

    public int BudgetUsedPercent =>
        BudgetOrZero <= 0 ? 0 : (int)Math.Round(MonthSpent / BudgetOrZero * 100, MidpointRounding.AwayFromZero);

    public decimal BudgetLeft => BudgetOrZero - MonthSpent;

    /// <summary>How much can be spent per day for the rest of the month and still stay on budget.</summary>
    public decimal SafeDailySpend => DaysLeft > 0 ? Math.Round(Math.Max(0, BudgetLeft) / DaysLeft, 2) : 0;

    public void SetBudget(decimal amount)
    {
        Budgets[KeyFor(MonthStart)] = Math.Round(amount, 2);
        SaveAndNotify();
    }

    // ================= Card balance =================

    public decimal Balance => Wallet.Sum(w => w.Signed);

    public decimal MonthAddedToCard =>
        Wallet.Where(w => w.Kind == WalletEntryKind.TopUp && InMonth(w.Date, MonthStart)).Sum(w => w.Amount);

    public IEnumerable<WalletEntry> WalletHistory => Wallet.OrderByDescending(w => w.Date);

    // ================= Profile (from the linked bank account) =================

    public string FullName => Bank?.AccountName ?? "Your account";

    public string FirstName
    {
        get
        {
            var first = Bank?.AccountName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            return string.IsNullOrEmpty(first) ? "there" : Formatter.Gb.TextInfo.ToTitleCase(first.ToLowerInvariant());
        }
    }

    public string Initials
    {
        get
        {
            var parts = (Bank?.AccountName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => "P",
                1 => parts[0][..1].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}",
            };
        }
    }

    // ================= Bank account =================

    /// <summary>Validates and links a UK bank account. Returns an error message, or null when OK.</summary>
    public async Task<string?> LinkBankAsync(string accountName, string sortCode, string accountNumber)
    {
        var name = (accountName ?? "").Trim();
        var sort = Formatter.Digits(sortCode);
        var number = Formatter.Digits(accountNumber);

        if (name.Length < 2) return "Enter the name on the bank account.";
        if (sort.Length != 6) return "A sort code has 6 digits, e.g. 12-34-56.";
        if (number.Length != 8) return "A UK account number has 8 digits.";

        try { await SecureStorage.Default.SetAsync(AccountNumberKey, number); }
        catch { /* SecureStorage unavailable (e.g. simulator without keychain) — last 4 digits are still kept */ }

        Bank = new LinkedBank
        {
            AccountName = name,
            SortCode = Formatter.SortCode(sort),
            Last4 = number[^4..],
            LinkedAt = AppClock.Now,
        };
        Card.HolderName = name.ToUpperInvariant();
        EnsureCard();
        SaveAndNotify();
        return null;
    }

    public void UnlinkBank()
    {
        try { SecureStorage.Default.Remove(AccountNumberKey); } catch { }
        Bank = null;
        SaveAndNotify();
    }

    /// <summary>Simulated transfer bank → card. Returns an error message, or null when OK.</summary>
    public string? TopUp(decimal amount)
    {
        if (Bank is null) return "Link a bank account first.";
        if (amount <= 0) return "Enter an amount greater than £0.00.";
        if (amount > 10_000) return "For safety, a single transfer is limited to £10,000.";

        Wallet.Add(new WalletEntry
        {
            Kind = WalletEntryKind.TopUp,
            Amount = Math.Round(amount, 2),
            Description = $"From {Bank.AccountName} {Bank.Masked}",
        });
        SaveAndNotify();
        return null;
    }

    /// <summary>Simulated transfer card → bank. Returns an error message, or null when OK.</summary>
    public string? Withdraw(decimal amount)
    {
        if (Bank is null) return "Link a bank account first.";
        if (amount <= 0) return "Enter an amount greater than £0.00.";
        if (amount > Balance) return $"You can move up to {Formatter.Money(Balance)}.";

        Wallet.Add(new WalletEntry
        {
            Kind = WalletEntryKind.Withdrawal,
            Amount = Math.Round(amount, 2),
            Description = $"To {Bank.AccountName} {Bank.Masked}",
        });
        SaveAndNotify();
        return null;
    }

    public void SetCardFrozen(bool frozen)
    {
        Card.Frozen = frozen;
        SaveAndNotify();
    }

    // ================= Paying =================

    /// <summary>Tap-to-pay with the Pebble card. Approved payments become expenses automatically.</summary>
    public PaymentResult PayByCard(string merchant, string category, decimal amount)
    {
        merchant = (merchant ?? "").Trim();
        if (Card.Frozen)
            return new(false, PaymentResult.Frozen, "Your card is frozen. Unfreeze it in Wallet to pay.");
        if (merchant.Length == 0 || amount <= 0)
            return new(false, PaymentResult.Invalid, "Enter the shop name and the amount to pay.");
        if (amount > Balance)
            return new(false, PaymentResult.NoBalance,
                $"Not enough money on your card. Your balance is {Formatter.Money(Balance)}.");

        var expense = CreateExpense(merchant, category, AppClock.Now, amount, Expense.PaidByCard, null, null);
        Wallet.Add(new WalletEntry
        {
            Kind = WalletEntryKind.Payment,
            Amount = expense.Amount,
            Description = merchant,
            ExpenseId = expense.Id,
        });
        SaveAndNotify();
        return new(true, PaymentResult.Ok, "Payment approved", expense);
    }

    /// <summary>Adds an expense. The money always comes off the Pebble card balance
    /// (the money the user fetched from the bank), so spending and balance stay in step.
    /// Returns an error message, or null when OK.</summary>
    public string? AddExpense(string merchant, string category, DateTime date, decimal amount,
                              string? symbol = null, string? color = null)
    {
        merchant = (merchant ?? "").Trim();
        if (amount <= 0) return "Enter an amount greater than £0.00.";
        if (Card.Frozen) return "Your card is frozen. Unfreeze it in Wallet to spend.";
        if (amount > Balance)
            return $"Not enough money on your card (balance {Formatter.Money(Balance)}). Add money in Wallet first.";

        var expense = CreateExpense(merchant, category, date, amount, Expense.PaidByCard, symbol, color);
        Wallet.Add(new WalletEntry
        {
            Kind = WalletEntryKind.Payment,
            Amount = expense.Amount,
            Description = merchant,
            ExpenseId = expense.Id,
        });
        SaveAndNotify();
        return null;
    }

    /// <summary>True when the card can pay this amount right now.</summary>
    public bool CanSpend(decimal amount) => !Card.Frozen && amount > 0 && amount <= Balance;

    /// <summary>Deletes an expense. A card payment is refunded to the card.</summary>
    public void DeleteExpense(Guid id)
    {
        var expense = Expenses.FirstOrDefault(e => e.Id == id);
        if (expense is null) return;
        Expenses.Remove(expense);

        if (Wallet.Any(w => w.Kind == WalletEntryKind.Payment && w.ExpenseId == id) &&
            !Wallet.Any(w => w.Kind == WalletEntryKind.Refund && w.ExpenseId == id))
        {
            Wallet.Add(new WalletEntry
            {
                Kind = WalletEntryKind.Refund,
                Amount = expense.Amount,
                Description = $"Refund · {expense.Merchant}",
                ExpenseId = id,
            });
        }
        SaveAndNotify();
    }

    private Expense CreateExpense(string merchant, string category, DateTime date, decimal amount,
                                  string paidWith, string? symbol, string? color)
    {
        var expense = new Expense
        {
            Merchant = merchant,
            Category = category,
            Date = date,
            Amount = Math.Round(amount, 2),
            PaidWith = paidWith,
            Symbol = symbol ?? MakeSymbol(merchant),
            Color = color ?? ColorFor(category),
        };
        Expenses.Add(expense);
        return expense;
    }

    // ================= Categories =================

    public bool AddCategory(string name)
    {
        name = name.Trim();
        if (name.Length == 0 || Categories.Any(c => c.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return false;
        Categories.Add(name);
        SaveAndNotify();
        return true;
    }

    public void RenameCategory(int index, string newName)
    {
        newName = newName.Trim();
        if (newName.Length == 0 || index < 0 || index >= Categories.Count) return;
        var old = Categories[index];
        Categories[index] = newName;
        foreach (var e in Expenses.Where(e => e.Category == old))
            e.Category = newName;
        SaveAndNotify();
    }

    // ================= Helpers =================

    public string ColorFor(string category) => category switch
    {
        "Groceries" => "mint",
        "Dining out" => "orange",
        "Transport" => "blue",
        "Bills & utilities" => "violet",
        "Shopping" => "rose",
        _ => Palette[Math.Max(0, Categories.IndexOf(category)) % Palette.Length],
    };

    public static string MakeSymbol(string merchant)
    {
        var words = merchant.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .Where(w => char.IsLetterOrDigit(w[0]))
                            .ToList();
        if (words.Count == 0) return "··";
        if (words.Count == 1) return words[0].Length > 1 ? words[0][..2].ToUpperInvariant() : words[0].ToUpperInvariant();
        return $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}";
    }

    /// <summary>Suggests a category from the shop name, e.g. "Corner Supermarket" → Groceries.</summary>
    public static string GuessCategory(string merchant, IList<string> categories)
    {
        var m = (merchant ?? "").ToLowerInvariant();
        bool Has(params string[] words) => words.Any(m.Contains);

        var guess =
            Has("super", "market", "grocer", "food", "bakery", "butcher") ? "Groceries" :
            Has("café", "cafe", "coffee", "restaurant", "kitchen", "pizza", "burger", "pub", "bar", "takeaway") ? "Dining out" :
            Has("bus", "train", "rail", "transport", "taxi", "uber", "fuel", "petrol", "parking") ? "Transport" :
            Has("pharmacy", "chemist", "health", "gym", "dentist") ? "Health & wellness" :
            Has("energy", "water", "electric", "gas", "phone", "broadband") ? "Bills & utilities" :
            Has("cinema", "theatre", "games", "music") ? "Entertainment" :
            "Shopping";

        if (categories.Contains(guess)) return guess;
        return categories.Contains("Other") ? "Other" : categories.FirstOrDefault() ?? "Other";
    }

    private void EnsureCard()
    {
        if (string.IsNullOrEmpty(Card.Last4))
        {
            Card.Last4 = Random.Shared.Next(1000, 10000).ToString();
            var expiry = AppClock.Today.AddYears(3);
            Card.ExpiryMonth = expiry.Month;
            Card.ExpiryYear = expiry.Year;
        }
    }

    // ================= Persistence =================

    private class SaveFile
    {
        public int Version { get; set; } = 2;
        public List<Expense>? Expenses { get; set; }
        public List<string>? Categories { get; set; }
        public Dictionary<string, decimal>? Budgets { get; set; }
        public List<WalletEntry>? Wallet { get; set; }
        public LinkedBank? Bank { get; set; }
        public VirtualCard? Card { get; set; }
    }

    private void Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var data = JsonSerializer.Deserialize<SaveFile>(File.ReadAllText(_filePath));
                if (data is not null)
                {
                    Expenses = data.Expenses ?? new();
                    Categories = data.Categories is { Count: > 0 } ? data.Categories : DefaultCategories();
                    Budgets = data.Budgets ?? new();
                    Wallet = data.Wallet ?? new();
                    Bank = data.Bank;
                    Card = data.Card ?? new VirtualCard();
                    EnsureCard();
                    return;
                }
            }
        }
        catch
        {
            // Unreadable file: start fresh below.
        }

        Expenses = new();
        Categories = DefaultCategories();
        Budgets = new();
        Wallet = new();
        Bank = null;
        Card = new VirtualCard();
        EnsureCard();
    }

    private void SaveAndNotify()
    {
        try
        {
            var data = new SaveFile
            {
                Expenses = Expenses,
                Categories = Categories,
                Budgets = Budgets,
                Wallet = Wallet,
                Bank = Bank,
                Card = Card,
            };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(data, _json));
        }
        catch
        {
            // Saving is best-effort; the app keeps working in memory.
        }
        Changed?.Invoke();
    }

    private static List<string> DefaultCategories() => new()
    {
        "Groceries", "Dining out", "Transport", "Bills & utilities", "Shopping", "Rent",
        "Health & wellness", "Entertainment", "Education", "Travel", "Subscriptions",
        "Gifts & donations", "Other",
    };
}
