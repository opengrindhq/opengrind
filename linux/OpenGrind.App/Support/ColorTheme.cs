using System.Globalization;
using System.Text.Json;
using Avalonia.Media;

namespace OpenGrind.App;

/// A colour theme: the accent family, Sam's orb and the app icon, in one entry of `shared/look/themes.json`
/// (embedded as `Themes/themes.json`).
public sealed record ColorTheme(string Id, string Name, ColorTheme.Tones Light, ColorTheme.Tones Dark, ColorTheme.Orb OrbColors)
{
    public sealed record Tones(CSSColor Accent, CSSColor AccentDeep, CSSColor Accent2, CSSColor AccentText, CSSColor AccentTint, CSSColor AccentRing,
                               CSSColor OnAccent, CSSColor AccentStroke);

    public sealed record Orb(CSSColor DeepLight, CSSColor DeepDark, CSSColor Body, CSSColor Middle, CSSColor Highlight, CSSColor Ice);

    public Tones ToneSet(bool dark) => dark ? Dark : Light;

    public static ColorTheme Current { get; internal set; } = Catalog.Default;

    public static List<ColorTheme> All => Catalog.Themes;

    public static ColorTheme Default => Catalog.Default;

    public static ColorTheme Named(string? id) => id is null ? Default : All.FirstOrDefault(t => t.Id == id) ?? Default;

    private static class Catalog
    {
        public static readonly List<ColorTheme> Themes;
        public static readonly ColorTheme Default;

        static Catalog()
        {
            using var stream = typeof(ColorTheme).Assembly.GetManifestResourceStream("Themes/themes.json")
                ?? throw new InvalidOperationException("Themes/themes.json is missing from the app's resources");
            (Themes, var defaultID) = DecodeList(stream);
            if (Themes.Count == 0) throw new InvalidOperationException("Themes/themes.json lists no themes");
            Default = Themes.FirstOrDefault(t => t.Id == defaultID) ?? Themes[0];
        }
    }

    public static (List<ColorTheme> Themes, string DefaultID) DecodeList(Stream data)
    {
        using var document = JsonDocument.Parse(data);
        var root = document.RootElement;
        static CSSColor C(JsonElement e, string key) =>
            CSSColor.Parse(e.GetProperty(key).GetString() ?? "") ?? throw new FormatException($"Not #RRGGBB or rgba(r, g, b, a): {key}");
        static Tones T(JsonElement e) => new(C(e, "accent"), C(e, "accentDeep"), C(e, "accent2"), C(e, "accentText"), C(e, "accentTint"),
            C(e, "accentRing"), C(e, "onAccent"), C(e, "accentStroke"));
        var themes = new List<ColorTheme>();
        foreach (var t in root.GetProperty("themes").EnumerateArray())
        {
            var orb = t.GetProperty("orb");
            themes.Add(new ColorTheme(t.GetProperty("id").GetString() ?? "", t.GetProperty("name").GetString() ?? "", T(t.GetProperty("light")), T(t.GetProperty("dark")),
                new Orb(C(orb, "deepLight"), C(orb, "deepDark"), C(orb, "body"), C(orb, "middle"), C(orb, "highlight"), C(orb, "ice"))));
        }
        return (themes, root.GetProperty("default").GetString() ?? "");
    }
}

/// A colour as `shared/look/themes.json` writes it (`#RRGGBB` or `rgba(r, g, b, a)`), usable as both CSS and Avalonia `Color`.
public sealed record CSSColor(string Css, double Red, double Green, double Blue, double Alpha)
{
    public static CSSColor? Parse(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.StartsWith('#') && trimmed.Length == 7 && int.TryParse(trimmed.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
        {
            return new CSSColor(trimmed, ((value >> 16) & 0xFF) / 255.0, ((value >> 8) & 0xFF) / 255.0, (value & 0xFF) / 255.0, 1);
        }
        if (!trimmed.StartsWith("rgba(", StringComparison.Ordinal) || !trimmed.EndsWith(')')) return null;
        var parts = trimmed[5..^1].Split(',').Select(p => p.Trim()).ToArray();
        if (parts.Length != 4) return null;
        var numbers = new double[4];
        for (var i = 0; i < 4; i++)
        {
            if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out numbers[i])) return null;
        }
        if (numbers.Take(3).Any(n => n is < 0 or > 255) || numbers[3] is < 0 or > 1) return null;
        return new CSSColor(trimmed, numbers[0] / 255, numbers[1] / 255, numbers[2] / 255, numbers[3]);
    }

    public Color Color => Color.FromArgb((byte)Math.Round(Alpha * 255), (byte)Math.Round(Red * 255), (byte)Math.Round(Green * 255), (byte)Math.Round(Blue * 255));

    public string Hex => $"#{(int)Math.Round(Red * 255):X2}{(int)Math.Round(Green * 255):X2}{(int)Math.Round(Blue * 255):X2}";
}
