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
        LostFocus += (_, e) => { if (ReferenceEquals(e.OriginalSource, this) && IsElsewhereInTheWindow()) IsTabStop = false; };
    }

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
    private bool HasKeyboard(DependencyObject element)
    {
        for (var at = FocusManager.GetFocusedElement(XamlRoot) as DependencyObject; at is not null; at = VisualTreeHelper.GetParent(at))
            if (ReferenceEquals(at, element)) return true;
        return false;
    }
}
