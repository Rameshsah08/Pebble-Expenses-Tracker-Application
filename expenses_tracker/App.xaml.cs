// ============================================================================
// App.xaml.cs
// The MAUI application class. Creates the single window, which shows MainPage
// (the native page that hosts the HTML user interface).
//
// It also watches when the app is left and reopened: if the user was away for
// more than 30 seconds, they are logged out and see the Login page again.
// (Closing the app completely always means logging in again.)
// ============================================================================

using expenses_tracker.Services;

namespace expenses_tracker;

public partial class App : Application
{
    private readonly AuthService _auth;

    // AuthService is supplied automatically by MAUI (registered in MauiProgram.cs).
    public App(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    /// <summary>Creates the app window with MainPage inside it.</summary>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new MainPage()) { Title = "Living Expenses Tracker" };

        // Home button / switching apps → remember the time.
        window.Stopped += (_, _) => _auth.AppWentToBackground();

        // Back in the app → log out if it was away too long; also re-check the real time.
        window.Resumed += (_, _) =>
        {
            _auth.AppCameBack();
            _ = AppClock.SyncAsync();
        };

        return window;
    }
}
