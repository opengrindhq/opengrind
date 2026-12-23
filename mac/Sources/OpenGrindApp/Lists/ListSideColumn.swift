import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Where an open list is scrolled to. Its own object, so scrolling redraws the map's rows and nothing else.
@MainActor @Observable
final class ListPlace {
    /// The section lit on the map.
    private(set) var section: String?
    /// The section clicked on the map. The last ones of a list can't reach the page's top, so what was asked for stays lit while it is in sight.
    @ObservationIgnored private var asked: (section: String, until: Date)?

    func go(to section: String, now: Date = Date()) {
        asked = (section, now.addingTimeInterval(0.6))
        light(section)
    }

    /// The person scrolled by hand.
    func scrolled() { asked = nil }

    func saw(_ visible: [String], of lines: [ListOutline.Line], now: Date = Date()) {
        let inSight = Set(visible)
        if let asked {
            if inSight.contains(ListOutline.Line.sectionID(asked.section)) || now < asked.until { return light(asked.section) }
            self.asked = nil
        }
        // At the very top the first section is the one to read, though its heading comes after the page's own.
        light(visible.contains(ListDetailView.pageTop) ? nil : ListOutline.section(inSight: inSight, of: lines))
    }

    private func light(_ id: String?) { if section != id { section = id } }
}

/// Beside an open list: how many are done, and a map of it, a square for each question under its section. It stays while the list scrolls.
struct ListSideColumn: View {
    @Bindable var app: AppModel
    let list: ListView
    /// The sections of the tab on screen, whatever the filters hide.
    let tree: ListOutline.Node
    /// Off where no question shows a difficulty: a tab of stories or cards.
    var showsLevels = true
    /// The sections with a row on the page: only those can be scrolled to.
    let reachable: Set<String>
    let place: ListPlace
    let width: CGFloat
    let scroll: (String) -> Void

    var body: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                ListDoneCount(app: app, list: list).padding(.bottom, 12)
                if tree.children.isEmpty { squares } else { map }
                SquareKey(showsLevels: showsLevels).padding(.top, 18)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            .padding(.top, 26)
            .padding(.bottom, 26)
            // The map's rows reach past the column on both sides, and the scroll view would cut them.
            .padding(.horizontal, Self.reach)
        }
        .scrollBounceBehavior(.basedOnSize)
        .frame(width: width + 2 * Self.reach)
        .accessibilityElement(children: .contain)
        .accessibilityLabel("The list's sections")
    }

    static let reach: CGFloat = 10

    private var squares: some View {
        let marks = tree.allItems.map { app.squareMark($0.item.id) }
        return ListSquares(marks: marks, grid: SquareGrid(size: 15, gap: 5, maxLines: 20))
            .frame(maxWidth: marks.count > 60 ? 300 : 200)
    }

    private var map: some View {
        VStack(spacing: 0) {
            ForEach(tree.children) { node in
                MapRow(name: node.name, marks: node.allItems.map { app.squareMark($0.item.id) }, id: node.id, isFirst: node.id == tree.children.first?.id,
                       nameWidth: width < 300 ? 122 : 164, place: place) { scroll(node.id) }
                    .disabled(!reachable.contains(node.id))
            }
        }
        .padding(.horizontal, -Self.reach)
    }

    private struct MapRow: View {
        let name: String
        let marks: [SquareMark]
        let id: String
        let isFirst: Bool
        let nameWidth: CGFloat
        let place: ListPlace
        let action: () -> Void
        @State private var hovering = false
        @Environment(\.isEnabled) private var isEnabled

        var body: some View {
            let isLit = isEnabled && place.section.map { $0 == id } ?? isFirst
            Button(action: action) {
                HStack(spacing: 12) {
                    Text(name).font(.ui(13, .medium)).foregroundStyle(isLit ? Palette.label : Palette.label2).lineLimit(1).help(name)
                        .frame(width: nameWidth, alignment: .leading)
                    ListSquares(marks: marks)
                }
                .padding(.horizontal, ListSideColumn.reach)
                .padding(.vertical, 5)
                .frame(minHeight: 28)
                .background(isLit || (hovering && isEnabled) ? Palette.raised : .clear, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .opacity(isEnabled ? 1 : 0.5)
            .onHover { hovering = $0 }
            .accessibilityLabel("\(name), \(marks.count(where: \.isDone).formatted()) of \(marks.count.formatted()) done")
            .accessibilityAddTraits(isLit ? .isSelected : [])
        }
    }
}

/// "13 of 75 done", large beside the list or on one line under its name. A list with Stretch questions also counts Core apart.
struct ListDoneCount: View {
    @Bindable var app: AppModel
    let list: ListView
    var isLine = false

    var body: some View {
        let tally = app.tally(of: list)
        let core = app.catalogProgress(of: list, tier: .core), stretch = app.catalogProgress(of: list, tier: .stretch)
        let tiers = stretch.total > 0 ? "Core \(core.solved)/\(core.total) · Stretch \(stretch.solved)/\(stretch.total)" : nil
        Group {
            if isLine {
                HStack(alignment: .firstTextBaseline, spacing: 12) {
                    count(tally, size: 14, weight: .semibold)
                    if let tiers { Text(tiers).font(.mono(11)).foregroundStyle(Palette.label3).lineLimit(1) }
                }
            } else {
                VStack(alignment: .leading, spacing: 4) {
                    count(tally, size: 30, weight: .bold).frame(height: 34)
                    if let tiers { Text(tiers).font(.mono(11)).foregroundStyle(Palette.label3).lineLimit(1) }
                }
            }
        }
        .accessibilityElement(children: .combine)
    }

    private func count(_ tally: WorkTally, size: CGFloat, weight: Font.Weight) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: isLine ? 4 : 7) {
            Text(tally.done.formatted()).display(size, weight).foregroundStyle(Palette.label)
            Text("of \(tally.total.formatted()) done").font(.ui(14)).foregroundStyle(Palette.label2)
        }
        .monospacedDigit()
        .lineLimit(1)
    }
}

/// What the squares' colours mean.
struct SquareKey: View {
    var showsLevels = true
    @Environment(\.colorScheme) private var scheme

    var body: some View {
        HStack(spacing: 15) {
            ForEach(showsLevels ? SquareMark.Strength.allCases : [], id: \.self) { strength in
                part(["Easy", "Medium", "Hard"][strength.rawValue], Palette.accentStroke.opacity(SquareInk.opacity(strength, isDark: scheme == .dark)))
            }
            part("Done", Palette.positive)
        }
        .font(.ui(12))
        .foregroundStyle(Palette.label3)
        .fixedSize()
        .accessibilityHidden(true)
    }

    private func part(_ name: String, _ color: Color) -> some View {
        HStack(spacing: 6) {
            RoundedRectangle(cornerRadius: SquareInk.radius(9), style: .continuous).fill(color).frame(width: 9, height: 9)
            Text(name)
        }
    }
}
