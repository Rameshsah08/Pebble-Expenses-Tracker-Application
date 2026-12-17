// ============================================================================
// ReceiptItem.cs
// Model: one line found on a scanned receipt.
// ============================================================================

namespace expenses_tracker.Models;

/// <summary>One line found on a scanned receipt.</summary>
public class ReceiptItem
{
    public const string Unassigned = "Choose category";

    // Creates one item found on a receipt.
    public ReceiptItem(string name, string category, decimal price)
    {
        Name = name;
        Category = category;
        Price = price;
    }

    // Item name, e.g. "Semi-skimmed milk".
    public string Name { get; set; }
    // Category chosen for the item (may be "Unassigned" until the user picks one).
    public string Category { get; set; }
    // Price of the item in pounds.
    public decimal Price { get; set; }
}
