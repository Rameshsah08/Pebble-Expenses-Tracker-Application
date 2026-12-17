// ============================================================================
// VirtualCard.cs
// Models: the virtual Pebble card, and the result of a tap-to-pay attempt.
// ============================================================================

namespace expenses_tracker.Models;

/// <summary>The Pebble virtual debit card. Only the last 4 digits exist — the app never needs a full card number.</summary>
public class VirtualCard
{
    // Name printed on the card (upper case).
    public string HolderName { get; set; } = "PEBBLE MEMBER";
    // Last four digits of the card number.
    public string Last4 { get; set; } = "";
    // Month the card expires (1-12).
    public int ExpiryMonth { get; set; }
    // Year the card expires (four digits).
    public int ExpiryYear { get; set; }
    // True while the card is frozen (payments are declined).
    public bool Frozen { get; set; }

    // Expiry shown on the card, e.g. "11/29".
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
