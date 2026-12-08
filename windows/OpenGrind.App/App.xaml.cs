using Microsoft.UI.Xaml;

namespace OpenGrind.App;

/// The WinUI application: reads the launch's options, opens the one window, opens the catalog and, for `--tour`, runs the tour.
public partial class App : Application
{
    private MainWindow? window;

    public App()
    {
        StartupTimer.Mark("app");
        InitializeComponent();
        UnhandledException += (_, e) => Log.Error($"Unhandled: {e.Message} {e.Exception}");
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Error($"Unhandled (domain): {e.ExceptionObject}");
        TaskScheduler.UnobservedTaskException += (_, e) => Log.Error($"Unobserved: {e.Exception}");
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        var launchArguments = Environment.GetCommandLineArgs().Skip(1).ToArray();
        // Google's sign-in answer arrives as a second launch: it is passed to the running app and this one ends.
        if (ProtocolActivation.TryForward(launchArguments))
        {
            Exit();
            return;
        }
        var options = LaunchOptions.Parse(launchArguments);
        Log.File = System.IO.Path.Combine(options.DataRoot, "log.txt");
        foreach (var problem in options.Problems) Log.Error(problem);
        // WebView2's folder goes in the launch's data root, set before the first page.
        WebPage.DataRoot = options.DataRoot;
        if (options.IsTour) WebPage.BrowserArguments = Environment.GetEnvironmentVariable("OPENGRIND_WEBVIEW_ARGS") ?? "";
        // The speech engines' Windows parts: the system voice, and the microphone's privacy switch as the app's permission.
        OpenGrind.Speech.SystemVoice.Factory = identifier => new SystemVoiceEngine(identifier);
        OpenGrind.Speech.MicrophonePrivacy.Install();
        var app = new AppModel(options);
        window = new MainWindow(app);
        window.Activate();
        StartupTimer.Mark("window");
        StartupTimer.WatchFirstFrame();
        // The recovery screen opens no database and loads nothing, so a broken catalog or progress file can't keep it from appearing.
        if (!app.IsRecovery)
        {
            // Which languages can run code, and (signed in) what the account may do: asked once at launch, off the first screen's way.
            _ = app.DetectToolchains();
            if (!options.IsTour && app.Account is not null) _ = app.RefreshAccount();
            if (!options.IsTour && app.Account is not null && app.OffersPlan) _ = app.RefreshPlan();
        }
        // The catalog opens while the window settles on its size, which takes 0.4 to 1.2 s of waiting: Home is empty until it is open.
        var opening = app.IsRecovery ? Task.CompletedTask : app.OpenCatalog();
        var size = options.Size ?? (1512, 945);
        await window.SetContentSizeExactly(size.Width, size.Height);
        window.Center();
        if (app.IsRecovery)
        {
            Log.Error($"Recovery screen: the last launch stopped at {app.PreviousLaunchStep}");
            return;
        }
        await opening;
        // The catalog is open: this launch got past the steps that could crash it.
        app.FirstScreenShown();
        StartupTimer.Mark("screen");
        var sync = app.SyncCatalog();
        if (options.ShellTour) await ShellTour.Run(app, window);
        else if (options.IsTour) await SharedTour.Run(app, window);
        await sync;
    }
}
