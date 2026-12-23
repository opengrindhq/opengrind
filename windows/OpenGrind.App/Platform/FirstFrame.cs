// The Mac has no twin: a window there appears with its first frame drawn.
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Keeps the opening window out of sight until its first frame is drawn. Windows fills a window with its own light or dark until then: black, for a
/// quarter of a second, before a light app on a dark Windows. Where the two match nothing shows, and the window opens as it always did.
internal static class FirstFrame
{
    private const int Cloak = 13;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    /// Called just before the window is activated.
    public static void Await(Window window, AppAppearance appearance)
    {
        var windowsIsDark = Application.Current.RequestedTheme == ApplicationTheme.Dark;
        if (appearance == AppAppearance.System || appearance == AppAppearance.Dark == windowsIsDark) return;
        var handle = WinRT.Interop.WindowNative.GetWindowHandle(window);
        if (!Set(handle, true)) return;
        var frames = 0;
        // The window comes into sight whatever happens to its frames.
        var latest = DispatcherQueue.GetForCurrentThread().CreateTimer();
        latest.Interval = TimeSpan.FromSeconds(1);
        latest.IsRepeating = false;
        latest.Tick += (_, _) => Show();
        CompositionTarget.Rendering += Drawn;
        latest.Start();

        // Raised before a frame is drawn: by the third, the first with the page in it is on the window.
        void Drawn(object? sender, object e)
        {
            if (window.Content is FrameworkElement { IsLoaded: true } && ++frames == 3) Show();
        }

        void Show()
        {
            latest.Stop();
            CompositionTarget.Rendering -= Drawn;
            Set(handle, false);
        }
    }

    private static bool Set(IntPtr window, bool hidden)
    {
        var value = hidden ? 1 : 0;
        return DwmSetWindowAttribute(window, Cloak, ref value, sizeof(int)) == 0;
    }
}
