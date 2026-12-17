// ============================================================================
// MainApplication.cs
// Android: application class that starts MAUI (MauiProgram).
// ============================================================================

using Android.App;
using Android.Runtime;

namespace expenses_tracker;

[Application]
public class MainApplication : MauiApplication
{
    // Constructor required by Android; it just passes the values on.
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    // Builds the MAUI app (defined in MauiProgram.cs).
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
