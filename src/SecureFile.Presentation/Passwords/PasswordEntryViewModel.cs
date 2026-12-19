using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using SecureFile.Core.Passwords;

namespace SecureFile.Presentation.Passwords;

/// <summary>The two password boxes: what is typed, how strong it is, whether both are the same, and why it would be refused.</summary>
/// <remarks>
/// Split from <see cref="Main.MainViewModel"/> because it is a job of its own: nothing here knows about files, dialogs or
/// the state of the window. It takes no services, so the owner simply creates it (there is nothing to replace in a test),
/// and it never calls the owner: the owner listens to <c>PropertyChanged</c>.
/// </remarks>
public sealed partial class PasswordEntryViewModel : ObservableObject
{
    /// <summary>The prompt to type a new password a second time (the line under the confirm box and the guidance line).</summary>
    private const string ConfirmAgainText = "Type the password again to confirm it.";

    /// <summary>Gets or sets the password typed by the user. Spaces count as characters and are never trimmed.</summary>
    /// <remarks>
    /// A plain <see cref="string"/>: WPF's <c>PasswordBox</c> hands its text over as a string anyway, and the Core API
    /// takes one (PROJECT_PLAN §5.2 lists the copies we cannot wipe). The window sets it from code-behind, because
    /// <c>PasswordBox.Password</c> cannot be data-bound on purpose.
    /// </remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Strength), nameof(StrengthText), nameof(StrengthPercent), nameof(PasswordMatchText), nameof(PasswordsMatch), nameof(IsPasswordMismatch))]
    public partial string Password { get; set; } = string.Empty;

    /// <summary>Gets or sets the password typed a second time; it is only checked when encrypting (a typo there loses the file for good).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordMatchText), nameof(PasswordsMatch), nameof(IsPasswordMismatch))]
    public partial string ConfirmPassword { get; set; } = string.Empty;

    /// <summary>Gets a value indicating whether the password and its confirmation are the same (and not empty).</summary>
    public bool PasswordsMatch => Password.Length > 0 && string.Equals(Password, ConfirmPassword, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether a confirmation was started and differs from the password (the window colours the line red).</summary>
    public bool IsPasswordMismatch => ConfirmPassword.Length > 0 && !PasswordsMatch;

    /// <summary>Gets the rating of the typed password (advice; only "too short" is enforced, and only when encrypting).</summary>
    public PasswordStrength Strength => PasswordStrengthEvaluator.Evaluate(Password);

    /// <summary>Gets the strength as a bar fill from 0 to 100 for the window.</summary>
    public int StrengthPercent => Strength switch
    {
        PasswordStrength.Empty => 0,
        PasswordStrength.TooShort => 15,
        PasswordStrength.Weak => 35,
        PasswordStrength.Fair => 65,
        _ => 100,
    };

    /// <summary>Gets the sentence that goes with the strength bar; empty while nothing is typed.</summary>
    public string StrengthText => Strength switch
    {
        PasswordStrength.Empty => string.Empty,
        PasswordStrength.TooShort => string.Create(CultureInfo.CurrentCulture, $"Too short: use at least {PasswordStrengthEvaluator.MinimumLength} characters."),
        PasswordStrength.Weak => "Weak: avoid repeats, sequences and common words. A few unrelated words are safer.",
        PasswordStrength.Fair => "Fair.",
        _ => "Strong.",
    };

    /// <summary>Gets the line under the confirm box: "match", "don't match", or a prompt to type it again; empty while there is nothing to say.</summary>
    public string PasswordMatchText => ConfirmPassword.Length > 0
        ? (PasswordsMatch ? "Passwords match." : "Passwords don't match yet.")
        : Password.Length >= PasswordStrengthEvaluator.MinimumLength ? ConfirmAgainText : string.Empty;

    /// <summary>Empties both boxes, so a password does not stay on screen or in the window after it was used.</summary>
    public void Clear()
    {
        Password = string.Empty;
        ConfirmPassword = string.Empty;
    }

    /// <summary>Tells whether the password can be used for a new encrypted file: long enough and typed the same twice.</summary>
    /// <returns><see langword="true"/> when Encrypt may use it.</returns>
    /// <remarks>A method, not a property: no window binds to it, so it needs no change notification.</remarks>
    public bool IsAcceptableAsNew()
    {
        return Password.Length >= PasswordStrengthEvaluator.MinimumLength && PasswordsMatch;
    }

    /// <summary>Explains why the typed password cannot be used, when it cannot.</summary>
    /// <param name="isNewPassword"><see langword="true"/> when the password is being chosen (encrypting).</param>
    /// <returns>The message to show, or <see langword="null"/> when the password can be used.</returns>
    /// <remarks>
    /// Length and confirmation count only for a new password: a file's password may come from elsewhere, so decrypting
    /// accepts any. A mismatch is refused because a typo here would make the file impossible to open, and nobody can
    /// reset the password.
    /// </remarks>
    public string? FindProblem(bool isNewPassword)
    {
        if (!PasswordRules.IsEncodable(Password))
        {
            return PasswordRules.UnusableCharacterMessage;
        }

        if (!isNewPassword || IsAcceptableAsNew())
        {
            return null;
        }

        return Password.Length < PasswordStrengthEvaluator.MinimumLength
            ? PasswordRules.TooShortMessage
            : "The two passwords are not the same. Type the password again in both boxes.";
    }

    /// <summary>The next step while a new password is being chosen: a password, its length, its confirmation, then go.</summary>
    /// <returns>The sentence for the status line.</returns>
    public string NewPasswordGuidance()
    {
        if (Password.Length == 0)
        {
            return string.Create(CultureInfo.CurrentCulture, $"Enter a password of at least {PasswordStrengthEvaluator.MinimumLength} characters.");
        }

        if (Password.Length < PasswordStrengthEvaluator.MinimumLength)
        {
            return PasswordRules.TooShortMessage;
        }

        if (ConfirmPassword.Length == 0)
        {
            return ConfirmAgainText;
        }

        return PasswordsMatch ? ReadyGuidance() : "The two passwords are not the same yet.";
    }

    /// <summary>The "go" line, which admits a weak password instead of a plain "Ready".</summary>
    /// <returns>The sentence for the status line.</returns>
    /// <remarks>
    /// A weak password is allowed on purpose (only the minimum length is a rule; the meter is advice), but a red warning
    /// next to a plain "Ready" looked contradictory. The line now says both: it is weak, and encrypting is still possible.
    /// </remarks>
    private string ReadyGuidance()
    {
        return Strength == PasswordStrength.Weak
            ? "The password is weak. You can still choose Encrypt file, but a few unrelated words would be safer."
            : "Ready. Choose Encrypt file.";
    }
}
