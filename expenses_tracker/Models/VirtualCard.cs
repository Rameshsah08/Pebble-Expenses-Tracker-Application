// ============================================================================
// VirtualCard.cs
// Models: the virtual Pebble card, and the result of a tap-to-pay attempt.
// ============================================================================

namespace expenses_tracker.Models;

/// <summary>The Pebble virtual debit card. Only the last 4 digits exist — the app never needs a full card number.</summary>
public class VirtualCard
{
    public string HolderName { get; set; } = "PEBBLE MEMBER";
    public string Last4 { get; set; } = "";
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public bool Frozen { get; set; }

    public string Expiry => $"{ExpiryMonth:00}/{ExpiryYear % 100:00}";
}

/// <summary>Outcome of a tap-to-pay attempt.</summary>
public record PaymentResult(bool Approved, string Code, string Message, Expense? Expense = null)
{
    public const string Ok = "ok";
    public const string Frozen = "frozen";
    public const string NoBalance = "balance";
    public const string Invalid = "invalid";
}
