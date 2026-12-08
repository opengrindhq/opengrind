// Ported in part: the helpers the whiteboard's tours use (a step in the log, a pause, a wait, a picture of the window, the appearance switched to
// the other and back). The Mac's autoplay (`--demo --autoplay`) plays the whole app unattended; Windows runs `shared/tour.json` (`SharedTour`) and the
// tours of our own that it names.
using OpenGrind.Session;

namespace OpenGrind.App;

public static partial class DemoAutoplay
{
    public static void Step(string message) => Log.Notice($"Autoplay: {message}");

    public static Task Pause(double seconds) => Task.Delay(TimeSpan.FromSeconds(seconds));

    public static async Task<bool> WaitFor(string what, Func<bool> condition, double timeout = 30)
    {
        var deadline = DateTimeOffset.Now.AddSeconds(timeout);
        while (!condition())
        {
            if (DateTimeOffset.Now > deadline)
            {
                Log.Error($"Autoplay: timed out waiting for {what}");
                return false;
            }
            await Pause(0.1);
        }
        return true;
    }

    /// Where pictures go, and the window they are of; null when not asked for.
    public static string? Snapshots { get; set; }
    public static MainWindow? Window { get; set; }

    /// Saves the window when pictures were asked for.
    public static async Task Snap(string name)
    {
        if (Snapshots is not { } directory || Window is not { } window) return;
        // Let the layout and the web pages settle.
        await Pause(0.8);
        for (var i = 0; i < 20 && WebPage.Loading > 0; i++) await Pause(0.25);
        var width = (int)Math.Round(window.Root.ActualWidth);
        var height = (int)Math.Round(window.Root.ActualHeight);
        await WindowSnapshot.Save(window.Root, System.IO.Path.Combine(directory, $"{name}.png"), width, height, overlays: true);
    }

    /// The app's appearance switched to the other and back while the room is open, a picture after each, and what the editor's page says it is.
    public static async Task FlipAppearance(AppModel app, EditorController? editor, string name)
    {
        var original = app.Appearance;
        var wasDark = Palette.IsDark;
        app.Appearance = wasDark ? AppAppearance.Light : AppAppearance.Dark;
        Step($"appearance set to {app.Appearance} at runtime");
        await Pause(1);
        if (editor is not null) Step($"editor page after the switch: {await editor.PageTheme()}");
        await Snap($"{name}-appearance-{(wasDark ? "light" : "dark")}");
        app.Appearance = original;
        Step($"appearance set back to {original}");
        await Pause(1);
        if (editor is not null) Step($"editor page after switching back: {await editor.PageTheme()}");
        await Snap($"{name}-appearance-back");
    }
}
