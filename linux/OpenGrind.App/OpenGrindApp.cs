using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;

namespace OpenGrind.App;

/// One window: the library and rooms. Opens at 1512 × 945 and goes no smaller than 1100 × 680, matching macOS and Windows.
public sealed class MainWindow : Window
{
    private const string PlacementKey = "window.placement";

    public AppModel App { get; }
    public RootView Root { get; }
    private readonly WindowChrome chrome;
    private bool placementReady;
    private bool quitPrepared;
    private (int X, int Y, int W, int H)? restoredBounds;

    /// Hook invoked when the window activates/deactivates (wired to `HomeArtClock` in Task 6).
    internal static Action<bool>? OnWindowActiveChanged { get; set; }

    public MainWindow(AppModel app)
    {
        App = app;
        Title = "OpenGrind";
        Background = Palette.Base;

        var size = app.Options.Size ?? (1512, 945);
        Width = size.Width;
        Height = size.Height;
        MinWidth = 1100;
        MinHeight = 680;

        Root = new RootView(app);
        Content = Root;

        chrome = new WindowChrome(this, Root, Interactive, () => app.Defaults.ShowSidebar ? Root.Screen.Sidebar.Bounds.Width : 0);
        Root.SetCaptionChrome(chrome.CaptionButtons);

        PositionChanged += (_, _) => { if (placementReady && !app.Options.IsTour) NotePlacement(); };
        PropertyChanged += (_, e) =>
        {
            if ((e.Property == ClientSizeProperty || e.Property == WindowStateProperty) && placementReady && !app.Options.IsTour)
                NotePlacement();
        };

        app.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(AppModel.ColorTheme) or nameof(AppModel.Settings)) _ = ApplyIcon();
        };
        _ = ApplyIcon();

        Activated += (_, _) =>
        {
            HomeArtClock.SetWindowActive(true);
            OnWindowActiveChanged?.Invoke(true);
            app.BecameActive();
        };
        Deactivated += (_, _) =>
        {
            HomeArtClock.SetWindowActive(false);
            OnWindowActiveChanged?.Invoke(false);
        };

        OpenGrindCommands.Register(Root, app, Root.Screen.ToggleSidebarFromKeyboard);

        Closing += async (_, e) =>
        {
            if (quitPrepared || app.Options.IsTour) return;
            KeepPlacement();
            e.Cancel = true;
            quitPrepared = true;
            var go = true;
            try { go = await app.ShouldQuit(); }
            catch (Exception error) { Log.Error($"Saving before quitting failed: {error.Message}"); }
            if (!go) { quitPrepared = false; return; }
            Close();
        };
        app.ConfirmQuitWithoutDraft = AskToQuitWithoutDraft;
    }

    private async Task<bool> AskToQuitWithoutDraft(string reason)
    {
        if (App.SheetHost is not { } host) return true;
        try
        {
            return await AccountSheets.ConfirmDialog(
                host,
                "Quit without saving your draft?",
                AppModel.QuitWithoutDraftText(reason),
                "Quit anyway",
                "Cancel",
                primaryIsDefault: false);
        }
        catch (Exception error)
        {
            Log.Error($"The quit question couldn't be shown: {error.Message}");
            return false;
        }
    }

    private void NotePlacement()
    {
        if (WindowState == WindowState.Normal && Bounds.Width > 0 && Bounds.Height > 0)
            restoredBounds = (Position.X, Position.Y, (int)Math.Round(Bounds.Width), (int)Math.Round(Bounds.Height));
    }

    private void KeepPlacement()
    {
        if (!placementReady || App.Options.IsTour) return;
        NotePlacement();
        if (restoredBounds is not { } r) return;
        var maximized = WindowState == WindowState.Maximized ? 1 : 0;
        App.Defaults.Set(PlacementKey, string.Create(CultureInfo.InvariantCulture, $"{r.X},{r.Y},{r.W},{r.H},{maximized}"));
    }

    public bool RestorePlacement()
    {
        try
        {
            if (App.Defaults.Get(PlacementKey)?.Split(',') is not { Length: 5 } parts) return false;
            var n = parts.Select(p => int.Parse(p, CultureInfo.InvariantCulture)).ToArray();
            if (n[2] <= 0 || n[3] <= 0) return false;
            var screens = Screens?.All;
            var targetScreen = Screens?.Primary;
            var isWayland = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
            var positionOnScreen = false;
            if (screens is { Count: > 0 })
            {
                var savedRect = new PixelRect(n[0], n[1], n[2], n[3]);
                foreach (var s in screens)
                {
                    if (s.WorkingArea.Intersects(savedRect))
                    {
                        targetScreen = s;
                        positionOnScreen = true;
                        break;
                    }
                }
            }
            if (targetScreen is not null)
            {
                var scale = targetScreen.Scaling > 0 ? targetScreen.Scaling : 1.0;
                var maxW = (int)Math.Floor(targetScreen.WorkingArea.Width / scale);
                var maxH = (int)Math.Floor(targetScreen.WorkingArea.Height / scale);
                MinWidth = Math.Min(1100, maxW);
                MinHeight = Math.Min(680, maxH);
                Width = Math.Min(n[2], maxW);
                Height = Math.Min(n[3], maxH);
            }
            else
            {
                Width = n[2];
                Height = n[3];
            }
            if (!isWayland && (positionOnScreen || screens is null || screens.Count == 0))
                Position = new PixelPoint(n[0], n[1]);
            else
                Center();
            restoredBounds = (Position.X, Position.Y, (int)Width, (int)Height);
            if (n[4] == 1) WindowState = WindowState.Maximized;
            return true;
        }
        catch { return false; }
    }

    public void PlacementSettled()
    {
        placementReady = true;
        NotePlacement();
    }

    public void FitToDisplay()
    {
        var screen = Screens?.Primary;
        if (screen is null) return;
        var scale = screen.Scaling > 0 ? screen.Scaling : 1.0;
        var maxW = screen.WorkingArea.Width / scale;
        var maxH = screen.WorkingArea.Height / scale;
        MinWidth = Math.Min(1100, maxW);
        MinHeight = Math.Min(680, maxH);
        if (Width > maxW) Width = maxW;
        if (Height > maxH) Height = maxH;
    }

    public void SetContentSize(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public async Task SetContentSizeExactly(double width, double height)
    {
        SetContentSize(width, height);
        await Task.Delay(50);
    }

    public void Center()
    {
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        var screen = Screens?.Primary;
        if (screen is null) return;
        var scale = screen.Scaling > 0 ? screen.Scaling : 1.0;
        var area = screen.WorkingArea;
        var pxW = (int)Math.Round(Width * scale);
        var pxH = (int)Math.Round(Height * scale);
        Position = new PixelPoint(area.X + Math.Max(0, (area.Width - pxW) / 2), area.Y + Math.Max(0, (area.Height - pxH) / 2));
    }

    private async Task ApplyIcon()
    {
        if (App.Options.IsTour) return;
        try
        {
            var theme = App.Settings.AppIconMatchesAccent ? App.ColorTheme : ColorTheme.Default;
            if (theme.Id == ColorTheme.Default.Id)
            {
                var original = Path.Combine(AppContext.BaseDirectory, "Assets", "Icons", "opengrind-256.png");
                if (File.Exists(original))
                {
                    Avalonia.Threading.Dispatcher.UIThread.Post(() => Icon = new WindowIcon(original));
                    return;
                }
            }
            var icon = await Task.Run(() => AppIcon.ForWindow(theme));
            Avalonia.Threading.Dispatcher.UIThread.Post(() => Icon = icon);
        }
        catch (Exception e) { Log.Error($"Window icon: {e.Message}"); }
    }

    private IEnumerable<Control> Interactive()
    {
        yield return Root.Screen.SidebarToggle;
        foreach (var element in Root.Screen.Sidebar.Interactive) yield return element;
        foreach (var element in TopRow.Alive()) yield return element;
    }
}
