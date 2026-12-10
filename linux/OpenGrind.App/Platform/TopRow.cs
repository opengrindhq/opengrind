using Avalonia.Controls;
using Avalonia.VisualTree;

namespace OpenGrind.App;

/// Registers interactive controls placed inside the window's top 52 px custom title bar row so `WindowChrome`
/// lets clicks pass to them instead of starting a window drag.
public static class TopRow
{
    private static readonly List<WeakReference<Control>> elements = [];

    public static void Register(Control element)
    {
        lock (elements) elements.Add(new WeakReference<Control>(element));
    }

    public static IEnumerable<Control> Alive()
    {
        var live = new List<Control>();
        lock (elements)
        {
            elements.RemoveAll(w => !w.TryGetTarget(out var e) || (!e.IsAttachedToVisualTree() && e.IsLoaded));
            foreach (var weak in elements)
                if (weak.TryGetTarget(out var element) && element.IsAttachedToVisualTree()) live.Add(element);
        }
        return live;
    }
}
