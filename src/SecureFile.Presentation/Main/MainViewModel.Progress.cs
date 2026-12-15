using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SecureFile.Presentation.Main;

/// <summary>The progress bar and text of the running operation, with the throttle that limits screen updates.</summary>
/// <remarks>A part of <see cref="MainViewModel"/> in its own file, only to keep each file small.</remarks>
public sealed partial class MainViewModel
{
    /// <summary>When the running operation started, as a <see cref="TimeProvider.GetTimestamp"/> value.</summary>
    private long _operationStart;

    /// <summary>The shortest time between two screen updates of the progress bar (10 per second).</summary>
    private static readonly TimeSpan MinimumProgressInterval = TimeSpan.FromMilliseconds(100);

    /// <summary>The percentage at which the throttle never skips an update.</summary>
    private const int ProgressComplete = 100;

    /// <summary>When (time since <see cref="_operationStart"/>) the progress was last shown; used by the throttle.</summary>
    private TimeSpan _lastProgressUpdate;

    /// <summary>Gets how much of the running operation is done, 0–100.</summary>
    [ObservableProperty]
    public partial int ProgressPercentage { get; private set; }

    /// <summary>Gets the progress line: percentage, speed and time left (see <see cref="ProgressTextFormatter"/>).</summary>
    [ObservableProperty]
    public partial string ProgressText { get; private set; } = string.Empty;

    /// <summary>Gets a value indicating whether the progress bar should only animate: busy, but with no percentage (reading a file).</summary>
    public bool IsProgressIndeterminate => IsBusy && _operationCts is null;

    /// <summary>Forgets the progress of the last operation, so an old percentage or speed is never shown again.</summary>
    private void ClearProgress()
    {
        ProgressPercentage = 0;
        ProgressText = string.Empty;
    }

    /// <summary>Shows the percentage, speed and time left; a late report that arrives after the end is ignored.</summary>
    /// <param name="percentage">How much is done, 0–100.</param>
    /// <remarks>
    /// The engine reports every whole percent, which on a fast disk is about 70 per second for a 100 MB file. The screen
    /// is updated at most once per <see cref="MinimumProgressInterval"/> (10 per second, plan §8.2); 100 % always shows.
    /// </remarks>
    internal void OnProgress(int percentage)
    {
        if (_operationCts is null)
        {
            return;
        }

        TimeSpan now = _timeProvider.GetElapsedTime(_operationStart);
        if (percentage < ProgressComplete && now - _lastProgressUpdate < MinimumProgressInterval)
        {
            return;
        }

        _lastProgressUpdate = now;
        ProgressPercentage = percentage;
        ProgressText = ProgressTextFormatter.Format(percentage, SelectedFile?.SizeInBytes ?? 0, now, CultureInfo.CurrentCulture);
    }
}
