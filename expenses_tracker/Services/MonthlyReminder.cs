// ============================================================================
// MonthlyReminder.cs
// Service: the start-of-month notification.
// On the 1st of every month at 09:00 the phone shows:
//   "New month 📅 — Fetch money from your bank, set your budget and start spending."
// Tapping it opens the app, which then shows the start-of-month guide
// (MonthStartPrompt.razor).
//
// This file holds the shared logic (on/off setting, date of the next reminder).
// The phone-specific parts live in:
//   Platforms/Android/MonthlyReminder.Android.cs   (AlarmManager + notification)
//   Platforms/iOS/MonthlyReminder.iOS.cs           (UNUserNotificationCenter)
// ============================================================================

using Microsoft.Maui.Storage;

namespace expenses_tracker.Services;

public partial class MonthlyReminder
{
    private const string EnabledKey = "monthly_reminder_on";

    public const string Title = "New month 📅";
    public const string Message = "Fetch money from your bank, set this month’s budget and start spending with your Pebble card.";

    /// <summary>Hour of the day (24h) when the reminder appears on the 1st.</summary>
    public const int ReminderHour = 9;

    public event Action? Changed;

    /// <summary>True when the user has turned the monthly reminder on.</summary>
    public bool IsEnabled
    {
        get
        {
            try { return Preferences.Default.Get(EnabledKey, false); }
            catch { return false; }
        }
        private set
        {
            try { Preferences.Default.Set(EnabledKey, value); } catch { }
            Changed?.Invoke();
        }
    }

    /// <summary>The next 1st of the month at 09:00 (today if it's the 1st before 9am).</summary>
    public static DateTime NextReminderTime
    {
        get
        {
            var now = DateTime.Now;
            var thisMonth = new DateTime(now.Year, now.Month, 1, ReminderHour, 0, 0);
            return now < thisMonth ? thisMonth : thisMonth.AddMonths(1);
        }
    }

    // ----- Turn on / off -----

    /// <summary>Asks for permission and schedules the reminder. Returns false if notifications aren't allowed.</summary>
    public async Task<bool> TurnOnAsync()
    {
        bool ok;
        try { ok = await PlatformScheduleAsync(); }
        catch { ok = false; }

        IsEnabled = ok;
        return ok;
    }

    // Cancels the monthly reminder and turns the setting off.
    public void TurnOff()
    {
        try { PlatformCancel(); } catch { }
        IsEnabled = false;
    }

    /// <summary>Called at app start: alarms are lost when a phone restarts, so schedule again.</summary>
    public async Task RefreshAsync()
    {
        if (!IsEnabled) return;
        try { await PlatformScheduleAsync(); } catch { }
    }

    /// <summary>Shows the reminder a few seconds from now (for testing / demonstration).</summary>
    public async Task<bool> SendTestAsync()
    {
        try { return await PlatformTestAsync(); }
        catch { return false; }
    }

    // ----- Implemented separately for Android and iOS -----
    private partial Task<bool> PlatformScheduleAsync();
    private partial void PlatformCancel();
    private partial Task<bool> PlatformTestAsync();
}
