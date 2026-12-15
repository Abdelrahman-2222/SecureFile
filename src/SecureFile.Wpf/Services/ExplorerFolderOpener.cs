using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using SecureFile.Presentation.Dialogs;

namespace SecureFile.Wpf.Services;

/// <summary>Shows a file in Windows File Explorer with the file selected.</summary>
/// <remarks>
/// <b>Security:</b> the path goes in as one quoted argument of <c>explorer.exe</c> (<c>/select,"path"</c>), never
/// through a shell, so a file name cannot add commands. Explorer only displays; it does not run the file.
/// </remarks>
internal sealed class ExplorerFolderOpener : IFolderOpener
{
    /// <inheritdoc />
    /// <remarks>
    /// <see langword="true"/> means only that Explorer was started: <c>explorer.exe</c> exits with code 1 even when it
    /// succeeded, so its exit code is not used. The argument is built as one string because Explorer wants the exact
    /// form <c>/select,"path"</c>, which <see cref="ProcessStartInfo.ArgumentList"/> would quote differently. Starting
    /// Explorer does not wait for it, so the answer is a completed task.
    /// </remarks>
    public Task<bool> OpenContainingFolderAsync(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);
        return Task.FromResult(StartExplorer(filePath));
    }

    /// <summary>Gets the full path of Explorer in the Windows folder.</summary>
    /// <remarks>A bare <c>explorer.exe</c> is searched for in the current folder and on PATH first, so a planted copy could run instead (CWE-427).</remarks>
    private static string ExplorerPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");

    /// <summary>Starts Explorer with the file selected.</summary>
    /// <param name="filePath">The full path of the file.</param>
    /// <returns><see langword="true"/> when Explorer was started.</returns>
    private static bool StartExplorer(string filePath)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(ExplorerPath, $"/select,\"{filePath}\"") { UseShellExecute = false });
            return process is not null;
        }
        catch (Win32Exception)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }
}
