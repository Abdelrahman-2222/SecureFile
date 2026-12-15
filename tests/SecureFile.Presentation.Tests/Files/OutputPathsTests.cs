using SecureFile.Presentation.Files;

namespace SecureFile.Presentation.Tests.Files;

/// <summary>Tests for <see cref="OutputPaths"/>: the suggested result names and the same-file check every front end uses.</summary>
public sealed class OutputPathsTests
{
    [Fact]
    public void SuggestEncrypted_AddsDotEnc()
    {
        Assert.Equal(Path.Combine("d", "report.pdf.enc"), OutputPaths.SuggestEncrypted(Path.Combine("d", "report.pdf")));
    }

    [Theory]
    [InlineData("report.pdf.enc", "report.pdf")]
    [InlineData("report.pdf.ENC", "report.pdf")]
    [InlineData("report.bin", "report.bin.decrypted")] // never suggests the input itself
    [InlineData(".enc", ".enc.decrypted")]              // nothing would be left of the name
    public void SuggestDecrypted_RemovesDotEncOrAddsDecrypted(string inputName, string expectedName)
    {
        Assert.Equal(Path.Combine("d", expectedName), OutputPaths.SuggestDecrypted(Path.Combine("d", inputName)));
    }

    [Fact]
    public void SuggestDecrypted_FolderEndsInDotEnc_KeepsTheFolder()
    {
        // Only the file's own name is looked at, so a folder called "x.enc" is never cut.
        Assert.Equal(Path.Combine("x.enc", "a.bin.decrypted"), OutputPaths.SuggestDecrypted(Path.Combine("x.enc", "a.bin")));
    }

    [Fact]
    public void IsSameFile_IgnoresCaseAndTheWayThePathIsWritten()
    {
        string full = Path.GetFullPath("Data.txt");

        Assert.True(OutputPaths.IsSameFile("Data.txt", full.ToUpperInvariant()));
        Assert.True(OutputPaths.IsSameFile(Path.Combine(".", "Data.txt"), "Data.txt"));
        Assert.False(OutputPaths.IsSameFile("Data.txt", "Data.txt.enc"));
    }
}
