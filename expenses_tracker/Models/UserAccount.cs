// ============================================================================
// UserAccount.cs
// Model: the registered user (stored with hashed password and answer).
// ============================================================================

using expenses_tracker.Services;

namespace expenses_tracker.Models;

/// <summary>
/// The registered user. Passwords and security answers are never stored —
/// only salted PBKDF2 hashes of them.
/// </summary>
public class UserAccount
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";

    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";

    public string SecurityQuestion { get; set; } = "";
    public string AnswerHash { get; set; } = "";
    public string AnswerSalt { get; set; } = "";

    public DateTime CreatedAt { get; set; } = AppClock.Now;
    public DateTime? PasswordChangedAt { get; set; }
}
