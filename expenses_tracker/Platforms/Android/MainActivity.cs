// ============================================================================
// MainActivity.cs
// Android: the main screen (activity) that hosts the MAUI app.
// ============================================================================

using Android.App;
using Android.Content.PM;
using Android.OS;

namespace expenses_tracker;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
}
