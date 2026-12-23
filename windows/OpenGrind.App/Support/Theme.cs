// Ported in part: every colour token and metric, the type helpers and the panel. Missing: `Palette.signal` (no Report type in the app yet)
// and the report timeline's colours' users.
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.Text;

namespace OpenGrind.App;

/// The colour tokens of the "Signal" design (docs/mac/ui.md). Each is one brush that every view shares, recoloured in place when the
/// appearance or the colour theme changes (`Apply`), so a view never branches on the colour scheme itself and a switch is live everywhere.
///
/// Surfaces come in layers: `Base` is the window behind everything (and the sidebar on it), `Panel` the inset content panels, `Raised` the
/// cards and wells on a panel, `Sunken` tracks.
public static class Palette
{
    private sealed record Token(SolidColorBrush Brush, Func<bool, Color> Value);
    private static readonly List<Token> tokens = [];
    private static readonly List<(LinearGradientBrush Brush, Func<bool, Color[]> Stops)> gradients = [];

    /// Whether the dark tokens are on screen.
    public static bool IsDark { get; private set; }
    /// After every change of appearance or theme, for what draws without these brushes (the drawings, the title bar's buttons).
    public static event Action? Changed;

    private static SolidColorBrush Make(Func<bool, Color> value)
    {
        var brush = new SolidColorBrush(value(IsDark));
        tokens.Add(new Token(brush, value));
        return brush;
    }

    private static SolidColorBrush Pair(uint light, uint dark) => Make(d => Hex(d ? dark : light));
    private static SolidColorBrush Pair(Color light, Color dark) => Make(d => d ? dark : light);
    private static SolidColorBrush Accent(Func<ColorTheme.Tones, CSSColor> tone) => Make(d => tone(ColorTheme.Current.ToneSet(d)).Color);

    /// The accent at one opacity in light and another in dark.
    private static SolidColorBrush Shade(double light, double dark) => Make(d => WithAlpha(ColorTheme.Current.ToneSet(d).AccentStroke.Color, d ? dark : light));

    /// A token at an opacity, kept in step with it.
    public static SolidColorBrush Faded(SolidColorBrush token, double opacity)
    {
        var source = tokens.First(t => t.Brush == token);
        if (faded.TryGetValue((source.Brush, opacity), out var made)) return made;
        made = Make(d => WithAlpha(source.Value(d), opacity));
        faded[(source.Brush, opacity)] = made;
        return made;
    }

    private static readonly Dictionary<(SolidColorBrush, double), SolidColorBrush> faded = [];

    // Surfaces
    public static SolidColorBrush Base { get; } = Pair(0xEDEEF3, 0x0B0C10);
    public static SolidColorBrush Panel { get; } = Pair(0xFFFFFF, 0x131419);
    public static SolidColorBrush Raised { get; } = Pair(0xF6F7FA, 0x1A1B22);
    public static SolidColorBrush Raised2 { get; } = Pair(0xEEF0F5, 0x22232C);
    public static SolidColorBrush Sunken { get; } = Pair(0xF3F4F8, 0x0F1014);
    /// A card on a panel (Settings' sections): white with a rim in light, raised in dark.
    public static SolidColorBrush Card { get; } = Pair(0xFFFFFF, 0x1A1B22);
    /// Hairlines between rows, panel borders.
    public static SolidColorBrush Line { get; } = Pair(Rgba(20, 24, 52, 0.075), White(0.065));
    /// Control outlines, keycaps, the rim of anything you can press.
    public static SolidColorBrush Line2 { get; } = Pair(Rgba(20, 24, 52, 0.13), White(0.11));
    /// The 1 pt top edge of a raised control: light catching it.
    public static SolidColorBrush Highlight { get; } = Pair(White(0.9), White(0.05));
    /// The raised thumb of a segmented control.
    public static SolidColorBrush Thumb { get; } = Pair(0xFFFFFF, 0x2A2B35);
    /// An open dropdown's list: white in light, a step above the cards in dark.
    public static SolidColorBrush Menu { get; } = Pair(0xFFFFFF, 0x202129);
    public static SolidColorBrush PanelShadow { get; } = Pair(Rgba(18, 20, 40, 0.07), Rgba(0, 0, 0, 0.35));
    /// Shadow under raised controls (thumbs, the dock, popover cards).
    public static SolidColorBrush DropShadow { get; } = Pair(Rgba(18, 20, 40, 0.12), Rgba(0, 0, 0, 0.45));

    // Text
    public static SolidColorBrush Label { get; } = Pair(0x15161D, 0xECEDF2);
    public static SolidColorBrush Label2 { get; } = Pair(0x565A69, 0xA2A5B3);
    /// The floor for anything that must be read: 4.6:1 on `Base` (light) and on `Raised` (dark).
    public static SolidColorBrush Label3 { get; } = Pair(0x666A79, 0x838696);
    /// An empty field's prompt. Below `Label3` on purpose: it says what goes there and must not pass for something typed.
    public static SolidColorBrush Prompt { get; } = Pair(0x9A9EAC, 0x666977);
    /// Non-text only: bullets, middots, separators in meta lines.
    public static SolidColorBrush Glyph3 { get; } = Pair(Rgba(20, 24, 52, 0.28), White(0.26));

    // Accent: the colour theme on screen's.

    /// The primary action, the current phase, focus, toggles that are on (indigo by default).
    public static SolidColorBrush AccentColor { get; } = Accent(t => t.Accent);
    /// The far end of the accent gradient on buttons, still dark enough for `OnAccent` text.
    public static SolidColorBrush AccentDeep { get; } = Accent(t => t.AccentDeep);
    /// The other half of the brand gradient (cyan by default). Never under text.
    public static SolidColorBrush Accent2 { get; } = Accent(t => t.Accent2);
    /// The accent as text and small glyphs on a panel.
    public static SolidColorBrush AccentText { get; } = Accent(t => t.AccentText);
    public static SolidColorBrush AccentTint { get; } = Accent(t => t.AccentTint);
    public static SolidColorBrush AccentRing { get; } = Accent(t => t.AccentRing);
    /// Text and symbols on the accent: white, or dark on a light accent (Graphite in dark).
    public static SolidColorBrush OnAccent { get; } = Accent(t => t.OnAccent);
    /// Lines and marks drawn in the accent on a panel: figures, the skill radar.
    public static SolidColorBrush AccentStroke { get; } = Accent(t => t.AccentStroke);

    /// Buttons: accent into accentDeep, left to right.
    public static LinearGradientBrush AccentGradient { get; } = Gradient(d => [ColorTheme.Current.ToneSet(d).Accent.Color, ColorTheme.Current.ToneSet(d).AccentDeep.Color]);
    /// The brand: accent into accent2. Marks, progress, switches; never behind text.
    public static LinearGradientBrush BrandGradient { get; } = Gradient(d => [ColorTheme.Current.ToneSet(d).Accent.Color, ColorTheme.Current.ToneSet(d).Accent2.Color]);

    // Semantics: darker than the system colours in light mode and paler in dark, so 11.5 pt text stays above 4.5:1 on its own tint.
    public static SolidColorBrush Positive { get; } = Pair(0x19784A, 0x5FD39A);
    public static SolidColorBrush PositiveFill { get; } = Pair(Rgba(36, 170, 100, 0.12), Rgba(60, 200, 130, 0.13));
    public static SolidColorBrush Warning { get; } = Pair(0x975700, 0xF2B65A);
    public static SolidColorBrush WarningFill { get; } = Pair(Rgba(245, 160, 20, 0.15), Rgba(240, 170, 60, 0.14));
    public static SolidColorBrush Negative { get; } = Pair(0xBE3329, 0xFF8077);
    public static SolidColorBrush NegativeFill { get; } = Pair(Rgba(240, 70, 60, 0.10), Rgba(255, 90, 80, 0.14));
    /// The With AI mark's colour: its own hue, so it is never read as the accent's "act now" or a verdict.
    public static SolidColorBrush Violet { get; } = Pair(0x7B3BD6, 0xC09BFF);
    public static SolidColorBrush VioletFill { get; } = Pair(Rgba(123, 59, 214, 0.10), Rgba(170, 120, 255, 0.16));
    public static SolidColorBrush End { get; } = Pair(0xBE3329, 0xFF7A70);
    public static SolidColorBrush EndFill { get; } = Pair(Rgba(240, 70, 60, 0.10), Rgba(255, 90, 80, 0.14));

    // Older names, kept so every screen speaks one vocabulary
    public static SolidColorBrush Canvas => Panel;
    public static SolidColorBrush Fill { get; } = Pair(Rgba(0, 0, 0, 0.045), White(0.06));
    public static SolidColorBrush Fill2 { get; } = Pair(Rgba(0, 0, 0, 0.028), White(0.035));
    /// A row under the pointer (`Ink.hover` on the Mac).
    public static SolidColorBrush Hover { get; } = Pair(Rgba(20, 24, 52, 0.035), White(0.035));
    public static SolidColorBrush FillSelected => Raised;
    public static SolidColorBrush FillStrong { get; } = Pair(Rgba(0, 0, 0, 0.085), White(0.11));
    /// What isn't done yet of a list's ring or bar.
    public static SolidColorBrush RingTrack { get; } = Pair(0xE4E7EE, 0x22232C);
    /// A list's squares, one for each question: the harder, the darker.
    public static SolidColorBrush SquareEasy { get; } = Shade(0.13, 0.17);
    public static SolidColorBrush SquareMedium { get; } = Shade(0.24, 0.31);
    public static SolidColorBrush SquareHard { get; } = Shade(0.42, 0.5);
    public static SolidColorBrush Hairline => Line;
    public static SolidColorBrush ThumbRing => Line2;

    /// The text and fill of a difficulty pill, 1 easy to 4 expert.
    public static SolidColorBrush LevelInk(int level) => level switch { 1 => Positive, 2 => Warning, 3 => Negative, _ => AccentText };
    public static SolidColorBrush LevelFill(int level) => level switch { 1 => PositiveFill, 2 => WarningFill, 3 => NegativeFill, _ => AccentTint };

    // Report timeline
    public static SolidColorBrush ActualBar { get; } = Pair(0x565A69, 0x8D90A0);
    public static SolidColorBrush ActualBarText { get; } = Pair(0xFFFFFF, 0x0B0C10);
    public static SolidColorBrush OverrunBar { get; } = Pair(0x975700, 0xF2B65A);
    public static SolidColorBrush OverrunBarText { get; } = Pair(0xFFFFFF, 0x1A1B22);

    public static SolidColorBrush Difficulty(OpenGrind.Core.Difficulty difficulty) => difficulty switch
    {
        OpenGrind.Core.Difficulty.Easy => Positive,
        OpenGrind.Core.Difficulty.Medium => Warning,
        _ => Negative,
    };

    public static SolidColorBrush DifficultyFill(OpenGrind.Core.Difficulty difficulty) => difficulty switch
    {
        OpenGrind.Core.Difficulty.Easy => PositiveFill,
        OpenGrind.Core.Difficulty.Medium => WarningFill,
        _ => NegativeFill,
    };

    /// Every token for this appearance and the theme on screen. Brushes change in place, so nothing needs drawing again by hand.
    public static void Apply(bool dark)
    {
        IsDark = dark;
        foreach (var token in tokens) token.Brush.Color = token.Value(dark);
        foreach (var (brush, stops) in gradients)
        {
            var colors = stops(dark);
            for (var i = 0; i < colors.Length; i++) brush.GradientStops[i].Color = colors[i];
        }
        Changed?.Invoke();
    }

    private static LinearGradientBrush Gradient(Func<bool, Color[]> stops)
    {
        var brush = new LinearGradientBrush { StartPoint = new(0, 0.5), EndPoint = new(1, 0.5) };
        var colors = stops(IsDark);
        for (var i = 0; i < colors.Length; i++) brush.GradientStops.Add(new GradientStop { Color = colors[i], Offset = i / (double)(colors.Length - 1) });
        gradients.Add((brush, stops));
        return brush;
    }

    public static Color Hex(uint hex) => Color.FromArgb(255, (byte)(hex >> 16), (byte)(hex >> 8), (byte)hex);
    public static Color Rgba(int r, int g, int b, double a) => Color.FromArgb((byte)Math.Round(a * 255), (byte)r, (byte)g, (byte)b);
    private static Color White(double a) => Rgba(255, 255, 255, a);
    public static Color WithAlpha(Color c, double opacity) => Color.FromArgb((byte)Math.Round(c.A * opacity), c.R, c.G, c.B);
}

/// Metrics shared across screens.
public static class Metrics
{
    /// The window's top row: on the Mac the row the traffic lights sit in; here the row the caption buttons sit in.
    public const double ToolbarHeight = 52;
    /// The gap between panels, and between a panel and the window edge.
    public const double Gutter = 8;
    public const double PanelRadius = 12;
    /// A filter that sits beside a choice track: the track, a menu and a chip are one height.
    public const double FilterHeight = 32;
    /// A one-line field, and what sits beside one.
    public const double FieldHeight = 28;
    /// From a section's panel to its title: the same on every section's first page.
    public const double PageTop = 24;
    public const double SidebarWidth = 228;
    // Every library page has the same left margin, and nothing is centred, so changing page moves no title sideways.
    // Running text alone stops at `ReadingWidth`: everything else on a page uses the width it is given.
    public const double PageMargin = 26;
    public const double ReadingWidth = 820;
    /// The difficulty, or a row's own state, wherever questions are listed.
    public const double DifficultyColumn = 76;
    /// A column of rows is at least this wide: a name, what it says and room between them. Low enough that the default window, with 1,224 points
    /// of content, has two.
    public const double RowColumnMinimum = 590;
    public const double RowColumnGap = 24;
    /// From this much content a form or a document has room for two columns side by side. The default window has it.
    public const double TwoColumnWidth = 1200;
}

/// The type the design sets: the UI face at an exact size, and the mono face for numbers that are data. Which faces those are on Windows
/// is `Typefaces` (Platform).
public static class Font
{
    /// The UI face at an exact size; the design specifies sizes, not text styles.
    public static void Ui(TextBlock text, double size, FontWeight? weight = null)
    {
        text.FontFamily = Typefaces.Ui(size);
        text.FontSize = size;
        text.FontWeight = Typefaces.Weight(weight ?? FontWeights.Normal);
        LineHeight(text, size);
    }

    /// SF Pro's and SF Mono's line: 1.19 of the size. Segoe UI Variable's own is taller (about 1.33), which moved every line of a ported
    /// page down a few points, so the Mac's line is set on each text.
    public static void LineHeight(TextBlock text, double size)
    {
        text.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        text.LineHeight = Math.Round(size * 1.19);
    }

    /// The mono face: code, and the numbers and metadata the design sets in mono (clock, counts, problem numbers, keycaps).
    public static void Mono(TextBlock text, double size, FontWeight? weight = null)
    {
        text.FontFamily = Typefaces.Mono;
        text.FontSize = size;
        text.FontWeight = weight ?? FontWeights.Normal;
        LineHeight(text, size);
    }

    /// A display heading: tracked in by 3.5% of its size.
    public static void Display(TextBlock text, double size, FontWeight? weight = null)
    {
        Ui(text, size, weight ?? FontWeights.Bold);
        text.CharacterSpacing = -35;
    }

    /// Swift's `.tracking(points)` at a size, as XAML's thousandths of an em.
    public static int Tracking(double points, double size) => (int)Math.Round(points / size * 1000);

    public static readonly FontWeight Medium = FontWeights.Medium;
    public static readonly FontWeight Semibold = FontWeights.SemiBold;
    public static readonly FontWeight Bold = FontWeights.Bold;

    // In XAML: og:Font.Size="13" sets the face for that size and the size; og:Font.IsMono="True" the mono face.
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.RegisterAttached("Size", typeof(double), typeof(Font), new PropertyMetadata(0.0, (d, e) => Restyle(d)));
    public static double GetSize(DependencyObject o) => (double)o.GetValue(SizeProperty);
    public static void SetSize(DependencyObject o, double value) => o.SetValue(SizeProperty, value);

    public static readonly DependencyProperty IsMonoProperty =
        DependencyProperty.RegisterAttached("IsMono", typeof(bool), typeof(Font), new PropertyMetadata(false, (d, e) => Restyle(d)));
    public static bool GetIsMono(DependencyObject o) => (bool)o.GetValue(IsMonoProperty);
    public static void SetIsMono(DependencyObject o, bool value) => o.SetValue(IsMonoProperty, value);

    private static void Restyle(DependencyObject o)
    {
        var size = GetSize(o);
        if (size <= 0) return;
        var family = GetIsMono(o) ? Typefaces.Mono : Typefaces.Ui(size);
        switch (o)
        {
            case TextBlock t: t.FontFamily = family; t.FontSize = size; LineHeight(t, size); break;
            case Control c: c.FontFamily = family; c.FontSize = size; break;
        }
    }
}

public static class PanelLook
{
    /// A content panel on the base: its own surface, a hairline rim and a soft drop.
    public static Border Panel(UIElement content, double radius = Metrics.PanelRadius) => new()
    {
        Background = Palette.Panel,
        BorderBrush = Palette.Line,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(radius),
        Child = content,
    };
}

/// One theme's accent tokens as colours, for what draws outside the brushes.
public sealed record AccentColors(Color Accent, Color AccentDeep, Color Accent2, Color AccentText, Color AccentTint, Color AccentRing, Color OnAccent, Color AccentStroke)
{
    public static AccentColors Of(ColorTheme theme, bool dark)
    {
        var t = theme.ToneSet(dark);
        return new(t.Accent.Color, t.AccentDeep.Color, t.Accent2.Color, t.AccentText.Color, t.AccentTint.Color, t.AccentRing.Color, t.OnAccent.Color, t.AccentStroke.Color);
    }

    /// The theme on screen's.
    public static AccentColors Current => Of(ColorTheme.Current, Palette.IsDark);
}

/// A colour picked to go with one of Indigo's tokens (a drawing's own tone), moved to go the same way with another theme's token: its hue
/// turned by as much as the token's, its saturation and brightness scaled by as much. With Indigo's own token it comes out as picked.
public static class ThemeShift
{
    public static Color Of(Color drawn, Color pickedFor, Color movedTo)
    {
        var own = Hsb(drawn);
        var from = Hsb(pickedFor);
        var to = Hsb(movedTo);
        var hue = (own.H - from.H + to.H) % 1;
        if (hue < 0) hue += 1;
        var saturation = Math.Min(1, own.S * to.S / Math.Max(from.S, 0.001));
        var brightness = Math.Min(1, own.B * to.B / Math.Max(from.B, 0.001));
        return FromHsb(hue, saturation, brightness, drawn.A);
    }

    private static (double H, double S, double B) Hsb(Color c)
    {
        double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
        double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), delta = max - min;
        double h = 0;
        if (delta > 0)
        {
            if (max == r) h = (g - b) / delta % 6;
            else if (max == g) h = (b - r) / delta + 2;
            else h = (r - g) / delta + 4;
            h /= 6;
            if (h < 0) h += 1;
        }
        return (h, max == 0 ? 0 : delta / max, max);
    }

    private static Color FromHsb(double h, double s, double v, byte alpha)
    {
        var i = (int)Math.Floor(h * 6) % 6;
        var f = h * 6 - Math.Floor(h * 6);
        double p = v * (1 - s), q = v * (1 - f * s), t = v * (1 - (1 - f) * s);
        var (r, g, b) = i switch { 0 => (v, t, p), 1 => (q, v, p), 2 => (p, v, t), 3 => (p, q, v), 4 => (t, p, v), _ => (v, p, q) };
        return Color.FromArgb(alpha, (byte)Math.Round(r * 255), (byte)Math.Round(g * 255), (byte)Math.Round(b * 255));
    }
}
