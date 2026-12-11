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
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Date { get; set; } = AppClock.Now;
    public WalletEntryKind Kind { get; set; }

    /// <summary>Always positive; the direction comes from <see cref="Kind"/>.</summary>
    public decimal Amount { get; set; }

    public string Description { get; set; } = "";
    public Guid? ExpenseId { get; set; }

    [JsonIgnore]
    public bool IsIncoming => Kind is WalletEntryKind.TopUp or WalletEntryKind.Refund;

    [JsonIgnore]
    public decimal Signed => IsIncoming ? Amount : -Amount;
}
