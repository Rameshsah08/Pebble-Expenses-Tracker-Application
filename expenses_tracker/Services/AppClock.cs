// ============================================================================
// AppClock.cs
// The app's clock: always the real UK time (Europe/London, with BST/GMT).
//
// Phones and emulators can have the wrong time or time zone (an emulator
// often keeps the date it was created on). At start-up the app asks a web
// server for the correct time once, and works out how far the device clock
// is out. Every screen then uses AppClock.Now / AppClock.Today instead of
// DateTime.Now, so the time, date and "this month" are always right.
// Without internet the device clock is used.
// ============================================================================

namespace expenses_tracker.Services;

public static class AppClock
{
    // Difference between the real time and the device's clock.
    private static TimeSpan _offset = TimeSpan.Zero;

    // UK time zone (IANA id used by Android and iOS). Falls back to the phone's own zone.
    private static readonly TimeZoneInfo UkZone = FindUkZone();

    /// <summary>Raised after the clock has been corrected, so screens can re-draw.</summary>
    public static event Action? Synced;

    /// <summary>True once the time has been checked against the internet.</summary>
    public static bool IsSynced { get; private set; }

    /// <summary>The real current time in the UK.</summary>
    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow + _offset, UkZone);

    /// <summary>Today's date in the UK (midnight).</summary>
    public static DateTime Today => Now.Date;

    /// <summary>
    /// Reads the correct time from the "Date" header of a fast web page and
    /// remembers the difference. Safe to call more than once.
    /// </summary>
    public static async Task SyncAsync()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
            using var request = new HttpRequestMessage(HttpMethod.Head, "https://www.google.com/generate_204");
            using var response = await http.SendAsync(request);

            if (response.Headers.Date is DateTimeOffset serverTime)
            {
                _offset = serverTime.UtcDateTime - DateTime.UtcNow;
                IsSynced = true;
                Synced?.Invoke();
            }
        }
        catch
        {
            // No internet: keep using the device clock.
        }
    }

    private static TimeZoneInfo FindUkZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/London"); }
        catch { return TimeZoneInfo.Local; }
    }
}
