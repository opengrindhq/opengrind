using Avalonia;

namespace OpenGrind.App;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        StartupTimer.Mark("main");
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new X11PlatformOptions
            {
                RenderingMode = [X11RenderingMode.Egl, X11RenderingMode.Glx, X11RenderingMode.Software],
                EnableSessionManagement = false,
            })
            .LogToTrace();
}
