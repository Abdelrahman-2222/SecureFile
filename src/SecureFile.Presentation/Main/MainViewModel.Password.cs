using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using SecureFile.Core.Passwords;
using SecureFile.Presentation.Passwords;

namespace SecureFile.Presentation.Main;

/// <summary>The password and confirmation the user types, their strength and match texts, and the checks before an operation.</summary>
/// <remarks>A part of <see cref="MainViewModel"/> in its own file, only to keep each file small.</remarks>
public sealed partial class MainViewModel
{
    /// <summary>The prompt for the password of a file that is already encrypted (the hint and the guidance line).</summary>
    private const string EnterExistingPasswordText = "Enter the password that was used to encrypt this file.";

    /// <summary>The prompt to type a new password a second time (the line under the confirm box and the guidance line).</summary>
    private const string ConfirmAgainText = "Type the password again to confirm it.";

    /// <summary>Gets a value indicating whether the password and its confirmation are the same (and not empty).</summary>
    public bool PasswordsMatch => Password.Length > 0 && string.Equals(Password, ConfirmPassword, StringComparison.Ordinal);

    /// <summary>Gets the note under the password box: a warning when a password is being chosen, a reminder when decrypting.</summary>
    /// <remarks>
    /// "If you forget this password…" matters when the user creates a password (encrypting). For a file that is already
    /// encrypted the user is entering an old password, so the note says which one instead.
    /// </remarks>
    public string PasswordHint => IsDecrypting
        ? EnterExistingPasswordText
        : "If you forget this password, the file cannot be recovered. Nobody can reset it.";

    /// <summary>Gets or sets the password typed by the user. Spaces count as characters and are never trimmed.</summary>
    /// <remarks>
    /// A plain <see cref="string"/>: WPF's <c>PasswordBox</c> hands its text over as a string anyway, and the Core API
    /// takes one (PROJECT_PLAN §5.2 lists the copies we cannot wipe). The window sets it from code-behind, because
    /// <c>PasswordBox.Password</c> cannot be data-bound on purpose.
    /// </remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Strength), nameof(StrengthText), nameof(StrengthPercent), nameof(PasswordMatchText), nameof(PasswordsMatch), nameof(IsPasswordMismatch))]
    [NotifyCanExecuteChangedFor(nameof(EncryptCommand), nameof(DecryptCommand), nameof(RunPrimaryCommand))]
    public partial string Password { get; set; } = string.Empty;

    /// <summary>Gets or sets the password typed a second time; it is only checked when encrypting (a typo there loses the file for good).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordMatchText), nameof(PasswordsMatch), nameof(IsPasswordMismatch))]
    [NotifyCanExecuteChangedFor(nameof(EncryptCommand), nameof(RunPrimaryCommand))]
    public partial string ConfirmPassword { get; set; } = string.Empty;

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

    /// <summary>Gets a value indicating whether a confirmation was started and differs from the password (the window colours the line red).</summary>
    public bool IsPasswordMismatch => ConfirmPassword.Length > 0 && !PasswordsMatch;

    /// <summary>Keeps the guidance line in step with the typed password.</summary>
    /// <param name="value">The new password (unused: the properties are read).</param>
    partial void OnPasswordChanged(string value)
    {
        RefreshGuidance();
    }

    /// <summary>Keeps the guidance line in step with the typed confirmation.</summary>
    /// <param name="value">The new confirmation (unused: the properties are read).</param>
    partial void OnConfirmPasswordChanged(string value)
    {
        RefreshGuidance();
    }

    /// <summary>Fails the action with a message when the password cannot be used.</summary>
    /// <returns><see langword="true"/> when the password was refused and the action must stop.</returns>
    private bool RejectUnusablePassword()
    {
        if (PasswordRules.IsEncodable(Password))
        {
            return false;
        }

        State = MainViewState.Failed;
        StatusMessage = PasswordRules.UnusableCharacterMessage;
        return true;
    }

    /// <summary>Fails the action when a password chosen for encryption is too short or was not typed the same twice.</summary>
    /// <returns><see langword="true"/> when the password was refused and the action must stop.</returns>
    /// <remarks>
    /// Only for encryption: a file's password may come from elsewhere, so Decrypt accepts any password. A mismatch is
    /// refused because a typo here would make the file impossible to open, and nobody can reset the password.
    /// </remarks>
    private bool RejectUnacceptableNewPassword()
    {
        if (Password.Length < PasswordStrengthEvaluator.MinimumLength)
        {
            State = MainViewState.Failed;
            StatusMessage = PasswordRules.TooShortMessage;
            return true;
        }

        if (!string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
        {
            State = MainViewState.Failed;
            StatusMessage = "The two passwords are not the same. Type the password again in both boxes.";
            return true;
        }

        return false;
    }
}
