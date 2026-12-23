// The Mac has no twin: a window there can have the keyboard with no control on it, and Tab starts at the page's first control.
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace OpenGrind.App;

/// Holds the library's page, and can have the keyboard itself, on no control of the page: Tab goes on to the page's first one, and Enter, or
/// one still held down from the search box, presses nothing. It shows nothing and is no stop of its own for Tab.
internal sealed partial class PageKeyboard : UserControl
{
    public PageKeyboard(UIElement page)
    {
        Content = page;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        LostFocus += (_, e) =>
        {
            if (!ReferenceEquals(e.OriginalSource, this) || !IsElsewhereInTheWindow()) return;
            IsTabStop = false;
            // A page opened later isn't called by this one's name.
            AutomationProperties.SetName(this, "");
        };
        GotFocus += (_, e) => last = e.OriginalSource is DependencyObject on && !ReferenceEquals(on, this) ? new(on) : null;
    }

    /// The control of the page that had the keyboard last, until it moves out of the page.
    private WeakReference<DependencyObject>? last;

    /// The keyboard moved to `on`, somewhere in the window. True when it went there from a control of the page that is gone, hidden or off: a row taken
    /// out, a page left with Back. WinUI then hands it to the window's first control, a sidebar button that Space and Enter would press.
    public bool WasLeft(DependencyObject on)
    {
        if (last is null || IsIn(on, this)) return false;
        var isGone = !last.TryGetTarget(out var before) || !CanHaveIt(before);
        last = null;
        return isGone;
    }

    /// The page took another's place while this has the keyboard.
    public void Rename(string name) { if (IsTabStop) AutomationProperties.SetName(this, name); }

    /// `name` is what is read aloud. A control of the page that has the keyboard keeps it.
    public void Take(string name)
    {
        if (XamlRoot is null) return;
        if (HasKeyboard(this)) return;
        AutomationProperties.SetName(this, name);
        IsTabStop = true;
        Focus(FocusState.Programmatic);
    }

    /// Whether the keyboard has moved to another control of the window. A sheet is drawn apart from the window's content: it gives the keyboard
    /// back as it closes, and a page that couldn't take it would pass it to its first button, Back.
    private bool IsElsewhereInTheWindow() =>
        XamlRoot?.Content is { } window && !ReferenceEquals(FocusManager.GetFocusedElement(XamlRoot), this) && HasKeyboard(window);

    /// Whether the keyboard is on `element` or in it.
    private bool HasKeyboard(DependencyObject element) => FocusManager.GetFocusedElement(XamlRoot) is DependencyObject on && IsIn(on, element);

    private bool CanHaveIt(DependencyObject control)
    {
        if (control is Control { IsEnabled: false } || !IsIn(control, this)) return false;
        for (var at = control; at is not null; at = VisualTreeHelper.GetParent(at)) if (at is UIElement { Visibility: Visibility.Collapsed }) return false;
        return true;
    }

    private static bool IsIn(DependencyObject? at, DependencyObject element)
    {
        for (; at is not null; at = VisualTreeHelper.GetParent(at)) if (ReferenceEquals(at, element)) return true;
        return false;
    }
}
