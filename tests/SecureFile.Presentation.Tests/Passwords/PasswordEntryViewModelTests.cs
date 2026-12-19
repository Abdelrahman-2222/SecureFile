using SecureFile.Presentation.Passwords;

namespace SecureFile.Presentation.Tests.Passwords;

/// <summary>Tests for <see cref="PasswordEntryViewModel"/>: the two password boxes on their own, without a file or a window.</summary>
public sealed class PasswordEntryViewModelTests
{
    private const string GoodPassword = "blue river coffee lamp";

    private readonly PasswordEntryViewModel _entry = new();

    [Fact]
    public void StrengthAndMatchTexts_FollowWhatIsTyped()
    {
        Assert.Equal(string.Empty, _entry.StrengthText);
        Assert.Equal(string.Empty, _entry.PasswordMatchText);

        _entry.Password = "abc";
        Assert.Contains("Too short", _entry.StrengthText, StringComparison.Ordinal);
        Assert.Equal(15, _entry.StrengthPercent);

        _entry.Password = GoodPassword;
        Assert.Equal("Strong.", _entry.StrengthText);
        Assert.Equal(100, _entry.StrengthPercent);

        _entry.ConfirmPassword = "blue river";
        Assert.Contains("don't match", _entry.PasswordMatchText, StringComparison.Ordinal);
        _entry.ConfirmPassword = GoodPassword;
        Assert.Equal("Passwords match.", _entry.PasswordMatchText);
    }

    [Fact]
    public void StrengthText_WeakAndFair_GiveTheirSentences()
    {
        string commonWord = "Password1234";
        string mixedCharacters = "Hjkmnp7!x";

        _entry.Password = commonWord;
        string weak = _entry.StrengthText;
        _entry.Password = mixedCharacters;
        string fair = _entry.StrengthText;

        Assert.Equal("Weak: avoid repeats, sequences and common words. A few unrelated words are safer.", weak);
        Assert.Equal("Fair.", fair);
    }

    [Fact]
    public void PasswordsMatch_IsTrueOnlyWhenBothAreTheSameAndNotEmpty()
    {
        Assert.False(_entry.PasswordsMatch); // both empty is not a match

        _entry.Password = "blue river";
        Assert.False(_entry.PasswordsMatch);
        _entry.ConfirmPassword = "blue river";
        Assert.True(_entry.PasswordsMatch);
        _entry.ConfirmPassword = "Blue river";
        Assert.False(_entry.PasswordsMatch);
    }

    [Fact]
    public void PasswordMatchText_PromptsForTheConfirmationAndOnlyMismatchIsFlagged()
    {
        _entry.Password = "short";
        Assert.Equal(string.Empty, _entry.PasswordMatchText); // too short: the strength line speaks, not this one

        _entry.Password = GoodPassword;
        Assert.Equal("Type the password again to confirm it.", _entry.PasswordMatchText);
        Assert.False(_entry.IsPasswordMismatch); // a prompt is not an error

        _entry.ConfirmPassword = "blue";
        Assert.True(_entry.IsPasswordMismatch);
        _entry.ConfirmPassword = GoodPassword;
        Assert.False(_entry.IsPasswordMismatch);
        Assert.True(_entry.PasswordsMatch);
    }

    [Fact]
    public void FindProblem_NewPassword_NamesTheFirstRuleItBreaks()
    {
        _entry.Password = "short7!";
        _entry.ConfirmPassword = "short7!";
        Assert.Equal(PasswordRules.TooShortMessage, _entry.FindProblem(isNewPassword: true));

        _entry.Password = GoodPassword;
        Assert.Equal("The two passwords are not the same. Type the password again in both boxes.", _entry.FindProblem(isNewPassword: true));

        _entry.ConfirmPassword = GoodPassword;
        Assert.Null(_entry.FindProblem(isNewPassword: true));
    }

    [Fact]
    public void FindProblem_ExistingPassword_HasNoLengthOrConfirmationRule()
    {
        _entry.Password = "old";

        Assert.Null(_entry.FindProblem(isNewPassword: false));
    }

    [Fact]
    public void Clear_EmptiesBothBoxesAndTellsTheWindow()
    {
        _entry.Password = GoodPassword;
        _entry.ConfirmPassword = GoodPassword;
        var changed = new List<string?>();
        _entry.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        _entry.Clear();

        Assert.Equal(string.Empty, _entry.Password);
        Assert.Equal(string.Empty, _entry.ConfirmPassword);
        Assert.Contains(nameof(PasswordEntryViewModel.Password), changed);
        Assert.Contains(nameof(PasswordEntryViewModel.ConfirmPassword), changed);
        Assert.Contains(nameof(PasswordEntryViewModel.Strength), changed); // the strength colour follows this one
    }
}
