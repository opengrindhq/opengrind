using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class WindowChromeAndShellTests : IDisposable
{
    private readonly string tempDir;

    public WindowChromeAndShellTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-linux-shell-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { Directory.Delete(tempDir, recursive: true); } catch { }
    }

    // ── Tiling WM / CSD detection ─────────────────────────────────────────────

    [Theory]
    [InlineData("sway", null, null, null, null, null, false)]
    [InlineData("Hyprland", null, null, null, null, null, false)]
    [InlineData("i3", null, null, null, null, null, false)]
    [InlineData("bspwm", null, null, null, null, null, false)]
    [InlineData("awesome", null, null, null, null, null, false)]
    [InlineData("dwm", null, null, null, null, null, false)]
    [InlineData("qtile", null, null, null, null, null, false)]
    [InlineData("river", null, null, null, null, null, false)]
    [InlineData("niri", null, null, null, null, null, false)]
    [InlineData("xmonad", null, null, null, null, null, false)]
    [InlineData("herbstluftwm", null, null, null, null, null, false)]
    [InlineData("ubuntu:GNOME", null, "1", null, null, null, false)]
    [InlineData("GNOME", null, null, "/run/user/1000/sway-ipc.sock", null, null, false)]
    [InlineData("GNOME", null, null, null, "abc123", null, false)]
    [InlineData("GNOME", null, null, null, null, "/run/user/1000/i3.sock", false)]
    [InlineData("ubuntu:GNOME", "ubuntu", null, null, null, null, true)]
    [InlineData("KDE", "plasma", null, null, null, null, true)]
    [InlineData("XFCE", "xfce", null, null, null, null, true)]
    [InlineData("COSMIC", "cosmic", null, null, null, null, true)]
    [InlineData(null, null, null, null, null, null, true)]
    public void WindowChrome_DetectsTilingWindowManagersAndNoCsdFlag(
        string? xdgDesktop, string? desktopSession, string? noCsd,
        string? swaySock, string? hyprSig, string? i3Sock, bool expectedCsd)
    {
        Assert.Equal(expectedCsd, WindowChrome.ShouldUseCsd(xdgDesktop, desktopSession, noCsd, swaySock, hyprSig, i3Sock));
    }

    [Fact]
    public void CaptionArea_AreaMatchesButtonsWidthIncludingZeroForTilingWm()
    {
        var saved = CaptionArea.ButtonsWidth;
        try
        {
            CaptionArea.Measured(138);
            Assert.Equal(138, CaptionArea.ButtonsWidth);
            Assert.Equal(new Rect(1512 - 138, 0, 138, CaptionArea.Height), CaptionArea.Area(1512));

            CaptionArea.Measured(0);
            Assert.Equal(0, CaptionArea.ButtonsWidth);
            Assert.Equal(default, CaptionArea.Area(1512));
        }
        finally
        {
            CaptionArea.Measured(saved);
        }
    }

    // ── CaptionArea.KeepClear & Overlaps ──────────────────────────────────────

    [Fact]
    public void CaptionArea_DetectsOverlapAndKeepClearMovesControlOutOfButtons()
    {
        HeadlessFixture.OnUi(() =>
        {
            var saved = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                // Without KeepClear: top-right button overlaps the 138×48 caption strip
                var rawButton = new OpenGrindButton(OpenGrindButton.Words("Share"), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
                {
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 8, 12, 0),
                };
                var rawRoot = new Grid { Children = { rawButton } };
                var w1 = HeadlessFixture.Mount(rawRoot, width: 1200, height: 700);
                try
                {
                    var overlaps = CaptionArea.Overlaps(rawRoot);
                    Assert.NotEmpty(overlaps);
                }
                finally { w1.Close(); }

                // With KeepClear: right margin shifts past 138 + 12 = 150 px -> 0 overlaps
                var clearButton = new OpenGrindButton(OpenGrindButton.Words("Share"), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
                {
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 8, 12, 0),
                };
                CaptionArea.KeepClear(clearButton);
                var clearRoot = new Grid { Children = { clearButton } };
                var w2 = HeadlessFixture.Mount(clearRoot, width: 1200, height: 700);
                try
                {
                    clearRoot.UpdateLayout();
                    w2.UpdateLayout();
                    var overlaps = CaptionArea.Overlaps(clearRoot);
                    Assert.Empty(overlaps);
                    Assert.True(clearButton.Margin.Right >= 150, $"Expected right margin >= 150, got {clearButton.Margin.Right}");
                }
                finally { w2.Close(); }

                // Under a tiling WM (ButtonsWidth == 0), flush top-right button has 0 overlaps
                CaptionArea.Measured(0);
                var tilingButton = new OpenGrindButton(OpenGrindButton.Words("Share"), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
                {
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 8, 12, 0),
                };
                var tilingRoot = new Grid { Children = { tilingButton } };
                var w3 = HeadlessFixture.Mount(tilingRoot, width: 1200, height: 700);
                try
                {
                    Assert.Empty(CaptionArea.Overlaps(tilingRoot));
                }
                finally { w3.Close(); }
            }
            finally
            {
                CaptionArea.Measured(saved);
            }
        });
    }

    // ── RootView, AppModel, Sidebar, Theme switching, Recovery & MainWindow ───

    [Fact]
    public void RootView_NavigatesSectionsTogglesSidebarSwitchesAppearanceAndShowsRecovery()
    {
        HeadlessFixture.OnUi(() =>
        {
            var saved = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            var options = LaunchOptions.Parse(["--data-root=" + tempDir, "--no-credential-store", "--appearance=light"]);
            var app = new AppModel(options) { PreloadsSpeech = false };
            app.StopWatchingNetwork();
            var root = new RootView(app);
            var window = HeadlessFixture.Mount(root, width: 1512, height: 945);
            try
            {
                Assert.Equal(AppModel.Section.Home, app.CurrentSection);
                Assert.False(Palette.IsDark);
                Assert.Equal(Palette.Hex(0xEDEEF3), Palette.Base.Color);
                Assert.Empty(CaptionArea.Overlaps(root));

                foreach (var section in new[]
                {
                    AppModel.Section.Explore,
                    AppModel.Section.Lists,
                    AppModel.Section.Companies,
                    AppModel.Section.Feed,
                    AppModel.Section.History,
                    AppModel.Section.Settings,
                    AppModel.Section.Share,
                    AppModel.Section.Home,
                })
                {
                    app.Go(section);
                    window.UpdateLayout();
                    Assert.Equal(section, app.CurrentSection);
                    Assert.Equal(section, app.SidebarLit);
                    Assert.Empty(CaptionArea.Overlaps(root));
                }

                // Sidebar toggle hides and restores sidebar cleanly
                var initialShow = app.Defaults.ShowSidebar;
                root.Screen.ToggleSidebarFromKeyboard();
                window.UpdateLayout();
                Assert.NotEqual(initialShow, app.Defaults.ShowSidebar);
                root.Screen.ToggleSidebarFromKeyboard();
                window.UpdateLayout();
                Assert.Equal(initialShow, app.Defaults.ShowSidebar);

                // Dark / Light appearance switch repaints Palette live
                app.Appearance = AppAppearance.Dark;
                window.UpdateLayout();
                Assert.True(Palette.IsDark);
                Assert.Equal(Palette.Hex(0x0B0C10), Palette.Base.Color);

                app.Appearance = AppAppearance.Light;
                window.UpdateLayout();
                Assert.False(Palette.IsDark);

                // Recovery mode swaps cleanly and returns cleanly
                app.TourShowsRecovery = true;
                window.UpdateLayout();
                Assert.True(app.IsRecovery);
                app.TourShowsRecovery = false;
                window.UpdateLayout();
                Assert.False(app.IsRecovery);
            }
            finally
            {
                window.Close();
                CaptionArea.Measured(saved);
            }
        });
    }

    [Fact]
    public void MainWindow_UsesSignalDefaultAndMinimumSizes()
    {
        HeadlessFixture.OnUi(() =>
        {
            var options = LaunchOptions.Parse(["--data-root=" + tempDir, "--no-credential-store", "--appearance=dark"]);
            var app = new AppModel(options) { PreloadsSpeech = false };
            app.StopWatchingNetwork();
            var window = new MainWindow(app);
            window.Show();
            try
            {
                Assert.Equal(1512, window.Width);
                Assert.Equal(945, window.Height);
                Assert.Equal(1100, window.MinWidth);
                Assert.Equal(680, window.MinHeight);
                Assert.Equal("OpenGrind", window.Title);
                Assert.NotNull(window.Root);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
