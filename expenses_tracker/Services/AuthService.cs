// ============================================================================
// AuthService.cs
// Service: register, login, logout and forgot username/password.
// Data file: pebble-account.json in the app's private folder.
// ============================================================================

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Maui.Storage;
using expenses_tracker.Models;

namespace expenses_tracker.Services;

/// <summary>
/// On-device account: register, log in, log out and recover a forgotten username or password
/// with a security question. One account per device. Passwords are hashed with PBKDF2-SHA256.
/// </summary>
public class AuthService
{
    // How long the app may stay in the background before it asks for the password again.
    private static readonly TimeSpan BackgroundLock = TimeSpan.FromSeconds(30);
    private const int Iterations = 100_000;
    private const int MaxAttempts = 5;
    private static readonly TimeSpan LockTime = TimeSpan.FromSeconds(30);

    public static readonly string[] SecurityQuestions =
    {
        "What was the name of your first pet?",
        "What city were you born in?",
        "What was the name of your primary school?",
        "What is your mother’s maiden name?",
        "What was your childhood nickname?",
        "What was the make of your first car?",
    };

    private readonly string _filePath;
    private UserAccount? _account;
    private int _failedAttempts;
    private DateTime? _lockedUntil;
    private DateTime? _wentToBackgroundAt;

    // Forgot-password progress
    private bool _recoveryFound;
    private bool _recoveryVerified;

    public event Action? Changed;

    // Loads the saved account. The user is never logged in at start-up.
    public AuthService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "pebble-account.json");
        Load();

        // Never remember a login: every time the app opens, the user must log in
        // (or register, on the very first launch).
        IsLoggedIn = false;
    }

    // True when an account has been registered on this device.
    public bool HasAccount => _account is not null;
    // True while the user is logged in.
    public bool IsLoggedIn { get; private set; }

    // The user's full name (empty if no account).
    public string FullName => _account?.FullName ?? "";
    // The user's username (empty if no account).
    public string Username => _account?.Username ?? "";
    // The user's email (empty if no account).
    public string Email => _account?.Email ?? "";

    public string FirstName
    {
        get
        {
            var first = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            return string.IsNullOrEmpty(first) ? "there" : first;
        }
    }

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => "P",
                1 => parts[0][..1].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}",
            };
        }
    }

    // ================= Register =================

    /// <summary>Creates the account. Returns an error message, or null when OK. Does not log in.</summary>
    public string? Register(string fullName, string email, string username, string password,
                            string confirmPassword, string securityQuestion, string securityAnswer)
    {
        if (HasAccount) return "An account already exists on this device. Please log in.";

        fullName = (fullName ?? "").Trim();
        email = (email ?? "").Trim();
        username = (username ?? "").Trim();

        if (fullName.Length < 2) return "Enter your full name.";
        if (ValidateEmail(email) is string emailError) return emailError;
        if (ValidateUsername(username) is string userError) return userError;
        if (ValidatePassword(password) is string passError) return passError;
        if (password != confirmPassword) return "The two passwords don’t match.";
        if (!SecurityQuestions.Contains(securityQuestion)) return "Choose a security question.";
        if (NormaliseAnswer(securityAnswer).Length < 2) return "Enter an answer to your security question.";

        var (passHash, passSalt) = HashNew(password);
        var (answerHash, answerSalt) = HashNew(NormaliseAnswer(securityAnswer));

        _account = new UserAccount
        {
            FullName = fullName,
            Email = email,
            Username = username,
            PasswordHash = passHash,
            PasswordSalt = passSalt,
            SecurityQuestion = securityQuestion,
            AnswerHash = answerHash,
            AnswerSalt = answerSalt,
        };
        Save();
        Changed?.Invoke();
        return null;
    }

    // ================= Login / logout =================

    /// <summary>Returns an error message, or null when logged in.</summary>
    public string? Login(string username, string password)
    {
        if (_account is null) return "No account found on this device. Please register first.";
        if (LockMessage() is string locked) return locked;

        var userOk = string.Equals((username ?? "").Trim(), _account.Username, StringComparison.OrdinalIgnoreCase);
        var passOk = Verify(password ?? "", _account.PasswordHash, _account.PasswordSalt);

        if (!userOk || !passOk)
        {
            RegisterFailure();
            return LockMessage() ?? $"Incorrect username or password. {MaxAttempts - _failedAttempts} attempts left.";
        }

        _failedAttempts = 0;
        IsLoggedIn = true;
        Changed?.Invoke();
        return null;
    }

    // Logs the user out and tells the screens to show the Login page.
    public void Logout()
    {
        IsLoggedIn = false;
        Changed?.Invoke();
    }

    // ================= Lock when the app is left =================

    /// <summary>Called when the app goes to the background (Home button, switching apps).</summary>
    public void AppWentToBackground() => _wentToBackgroundAt = DateTime.UtcNow;

    /// <summary>
    /// Called when the app comes back. If it was away for more than 30 seconds,
    /// log out so the Login page is shown again — like a banking app.
    /// </summary>
    public void AppCameBack()
    {
        if (IsLoggedIn && _wentToBackgroundAt is DateTime left && DateTime.UtcNow - left > BackgroundLock)
            Logout();
        _wentToBackgroundAt = null;
    }

    // ================= Forgot username / password =================

    /// <summary>Step 1: find the account by username or email. Returns an error, or null when found.</summary>
    public string? StartRecovery(string usernameOrEmail)
    {
        _recoveryFound = false;
        _recoveryVerified = false;
        if (_account is null) return "No account found on this device. Please register first.";

        var value = (usernameOrEmail ?? "").Trim();
        if (value.Length == 0) return "Enter your email address or username.";

        var match = value.Equals(_account.Email, StringComparison.OrdinalIgnoreCase) ||
                    value.Equals(_account.Username, StringComparison.OrdinalIgnoreCase);
        if (!match) return "We couldn’t find an account with that email or username.";

        _recoveryFound = true;
        return null;
    }

    /// <summary>The question to show in step 2.</summary>
    public string RecoveryQuestion => _recoveryFound ? _account?.SecurityQuestion ?? "" : "";

    /// <summary>Step 2: check the security answer. Returns an error, or null when correct.</summary>
    public string? VerifyRecoveryAnswer(string answer)
    {
        if (_account is null || !_recoveryFound) return "Start again by entering your email or username.";
        if (LockMessage() is string locked) return locked;

        if (!Verify(NormaliseAnswer(answer), _account.AnswerHash, _account.AnswerSalt))
        {
            RegisterFailure();
            return LockMessage() ?? $"That answer doesn’t match. {MaxAttempts - _failedAttempts} attempts left.";
        }

        _failedAttempts = 0;
        _recoveryVerified = true;
        return null;
    }

    /// <summary>Step 3: set a new username and password. Returns an error, or null when saved.</summary>
    public string? ResetCredentials(string newUsername, string newPassword, string confirmPassword)
    {
        if (_account is null || !_recoveryVerified) return "Please answer your security question first.";

        newUsername = (newUsername ?? "").Trim();
        if (ValidateUsername(newUsername) is string userError) return userError;
        if (ValidatePassword(newPassword) is string passError) return passError;
        if (newPassword != confirmPassword) return "The two passwords don’t match.";
        if (Verify(newPassword, _account.PasswordHash, _account.PasswordSalt))
            return "Choose a password you haven’t used before.";

        var (hash, salt) = HashNew(newPassword);
        _account.Username = newUsername;
        _account.PasswordHash = hash;
        _account.PasswordSalt = salt;
        _account.PasswordChangedAt = DateTime.Now;

        _recoveryFound = false;
        _recoveryVerified = false;
        _failedAttempts = 0;
        _lockedUntil = null;
        Save();
        Changed?.Invoke();
        return null;
    }

    // Forgets any recovery progress (used when the user cancels).
    public void CancelRecovery()
    {
        _recoveryFound = false;
        _recoveryVerified = false;
    }

    // ================= Validation =================

    // Checks a username; returns an error message or null when valid.
    public static string? ValidateUsername(string username)
    {
        if (username.Length < 3 || username.Length > 20) return "Username must be 3–20 characters.";
        if (!Regex.IsMatch(username, "^[A-Za-z0-9_.]+$")) return "Username can only use letters, numbers, dots and underscores.";
        return null;
    }

    // Checks a password (8+ characters, a letter and a number); returns an error or null.
    public static string? ValidatePassword(string password)
    {
        password ??= "";
        if (password.Length < 8) return "Password must be at least 8 characters.";
        if (!password.Any(char.IsLetter)) return "Password must include at least one letter.";
        if (!password.Any(char.IsDigit)) return "Password must include at least one number.";
        return null;
    }

    // Checks the email looks valid; returns an error or null.
    public static string? ValidateEmail(string email) =>
        Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? null : "Enter a valid email address.";

    // ================= Helpers =================

    // Returns a "try again later" message while login is locked, otherwise null.
    private string? LockMessage()
    {
        if (_lockedUntil is DateTime until && until > DateTime.Now)
            return $"Too many attempts. Try again in {(int)Math.Ceiling((until - DateTime.Now).TotalSeconds)} seconds.";
        if (_lockedUntil is not null)
        {
            _lockedUntil = null;
            _failedAttempts = 0;
        }
        return null;
    }

    // Counts a wrong attempt and locks login after too many.
    private void RegisterFailure()
    {
        _failedAttempts++;
        if (_failedAttempts >= MaxAttempts)
            _lockedUntil = DateTime.Now.Add(LockTime);
    }

    // Makes security answers case-insensitive and ignores extra spaces.
    private static string NormaliseAnswer(string? answer) =>
        Regex.Replace((answer ?? "").Trim().ToLowerInvariant(), @"\s+", " ");

    // Hashes a secret with a new random salt. Returns the hash and salt (Base64).
    private static (string Hash, string Salt) HashNew(string secret)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return (Convert.ToBase64String(Derive(secret, salt)), Convert.ToBase64String(salt));
    }

    // Checks a secret against a stored hash and salt (in fixed time, to resist timing attacks).
    private static bool Verify(string secret, string hash, string salt)
    {
        try
        {
            var expected = Convert.FromBase64String(hash);
            var actual = Derive(secret, Convert.FromBase64String(salt));
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch
        {
            return false;
        }
    }

    // Runs PBKDF2-SHA256 to turn a secret and salt into a 32-byte hash.
    private static byte[] Derive(string secret, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(secret), salt, Iterations, HashAlgorithmName.SHA256, 32);

    // Reads the account from the JSON file (no account if missing or unreadable).
    private void Load()
    {
        try
        {
            if (File.Exists(_filePath))
                _account = JsonSerializer.Deserialize<UserAccount>(File.ReadAllText(_filePath));
        }
        catch
        {
            _account = null;
        }
    }

    // Writes the account to the JSON file.
    private void Save()
    {
        try
        {
            File.WriteAllText(_filePath, JsonSerializer.Serialize(_account, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // best-effort
        }
    }
}
