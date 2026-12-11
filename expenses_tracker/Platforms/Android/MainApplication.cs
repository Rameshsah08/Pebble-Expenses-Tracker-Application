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
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
