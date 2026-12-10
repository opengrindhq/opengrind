using Avalonia;
using Avalonia.Media;

namespace OpenGrind.App;

/// Updates Avalonia FluentTheme's system accent resources so built-in controls (text selection, carets, focus rings, sliders)
/// adopt the active OpenGrind Signal theme accent rather than the desktop's default blue.
public static partial class SystemAccent
{
    public static void Apply(ColorTheme theme) => ApplyColors(theme.Light.Accent.Color, theme.Dark.Accent.Color);

    public static void ApplyColors(Color light, Color dark)
    {
        try
        {
            if (Application.Current is not { } app) return;
            var resources = app.Resources;
            resources["SystemAccentColor"] = Mix(light, dark, 0.5);
            resources["SystemAccentColorDark1"] = light;
            resources["SystemAccentColorDark2"] = Mix(light, Color.FromArgb(255, 0, 0, 0), 0.2);
            resources["SystemAccentColorDark3"] = Mix(light, Color.FromArgb(255, 0, 0, 0), 0.4);
            resources["SystemAccentColorLight1"] = Mix(dark, Color.FromArgb(255, 0, 0, 0), 0.12);
            resources["SystemAccentColorLight2"] = dark;
            resources["SystemAccentColorLight3"] = Mix(dark, Color.FromArgb(255, 255, 255, 255), 0.25);
        }
        catch (Exception e) { Log.Error($"System accent: {e.Message}"); }
    }

    private static Color Mix(Color a, Color b, double t) => Color.FromArgb(255,
        (byte)Math.Round(a.R + (b.R - a.R) * t),
        (byte)Math.Round(a.G + (b.G - a.G) * t),
        (byte)Math.Round(a.B + (b.B - a.B) * t));
}
