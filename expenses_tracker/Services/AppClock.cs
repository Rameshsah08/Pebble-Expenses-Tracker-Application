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

    // Fast, reliable pages whose "Date" header gives the real time. Tried in order.
    private static readonly string[] TimeSources =
    {
        "https://www.google.com/generate_204",
        "https://www.cloudflare.com/cdn-cgi/trace",
        "https://www.apple.com/library/test/success.html",
        "https://www.microsoft.com",
    };

    private static int _syncing;

    /// <summary>
    /// Reads the correct time from the "Date" header of a web page and remembers the
    /// difference from the device clock. Tries several sources, and is called at start-up,
    /// when the app is reopened and every time the user logs in. Safe to call often.
    /// </summary>
    public static async Task SyncAsync()
    {
        if (Interlocked.Exchange(ref _syncing, 1) == 1) return;   // already running
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            foreach (var url in TimeSources)
            {
                try
                {
                    using var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue { NoCache = true };
                    using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

                    if (response.Headers.Date is DateTimeOffset serverTime)
                    {
                        _offset = serverTime.UtcDateTime - DateTime.UtcNow;
                        IsSynced = true;
                        Synced?.Invoke();
                        return;
                    }
                }
                catch
                {
                    // This source failed: try the next one.
                }
            }
            // No internet: keep using the device clock (or the last correction).
        }
        finally
        {
            Interlocked.Exchange(ref _syncing, 0);
        }
    }

    // Finds the UK time zone, or falls back to the phone's own zone.
    private static TimeZoneInfo FindUkZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/London"); }
        catch { return TimeZoneInfo.Local; }
    }
}
