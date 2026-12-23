import SwiftUI

// A small card over the page, under the control that opened it: Home's Change, a list's goal box and its ⋯ menu, More's rounds.
// Drawn in the window and not as a popover, whose glass and arrow aren't this design's and which the app's own pictures can't draw
// (docs/mac/ui.md § Dropdowns). The control says it with `cardPopover`; the library's panel draws it, so no page's scroll view cuts it.

extension View {
    /// A card under this view while `isPresented`. A click outside it or Escape closes it. `edge` is the side the two share, and with
    /// `matchesWidth` the card is as wide as the view, for the names a field finds. `shift` moves it sideways, so a menu's words stand under a
    /// control that has no edge of its own.
    func cardPopover<Card: View>(isPresented: Binding<Bool>, edge: HorizontalEdge = .leading, gap: CGFloat = 8, shift: CGFloat = 0, matchesWidth: Bool = false,
                                 @ViewBuilder card: @escaping () -> Card) -> some View {
        transformAnchorPreference(key: CardPopoverKey.self, value: .bounds) { cards, bounds in
            guard isPresented.wrappedValue else { return }
            cards.append(.init(anchor: bounds, edge: edge, gap: gap, shift: shift, matchesWidth: matchesWidth, close: { isPresented.wrappedValue = false }, card: AnyView(card())))
        }
    }

    /// Where the cards of everything inside are drawn.
    func cardPopoverHost() -> some View {
        overlayPreferenceValue(CardPopoverKey.self) { cards in
            ZStack {
                if let card = cards.last {
                    CardPopoverLayer(item: card).transition(.opacity)
                }
            }
            .animation(.easeOut(duration: 0.12), value: cards.isEmpty)
        }
    }
}

struct CardPopoverKey: PreferenceKey {
    struct Item {
        var anchor: Anchor<CGRect>
        var edge: HorizontalEdge
        var gap: CGFloat
        var shift: CGFloat
        var matchesWidth: Bool
        var close: () -> Void
        var card: AnyView
    }

    static var defaultValue: [Item] { [] }
    static func reduce(value: inout [Item], nextValue: () -> [Item]) { value += nextValue() }
}

private struct CardPopoverLayer: View {
    let item: CardPopoverKey.Item

    var body: some View {
        GeometryReader { proxy in
            let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
            let control = proxy[item.anchor].offsetBy(dx: item.shift, dy: 0)
            ZStack(alignment: .topLeading) {
                Color.clear
                    .contentShape(Rectangle())
                    .onTapGesture(perform: item.close)
                    .accessibilityHidden(true)
                CardPopoverPlace(control: control, edge: item.edge, gap: item.gap) {
                    item.card
                        .frame(width: item.matchesWidth ? control.width : nil)
                        .background(shape.fill(Palette.menu).shadow(color: Palette.dropShadow, radius: 22, y: 14))
                        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
                        .contentShape(shape)
                        .accessibilityElement(children: .contain)
                        .accessibilityAddTraits(.isModal)
                }
            }
        }
        .background {
            Button("Close", action: item.close)
                .keyboardShortcut(.cancelAction)
                .opacity(0)
                .allowsHitTesting(false)
                .accessibilityHidden(true)
        }
    }
}

/// Puts the card under its control, over it when there is no room below, and always whole inside the panel.
struct CardPopoverPlace: Layout {
    let control: CGRect
    let edge: HorizontalEdge
    let gap: CGFloat
    static let margin: CGFloat = 10

    static func origin(card: CGSize, control: CGRect, edge: HorizontalEdge, gap: CGFloat, in room: CGSize) -> CGPoint {
        let x = edge == .leading ? control.minX : control.maxX - card.width
        let below = control.maxY + gap, above = control.minY - gap - card.height
        let y = below + card.height > room.height - margin && above >= margin ? above : below
        return CGPoint(x: min(max(margin, x), max(margin, room.width - margin - card.width)),
                       y: min(max(margin, y), max(margin, room.height - margin - card.height)))
    }

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        proposal.replacingUnspecifiedDimensions()
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        for card in subviews {
            let size = card.sizeThatFits(.unspecified)
            let origin = Self.origin(card: size, control: control, edge: edge, gap: gap, in: bounds.size)
            card.place(at: CGPoint(x: bounds.minX + origin.x, y: bounds.minY + origin.y), anchor: .topLeading, proposal: ProposedViewSize(size))
        }
    }
}

/// A menu in a card: `CardMenuItem`s, with `CardMenuRule` between groups. Choosing one closes the card first.
struct CardMenu<Items: View>: View {
    var width: CGFloat = 208
    @ViewBuilder var items: Items

    var body: some View {
        VStack(spacing: 0) { items }
            .padding(.vertical, 7)
            .padding(.horizontal, 6)
            .frame(width: width)
    }
}

struct CardMenuItem: View {
    let title: String
    var isDestructive = false
    var isChosen = false
    let action: () -> Void
    @State private var hovering = false
    @Environment(\.isEnabled) private var isEnabled

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button(action: action) {
            HStack(spacing: 8) {
                Text(title).font(.ui(13.5, .medium))
                    .foregroundStyle(isDestructive ? Palette.negative : Palette.label)
                    .lineLimit(1)
                Spacer(minLength: 0)
                if isChosen { Image(systemName: "checkmark").font(.ui(11, .bold)).foregroundStyle(Palette.accentText) }
            }
            .padding(.horizontal, 11)
            .frame(height: 34)
            .background(hovering && isEnabled ? Palette.fill : .clear, in: shape)
            .contentShape(shape)
            .opacity(isEnabled ? 1 : 0.45)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityAddTraits(isChosen ? .isSelected : [])
    }
}

struct CardMenuRule: View {
    var body: some View { Hairline().padding(.vertical, 6).padding(.horizontal, 4) }
}

/// A line with a box to tick, in a card or a sheet: the whole line is the button.
struct CheckLine<Trailing: View>: View {
    let title: String
    let isOn: Bool
    /// The words while it isn't ticked.
    var offInk = Palette.label
    let toggle: () -> Void
    @ViewBuilder var trailing: Trailing
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button(action: toggle) {
            HStack(spacing: 10) {
                CheckBox(isOn: isOn)
                Text(title).font(.ui(13.5, .medium)).foregroundStyle(isOn ? Palette.label : offInk).lineLimit(1)
                Spacer(minLength: 0)
                trailing
            }
            .padding(.horizontal, 8)
            .frame(height: 34)
            .background(hovering ? Palette.fill : .clear, in: shape)
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityLabel(title)
        .accessibilityAddTraits(isOn ? [.isToggle, .isSelected] : .isToggle)
    }
}

extension CheckLine where Trailing == EmptyView {
    init(title: String, isOn: Bool, offInk: Color = Palette.label, toggle: @escaping () -> Void) {
        self.init(title: title, isOn: isOn, offInk: offInk, toggle: toggle) { EmptyView() }
    }
}

struct CheckBox: View {
    let isOn: Bool

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 5, style: .continuous)
        ZStack {
            if isOn {
                shape.fill(Palette.accent)
                Image(systemName: "checkmark").font(.ui(9.5, .heavy)).foregroundStyle(Palette.onAccent)
            } else {
                shape.strokeBorder(Palette.glyph3, lineWidth: 1.6)
            }
        }
        .frame(width: 17, height: 17)
    }
}
