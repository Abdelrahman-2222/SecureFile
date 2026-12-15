using SecureFile.Core.Cryptography;
using SecureFile.Core.Files;

namespace SecureFile.Presentation.Files;

/// <summary>
/// Names the result file when the user did not choose one, and tells whether a result would replace its input.
/// </summary>
/// <remarks>
/// One copy for every front end: the windows and the command line used to have their own, line for line the same, so a
/// change to one could have made them name files differently. <c>report.pdf</c> becomes <c>report.pdf.enc</c> and back.
/// </remarks>
public static class OutputPaths
{
    /// <summary>The ending added to a decrypted file's name when the encrypted file does not end in <c>.enc</c>.</summary>
    private const string DecryptedEnding = ".decrypted";

    /// <summary>Suggests <c>report.pdf.enc</c> next to <c>report.pdf</c>.</summary>
    /// <param name="inputPath">The file to encrypt.</param>
    /// <returns>The suggested output path.</returns>
    public static string SuggestEncrypted(string inputPath)
    {
        return inputPath + EncryptedFileFormat.FileExtension;
    }

    /// <summary>
    /// Suggests <c>report.pdf</c> next to <c>report.pdf.enc</c>; a file without the <c>.enc</c> ending gets
    /// <c>.decrypted</c> added, so the suggestion never names the input itself.
    /// </summary>
    /// <param name="inputPath">The file to decrypt.</param>
    /// <returns>The suggested output path.</returns>
    public static string SuggestDecrypted(string inputPath)
    {
        string fileName = Path.GetFileName(inputPath);
        bool hasEncryptedEnding = fileName.Length > EncryptedFileFormat.FileExtension.Length
            && fileName.EndsWith(EncryptedFileFormat.FileExtension, StringComparison.OrdinalIgnoreCase);

        return hasEncryptedEnding
            ? inputPath[..^EncryptedFileFormat.FileExtension.Length]
            : inputPath + DecryptedEnding;
    }

    /// <summary>Tells whether writing <paramref name="output"/> would replace <paramref name="input"/>.</summary>
    /// <param name="input">The chosen file.</param>
    /// <param name="output">Where the result would go.</param>
    /// <returns><see langword="true"/> when both lead to the same file.</returns>
    /// <exception cref="IOException">A path holds a link loop.</exception>
    /// <remarks>
    /// Uses Core's own check (links, case and Unicode aliases), so a path Core would refuse is refused first with a
    /// plain message instead of an unexpected <see cref="ArgumentException"/> (reviews VM-2 and CLI-1).
    /// </remarks>
    public static bool IsSameFile(string input, string output)
    {
        return FileIdentity.AreSameFile(Path.GetFullPath(input), Path.GetFullPath(output));
    }
}
