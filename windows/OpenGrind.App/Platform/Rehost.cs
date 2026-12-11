using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace OpenGrind.App;

/// Moves a view that outlives the screens it is drawn on (the editor's and the board's web views, a room's speed control) into a new
/// host. No twin: SwiftUI and AppKit move a view by themselves.
///
/// WinUI's `Parent` is null once the old host has left the window, though the view is still in that host's children, and adding the
/// view anywhere else then throws (0x800F1000). That is what left help's room off screen while its session ran: the practice room had
/// gone first, and the editor it handed across couldn't be taken out of it. So the host a view was put in is remembered here rather
/// than asked of WinUI.
public static class Rehost
{
    private static readonly ConditionalWeakTable<UIElement, Panel> hosts = new();

    /// Puts `view` in `host` (at `index`, else last), taking it out of the host it was in, whether that is on screen or not.
    public static void Into(Panel host, UIElement view, int? index = null)
    {
        if (hosts.TryGetValue(view, out var old) && !ReferenceEquals(old, host)) old.Children.Remove(view);
        // A host this didn't put it in, while that host is still on screen.
        if (view is FrameworkElement { Parent: Panel other } && !ReferenceEquals(other, host)) other.Children.Remove(view);
        else if (view is FrameworkElement { Parent: Border border }) border.Child = null;
        if (!host.Children.Contains(view))
        {
            if (index is { } at) host.Children.Insert(Math.Min(at, host.Children.Count), view);
            else host.Children.Add(view);
        }
        hosts.AddOrUpdate(view, host);
    }
}
