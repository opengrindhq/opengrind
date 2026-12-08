using Microsoft.UI.Xaml;

namespace Smoke;

// Arguments: --shot <png path> renders the window's content to a PNG and exits;
// --hold <seconds> keeps the window open that long first (for a screen picture);
// --size <W>x<H> sets the content size in pixels (default 720x480).
public partial class App : Application
{
    private MainWindow? _window;

    public App()
    {
        InitializeComponent();
        UnhandledException += (_, e) => MainWindow.Fail(e.Exception);
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        string[] argv = Environment.GetCommandLineArgs();
        string? shot = Value(argv, "--shot");
        int hold = int.TryParse(Value(argv, "--hold"), out int h) ? h : 0;
        string[] size = (Value(argv, "--size") ?? "720x480").Split('x');
        _window = new MainWindow(shot, hold, int.Parse(size[0]), int.Parse(size[1]));
        _window.Activate();
    }

    private static string? Value(string[] argv, string name)
    {
        int i = Array.IndexOf(argv, name);
        return i >= 0 && i + 1 < argv.Length ? argv[i + 1] : null;
    }
}
