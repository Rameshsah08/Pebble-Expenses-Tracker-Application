// ============================================================================
// Expense.cs
// Model: one spending transaction (merchant, category, date, amount, paid with).
// ============================================================================

using expenses_tracker.Services;

namespace expenses_tracker.Models;

/// <summary>A single spending transaction.</summary>
public class Expense
{
    public const string PaidByCard = "card";
    public const string PaidOther = "cash";

    // Unique id, used to find the expense when deleting it.
    public Guid Id { get; set; } = Guid.NewGuid();
    // Shop or description, e.g. "Corner Supermarket".
    public string Merchant { get; set; } = "";
    // Category name, e.g. "Groceries".
    public string Category { get; set; } = "Other";
    // Date the money was spent.
    public DateTime Date { get; set; } = AppClock.Today;
    // Amount in pounds (always positive).
    public decimal Amount { get; set; }

    /// <summary>"card" = paid from the Pebble card balance (every new expense). "cash" only appears on older expenses saved before this change.</summary>
    public string PaidWith { get; set; } = PaidOther;

    /// <summary>CSS colour class used for the merchant badge: mint, orange, blue, violet, rose, purple.</summary>
    public string Color { get; set; } = "purple";

    /// <summary>Two-letter badge text, e.g. "TM".</summary>
    public string Symbol { get; set; } = "";

    // When the expense was created; used to order expenses on the same day.
    public DateTime CreatedAt { get; set; } = AppClock.Now;
}
