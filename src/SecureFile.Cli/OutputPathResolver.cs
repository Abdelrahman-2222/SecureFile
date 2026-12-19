using SecureFile.Presentation.Files;

namespace SecureFile.Cli;

/// <summary>Chooses the result file name when the user did not give one.</summary>
/// <remarks>The same naming as the windows (<see cref="OutputPaths"/>): <c>report.pdf</c> becomes <c>report.pdf.enc</c> and back.</remarks>
internal static class OutputPathResolver
{
    /// <summary>Gives the result path for a command.</summary>
    /// <param name="command">Encrypt or decrypt.</param>
    /// <param name="inputPath">The file the user chose.</param>
    /// <param name="chosenOutput">The path from <c>--output</c>, or <see langword="null"/>.</param>
    /// <returns>The path the result will be written to.</returns>
    public static string Resolve(CliCommand command, string inputPath, string? chosenOutput)
    {
        if (chosenOutput is not null)
        {
            return chosenOutput;
        }

        return command == CliCommand.Encrypt ? OutputPaths.SuggestEncrypted(inputPath) : OutputPaths.SuggestDecrypted(inputPath);
    }
}
