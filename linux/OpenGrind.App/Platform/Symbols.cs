using Avalonia.Media;

namespace OpenGrind.App;

/// Maps macOS SF Symbol names to exact Unicode codepoints verified against the bundled
/// `FluentSystemIcons-Regular.ttf`, `FluentSystemIcons-Filled.ttf` (MIT), and `OpenGrindSymbols.ttf` fonts.
public static class Symbols
{
    public enum IconFont { FluentRegular, FluentFilled, OwnSymbols }

    private readonly record struct Entry(int CodePoint, IconFont Font);

    private static readonly Dictionary<string, Entry> glyphs = new(StringComparer.Ordinal)
    {
        ["house"] = new(0xF480, IconFont.FluentRegular),
        ["list.bullet.rectangle"] = new(0xECE2, IconFont.FluentRegular),
        ["square.stack.3d.up"] = new(0xF4CB, IconFont.FluentRegular),
        ["building.2"] = new(0xE20B, IconFont.FluentRegular),
        ["waveform.path.ecg"] = new(0xF8F0, IconFont.OwnSymbols),
        ["clock.arrow.circlepath"] = new(0xF47E, IconFont.FluentRegular),
        ["gearshape"] = new(0xF6A9, IconFont.FluentRegular),
        ["plus"] = new(0xF109, IconFont.FluentRegular),
        ["magnifyingglass"] = new(0xF68F, IconFont.FluentRegular),
        ["plusminus"] = new(0xF3DD, IconFont.FluentRegular),
        ["sidebar.left"] = new(0xE8B0, IconFont.FluentRegular),
        ["sidebar.right"] = new(0xE8B0, IconFont.FluentRegular),
        ["arrow.right.to.line"] = new(0xF16A, IconFont.FluentRegular),
        ["checklist"] = new(0xEC92, IconFont.FluentRegular),
        ["paperplane"] = new(0xF699, IconFont.FluentRegular),
        ["paperplane.fill"] = new(0xF6A2, IconFont.FluentFilled),
        ["arrow.right"] = new(0xF181, IconFont.FluentRegular),
        ["arrow.left"] = new(0xF15B, IconFont.FluentRegular),
        ["arrow.up"] = new(0xF19B, IconFont.FluentRegular),
        ["arrow.down"] = new(0xF148, IconFont.FluentRegular),
        ["arrow.clockwise"] = new(0xF13D, IconFont.FluentRegular),
        ["desktopcomputer"] = new(0xF359, IconFont.FluentRegular),
        ["sun.max"] = new(0xF8A1, IconFont.FluentRegular),
        ["moon"] = new(0xF87D, IconFont.FluentRegular),
        ["chevron.left"] = new(0xF2AA, IconFont.FluentRegular),
        ["chevron.right"] = new(0xF2B0, IconFont.FluentRegular),
        ["chevron.down"] = new(0xF2A3, IconFont.FluentRegular),
        ["chevron.up"] = new(0xF2B6, IconFont.FluentRegular),
        ["xmark"] = new(0xF369, IconFont.FluentRegular),
        ["checkmark"] = new(0xF294, IconFont.FluentRegular),
        ["exclamationmark.triangle.fill"] = new(0xF881, IconFont.FluentFilled),
        ["info.circle"] = new(0xF4A3, IconFont.FluentRegular),
        ["questionmark.circle"] = new(0xF63D, IconFont.FluentRegular),
        ["tray"] = new(0xEDA0, IconFont.FluentRegular),
        ["lock"] = new(0xE78F, IconFont.FluentRegular),
        ["lock.open"] = new(0xE795, IconFont.FluentRegular),
        ["trash"] = new(0xF34C, IconFont.FluentRegular),
        ["pin"] = new(0xF601, IconFont.FluentRegular),
        ["pin.fill"] = new(0xF60B, IconFont.FluentFilled),
        ["ellipsis"] = new(0xE824, IconFont.FluentRegular),
        ["person"] = new(0xF5BD, IconFont.FluentRegular),
        ["star"] = new(0xF70F, IconFont.FluentRegular),
        ["star.fill"] = new(0xF718, IconFont.FluentFilled),
        ["flag"] = new(0xF40B, IconFont.FluentRegular),
        ["link"] = new(0xF4E4, IconFont.FluentRegular),
        ["pencil"] = new(0xF3DD, IconFont.FluentRegular),
        ["doc"] = new(0xF378, IconFont.FluentRegular),
        ["doc.on.doc"] = new(0xF32B, IconFont.FluentRegular),
        ["folder"] = new(0xF418, IconFont.FluentRegular),
        ["square.and.arrow.up"] = new(0xF6AF, IconFont.FluentRegular),
        ["eye"] = new(0xE5F2, IconFont.FluentRegular),
        ["eye.slash"] = new(0xE5F5, IconFont.FluentRegular),
        ["mic"] = new(0xE7F9, IconFont.FluentRegular),
        ["mic.fill"] = new(0xE807, IconFont.FluentFilled),
        ["mic.slash.fill"] = new(0xE80C, IconFont.FluentFilled),
        ["play.fill"] = new(0xF60F, IconFont.FluentFilled),
        ["pause.fill"] = new(0xF5AB, IconFont.FluentFilled),
        ["pause.circle.fill"] = new(0xF6C5, IconFont.FluentFilled),
        ["stop.fill"] = new(0xF742, IconFont.FluentFilled),
        ["keyboard"] = new(0xF4B8, IconFont.FluentRegular),
        ["sparkles"] = new(0xEB33, IconFont.FluentRegular),
        ["minus"] = new(0xEBD0, IconFont.FluentRegular),
        ["graduationcap"] = new(0xE6E6, IconFont.FluentRegular),
        ["person.wave.2"] = new(0xF5DE, IconFont.FluentRegular),
        ["pencil.and.scribble"] = new(0xE575, IconFont.FluentRegular),
        ["flag.fill"] = new(0xF40A, IconFont.FluentFilled),
        ["flag.checkered"] = new(0xF40B, IconFont.FluentRegular),
        ["lightbulb.fill"] = new(0xF4E0, IconFont.FluentFilled),
        ["arrow.left.arrow.right"] = new(0xF18D, IconFont.FluentRegular),
        ["chevron.left.forwardslash.chevron.right"] = new(0xF2EF, IconFont.FluentRegular),
        ["doc.badge.plus"] = new(0xE4DB, IconFont.FluentRegular),
        ["folder.badge.plus"] = new(0xF41C, IconFont.FluentRegular),
        ["exclamationmark.circle"] = new(0xF3F1, IconFont.FluentRegular),
        ["exclamationmark.triangle"] = new(0xF869, IconFont.FluentRegular),
        ["questionmark.square.dashed"] = new(0xF63D, IconFont.FluentRegular),
        ["doc.text.magnifyingglass"] = new(0xF3AE, IconFont.FluentRegular),
        ["arrow.down.circle"] = new(0xF12C, IconFont.FluentRegular),
        ["arrow.down.circle.fill"] = new(0xF12C, IconFont.FluentFilled),
        ["lightbulb"] = new(0xF4D6, IconFont.FluentRegular),
        ["checkmark.circle"] = new(0xF298, IconFont.FluentRegular),
        ["checkmark.circle.fill"] = new(0xF298, IconFont.FluentFilled),
        ["timer"] = new(0xED88, IconFont.FluentRegular),
        ["hourglass"] = new(0xEF6B, IconFont.FluentRegular),
        ["rectangle.compress.vertical"] = new(0xE0DB, IconFont.FluentRegular),
        ["rectangle.expand.vertical"] = new(0xF162, IconFont.FluentRegular),
        ["text.badge.plus"] = new(0xF109, IconFont.FluentRegular),
        ["xmark.circle.fill"] = new(0xF36D, IconFont.FluentFilled),
        ["circle.dashed"] = new(0xF0111, IconFont.FluentRegular),
        ["circle"] = new(0xF644, IconFont.FluentRegular),
        ["largecircle.fill.circle"] = new(0xF64E, IconFont.FluentFilled),
        ["arrow.uturn.backward"] = new(0xF199, IconFont.FluentRegular),
        ["arrow.up.left.and.arrow.down.right"] = new(0xF15F, IconFont.FluentRegular),
        ["arrow.down.right.and.arrow.up.left"] = new(0xF165, IconFont.FluentRegular),
        ["plus.bubble"] = new(0xEF52, IconFont.FluentRegular),
        ["book"] = new(0xF8FD, IconFont.FluentRegular),
        ["phone.down.fill"] = new(0xF247, IconFont.FluentFilled),
        ["plus.square.on.square"] = new(0xE41F, IconFont.FluentRegular),
        ["wifi.exclamationmark"] = new(0xEE5C, IconFont.FluentRegular),
        ["wifi.slash"] = new(0xEE59, IconFont.FluentRegular),
        ["bookmark"] = new(0xF1F5, IconFont.FluentRegular),
        ["bookmark.fill"] = new(0xF1F5, IconFont.FluentFilled),
        ["hand.thumbsup"] = new(0xF81F, IconFont.FluentRegular),
        ["bell"] = new(0xF114, IconFont.FluentRegular),
        ["calendar.badge.checkmark"] = new(0xF21C, IconFont.FluentRegular),
        ["chart.line.uptrend.xyaxis"] = new(0xE45D, IconFont.FluentRegular),
        ["person.badge.shield.checkmark"] = new(0xEAC8, IconFont.FluentRegular),
        ["text.bubble"] = new(0xF286, IconFont.FluentRegular),
        ["captions.bubble"] = new(0xE379, IconFont.FluentRegular),
        ["line.3.horizontal.decrease"] = new(0xF406, IconFont.FluentRegular),
        ["clock"] = new(0xF2DD, IconFont.FluentRegular),
        ["tray.and.arrow.up"] = new(0xF1A4, IconFont.FluentRegular),
        ["chevron.up.chevron.down"] = new(0xE32F, IconFont.FluentRegular),
        ["arrowtriangle.up"] = new(0xE2A9, IconFont.FluentRegular),
        ["arrowtriangle.up.fill"] = new(0xE2BD, IconFont.FluentFilled),
        ["shuffle"] = new(0xEF36, IconFont.FluentRegular),
        ["doc.text"] = new(0xE557, IconFont.FluentRegular),
        ["paperclip"] = new(0xF1A9, IconFont.FluentRegular),
        ["arrow.up.forward.square"] = new(0xF582, IconFont.FluentRegular),
        ["arrow.up.right"] = new(0xE12E, IconFont.FluentRegular),
        ["rectangle.portrait.and.arrow.right"] = new(0xEAFA, IconFont.FluentRegular),
        ["person.crop.circle"] = new(0xF8F2, IconFont.OwnSymbols),
        ["circle.lefthalf.filled"] = new(0xE452, IconFont.FluentRegular),
        ["key"] = new(0xF4B6, IconFont.FluentRegular),
        ["cpu"] = new(0xE4AC, IconFont.FluentRegular),
        ["waveform"] = new(0xF8F1, IconFont.OwnSymbols),
        ["person.2"] = new(0xF5A8, IconFont.FluentRegular),
        ["curlybraces"] = new(0xE1D5, IconFont.FluentRegular),
        ["hammer"] = new(0xEE86, IconFont.FluentRegular),
        ["slider.horizontal.3"] = new(0xF587, IconFont.FluentRegular),
        ["xmark.circle"] = new(0xF36D, IconFont.FluentRegular),
        ["speaker.wave.2.fill"] = new(0xEB4B, IconFont.FluentFilled),
        ["hand.raised"] = new(0xE6DB, IconFont.FluentRegular),
        ["hand.point.up.left.fill"] = new(0xE6E8, IconFont.FluentFilled),
        ["headphones"] = new(0xE6EE, IconFont.FluentRegular),
        ["person.badge.key"] = new(0xE933, IconFont.FluentRegular),
        ["gauge.with.dots.needle.100percent"] = new(0xF4C7, IconFont.FluentRegular),
        ["creditcard"] = new(0xF5A4, IconFont.FluentRegular),
        ["xmark.octagon.fill"] = new(0xF36D, IconFont.FluentFilled),
        ["play"] = new(0xF605, IconFont.FluentRegular),
        ["speaker.wave.2"] = new(0xEB42, IconFont.FluentRegular),
        ["server.rack"] = new(0xF769, IconFont.FluentRegular),
        ["square.on.square"] = new(0xF32B, IconFont.FluentRegular),
        ["arrow.triangle.branch"] = new(0xE1D9, IconFont.FluentRegular),
        ["point.3.connected.trianglepath.dotted"] = new(0xF589, IconFont.FluentRegular),
        ["exclamationmark.circle.fill"] = new(0xF3F0, IconFont.FluentFilled),
        ["minus.circle"] = new(0xF7B0, IconFont.FluentRegular),
        ["calendar"] = new(0xF0284, IconFont.FluentRegular),
        ["dice"] = new(0xF335, IconFont.FluentRegular),
        ["scope"] = new(0xF781, IconFont.FluentRegular),
        ["checkmark.seal.fill"] = new(0xE31F, IconFont.FluentFilled),
        ["arrow.turn.down.right"] = new(0xE0BF, IconFont.FluentRegular),
        ["window.minimize"] = new(0xEBCF, IconFont.FluentRegular),
        ["window.maximize"] = new(0xF533, IconFont.FluentRegular),
        ["window.restore"] = new(0xEB95, IconFont.FluentRegular),
        ["window.close"] = new(0xF368, IconFont.FluentRegular),
    };

    private static readonly HashSet<string> reported = [];

    /// Every SF Symbol name mapped by the Linux app (used by unit tests to verify font glyph coverage).
    public static IReadOnlyCollection<string> AllNames => glyphs.Keys;

    /// Symbols drawn as another's horizontal mirror image.
    public static bool Mirrored(string systemName) => systemName == "sidebar.right";

    /// Scaled glyph point size matching macOS SF Symbols visual height.
    public static double Size(double points, string systemName = "")
    {
        var fill = systemName is "arrow.right" or "arrow.left" or "arrow.up" or "arrow.down" or "pin" or "pin.fill"
            ? 0.92
            : systemName == "moon" ? 0.94 : 1.0;
        return Math.Round(points * 1.15 * fill, 1);
    }

    public static double Lift(string systemName) => 0;

    public static IconFont FontKindOf(string systemName) =>
        glyphs.TryGetValue(systemName, out var entry) ? entry.Font : IconFont.FluentRegular;

    /// The Avalonia `FontFamily` containing the mapped glyph for `systemName`.
    public static FontFamily Family(string systemName) => FontKindOf(systemName) switch
    {
        IconFont.OwnSymbols => Typefaces.OwnSymbols,
        IconFont.FluentFilled => Typefaces.IconsFilled,
        _ => Typefaces.Icons,
    };

    /// The UTF-16 string for `systemName`, or empty string if unmapped (logged once).
    public static string Glyph(string systemName)
    {
        if (glyphs.TryGetValue(systemName, out var entry)) return char.ConvertFromUtf32(entry.CodePoint);
        if (reported.Add(systemName)) System.Diagnostics.Debug.WriteLine($"Symbols: no glyph for {systemName}");
        return "";
    }
}
