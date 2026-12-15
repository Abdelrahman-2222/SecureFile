namespace SecureFile.Presentation.Main;

/// <summary>Where a window puts the keyboard focus after a state change (see <see cref="MainViewModel.FocusAfterStateChange"/>).</summary>
public enum FocusTarget
{
    /// <summary>Leave the focus where it is.</summary>
    None,

    /// <summary>The Browse button.</summary>
    Browse,

    /// <summary>The password box that is shown.</summary>
    Password,

    /// <summary>The password box that is shown, with its text selected so it can be typed again.</summary>
    PasswordSelectAll,

    /// <summary>The Open folder button.</summary>
    OpenFolder,

    /// <summary>The Cancel button.</summary>
    Cancel,
}
