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
    // The user's full name.
    public string FullName { get; set; } = "";
    // The user's email address (used to find the account when recovering details).
    public string Email { get; set; } = "";
    // Login username.
    public string Username { get; set; } = "";

    // PBKDF2 hash of the password (Base64).
    public string PasswordHash { get; set; } = "";
    // Random salt used for the password hash (Base64).
    public string PasswordSalt { get; set; } = "";

    // Security question chosen at registration.
    public string SecurityQuestion { get; set; } = "";
    // PBKDF2 hash of the security answer (Base64).
    public string AnswerHash { get; set; } = "";
    // Random salt used for the answer hash (Base64).
    public string AnswerSalt { get; set; } = "";

    // When the account was created.
    public DateTime CreatedAt { get; set; } = AppClock.Now;
    // When the password was last reset (null if never).
    public DateTime? PasswordChangedAt { get; set; }
}
