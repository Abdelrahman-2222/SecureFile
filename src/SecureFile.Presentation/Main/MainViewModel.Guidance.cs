using System.Globalization;
using SecureFile.Core.Cryptography;
using SecureFile.Core.Files;
using SecureFile.Core.Passwords;

namespace SecureFile.Presentation.Main;

/// <summary>The texts of the status line: guidance for the chosen file and the success message.</summary>
/// <remarks>A part of <see cref="MainViewModel"/> in its own file, only to keep each file small.</remarks>
public sealed partial class MainViewModel
{
    /// <summary>
    /// Tells the user the next step for the chosen file, from what is typed so far: the line under the buttons while
    /// nothing is running or finished.
    /// </summary>
    /// <returns>The sentence to show.</returns>
    /// <remarks>
    /// It follows the password and confirmation, so it never says "enter the password" when one is already typed but
    /// not yet acceptable (too short, not confirmed, not the same).
    /// </remarks>
    private string GuidanceMessage()
    {
        if (SelectedFile is null)
        {
            return NoFileGuidance;
        }

        if (!SelectedFile.IsEncrypted && HasEncryptedName(SelectedFile))
        {
            return "This file ends in .enc but is not a valid SecureFile file: it may be damaged or made by another program. You can still try Decrypt to see what is wrong.";
        }

        return SelectedFile.IsEncrypted ? DecryptGuidance() : EncryptGuidance();
    }

    /// <summary>The next step when an encrypted file is chosen.</summary>
    /// <returns>The sentence to show.</returns>
    private string DecryptGuidance()
    {
        return Password.Length == 0
            ? "Enter the password that was used to encrypt this file."
            : "Ready. Choose Decrypt file.";
    }

    /// <summary>The next step when a normal file is chosen: a password, its length, its confirmation, then go.</summary>
    /// <returns>The sentence to show.</returns>
    private string EncryptGuidance()
    {
        if (Password.Length == 0)
        {
            return string.Create(CultureInfo.CurrentCulture, $"Enter a password of at least {PasswordStrengthEvaluator.MinimumLength} characters.");
        }

        if (Password.Length < PasswordStrengthEvaluator.MinimumLength)
        {
            return string.Create(CultureInfo.CurrentCulture, $"The password is too short: use at least {PasswordStrengthEvaluator.MinimumLength} characters.");
        }

        if (ConfirmPassword.Length == 0)
        {
            return "Type the password again to confirm it.";
        }

        return PasswordsMatch ? ReadyToEncryptGuidance() : "The two passwords are not the same yet.";
    }

    /// <summary>The "go" line, which admits a weak password instead of a plain "Ready".</summary>
    /// <returns>The sentence to show.</returns>
    /// <remarks>
    /// A weak password is allowed on purpose (only the minimum length is a rule; the meter is advice), but a red warning
    /// next to a plain "Ready" looked contradictory. The line now says both: it is weak, and encrypting is still possible.
    /// </remarks>
    private string ReadyToEncryptGuidance()
    {
        return Strength == PasswordStrength.Weak
            ? "The password is weak. You can still choose Encrypt file, but a few unrelated words would be safer."
            : "Ready. Choose Encrypt file.";
    }

    /// <summary>
    /// While a file is chosen and nothing is running, rewrites the guidance line; typing also clears an old error, which
    /// the user is now fixing.
    /// </summary>
    /// <remarks>
    /// Not while working, and not after a success (the result stays until a new file is chosen, and the program clears
    /// the passwords itself then).
    /// </remarks>
    private void RefreshGuidance()
    {
        if (SelectedFile is null || State is not (MainViewState.FileSelected or MainViewState.Failed))
        {
            return;
        }

        State = MainViewState.FileSelected;
        StatusMessage = GuidanceMessage();
    }

    /// <summary>Tells whether the file's name ends in <c>.enc</c>, whatever its content.</summary>
    /// <param name="file">The chosen file.</param>
    /// <returns><see langword="true"/> when the name ends in <c>.enc</c>.</returns>
    private static bool HasEncryptedName(FileDetails file)
    {
        return file.Name.EndsWith(EncryptedFileFormat.FileExtension, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The success message: the result's name and folder, and after encryption a reminder that the unencrypted original
    /// is still on the disk (review item 25).
    /// </summary>
    /// <param name="encrypt">Whether the operation was encryption.</param>
    /// <param name="inputName">The original file's name.</param>
    /// <param name="outputPath">The file that was written.</param>
    /// <returns>The message to show.</returns>
    /// <remarks>
    /// "Your original file was not changed" was true but read by some as "it is safe now"; the new text says plainly
    /// that the readable original is still there. Only the folder's name is shown, not its full path, so the banner
    /// stays short; Open folder shows the rest.
    /// </remarks>
    internal static string SuccessMessage(bool encrypt, string inputName, string outputPath)
    {
        string outputName = Path.GetFileName(outputPath);
        string folder = FolderName(outputPath);
        return encrypt
            ? $"Encrypted copy saved as \"{outputName}\" in the folder \"{folder}\". The unencrypted original \"{inputName}\" is still there: delete it yourself if only the encrypted copy should remain."
            : $"Decrypted file saved as \"{outputName}\" in the folder \"{folder}\".";
    }

    /// <summary>The name of the folder that holds <paramref name="filePath"/>, or the drive (such as <c>C:\</c>) at the top.</summary>
    /// <param name="filePath">A full file path.</param>
    /// <returns>The folder's own name.</returns>
    private static string FolderName(string filePath)
    {
        string folder = Path.GetDirectoryName(filePath) ?? filePath;
        string name = Path.GetFileName(folder);
        return name.Length > 0 ? name : folder;
    }

    /// <summary>Shows an extension for people: <c>.pdf</c>, or "no extension".</summary>
    /// <param name="extension">The extension including the dot, or an empty string.</param>
    /// <returns>The text to show.</returns>
    private static string ExtensionText(string extension)
    {
        return extension.Length == 0 ? "no extension" : extension;
    }
}
