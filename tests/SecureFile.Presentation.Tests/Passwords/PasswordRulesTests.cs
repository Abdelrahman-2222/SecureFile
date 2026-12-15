using SecureFile.Presentation.Passwords;

namespace SecureFile.Presentation.Tests.Passwords;

/// <summary>Tests for <see cref="PasswordRules"/>: the shared password check and its messages.</summary>
public sealed class PasswordRulesTests
{
    [Theory]
    [InlineData("correct horse battery staple")]
    [InlineData("كلمة سر طويلة")]
    [InlineData("😀 emoji")]
    public void IsEncodable_ValidUnicode_IsTrue(string password)
    {
        Assert.True(PasswordRules.IsEncodable(password));
    }

    [Fact]
    public void IsEncodable_LoneSurrogate_IsFalse()
    {
        // Built in the body: xUnit v3 would turn a lone surrogate in [InlineData] into U+FFFD.
        string password = "abc" + '\uD800' + "def";

        Assert.False(PasswordRules.IsEncodable(password));
    }

    [Fact]
    public void TooShortMessage_NamesTheMinimumLength()
    {
        Assert.Equal("The password is too short. Use at least 8 characters.", PasswordRules.TooShortMessage);
    }
}
