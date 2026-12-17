// ============================================================================
// MauiProgram.cs
// App start-up: registers the HTML view (BlazorWebView) and the app's
// services. AuthService, ExpenseStore, UiState and AiAssistantService are
// singletons, so every
// screen shares the same data.
// ============================================================================

using Microsoft.Extensions.Logging;
using expenses_tracker.Services;

namespace expenses_tracker;

public static class MauiProgram
{
    // Creates and configures the app: UI host and shared services.
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // HTML/CSS user interface hosted in a native BlazorWebView
        builder.Services.AddMauiBlazorWebView();

        // App state (singletons = shared by every screen)
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<ExpenseStore>();
        builder.Services.AddSingleton<UiState>();
        builder.Services.AddSingleton<AiAssistantService>();   // Ask AI (Ollama)
        builder.Services.AddSingleton<MonthlyReminder>();      // start-of-month notification

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
