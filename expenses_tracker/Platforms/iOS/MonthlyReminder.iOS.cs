// ============================================================================
// MonthlyReminder.iOS.cs
// iPhone part of the start-of-month notification. iOS can repeat a
// notification by calendar date, so one request covers every month:
// "day 1, 09:00, repeat".
// ============================================================================

using Foundation;
using UserNotifications;

namespace expenses_tracker.Services;

public partial class MonthlyReminder
{
    private const string RequestId = "pebble-month-start";
    private const string TestRequestId = "pebble-month-start-test";

    // ----- Ask permission, then schedule "1st of every month, 09:00" -----
    private partial async Task<bool> PlatformScheduleAsync()
    {
        if (!await AskPermissionAsync()) return false;

        var when = new NSDateComponents { Day = 1, Hour = ReminderHour, Minute = 0 };
        var trigger = UNCalendarNotificationTrigger.CreateTrigger(when, true);
        var request = UNNotificationRequest.FromIdentifier(RequestId, BuildContent(), trigger);
        await UNUserNotificationCenter.Current.AddNotificationRequestAsync(request);
        return true;
    }

    // ----- Remove the scheduled reminder -----
    private partial void PlatformCancel()
    {
        UNUserNotificationCenter.Current.RemovePendingNotificationRequests(new[] { RequestId });
    }

    // ----- Test: show the reminder in 5 seconds (lock the phone or go Home to see it) -----
    private partial async Task<bool> PlatformTestAsync()
    {
        if (!await AskPermissionAsync()) return false;

        var trigger = UNTimeIntervalNotificationTrigger.CreateTrigger(5, false);
        var request = UNNotificationRequest.FromIdentifier(TestRequestId, BuildContent(), trigger);
        await UNUserNotificationCenter.Current.AddNotificationRequestAsync(request);
        return true;
    }

    // Asks the user to allow notifications; returns true if allowed.
    private static async Task<bool> AskPermissionAsync()
    {
        var result = await UNUserNotificationCenter.Current.RequestAuthorizationAsync(
            UNAuthorizationOptions.Alert | UNAuthorizationOptions.Sound | UNAuthorizationOptions.Badge);
        return result.Item1;
    }

    // Builds the notification's title, text and sound.
    private static UNMutableNotificationContent BuildContent() => new()
    {
        Title = Title,
        Body = Message,
        Sound = UNNotificationSound.Default,
    };
}
