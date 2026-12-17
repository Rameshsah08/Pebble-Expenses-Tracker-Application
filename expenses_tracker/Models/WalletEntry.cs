// ============================================================================
// WalletEntry.cs
// Model: one movement of money on the card (top-up, payment, refund, withdrawal).
// ============================================================================

using System.Text.Json.Serialization;

using expenses_tracker.Services;

namespace expenses_tracker.Models;

public enum WalletEntryKind
{
    TopUp,       // bank → card
    Withdrawal,  // card → bank
    Payment,     // card payment at a shop
    Refund,      // payment reversed (expense deleted)
}

/// <summary>One movement of money on the Pebble card balance.</summary>
public class WalletEntry
{
    // Unique id of this movement.
    public Guid Id { get; set; } = Guid.NewGuid();
    // When the money moved.
    public DateTime Date { get; set; } = AppClock.Now;
    // What kind of movement it was.
    public WalletEntryKind Kind { get; set; }

    /// <summary>Always positive; the direction comes from <see cref="Kind"/>.</summary>
    public decimal Amount { get; set; }

    // Text shown in card activity, e.g. the shop name.
    public string Description { get; set; } = "";
    // The expense this entry belongs to (for payments and refunds), otherwise null.
    public Guid? ExpenseId { get; set; }

    // True when money comes onto the card (top-up or refund).
    [JsonIgnore]
    public bool IsIncoming => Kind is WalletEntryKind.TopUp or WalletEntryKind.Refund;

    // Amount with its sign: + when money comes in, - when it goes out. The balance is the sum of these.
    [JsonIgnore]
    public decimal Signed => IsIncoming ? Amount : -Amount;
}
