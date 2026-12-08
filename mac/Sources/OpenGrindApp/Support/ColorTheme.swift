import AppKit
import Foundation
import Observation

/// A colour theme: the accent family, Sam's orb and the app icon, in one entry of
/// `Resources/Themes/themes.json`. That file is the only list of themes: the palette, the web pages
/// (statement, editor, board) and `scripts/make-icon.sh` all read it. Adding a theme is one entry
/// there and a run of the icon script; removing one is deleting both. A saved choice that names a
/// theme no longer in the list falls back to the default.
///
/// Green, amber, red and violet are not theme colours: they mean a verdict or With AI, and
/// `ColorThemeTests` keeps every theme's hue clear of them and its button text above 4.5:1.
struct ColorTheme: Decodable, Identifiable, Hashable, Sendable {
    /// The accent family for one appearance. The names match `Palette`'s tokens.
    struct Tones: Decodable, Hashable, Sendable {
        /// The primary action, the current phase, focus, switches that are on.
        let accent: CSSColor
        /// The far end of the gradient on filled buttons.
        let accentDeep: CSSColor
        /// The other half of the brand gradient. Never under text.
        let accent2: CSSColor
        /// The accent as text and small glyphs on a panel.
        let accentText: CSSColor
        let accentTint: CSSColor
        let accentRing: CSSColor
        /// Text and symbols on `accent` and `accentDeep` (white, or dark on a light accent).
        let onAccent: CSSColor
        /// Lines and marks drawn in the accent on a panel: figures, the skill radar, the board's typed drawings.
        let accentStroke: CSSColor
    }

    /// Sam's orb (`SamOrbShader`): its body from deep to ice.
    struct Orb: Decodable, Hashable, Sendable {
        let deepLight: CSSColor
        let deepDark: CSSColor
        let body: CSSColor
        let middle: CSSColor
        let highlight: CSSColor
        let ice: CSSColor
    }

    /// Stable: saved in settings and named by `--accent=`.
    let id: String
    /// What Settings shows.
    let name: String
    let light: Tones
    let dark: Tones
    let orb: Orb
    // The file's "icon" block is read by scripts/make-icon.sh only.

    func tones(dark isDark: Bool) -> Tones { isDark ? dark : light }

    /// The theme on screen. SwiftUI views that read it (through `Palette`) redraw when it changes.
    static var current: ColorTheme { ThemeState.shared.current }

    /// Every theme, in the order Settings shows them.
    static var all: [ColorTheme] { Catalog.shared.themes }

    static var `default`: ColorTheme { Catalog.shared.defaultTheme }

    /// The theme with this id, or the default when there is none (a theme removed since it was chosen).
    static func named(_ id: String?) -> ColorTheme {
        guard let id else { return .default }
        return all.first { $0.id == id } ?? .default
    }

    /// The bundled list, read once. A list that can't be read is a build fault, caught by
    /// `ColorThemeTests` before any app runs it.
    private struct Catalog: Decodable {
        let `default`: String
        let themes: [ColorTheme]

        static let shared: (themes: [ColorTheme], defaultTheme: ColorTheme) = {
            guard let url = Bundle.module.url(forResource: "themes", withExtension: "json", subdirectory: "Themes") else {
                fatalError("Themes/themes.json is missing from the app's resources")
            }
            do {
                let catalog = try JSONDecoder().decode(Catalog.self, from: Data(contentsOf: url))
                guard let first = catalog.themes.first else { fatalError("Themes/themes.json lists no themes") }
                return (catalog.themes, catalog.themes.first { $0.id == catalog.default } ?? first)
            } catch {
                fatalError("Themes/themes.json can't be read: \(error)")
            }
        }()
    }

    /// For tests: the file's themes and its default, decoded from `data`.
    static func decodeList(_ data: Data) throws -> (themes: [ColorTheme], defaultID: String) {
        let catalog = try JSONDecoder().decode(Catalog.self, from: data)
        return (catalog.themes, catalog.default)
    }
}

/// Holds the theme on screen. Written on the main thread only (`AppModel.applyColorTheme`);
/// observable, so views that read `ColorTheme.current` redraw when it changes.
@Observable
final class ThemeState: @unchecked Sendable {
    static let shared = ThemeState()
    var current: ColorTheme = .default
}

/// A colour as the theme file writes it: `#RRGGBB` or `rgba(r, g, b, a)`. Both are CSS, so the
/// web pages take `css` as it is.
struct CSSColor: Decodable, Hashable, Sendable {
    let css: String
    /// sRGB, 0…1.
    let red: Double
    let green: Double
    let blue: Double
    let alpha: Double

    init(from decoder: Decoder) throws {
        let text = try decoder.singleValueContainer().decode(String.self)
        guard let parsed = CSSColor(css: text) else {
            throw DecodingError.dataCorrupted(.init(codingPath: decoder.codingPath, debugDescription: "Not #RRGGBB or rgba(r, g, b, a): \(text)"))
        }
        self = parsed
    }

    init?(css text: String) {
        let trimmed = text.trimmingCharacters(in: .whitespaces)
        if trimmed.hasPrefix("#"), trimmed.count == 7, let value = Int(trimmed.dropFirst(), radix: 16) {
            self.init(css: trimmed, red: Double((value >> 16) & 0xFF) / 255, green: Double((value >> 8) & 0xFF) / 255,
                      blue: Double(value & 0xFF) / 255, alpha: 1)
            return
        }
        guard trimmed.hasPrefix("rgba("), trimmed.hasSuffix(")") else { return nil }
        let parts = trimmed.dropFirst(5).dropLast().split(separator: ",").map { $0.trimmingCharacters(in: .whitespaces) }
        guard parts.count == 4, let r = Double(parts[0]), let g = Double(parts[1]), let b = Double(parts[2]), let a = Double(parts[3]),
              [r, g, b].allSatisfy({ (0...255).contains($0) }), (0...1).contains(a) else { return nil }
        self.init(css: trimmed, red: r / 255, green: g / 255, blue: b / 255, alpha: a)
    }

    private init(css: String, red: Double, green: Double, blue: Double, alpha: Double) {
        self.css = css
        self.red = red
        self.green = green
        self.blue = blue
        self.alpha = alpha
    }

    var nsColor: NSColor { NSColor(srgbRed: red, green: green, blue: blue, alpha: alpha) }

    /// `#RRGGBB`, without the alpha.
    var hex: String {
        String(format: "#%02X%02X%02X", Int((red * 255).rounded()), Int((green * 255).rounded()), Int((blue * 255).rounded()))
    }
}
