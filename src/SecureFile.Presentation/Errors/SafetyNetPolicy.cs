namespace SecureFile.Presentation.Errors;

/// <summary>
/// Decides what the desktop apps' safety nets (ADR-13 Layer 3) do after an unexpected error on the UI thread: keep
/// running, or close because continuing would not be safe. Shared by WPF and Avalonia so both decide the same way.
/// </summary>
/// <remarks>
/// The app closes for a fatal error, or for a second unexpected error within <see cref="RepeatedErrorWindow"/>: two in
/// a row mean the state is not trustworthy. One instance lives as long as the app, because it remembers the last error.
/// </remarks>
public sealed class SafetyNetPolicy
{
    /// <summary>A second unexpected error within this time means the state is not trustworthy: the app closes.</summary>
    public static readonly TimeSpan RepeatedErrorWindow = TimeSpan.FromSeconds(5);

    private readonly TimeProvider _timeProvider;

    /// <summary>When the last unexpected error happened, as a <see cref="TimeProvider.GetTimestamp"/> value; <see langword="null"/> before the first.</summary>
    private long? _lastErrorTimestamp;

    /// <summary>Creates the policy.</summary>
    /// <param name="timeProvider">The clock for the repeat window; <see langword="null"/> for the system clock. Tests pass a fake one.</param>
    public SafetyNetPolicy(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>Records an unexpected error and decides whether the app must close.</summary>
    /// <param name="exception">The unexpected error.</param>
    /// <returns><see langword="true"/> for a fatal error or a second error within <see cref="RepeatedErrorWindow"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="exception"/> is <see langword="null"/>.</exception>
    public bool MustClose(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        long now = _timeProvider.GetTimestamp();
        bool repeated = _lastErrorTimestamp is long last && _timeProvider.GetElapsedTime(last, now) < RepeatedErrorWindow;
        _lastErrorTimestamp = now;
        return IsFatal(exception) || repeated;
    }

    /// <summary>Whether the error signals a broken process, where continuing would not be safe.</summary>
    /// <param name="exception">The unexpected error.</param>
    /// <returns><see langword="true"/> for errors such as out of memory or an invalid program.</returns>
    public static bool IsFatal(Exception exception)
    {
        return exception is OutOfMemoryException or InvalidProgramException or AccessViolationException;
    }
}
