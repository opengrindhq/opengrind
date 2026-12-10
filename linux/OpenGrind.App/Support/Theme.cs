using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace OpenGrind.App;

/// The colour tokens of the "Signal" design (`docs/mac/ui.md`). Each token is one shared mutable Avalonia brush
/// recoloured in place on `Apply(dark)` so appearance and theme switches repaint live everywhere.
public static class Palette
{
    private sealed record Token(SolidColorBrush Brush, Func<bool, Color> Value);
    private static readonly List<Token> tokens = [];
    private static readonly List<(LinearGradientBrush Brush, Func<bool, Color[]> Stops)> gradients = [];
    private static readonly Dictionary<(SolidColorBrush, double), SolidColorBrush> faded = [];

    public static bool IsDark { get; private set; }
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

    public static SolidColorBrush Faded(SolidColorBrush token, double opacity)
    {
        var source = tokens.First(t => t.Brush == token);
        if (faded.TryGetValue((source.Brush, opacity), out var made)) return made;
        made = Make(d => WithAlpha(source.Value(d), opacity));
        faded[(source.Brush, opacity)] = made;
        return made;
    }

    // Surfaces
    public static SolidColorBrush Base { get; } = Pair(0xEDEEF3, 0x0B0C10);
    public static SolidColorBrush Panel { get; } = Pair(0xFFFFFF, 0x131419);
    public static SolidColorBrush Raised { get; } = Pair(0xF6F7FA, 0x1A1B22);
    public static SolidColorBrush Raised2 { get; } = Pair(0xEEF0F5, 0x22232C);
    public static SolidColorBrush Sunken { get; } = Pair(0xF3F4F8, 0x0F1014);
    public static SolidColorBrush Card { get; } = Pair(0xFFFFFF, 0x1A1B22);
    public static SolidColorBrush Line { get; } = Pair(Rgba(20, 24, 52, 0.075), White(0.065));
    public static SolidColorBrush Line2 { get; } = Pair(Rgba(20, 24, 52, 0.13), White(0.11));
    public static SolidColorBrush Highlight { get; } = Pair(White(0.9), White(0.05));
    public static SolidColorBrush Thumb { get; } = Pair(0xFFFFFF, 0x2A2B35);
    public static SolidColorBrush Menu { get; } = Pair(0xFFFFFF, 0x202129);
    public static SolidColorBrush PanelShadow { get; } = Pair(Rgba(18, 20, 40, 0.07), Rgba(0, 0, 0, 0.35));
    public static SolidColorBrush DropShadow { get; } = Pair(Rgba(18, 20, 40, 0.12), Rgba(0, 0, 0, 0.45));

    // Text
    public static SolidColorBrush Label { get; } = Pair(0x15161D, 0xECEDF2);
    public static SolidColorBrush Label2 { get; } = Pair(0x565A69, 0xA2A5B3);
    public static SolidColorBrush Label3 { get; } = Pair(0x666A79, 0x838696);
    public static SolidColorBrush Prompt { get; } = Pair(0x9A9EAC, 0x666977);
    public static SolidColorBrush Glyph3 { get; } = Pair(Rgba(20, 24, 52, 0.28), White(0.26));

    // Accent
    public static SolidColorBrush AccentColor { get; } = Accent(t => t.Accent);
    public static SolidColorBrush AccentDeep { get; } = Accent(t => t.AccentDeep);
    public static SolidColorBrush Accent2 { get; } = Accent(t => t.Accent2);
    public static SolidColorBrush AccentText { get; } = Accent(t => t.AccentText);
    public static SolidColorBrush AccentTint { get; } = Accent(t => t.AccentTint);
    public static SolidColorBrush AccentRing { get; } = Accent(t => t.AccentRing);
    public static SolidColorBrush OnAccent { get; } = Accent(t => t.OnAccent);
    public static SolidColorBrush AccentStroke { get; } = Accent(t => t.AccentStroke);

    public static LinearGradientBrush AccentGradient { get; } = Gradient(d => [ColorTheme.Current.ToneSet(d).Accent.Color, ColorTheme.Current.ToneSet(d).AccentDeep.Color]);
    public static LinearGradientBrush BrandGradient { get; } = Gradient(d => [ColorTheme.Current.ToneSet(d).Accent.Color, ColorTheme.Current.ToneSet(d).Accent2.Color]);

    // Semantics
    public static SolidColorBrush Positive { get; } = Pair(0x19784A, 0x5FD39A);
    public static SolidColorBrush PositiveFill { get; } = Pair(Rgba(36, 170, 100, 0.12), Rgba(60, 200, 130, 0.13));
    public static SolidColorBrush Warning { get; } = Pair(0x975700, 0xF2B65A);
    public static SolidColorBrush WarningFill { get; } = Pair(Rgba(245, 160, 20, 0.15), Rgba(240, 170, 60, 0.14));
    public static SolidColorBrush Negative { get; } = Pair(0xBE3329, 0xFF8077);
    public static SolidColorBrush NegativeFill { get; } = Pair(Rgba(240, 70, 60, 0.10), Rgba(255, 90, 80, 0.14));
    public static SolidColorBrush Violet { get; } = Pair(0x7B3BD6, 0xC09BFF);
    public static SolidColorBrush VioletFill { get; } = Pair(Rgba(123, 59, 214, 0.10), Rgba(170, 120, 255, 0.16));
    public static SolidColorBrush End { get; } = Pair(0xBE3329, 0xFF7A70);
    public static SolidColorBrush EndFill { get; } = Pair(Rgba(240, 70, 60, 0.10), Rgba(255, 90, 80, 0.14));

    // Shared vocabulary aliases
    public static SolidColorBrush Canvas => Panel;
    public static SolidColorBrush Fill { get; } = Pair(Rgba(0, 0, 0, 0.045), White(0.06));
    public static SolidColorBrush Fill2 { get; } = Pair(Rgba(0, 0, 0, 0.028), White(0.035));
    public static SolidColorBrush Hover { get; } = Pair(Rgba(20, 24, 52, 0.035), White(0.035));
    public static SolidColorBrush FillSelected => Raised;
    public static SolidColorBrush FillStrong { get; } = Pair(Rgba(0, 0, 0, 0.085), White(0.11));
    public static SolidColorBrush Hairline => Line;
    public static SolidColorBrush ThumbRing => Line2;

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

    public static void Apply(bool dark)
    {
        IsDark = dark;
        foreach (var token in tokens) token.Brush.Color = token.Value(dark);
        foreach (var (brush, stops) in gradients)
        {
            var colors = stops(dark);
            for (var i = 0; i < colors.Length; i++) brush.GradientStops[i].Color = colors[i];
        }
        SystemAccent.Apply(ColorTheme.Current);
        Changed?.Invoke();
    }

    private static LinearGradientBrush Gradient(Func<bool, Color[]> stops)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
        };
        var colors = stops(IsDark);
        for (var i = 0; i < colors.Length; i++)
            brush.GradientStops.Add(new GradientStop { Color = colors[i], Offset = i / (double)(colors.Length - 1) });
        gradients.Add((brush, stops));
        return brush;
    }

    public static Color Hex(uint hex) => Color.FromArgb(255, (byte)(hex >> 16), (byte)(hex >> 8), (byte)hex);
    public static Color Rgba(int r, int g, int b, double a) => Color.FromArgb((byte)Math.Round(a * 255), (byte)r, (byte)g, (byte)b);
    private static Color White(double a) => Rgba(255, 255, 255, a);
    public static Color WithAlpha(Color c, double opacity) => Color.FromArgb((byte)Math.Round(c.A * opacity), c.R, c.G, c.B);
}

public static class Metrics
{
    public const double ToolbarHeight = 52;
    public const double Gutter = 8;
    public const double PanelRadius = 12;
    public const double FilterHeight = 32;
    public const double FieldHeight = 28;
    public const double PageTop = 24;
    public const double SidebarWidth = 228;
    public const double PageMargin = 26;
    public const double ReadingWidth = 820;
    public const double DifficultyColumn = 76;
    public const double RowColumnMinimum = 590;
    public const double RowColumnGap = 24;
    public const double TwoColumnWidth = 1200;
}

public static class Font
{
    public static void Ui(TextBlock text, double size, FontWeight? weight = null)
    {
        text.FontFamily = Typefaces.Ui(size);
        text.FontSize = size;
        text.FontWeight = Typefaces.Weight(weight ?? FontWeight.Normal);
        LineHeight(text, size);
    }

    public static void LineHeight(TextBlock text, double size)
    {
        text.LineHeight = Math.Round(size * 1.19);
    }

    public static void Mono(TextBlock text, double size, FontWeight? weight = null)
    {
        text.FontFamily = Typefaces.Mono;
        text.FontSize = size;
        text.FontWeight = weight ?? FontWeight.Normal;
        LineHeight(text, size);
    }

    public static void Display(TextBlock text, double size, FontWeight? weight = null)
    {
        Ui(text, size, weight ?? FontWeight.Bold);
        text.LetterSpacing = -0.035 * size;
    }

    /// Converts tracking points to Avalonia `LetterSpacing` (device-independent pixels).
    public static double Tracking(double points, double size) => points;

    public static readonly FontWeight Medium = FontWeight.Medium;
    public static readonly FontWeight Semibold = FontWeight.SemiBold;
    public static readonly FontWeight Bold = FontWeight.Bold;
}

public static class PanelLook
{
    public static Border Panel(Control content, double radius = Metrics.PanelRadius) => new()
    {
        Background = Palette.Panel,
        BorderBrush = Palette.Line,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(radius),
        ClipToBounds = true,
        Child = content,
    };
}

public sealed record AccentColors(Color Accent, Color AccentDeep, Color Accent2, Color AccentText, Color AccentTint, Color AccentRing, Color OnAccent, Color AccentStroke)
{
    public static AccentColors Of(ColorTheme theme, bool dark)
    {
        var t = theme.ToneSet(dark);
        return new(t.Accent.Color, t.AccentDeep.Color, t.Accent2.Color, t.AccentText.Color, t.AccentTint.Color, t.AccentRing.Color, t.OnAccent.Color, t.AccentStroke.Color);
    }

    public static AccentColors Current => Of(ColorTheme.Current, Palette.IsDark);
}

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
