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
        UnhandledException += OnUnhandled;
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Error($"Unhandled (domain): {e.ExceptionObject}");
        TaskScheduler.UnobservedTaskException += (_, e) => Log.Error($"Unobserved: {e.Exception}");
    }

    private AppModel? model;
    private readonly Queue<DateTime> recentFailures = new();

    /// An exception nothing caught on the UI thread, most often from an event handler that awaits. Left alone, WinUI closes the app on the
    /// spot, losing what was on screen, where the Mac's code has no such path. The app keeps going and says so in its banner, unless the same
    /// thing is failing over and over (three in ten seconds), which is a loop that would only fill the log. A tour still stops, so its run shows it.
    private void OnUnhandled(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        Log.Error($"Unhandled: {e.Message} {e.Exception}");
        if (model is not { } app || app.Options.IsTour) return;
        var now = DateTime.UtcNow;
        recentFailures.Enqueue(now);
        while (recentFailures.Count > 0 && now - recentFailures.Peek() > TimeSpan.FromSeconds(10)) recentFailures.Dequeue();
        if (recentFailures.Count >= 3) return;
        e.Handled = true;
        app.AppProblem = "Something went wrong and OpenGrind carried on. If anything looks off, quit and open it again.";
    }

    private static Microsoft.Windows.AppLifecycle.AppActivationArguments? SafeActivation()
    {
        try { return Microsoft.Windows.AppLifecycle.AppInstance.GetCurrent().GetActivatedEventArgs(); }
        catch { return null; }
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        // The pool starts with one thread per core and adds about one a second. A session keeps several busy for long stretches (the
        // ears, the voice, the models' calls), and on two cores the rest queued behind them for up to a second: Sam's finished audio
        // waited and the voice broke up. A higher floor costs only idle threads.
        ThreadPool.GetMinThreads(out var workers, out var io);
        ThreadPool.SetMinThreads(Math.Max(workers, 16), io);
        var launchArguments = Environment.GetCommandLineArgs().Skip(1).ToArray();
        // Google's sign-in answer arrives as a second launch: it is passed to the running app and this one ends.
        if (ProtocolActivation.TryForward(launchArguments))
        {
            Exit();
            return;
        }
        // A link that started the app (`opengrind://q/two-sum`, an opengrind.dev page): opened once the catalog is (`IncomingLink`).
        var link = IncomingLink.From(SafeActivation()) ?? IncomingLink.FromArguments(launchArguments);
        var options = LaunchOptions.Parse(launchArguments);
        Log.File = System.IO.Path.Combine(options.DataRoot, "log.txt");
        // A line Sam's voice broke up in says so in the log, with how fast this PC made the voice.
        OpenGrind.Speech.LocalSpeechOutput.Diagnostics = Log.Notice;
        foreach (var problem in options.Problems) Log.Error(problem);
        // One app on a data root: a second launch brings the first to the front and ends.
        if (!options.IsTour && await SingleWindow.HandOff(options.DataRoot))
        {
            Exit();
            return;
        }
        // WebView2's folder goes in the launch's data root, set before the first page.
        WebPage.DataRoot = options.DataRoot;
        if (options.IsTour) WebPage.BrowserArguments = Environment.GetEnvironmentVariable("OPENGRIND_WEBVIEW_ARGS") ?? "";
        // The speech engines' Windows parts: the system voice, and the microphone's privacy switch as the app's permission.
        OpenGrind.Speech.SystemVoice.Factory = identifier => new SystemVoiceEngine(identifier);
        OpenGrind.Speech.MicrophonePrivacy.Install();
        var app = new AppModel(options);
        model = app;
        SystemAccent.Apply(app.ColorTheme);
        app.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(AppModel.ColorTheme)) SystemAccent.Apply(app.ColorTheme); };
        window = new MainWindow(app);
        if (!options.IsTour) SingleWindow.BringForwardOnRelaunch(window, app.OpenLink);
        IncomingLink.RegisterForDevelopment(options);
        if (!options.IsTour) FirstFrame.Await(window, app.Appearance);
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
        // Where the window was left; else the Mac's first size, as much of it as the display has room for, in the middle.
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
        // The catalog is open: this launch got past the steps that could crash it.
        app.FirstScreenShown();
        if (link is not null) app.OpenLink(link);
        app.OpenWaitingLink();
        StartupTimer.Mark("screen");
        await app.ReloadHistory();
        var sync = app.SyncCatalog();
        if (options.ShellTour) await ShellTour.Run(app, window);
        else if (options.IsTour) await SharedTour.Run(app, window);
        await sync;
    }
}
