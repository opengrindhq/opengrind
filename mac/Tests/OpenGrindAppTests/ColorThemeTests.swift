import AppKit
import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The colour themes: the file reads, every theme keeps its button text and its
/// accent text readable, no accent passes for a verdict or for With AI, and each has a whole icon.
@Suite("Colour themes")
struct ColorThemeTests {
    static let file = URL(fileURLWithPath: #filePath)
        .deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .appendingPathComponent("Sources/OpenGrindApp/Resources/Themes/themes.json")

    static func list() throws -> (themes: [ColorTheme], defaultID: String) {
        try ColorTheme.decodeList(Data(contentsOf: file))
    }

    @Test func theFileReadsWithUniqueIDsAndItsDefault() throws {
        let (themes, defaultID) = try Self.list()
        #expect(!themes.isEmpty)
        #expect(Set(themes.map(\.id)).count == themes.count, "ids are unique")
        #expect(Set(themes.map(\.name)).count == themes.count, "names are unique")
        #expect(themes.contains { $0.id == defaultID })
        #expect(ColorTheme.default.id == defaultID)
        #expect(ColorTheme.all.map(\.id) == themes.map(\.id), "the app reads the same file")
    }

    /// An id names a picture file, a defaults value the Dock plug-in reads and a launch flag's value.
    @Test func idsAreSafeAsFileNamesAndFlagValues() throws {
        for theme in try Self.list().themes {
            #expect(theme.id.range(of: "^[a-z][a-z0-9-]*$", options: .regularExpression) != nil, "\(theme.id)")
        }
    }

    /// Two coloured themes a few degrees apart would be one choice twice.
    @Test func colouredThemesAreDifferentHues() throws {
        let coloured = try Self.list().themes.compactMap { theme -> (id: String, hue: Double)? in
            let (hue, saturation) = Self.hsl(theme.light.accent)
            return saturation >= 0.25 ? (theme.id, hue) : nil
        }
        for (i, a) in coloured.enumerated() {
            for b in coloured[(i + 1)...] {
                let distance = min(abs(a.hue - b.hue), 360 - abs(a.hue - b.hue))
                #expect(distance >= 20, "\(a.id) and \(b.id) are \(distance)° apart")
            }
        }
    }

    @Test func theLaunchFlagTakesAListedIDOnly() {
        for theme in ColorTheme.all {
            let options = LaunchOptions.parse(["app", "--accent=\(theme.id)"])
            #expect(options.accent == theme.id && options.problems.isEmpty)
        }
        let bad = LaunchOptions.parse(["app", "--accent=chartreuse"])
        #expect(bad.accent == nil && bad.problems.count == 1)
        #expect(LaunchOptions.parse(["app", "--accent"]).accent == nil)
    }

    /// The Dock plug-in is told the saved choice, never the launch flag's, and nothing at all by a tour, the demo or
    /// another data root.
    @MainActor @Test func onlyAnOrdinaryLaunchTellsTheDockAndOnlyTheSavedChoice() throws {
        let other = try #require(ColorTheme.all.first { $0 != .default })
        var settings = OpenGrindSettings()
        settings.accent = other.id
        let flagged = LaunchOptions.parse(["app", "--accent=\(ColorTheme.default.id)"])
        #expect(AppModel.dockIconToRemember(settings: settings, options: flagged) == other)
        settings.appIconMatchesAccent = false
        #expect(AppModel.dockIconToRemember(settings: settings, options: flagged) == .default)
        settings.appIconMatchesAccent = true
        for arguments in [["--demo"], ["--screens-tour"], ["--themes-tour"], ["--data-root=/tmp/elsewhere"]] {
            #expect(AppModel.dockIconToRemember(settings: settings, options: LaunchOptions.parse(["app"] + arguments)) == nil, "\(arguments)")
        }
        settings.accent = ""
        #expect(AppModel.dockIconToRemember(settings: settings, options: LaunchOptions.parse(["app"])) == .default, "no choice yet")
    }

    @Test func aThemeNoLongerListedReadsAsTheDefault() {
        #expect(ColorTheme.named("gone") == .default)
        #expect(ColorTheme.named("") == .default, "a settings file with no choice")
        #expect(ColorTheme.named(nil) == .default)
        for theme in ColorTheme.all { #expect(ColorTheme.named(theme.id) == theme) }
    }

    /// The floor the app holds everywhere (docs/mac/ui.md): 4.5:1.
    @Test func buttonTextAndAccentTextStayReadable() throws {
        let surfaces: [(dark: Bool, name: String, hex: String)] = [
            (false, "panel", "#FFFFFF"), (false, "base", "#EDEEF3"), (true, "panel", "#131419"), (true, "raised", "#1A1B22"),
        ]
        for theme in try Self.list().themes {
            for dark in [false, true] {
                let tones = theme.tones(dark: dark)
                let mode = dark ? "dark" : "light"
                for (name, fill) in [("accent", tones.accent), ("accentDeep", tones.accentDeep)] {
                    let ratio = Self.contrast(tones.onAccent, fill)
                    #expect(ratio >= 4.5, "\(theme.id) \(mode): onAccent on \(name) is \(ratio)")
                }
                for surface in surfaces where surface.dark == dark {
                    let ratio = Self.contrast(tones.accentText, CSSColor(css: surface.hex)!)
                    #expect(ratio >= 4.5, "\(theme.id) \(mode): accentText on \(surface.name) is \(ratio)")
                }
            }
        }
    }

    /// Red (Hard, End), amber (Medium), green (Easy, passed) and violet (With AI) mean something
    /// else; a coloured accent keeps 20° from each. A grey one (Graphite) has no hue to mistake.
    @Test func noAccentPassesForAVerdictOrWithAI() throws {
        let reserved: [(name: String, hue: Double)] = [("red", 4), ("amber", 35), ("green", 151), ("violet", 265)]
        for theme in try Self.list().themes {
            for dark in [false, true] {
                let (hue, saturation) = Self.hsl(theme.tones(dark: dark).accent)
                guard saturation >= 0.25 else { continue }
                for band in reserved {
                    let distance = min(abs(hue - band.hue), 360 - abs(hue - band.hue))
                    #expect(distance >= 20, "\(theme.id) \(dark ? "dark" : "light"): accent hue \(hue)° is \(distance)° from \(band.name)")
                }
            }
        }
    }

    /// `scripts/make-icon.sh` reads the raw block; the app doesn't decode it.
    @Test func everyThemeHasAWholeIcon() throws {
        let root = try #require(JSONSerialization.jsonObject(with: Data(contentsOf: Self.file)) as? [String: Any])
        let themes = try #require(root["themes"] as? [[String: Any]])
        let counts = ["background": 4, "glass": 2, "orb": 3]
        for theme in themes {
            let id = theme["id"] as? String ?? "?"
            let icon = try #require(theme["icon"] as? [String: Any], "\(id) has no icon")
            for (key, count) in counts {
                let colours = icon[key] as? [String]
                #expect(colours?.count == count, "\(id): icon.\(key) needs \(count) colours")
                for colour in colours ?? [] { #expect(CSSColor(css: colour) != nil, "\(id): icon.\(key) \(colour)") }
            }
            for key in ["bloom", "spill", "wave", "shade"] {
                let colour = icon[key] as? String
                #expect(colour.flatMap(CSSColor.init(css:)) != nil, "\(id): icon.\(key) must be one colour")
            }
        }
    }

    /// Indigo's drawings (Home's pictures, the sidebar mark's orb) are drawn round Indigo's own
    /// tokens, so moving them to Indigo leaves them exactly as drawn.
    @Test func indigoDrawingsStayAsDrawn() {
        let drawn = NSColor(srgbRed: 0x74 / 255, green: 0x68 / 255, blue: 1, alpha: 0.68)
        let moved = ThemeShift.color(drawn, pickedFor: NSColor(hex: 0x5B4FFF), movedTo: NSColor(hex: 0x5B4FFF)).usingColorSpace(.sRGB)!
        #expect(abs(moved.redComponent - drawn.redComponent) < 1e-6)
        #expect(abs(moved.greenComponent - drawn.greenComponent) < 1e-6)
        #expect(abs(moved.blueComponent - drawn.blueComponent) < 1e-6)
        #expect(abs(moved.alphaComponent - 0.68) < 1e-6)
        let indigo = ColorTheme.named("indigo")
        let acc = HomeArtToken.acc.color(dark: true, theme: indigo).components ?? []
        #expect(acc.count == 4 && abs(acc[0] - 0x74 / 255) < 1e-4 && abs(acc[1] - 0x68 / 255) < 1e-4 && abs(acc[2] - 1) < 1e-4)
    }

    // MARK: Measuring

    static func luminance(_ color: CSSColor) -> Double {
        func channel(_ c: Double) -> Double { c <= 0.04045 ? c / 12.92 : pow((c + 0.055) / 1.055, 2.4) }
        return 0.2126 * channel(color.red) + 0.7152 * channel(color.green) + 0.0722 * channel(color.blue)
    }

    static func contrast(_ a: CSSColor, _ b: CSSColor) -> Double {
        let (x, y) = (luminance(a), luminance(b))
        return (max(x, y) + 0.05) / (min(x, y) + 0.05)
    }

    /// Hue in degrees and HSL saturation.
    static func hsl(_ color: CSSColor) -> (hue: Double, saturation: Double) {
        let (r, g, b) = (color.red, color.green, color.blue)
        let high = max(r, g, b), low = min(r, g, b), delta = high - low
        let lightness = (high + low) / 2
        guard delta > 0 else { return (0, 0) }
        let saturation = delta / (1 - abs(2 * lightness - 1))
        var hue: Double
        switch high {
        case r: hue = ((g - b) / delta).truncatingRemainder(dividingBy: 6)
        case g: hue = (b - r) / delta + 2
        default: hue = (r - g) / delta + 4
        }
        hue *= 60
        if hue < 0 { hue += 360 }
        return (hue, saturation)
    }
}
