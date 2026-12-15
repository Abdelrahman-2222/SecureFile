namespace SecureFile.Presentation.Main;

/// <summary>Keyboard and focus rules shared by both windows (review items 7, 11 and 30).</summary>
/// <remarks>A second file for the same class, only to keep each file small.</remarks>
public sealed partial class MainViewModel
{
    /// <summary>
    /// Gets a value indicating whether Enter in the first password box should move the focus to the confirmation box
    /// instead of starting the operation.
    /// </summary>
    /// <remarks>
    /// While a new password is chosen, Enter in the first box used to do nothing until the second box was filled, so a
    /// keyboard user was stuck. Now Enter goes on to the confirmation; once both match, it starts encryption as before.
    /// When decrypting there is no confirmation, so Enter always starts the operation.
    /// </remarks>
    public bool EnterMovesToConfirm => IsEncrypting && !RunPrimaryCommand.CanExecute(null);

    /// <summary>Picks where the focus goes after <see cref="State"/> changed to <paramref name="state"/>.</summary>
    /// <param name="state">The new state.</param>
    /// <param name="previous">The state before it, so that "back from Working" can be told from "just selected".</param>
    /// <returns>The control to focus, or <see cref="FocusTarget.None"/> to leave the focus.</returns>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Success: Open folder, the likely next step.</item>
    /// <item>Failure: the password, selected so it can be retyped; Browse when no file is left.</item>
    /// <item>Back from Working: the password while the file stays, Browse when it was cleared.</item>
    /// <item>Working: the disabled password boxes cannot keep the focus, so Cancel, the one thing left to do (review item 7).</item>
    /// </list>
    /// </remarks>
    public FocusTarget FocusAfterStateChange(MainViewState state, MainViewState previous)
    {
        return state switch
        {
            MainViewState.Succeeded => FocusTarget.OpenFolder,
            MainViewState.Failed => SelectedFile is null ? FocusTarget.Browse : FocusTarget.PasswordSelectAll,
            MainViewState.FileSelected when previous == MainViewState.Working => FocusTarget.Password,
            MainViewState.NoFile when previous == MainViewState.Working => FocusTarget.Browse,
            MainViewState.Working when CancelCommand.CanExecute(null) => FocusTarget.Cancel,
            _ => FocusTarget.None,
        };
    }
}
