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
            presenter.PreferredMinimumWidth = Scaled(1100);
            presenter.PreferredMinimumHeight = Scaled(680);
        }
        var icon = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "OpenGrind.ico");
        if (System.IO.File.Exists(icon)) AppWindow.SetIcon(icon);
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
            e.Cancel = true;
            quitPrepared = true;
            try { await app.PrepareForQuit(); } catch (Exception error) { Log.Error($"Saving before quitting failed: {error.Message}"); }
            Close();
        };
    }

    /// The room was saved for quitting: the next close goes through.
    private bool quitPrepared;

    /// The icon in the colour theme's colours, or the original (`AppIcon`). A tour never changes it.
    private async Task ApplyIcon()
    {
        if (App.Options.IsTour) return;
        var original = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "OpenGrind.ico");
        var theme = App.Settings.AppIconMatchesAccent ? App.ColorTheme : ColorTheme.Default;
        var path = theme.Id == ColorTheme.Default.Id ? original : await AppIcon.File(theme, System.IO.Path.Combine(App.Paths.Root, "icons"));
        if (path is not null && System.IO.File.Exists(path)) AppWindow.SetIcon(path);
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
