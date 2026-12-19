using SecureFile.Presentation.Errors;

namespace SecureFile.Presentation.Tests.Errors;

/// <summary>Tests for <see cref="SafetyNetPolicy"/>: when the desktop apps keep running after an unexpected error.</summary>
public sealed class SafetyNetPolicyTests
{
    private readonly ManualTimeProvider _clock = new();

    [Fact]
    public void FirstOrdinaryError_KeepsRunning()
    {
        var policy = new SafetyNetPolicy(_clock);

        Assert.False(policy.MustClose(new InvalidOperationException()));
    }

    [Theory]
    [InlineData(typeof(OutOfMemoryException))]
    [InlineData(typeof(InvalidProgramException))]
    [InlineData(typeof(AccessViolationException))]
    public void FatalError_Closes(Type exceptionType)
    {
        var policy = new SafetyNetPolicy(_clock);

        Assert.True(policy.MustClose((Exception)Activator.CreateInstance(exceptionType)!));
    }

    [Fact]
    public void SecondErrorJustInsideTheWindow_Closes()
    {
        var policy = new SafetyNetPolicy(_clock);
        policy.MustClose(new InvalidOperationException());

        _clock.Advance(SafetyNetPolicy.RepeatedErrorWindow - TimeSpan.FromTicks(1));

        Assert.True(policy.MustClose(new InvalidOperationException()));
    }

    [Fact]
    public void SecondErrorAfterTheWindow_KeepsRunning()
    {
        var policy = new SafetyNetPolicy(_clock);
        policy.MustClose(new InvalidOperationException());

        _clock.Advance(SafetyNetPolicy.RepeatedErrorWindow);

        Assert.False(policy.MustClose(new InvalidOperationException()));
    }

    [Fact]
    public void WindowCountsFromTheLatestError()
    {
        var policy = new SafetyNetPolicy(_clock);
        policy.MustClose(new InvalidOperationException());
        _clock.Advance(TimeSpan.FromSeconds(6));
        policy.MustClose(new InvalidOperationException());

        _clock.Advance(TimeSpan.FromSeconds(4));

        Assert.True(policy.MustClose(new InvalidOperationException()));
    }

    [Fact]
    public void MustClose_NullException_Throws()
    {
        var policy = new SafetyNetPolicy(_clock);

        Assert.Throws<ArgumentNullException>(() => policy.MustClose(null!));
    }
}
