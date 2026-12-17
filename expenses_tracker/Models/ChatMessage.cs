// ============================================================================
// ChatMessage.cs
// Model: one message in the Ask AI conversation (from the user or the AI).
// ============================================================================

using expenses_tracker.Services;

namespace expenses_tracker.Models;

public class ChatMessage
{
    public const string User = "user";
    public const string Assistant = "assistant";

    // Creates a message with its role ("user" or "assistant") and text.
    public ChatMessage(string role, string content)
    {
        Role = role;
        Content = content;
    }

    /// <summary>"user" or "assistant" (the names Ollama expects).</summary>
    public string Role { get; }

    /// <summary>The text. For AI replies this grows word by word while streaming.</summary>
    public string Content { get; set; }

    // When the message was written (UK time).
    public DateTime Time { get; } = AppClock.Now;
}
