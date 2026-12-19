using System.Globalization;
using System.Text;
using SecureFile.Core.Passwords;

namespace SecureFile.Presentation.Passwords;

/// <summary>The password checks and messages that every front end shows the same way.</summary>
/// <remarks>
/// The windows and the command line used to keep their own copies of the check and the two messages, word for word;
/// one copy keeps them from drifting apart.
/// </remarks>
public static class PasswordRules
{
    /// <summary>The message for a password that cannot be turned into UTF-8.</summary>
    public const string UnusableCharacterMessage = "The password contains a character that can't be used. Please type it again.";

    /// <summary>Gets the message for a new password shorter than <see cref="PasswordStrengthEvaluator.MinimumLength"/>.</summary>
    public static string TooShortMessage => string.Create(
        CultureInfo.CurrentCulture, $"The password is too short. Use at least {PasswordStrengthEvaluator.MinimumLength} characters.");

    /// <summary>Checks that the password can be turned into UTF-8 (a lone surrogate, for example from a bad paste, cannot).</summary>
    /// <param name="password">The typed password.</param>
    /// <returns><see langword="true"/> when Core will accept the password.</returns>
    /// <remarks>
    /// Core refuses such a password with an <see cref="ArgumentException"/> (a programming error). A user can reach it
    /// by pasting, so the front ends check first and show a message instead of the unexpected-error dialog.
    /// </remarks>
    public static bool IsEncodable(string password)
    {
        try
        {
            // Stryker disable once Boolean : the BOM flag only affects GetPreamble, never GetByteCount; equivalent mutant
            _ = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetByteCount(password);
            return true;
        }
        catch (EncoderFallbackException)
        {
            return false;
        }
    }
}
