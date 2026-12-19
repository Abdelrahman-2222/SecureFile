using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Threading;
using SecureFile.Presentation.Main;
using SecureFile.Presentation.Passwords;

namespace SecureFile.Wpf;

/// <summary>
/// The application's main window. Its layout is defined in MainWindow.xaml.
/// </summary>
/// <remarks>
/// With MVVM, the window's decisions live in the ViewModel (SecureFile.Presentation), where they are unit-tested
/// without opening a window. The code here is only what binding cannot do: copying the passwords
/// (<c>PasswordBox.Password</c> is not a dependency property, on purpose, so the password is not kept in a bindable
/// property), "Show password", drag and drop, the Caps Lock warning and screen-reader announcements. Focus and closing
/// are in MainWindow.Behavior.cs.
/// </remarks>
internal sealed partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    /// <summary>True while the code itself writes the two password boxes, so their change events are not sent to the ViewModel.</summary>
    private bool _syncingPassword;

    /// <summary>Creates the window, loads its XAML layout and connects it to its ViewModel.</summary>
    /// <param name="viewModel">The state and commands the window shows.</param>
    public MainWindow(MainViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        viewModel.PasswordEntry.PropertyChanged += OnPasswordEntryPropertyChanged;
        WirePasswordBoxes();
        Loaded += (_, _) => BrowseButton.Focus(); // a keyboard user starts on the first action
#if DEBUG
        // Test hook for the global safety net (ADR-13 Layer 3): Ctrl+Shift+F12 throws an unexpected exception.
        InputBindings.Add(new System.Windows.Input.KeyBinding(
            new ThrowTestErrorCommand(),
            System.Windows.Input.Key.F12,
            System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift));
#endif
    }

    /// <summary>Connects what binding cannot: no copying out of the visible boxes, and the Caps Lock check on all four boxes.</summary>
    private void WirePasswordBoxes()
    {
        BlockCopyOut(PasswordVisibleInput);
        BlockCopyOut(ConfirmVisibleInput);
        foreach (System.Windows.Controls.Control box in new System.Windows.Controls.Control[] { PasswordInput, PasswordVisibleInput, ConfirmInput, ConfirmVisibleInput })
        {
            box.PreviewKeyUp += UpdateCapsLockWarning;
            box.GotKeyboardFocus += UpdateCapsLockWarning;
            box.LostKeyboardFocus += UpdateCapsLockWarning;
        }
    }

    /// <summary>Opens the About dialog.</summary>
    /// <param name="sender">The About button.</param>
    /// <param name="e">Unused.</param>
    private void OnAboutClick(object sender, RoutedEventArgs e)
    {
        new AboutWindow { Owner = this }.ShowDialog();
    }

    /// <summary>F1 opens the About dialog (the usual key for help and information).</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The key that was pressed.</param>
    private void OnWindowKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.F1)
        {
            OnAboutClick(sender, e);
            e.Handled = true;
        }
    }

    /// <summary>
    /// Shows the "copy" cursor and highlights the drop zone for files, and "not allowed" for anything else.
    /// </summary>
    /// <param name="sender">The drop zone.</param>
    /// <param name="e">The drag information.</param>
    private void OnDragOver(object sender, DragEventArgs e)
    {
        bool accepted = AcceptsDrop(e);
        e.Effects = accepted ? DragDropEffects.Copy : DragDropEffects.None;
        SetDropHighlight(accepted);
        e.Handled = true;
    }

    /// <summary>Removes the highlight when the drag leaves the drop zone without dropping.</summary>
    /// <param name="sender">The drop zone.</param>
    /// <param name="e">Unused.</param>
    private void OnDragLeave(object sender, DragEventArgs e)
    {
        SetDropHighlight(false);
    }

    /// <summary>Tells whether a drop would be used: it must carry files, and no operation may be running.</summary>
    /// <param name="e">The drag information.</param>
    /// <returns><see langword="true"/> when the drop zone accepts it.</returns>
    /// <remarks>While busy the drop would do nothing, so the cursor says "not allowed" instead of "copy" (review item 12).</remarks>
    private bool AcceptsDrop(DragEventArgs e)
    {
        return e.Data.GetDataPresent(DataFormats.FileDrop) && _viewModel.OpenFilesCommand.CanExecute(null);
    }

    /// <summary>Gives the drop zone the theme's accent border while a usable drag is over it (review item 31).</summary>
    /// <param name="on">Whether to highlight.</param>
    /// <remarks>
    /// The theme resource is referenced (not copied), so the highlight follows light, dark and high-contrast themes. Only
    /// the border changes: the transparent background must stay, because without a background WPF stops sending drag events.
    /// </remarks>
    private void SetDropHighlight(bool on)
    {
        DropZone.SetResourceReference(System.Windows.Controls.Border.BorderBrushProperty, on ? "AccentFillColorDefaultBrush" : "ControlStrongStrokeColorDefaultBrush");
    }

    /// <summary>Hands the dropped paths to the ViewModel; it uses the first and says so when there were more.</summary>
    /// <param name="sender">The drop zone.</param>
    /// <param name="e">The drop information.</param>
    private void OnFileDropped(object sender, DragEventArgs e)
    {
        SetDropHighlight(false);
        if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } paths
            && _viewModel.OpenFilesCommand.CanExecute(paths))
        {
            _viewModel.OpenFilesCommand.Execute(paths);
        }

        e.Handled = true;
    }

    /// <summary>Copies the typed password to the ViewModel.</summary>
    /// <param name="sender">The password box.</param>
    /// <param name="e">Unused.</param>
    private void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_syncingPassword)
        {
            return;
        }

        if (ReferenceEquals(sender, ConfirmInput))
        {
            _viewModel.PasswordEntry.ConfirmPassword = ConfirmInput.Password;
        }
        else
        {
            _viewModel.PasswordEntry.Password = PasswordInput.Password;
        }
    }

    /// <summary>Copies the password typed in the visible text box (while "Show password" is on) to the ViewModel.</summary>
    /// <param name="sender">The visible password text box.</param>
    /// <param name="e">Unused.</param>
    private void OnVisiblePasswordChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_syncingPassword)
        {
            return;
        }

        if (ReferenceEquals(sender, ConfirmVisibleInput))
        {
            _viewModel.PasswordEntry.ConfirmPassword = ConfirmVisibleInput.Text;
        }
        else
        {
            _viewModel.PasswordEntry.Password = PasswordVisibleInput.Text;
        }
    }

    /// <summary>Swaps the hidden and the visible boxes (password and confirmation) when "Show password" changes, keeping the text.</summary>
    /// <param name="sender">The check box.</param>
    /// <param name="e">Unused.</param>
    /// <remarks>The text moves with the swap: the box that is hidden is emptied (see <see cref="SetBoxes"/>).</remarks>
    private void OnShowPasswordChanged(object sender, RoutedEventArgs e)
    {
        bool show = IsShowingPassword;
        SetBoxes(_viewModel.PasswordEntry.Password, _viewModel.PasswordEntry.ConfirmPassword);
        SwapVisibility(PasswordInput, PasswordVisibleInput, show);
        SwapVisibility(ConfirmInput, ConfirmVisibleInput, show);

        // Alt+P and Alt+N must reach the box that is shown; a collapsed target cannot take the focus (review item 9).
        PasswordLabel.Target = show ? PasswordVisibleInput : PasswordInput;
        ConfirmLabel.Target = show ? ConfirmVisibleInput : ConfirmInput;
        (show ? PasswordVisibleInput : (System.Windows.Controls.Control)PasswordInput).Focus();
    }

    /// <summary>Shows either the hidden (dots) or the visible (text) box of one field, never both.</summary>
    /// <param name="hiddenBox">The password box.</param>
    /// <param name="visibleBox">The plain text box in the same place.</param>
    /// <param name="showText"><see langword="true"/> to show the text box.</param>
    private static void SwapVisibility(System.Windows.Controls.Control hiddenBox, System.Windows.Controls.Control visibleBox, bool showText)
    {
        visibleBox.Visibility = showText ? Visibility.Visible : Visibility.Collapsed;
        hiddenBox.Visibility = showText ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>When the ViewModel changes a password (it clears both after a success), brings the boxes in line.</summary>
    /// <param name="sender">The ViewModel of the password boxes.</param>
    /// <param name="e">The name of the changed property.</param>
    private void OnPasswordEntryPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PasswordEntryViewModel.Password) or nameof(PasswordEntryViewModel.ConfirmPassword) && BoxesDifferFromViewModel())
        {
            SetBoxes(_viewModel.PasswordEntry.Password, _viewModel.PasswordEntry.ConfirmPassword);
        }
    }

    /// <summary>Keeps the focus, the "Show password" box and the screen reader in step with the ViewModel.</summary>
    /// <param name="sender">The ViewModel.</param>
    /// <param name="e">The name of the changed property.</param>
    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.State))
        {
            OnStateChanged();
        }
        else if (e.PropertyName == nameof(MainViewModel.IsFileDialogOpen))
        {
            OnFileDialogOpenChanged();
        }
        else if (e.PropertyName == nameof(MainViewModel.SelectedFile))
        {
            // A new file (or none, after a success) starts hidden again, so the next password is never typed in plain
            // text by accident (review item 24). A failure keeps the file, so the choice stays for the retry.
            ShowPasswordCheck.IsChecked = false;
        }
        else if (e.PropertyName == nameof(MainViewModel.StatusMessage))
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Background, AnnounceStatus);
        }
    }

    /// <summary>Tells a screen reader that the status line changed, so it reads the new message.</summary>
    /// <remarks>
    /// <c>AutomationProperties.LiveSetting</c> in the XAML only marks the text as a live region; WPF announces nothing until
    /// code raises <c>LiveRegionChanged</c> (review UI-2). It runs after the binding has put the new text in place.
    /// </remarks>
    private void AnnounceStatus()
    {
        UIElementAutomationPeer.CreatePeerForElement(StatusText).RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
    }

    /// <summary>Gets a value indicating whether "Show password" is ticked, so the plain-text boxes are the ones in use.</summary>
    private bool IsShowingPassword => ShowPasswordCheck.IsChecked == true;

    /// <summary>Tells whether any of the four boxes holds something other than what it should.</summary>
    /// <returns><see langword="true"/> when the boxes must be rewritten.</returns>
    /// <remarks>
    /// All four are compared, hidden and visible: typing in the visible box changes only that one, so comparing just
    /// the hidden boxes missed the clearing after a success and left the typed password on screen. A visible box should
    /// hold the password only while "Show password" is ticked, and be empty otherwise.
    /// </remarks>
    private bool BoxesDifferFromViewModel()
    {
        string shownPassword = IsShowingPassword ? _viewModel.PasswordEntry.Password : string.Empty;
        string shownConfirmation = IsShowingPassword ? _viewModel.PasswordEntry.ConfirmPassword : string.Empty;
        return PasswordInput.Password != _viewModel.PasswordEntry.Password
            || PasswordVisibleInput.Text != shownPassword
            || ConfirmInput.Password != _viewModel.PasswordEntry.ConfirmPassword
            || ConfirmVisibleInput.Text != shownConfirmation;
    }

    /// <summary>Writes the texts into the hidden boxes, and into the visible boxes only while shown, without sending them back to the ViewModel.</summary>
    /// <param name="password">The password to show (empty clears both of its boxes).</param>
    /// <param name="confirmation">The confirmation to show (empty clears both of its boxes).</param>
    /// <remarks>
    /// <para>
    /// While "Show password" is off the plain-text boxes are emptied: a collapsed <c>TextBox</c> still keeps its text in
    /// memory as a plain string for as long as the window lives (review UI-3).
    /// </para>
    /// <para>
    /// Only a box whose text differs is written. Writing <c>PasswordBox.Password</c> moves its caret to the start, and
    /// this runs on every keystroke (the other box of the pair is behind), so rewriting the box being typed in put each
    /// new character first: "hello" was stored as "olleh" behind the dots (user report, 2026-11-25).
    /// </para>
    /// </remarks>
    private void SetBoxes(string password, string confirmation)
    {
        bool show = IsShowingPassword;
        _syncingPassword = true;
        try
        {
            SetHiddenBox(PasswordInput, password);
            SetVisibleBox(PasswordVisibleInput, show ? password : string.Empty);
            SetHiddenBox(ConfirmInput, confirmation);
            SetVisibleBox(ConfirmVisibleInput, show ? confirmation : string.Empty);
        }
        finally
        {
            _syncingPassword = false;
        }
    }

    /// <summary>Writes a password box only when its text differs, and then leaves the caret at the end.</summary>
    /// <param name="box">The hidden password box.</param>
    /// <param name="text">The text it must hold.</param>
    /// <remarks>
    /// Setting <c>Password</c> puts the caret at the start, so after unticking "Show password" the next character landed
    /// in front, unseen behind the dots (found 2026-12-19). <c>PasswordBox</c> has no <c>CaretIndex</c>, unlike
    /// <c>TextBox</c>; the editing command behind Ctrl+End is the public way to move its caret.
    /// </remarks>
    private static void SetHiddenBox(System.Windows.Controls.PasswordBox box, string text)
    {
        if (box.Password != text)
        {
            box.Password = text;
            System.Windows.Documents.EditingCommands.MoveToDocumentEnd.Execute(null, box);
        }
    }

    /// <summary>Writes a visible text box only when its text differs, and then leaves the caret at the end.</summary>
    /// <param name="box">The plain text box used while "Show password" is on.</param>
    /// <param name="text">The text it must hold.</param>
    private static void SetVisibleBox(System.Windows.Controls.TextBox box, string text)
    {
        if (box.Text != text)
        {
            box.Text = text;

            // Setting Text puts the caret at the start; typing afterwards must continue at the end.
            box.CaretIndex = text.Length;
        }
    }

    /// <summary>Stops a visible password from being copied, cut or dragged out of its text box.</summary>
    /// <param name="box">The plain text box that shows a password while "Show password" is on.</param>
    /// <remarks>
    /// The hidden <c>PasswordBox</c> already refuses copy and cut; the text box used for "Show password" would not,
    /// and a password on the clipboard stays there (clipboard history and cloud sync can keep it). Pasting stays
    /// allowed, so a password manager still works. The context menu is removed because its Copy and Cut would do nothing.
    /// </remarks>
    private static void BlockCopyOut(System.Windows.Controls.TextBox box)
    {
        DataObject.AddCopyingHandler(box, (_, args) => args.CancelCommand());
        box.ContextMenu = null;
    }

    /// <summary>Shows the Caps Lock warning while a password box has the focus and Caps Lock is on.</summary>
    /// <param name="sender">One of the password boxes.</param>
    /// <param name="e">Unused.</param>
    /// <remarks>
    /// Checked on focus and after every key release, which covers pressing Caps Lock inside the box. A wrong password
    /// from Caps Lock is a common cause of "I can't open my file".
    /// </remarks>
    private void UpdateCapsLockWarning(object sender, RoutedEventArgs e)
    {
        bool boxFocused = PasswordInput.IsKeyboardFocusWithin || PasswordVisibleInput.IsKeyboardFocusWithin
            || ConfirmInput.IsKeyboardFocusWithin || ConfirmVisibleInput.IsKeyboardFocusWithin;
        CapsLockWarning.Visibility = boxFocused && System.Windows.Input.Keyboard.IsKeyToggled(System.Windows.Input.Key.CapsLock)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

#if DEBUG
    /// <summary>A command that only throws, to test the safety net by hand.</summary>
    private sealed class ThrowTestErrorCommand : System.Windows.Input.ICommand
    {
        /// <summary>Never raised: the command is always available.</summary>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        public bool CanExecute(object? parameter)
        {
            return true;
        }

        /// <inheritdoc />
        public void Execute(object? parameter)
        {
            throw new InvalidOperationException("Test error from Ctrl+Shift+F12 (debug builds only).");
        }
    }
#endif
}
