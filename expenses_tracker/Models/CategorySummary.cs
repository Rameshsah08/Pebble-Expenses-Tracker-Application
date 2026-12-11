// ============================================================================
// CategorySummary.cs
// Model: total spent in one category this month (for charts and lists).
// ============================================================================

namespace expenses_tracker.Models;

/// <summary>Spending total for one category, used by the Overview and Reports screens.</summary>
public record CategorySummary(string Label, decimal Value, int Percent, string Color);
