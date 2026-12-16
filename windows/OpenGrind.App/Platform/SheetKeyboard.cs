// The Mac has no twin: SwiftUI keeps a view's focus as its values change, and a sheet's Esc and Return don't depend on it. Under OG_PURE
// (OpenGrind.App.Tests) only the choice of control is compiled.
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// A control of a sheet, as it can be found again once the sheet has been drawn anew: the part of the sheet it is in, and its name there.
public readonly record struct SheetControl(string Part, string Name)
{
    /// Where the keyboard goes among the controls it could be on now, first to last: the one it was on, else the first. Null when there is
    /// none.
    public static int? Place(SheetControl held, IReadOnlyList<SheetControl> now)
    {
        for (var i = 0; i < now.Count; i++) if (now[i] == held) return i;
        return now.Count > 0 ? 0 : null;
    }

    /// The same in a panel with keys of its own (`SheetKeyboard.Rests`): back to the control it was on when that was reached with the keyboard
    /// or is being typed in, and otherwise to none, so the panel itself has the keyboard. A button clicked with the mouse would answer the next
    /// Space itself, and the panel would never hear it.
    public static int? Stays(SheetControl held, bool typingOrTabbed, IReadOnlyList<SheetControl> now) =>
        typingOrTabbed && now.Contains(held) ? Place(held, now) : null;
}

#if !OG_PURE
/// Names a part of a sheet, in its element's `Tag`. On a control itself it names that control, whatever its words are ("Start", "Try again").
internal sealed record SheetPart(string Name);

/// Keeps the keyboard in a sheet that draws itself by making its controls anew. WinUI gives the focus of a control that goes to the next one
/// it can find, and with the whole sheet just replaced that is in the window behind, where the sheet hears neither Esc nor Enter. So the
/// sheet itself takes the keyboard while it is drawn, then the same control as before has it.
///
/// `Rests` is for a panel beside a page, whose own keys act wherever the keyboard is in it: with no control to go back to, it keeps the keyboard
/// itself (`SheetControl.Stays`) until the person goes elsewhere.
internal sealed class SheetKeyboard
{
    private readonly UserControl sheet;
    private (SheetControl Control, FocusState State, bool Typing)? held;
    private bool waiting;

    public bool Rests { get; }

    public SheetKeyboard(UserControl sheet, bool rests = false)
    {
        this.sheet = sheet;
        Rests = rests;
        // Tab doesn't stop on the panel itself once the keyboard has left it.
        if (rests) sheet.LostFocus += (_, _) => { if (!ReferenceEquals(Focused, sheet)) sheet.IsTabStop = false; };
    }

    /// Whether the keyboard is in the sheet, on a control or on the sheet itself.
    public bool HasIt => Focused is { } focused && Contains(focused);

    /// The sheet itself takes the keyboard.
    public void Take()
    {
        sheet.IsTabStop = true;
        sheet.Focus(FocusState.Programmatic);
    }

    /// Runs `draw`, which replaces the sheet's controls. Elsewhere, as in a sheet open over this one, the keyboard is left alone.
    public void Redraw(Action draw)
    {
        Hold();
        draw();
        // Once for several changes in a row, when the new controls are there.
        if (held is not null && !waiting) waiting = sheet.DispatcherQueue.TryEnqueue(GiveBack);
    }

    private UIElement? Focused => sheet.XamlRoot is { } root ? FocusManager.GetFocusedElement(root) as UIElement : null;

    private void Hold()
    {
        if (Focused is not { } focused || ReferenceEquals(focused, sheet) || !Contains(focused)) return;
        held = (Describe(focused), focused.FocusState == FocusState.Unfocused ? FocusState.Programmatic : focused.FocusState, focused is TextBox);
        Take();
    }

    private void GiveBack()
    {
        waiting = false;
        if (held is not { } was) return;
        // Moved on meanwhile, or the sheet has gone.
        if (!ReferenceEquals(Focused, sheet))
        {
            Release();
            return;
        }
        sheet.UpdateLayout();
        var controls = new List<Control>();
        Collect(sheet, controls);
        List<SheetControl> now = [.. controls.Select(Describe)];
        // With nothing to be on, while a room opens, the sheet keeps the keyboard, and Esc with it, until it is drawn again.
        var to = Rests ? SheetControl.Stays(was.Control, was.Typing || was.State == FocusState.Keyboard, now) : SheetControl.Place(was.Control, now);
        if (to is { } place && controls[place].Focus(was.State)) Release();
        else if (Rests) held = null;
    }

    private void Release()
    {
        held = null;
        sheet.IsTabStop = false;
    }

    private bool Contains(DependencyObject element)
    {
        for (var at = element; at is not null; at = VisualTreeHelper.GetParent(at)) if (ReferenceEquals(at, sheet)) return true;
        return false;
    }

    /// The controls the keyboard can be on, in the order Tab goes. A part that is off while the sheet is busy takes no clicks, and no keys.
    private static void Collect(DependencyObject parent, List<Control> found)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is UIElement { Visibility: Visibility.Collapsed } or UIElement { IsHitTestVisible: false }) continue;
            if (child is Control { IsTabStop: true, IsEnabled: true } control and not ScrollViewer) found.Add(control);
            else Collect(child, found);
        }
    }

    private SheetControl Describe(UIElement control)
    {
        if (control is FrameworkElement { Tag: SheetPart own }) return new(own.Name, "");
        var part = "";
        for (var at = VisualTreeHelper.GetParent(control); at is not null && !ReferenceEquals(at, sheet); at = VisualTreeHelper.GetParent(at))
        {
            if (at is not FrameworkElement { Tag: SheetPart named }) continue;
            part = named.Name;
            break;
        }
        return new(part, AutomationProperties.GetName(control) is { Length: > 0 } name ? name : Words(control));
    }

    /// What a button with no name of its own says.
    private static string Words(DependencyObject element)
    {
        if (element is TextBlock text) return text.Text;
        var words = "";
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++) words += Words(VisualTreeHelper.GetChild(element, i));
        return words;
    }
}
#endif
