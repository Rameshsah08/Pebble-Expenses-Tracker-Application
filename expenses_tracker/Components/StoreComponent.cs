// ============================================================================
// StoreComponent.cs
// Base class for screens and widgets. Gives them the data store, UI state
// and navigation, and re-renders them whenever any of those change.
// ============================================================================

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using expenses_tracker.Services;

namespace expenses_tracker.Components;

/// <summary>
/// Base class for screens and widgets: gives access to the data store, UI state and
/// navigation, and re-renders automatically whenever any of them change.
/// </summary>
public abstract class StoreComponent : ComponentBase, IDisposable
{
    [Inject] protected ExpenseStore Store { get; set; } = default!;
    [Inject] protected UiState Ui { get; set; } = default!;
    [Inject] protected NavigationManager Nav { get; set; } = default!;

    /// <summary>"overview", "expenses", "reports" or "scan".</summary>
    protected string CurrentPage
    {
        get
        {
            var path = Nav.ToBaseRelativePath(Nav.Uri).Split('?', '#')[0].Trim('/');
            return string.IsNullOrEmpty(path) ? "overview" : path.ToLowerInvariant();
        }
    }

    // Navigates to a page ("overview" is the home route "/").
    protected void Go(string page) => Nav.NavigateTo(page == "overview" ? "/" : "/" + page);

    // Starts listening for data, pop-up and page changes so the component re-draws.
    protected override void OnInitialized()
    {
        Store.Changed += Refresh;
        Ui.Changed += Refresh;
        Nav.LocationChanged += OnLocationChanged;
    }

    // Re-draws when the user moves to another page.
    private void OnLocationChanged(object? sender, LocationChangedEventArgs e) => Refresh();

    // Asks Blazor to re-draw this component on the UI thread.
    private void Refresh() => InvokeAsync(StateHasChanged);

    // Stops listening for changes when the component is removed (avoids memory leaks).
    public virtual void Dispose()
    {
        Store.Changed -= Refresh;
        Ui.Changed -= Refresh;
        Nav.LocationChanged -= OnLocationChanged;
    }
}
