import AppKit

/// The `Palette` tokens that AppKit views draw with, as dynamic `NSColor`s. Same values, one
/// source of truth per token: keep them equal to `Palette` when either changes. The accent tokens
/// read the colour theme each time they are drawn; a view that draws with them redraws on
/// `.colorThemeDidChange`.
enum Ink {
    static let panel = dynamic(light: 0xFFFFFF, dark: 0x131419)
    static let raised = dynamic(light: 0xF6F7FA, dark: 0x1A1B22)
    static let line = dynamic(light: NSColor(srgb: 20, 24, 52, 0.075), dark: NSColor(white: 1, alpha: 0.065))
    static let line2 = dynamic(light: NSColor(srgb: 20, 24, 52, 0.13), dark: NSColor(white: 1, alpha: 0.11))
    static let glyph3 = dynamic(light: NSColor(srgb: 20, 24, 52, 0.28), dark: NSColor(white: 1, alpha: 0.26))
    static let label = dynamic(light: 0x15161D, dark: 0xECEDF2)
    static let label2 = dynamic(light: 0x565A69, dark: 0xA2A5B3)
    static let label3 = dynamic(light: 0x666A79, dark: 0x838696)
    static let accent = themed(\.accent)
    static let accentText = themed(\.accentText)
    static let accentTint = themed(\.accentTint)
    static let onAccent = themed(\.onAccent)
    static let positive = dynamic(light: 0x19784A, dark: 0x5FD39A)
    static let positiveFill = dynamic(light: NSColor(srgb: 36, 170, 100, 0.12), dark: NSColor(srgb: 60, 200, 130, 0.13))
    static let warning = dynamic(light: 0x975700, dark: 0xF2B65A)
    static let warningFill = dynamic(light: NSColor(srgb: 245, 160, 20, 0.15), dark: NSColor(srgb: 240, 170, 60, 0.14))
    static let negative = dynamic(light: 0xBE3329, dark: 0xFF8077)
    static let negativeFill = dynamic(light: NSColor(srgb: 240, 70, 60, 0.10), dark: NSColor(srgb: 255, 90, 80, 0.14))
    /// A row under the pointer.
    static let hover = dynamic(light: NSColor(srgb: 20, 24, 52, 0.035), dark: NSColor(white: 1, alpha: 0.035))

    /// The text and fill of a difficulty pill, 1 easy to 4 expert.
    static func level(_ level: Int) -> (text: NSColor, fill: NSColor) {
        switch level {
        case 1: (positive, positiveFill)
        case 2: (warning, warningFill)
        case 3: (negative, negativeFill)
        default: (accentText, accentTint)
        }
    }

    /// A theme token, resolved against the theme on screen whenever it is drawn.
    private static func themed(_ tone: KeyPath<ColorTheme.Tones, CSSColor>) -> NSColor {
        NSColor(name: nil) { appearance in
            ThemeState.shared.current.tones(dark: appearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua)[keyPath: tone].nsColor
        }
    }

    private static func dynamic(light: Int, dark: Int) -> NSColor {
        dynamic(light: NSColor(hex: light), dark: NSColor(hex: dark))
    }

    private static func dynamic(light: NSColor, dark: NSColor) -> NSColor {
        NSColor(name: nil) { $0.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua ? dark : light }
    }
}

extension Notification.Name {
    /// Posted on the main thread when the colour theme on screen changes (`AppModel.applyColorTheme`).
    /// SwiftUI follows on its own; AppKit views that draw a theme colour mark themselves for redraw.
    static let colorThemeDidChange = Notification.Name("OpenGrindColorThemeDidChange")
}
