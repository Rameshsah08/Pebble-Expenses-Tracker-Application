// ============================================================================
// MonthlyReminder.Android.cs
// Android part of the start-of-month notification:
//   1. asks for the "notifications" permission (Android 13+)
//   2. creates a notification channel ("Monthly budget reminder")
//   3. sets an alarm for the next 1st of the month at 09:00
//   4. when the alarm fires, MonthlyReminderReceiver shows the notification
//      and sets the alarm again for the following month
// ============================================================================

using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using AndroidX.Core.Content;

namespace expenses_tracker.Services;

public partial class MonthlyReminder
{
    private const string ChannelId = "pebble_monthly_budget";
    private const int AlarmRequestCode = 4100;
    private const int NotificationId = 4101;
    private const int PermissionRequestCode = 4102;

    // The Android application context, needed for alarms and notifications.
    private static Context AppContext => Microsoft.Maui.ApplicationModel.Platform.AppContext;

    // ----- Schedule the next reminder -----
    private partial Task<bool> PlatformScheduleAsync()
    {
        if (!AskPermission()) return Task.FromResult(false);
        CreateChannel(AppContext);
        ScheduleNext(AppContext);
        return Task.FromResult(true);
    }

    // ----- Cancel the alarm -----
    private partial void PlatformCancel()
    {
        var alarms = (AlarmManager?)AppContext.GetSystemService(Context.AlarmService);
        alarms?.Cancel(AlarmIntent(AppContext));
    }

    // ----- Show the notification straight away (test) -----
    private partial Task<bool> PlatformTestAsync()
    {
        if (!AskPermission()) return Task.FromResult(false);
        CreateChannel(AppContext);
        Show(AppContext);
        return Task.FromResult(true);
    }

    /// <summary>
    /// Android 13+ needs the user's permission to show notifications.
    /// Shows the system "Allow notifications?" prompt if it hasn't been answered yet.
    /// Returns true when notifications are already allowed.
    /// </summary>
    private static bool AskPermission()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(33)) return true;

        if (ContextCompat.CheckSelfPermission(AppContext, Manifest.Permission.PostNotifications) == Permission.Granted)
            return true;

        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (activity is not null)
            ActivityCompat.RequestPermissions(activity, new[] { Manifest.Permission.PostNotifications }, PermissionRequestCode);

        // The user answers the prompt asynchronously; they can tap "Turn on" again afterwards.
        return false;
    }

    /// <summary>Notification channel (required on Android 8+). Users can change it in system settings.</summary>
    internal static void CreateChannel(Context context)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26)) return;

        var channel = new NotificationChannel(ChannelId, "Monthly budget reminder", NotificationImportance.Default)
        {
            Description = "Reminds you on the 1st of each month to fund your card and set a budget.",
        };
        var manager = (NotificationManager?)context.GetSystemService(Context.NotificationService);
        manager?.CreateNotificationChannel(channel);
    }

    /// <summary>Sets an alarm for the next 1st of the month at 09:00.</summary>
    internal static void ScheduleNext(Context context)
    {
        var alarms = (AlarmManager?)context.GetSystemService(Context.AlarmService);
        if (alarms is null) return;

        var when = new DateTimeOffset(NextReminderTime).ToUnixTimeMilliseconds();
        alarms.SetAndAllowWhileIdle(AlarmType.RtcWakeup, when, AlarmIntent(context));
    }

    /// <summary>Builds and shows the notification. Tapping it opens the app.</summary>
    internal static void Show(Context context)
    {
        var launch = context.PackageManager?.GetLaunchIntentForPackage(context.PackageName ?? "");
        if (launch is null) return;
        launch.SetFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop);
        var open = PendingIntent.GetActivity(context, NotificationId, launch,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

        var notification = new NotificationCompat.Builder(context, ChannelId)
            .SetSmallIcon(context.ApplicationInfo?.Icon ?? global::Android.Resource.Drawable.IcDialogInfo)
            .SetContentTitle(Title)
            .SetContentText(Message)
            .SetStyle(new NotificationCompat.BigTextStyle().BigText(Message))
            .SetPriority(NotificationCompat.PriorityDefault)
            .SetContentIntent(open)
            .SetAutoCancel(true)
            .Build();

        NotificationManagerCompat.From(context).Notify(NotificationId, notification);
    }

    // The intent the alarm fires: it is delivered to the receiver below.
    private static PendingIntent AlarmIntent(Context context)
    {
        var intent = new Intent(context, typeof(MonthlyReminderReceiver));
        return PendingIntent.GetBroadcast(context, AlarmRequestCode, intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }
}

/// <summary>Runs when the monthly alarm goes off: show the notification, then book next month.</summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
public class MonthlyReminderReceiver : BroadcastReceiver
{
    // Called by Android when the alarm fires: shows the notification.
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null) return;
        MonthlyReminder.CreateChannel(context);
        MonthlyReminder.Show(context);
        MonthlyReminder.ScheduleNext(context);
    }
}
