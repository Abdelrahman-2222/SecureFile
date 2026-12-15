namespace SecureFile.TestSupport;

/// <summary>
/// Leaves out the backup copies an antivirus writes next to our temp files, so "nothing was left behind" checks only
/// what SecureFile itself wrote.
/// </summary>
/// <remarks>
/// <para>
/// Kaspersky's System Watcher treats a program that encrypts many files quickly as possible ransomware. It copies a
/// file the program is writing, so it can roll it back, as <c>.~OUTPUT.BIN.1C06A6B8.SECUREFILE-TMP.tmp</c>: our temp
/// name in upper case with <c>.tmp</c> added. That made about one full test run in two fail on a PC with Kaspersky.
/// </para>
/// <para>
/// Only that exact shape is left out. SecureFile's own temp files end in lower-case <c>.securefile-tmp</c> with nothing
/// after it, so a temp file the app really left behind still fails the test.
/// </para>
/// <para>
/// Shared as a linked file (see the test projects), because the Core and integration tests have no common project.
/// </para>
/// </remarks>
internal static class AntivirusBackupCopies
{
    /// <summary>The ending of an antivirus backup copy of one of our temp files.</summary>
    private const string BackupCopyEnding = ".SECUREFILE-TMP.tmp";

    /// <summary>How many times deleting a test folder is tried before it is left for the system to clean.</summary>
    private const int DeleteAttempts = 5;

    /// <summary>Tells whether a file name is an antivirus backup copy of one of our temp files.</summary>
    /// <param name="fileName">A file name without its folder.</param>
    /// <returns><see langword="true"/> for the antivirus copy; <see langword="false"/> for every file SecureFile writes.</returns>
    public static bool IsBackupCopy(string fileName)
    {
        return fileName.EndsWith(BackupCopyEnding, StringComparison.Ordinal);
    }

    /// <summary>Lists the files in a folder, without antivirus backup copies.</summary>
    /// <param name="folder">The test folder.</param>
    /// <param name="searchPattern">A file name pattern such as <c>.~*</c>; all files by default.</param>
    /// <returns>The files SecureFile or the test wrote.</returns>
    public static FileInfo[] FilesIn(DirectoryInfo folder, string searchPattern = "*")
    {
        return [.. folder.GetFiles(searchPattern).Where(file => !IsBackupCopy(file.Name))];
    }

    /// <summary>Deletes a test folder; when the antivirus still holds a copy, tries again and then leaves it.</summary>
    /// <param name="folder">The test folder.</param>
    /// <remarks>
    /// The antivirus can keep its copy open for a moment after the test, and the delete then fails with an
    /// <see cref="IOException"/>. That said nothing about the code under test, but failed the test anyway. A folder that
    /// still cannot be deleted stays in the temp folder, which the system cleans.
    /// </remarks>
    public static void DeleteFolder(DirectoryInfo folder)
    {
        for (int attempt = 1; attempt <= DeleteAttempts; attempt++)
        {
            try
            {
                folder.Delete(recursive: true);
                return;
            }
            catch (IOException) when (attempt < DeleteAttempts)
            {
                Thread.Sleep(TimeSpan.FromMilliseconds(100 * attempt));
            }
            catch (IOException)
            {
                return; // the last attempt failed: leave the folder rather than fail a test that passed
            }
        }
    }
}
