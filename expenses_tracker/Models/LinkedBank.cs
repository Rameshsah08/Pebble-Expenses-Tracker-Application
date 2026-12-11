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
    public string AccountName { get; set; } = "";

    /// <summary>Formatted as 12-34-56.</summary>
    public string SortCode { get; set; } = "";

    public string Last4 { get; set; } = "";
    public DateTime LinkedAt { get; set; } = AppClock.Now;

    public string Masked => $"•••• {Last4}";
}
