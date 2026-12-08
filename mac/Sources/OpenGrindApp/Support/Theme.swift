import AppKit
import OpenGrindCore
import SwiftUI

/// The colour tokens of the "Signal" design (docs/mac/ui.md). Every one is a dynamic colour that
/// resolves per appearance, so a view never branches on the colour scheme itself, and the
/// Appearance setting can switch the whole app live.
///
/// Surfaces come in layers: `base` is the window behind everything (and the sidebar on it),
/// `panel` the inset content panels, `raised` the cards and wells on a panel, `sunken` tracks.
enum Palette {
    // MARK: Surfaces
    static let base = Color(light: 0xEDEEF3, dark: 0x0B0C10)
    static let panel = Color(light: 0xFFFFFF, dark: 0x131419)
    static let raised = Color(light: 0xF6F7FA, dark: 0x1A1B22)
    static let raised2 = Color(light: 0xEEF0F5, dark: 0x22232C)
    static let sunken = Color(light: 0xF3F4F8, dark: 0x0F1014)
    /// A card on a panel (Settings' sections): white with a rim in light, raised in dark.
    static let card = Color(light: 0xFFFFFF, dark: 0x1A1B22)
    /// Hairlines between rows, panel borders.
    static let line = Color(light: NSColor(srgb: 20, 24, 52, 0.075), dark: NSColor(white: 1, alpha: 0.065))
    /// Control outlines, keycaps, the rim of anything you can press.
    static let line2 = Color(light: NSColor(srgb: 20, 24, 52, 0.13), dark: NSColor(white: 1, alpha: 0.11))
    /// The 1 pt top edge of a raised control: light catching it.
    static let highlight = Color(light: NSColor(white: 1, alpha: 0.9), dark: NSColor(white: 1, alpha: 0.05))
    /// The raised thumb of a segmented control.
    static let thumb = Color(light: NSColor.white, dark: NSColor(hex: 0x2A2B35))
    /// An open dropdown's list: white in light, a step above the cards in dark.
    static let menu = Color(light: 0xFFFFFF, dark: 0x202129)
    static let panelShadow = Color(light: NSColor(srgb: 18, 20, 40, 0.07), dark: NSColor(white: 0, alpha: 0.35))
    /// Shadow under raised controls (thumbs, the dock, popover cards).
    static let dropShadow = Color(light: NSColor(srgb: 18, 20, 40, 0.12), dark: NSColor(white: 0, alpha: 0.45))

    // MARK: Text
    static let label = Color(light: 0x15161D, dark: 0xECEDF2)
    static let label2 = Color(light: 0x565A69, dark: 0xA2A5B3)
    /// The floor for anything that must be read: 4.6:1 on `base` (light) and on `raised` (dark).
    static let label3 = Color(light: 0x666A79, dark: 0x838696)
    /// An empty field's prompt. Below `label3` on purpose: it says what goes there and must not pass for something typed.
    static let prompt = Color(light: 0x9A9EAC, dark: 0x666977)
    /// Non-text only: bullets, middots, separators in meta lines.
    static let glyph3 = Color(light: NSColor(srgb: 20, 24, 52, 0.28), dark: NSColor(white: 1, alpha: 0.26))

    // MARK: Accent
    // The accent family comes from the colour theme on screen (`ColorTheme.current`).
    // Each read goes through `ThemeState`, so a body that reads one redraws when the theme changes;
    // a colour kept outside a body (a `static let`, an AppKit view) doesn't, so none is kept.

    /// The primary action, the current phase, focus, toggles that are on (indigo by default).
    /// `onAccent` 13–15 pt labels on it (and on `accentDeep`) stay above 4.5:1.
    static var accent: Color { AccentColors.current.accent }
    /// The far end of the accent gradient on buttons, still dark enough for `onAccent` text.
    static var accentDeep: Color { AccentColors.current.accentDeep }
    /// The other half of the brand gradient (cyan by default). Never under text.
    static var accent2: Color { AccentColors.current.accent2 }
    /// The accent as text and small glyphs on a panel.
    static var accentText: Color { AccentColors.current.accentText }
    static var accentTint: Color { AccentColors.current.accentTint }
    static var accentRing: Color { AccentColors.current.accentRing }
    /// Text and symbols on `accent` and `accentDeep`: white, or dark on a light accent (Graphite in dark).
    static var onAccent: Color { AccentColors.current.onAccent }
    /// Lines and marks drawn in the accent on a panel: figures, the skill radar.
    static var accentStroke: Color { AccentColors.current.accentStroke }

    /// Buttons: accent into accentDeep, left to right.
    static var accentGradient: LinearGradient { AccentColors.current.accentGradient }
    /// The brand: accent into accent2. Marks, progress, switches; never behind text.
    static var brandGradient: LinearGradient { AccentColors.current.brandGradient }

    // MARK: Semantics
    // Darker than the system colours in light mode and paler in dark, so 11.5 pt text stays
    // above 4.5:1 on its own tint.
    static let positive = Color(light: 0x19784A, dark: 0x5FD39A)
    static let positiveFill = Color(light: NSColor(srgb: 36, 170, 100, 0.12), dark: NSColor(srgb: 60, 200, 130, 0.13))
    static let warning = Color(light: 0x975700, dark: 0xF2B65A)
    static let warningFill = Color(light: NSColor(srgb: 245, 160, 20, 0.15), dark: NSColor(srgb: 240, 170, 60, 0.14))
    static let negative = Color(light: 0xBE3329, dark: 0xFF8077)
    static let negativeFill = Color(light: NSColor(srgb: 240, 70, 60, 0.10), dark: NSColor(srgb: 255, 90, 80, 0.14))
    /// The With AI mark's colour: its own hue, so it is never read as the accent's "act now" or a verdict.
    static let violet = Color(light: 0x7B3BD6, dark: 0xC09BFF)
    static let violetFill = Color(light: NSColor(srgb: 123, 59, 214, 0.10), dark: NSColor(srgb: 170, 120, 255, 0.16))
    static let end = Color(light: 0xBE3329, dark: 0xFF7A70)
    static let endFill = Color(light: NSColor(srgb: 240, 70, 60, 0.10), dark: NSColor(srgb: 255, 90, 80, 0.14))

    // MARK: Older names, kept so every screen speaks one vocabulary
    static let canvas = panel
    static let fill = Color(lightBlack: 0.045, darkWhite: 0.06)
    static let fill2 = Color(lightBlack: 0.028, darkWhite: 0.035)
    static let fillSelected = raised
    static let fillStrong = Color(lightBlack: 0.085, darkWhite: 0.11)
    static let hairline = line
    static let thumbRing = line2

    // MARK: Report timeline
    static let actualBar = Color(light: 0x565A69, dark: 0x8D90A0)
    static let actualBarText = Color(light: NSColor.white, dark: NSColor(hex: 0x0B0C10))
    static let overrunBar = Color(light: 0x975700, dark: 0xF2B65A)
    static let overrunBarText = Color(light: NSColor.white, dark: NSColor(hex: 0x1A1B22))

    static func difficulty(_ difficulty: Difficulty) -> Color {
        switch difficulty {
        case .easy: positive
        case .medium: warning
        case .hard: negative
        }
    }

    static func difficultyFill(_ difficulty: Difficulty) -> Color {
        switch difficulty {
        case .easy: positiveFill
        case .medium: warningFill
        case .hard: negativeFill
        }
    }

    /// A hire signal's name: green for hire, neutral for lean hire, red below.
    static func signal(_ signal: Report.HireSignal) -> Color {
        switch signal {
        case .strongHire, .hire: positive
        case .leanHire: label2
        case .leanNoHire, .noHire, .strongNoHire: negative
        }
    }
}

/// Metrics shared across screens.
enum Metrics {
    /// The window's unified toolbar: the row the traffic lights sit in.
    static let toolbarHeight: CGFloat = 52
    /// The gap between panels, and between a panel and the window edge.
    static let gutter: CGFloat = 8
    static let panelRadius: CGFloat = 12
    /// A filter that sits beside a choice track: the track, a menu and a chip are one height.
    static let filterHeight: CGFloat = 32
    /// A one-line field, and what sits beside one.
    static let fieldHeight: CGFloat = 28
    /// From a section's panel to its title: the same on every section's first page.
    static let pageTop: CGFloat = 24
    static let sidebarWidth: CGFloat = 228
    // Every library page has the same left margin, and nothing is centred, so changing page moves no title sideways.
    // Running text alone stops at `readingWidth`: everything else on a page uses the width it is given.
    static let pageMargin: CGFloat = 26
    static let readingWidth: CGFloat = 820
    /// The difficulty, or a row's own state, wherever questions are listed: wide enough for the widest of them, so every row's starts at one x.
    static let difficultyColumn: CGFloat = 76
    // Older names.
    static let paneInset: CGFloat = gutter
    static let paneRadius: CGFloat = panelRadius
}

extension Font {
    /// SF Pro at an exact point size; the design specifies sizes, not text styles.
    static func ui(_ size: CGFloat, _ weight: Font.Weight = .regular) -> Font {
        .system(size: size, weight: weight)
    }

    /// SF Mono: code, and the numbers and metadata the design sets in mono (clock, counts,
    /// problem numbers, timestamps, keycaps).
    static func mono(_ size: CGFloat, _ weight: Font.Weight = .regular) -> Font {
        .system(size: size, weight: weight, design: .monospaced)
    }
}

extension View {
    /// A page: the whole width, inside the page's margins.
    func pageMargins() -> some View {
        frame(maxWidth: .infinity, alignment: .leading)
            .padding(.horizontal, Metrics.pageMargin)
    }

    /// Running text: the page's margin, and a width that is comfortable to read.
    func readingColumn() -> some View {
        frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            .padding(.horizontal, Metrics.pageMargin)
            .frame(maxWidth: .infinity, alignment: .leading)
    }

    /// A display heading: bold, tracked in by 3.5% of its size (SF Pro Display's optical sizes
    /// look loose at 26–40 pt in an app).
    func display(_ size: CGFloat, _ weight: Font.Weight = .bold) -> some View {
        font(.ui(size, weight)).tracking(-size * 0.035)
    }

    /// A content panel on the base: its own surface, a hairline rim and a soft drop.
    func panel(radius: CGFloat = Metrics.panelRadius) -> some View {
        let shape = RoundedRectangle(cornerRadius: radius, style: .continuous)
        // The shadow is on the background shape only: a shadow on the whole panel would be
        // rendered off screen from every pixel of its content.
        return clipShape(shape)
            .background(shape.fill(Palette.panel).shadow(color: Palette.panelShadow, radius: 14, y: 6))
            .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
    }
}

extension Color {
    init(light: Int, dark: Int) {
        self.init(light: NSColor(hex: light), dark: NSColor(hex: dark))
    }

    init(lightBlack: CGFloat, darkWhite: CGFloat) {
        self.init(light: NSColor(white: 0, alpha: lightBlack), dark: NSColor(white: 1, alpha: darkWhite))
    }

    init(light: NSColor, dark: NSColor) {
        self.init(nsColor: NSColor(name: nil) { appearance in
            appearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua ? dark : light
        })
    }
}

extension NSColor {
    convenience init(hex: Int) {
        self.init(srgbRed: CGFloat((hex >> 16) & 0xFF) / 255, green: CGFloat((hex >> 8) & 0xFF) / 255,
                  blue: CGFloat(hex & 0xFF) / 255, alpha: 1)
    }

    convenience init(srgb red: Int, _ green: Int, _ blue: Int, _ alpha: CGFloat) {
        self.init(srgbRed: CGFloat(red) / 255, green: CGFloat(green) / 255, blue: CGFloat(blue) / 255, alpha: alpha)
    }
}

/// One theme's accent tokens as SwiftUI colours, made once per theme. A theme's colours are their
/// own objects, so a view that redraws with a new theme sees a different colour and repaints.
struct AccentColors {
    let accent, accentDeep, accent2, accentText, accentTint, accentRing, onAccent, accentStroke: Color
    let accentGradient, brandGradient: LinearGradient

    init(_ theme: ColorTheme) {
        func pair(_ tone: KeyPath<ColorTheme.Tones, CSSColor>) -> Color {
            Color(light: theme.light[keyPath: tone].nsColor, dark: theme.dark[keyPath: tone].nsColor)
        }
        accent = pair(\.accent)
        accentDeep = pair(\.accentDeep)
        accent2 = pair(\.accent2)
        accentText = pair(\.accentText)
        accentTint = pair(\.accentTint)
        accentRing = pair(\.accentRing)
        onAccent = pair(\.onAccent)
        accentStroke = pair(\.accentStroke)
        accentGradient = LinearGradient(colors: [accent, accentDeep], startPoint: .leading, endPoint: .trailing)
        brandGradient = LinearGradient(colors: [accent, accent2], startPoint: .leading, endPoint: .trailing)
    }

    /// The theme on screen's. Reading it in a body makes the body follow the theme.
    static var current: AccentColors { of(ThemeState.shared.current) }

    static func of(_ theme: ColorTheme) -> AccentColors {
        lock.lock()
        defer { lock.unlock() }
        if let made = made[theme.id] { return made }
        let colors = AccentColors(theme)
        made[theme.id] = colors
        return colors
    }

    private static let lock = NSLock()
    nonisolated(unsafe) private static var made: [String: AccentColors] = [:]
}

/// A colour picked to go with one of Indigo's tokens (a drawing's own tone), moved to go the same
/// way with another theme's token: its hue turned by as much as the token's, its saturation and
/// brightness scaled by as much. With Indigo's own token it comes out as picked, so Indigo looks as
/// it was drawn and a theme added to the file needs no new tones for these.
enum ThemeShift {
    static func color(_ drawn: NSColor, pickedFor reference: NSColor, movedTo target: NSColor) -> NSColor {
        let own = hsb(drawn), from = hsb(reference), to = hsb(target)
        var hue = (own.h - from.h + to.h).truncatingRemainder(dividingBy: 1)
        if hue < 0 { hue += 1 }
        let saturation = min(1, own.s * to.s / max(from.s, 0.001))
        let brightness = min(1, own.b * to.b / max(from.b, 0.001))
        return NSColor(colorSpace: .sRGB, hue: hue, saturation: saturation, brightness: brightness, alpha: own.a)
    }

    private static func hsb(_ color: NSColor) -> (h: CGFloat, s: CGFloat, b: CGFloat, a: CGFloat) {
        var h: CGFloat = 0, s: CGFloat = 0, b: CGFloat = 0, a: CGFloat = 0
        (color.usingColorSpace(.sRGB) ?? color).getHue(&h, saturation: &s, brightness: &b, alpha: &a)
        return (h, s, b, a)
    }
}
