import Foundation
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A list's questions as a tree of sections, built from the placements in order.
enum ListOutline {
    struct Node: Identifiable {
        var id: String
        var name: String
        var depth: Int
        var children: [Node] = []
        var items: [ListPlacement] = []
        /// On the root: a section that isn't drawn, because its name is already on screen. What was in it keeps its ids, so its folds carry over.
        var skipped: String?
        var allItems: [ListPlacement] { items + children.flatMap(\.allItems) }

        fileprivate func raised() -> Node {
            var node = self
            node.depth -= 1
            node.children = children.map { $0.raised() }
            return node
        }
    }

    /// `under`: the name already on screen above these questions. A sole top-level section of that name would only repeat it.
    static func tree(_ placements: [ListPlacement], under name: String? = nil) -> Node {
        var root = Node(id: "", name: "", depth: 0)
        func insert(_ placement: ListPlacement, into node: inout Node, at level: Int) {
            guard level < placement.groups.count else { node.items.append(placement); return }
            let name = placement.groups[level]
            let childID = node.id + "/" + name
            if let index = node.children.firstIndex(where: { $0.id == childID }) {
                insert(placement, into: &node.children[index], at: level + 1)
            } else {
                var child = Node(id: childID, name: name, depth: level + 1)
                insert(placement, into: &child, at: level + 1)
                node.children.append(child)
            }
        }
        for placement in placements { insert(placement, into: &root, at: 0) }
        if let name, root.items.isEmpty, root.children.count == 1, root.children[0].name.caseInsensitiveCompare(name) == .orderedSame {
            let sole = root.children[0]
            return Node(id: "", name: "", depth: 0, children: sole.children.map { $0.raised() }, items: sole.items, skipped: sole.id)
        }
        return root
    }

    /// One line of a list on the page: a section's row or a question. A flat run of these is what lets the page make only the lines in view.
    struct Line: Identifiable {
        enum Content {
            case section(Node, open: Bool)
            case question(ListPlacement, section: Node?, endsRun: Bool)
        }
        var content: Content

        var id: String {
            switch content {
            case .section(let node, _): "section:" + node.id
            case .question(let placement, _, _): Self.questionID(placement.item.id, groups: placement.groups)
            }
        }

        /// A question is known by its section too: a list may hold one question in two sections.
        static func questionID(_ id: String, groups: [String]) -> String { "question:" + groups.joined(separator: "/") + ":" + id }
    }

    /// What is drawn on one line of the page: a section, or as many of one section's questions as the page has columns for.
    struct Row: Identifiable {
        var lines: [Line]
        var id: String { lines[0].id }
        /// The last line of a section's questions, which leaves a little room under it.
        var endsRun: Bool {
            if case .question(_, _, let ends)? = lines.last?.content { ends } else { false }
        }

        func holds(_ line: String) -> Bool { lines.contains { $0.id == line } }
    }

    /// The lines laid out `columns` to a row. Questions share a row only with others of their own section, and those outside any section with each other.
    static func rows(_ lines: [Line], columns: Int) -> [Row] {
        /// A question's section, "" outside any; nil for a section's own line, which shares with nothing. Not a nested optional: `node?.id` would
        /// flatten to nil there, and the questions outside any section would each take a row of their own.
        func section(of line: Line) -> String? {
            if case .question(_, let node, _) = line.content { node.map(\.id) ?? "" } else { nil }
        }
        var rows: [Row] = []
        for line in lines {
            if let last = rows.last, last.lines.count < columns, let own = section(of: line), let theirs = section(of: last.lines[0]), own == theirs {
                rows[rows.count - 1].lines.append(line)
            } else {
                rows.append(Row(lines: [line]))
            }
        }
        return rows
    }

    /// What the page draws, top to bottom: the questions outside any section, then each section with something to show, and inside an open one its
    /// questions and then its own sections.
    static func lines(_ root: Node, isVisible: (ListPlacement) -> Bool, isOpen: (Node) -> Bool) -> [Line] {
        func questions(of node: Node, section: Node?) -> [Line] {
            let shown = node.items.filter(isVisible)
            return shown.indices.map { .init(content: .question(shown[$0], section: section, endsRun: $0 == shown.count - 1)) }
        }
        func section(_ node: Node) -> [Line] {
            guard node.allItems.contains(where: isVisible) else { return [] }
            let open = isOpen(node)
            let head = Line(content: .section(node, open: open))
            return open ? [head] + questions(of: node, section: node) + node.children.flatMap(section) : [head]
        }
        return questions(of: root, section: nil) + root.children.flatMap(section)
    }

    /// Each question's place in `list`, from 1, when it has no section at all; nothing otherwise. Counted over the whole
    /// list, before any filter or Goal page tile, so a number stays with its question whatever hides the rows above it: a card is 5 on
    /// All and on its kind's tile. A tile that hides the one heading it has is still a section of a list with sections, unnumbered on
    /// All, and a list made from a company or combined across categories is a heading for each kind.
    static func numbers(of list: [ListPlacement]) -> [String: Int] {
        guard !hasSections(list) else { return [:] }
        var out: [String: Int] = [:]
        for (index, placement) in list.enumerated() where out[placement.item.id] == nil { out[placement.item.id] = index + 1 }
        return out
    }

    /// Whether any of a list's questions sits in a section. Asked of the whole list, never of what a tile shows.
    static func hasSections(_ placements: [ListPlacement]) -> Bool { placements.contains { !$0.groups.isEmpty } }

    /// A list with questions and no section has nothing to fold: folds kept from when it had sections are forgotten. An empty
    /// list, such as one whose catalog isn't read yet, says nothing about its sections, so its folds stay.
    static func forgetsFolds(_ folding: ListFolding, placements: [ListPlacement]) -> Bool {
        !placements.isEmpty && !hasSections(placements) && folding != ListFolding(remembered: ListFolds(), all: nil)
    }

    /// The ids of the sections a question sits inside.
    static func path(of groups: [String]) -> Set<String> {
        var out = Set<String>()
        var id = ""
        for name in groups {
            id += "/" + name
            out.insert(id)
        }
        return out
    }
}

/// Which sections the person folded or opened. Only a difference from the section's default is stored, so a section nobody has
/// touched keeps following the rule.
struct ListFolds: Codable, Equatable {
    var opened: Set<String> = []
    var closed: Set<String> = []

    func isOpen(_ id: String, default fallback: Bool) -> Bool {
        if closed.contains(id) { return false }
        if opened.contains(id) { return true }
        return fallback
    }

    mutating func set(_ id: String, open: Bool, default fallback: Bool) {
        opened.remove(id)
        closed.remove(id)
        guard open != fallback else { return }
        if open { opened.insert(id) } else { closed.insert(id) }
    }

}

/// How a list is folded on screen. A click is remembered, as a difference from the rule. Collapse all and Expand all are not: they
/// last until you leave the list, and they forget the clicks, so it opens around the next question again next time.
struct ListFolding: Equatable {
    var remembered: ListFolds
    /// Whether Expand all (true) or Collapse all (false) was pressed. Until then each section follows the rule.
    var all: Bool?

    /// `holdsCard`: the card in the panel is in this section. Its row must be on screen, whatever was folded.
    func isOpen(_ id: String, rule: Bool, holdsCard: Bool = false) -> Bool { holdsCard || remembered.isOpen(id, default: all ?? rule) }

    mutating func set(_ id: String, open: Bool, rule: Bool) { remembered.set(id, open: open, default: all ?? rule) }

    mutating func foldAll(open: Bool) {
        remembered = ListFolds()
        all = open
    }

    func allOpen(_ ids: some Sequence<String>, rule: (String) -> Bool, holdsCard: (String) -> Bool = { _ in false }) -> Bool {
        ids.allSatisfy { isOpen($0, rule: rule($0), holdsCard: holdsCard($0)) }
    }
}

/// Where folds are kept: a preference of this Mac, remembered across launches.
struct ListFoldMemory {
    let key: String
    var defaults: UserDefaults = .standard

    static func list(_ id: String, defaults: UserDefaults = .standard) -> ListFoldMemory { .init(key: "lists.folds." + id, defaults: defaults) }
    static func gallery(defaults: UserDefaults = .standard) -> ListFoldMemory { .init(key: "lists.galleryFolds", defaults: defaults) }

    func load() -> ListFolds {
        defaults.data(forKey: key).flatMap { try? JSONDecoder().decode(ListFolds.self, from: $0) } ?? ListFolds()
    }

    func save(_ folds: ListFolds) {
        if folds == ListFolds() { forget() } else if let data = try? JSONEncoder().encode(folds) { defaults.set(data, forKey: key) }
    }

    func forget() { defaults.removeObject(forKey: key) }
}

/// A section's row: a chevron, its name and how much of it is done.
struct ListSectionRow: View {
    let name: String
    let solved: Int
    let total: Int
    let open: Bool
    let top: Bool
    let toggle: () -> Void
    @State private var hovering = false

    var body: some View {
        let done = total > 0 && solved == total
        Button { RowClick.onFirst(toggle) } label: {
            HStack(spacing: 8) {
                Image(systemName: "chevron.right")
                    .font(.ui(10, .bold))
                    .foregroundStyle(Palette.label3)
                    .rotationEffect(.degrees(open ? 90 : 0))
                    .frame(width: 12)
                Text(name)
                    .font(.ui(top ? 13.5 : 13, top ? .bold : .medium))
                    .foregroundStyle(done ? Palette.label3 : Palette.label)
                    .lineLimit(1)
                Spacer(minLength: 8)
                Text("\(solved.formatted()) of \(total.formatted())")
                    .font(.mono(11)).foregroundStyle(done ? Palette.positive : Palette.label3).fixedSize()
                FillBar(value: total == 0 ? 0 : Double(solved) / Double(total), height: 3).frame(width: 90)
            }
            .padding(.horizontal, 9)
            .frame(height: top ? 38 : 34)
            .background(hovering ? Palette.raised2 : top ? Palette.raised : .clear, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityLabel("\(open ? "Collapse" : "Expand") \(name)")
    }
}
