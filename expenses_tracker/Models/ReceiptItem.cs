// ============================================================================
// ReceiptItem.cs
// Model: one line found on a scanned receipt.
// ============================================================================

namespace expenses_tracker.Models;

/// <summary>One line found on a scanned receipt.</summary>
public class ReceiptItem
{
    public const string Unassigned = "Choose category";

    public ReceiptItem(string name, string category, decimal price)
    {
        Name = name;
        Category = category;
        Price = price;
    }

    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
}
