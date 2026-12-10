// Ported in part: the one main window at its default and least sizes, and the launch's first steps. Missing: the menu bar's commands,
// Settings' own scene, the updater, the Dock icon and the rest of OpenGrindApp.swift.
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.Graphics;
using Windows.System;

namespace OpenGrind.App;

/// One window: the library, and later the rooms in it. It opens at 1512 × 945 and goes no smaller than 1100 × 680, as on the Mac.
public sealed partial class MainWindow : Window
{
    public AppModel App { get; }
    public RootView Root { get; }
    private readonly WindowChrome chrome;

    public MainWindow(AppModel app)
    {
        App = app;
        Title = "OpenGrind";
        Root = new RootView(app);
        Content = Root;
        chrome = new WindowChrome(this, Root, Interactive, () => app.Defaults.ShowSidebar ? Root.Screen.Sidebar.ActualWidth : 0);
        var size = app.Options.Size ?? (1512, 945);
        SetContentSize(size.Width, size.Height);
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            // The Mac's least size, or the display's work area where that is smaller: a laptop at 150% has about 1280 × 670 to give, and a
            // window that can't fit its screen hides its own bottom edge.
            var area = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
            presenter.PreferredMinimumWidth = Math.Min(Scaled(1100), area.Width);
            presenter.PreferredMinimumHeight = Math.Min(Scaled(680), area.Height);
        }
        // Where the window was left, kept as the Mac keeps a window's frame (a tour always opens at its own size).
        AppWindow.Changed += (_, e) =>
        {
            if ((e.DidPositionChange || e.DidSizeChange || e.DidPresenterChange) && placementReady && !app.Options.IsTour) NotePlacement();
        };
        var icon = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "OpenGrind.ico");
        if (System.IO.File.Exists(icon)) SetIcons(icon);
        // The icon follows the colour theme when Settings → Appearance says so.
        app.PropertyChanged += (_, e) => { if (e.PropertyName is nameof(AppModel.ColorTheme) or nameof(AppModel.Settings)) _ = ApplyIcon(); };
        _ = ApplyIcon();
        Activated += (_, e) =>
        {
            HomeArtClock.SetWindowActive(e.WindowActivationState != WindowActivationState.Deactivated);
            if (e.WindowActivationState != WindowActivationState.Deactivated) app.BecameActive();
        };
        Shortcuts();
        // Closing the window quits: the open room is saved first, as the Mac's quit saves it. The close waits for the save, then goes on.
        AppWindow.Closing += async (_, e) =>
        {
            if (quitPrepared || app.Options.IsTour) return;
            KeepPlacement();
            e.Cancel = true;
            quitPrepared = true;
            var go = true;
            try { go = await app.ShouldQuit(); } catch (Exception error) { Log.Error($"Saving before quitting failed: {error.Message}"); }
            // Cancel on the draft's question: the window stays, with the room and its reason on screen.
            if (!go) { quitPrepared = false; return; }
            Close();
        };
        app.ConfirmQuitWithoutDraft = AskToQuitWithoutDraft;
    }

    /// The room was saved for quitting: the next close goes through.
    private bool quitPrepared;

    /// The Mac's quit confirmation for a Build draft that couldn't be saved, over the window. Cancel is the default. With another dialog up (WinUI
    /// shows one at a time) the window stays open, so nothing is lost behind it.
    private async Task<bool> AskToQuitWithoutDraft(string reason)
    {
        if (Root.XamlRoot is not { } root) return true;
        var dialog = new Microsoft.UI.Xaml.Controls.ContentDialog
        {
            XamlRoot = root, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
            Title = "Quit without saving your draft?", Content = AppModel.QuitWithoutDraftText(reason),
            PrimaryButtonText = "Quit anyway", CloseButtonText = "Cancel", DefaultButton = Microsoft.UI.Xaml.Controls.ContentDialogButton.Close,
        };
        try { return await dialog.ShowAsync() == Microsoft.UI.Xaml.Controls.ContentDialogResult.Primary; }
        catch (Exception error)
        {
            Log.Error($"The quit question couldn't be shown: {error.Message}");
            return false;
        }
    }

    private const string PlacementKey = "window.placement";
    /// The window has its first place: from here a move or a resize is the person's and is kept.
    private bool placementReady;
    /// The last size and place the window had while neither maximized nor minimized, in screen pixels: a maximized window reopens maximized,
    /// and goes back to these.
    private RectInt32? restoredBounds;

    /// Notes the window's restored size and place as it moves (written down only when it closes, not on every step of a drag).
    private void NotePlacement()
    {
        if (AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Restored })
            restoredBounds = new RectInt32(AppWindow.Position.X, AppWindow.Position.Y, AppWindow.Size.Width, AppWindow.Size.Height);
    }

    private void KeepPlacement()
    {
        if (!placementReady || App.Options.IsTour || AppWindow.Presenter is not OverlappedPresenter presenter) return;
        NotePlacement();
        if (restoredBounds is not { } r) return;
        var maximized = presenter.State == OverlappedPresenterState.Maximized ? 1 : 0;
        App.Defaults.Set(PlacementKey, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{r.X},{r.Y},{r.Width},{r.Height},{maximized}"));
    }

    /// Puts the window where it was left, if that still lies on a display. False when there is nothing kept or it fits no display now.
    public bool RestorePlacement()
    {
        try
        {
            if (App.Defaults.Get(PlacementKey)?.Split(',') is not { Length: 5 } parts) return false;
            var n = parts.Select(p => int.Parse(p, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var rect = new RectInt32(n[0], n[1], n[2], n[3]);
            if (rect.Width <= 0 || rect.Height <= 0) return false;
            // On a display still, and no bigger than its work area (the display may have changed since).
            if (DisplayArea.GetFromRect(rect, DisplayAreaFallback.None) is not { } display) return false;
            var area = display.WorkArea;
            rect.Width = Math.Min(rect.Width, area.Width);
            rect.Height = Math.Min(rect.Height, area.Height);
            rect.X = Math.Clamp(rect.X, area.X, area.X + area.Width - rect.Width);
            rect.Y = Math.Clamp(rect.Y, area.Y, area.Y + area.Height - rect.Height);
            AppWindow.MoveAndResize(rect);
            restoredBounds = rect;
            if (n[4] == 1 && AppWindow.Presenter is OverlappedPresenter presenter) presenter.Maximize();
            return true;
        }
        catch { return false; }
    }

    /// From here on the window's moves and resizes are kept.
    public void PlacementSettled()
    {
        placementReady = true;
        NotePlacement();
    }

    /// The window made no bigger than the display's work area: the default 1512 × 945 is taller than a laptop at 125% or 150% has room for.
    public void FitToDisplay()
    {
        var area = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
        var size = AppWindow.Size;
        if (size.Width <= area.Width && size.Height <= area.Height) return;
        AppWindow.Resize(new SizeInt32(Math.Min(size.Width, area.Width), Math.Min(size.Height, area.Height)));
    }

    /// The icon in the colour theme's colours, or the original (`AppIcon`). A tour never changes it.
    private async Task ApplyIcon()
    {
        if (App.Options.IsTour) return;
        var original = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "OpenGrind.ico");
        var theme = App.Settings.AppIconMatchesAccent ? App.ColorTheme : ColorTheme.Default;
        var path = theme.Id == ColorTheme.Default.Id ? original : await AppIcon.File(theme, System.IO.Path.Combine(App.Paths.Root, "icons"));
        if (path is not null && System.IO.File.Exists(path)) SetIcons(path);
    }

    /// The window's icon and, apart from it, the taskbar's: `SetIcon` alone leaves the taskbar button on the package's or the program's own icon.
    private void SetIcons(string path)
    {
        AppWindow.SetIcon(path);
        try { AppWindow.SetTaskbarIcon(path); } catch (Exception e) { Log.Error($"Taskbar icon: {e.Message}"); }
    }

    /// The window's content at `width` × `height` DIPs, whatever the display's scaling.
    public void SetContentSize(double width, double height) => AppWindow.ResizeClient(new SizeInt32(Scaled(width), Scaled(height)));

    /// The same, measured. With the content drawn under the title bar, `ResizeClient` adds the caption strip's height on top (a 945 asked
    /// came back 976), so the window's outer size is set from what the content really got.
    public async Task SetContentSizeExactly(double width, double height)
    {
        SetContentSize(width, height);
        for (var i = 0; i < 3; i++)
        {
            await Task.Delay(400);
            var (dw, dh) = (width - Root.ActualWidth, height - Root.ActualHeight);
            if (Math.Abs(dw) < 0.5 && Math.Abs(dh) < 0.5) return;
            var outer = AppWindow.Size;
            AppWindow.Resize(new SizeInt32(outer.Width + Scaled(dw), outer.Height + Scaled(dh)));
        }
    }

    /// In the middle of the display's work area, as a new window opens on the Mac.
    public void Center()
    {
        var area = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
        var size = AppWindow.Size;
        AppWindow.Move(new PointInt32(area.X + Math.Max(0, (area.Width - size.Width) / 2), area.Y + Math.Max(0, (area.Height - size.Height) / 2)));
    }

    private int Scaled(double dips)
    {
        var dpi = GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(this));
        return (int)Math.Round(dips * (dpi == 0 ? 96 : dpi) / 96.0);
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    /// Everything in the title bar's regions that keeps its clicks.
    private IEnumerable<FrameworkElement> Interactive()
    {
        yield return Root.Screen.SidebarToggle;
        foreach (var element in Root.Screen.Sidebar.Interactive) yield return element;
        foreach (var element in TopRow.Alive()) yield return element;
    }

    /// The Mac's shortcuts with Ctrl for ⌘ and Alt for ⌥: the sidebar is Ctrl+Shift+S (⌃⌘S on the Mac, whose ⌃ Windows keeps for Ctrl).
    private void Shortcuts() => OpenGrindCommands.Register(Root, App, Root.Screen.ToggleSidebarFromKeyboard);
}
