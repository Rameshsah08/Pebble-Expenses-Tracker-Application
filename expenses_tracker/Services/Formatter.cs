// ============================================================================
// Formatter.cs
// Helpers for UK money (£1,234.56) and date formats (24 Nov, 2026).
// ============================================================================

using System.Globalization;

namespace expenses_tracker.Services;

/// <summary>UK formatting helpers (£ and "30 Sep, 2026" style dates).</summary>
public static class Formatter
{
    public static readonly CultureInfo Gb = CultureInfo.GetCultureInfo("en-GB");

    /// <summary>£1,842.50 (negative values show as −£12.00)</summary>
    public static string Money(decimal value) =>
        value < 0 ? "−£" + (-value).ToString("N2", Gb) : "£" + value.ToString("N2", Gb);

    /// <summary>£612 for whole numbers, £612.40 otherwise.</summary>
    public static string MoneyShort(decimal value) =>
        "£" + (value == Math.Round(value) ? value.ToString("N0", Gb) : value.ToString("N2", Gb));

    /// <summary>£1.5k / £500 for chart labels.</summary>
    public static string Compact(decimal value) =>
        value >= 1000 ? "£" + (value / 1000).ToString("0.#", Gb) + "k" : "£" + value.ToString("0", Gb);

    /// <summary>30 Sep, 2026</summary>
    public static string Date(DateTime date) => date.ToString("d MMM, yyyy", Gb);

    /// <summary>"24 Nov, 2026 · 14:32" when a time was recorded (card payments), otherwise just the date.</summary>
    public static string DateWithTime(DateTime date) =>
        date.TimeOfDay == TimeSpan.Zero ? Date(date) : $"{Date(date)} · {date.ToString("HH:mm", Gb)}";

    /// <summary>24 Nov, 14:32</summary>
    public static string DateTimeShort(DateTime date) => date.ToString("d MMM, HH:mm", Gb);

    /// <summary>Parses "12.50", "£1,200" etc. Returns null when invalid or not above zero.</summary>
    public static decimal? ParseAmount(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var cleaned = text.Replace("£", "").Replace(",", "").Trim();
        return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value > 0
            ? Math.Round(value, 2)
            : null;
    }

    /// <summary>Keeps digits only: "12-34 56" → "123456".</summary>
    public static string Digits(string? text) => new((text ?? "").Where(char.IsDigit).ToArray());

    /// <summary>"123456" → "12-34-56".</summary>
    public static string SortCode(string digits) =>
        digits.Length == 6 ? $"{digits[..2]}-{digits[2..4]}-{digits[4..]}" : digits;
}
