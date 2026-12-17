// ============================================================================
// UiState.cs
// Service: which pop-up is open and the current search text.
// ============================================================================

namespace expenses_tracker.Services;

/// <summary>Shared UI state: which pop-up sheet is open, and the search text.</summary>
public class UiState
{
    private string _search = "";

    public event Action? Changed;

    /// <summary>The "Log out?" confirmation.</summary>
    public bool ShowLogout { get; private set; }

    /// <summary>The Ask AI side panel.</summary>
    public bool ShowAi { get; private set; }

    /// <summary>The Add-expense sheet.</summary>
    public bool ShowAdd { get; private set; }

    /// <summary>The money sheet: "bank", "budget", "topup" or "withdraw" (null = closed).</summary>
    public string? Sheet { get; private set; }

    public string Search
    {
        get => _search;
        set
        {
            _search = value ?? "";
            Changed?.Invoke();
        }
    }

    // Opens the Add-expense pop-up (closing any money sheet).
    public void OpenAdd()
    {
        Sheet = null;
        ShowAdd = true;
        Changed?.Invoke();
    }

    // Closes the Add-expense pop-up.
    public void CloseAdd()
    {
        ShowAdd = false;
        Changed?.Invoke();
    }

    /// <summary>Asks the user to confirm before logging out.</summary>
    public void AskLogout()
    {
        ShowLogout = true;
        Changed?.Invoke();
    }

    /// <summary>Closes every pop-up (used when logging out or cancelling).</summary>
    public void CloseAll()
    {
        ShowAdd = false;
        ShowAi = false;
        ShowLogout = false;
        Sheet = null;
        Changed?.Invoke();
    }

    // Opens the Ask AI panel.
    public void OpenAi()
    {
        ShowAi = true;
        Changed?.Invoke();
    }

    // Closes the Ask AI panel.
    public void CloseAi()
    {
        ShowAi = false;
        Changed?.Invoke();
    }

    // Opens a money sheet: "bank", "budget", "topup" or "withdraw".
    public void OpenSheet(string name)
    {
        ShowAdd = false;
        Sheet = name;
        Changed?.Invoke();
    }

    // Closes the money sheet.
    public void CloseSheet()
    {
        Sheet = null;
        Changed?.Invoke();
    }
}
