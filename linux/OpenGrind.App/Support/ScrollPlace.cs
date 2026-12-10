using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace OpenGrind.App;

/// Keeps a page's main `ScrollViewer` vertical offset in `AppModel`'s route memo so Back/Forward restores scroll position.
public static class ScrollPlace
{
    public static void Keeps(this ScrollViewer scroller, AppModel app, string key) => scroller.Keeps(app, () => key);

    public static void Keeps(this ScrollViewer scroller, AppModel app, Func<string> key)
    {
        double? left = app.Memo(key()) is { } text && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var y) ? y : null;
        IDisposable? restoreTimer = null;
        IDisposable? settleTimer = null;
        scroller.ScrollChanged += (_, _) =>
        {
            if (left is not null) return;
            var offset = (int)scroller.Offset.Y;
            app.SetMemo(key(), offset > 0 ? offset.ToString(CultureInfo.InvariantCulture) : null);
        };
        scroller.AttachedToVisualTree += (_, _) =>
        {
            if (left is not { } offset) return;
            restoreTimer?.Dispose();
            restoreTimer = DispatcherTimer.RunOnce(() =>
            {
                scroller.Offset = new Vector(scroller.Offset.X, offset);
                settleTimer?.Dispose();
                settleTimer = DispatcherTimer.RunOnce(() => left = null, TimeSpan.FromMilliseconds(40));
            }, TimeSpan.FromMilliseconds(80));
        };
        scroller.DetachedFromVisualTree += (_, _) =>
        {
            restoreTimer?.Dispose();
            settleTimer?.Dispose();
            restoreTimer = settleTimer = null;
        };
    }
}
