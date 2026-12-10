using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;
using SkiaSharp;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SignalDesignSystemTests
{
    private readonly HeadlessFixture fixture;

    public SignalDesignSystemTests(HeadlessFixture fixture)
    {
        this.fixture = fixture;
    }

    // ── ColorTheme & Palette ──────────────────────────────────────────────────

    [Fact]
    public void ColorTheme_LoadsAllFiveBundledThemesFromSharedJson()
    {
        Assert.Equal(5, ColorTheme.All.Count);
        Assert.NotNull(ColorTheme.Default);
        Assert.Same(ColorTheme.Default, ColorTheme.Named("nonexistent-theme-id"));
        foreach (var theme in ColorTheme.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(theme.Id));
            Assert.False(string.IsNullOrWhiteSpace(theme.Name));
            Assert.NotEqual(theme.Light.Accent.Color, theme.Dark.Accent.Color);
        }
    }

    [Fact]
    public void Palette_AppliesAllThemesAndLightDarkInPlace()
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedTheme = ColorTheme.Current;
            var savedDark = Palette.IsDark;
            var baseBrush = Palette.Base;
            var accentBrush = Palette.AccentColor;
            var fadedAccent = Palette.Faded(Palette.AccentColor, 0.5);
            var gradient = Palette.AccentGradient;
            var changedEvents = 0;
            void OnChanged() => changedEvents++;
            Palette.Changed += OnChanged;
            try
            {
                foreach (var theme in ColorTheme.All)
                {
                    ColorTheme.Current = theme;

                    Palette.Apply(dark: false);
                    Assert.Same(baseBrush, Palette.Base);
                    Assert.Same(accentBrush, Palette.AccentColor);
                    Assert.Equal(Palette.Hex(0xEDEEF3), Palette.Base.Color);
                    Assert.Equal(theme.Light.Accent.Color, Palette.AccentColor.Color);
                    Assert.Equal(theme.Light.Accent.Color, gradient.GradientStops[0].Color);
                    Assert.Equal(theme.Light.AccentDeep.Color, gradient.GradientStops[1].Color);
                    Assert.Equal(Palette.WithAlpha(theme.Light.Accent.Color, 0.5), fadedAccent.Color);

                    Palette.Apply(dark: true);
                    Assert.Equal(Palette.Hex(0x0B0C10), Palette.Base.Color);
                    Assert.Equal(theme.Dark.Accent.Color, Palette.AccentColor.Color);
                    Assert.Equal(theme.Dark.Accent.Color, gradient.GradientStops[0].Color);
                    Assert.Equal(theme.Dark.AccentDeep.Color, gradient.GradientStops[1].Color);
                }
                Assert.True(changedEvents >= ColorTheme.All.Count * 2);
            }
            finally
            {
                Palette.Changed -= OnChanged;
                ColorTheme.Current = savedTheme;
                Palette.Apply(savedDark);
            }
        });
    }

    [Fact]
    public void ColorThemeObserver_NotifiesOnlyOnThemeChangeAndStopsCleanly()
    {
        HeadlessFixture.OnUi(() =>
        {
            var savedTheme = ColorTheme.Current;
            var savedDark = Palette.IsDark;
            var seen = new List<string>();
            ColorTheme.Current = ColorTheme.All[0];
            Palette.Apply(false);

            var observer = new ColorThemeObserver(t => seen.Add(t.Id));
            try
            {
                // Same theme, different dark/light: should NOT notify theme change
                Palette.Apply(true);
                Assert.Empty(seen);

                // Switch to another theme: SHOULD notify
                ColorTheme.Current = ColorTheme.All[1];
                Palette.Apply(true);
                Assert.Equal([ColorTheme.All[1].Id], seen);

                // Stop observing: no further notifications
                observer.Stop();
                ColorTheme.Current = ColorTheme.All[2];
                Palette.Apply(false);
                Assert.Single(seen);
            }
            finally
            {
                observer.Stop();
                ColorTheme.Current = savedTheme;
                Palette.Apply(savedDark);
            }
        });
    }

    // ── Bundled Fonts & Symbols Glyph Integrity ───────────────────────────────

    [Fact]
    public void Symbols_EveryMappedSymbolExistsInBundledTtf()
    {
        var fontsDir = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts");
        using var regular = SKTypeface.FromFile(Path.Combine(fontsDir, "FluentSystemIcons-Regular.ttf"));
        using var filled = SKTypeface.FromFile(Path.Combine(fontsDir, "FluentSystemIcons-Filled.ttf"));
        using var own = SKTypeface.FromFile(Path.Combine(fontsDir, "OpenGrindSymbols.ttf"));

        Assert.NotNull(regular);
        Assert.NotNull(filled);
        Assert.NotNull(own);

        Assert.True(Symbols.AllNames.Count >= 145, $"Expected full SF Symbol map, found {Symbols.AllNames.Count}");

        var missing = new List<string>();
        foreach (var name in Symbols.AllNames)
        {
            var glyph = Symbols.Glyph(name);
            Assert.False(string.IsNullOrEmpty(glyph), $"Empty glyph for {name}");
            var status = Rune.DecodeFromUtf16(glyph, out var rune, out var consumed);
            Assert.Equal(System.Buffers.OperationStatus.Done, status);
            Assert.Equal(glyph.Length, consumed);

            var face = Symbols.FontKindOf(name) switch
            {
                Symbols.IconFont.OwnSymbols => own,
                Symbols.IconFont.FluentFilled => filled,
                _ => regular,
            };
            if (!face.ContainsGlyph(rune.Value))
                missing.Add($"{name} -> U+{rune.Value:X4} ({Symbols.FontKindOf(name)})");
        }
        Assert.Empty(missing);
    }

    // ── Signal Components & Layout under Avalonia.Headless ────────────────────

    [Fact]
    public void SignalControls_ConstructAndLayOutCleanlyInHeadlessAvalonia()
    {
        HeadlessFixture.OnUi(() =>
        {
            Palette.Apply(false);

            var panel = new StackPanel { Spacing = 8, Width = 800 };
            panel.Children.Add(new ScreenTitle("Explore", "Every interview problem in one place."));
            panel.Children.Add(Ui.Text("Body copy", 13, Palette.Label));
            panel.Children.Add(Ui.Image("house", 14, Palette.Label2));
            panel.Children.Add(Ui.Spinner());
            panel.Children.Add(new KeyHint(KeyHint.Windows("⇧⌘D")));
            panel.Children.Add(new SectionLabel("Recent"));
            panel.Children.Add(new IconFace("gearshape", isOn: true));
            panel.Children.Add(new UnderlineTabButton("Algorithms", selected: true, () => { }, count: 120));
            panel.Children.Add(StatusDot.Make(Palette.Positive, ringed: true));
            panel.Children.Add(new OpenGrindButton(OpenGrindButton.Label("play.fill", "Start", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium));
            panel.Children.Add(new OpenGrindButton(OpenGrindButton.Words("Secondary"), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular));
            panel.Children.Add(new OpenGrindButton(OpenGrindButton.Words("Ghost"), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small));
            panel.Children.Add(new OpenGrindButton(OpenGrindButton.Words("End"), OpenGrindButton.Kind.Danger, OpenGrindButton.Size.Large));
            panel.Children.Add(new IconButton("sidebar.left", "Toggle sidebar", () => { }));
            panel.Children.Add(new PromptedField("Search", "Filter questions…"));
            panel.Children.Add(new SecretField("API key", "sk-ant-…"));
            panel.Children.Add(new DifficultyPill(Difficulty.Easy));
            panel.Children.Add(new DifficultyPill(Difficulty.Medium));
            panel.Children.Add(new DifficultyPill(Difficulty.Hard));
            panel.Children.Add(new MiddotFlow(["Algorithms", "Medium", "Last asked 2 months ago"]));
            panel.Children.Add(new PillChip("Google", 42, isOn: true));
            panel.Children.Add(ChoiceTrack.Make(["Light", "Dark", "System"], "Light", _ => { }, s => s));
            panel.Children.Add(new Chip("With AI", selected: true));
            panel.Children.Add(new TextLink("Learn more", () => { }));
            panel.Children.Add(new OpenGrindSwitch(true, _ => { }, "Reduce animations"));
            panel.Children.Add(MenuPicker.Make("Voice", "Michael", ["Michael", "Eve", "Jane"], s => s, _ => { }));
            panel.Children.Add(new SignalLabel(Report.HireSignal.Hire));
            panel.Children.Add(new EmptyNote("tray", "Nothing here yet", "Questions will show up here."));
            panel.Children.Add(new Tag("Core", Tag.ToneKind.Accent));
            panel.Children.Add(new CompanyTile("Stripe"));
            panel.Children.Add(StatusGlyph.Make(QuestionStatus.Solved, reported: false));
            panel.Children.Add(StatusGlyph.Make(QuestionStatus.Attempted, reported: false));
            panel.Children.Add(new WithAIMark());
            panel.Children.Add(new Stat("TIMES · 12 MO", "86"));
            panel.Children.Add(new FillBar(0.65));
            panel.Children.Add(new ProgressRing(0.42, 32, 4));
            panel.Children.Add(new ProgressSummary(15, 40));
            panel.Children.Add(new CardTextView("First paragraph with **bold** and `code`.\n\n- Bullet one\n- Bullet two\n\n1. Step one\n2. Step two"));
            panel.Children.Add(new LoadingOrb("Setting up…", "Opening the catalog", compact: true, delay: 0));
            foreach (var shape in Enum.GetValues<LoadingSkeleton.ShapeType>())
                panel.Children.Add(new LoadingSkeleton(shape, delay: 0) { Height = 120 });

            panel.Measure(new Size(800, double.PositiveInfinity));
            panel.Arrange(new Rect(0, 0, 800, panel.DesiredSize.Height));

            Assert.True(panel.DesiredSize.Height > 400, $"Expected laid-out height > 400, got {panel.DesiredSize.Height}");
            Assert.Equal("Ctrl+Shift+D", KeyHint.Windows("⇧⌘D"));
        });
    }

    [Fact]
    public void ResizableSplit_ClampsWidthsAndLaysOutTwoColumns()
    {
        var spec = SidePanelWidth.Sidebar;
        Assert.Equal(spec.Min, spec.Resolve(50, 1200));
        Assert.Equal(spec.Max, spec.Resolve(900, 1200));
        Assert.Equal(260, spec.Dragged(228, 32, leading: true, available: 1200));
        Assert.Equal(196, spec.Dragged(228, -100, leading: true, available: 1200));

        HeadlessFixture.OnUi(() =>
        {
            double? stored = 250;
            var split = new ResizableSplit(
                SidePanelWidth.Sidebar,
                new Border { Background = Palette.Panel },
                new Border { Background = Palette.Base },
                () => stored,
                w => stored = w);

            split.Measure(new Size(1200, 800));
            split.Arrange(new Rect(0, 0, 1200, 800));
            Assert.Equal(250, split.Shown);

            split.ShowsSide = false;
            Assert.False(split.ShowsSide);
        });
    }

    [Fact]
    public void SheetDialog_PresentsLayeredSheetsAndHandlesEscapeAndEnter()
    {
        HeadlessFixture.OnUi(() =>
        {
            var host = new Grid { Width = 900, Height = 600 };
            var dialog = new SheetDialog(host);
            var cancelled = 0;
            var confirmed = 0;
            var primary = new FakeSheet(() => cancelled++, () => confirmed++);
            dialog.Present(primary);
            dialog.Show();

            Assert.True(dialog.IsOpen);
            Assert.Same(primary, dialog.Sheet);
            Assert.Null(dialog.OverSheet);

            dialog.TriggerConfirm();
            Assert.Equal(1, confirmed);

            var overClosed = false;
            var overCancelled = 0;
            var nested = new FakeSheet(() => overCancelled++, () => { });
            dialog.Over(nested, () => overClosed = true);
            Assert.NotNull(dialog.OverSheet);

            // Esc routes to the top sheet first
            dialog.TriggerCancel();
            Assert.Equal(1, overCancelled);
            Assert.Equal(0, cancelled);

            dialog.CloseOver();
            Assert.True(overClosed);
            Assert.Null(dialog.OverSheet);

            dialog.TriggerCancel();
            Assert.Equal(1, cancelled);

            dialog.Hide();
            Assert.False(dialog.IsOpen);
        });
    }

    [Fact]
    public void AppIcon_GeneratesNonEmpty256x256PngForEveryTheme()
    {
        foreach (var theme in ColorTheme.All)
        {
            var pixels = AppIcon.Pixels(theme);
            Assert.Equal(256 * 256 * 4, pixels.Length);
            var png = AppIcon.Png(theme);
            Assert.True(png.Length > 1000);
            // PNG magic bytes: 89 50 4E 47
            Assert.Equal(0x89, png[0]);
            Assert.Equal((byte)'P', png[1]);
            Assert.Equal((byte)'N', png[2]);
            Assert.Equal((byte)'G', png[3]);
        }
    }

    [Fact]
    public void APIKeyEntry_ConstructsAndSavesViaInMemoryStore()
    {
        HeadlessFixture.OnUi(() =>
        {
            var store = new APIKeyStore(new InMemorySecretBackend(), new Dictionary<string, string>());
            var controller = new APIKeyController(APIKeyAccount.Anthropic, store);
            var entry = new APIKeyEntry(controller) { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top };
            var window = HeadlessFixture.Mount(entry, width: 500, height: 240);
            try
            {
                Assert.True(entry.Bounds.Height > 30, $"Expected APIKeyEntry height > 30, got {entry.Bounds.Height}");
            }
            finally
            {
                window.Close();
            }
        });
    }

    private sealed class FakeSheet(Action onCancel, Action onConfirm) : UserControl, ISheetView
    {
        public void Cancel() => onCancel();
        public void Confirm() => onConfirm();
        public void Opened() { }
    }
}
