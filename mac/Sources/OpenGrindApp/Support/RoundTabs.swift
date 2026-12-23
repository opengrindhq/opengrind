import OpenGrindSession
import SwiftUI

/// One tab of a row of rounds: Home's, or an open list's with "3 of 28" beside the name.
struct RoundTab: Identifiable, Hashable {
    var id: String
    var title: String
    var detail: String?
}

/// Tabs over a rule, each for a kind of round. Those that don't fit are under More, which takes the name of the one picked there
/// (`HomeFile.tabsThatFit`). `tools` stand at the end of the same row.
struct RoundTabs<Tools: View>: View {
    let tabs: [RoundTab]
    let selected: String
    let choose: (String) -> Void
    @ViewBuilder var tools: Tools
    @State private var room: CGFloat = 0
    @State private var showsMore = false
    @Namespace private var namespace

    static var height: CGFloat { 44 }

    var body: some View {
        let gap: CGFloat = tabs.count > 5 ? 22 : 26
        let count = room > 0 ? HomeFile.tabsThatFit(tabs.map { Self.width($0) }, gap: gap, more: moreWidth, in: room) : tabs.count
        let (shown, rest) = (tabs.prefix(count), tabs.dropFirst(count))
        HStack(spacing: 16) {
            HStack(spacing: gap) {
                ForEach(shown) { tab in
                    RoundTabButton(tab: tab, selected: tab.id == selected, namespace: namespace) { choose(tab.id) }
                }
                if !rest.isEmpty {
                    let picked = rest.first { $0.id == selected }
                    RoundTabButton(tab: picked ?? RoundTab(id: "more", title: "More"), selected: picked != nil, opensMenu: true, namespace: namespace) { showsMore.toggle() }
                        .cardPopover(isPresented: $showsMore, gap: -2, shift: -15) {
                            CardMenu {
                                ForEach(rest) { tab in
                                    CardMenuItem(title: tab.title, isChosen: tab.id == selected) { showsMore = false; choose(tab.id) }
                                }
                            }
                        }
                        .accessibilityLabel(picked.map { "\($0.title), more rounds" } ?? "More rounds")
                }
            }
            .fixedSize(horizontal: true, vertical: false)
            .frame(minWidth: 0, maxWidth: .infinity, alignment: .leading)
            .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { room = $0 }
            tools
        }
        .frame(height: Self.height)
        .background(alignment: .bottom) { Hairline() }
        .accessibilityElement(children: .contain)
        .onChange(of: HomeTourRequest.shared.box, initial: true) { _, box in showsMore = box == .more }
    }

    /// The widest More can get: the longest name that can stand in its place, with the chevron.
    private var moreWidth: CGFloat { (tabs.map { Self.width($0) }.max() ?? 0) + RoundTabButton.chevron }

    static func width(_ tab: RoundTab) -> CGFloat {
        DropdownMetrics.textWidth(tab.title, size: 14, weight: .semibold) + (tab.detail.map { 7 + DropdownMetrics.textWidth($0, size: 12.5, weight: .medium) } ?? 0)
    }
}

extension RoundTabs where Tools == EmptyView {
    init(tabs: [RoundTab], selected: String, choose: @escaping (String) -> Void) {
        self.init(tabs: tabs, selected: selected, choose: choose) { EmptyView() }
    }
}

private struct RoundTabButton: View {
    static let chevron: CGFloat = 16
    let tab: RoundTab
    let selected: Bool
    var opensMenu = false
    let namespace: Namespace.ID
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            HStack(spacing: 7) {
                // As wide as its bold self, so choosing a tab moves no other.
                ZStack {
                    Text(tab.title).font(.ui(14, .semibold)).hidden()
                    Text(tab.title).font(.ui(14, selected ? .semibold : .medium))
                        .foregroundStyle(selected ? Palette.label : hovering ? Palette.label2 : Palette.label3)
                }
                if let detail = tab.detail {
                    Text(detail).font(.ui(12.5, .medium)).monospacedDigit().foregroundStyle(Palette.label3)
                }
                if opensMenu {
                    Image(systemName: "chevron.down").font(.ui(9, .bold)).foregroundStyle(selected ? Palette.label : Palette.label3).frame(width: Self.chevron - 7)
                }
            }
            .lineLimit(1)
            .frame(maxHeight: .infinity)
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
        .animation(.spring(duration: 0.28, bounce: 0.1), value: selected)
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}
