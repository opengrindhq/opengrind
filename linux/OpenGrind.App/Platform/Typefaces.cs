using Avalonia.Media;

namespace OpenGrind.App;

/// Linux bundled faces for the Signal design: Inter v4.1 (OFL) for UI text, Cascadia Mono (OFL) for code and tabular metadata,
/// Fluent System Icons Regular/Filled (MIT) and OpenGrind Symbols for icons.
public static class Typefaces
{
    private static readonly FontFamily inter = new("avares://OpenGrind/Assets/Fonts#Inter");

    public static FontFamily Ui(double size) => inter;

    /// Inter's bundled cuts are Regular (400), Medium (500), SemiBold (600), and Bold (700) — matching SF Pro directly.
    public static FontWeight Weight(FontWeight mac) => mac;

    public static FontFamily Mono { get; } = new("avares://OpenGrind/Assets/Fonts#Cascadia Mono");

    public static FontFamily Icons { get; } = new("avares://OpenGrind/Assets/Fonts#FluentSystemIcons-Regular");

    public static FontFamily IconsFilled { get; } = new("avares://OpenGrind/Assets/Fonts#FluentSystemIcons-Filled");

    public static FontFamily OwnSymbols { get; } = new("avares://OpenGrind/Assets/Fonts#OpenGrind Symbols");
}
