// ============================================================================
// AppDelegate.cs
// iOS: app delegate that starts MAUI (MauiProgram).
// ============================================================================

using Foundation;

namespace expenses_tracker;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    // Builds the MAUI app (defined in MauiProgram.cs).
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
