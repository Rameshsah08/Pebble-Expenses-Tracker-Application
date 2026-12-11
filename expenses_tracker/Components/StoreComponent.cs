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

    protected void Go(string page) => Nav.NavigateTo(page == "overview" ? "/" : "/" + page);

    protected override void OnInitialized()
    {
        Store.Changed += Refresh;
        Ui.Changed += Refresh;
        Nav.LocationChanged += OnLocationChanged;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e) => Refresh();

    private void Refresh() => InvokeAsync(StateHasChanged);

    public virtual void Dispose()
    {
        Store.Changed -= Refresh;
        Ui.Changed -= Refresh;
        Nav.LocationChanged -= OnLocationChanged;
    }
}
