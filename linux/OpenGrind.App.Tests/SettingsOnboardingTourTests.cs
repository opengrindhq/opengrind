using System.Buffers.Binary;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SettingsOnboardingTourTests : IDisposable
{
    private readonly string tempDir;

    public SettingsOnboardingTourTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-linux-t8-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static void ForceLayout(Window window, Control root, double width, double height)
    {
        window.Width = width;
        window.Height = height;
        Dispatcher.UIThread.RunJobs();
        root.UpdateLayout();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static (int Width, int Height) ReadPngDimensions(byte[] png)
    {
        Assert.True(png.Length > 24, $"PNG too small ({png.Length} bytes).");
        byte[] sig = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        Assert.Equal(sig, png[..8]);
        var w = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4));
        var h = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4));
        return (w, h);
    }

    [Theory]
    [InlineData(1800, 1000)]
    [InlineData(1100, 700)]
    public void SettingsScreen_RendersAllNinePanes_WithZeroCaptionOverlaps(double width, double height)
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedButtons = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: width, height: height);
                try
                {
                    foreach (var pane in Enum.GetValues<SettingsPane>())
                    {
                        app.ShowSettings(pane);
                        ForceLayout(window, root, width, height);

                        var screen = root.GetVisualDescendants().OfType<SettingsScreen>().FirstOrDefault();
                        Assert.NotNull(screen);
                        var paneView = root.GetVisualDescendants().OfType<SettingsPaneView>().FirstOrDefault();
                        Assert.NotNull(paneView);
                        Assert.Equal(pane, paneView.Pane);

                        var overlaps = CaptionArea.Overlaps(root);
                        Assert.True(overlaps.Count == 0, $"Settings/{pane} at {width}x{height} overlapped caption area: {string.Join("; ", overlaps)}");
                    }
                }
                finally { window.Close(); }
            }
            finally
            {
                CaptionArea.Measured(savedButtons);
            }
        });
    }

    [Fact]
    public void AppearancePane_SwitchesThemeAndColorThemeLive()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevTheme = ColorTheme.Current;
            var prevDark = Palette.IsDark;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var root = new RootView(app);
                var window = HeadlessFixture.Mount(root, width: 1400, height: 900);
                try
                {
                    app.ShowSettings(SettingsPane.Appearance);
                    ForceLayout(window, root, 1400, 900);

                    var themeTiles = root.GetVisualDescendants().OfType<ThemeTiles>().FirstOrDefault();
                    var swatches = root.GetVisualDescendants().OfType<ColorSwatches>().FirstOrDefault();
                    Assert.NotNull(themeTiles);
                    Assert.NotNull(swatches);

                    app.Appearance = AppAppearance.Dark;
                    app.ColorTheme = ColorTheme.Named("ocean");
                    ForceLayout(window, root, 1400, 900);

                    Assert.True(Palette.IsDark);
                    Assert.Equal("ocean", ColorTheme.Current.Id);
                    Assert.Equal(ColorTheme.Named("ocean").Dark.Accent.Color, Palette.AccentColor.Color);

                    app.Appearance = AppAppearance.Light;
                    app.ColorTheme = ColorTheme.Default;
                    ForceLayout(window, root, 1400, 900);
                    Assert.False(Palette.IsDark);
                }
                finally { window.Close(); }
            }
            finally
            {
                ColorTheme.Current = prevTheme;
                Palette.Apply(prevDark);
            }
        });
    }

    [Fact]
    public void OnboardingView_RendersChecksAndToolchainsPages_AndCompletesOnboarding()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            app.Defaults.OnboardingDone = false;
            app.IsOnboardingPresented = true;
            var closed = false;
            var onboarding = new OnboardingView(app, () => closed = true);
            var window = HeadlessFixture.Mount(onboarding, width: OnboardingView.SheetWidth, height: OnboardingView.SheetHeight);
            try
            {
                ForceLayout(window, onboarding, OnboardingView.SheetWidth, OnboardingView.SheetHeight);

                var checksText = onboarding.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
                Assert.Contains("Welcome to OpenGrind", checksText);
                Assert.Contains("Practice", checksText);

                onboarding.Confirm();
                ForceLayout(window, onboarding, OnboardingView.SheetWidth, OnboardingView.SheetHeight);
                Assert.False(closed);

                var toolchainsText = onboarding.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
                Assert.Contains("Languages", toolchainsText);

                onboarding.Confirm();
                Assert.True(closed);
                Assert.True(app.Defaults.OnboardingDone);
                Assert.False(app.IsOnboardingPresented);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void AddVoiceSheet_And_ClipWaveform_ComputePeaksAndCancelCleanly()
    {
        Assert.Empty(ClipWaveform.Peaks([]));
        var peaks = ClipWaveform.Peaks([0.2f, -0.5f, 0.1f, 0.8f], bars: 2);
        Assert.Equal(2, peaks.Length);
        Assert.Equal(1.0f, peaks[1], 3);
        Assert.True(peaks[0] < peaks[1]);

        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            app.PresentAddVoice(null);
            Assert.NotNull(app.AddVoice);
            var closed = false;
            var sheet = new AddVoiceSheet(app, app.AddVoice!, () => closed = true);
            var window = HeadlessFixture.Mount(sheet, width: 620, height: 680);
            try
            {
                ForceLayout(window, sheet, 620, 680);

                var titles = sheet.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
                Assert.Contains("Add a voice", titles);

                sheet.Cancel();
                Assert.True(closed);
                Assert.Null(app.AddVoice);
            }
            finally { window.Close(); }
        });
    }

    private static void RunUiAsync(Func<Task> action)
    {
        HeadlessFixture.OnUi(() =>
        {
            var prev = SynchronizationContext.Current;
            SynchronizationContext.SetSynchronizationContext(new AvaloniaSynchronizationContext());
            try
            {
                var frame = new DispatcherFrame();
                Exception? failure = null;
                async Task Run()
                {
                    try { await action(); }
                    catch (Exception ex) { failure = ex; }
                    finally { Dispatcher.UIThread.Post(() => frame.Continue = false); }
                }
                _ = Run();
                Dispatcher.UIThread.PushFrame(frame);
                if (failure is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(prev);
            }
        });
    }

    [Fact]
    public void WindowSnapshot_WritesValidNonBlankPng_ForRootViewAndCenteredSheet()
    {
        RunUiAsync(async () =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var root = new RootView(app);
            var window = HeadlessFixture.Mount(root, width: 1200, height: 800);
            try
            {
                app.Go(AppModel.Section.Home);
                ForceLayout(window, root, 1200, 800);

                var rootPath = Path.Combine(tempDir, "home.png");
                await WindowSnapshot.Save(root, rootPath, 1200, 800);

                Assert.True(File.Exists(rootPath));
                var rootBytes = await File.ReadAllBytesAsync(rootPath);
                var (rw, rh) = ReadPngDimensions(rootBytes);
                Assert.Equal(1200, rw);
                Assert.Equal(800, rh);
                Assert.True(rootBytes.Length > 5_000, $"Rendered home.png looks blank ({rootBytes.Length} bytes).");

                var onboarding = new OnboardingView(app, () => { });
                var dialog = new SheetDialog(root.SheetLayer);
                dialog.Present(onboarding);
                _ = dialog.ShowAsync();
                ForceLayout(window, root, 1200, 800);

                var sheetPath = Path.Combine(tempDir, "onboarding-2.png");
                await WindowSnapshot.Save(onboarding, sheetPath, (int)OnboardingView.SheetWidth, (int)OnboardingView.SheetHeight);
                dialog.Hide();

                Assert.True(File.Exists(sheetPath));
                var sheetBytes = await File.ReadAllBytesAsync(sheetPath);
                var (sw, sh) = ReadPngDimensions(sheetBytes);
                Assert.Equal((int)OnboardingView.SheetWidth, sw);
                Assert.Equal((int)OnboardingView.SheetHeight, sh);
                Assert.True(sheetBytes.Length > 5_000, $"Rendered onboarding-2.png looks blank ({sheetBytes.Length} bytes).");
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void SharedTour_ReadsSharedTourJson()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var tourPath = Path.Combine(repoRoot, "shared", "tour.json");
        Assert.True(File.Exists(tourPath), $"Missing {tourPath}");

        var tour = SharedTour.Read(tourPath);
        Assert.Equal(1512, tour.Width);
        Assert.Equal(945, tour.Height);
        Assert.Contains(tour.Stops, s => s.Id == "home" && s.Open == "home");
        Assert.Contains(tour.Stops, s => s.Id == "settings-account" && s.Open == "settings:account");
        Assert.Contains(tour.Stops, s => s.Id == "onboarding" && s.Open == "onboarding");
    }

    [Fact]
    public void StatementView_InlineFallback_AutoSizesWithoutClipping()
    {
        HeadlessFixture.OnUi(() =>
        {
            var view = new StatementView(new StatementContent(
                markdown: "Intro paragraph.\n\n### Example\n\n```\nInput: [2, 7]\nOutput: [0, 1]\n```\n\n### Constraints\n\n- `n <= 10^4`"));
            var window = HeadlessFixture.Mount(view, width: 700, height: 600);
            try
            {
                ForceLayout(window, view, 700, 600);
                var web = view.GetVisualDescendants().OfType<StatementWebView>().First();
                Assert.True(double.IsNaN(web.Height), "Inline fallback must clear estimated fixed Height to avoid clipping.");
                Assert.True(web.Bounds.Height > 140, $"Expected full multi-block height > 140, got {web.Bounds.Height}.");
                var texts = web.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Example", texts);
                Assert.Contains(texts, t => t.Contains("Input: [2, 7]", StringComparison.Ordinal));
                Assert.Contains(texts, t => t.Contains("n <= 10^4", StringComparison.Ordinal));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void NavigationCheck_RunsEndToEndWithZeroFailures()
    {
        var snaps = Path.Combine(tempDir, "snaps");
        Directory.CreateDirectory(snaps);
        RunUiAsync(async () =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir, db =>
            {
                db.ExecuteScript("""
                    INSERT INTO company (cid, id, name, aliases) VALUES (10, 'amazon', 'Amazon', 'AWS');
                    INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on, score) VALUES
                      (10, 1, 50, 25, 45, '2026-10', 99.0),
                      (10, 2, 30, 15, 25, '2026-09', 80.0);
                    INSERT INTO c_stats (cid, tier, reports, questions, times, last_on)
                      VALUES (10, 1, 80, 2, 80, '2026-10');
                    INSERT INTO list (lid, id, name, description, kind, cid, family, band, category_id, n, built_on)
                      VALUES (20, 'dsa-essential-150', 'DSA Essential 150', 'Essential coding problems', 'path', NULL, NULL, NULL, 'dsa', 3, '2026-10-01');
                    INSERT INTO list_item (lid, pos, rid, gid, tier) VALUES
                      (20, 1, 1, NULL, 1),
                      (20, 2, 2, NULL, 1),
                      (20, 3, 3, NULL, 1);
                    INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                      VALUES (21, 'card-context-switch', 'fundamentals', 'os', 'os/memory', 'Process vs thread context switch', 'Compare OS context switching costs.', '', 2, 'card', 'verified', 1);
                    INSERT INTO question_page
                      VALUES (21, CAST('{"id":"card-context-switch","title":"Process vs thread context switch","statement":"Compare OS context switching costs.","answer":"Threads share address space.","points":["TLB flush on process switch","Shared page table for threads"],"theme":"os","difficulty":"medium"}' AS BLOB));
                    UPDATE track SET n = 3 WHERE id = 'os';
                    UPDATE category SET n = 4 WHERE id = 'fundamentals';
                    INSERT INTO question_fts(question_fts) VALUES ('rebuild');
                    INSERT INTO company_fts(company_fts) VALUES ('rebuild');
                    """);
            });
            var root = new RootView(app);
            var window = HeadlessFixture.Mount(root, width: 1512, height: 945);
            try
            {
                ForceLayout(window, root, 1512, 945);

                await NavigationCheck.Run(app, snaps, _ =>
                {
                    ForceLayout(window, root, 1512, 945);
                    return Task.CompletedTask;
                });

                var reportPath = Path.Combine(snaps, "navigation-check.txt");
                Assert.True(File.Exists(reportPath));
                var lines = await File.ReadAllLinesAsync(reportPath);
                var passes = lines.Where(l => l.StartsWith("PASS ", StringComparison.Ordinal)).ToList();
                var fails = lines.Where(l => l.StartsWith("FAIL ", StringComparison.Ordinal)).ToList();
                Assert.True(passes.Count >= 15, $"Expected >=15 PASS checks, got {passes.Count}:\n{string.Join("\n", lines)}");
                Assert.True(fails.Count == 0, $"NavigationCheck failures:\n{string.Join("\n", fails)}");
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void ModelsPane_ClickingGeminiPreset_UpdatesSettingsAndRebuildsVisibleDropdowns()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            app.ChoosePlan(false);
            var pane = new SettingsPaneView(app, SettingsPane.Models);
            var window = HeadlessFixture.Mount(pane, width: 900, height: 800);
            try
            {
                ForceLayout(window, pane, 900, 800);
                Assert.Equal(ModelProvider.Anthropic, app.Settings.Models[ModelRole.Talker].Provider);

                var geminiTile = pane.GetVisualDescendants()
                    .OfType<PresetTile>()
                    .FirstOrDefault(t => Avalonia.Automation.AutomationProperties.GetName(t) == "Budget: Gemini");
                Assert.NotNull(geminiTile);

                geminiTile.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                ForceLayout(window, pane, 900, 800);

                Assert.Equal(ModelProvider.Gemini, app.Settings.Models[ModelRole.Talker].Provider);
                Assert.Equal("gemini-3.5-flash-lite", app.Settings.Models[ModelRole.Talker].Model);
                Assert.Equal(ModelProvider.Gemini, app.Settings.Models[ModelRole.Thinker].Provider);
                Assert.Equal("gemini-3.8-flash", app.Settings.Models[ModelRole.Thinker].Model);

                var talkerProvider = pane.GetVisualDescendants()
                    .OfType<Button>()
                    .FirstOrDefault(b => Avalonia.Automation.AutomationProperties.GetName(b) == "Talker provider");
                Assert.NotNull(talkerProvider);
                var providerLabels = talkerProvider.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
                Assert.Contains("Gemini", providerLabels);

                var talkerModel = pane.GetVisualDescendants()
                    .OfType<Button>()
                    .FirstOrDefault(b => Avalonia.Automation.AutomationProperties.GetName(b) == "Talker model");
                Assert.NotNull(talkerModel);
                var modelLabels = talkerModel.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
                Assert.Contains("Gemini 3.5 Flash-Lite", modelLabels);
            }
            finally { window.Close(); }
        });
    }
}
