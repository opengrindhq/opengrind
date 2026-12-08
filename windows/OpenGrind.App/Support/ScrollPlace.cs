using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace OpenGrind.App;

/// For a page's main scroll viewer. A page is built anew each time it comes back, so without this Back lands at its top. `key` is the page's
/// own, so one page leaving can't write where the next one reads. Keeps how far a page is scrolled with its place on the trail.
public static class ScrollPlace
{
    public static void Keeps(this ScrollViewer scroller, AppModel app, string key) => scroller.Keeps(app, () => key);

    /// For a page whose key changes with what it shows (a tab): the key is asked each time.
    public static void Keeps(this ScrollViewer scroller, AppModel app, Func<string> key)
    {
        double? left = app.Memo(key()) is { } text && double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var y) ? y : null;
        scroller.ViewChanged += (_, _) =>
        {
            // The page's own top is reported first, before the kept place has been put back.
            if (left is not null) return;
            var offset = (int)scroller.VerticalOffset;
            app.SetMemo(key(), offset > 0 ? offset.ToString(System.Globalization.CultureInfo.InvariantCulture) : null);
        };
        scroller.Loaded += async (_, _) =>
        {
            if (left is not { } offset) return;
            // The page's rows are drawn by then.
            await Task.Delay(80);
            scroller.ChangeView(null, offset, null, disableAnimation: true);
            await Task.Delay(40);
            left = null;
        };
    }
}
