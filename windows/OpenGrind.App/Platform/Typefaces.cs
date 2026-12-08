using Microsoft.UI.Xaml.Media;

namespace OpenGrind.App;

/// Windows' faces for the Mac's: Segoe UI Variable where the Mac uses SF Pro, Cascadia Mono where it uses SF Mono.
///
/// SF Pro switches from its Text to its Display cut at 20 pt; Segoe UI Variable has the same optical sizes as named families, so the
/// same rule picks Display for headings, Text for body and Small under 12. Windows 11 has Segoe UI Variable; Cascadia Mono is not in
/// Windows itself, so the app carries the OFL font from Microsoft's release (Assets/Fonts).
public static class Typefaces
{
    private static readonly FontFamily display = new("Segoe UI Variable Display, Segoe UI");
    private static readonly FontFamily text = new("Segoe UI Variable Text, Segoe UI");
    private static readonly FontFamily small = new("Segoe UI Variable Small, Segoe UI");

    public static FontFamily Ui(double size) => size >= 20 ? display : size < 12 ? small : text;

    /// The Mac's weight on Windows' face. Segoe UI Variable draws a given weight lighter than SF Pro does at these sizes (the Mac's
    /// medium labels read as Segoe's semibold side by side), and it is a variable font, so the weights in between are its own: medium
    /// is set at 560 and semibold at 650. Regular and bold stay.
    public static Windows.UI.Text.FontWeight Weight(Windows.UI.Text.FontWeight mac) => mac.Weight switch
    {
        500 => new Windows.UI.Text.FontWeight { Weight = 560 },
        600 => new Windows.UI.Text.FontWeight { Weight = 650 },
        _ => mac,
    };

    public static FontFamily Mono { get; } = new("ms-appx:///Assets/Fonts/CascadiaMono.ttf#Cascadia Mono, Consolas");

    /// Segoe Fluent Icons on Windows 11, MDL2 Assets on 10.
    public static FontFamily Icons { get; } = new("Segoe Fluent Icons, Segoe MDL2 Assets");

    /// Segoe UI Symbol, for the one glyph Fluent has no match for (`Symbols`: the crosshair).
    public static FontFamily PlainSymbols { get; } = new("Segoe UI Symbol");

    /// The app's own few symbols (`Symbols`). A font from the app's files works only as the first of a list, so a glyph from it is set in
    /// this family rather than left to fall back.
    public static FontFamily OwnSymbols { get; } = new("ms-appx:///Assets/Fonts/OpenGrindSymbols.ttf#OpenGrind Symbols, Segoe Fluent Icons, Segoe MDL2 Assets");
}
