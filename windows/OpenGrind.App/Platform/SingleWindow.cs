using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Microsoft.Windows.AppLifecycle;

namespace OpenGrind.App;

/// One OpenGrind at a time on a data root, as the Mac's one `Window` is: two would mean two interviews fighting over the microphone and two
/// processes writing the same progress. A second launch (the Start menu, a desktop shortcut) hands itself to the running app, which comes to the
/// front, and ends. A tour runs on a data root of its own, so it never meets the person's app.
public static class SingleWindow
{
    /// True when an OpenGrind on the same data root is running already: it has been asked to come forward, and this launch should end.
    public static async Task<bool> HandOff(string dataRoot)
    {
        try
        {
            var main = AppInstance.FindOrRegisterForKey(Key(dataRoot));
            if (main.IsCurrent) return false;
            // Windows lets the app in front hand the foreground on; this launch is the one in front.
            AllowSetForegroundWindow((int)main.ProcessId);
            await main.RedirectActivationToAsync(AppInstance.GetCurrent().GetActivatedEventArgs());
            return true;
        }
        catch (Exception e)
        {
            Log.Error($"Single window: {e.Message}");
            return false;
        }
    }

    /// In the running app: a second launch brings `window` to the front, and a link it carried (`IncomingLink`) goes to `openLink`.
    public static void BringForwardOnRelaunch(Microsoft.UI.Xaml.Window window, Action<string> openLink)
    {
        try
        {
            AppInstance.GetCurrent().Activated += (_, activation) =>
            {
                var link = IncomingLink.From(activation);
                window.DispatcherQueue.TryEnqueue(() =>
                {
                    if (window.AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized } presenter) presenter.Restore();
                    window.Activate();
                    SetForegroundWindow(WinRT.Interop.WindowNative.GetWindowHandle(window));
                    if (link is not null) openLink(link);
                });
            };
        }
        catch (Exception e) { Log.Error($"Single window: {e.Message}"); }
    }

    /// The data root as a short key: Windows' instance keys are object names, where a backslash means a namespace.
    private static string Key(string dataRoot)
    {
        var path = System.IO.Path.GetFullPath(dataRoot).TrimEnd('\\', '/').ToLowerInvariant();
        var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(path));
        return "OpenGrind-" + Convert.ToHexString(hash, 0, 12);
    }

    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(int processId);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr window);
}
