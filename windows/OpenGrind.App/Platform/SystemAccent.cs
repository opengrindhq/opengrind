using Microsoft.UI.Xaml;
using Windows.UI;

namespace OpenGrind.App;

/// WinUI's own controls (a dialog's default button, a slider's thumb, a field's caret and selection) draw in Windows' accent colour, which has
/// nothing to do with the app's colour theme: they are given the theme's accent instead, as everything the app draws already has. Light mode's
/// accent fills come from `SystemAccentColorDark1`, dark mode's from `SystemAccentColorLight2`, so those two are the theme's own accents and the
/// rest are stepped from them. Set before the window is made; a control made after a change of theme takes the new one.
public static class SystemAccent
{
    public static void Apply(ColorTheme theme)
    {
        try
        {
            var resources = Application.Current.Resources;
            var light = theme.Light.Accent.Color;
            var dark = theme.Dark.Accent.Color;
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
        (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));
}
