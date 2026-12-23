namespace OpenGrind.App;

/// The Mac's SF Symbol names, looked up as Segoe Fluent Icons glyphs, so ported code keeps the Mac's icon names
/// (`SystemImage(systemName: "house")`). One map for the whole app: a name missing here draws nothing and is logged once.
///
/// Four symbols have no Fluent glyph that reads like the Mac's (a plain pulse line, a waveform of bars, a person in a circle, a solid flag): they are
/// drawn in the app's own small font, `Assets/Fonts/OpenGrindSymbols.ttf`, at U+F8F0 to U+F8F3 (`Typefaces.OwnSymbols`).
/// Its glyphs keep Fluent's grid: a 2048 em, strokes 128 wide with round ends.
public static class Symbols
{
    private static readonly Dictionary<string, string> glyphs = new()
    {
        ["house"] = "\uE80F",
        ["list.bullet.rectangle"] = "\uE9A4",
        ["square.stack.3d.up"] = "\uE81E",
        ["building.2"] = "\uE731",
        ["waveform.path.ecg"] = "\uF8F0",
        ["clock.arrow.circlepath"] = "\uE81C",
        ["gearshape"] = "\uE713",
        ["plus"] = "\uE710",
        ["magnifyingglass"] = "\uE721",
        // The Changes view's switch: Fluent has no plus-minus, so its Edit pencil.
        ["plusminus"] = "\uE70F",
        ["sidebar.left"] = "\uE90C",
        // The right-hand panel is the left one mirrored (`Mirrored`).
        ["sidebar.right"] = "\uE90C",
        // A column narrowed to a strip, a test list, a plane for Submit: Fluent's nearest (an arrow, a multi-select list, Send).
        ["arrow.right.to.line"] = "\uE72A",
        ["checklist"] = "\uE762",
        ["paperplane"] = "\uE724",
        ["paperplane.fill"] = "\uE724",
        ["arrow.right"] = "\uE72A",
        ["arrow.left"] = "\uE72B",
        ["arrow.up"] = "\uE74A",
        ["arrow.down"] = "\uE74B",
        ["arrow.clockwise"] = "\uE72C",
        ["desktopcomputer"] = "\uE7F4",
        ["sun.max"] = "\uE706",
        ["moon"] = "\uE708",
        ["chevron.left"] = "\uE76B",
        ["chevron.right"] = "\uE76C",
        ["chevron.down"] = "\uE70D",
        ["chevron.up"] = "\uE70E",
        ["xmark"] = "\uE711",
        ["checkmark"] = "\uE73E",
        ["exclamationmark.triangle.fill"] = "\uE7BA",
        ["info.circle"] = "\uE946",
        ["questionmark.circle"] = "\uE897",
        ["tray"] = "\uE7B8",
        ["lock"] = "\uE72E",
        ["lock.open"] = "\uE785",
        ["trash"] = "\uE74D",
        ["pin"] = "\uE718",
        ["pin.fill"] = "\uE842",
        ["ellipsis"] = "\uE712",
        ["person"] = "\uE77B",
        ["star"] = "\uE734",
        ["star.fill"] = "\uE735",
        ["flag"] = "\uE7C1",
        ["link"] = "\uE71B",
        ["pencil"] = "\uE70F",
        ["doc"] = "\uE8A5",
        ["doc.on.doc"] = "\uE8C8",
        ["folder"] = "\uE8B7",
        ["square.and.arrow.up"] = "\uE72D",
        ["eye"] = "\uE7B3",
        ["eye.slash"] = "\uED1A",
        ["mic"] = "\uE720",
        ["mic.fill"] = "\uE720",
        ["mic.slash.fill"] = "\uEC54",
        ["play.fill"] = "\uF5B0",
        ["pause.fill"] = "\uE769",
        ["pause.circle.fill"] = "\uE769",
        ["stop.fill"] = "\uE71A",
        ["keyboard"] = "\uE765",
        ["sparkles"] = "\uE945",
        ["minus"] = "\uE738",
        ["graduationcap"] = "\uE7BE",
        ["person.wave.2"] = "\uE77B",
        ["pencil.and.scribble"] = "\uE70F",
        ["flag.fill"] = "\uF8F3",
        ["flag.checkered"] = "\uE7C1",
        ["lightbulb.fill"] = "\uEA80",
        ["arrow.left.arrow.right"] = "\uE8AB",
        // The board's "Back to code" chip.
        ["chevron.left.forwardslash.chevron.right"] = "\uE943",
        ["doc.badge.plus"] = "\uE8A5",
        ["folder.badge.plus"] = "\uE8F4",
        ["exclamationmark.circle"] = "\uE783",
        ["exclamationmark.triangle"] = "\uE7BA",
        ["questionmark.square.dashed"] = "\uE897",
        ["doc.text.magnifyingglass"] = "\uE8A5",
        ["arrow.down.circle"] = "\uE896",
        ["arrow.down.circle.fill"] = "\uE896",
        ["lightbulb"] = "\uEA80",
        ["checkmark.circle"] = "\uE930",
        ["checkmark.circle.fill"] = "\uEC61",
        ["timer"] = "\uE916",
        ["hourglass"] = "\uE916",
        ["rectangle.compress.vertical"] = "\uE73F",
        ["rectangle.expand.vertical"] = "\uE740",
        ["text.badge.plus"] = "\uE710",
        ["xmark.circle.fill"] = "\uEB90",
        ["circle.dashed"] = "\uEA3A",
        ["circle"] = "\uECCA",
        ["largecircle.fill.circle"] = "\uECCB",
        ["arrow.uturn.backward"] = "\uE7A7",
        ["arrow.up.left.and.arrow.down.right"] = "\uE740",
        ["arrow.down.right.and.arrow.up.left"] = "\uE73F",
        ["plus.bubble"] = "\uE8BD",
        ["book"] = "\uE736",
        ["phone.down.fill"] = "\uE717",
        ["plus.square.on.square"] = "\uE8C8",
        ["wifi.exclamationmark"] = "\uE7BA",
        ["wifi.slash"] = "\uF384",
        ["bookmark"] = "\uE734",
        ["bookmark.fill"] = "\uE735",
        ["hand.thumbsup"] = "\uE8E1",
        ["bell"] = "\uEA8F",
        ["calendar.badge.checkmark"] = "\uE787",
        ["chart.line.uptrend.xyaxis"] = "\uE9D2",
        ["person.badge.shield.checkmark"] = "\uE83D",
        ["text.bubble"] = "\uE8BD",
        ["captions.bubble"] = "\uE8F2",
        ["line.3.horizontal.decrease"] = "\uE71C",
        ["clock"] = "\uE121",
        ["tray.and.arrow.up"] = "\uE898",
        ["chevron.up.chevron.down"] = "\uE70D",
        ["arrowtriangle.up"] = "\uE70E",
        ["arrowtriangle.up.fill"] = "\uE70E",
        ["shuffle"] = "\uE8B1",
        ["doc.text"] = "\uE8A5",
        ["paperclip"] = "\uE723",
        ["arrow.up.forward.square"] = "\uE8A7",
        ["arrow.up.right"] = "\uE8A7",
        ["rectangle.portrait.and.arrow.right"] = "\uF3B1",
        ["person.crop.circle"] = "\uF8F2",
        ["circle.lefthalf.filled"] = "\uE7A1",
        ["key"] = "\uE8D7",
        ["cpu"] = "\uE950",
        ["waveform"] = "\uF8F1",
        ["person.2"] = "\uE716",
        ["curlybraces"] = "\uE943",
        ["hammer"] = "\uE90F",
        ["slider.horizontal.3"] = "\uE9E9",
        ["xmark.circle"] = "\uE10A",
        ["speaker.wave.2.fill"] = "\uE767",
        ["hand.raised"] = "\uE7C9",
        // The room's hold-to-talk button and speakers hint.
        ["hand.point.up.left.fill"] = "\uE7C9",
        ["headphones"] = "\uE7F6",
        ["person.badge.key"] = "\uE77B",
        ["gauge.with.dots.needle.100percent"] = "\uEC4A",
        ["creditcard"] = "\uE8C7",
        ["xmark.octagon.fill"] = "\uEB90",
        ["play"] = "\uE768",
        ["speaker.wave.2"] = "\uE767",
        ["server.rack"] = "\uE839",
        ["square.on.square"] = "\uE8C8",
        ["arrow.triangle.branch"] = "\uE8B1",
        ["point.3.connected.trianglepath.dotted"] = "\uE71B",
        // History and Share.
        ["exclamationmark.circle.fill"] = "\uE783",
        ["minus.circle"] = "\uE738",
        ["calendar"] = "\uE787",
        ["dice"] = "\uE8B1",
        // Reports.
        // Fluent has no crosshair (U+EB44 is a swirl): the position indicator of Segoe UI Symbol, a ring with its cross, stands in.
        ["scope"] = "\u2316",
        ["checkmark.seal.fill"] = "\uEB95",
        // Fluent's return arrow bends down and then left; the Mac's goes right, so the report sets it mirrored.
        ["arrow.turn.down.right"] = "\uEB97",
    };

    private static readonly HashSet<string> reported = [];

    /// Symbols drawn as another's mirror image.
    public static bool Mirrored(string systemName) => systemName == "sidebar.right";

    /// The glyph size for an SF Symbol's point size. A symbol at 14 pt is drawn about 17 points wide; a Fluent glyph fills its em square
    /// with a margin, so it is set 1.15 times larger to stand as tall.
    /// Fluent's arrows and pins fill the whole em where SF's sit inside it, so they are set smaller to read as the Mac's thin ones, and its crescent
    /// is drawn bolder than the sun beside it. The crosshair's glyph, from another font, sits in the middle of its em at half the Mac's size.
    public static double Size(double points, string systemName = "")
    {
        var fill = systemName is "arrow.right" or "arrow.left" or "arrow.up" or "arrow.down" or "pin" or "pin.fill" ? 0.82 : systemName == "moon" ? 0.88 : systemName == "scope" ? 1.75 : 1;
        return Math.Round(points * 1.15 * fill, 1);
    }

    /// How far a glyph sits below the centre of its line, as a fraction of its size, for the one glyph set in another font (the crosshair).
    public static double Lift(string systemName) => systemName == "scope" ? 0.34 : 0;

    /// The family a symbol's glyph is set in: the app's own font for its few, Fluent for the rest.
    public static Microsoft.UI.Xaml.Media.FontFamily Family(string systemName) =>
        Glyph(systemName) is not [var c] ? Typefaces.Icons
        : c is >= '\uF8F0' and <= '\uF8F3' ? Typefaces.OwnSymbols
        : c == '\u2316' ? Typefaces.PlainSymbols
        : Typefaces.Icons;

    /// The glyph for an SF Symbol name, or an empty string when the map has none.
    public static string Glyph(string systemName)
    {
        if (glyphs.TryGetValue(systemName, out var glyph)) return glyph;
        if (reported.Add(systemName)) System.Diagnostics.Debug.WriteLine($"Symbols: no glyph for {systemName}");
        return "";
    }
}
