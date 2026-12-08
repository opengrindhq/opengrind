import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Learn, Practice or Interview, as three tiles at the top of the setup card, in that order: the symbol, the name and a few words about each, laid out like the mode
/// tiles. The chosen one gets their accent rim and halo. Not the stock segmented picker: the
/// system's control was half of what read as "old" (docs/mac/ui.md).
struct SessionKindTiles: View {
    @Binding var selection: SessionKind
    let interviewer: String
    /// The rooms this question has. With only one there is nothing to choose, so no tiles.
    var kinds: [SessionKind] = SessionKind.allCases
    /// The start sheet sets the chip beside the words, which is shorter.
    var layout: SessionTileContent<EmptyView>.Layout = .stacked
    /// A tile's one-liner when it isn't the kind's own: a Codebase question's Practice with or without its assistant.
    var detail: (SessionKind) -> String? = { _ in nil }
    /// Why a tile can't be chosen now (a format that is a round alone has no Interview); nil when it can.
    var unavailable: (SessionKind) -> String? = { _ in nil }

    var body: some View {
        if kinds.count > 1 {
            HStack(spacing: 8) {
                ForEach(kinds) { kind in
                    let why = unavailable(kind)
                    Tile(kind: kind, selected: kind == selection, interviewer: interviewer, layout: layout,
                         detail: detail(kind) ?? SessionKindTiles.detail(kind, interviewer: interviewer), unavailable: why) {
                        withAnimation(.spring(duration: 0.3, bounce: 0.12)) { selection = kind }
                    }
                }
            }
            // Tiles in a row keep one height when a description takes two lines.
            .fixedSize(horizontal: false, vertical: true)
        }
    }

    static func symbol(_ kind: SessionKind) -> String {
        switch kind {
        case .learn: "graduationcap"
        case .interview: "person.wave.2"
        case .practice: "pencil.and.scribble"
        case .help: "sparkles"
        }
    }

    static func title(_ kind: SessionKind) -> String {
        switch kind {
        case .learn: "Learn"
        case .interview: "Interview"
        case .practice: "Practice"
        case .help: "Help"
        }
    }

    /// A system design question has no tests, so its Practice is the board alone.
    static func detail(_ kind: SessionKind, interviewer: String, design: Bool = false) -> String {
        switch kind {
        case .learn: "With a mentor, at your pace"
        case .interview: "\(interviewer) asks and reports"
        case .practice: design ? "Just you and the board, no AI" : "Just you and the tests, no AI"
        case .help: "A mentor on your attempt"
        }
    }

    private struct Tile: View {
        let kind: SessionKind
        let selected: Bool
        let interviewer: String
        var layout: SessionTileContent<EmptyView>.Layout = .stacked
        let detail: String
        var unavailable: String?
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            let shape = SessionTileContent<EmptyView>.shape
            let enabled = unavailable == nil
            Button(action: action) {
                SessionTileContent(kind: kind, detail: detail, layout: layout, tone: selected ? .accented : .plain)
                    .padding(.horizontal, layout == .inline ? 12 : 14)
                    .padding(.vertical, layout == .inline ? 10 : 12)
                    .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: layout == .inline ? .leading : .topLeading)
                    .background(Palette.panel, in: shape)
                    .overlay(shape.strokeBorder(selected ? Palette.accent : hovering && enabled ? Palette.glyph3 : Palette.line2, lineWidth: selected ? 1.5 : 1))
                    .background(shape.inset(by: -4).fill(selected ? Palette.accentTint : .clear))
                    .contentShape(shape)
                    .opacity(enabled ? 1 : 0.45)
            }
            .buttonStyle(.plain)
            .disabled(!enabled)
            .onHover { hovering = $0 }
            .help(unavailable ?? "")
            .accessibilityLabel(SessionKindTiles.title(kind))
            .accessibilityHint(unavailable ?? detail)
            .accessibilityAddTraits(selected ? .isSelected : [])
        }
    }
}

/// What a session tile looks like inside, shared by the setup's picker and the question page's start strip, so the two read as
/// one thing: the corner, the symbol chip, the name and the one-liner. The picker stacks the chip over the words; the strip sets
/// them in a row, which is a good deal shorter.
struct SessionTileContent<Accessory: View>: View {
    enum Layout { case stacked, inline }
    /// Quiet; the accent on the symbol alone; or white on the accent fill.
    enum Tone { case plain, accented, onAccent }

    static var shape: RoundedRectangle { RoundedRectangle(cornerRadius: 10, style: .continuous) }

    let kind: SessionKind
    /// The name, when it isn't the kind's own ("Continue").
    var title: String?
    let detail: String
    let layout: Layout
    let tone: Tone
    /// Beside the name: the shortcut, or the spinner.
    let accessory: Accessory

    init(kind: SessionKind, title: String? = nil, detail: String, layout: Layout, tone: Tone, @ViewBuilder accessory: () -> Accessory) {
        self.kind = kind
        self.title = title
        self.detail = detail
        self.layout = layout
        self.tone = tone
        self.accessory = accessory()
    }

    var body: some View {
        switch layout {
        case .stacked:
            VStack(alignment: .leading, spacing: 2) {
                chip.padding(.bottom, 8)
                words
            }
        case .inline:
            HStack(spacing: 10) {
                chip
                words
            }
        }
    }

    private var chip: some View {
        Image(systemName: SessionKindTiles.symbol(kind))
            .font(.ui(15))
            .foregroundStyle(tone == .plain ? Palette.label2 : tone == .accented ? Palette.accentText : Palette.onAccent)
            .frame(width: 30, height: 30)
            .background(tone == .plain ? Palette.raised : tone == .accented ? Palette.accentTint : Palette.onAccent.opacity(0.2),
                        in: RoundedRectangle(cornerRadius: 8, style: .continuous))
    }

    private var words: some View {
        VStack(alignment: .leading, spacing: layout == .stacked ? 2 : 1) {
            HStack(spacing: 7) {
                Text(title ?? SessionKindTiles.title(kind))
                    .font(.ui(13, .semibold))
                    .foregroundStyle(tone == .onAccent ? Palette.onAccent : Palette.label)
                accessory
            }
            Text(detail)
                .font(.ui(11.5))
                .foregroundStyle(tone == .onAccent ? Palette.onAccent.opacity(0.9) : Palette.label3)
                .lineLimit(2)
                .fixedSize(horizontal: false, vertical: true)
        }
    }
}

extension SessionTileContent where Accessory == EmptyView {
    init(kind: SessionKind, title: String? = nil, detail: String, layout: Layout, tone: Tone) {
        self.init(kind: kind, title: title, detail: detail, layout: layout, tone: tone) { EmptyView() }
    }
}

/// The ways into a question, as tiles under its title: Learn, Practice, Interview, in that order, only the ones
/// it has. Practice is the filled one and the default; the other two are plain tiles whose symbol alone carries the accent, as
/// Ask Sam's does, so they read as choices and not as switched off. Under them, when something would help the person's next
/// step, one quiet line says so (`StartNudge`) and the tile it points at gets an accent rim.
struct SessionStartStrip: View {
    let kinds: [SessionKind]
    let interviewer: String
    /// A system design question: its Practice is the board.
    var design = false
    /// "Continue" while a Build draft is waiting.
    var practiceTitle = "Practice"
    /// Practice's one-liner when it isn't the usual: a Codebase question's With AI format has an assistant.
    var practiceDetail: String?
    var practiceIsOpening = false
    var nudge: StartNudge.Line?
    /// A tile's tooltip; nil is its one-liner.
    var help: (SessionKind) -> String? = { _ in nil }
    let start: (SessionKind) -> Void

    private static let width: CGFloat = 720
    private static let gap: CGFloat = 8

    var body: some View {
        // Three columns of the strip's width, so a question with two rooms has two tiles of the same size, not two wide ones.
        let tile = (Self.width - 2 * Self.gap) / 3
        let count = CGFloat(kinds.count)
        VStack(alignment: .leading, spacing: 9) {
            HStack(spacing: Self.gap) {
                ForEach(kinds) { kind in
                    ActionTile(kind: kind, interviewer: interviewer, design: design, title: kind == .practice ? practiceTitle : nil,
                               detail: kind == .practice ? practiceDetail : nil, isOpening: kind == .practice && practiceIsOpening, rimmed: nudge?.kind == kind && kind != .practice,
                               help: help(kind)) { start(kind) }
                }
            }
            .fixedSize(horizontal: false, vertical: true)
            .frame(maxWidth: tile * count + Self.gap * max(count - 1, 0), alignment: .leading)
            if let nudge {
                NudgeLine(line: nudge)
            }
        }
        .frame(maxWidth: Self.width, alignment: .leading)
    }

    private struct ActionTile: View {
        let kind: SessionKind
        let interviewer: String
        let design: Bool
        let title: String?
        var detail: String?
        let isOpening: Bool
        let rimmed: Bool
        let help: String?
        let action: () -> Void
        @State private var hovering = false
        @Environment(\.isEnabled) private var isEnabled

        var body: some View {
            let detail = detail ?? SessionKindTiles.detail(kind, interviewer: interviewer, design: design)
            let primary = kind == .practice
            Button(action: action) {
                SessionTileContent(kind: kind, title: title, detail: detail, layout: .inline, tone: primary ? .onAccent : .accented) {
                    if primary {
                        if isOpening {
                            ProgressView().controlSize(.mini).tint(Palette.onAccent)
                        } else {
                            KeyHint("⌘↩", style: .onAccent)
                        }
                    }
                }
                .padding(.horizontal, 12)
                .padding(.vertical, 10)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .leading)
            }
            .buttonStyle(TileSurfaceStyle(primary: primary, rimmed: rimmed, hovering: hovering && isEnabled))
            .onHover { hovering = $0 }
            .opacity(isEnabled ? 1 : 0.45)
            .modifier(PracticeShortcut(isOn: primary))
            .help(help ?? detail)
            .accessibilityLabel(title ?? SessionKindTiles.title(kind))
            .accessibilityHint(detail)
        }
    }

    /// A tile's surface: the primary or secondary button surface, so a tile looks like the buttons elsewhere, and presses like them.
    private struct TileSurfaceStyle: ButtonStyle {
        let primary: Bool
        let rimmed: Bool
        let hovering: Bool
        @Environment(\.isEnabled) private var isEnabled

        func makeBody(configuration: Configuration) -> some View {
            let shape = SessionTileContent<EmptyView>.shape
            configuration.label
                .background {
                    if primary {
                        PrimarySurface(shape: shape, hovering: hovering, isPressed: configuration.isPressed, isEnabled: isEnabled)
                    } else {
                        SecondarySurface(shape: shape, hovering: hovering)
                    }
                }
                .overlay {
                    if rimmed && !primary {
                        shape.strokeBorder(Palette.accent, lineWidth: 1.5)
                    }
                }
                .contentShape(shape)
                .scaleEffect(configuration.isPressed ? 0.98 : 1)
                .animation(.spring(duration: 0.18, bounce: 0.35), value: configuration.isPressed)
        }
    }

    /// Only the Practice tile answers ⌘↩.
    private struct PracticeShortcut: ViewModifier {
        let isOn: Bool

        func body(content: Content) -> some View {
            if isOn { content.keyboardShortcut(.return, modifiers: .command) } else { content }
        }
    }

    private struct NudgeLine: View {
        let line: StartNudge.Line

        var body: some View {
            HStack(alignment: .firstTextBaseline, spacing: 6) {
                Image(systemName: SessionKindTiles.symbol(line.kind))
                    .font(.ui(11))
                    .foregroundStyle(Palette.accentText)
                // The part that says what to do is the accent's; what is so stays quiet.
                Text("\(Text(line.lead + " ").foregroundStyle(Palette.label2))\(Text(line.next).foregroundStyle(Palette.accentText).fontWeight(.medium))")
                    .font(.ui(12))
                    .fixedSize(horizontal: false, vertical: true)
            }
            .accessibilityElement(children: .combine)
        }
    }
}

/// A shared button for starting a session anywhere outside the start strip: the kind's own symbol and name, so a
/// place that starts Learn, Practice or Interview says so the same way everywhere. The one filled button on its screen is
/// `isPrimary`; the others keep the symbol alone in the accent, as Ask Sam does.
struct SessionKindButton: View {
    let kind: SessionKind
    /// When it isn't the kind's own name ("Practice again").
    var title: String?
    /// When the symbol isn't the kind's: a repeat whose kind isn't known.
    var symbol: String?
    var size: OpenGrindButtonStyle.Size = .regular
    var isPrimary = false
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            Label {
                Text(title ?? SessionKindTiles.title(kind))
            } icon: {
                Image(systemName: symbol ?? SessionKindTiles.symbol(kind))
                    .foregroundStyle(isPrimary ? Palette.onAccent : Palette.accentText)
            }
        }
        .buttonStyle(.opengrind(isPrimary ? .primary : .secondary, size))
    }
}
