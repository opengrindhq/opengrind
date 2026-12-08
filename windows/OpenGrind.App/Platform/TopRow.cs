using Microsoft.UI.Xaml;

namespace OpenGrind.App;

/// The buttons and fields a page puts in the window's top 52 points, which Windows treats as the title bar: a press there would drag the window.
/// A page registers each one here, and `WindowChrome` makes it pass-through so it keeps its clicks. The Mac's title bar has the same split, done
/// by hand (`titleBarRow`). Elements that have left the window are skipped, so a page never unregisters.
public static class TopRow
{
    private static readonly List<WeakReference<FrameworkElement>> elements = [];

    public static void Register(FrameworkElement element)
    {
        lock (elements) elements.Add(new WeakReference<FrameworkElement>(element));
    }

    /// The registered elements still in the window, with the dead ones forgotten.
    public static IEnumerable<FrameworkElement> Alive()
    {
        var live = new List<FrameworkElement>();
        lock (elements)
        {
            elements.RemoveAll(w => !w.TryGetTarget(out var e) || e.XamlRoot is null && e.IsLoaded);
            foreach (var weak in elements) if (weak.TryGetTarget(out var element) && element.XamlRoot is not null) live.Add(element);
        }
        return live;
    }
}
