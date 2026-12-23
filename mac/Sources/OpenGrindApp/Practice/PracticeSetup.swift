import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Practice, Learn or Interview, as three tiles at the top of the setup card, in that order: the symbol, the name and a few words about each, laid out like the mode
/// tiles. The chosen one gets their accent rim and halo. Not the stock segmented picker: the
/// system's control was half of what read as "old" (docs/mac/ui.md).
struct SessionKindTiles: View {
    @Binding var selection: SessionKind
    let interviewer: String
    /// The rooms this question has. With only one there is nothing to choose, so no tiles.
    var kinds: [SessionKind] = SessionKind.allCases
    /// The start sheet sets the chip beside the words, which is shorter.
    var layout: SessionTileLayout = .stacked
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

    /// A tile's one-liner on the start sheet. The question page's are `StartTile`'s.
    static func detail(_ kind: SessionKind, interviewer: String) -> String {
        switch kind {
        case .learn: "With a mentor, at your pace"
        case .interview: "\(interviewer) asks and reports"
        case .practice: "Just you and the tests, no AI"
        case .help: "A mentor on your attempt"
        }
    }

    private struct Tile: View {
        let kind: SessionKind
        let selected: Bool
        let interviewer: String
        var layout: SessionTileLayout = .stacked
        let detail: String
        var unavailable: String?
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            let shape = SessionTileContent<EmptyView>.shape
            let enabled = unavailable == nil
            let tile: StartTile = kind == .learn ? .learn : kind == .interview ? .interview : .practice
            let facts = StartTile.Facts(interviewer: interviewer)
            let hasAI = tile.hasAI(facts)
            Button(action: action) {
                SessionTileContent(symbol: SessionKindTiles.symbol(kind), title: SessionKindTiles.title(kind), detail: detail, layout: layout,
                                   tone: selected ? .accented : .plain) {
                    if hasAI { WithAIMark(short: true, help: tile.aiHelp(facts)) }
                }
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
            .accessibilityLabel(StartTile.spoken(SessionKindTiles.title(kind), hasAI: hasAI))
            .accessibilityHint(unavailable ?? detail)
            .accessibilityAddTraits(selected ? .isSelected : [])
        }
    }
}

enum SessionTileLayout { case stacked, inline, strip }

/// A tile's symbol chip: quiet; the accent on its tint; white on the accent, for the default; or With AI's violet.
enum SessionTileTone { case plain, accented, filled, ai }

/// What a session tile looks like inside, shared by the setup's picker and the question page's start strip, so the two read as
/// one thing: the corner, the symbol chip, the name and the one-liner. The picker stacks the chip over the words; the start sheet sets
/// them in a row, which is a good deal shorter, and the strip does the same a size smaller, on one line each.
struct SessionTileContent<Accessory: View>: View {
    typealias Layout = SessionTileLayout
    typealias Tone = SessionTileTone

    static var shape: RoundedRectangle { RoundedRectangle(cornerRadius: 10, style: .continuous) }

    let symbol: String
    let title: String
    let detail: String
    let layout: Layout
    let tone: Tone
    /// Beside the name: the AI mark, the shortcut, or the spinner.
    @ViewBuilder let accessory: Accessory

    var body: some View {
        switch layout {
        case .stacked:
            VStack(alignment: .leading, spacing: 2) {
                chip.padding(.bottom, 8)
                words
            }
        case .inline, .strip:
            HStack(spacing: 10) {
                chip
                words
            }
        }
    }

    private var chip: some View {
        let side: CGFloat = layout == .strip ? 28 : 30
        let (symbolColor, fill) = switch tone {
        case .plain: (Palette.label2, Palette.raised)
        case .accented: (Palette.accentText, Palette.accentTint)
        case .filled: (Palette.onAccent, Palette.accent)
        case .ai: (Palette.violet, Palette.violetFill)
        }
        return Image(systemName: symbol)
            .font(.ui(layout == .strip ? 14 : 15))
            .foregroundStyle(symbolColor)
            .frame(width: side, height: side)
            .background(fill, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
    }

    private var words: some View {
        VStack(alignment: .leading, spacing: layout == .stacked ? 2 : layout == .inline ? 1 : 0) {
            HStack(spacing: 7) {
                Text(title)
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                accessory
            }
            Text(detail)
                .font(.ui(layout == .strip ? 11 : 11.5))
                .foregroundStyle(Palette.label3)
                .lineLimit(layout == .strip ? 1 : 2)
                .fixedSize(horizontal: false, vertical: true)
        }
    }
}

/// The page's Solution tile: what it needs beyond its words.
struct SolutionTile {
    /// The page is still reading the question, so whether there is a solution isn't known: the tile keeps its place, unseen.
    var isReading = false
    /// Pressed, and still loading.
    var isOpening = false
    /// Why it couldn't be opened, said under the strip.
    var failure: String?
    let open: () -> Void
}

/// The ways into a question, as tiles under its title: Practice, Solution, Learn, Interview, in that order, only the ones
/// it has (`StartTile`). Every tile has the same quiet surface and is as wide as its words; they wrap where the page is narrow. Practice is
/// the default, by its filled symbol and its shortcut alone. What has an AI in it says so, in With AI's violet. Under them, when something
/// would help the person's next step, one quiet line says so (`StartNudge`) and the tile it points at gets an accent rim.
struct SessionStartStrip: View {
    let kinds: [SessionKind]
    let facts: StartTile.Facts
    /// Nil where the question has no solution to read.
    var solution: SolutionTile?
    /// "Continue" while a Build draft is waiting.
    var practiceTitle = "Practice"
    var practiceIsOpening = false
    /// Whether a session can start now. The solution is read either way: reading starts none.
    var canStart = true
    var nudge: StartNudge.Line?
    /// A tile's tooltip; nil is its one-liner.
    var help: (SessionKind) -> String? = { _ in nil }
    let start: (SessionKind) -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 9) {
            WrappingRow(spacing: 8) {
                ForEach(StartTile.shown(kinds: kinds, hasSolution: solution != nil), id: \.self) { tile in
                    if let kind = tile.kind {
                        let practice = kind == .practice
                        ActionTile(tile: tile, facts: facts, title: practice ? practiceTitle : tile.title, isOpening: practice && practiceIsOpening,
                                   rimmed: nudge?.kind == kind && !practice, help: help(kind)) { start(kind) }
                            .disabled(!canStart)
                    } else if let solution {
                        ActionTile(tile: tile, facts: facts, title: tile.title, isOpening: solution.isOpening, rimmed: false,
                                   help: "Read the solution (⌘R)", action: solution.open)
                            .disabled(solution.isReading)
                            .opacity(solution.isReading ? 0 : 1)
                            .accessibilityHidden(solution.isReading)
                            .animation(.easeOut(duration: 0.12), value: solution.isReading)
                    }
                }
            }
            if let failure = solution?.failure {
                HStack(alignment: .firstTextBaseline, spacing: 6) {
                    Image(systemName: "exclamationmark.triangle").font(.ui(11)).foregroundStyle(Palette.warning)
                    Text("The solution couldn't be loaded. \(failure)")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                .frame(maxWidth: 720, alignment: .leading)
                .accessibilityElement(children: .combine)
            }
            if let nudge {
                NudgeLine(line: nudge)
                    .frame(maxWidth: 720, alignment: .leading)
            }
        }
    }

    private struct ActionTile: View {
        let tile: StartTile
        let facts: StartTile.Facts
        let title: String
        let isOpening: Bool
        let rimmed: Bool
        let help: String?
        let action: () -> Void
        @State private var hovering = false
        @Environment(\.isEnabled) private var isEnabled

        var body: some View {
            let detail = tile.detail(facts)
            let hasAI = tile.hasAI(facts)
            let tone: SessionTileTone = switch tile {
            case .practice: .filled
            case .solution: .accented
            case .learn, .interview: .ai
            }
            // The page can open under a double-click on a question's row, and the second click lands here.
            Button { RowClick.onFirst(action) } label: {
                SessionTileContent(symbol: tile.symbol, title: title, detail: detail, layout: .strip, tone: tone) {
                    if hasAI { WithAIMark(short: true, help: tile.aiHelp(facts)) }
                    if isOpening {
                        ProgressView().controlSize(.mini)
                    } else if tile == .practice {
                        KeyHint("⌘↩")
                    }
                }
                .padding(.leading, 10)
                .padding(.trailing, 14)
                .frame(height: 48)
                .fixedSize()
            }
            .buttonStyle(TileSurfaceStyle(rimmed: rimmed, hovering: hovering && isEnabled))
            .onHover { hovering = $0 }
            .opacity(isEnabled ? 1 : 0.45)
            .modifier(TileShortcut(tile: tile))
            .help(help ?? detail)
            .accessibilityLabel(StartTile.spoken(title, hasAI: hasAI))
            .accessibilityHint(detail)
        }
    }

    /// A tile's surface: the secondary button's, so a tile looks like the buttons elsewhere, and presses like them.
    private struct TileSurfaceStyle: ButtonStyle {
        let rimmed: Bool
        let hovering: Bool

        func makeBody(configuration: Configuration) -> some View {
            let shape = SessionTileContent<EmptyView>.shape
            configuration.label
                .background { SecondarySurface(shape: shape, hovering: hovering) }
                .overlay {
                    if rimmed { shape.strokeBorder(Palette.accent, lineWidth: 1.5) }
                }
                .contentShape(shape)
                .scaleEffect(configuration.isPressed ? 0.98 : 1)
                .animation(.spring(duration: 0.18, bounce: 0.35), value: configuration.isPressed)
        }
    }

    /// ⌘↩ is Practice's and ⌘R the solution's.
    private struct TileShortcut: ViewModifier {
        let tile: StartTile

        func body(content: Content) -> some View {
            switch tile {
            case .practice: content.keyboardShortcut(.return, modifiers: .command)
            case .solution: content.keyboardShortcut("r", modifiers: .command)
            case .learn, .interview: content
            }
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
