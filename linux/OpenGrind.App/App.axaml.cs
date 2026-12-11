using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// The Avalonia desktop application: reads launch options, handles single-instance handoff, opens the main window,
/// opens the catalog, and runs tours when requested.
public sealed partial class App : Application
{
    private MainWindow? window;

    /// Hooks registered by Task 5 (`WebPage`) and Task 8 (`ShellTour` / `SharedTour`).
    internal static Action<LaunchOptions>? OnConfigureWebViews { get; set; }
    internal static Func<AppModel, MainWindow, Task>? OnRunShellTour { get; set; }
    internal static Func<AppModel, MainWindow, Task>? OnRunSharedTour { get; set; }

    public override void Initialize()
    {
        StartupTimer.Mark("app");
        AvaloniaXamlLoader.Load(this);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Error($"Unhandled (domain): {e.ExceptionObject}");
        TaskScheduler.UnobservedTaskException += (_, e) => Log.Error($"Unobserved: {e.Exception}");
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            _ = LaunchAsync(desktop);
        base.OnFrameworkInitializationCompleted();
    }

    private async Task LaunchAsync(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var isTour = false;
        try
        {
            ThreadPool.GetMinThreads(out var workers, out var io);
            ThreadPool.SetMinThreads(Math.Max(workers, 16), io);

            var launchArguments = desktop.Args ?? Environment.GetCommandLineArgs().Skip(1).ToArray();
            var options = LaunchOptions.Parse(launchArguments);
            isTour = options.IsTour;
            Log.File = Path.Combine(options.DataRoot, "log.txt");
            foreach (var problem in options.Problems) Log.Error(problem);

            if (!options.IsTour && await SingleWindow.HandOff(options.DataRoot))
            {
                desktop.Shutdown();
                return;
            }

            WebPage.DataRoot = options.DataRoot;
            var offlineTour = options.IsTour && string.Equals(Environment.GetEnvironmentVariable("OPENGRIND_OFFLINE_TOUR"), "1", StringComparison.Ordinal);
            var liveCef = string.Equals(Environment.GetEnvironmentVariable("OPENGRIND_LIVE_CEF"), "1", StringComparison.Ordinal);
            var disableCef = string.Equals(Environment.GetEnvironmentVariable("OPENGRIND_DISABLE_CEF"), "1", StringComparison.Ordinal);
            if ((offlineTour && !liveCef) || disableCef)
                WebPage.UseEmbeddedBrowser = false;
            if (options.IsTour) WebPage.BrowserArguments = Environment.GetEnvironmentVariable("OPENGRIND_WEBVIEW_ARGS") ?? "";
            OnConfigureWebViews?.Invoke(options);
            SystemVoice.Factory = identifier => new SystemVoiceEngine(identifier);
            MicrophonePrivacy.Install();

            var app = new AppModel(options);
            SystemAccent.Apply(app.ColorTheme);
            app.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(AppModel.ColorTheme)) SystemAccent.Apply(app.ColorTheme); };

            window = new MainWindow(app);
            desktop.MainWindow = window;
            if (!options.IsTour) SingleWindow.BringForwardOnRelaunch(window);
            window.Show();
            window.Activate();
            StartupTimer.Mark("window");
            StartupTimer.WatchFirstFrame();

            if (!app.IsRecovery)
            {
                _ = app.DetectToolchains();
                if (!options.IsTour && app.Account is not null) _ = app.RefreshAccount();
                if (!options.IsTour && app.Account is not null && app.OffersPlan) _ = app.RefreshPlan();
            }

            var opening = app.IsRecovery ? Task.CompletedTask : app.OpenCatalog();

            if (options.IsTour || options.Size is not null || !window.RestorePlacement())
            {
                var size = options.Size ?? (1512, 945);
                await window.SetContentSizeExactly(size.Width, size.Height);
                if (!options.IsTour) window.FitToDisplay();
                window.Center();
            }
            window.PlacementSettled();

            if (app.IsRecovery)
            {
                Log.Error($"Recovery screen: the last launch stopped at {app.PreviousLaunchStep}");
                return;
            }

            await opening;
            app.FirstScreenShown();
            StartupTimer.Mark("screen");

            var sync = offlineTour ? Task.CompletedTask : app.SyncCatalog();
            if (options.ShellTour) await (OnRunShellTour ?? ShellTour.Run)(app, window);
            else if (options.IsTour) await (OnRunSharedTour ?? SharedTour.Run)(app, window);
            await sync;
        }
        catch (Exception e)
        {
            Log.Error($"Launch failed: {e}");
            if (isTour) desktop.Shutdown(1);
        }
    }
}
