using System.Diagnostics;
using System.Globalization;
using Microsoft.UI.Xaml.Media;

namespace OpenGrind.App;

/// Where the time goes between starting the program and the first picture: milliseconds since the process was created, at each step the
/// launch passes. The marks go to `log.txt` as one line. With `--startup-bench=<file>` on the command line (an argument, not an environment variable: a packaged app is started by Windows, which
/// doesn't hand it the caller's), the program also writes them there and ends once the first frame and the first screen are both in, which is how `windows/tools/startup-bench.ps1` measures a build.
public static class StartupTimer
{
    private static readonly DateTime created = Process.GetCurrentProcess().StartTime;
    private static readonly Lock gate = new();
    private static readonly List<string> marks = [];
    private static bool framed, screened, written;

    /// A step passed: "app" (the application object exists), "window" (the window is up), "frame" (the first frame was composed), "screen" (the catalog is open and the
    /// first screen is in).
    public static void Mark(string step)
    {
        var elapsed = (DateTime.Now - created).TotalMilliseconds;
        lock (gate)
        {
            marks.Add(string.Create(CultureInfo.InvariantCulture, $"{step}={elapsed:0}"));
            if (step == "frame") framed = true;
            if (step == "screen") screened = true;
            if (!framed || !screened || written) return;
            written = true;
            var line = string.Join(" ", marks);
            Log.Notice($"startup ms since the process began: {line}");
            if (BenchFile() is { } file)
            {
                try { System.IO.File.AppendAllText(file, line + Environment.NewLine); } catch { }
                Environment.Exit(0);
            }
        }
    }

    private static string? BenchFile() =>
        Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith("--startup-bench=", StringComparison.Ordinal)) is { } argument ? argument["--startup-bench=".Length..] : null;

    /// The first frame after this is called is the window's first picture.
    public static void WatchFirstFrame()
    {
        EventHandler<object>? handler = null;
        handler = (_, _) =>
        {
            CompositionTarget.Rendering -= handler;
            Mark("frame");
        };
        CompositionTarget.Rendering += handler;
    }
}
