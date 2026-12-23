import AppKit
import OpenGrindCore
import OpenGrindDossier
import SwiftUI

// The pieces every screen shares. Sizes are the design's points.
// Controls are drawn here rather than taken from AppKit: stock segmented pickers, pop-ups and
// switches were half of what made the first two builds read as "old".

/// Easy / Medium / Hard: tinted text on a quiet capsule, never a saturated block. The one pill wherever questions are listed;
/// Explore's table draws the same one in AppKit (`ExploreDrawing.pill`).
struct DifficultyPill: View {
    private let word: String
    private let ink: Color
    private let fill: Color

    init(difficulty: Difficulty) {
        word = Format.difficulty(difficulty)
        ink = Palette.difficulty(difficulty)
        fill = Palette.difficultyFill(difficulty)
    }

    /// A System Design question's, which can also be Expert.
    init(difficulty: SystemDesignDifficulty) {
        self.init(level: (SystemDesignDifficulty.allCases.firstIndex(of: difficulty) ?? 0) + 1)
    }

    /// A row that has Explore's level, 1 easy to 4 expert.
    init(level: Int) {
        let colours = Ink.level(level)
        word = ExploreText.level(level)
        if (1...3).contains(level) {
            ink = Color(nsColor: colours.text)
            fill = Color(nsColor: colours.fill)
        } else {
            // Expert is the accent: `Palette`'s, so the pill follows the colour theme.
            ink = Palette.accentText
            fill = Palette.accentTint
        }
    }

    var body: some View {
        Text(word)
            .font(.ui(11.5, .semibold))
            .foregroundStyle(ink)
            .padding(.horizontal, 8)
            .frame(height: 20)
            .background(fill, in: Capsule())
            // Never "Med…": in a tight row the title beside it gives way first.
            .fixedSize()
            .accessibilityElement(children: .ignore)
            .accessibilityLabel("Difficulty: \(word)")
    }
}

/// A hire signal's name in its colour, as a History row or a solution's score shows it.
struct SignalLabel: View {
    let signal: Report.HireSignal
    var font: Font = .ui(13, .medium)

    var body: some View {
        Text(signal.displayName)
            .font(font)
            .foregroundStyle(Palette.signal(signal))
    }
}

extension Report.HireSignal {
    /// The five steps the report's scale line names, best last.
    static let scale: [Report.HireSignal] = [.noHire, .leanNoHire, .leanHire, .hire, .strongHire]
}

/// A keyboard shortcut as a keycap beside the action it triggers ("⌘↩"): the shortcut is
/// learnt where the action is, not from a menu nobody opens mid-interview.
struct KeyHint: View {
    enum Style { case cap, onAccent, plain }

    let keys: String
    var style: Style = .cap
    var color: Color?

    init(_ keys: String, style: Style = .cap, color: Color? = nil) {
        self.keys = keys
        self.style = style
        self.color = color
    }

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 5, style: .continuous)
        Text(keys)
            .font(.mono(10.5, .medium))
            .foregroundStyle(color ?? (style == .onAccent ? Palette.onAccent.opacity(0.9) : Palette.label3))
            .padding(.horizontal, style == .plain ? 0 : 5)
            .frame(height: style == .plain ? nil : 18)
            .background {
                switch style {
                case .cap:
                    shape.fill(Palette.raised2)
                        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 0.5))
                        .overlay(alignment: .bottom) { Palette.line2.frame(height: 1).clipShape(shape) }
                case .onAccent:
                    shape.fill(Palette.onAccent.opacity(0.16))
                case .plain:
                    EmptyView()
                }
            }
            .fixedSize()
            .accessibilityHidden(true)
    }
}

/// A 1 pt rule in the hairline colour.
struct Hairline: View {
    var vertical = false

    var body: some View {
        Rectangle()
            .fill(Palette.line)
            .frame(width: vertical ? 1 : nil, height: vertical ? nil : 1)
    }
}

/// "RECENT", "EXAMPLE 1", "BY DIMENSION": a small tracked-out eyebrow over a group.
struct SectionLabel: View {
    let text: String
    var color: Color = Palette.label3
    /// What was typed in a search, marked where the label holds it.
    var highlight = ""
    /// One line, never wrapped: a row that is short drops the label instead.
    var singleLine = false

    init(_ text: String, color: Color = Palette.label3, highlight: String = "", singleLine: Bool = false) {
        self.text = text
        self.color = color
        self.highlight = highlight
        self.singleLine = singleLine
    }

    var body: some View {
        (highlight.isEmpty ? Text(text.uppercased()) : SheetMatch.text(text.uppercased(), highlighting: highlight))
            .font(.ui(10, .semibold))
            .tracking(0.8)
            .foregroundStyle(color)
            .lineLimit(singleLine ? 1 : nil)
            .fixedSize(horizontal: singleLine, vertical: false)
    }
}

/// Text parts separated by quiet middots: "No. 121 · Python 3 · 38 of 45 min".
func middotted(_ parts: [String], color: Color = Palette.label2) -> Text {
    var text = Text("")
    for (index, part) in parts.enumerated() {
        if index > 0 { text = Text("\(text)\(Text("  ·  ").foregroundStyle(Palette.glyph3))") }
        text = Text("\(text)\(Text(part).foregroundStyle(color))")
    }
    return text
}

/// Text parts with quiet middots between them that wrap between parts, never inside one: a line never
/// ends with a dot or starts with one, and a date is never cut. For a line that may be longer than its column.
struct MiddotFlow: View {
    let parts: [String]
    var color: Color = Palette.label2

    var body: some View {
        MiddotLayout {
            ForEach(Array(parts.enumerated()), id: \.offset) { index, part in
                if index > 0 {
                    Text("·").foregroundStyle(Palette.glyph3).accessibilityHidden(true)
                        .layoutValue(key: MiddotLayout.IsSeparator.self, value: true)
                }
                Text(part).foregroundStyle(color)
            }
        }
        .clipped()
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(parts.joined(separator: ", "))
    }
}

/// Parts and the dots between them, in the order the view lists them. A dot that would start a line
/// is put out of sight (the view clips), so the line starts with its part.
private struct MiddotLayout: Layout {
    struct IsSeparator: LayoutValueKey { static let defaultValue = false }

    static let gap: CGFloat = 8

    private struct Placed { var point: CGPoint; var size: CGSize; var hidden: Bool }

    private func arrange(_ subviews: Subviews, width: CGFloat) -> (placed: [Placed], size: CGSize) {
        var placed: [Placed] = []
        var x: CGFloat = 0, y: CGFloat = 0, line: CGFloat = 0, widest: CGFloat = 0
        var pendingDot: Int?
        for subview in subviews {
            if subview[IsSeparator.self] {
                pendingDot = placed.count
                placed.append(Placed(point: .zero, size: subview.sizeThatFits(.unspecified), hidden: true))
                continue
            }
            var size = subview.sizeThatFits(.unspecified)
            if size.width > width { size = subview.sizeThatFits(ProposedViewSize(width: width, height: nil)) }
            let dotWidth = pendingDot.map { placed[$0].size.width + Self.gap * 2 } ?? 0
            if x > 0, x + dotWidth + size.width > width {
                x = 0; y += line + 2; line = 0
                pendingDot = nil
            }
            if let dot = pendingDot, x > 0 {
                placed[dot].point = CGPoint(x: x + Self.gap, y: y)
                placed[dot].hidden = false
                x += dotWidth
            }
            pendingDot = nil
            placed.append(Placed(point: CGPoint(x: x, y: y), size: size, hidden: false))
            x += size.width
            line = max(line, size.height)
            widest = max(widest, x)
        }
        return (placed, CGSize(width: min(widest, width), height: y + line))
    }

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        arrange(subviews, width: proposal.width ?? .infinity).size
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        let (placed, _) = arrange(subviews, width: bounds.width)
        for (subview, item) in zip(subviews, placed) {
            let point = item.hidden
                ? CGPoint(x: bounds.minX - 10_000, y: bounds.minY)
                : CGPoint(x: bounds.minX + item.point.x, y: bounds.minY + item.point.y)
            subview.place(at: point, anchor: .topLeading, proposal: ProposedViewSize(width: item.size.width, height: item.size.height))
        }
    }
}

/// A chip: filter toggles, company names, menus. Outlined; filled and full-contrast when on.
struct Chip<Label: View>: View {
    var selected = false
    var height: CGFloat = 26
    @ViewBuilder var label: Label
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 7, style: .continuous)
        label
            .font(.ui(12, .medium))
            .foregroundStyle(selected ? Palette.label : Palette.label2)
            .lineLimit(1)
            .fixedSize()
            .padding(.horizontal, 10)
            .frame(height: height)
            .background(selected ? Palette.raised2 : hovering ? Palette.raised : .clear, in: shape)
            .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
            .contentShape(shape)
            .onHover { hovering = $0 }
            .animation(.easeOut(duration: 0.12), value: hovering)
    }
}

extension View {
    /// A pill's fill and hairline. A rounded rectangle and not `Capsule`, whose stroked border leaves a short upright line at each end.
    func pillSurface(_ fill: Color, border: Color, height: CGFloat) -> some View {
        let shape = RoundedRectangle(cornerRadius: height / 2, style: .circular)
        return background(fill, in: shape).overlay(shape.strokeBorder(border, lineWidth: 1)).contentShape(shape)
    }
}

/// A chip that picks or jumps to one of several: a name, its count, and the choice tinted. The same pill wherever one does that.
struct PillChip: View {
    let name: String
    var count: Int?
    let isOn: Bool
    /// 30 on a page's tools row, beside its buttons.
    var height: CGFloat = 26
    /// A chevron: the chip opens a menu.
    var opensMenu = false

    var body: some View {
        HStack(spacing: 5) {
            Text(name)
            if let count, count > 0 {
                Text(count.formatted())
                    .font(.mono(10.5))
                    .foregroundStyle(isOn ? Palette.accentText.opacity(0.75) : Palette.label3)
            }
            if opensMenu { Image(systemName: "chevron.down").font(.ui(8.5, .bold)) }
        }
        .font(.ui(height > 26 ? 12.5 : 12, isOn ? .semibold : .medium))
        .foregroundStyle(isOn ? Palette.accentText : Palette.label2)
        .padding(.horizontal, 11)
        .frame(height: height)
        .pillSurface(isOn ? Palette.accentTint : .clear, border: isOn ? .clear : Palette.line2, height: height)
    }
}

/// The raised thumb of segments and tiles: white (light) or lifted ink (dark), a hairline and
/// a short drop.
struct ThumbShape<S: InsettableShape>: View {
    let shape: S

    var body: some View {
        shape
            .fill(Palette.thumb)
            .overlay(shape.strokeBorder(Palette.line, lineWidth: 0.5))
            .overlay(shape.inset(by: 0.5).stroke(LinearGradient(colors: [Palette.highlight, .clear], startPoint: .top, endPoint: .center), lineWidth: 1))
            .shadow(color: Palette.dropShadow.opacity(0.8), radius: 1.5, y: 1)
    }
}

/// A segmented choice: a sunken track with a sliding thumb. Built by hand rather than with
/// `.pickerStyle(.segmented)`, whose look is the system's, not OpenGrind's.
struct ChoiceTrack<Value: Hashable>: View {
    let options: [Value]
    @Binding var selection: Value
    let title: (Value) -> String
    var isEnabled: (Value) -> Bool = { _ in true }
    var help: (Value) -> String? = { _ in nil }
    var compact = false
    /// Options with the violet sparkles before their name: a Codebase question's With AI formats.
    var marked: (Value) -> Bool = { _ in false }
    /// The segments share the whole width in equal parts.
    var fills = false
    @Namespace private var namespace

    var body: some View {
        HStack(spacing: 2) {
            ForEach(options, id: \.self) { option in
                Segment(
                    title: title(option), selected: option == selection, enabled: isEnabled(option),
                    compact: compact, marked: marked(option), fills: fills, namespace: namespace
                ) {
                    RowClick.onFirst { withAnimation(.spring(duration: 0.3, bounce: 0.12)) { selection = option } }
                }
                .disabled(!isEnabled(option))
                .help(help(option) ?? "")
            }
        }
        // A choice whose name is cut can't be read, so a tight row wraps what is beside the track instead.
        .fixedSize(horizontal: !fills, vertical: false)
        .padding(3)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    private struct Segment: View {
        let title: String
        let selected: Bool
        let enabled: Bool
        let compact: Bool
        var marked = false
        var fills = false
        let namespace: Namespace.ID
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            Button(action: action) {
                HStack(spacing: 4) {
                    if marked { Image(systemName: "sparkles").font(.ui(10, .semibold)).foregroundStyle(Palette.violet) }
                    Text(title)
                }
                    .font(.ui(12.5, selected ? .semibold : .medium))
                    .foregroundStyle(!enabled ? Palette.label3.opacity(0.6) : selected || hovering ? Palette.label : Palette.label2)
                    .padding(.horizontal, compact || fills ? 10 : 14)
                    .frame(maxWidth: fills ? .infinity : nil)
                    .frame(height: Metrics.filterHeight - 6)     // inside the track's own 3 pt inset
                    .background {
                        if selected {
                            ThumbShape(shape: RoundedRectangle(cornerRadius: 6, style: .continuous))
                                .matchedGeometryEffect(id: "thumb", in: namespace)
                        }
                    }
                    .contentShape(RoundedRectangle(cornerRadius: 6, style: .continuous))
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
            .accessibilityAddTraits(selected ? .isSelected : [])
        }
    }
}

/// A status dot (7 pt) in a semantic colour, with a soft ring of its own tint.
struct StatusDot: View {
    var color: Color
    var size: CGFloat = 7
    var ringed = false

    var body: some View {
        Circle()
            .fill(color)
            .frame(width: size, height: size)
            .background { if ringed { Circle().fill(color.opacity(0.18)).frame(width: size + 6, height: size + 6) } }
    }
}

/// A dismissible note across the top of a screen (settings that didn't save, a failed delete).
struct Banner: View {
    let text: String
    var systemImage = "exclamationmark.triangle.fill"
    var dismiss: (() -> Void)?

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            Image(systemName: systemImage)
                .foregroundStyle(Palette.warning)
            Text(text)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label)
                .frame(maxWidth: .infinity, alignment: .leading)
                .textSelection(.enabled)
            if let dismiss {
                Button(action: dismiss) {
                    Image(systemName: "xmark")
                        .font(.ui(11, .semibold))
                        .foregroundStyle(Palette.label2)
                }
                .buttonStyle(.plain)
                .help("Dismiss")
            }
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 10)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.warning.opacity(0.35), lineWidth: 1))
        .shadow(color: Palette.dropShadow, radius: 12, y: 4)
        .padding(.horizontal, 12)
        .padding(.top, 8)
    }
}

// MARK: - Buttons

/// OpenGrind's buttons. `primary` is the accent gradient (one per screen: Start, Run, Done);
/// `secondary` a raised outlined button; `ghost` text that fills on hover; `danger` End.
/// Hover brightens, a press sinks by 3%, disabled fades.
struct OpenGrindButtonStyle: ButtonStyle {
    /// `tinted` is a secondary button that is on (a pinned list's pin); `open` one whose card is showing.
    enum Kind { case primary, secondary, ghost, danger, tinted, open }
    /// `page` is a page's own tools: Random question, New list, Add questions.
    enum Size {
        case small, regular, page, medium, large

        /// From the button's edge to its words.
        var inset: CGFloat {
            switch self {
            case .small: 9
            case .regular: 12
            case .page: 13
            case .medium: 14
            case .large: 20
            }
        }
    }

    var kind: Kind = .secondary
    var size: Size = .regular
    /// The edges where a ghost button's words, not its hover band, sit on the page's column. The band reaches past it.
    var flush: Edge.Set = []

    func makeBody(configuration: Configuration) -> some View {
        OpenGrindButtonFace(kind: kind, size: size, isPressed: configuration.isPressed) { configuration.label }
            .padding(flush, -size.inset)
    }
}

/// The primary button's surface: the accent gradient, a top highlight and a glow. Shared by every button and tile that is the
/// one filled choice on its screen.
struct PrimarySurface<S: InsettableShape>: View {
    let shape: S
    var hovering = false
    var isPressed = false
    var isEnabled = true

    var body: some View {
        shape.fill(Palette.accentGradient)
            .overlay(shape.fill(Color.white.opacity(hovering ? 0.08 : 0)))
            .overlay(shape.fill(Color.black.opacity(isPressed ? 0.12 : 0)))
            .overlay(shape.inset(by: 0.5).stroke(LinearGradient(colors: [.white.opacity(0.28), .white.opacity(0)], startPoint: .top, endPoint: .center), lineWidth: 1))
            .shadow(color: Palette.accentRing.opacity(isEnabled ? (hovering ? 1 : 0.75) : 0), radius: hovering ? 12 : 9, y: 4)
    }
}

/// The secondary button's surface: a raised fill, a hairline and a top highlight. Shared by every button and tile that offers a
/// choice beside the primary one.
struct SecondarySurface<S: InsettableShape>: View {
    let shape: S
    var hovering = false

    var body: some View {
        shape.fill(hovering ? Palette.raised2 : Palette.raised)
            .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
            .overlay(shape.inset(by: 1).stroke(LinearGradient(colors: [Palette.highlight, .clear], startPoint: .top, endPoint: .center), lineWidth: 1))
    }
}

/// How an OpenGrind button looks. Its own view so a control that isn't a plain button, like one that opens a list, wears exactly the same face.
struct OpenGrindButtonFace<Label: View>: View {
    typealias Kind = OpenGrindButtonStyle.Kind
    typealias Size = OpenGrindButtonStyle.Size

    let kind: Kind
    var size: Size = .regular
    var isPressed = false
    @ViewBuilder var label: Label
    @Environment(\.isEnabled) private var isEnabled
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: radius, style: .continuous)
        label
            .font(.ui(fontSize, kind == .ghost ? .medium : .semibold))
            .lineLimit(1)
            .foregroundStyle(foreground)
            .padding(.horizontal, size.inset)
            .frame(height: height)
            .background { background(shape) }
            .contentShape(shape)
            .scaleEffect(isPressed ? 0.97 : 1)
            .opacity(isEnabled ? 1 : 0.45)
            .onHover { hovering = $0 && isEnabled }
            .animation(.easeOut(duration: 0.12), value: hovering)
            .animation(.spring(duration: 0.18, bounce: 0.35), value: isPressed)
    }

    @ViewBuilder private func background(_ shape: RoundedRectangle) -> some View {
        switch kind {
        case .primary:
            PrimarySurface(shape: shape, hovering: hovering, isPressed: isPressed, isEnabled: isEnabled)
        case .secondary:
            SecondarySurface(shape: shape, hovering: hovering)
        case .ghost:
            shape.fill(hovering || isPressed ? Palette.fill : .clear)
        case .danger:
            shape.fill(Palette.endFill)
                .overlay(shape.fill(Palette.end.opacity(hovering ? 0.08 : 0)))
                .overlay(shape.strokeBorder(Palette.end.opacity(0.22), lineWidth: 1))
        case .tinted:
            shape.fill(Palette.accentTint)
                .overlay(shape.strokeBorder(hovering ? Palette.accentRing : .clear, lineWidth: 1))
        case .open:
            shape.fill(Palette.raised2)
                .overlay(shape.strokeBorder(Palette.accentRing, lineWidth: 1))
        }
    }

    private var foreground: Color {
        switch kind {
        case .primary: Palette.onAccent
        case .secondary, .open: Palette.label
        case .tinted: Palette.accentText
        case .ghost: hovering ? Palette.label : Palette.label2
        case .danger: Palette.end
        }
    }

    private var height: CGFloat {
        switch size {
        case .small: 26
        case .regular: 30
        case .page: 32
        case .medium: 36
        case .large: 40
        }
    }

    private var radius: CGFloat {
        switch size {
        case .small: 7
        case .regular: 8
        case .page, .medium: 9
        case .large: 10
        }
    }

    private var fontSize: CGFloat {
        switch size {
        case .small: 12
        case .regular: 12.5
        case .page, .medium: 13
        case .large: 14
        }
    }
}

/// Words in a line that do something, in the accent colour in any window. `.link` draws in the text colour when its window isn't key.
struct TextLinkStyle: ButtonStyle {
    func makeBody(configuration: Configuration) -> some View {
        configuration.label
            .font(.ui(12, .medium))
            .foregroundStyle(Palette.accentText)
            .opacity(configuration.isPressed ? 0.6 : 1)
            .contentShape(Rectangle())
    }
}

/// Delete…, on a page where it sits among quieter buttons. It asks first, so the action is whatever brings up that question.
struct DeleteButton: View {
    let action: () -> Void

    var body: some View {
        Button(role: .destructive, action: action) {
            HStack(spacing: 6) {
                Image(systemName: "trash").font(.ui(10.5, .semibold))
                Text("Delete…")
            }
        }
        .buttonStyle(.opengrind(.danger, .small))
    }
}

extension ButtonStyle where Self == OpenGrindButtonStyle {
    static var primary: OpenGrindButtonStyle { OpenGrindButtonStyle(kind: .primary) }
    static var secondary: OpenGrindButtonStyle { OpenGrindButtonStyle(kind: .secondary) }
    static var ghost: OpenGrindButtonStyle { OpenGrindButtonStyle(kind: .ghost) }
    static var danger: OpenGrindButtonStyle { OpenGrindButtonStyle(kind: .danger) }
    static func opengrind(_ kind: OpenGrindButtonStyle.Kind, _ size: OpenGrindButtonStyle.Size = .regular, flush: Edge.Set = []) -> OpenGrindButtonStyle {
        OpenGrindButtonStyle(kind: kind, size: size, flush: flush)
    }
}

/// A square icon button for chrome (toggles in the top bar, the dock's captions): quiet until
/// hovered, filled when `isOn`.
struct IconButton: View {
    let systemImage: String
    /// What it does, for VoiceOver, and for the tooltip unless `help` says more.
    let label: String
    /// The tooltip when it says more than the label: a shortcut, or who it is about.
    var help: String?
    var isOn = false
    var size: CGFloat = 28
    var iconSize: CGFloat = 14
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            IconFace(systemImage: systemImage, isOn: isOn, size: size, iconSize: iconSize)
        }
        .buttonStyle(.plain)
        .help(help ?? label)
        .accessibilityLabel(label)
    }
}

/// A room's switch between light and dark, in its top row and the solution reader's (View → Switch Light and Dark, ⌥⌘L, does the same):
/// a moon while the app is light, a sun while it is dark.
struct ThemeSwitchButton: View {
    let app: AppModel
    @Environment(\.colorScheme) private var scheme

    var body: some View {
        let dark = scheme == .dark
        IconButton(systemImage: dark ? "sun.max" : "moon", label: dark ? "Light theme" : "Dark theme",
                   help: dark ? "Switch to the light theme (⌥⌘L)" : "Switch to the dark theme (⌥⌘L)") { app.switchTheme() }
    }
}

/// How a square icon control looks, for one that isn't a plain button (a dropdown's face).
struct IconFace: View {
    let systemImage: String
    var isOn = false
    var size: CGFloat = 28
    var iconSize: CGFloat = 14
    @State private var hovering = false
    @Environment(\.isEnabled) private var isEnabled

    var body: some View {
        let lit = hovering && isEnabled
        Image(systemName: systemImage)
            .font(.ui(iconSize, .regular))
            .foregroundStyle(isOn || lit ? Palette.label : Palette.label2)
            .frame(width: size, height: size)
            .background {
                // On is the segmented control's raised thumb; hovered is the quiet fill.
                if isOn {
                    ThumbShape(shape: RoundedRectangle(cornerRadius: size * 0.26, style: .continuous))
                } else if lit {
                    RoundedRectangle(cornerRadius: size * 0.26, style: .continuous).fill(Palette.fill)
                }
            }
            .contentShape(Rectangle())
            .opacity(isEnabled ? 1 : 0.45)
            .onHover { hovering = $0 }
            .animation(.easeOut(duration: 0.12), value: lit)
    }
}

/// A tab in a row of plain text tabs: the chosen one in the label's colour with an accent line under it. The line slides between tabs that share `namespace`.
struct UnderlineTabButton: View {
    let title: String
    var count: Int?
    let selected: Bool
    let namespace: Namespace.ID
    var fontSize: CGFloat = 13
    var topPadding: CGFloat = 11
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            HStack(spacing: 6) {
                // Always as wide as its bold self, so choosing a tab doesn't shift the others.
                ZStack {
                    Text(title)
                        .font(.ui(fontSize, .semibold))
                        .hidden()
                    Text(title)
                        .font(.ui(fontSize, selected ? .semibold : .medium))
                        .foregroundStyle(selected ? Palette.label : hovering ? Palette.label2 : Palette.label3)
                }
                if let count, count > 0 {
                    Text("\(count)")
                        .font(.mono(11, .medium))
                        .foregroundStyle(Palette.label3)
                        .monospacedDigit()
                }
            }
            .padding(.top, topPadding)
            .padding(.bottom, 12)
            .overlay(alignment: .bottom) {
                if selected {
                    Capsule().fill(Palette.accent).frame(height: 2)
                        .matchedGeometryEffect(id: "underline", in: namespace)
                }
            }
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}

/// The Mac's own settings, for a permission only they can change.
enum SystemSettings {
    static func openMicrophonePrivacy() {
        guard let url = URL(string: "x-apple.systempreferences:com.apple.preference.security?Privacy_Microphone") else { return }
        NSWorkspace.shared.open(url)
    }
}

// MARK: - Form controls

/// The switch: an accent-to-cyan track when on, a knob that slides with a spring: `onAccent` on the track (white, but dark on Graphite's light dark-mode track), white on the off track.
struct OpenGrindSwitchStyle: ToggleStyle {
    func makeBody(configuration: Configuration) -> some View {
        SwitchRow(configuration: configuration)
    }

    private struct SwitchRow: View {
        let configuration: Configuration
        @Environment(\.isEnabled) private var isEnabled

        var body: some View {
            HStack(spacing: 12) {
                SettingLabel { configuration.label }
                Spacer(minLength: 12)
                Button(action: flip) {
                    knobAndTrack
                }
                .buttonStyle(.plain)
                .accessibilityHidden(true)
            }
            // The whole row flips the switch, its words too, as a checkbox's title does: a
            // click beside the switch is never lost.
            .contentShape(Rectangle())
            .onTapGesture { if isEnabled { flip() } }
            .opacity(isEnabled ? 1 : 0.45)
            .accessibilityElement(children: .combine)
            .accessibilityAddTraits(.isToggle)
            .accessibilityValue(configuration.isOn ? "On" : "Off")
            .accessibilityAction { configuration.isOn.toggle() }
        }

        private func flip() {
            withAnimation(.spring(duration: 0.25, bounce: 0.25)) { configuration.isOn.toggle() }
        }

        private var knobAndTrack: some View {
            ZStack(alignment: configuration.isOn ? .trailing : .leading) {
                Capsule()
                    .fill(configuration.isOn ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(Palette.fillStrong))
                    .overlay(Capsule().strokeBorder(configuration.isOn ? .clear : Palette.line, lineWidth: 1))
                Circle()
                    .fill(configuration.isOn ? Palette.onAccent : Color.white)
                    .shadow(color: .black.opacity(0.25), radius: 1.5, y: 1)
                    .padding(2)
            }
            .frame(width: 34, height: 20)
            .contentShape(Capsule())
        }
    }
}

/// A text field: a sunken well with a hairline, an accent ring while focused, and a prompt the app draws itself. AppKit's own
/// placeholder took the typed text's colour in a real window whatever `prompt:` asked for, so an empty field read as a filled one.
/// `well: false` is for a field inside something that draws its own box (search, the reply bar).
struct PromptedField: View {
    private let title: String
    @Binding private var text: String
    private let prompt: String
    private let axis: Axis
    private let secure: Bool
    private let well: Bool
    private let newlineOnReturn: Bool
    private let onCommandReturn: (() -> Void)?
    @Environment(\.lineLimit) private var lineLimit
    @Environment(\.multilineTextAlignment) private var textAlignment

    /// - Parameters:
    ///   - newlineOnReturn: for a text area (notes, an answer): Return adds a line at the cursor. AppKit's own handling of Return in a
    ///     vertical field ends the edit and selects every word, so the next key typed replaces them. A bar that sends on Return
    ///     leaves this off and uses `onSubmit`.
    ///   - onCommandReturn: ⌘↩ in the field does this (save, send) instead of whatever ⌘↩ means in the window.
    init(_ title: String, text: Binding<String>, prompt: String, axis: Axis = .horizontal, secure: Bool = false, well: Bool = true,
         newlineOnReturn: Bool = false, onCommandReturn: (() -> Void)? = nil) {
        self.title = title
        _text = text
        self.prompt = prompt
        self.axis = axis
        self.secure = secure
        self.well = well
        self.newlineOnReturn = newlineOnReturn
        self.onCommandReturn = onCommandReturn
    }

    var body: some View {
        if well {
            FieldChrome(isMultiline: axis == .vertical) { field }
        } else {
            field
        }
    }

    /// The prompt shares the field's first baseline, so it sits where the first typed letter will.
    private var field: some View {
        ZStack(alignment: Alignment(horizontal: horizontal, vertical: .firstTextBaseline)) {
            input.textFieldStyle(.plain)
            if text.isEmpty {
                Text(prompt)
                    .foregroundStyle(Palette.prompt)
                    .lineLimit(axis == .horizontal ? 1 : lineLimit)
                    .truncationMode(.tail)
                    .allowsHitTesting(false)
                    .accessibilityHidden(true)
            }
        }
    }

    @ViewBuilder private var input: some View {
        if secure {
            SecureField(title, text: $text, prompt: Text(verbatim: ""))
        } else {
            TextField(title, text: $text, prompt: Text(verbatim: ""), axis: axis)
                .onKeyPress(.return, phases: [.down, .repeat]) { press in Self.handleReturn(press, newline: newlineOnReturn, command: onCommandReturn) }
        }
    }

    /// The window a key press was handed to directly (`NSWindow.sendEvent`), which AppKit doesn't record as the current event's:
    /// tests set it, as several windows can hold a field at once there. Nil in the app.
    static var windowReceivingKeys: NSWindow?

    /// The text view being typed in: the key press's own window's first, then the key window's, or failing that any window's (a
    /// window the app isn't active in has none key).
    private static func editingField() -> NSTextView? {
        // The window of the key press itself first: with more than one window holding a field, the first one found may be another.
        let own = [windowReceivingKeys, NSApp.currentEvent?.type == .keyDown ? NSApp.currentEvent?.window : nil]
        for window in own.compactMap({ $0 }) + [NSApp.keyWindow, NSApp.mainWindow].compactMap({ $0 }) + NSApp.windows {
            if let field = window.firstResponder as? NSTextView { return field }
        }
        return nil
    }

    /// A field that takes the keyboard with words in it selects them, so the next letter would replace them. Where the words were being
    /// typed a moment ago, in a field this one stands in for, the cursor goes to their end instead.
    static func typeOn(from words: String) async {
        for _ in 0..<20 {
            try? await Task.sleep(for: .milliseconds(10))
            guard let field = editingField(), field.isFieldEditor, field.string == words else { continue }
            let all = NSRange(location: 0, length: (words as NSString).length)
            guard field.selectedRange() == all else { continue }
            return field.setSelectedRange(NSRange(location: all.length, length: 0))
        }
    }

    /// Return in a text area adds a line where the cursor is; ⌘↩ runs `command`; anything else is left to the field.
    static func handleReturn(_ press: KeyPress, newline: Bool, command: (() -> Void)?) -> KeyPress.Result {
        if press.modifiers.contains(.command) {
            guard let command else { return .ignored }
            command()
            return .handled
        }
        // Return that commits an input method's composition (Japanese, Chinese, Korean, an accent) is the field's own.
        guard newline, let field = Self.editingField(), !field.hasMarkedText() else { return .ignored }
        // Typed as a character, so the binding follows and the cursor moves on, replacing any selection as typing does.
        field.insertText("\n", replacementRange: field.selectedRange())
        return .handled
    }

    private var horizontal: HorizontalAlignment {
        switch textAlignment {
        case .leading: .leading
        case .center: .center
        case .trailing: .trailing
        }
    }
}

/// The outline of a field or an open dropdown, with the accent ring while it has focus.
///
/// On a screen without Retina scaling one point is one pixel, so a 1.5pt line can't be drawn
/// sharp: it becomes a solid line plus a faded half line, which shows as a rough edge on the
/// light theme. There the focused line is 1pt, a whole pixel. The glow outside it is
/// blurred rather than a hard ring, so it has no second edge to step at the corners, and it sits
/// behind the fill so none of it spills inside.
struct FocusRing<S: InsettableShape>: ViewModifier {
    let shape: S
    let fill: Color
    let active: Bool
    @Environment(\.displayScale) private var displayScale

    func body(content: Content) -> some View {
        let width: CGFloat = active ? (displayScale >= 2 ? 1.5 : 1) : 1
        content
            .background(fill, in: shape)
            .background(shape.stroke(Palette.accentRing, lineWidth: 3).blur(radius: 2.5).opacity(active ? 1 : 0))
            .overlay(shape.strokeBorder(active ? Palette.accent : Palette.line2, lineWidth: width))
    }
}

extension View {
    func focusRing<S: InsettableShape>(_ shape: S, fill: Color, active: Bool) -> some View {
        modifier(FocusRing(shape: shape, fill: fill, active: active))
    }
}

/// The well around a field; shared with what isn't a plain field (a search row with its icon, a date's button).
struct FieldChrome<Content: View>: View {
    var height: CGFloat = Metrics.fieldHeight
    /// A field that grows by lines keeps its text off the well's top and bottom edges. A one-line field is centred by the height.
    var isMultiline = false
    /// On a page or a raised card a field is taller, rounder and the panel's colour; in a form it is a sunken well.
    var onPage = false
    @ViewBuilder var content: Content
    @FocusState private var focused: Bool

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: onPage ? 9 : 7, style: .continuous)
        content
            .textFieldStyle(.plain)
            .font(.ui(13))
            // What was typed is the value, in the strongest text colour, whatever row the field sits in.
            .foregroundStyle(Palette.label)
            .focused($focused)
            .padding(.horizontal, onPage ? 11 : 9)
            .padding(.vertical, isMultiline ? 6 : 0)
            .frame(minHeight: height)
            .focusRing(shape, fill: onPage ? Palette.panel : Palette.sunken, active: focused)
            .animation(.easeOut(duration: 0.15), value: focused)
    }
}

/// A choice of one value from a list, as OpenGrind's `Dropdown` (Dropdown.swift): the value and a
/// chevron on a raised button, the options in a list under it. `Picker(.menu)` can't take a
/// custom look (AppKit draws its button), and the first `MenuPicker`, a `Menu` around an inline
/// `Picker`, couldn't be styled or photographed open.
struct MenuPicker<Value: Hashable>: View {
    let title: String
    @Binding var selection: Value
    let options: [Value]
    let name: (Value) -> String

    var body: some View {
        Dropdown(
            title: title, items: options.map { DropdownItem(id: $0, title: name($0)) }, selection: selection,
            placeholder: name(selection), onChoose: { selection = $0 })
    }
}

/// "PocketTTS ⌄" on a raised, outlined button: the face of every dropdown, for a place that
/// shows one without its list.
struct DropdownLabel: View {
    let text: String
    var height: CGFloat = 28

    var body: some View {
        DropdownChrome(height: height) { Text(text) }
    }
}

/// A list row's background: raised and outlined when selected, a faint fill on hover.
struct RowBackground: View {
    var selected: Bool
    var hovering: Bool
    var radius: CGFloat = 9

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: radius, style: .continuous)
        if selected {
            shape.fill(Palette.raised).overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
        } else if hovering {
            shape.fill(Palette.fill2)
        }
    }
}
