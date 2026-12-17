// ============================================================================
// LinkedBank.cs
// Model: the bank account linked to fund the Pebble card (simulated).
// ============================================================================

using expenses_tracker.Services;

namespace expenses_tracker.Models;

/// <summary>
/// The user's real-world bank account that funds the Pebble card.
/// Only the last 4 digits are kept here; the full account number is stored in SecureStorage.
/// </summary>
public class LinkedBank
{
    // Name on the bank account.
    public string AccountName { get; set; } = "";

    /// <summary>Formatted as 12-34-56.</summary>
    public string SortCode { get; set; } = "";

    // Last four digits of the account number (the full number is in SecureStorage).
    public string Last4 { get; set; } = "";
    // When the account was linked.
    public DateTime LinkedAt { get; set; } = AppClock.Now;

    // Account number as shown on screen, e.g. "•••• 5678".
    public string Masked => $"•••• {Last4}";
}
