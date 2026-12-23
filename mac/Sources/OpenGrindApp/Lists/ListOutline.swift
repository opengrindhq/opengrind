import OpenGrindDossier
import OpenGrindSession

/// A list's questions as a tree of sections, built from the placements in order.
enum ListOutline {
    struct Node: Identifiable {
        var id: String
        var name: String
        var depth: Int
        var children: [Node] = []
        var items: [ListPlacement] = []
        var allItems: [ListPlacement] { items + children.flatMap(\.allItems) }

        fileprivate func raised() -> Node {
            var node = self
            node.depth -= 1
            node.children = children.map { $0.raised() }
            return node
        }
    }

    /// `under`: the names already on screen above these questions, such as the tab's. A sole top-level section of one of them would only
    /// repeat it.
    static func tree(_ placements: [ListPlacement], under names: [String] = []) -> Node {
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
        if root.items.isEmpty, root.children.count == 1, names.contains(where: { $0.caseInsensitiveCompare(root.children[0].name) == .orderedSame }) {
            let sole = root.children[0]
            return Node(id: "", name: "", depth: 0, children: sole.children.map { $0.raised() }, items: sole.items)
        }
        return root
    }

    /// One line of a list on the page: a section's heading or a question. A flat run of these is what lets the page make only the lines in view.
    struct Line: Identifiable {
        enum Content {
            case section(Node)
            /// `section` is the heading it sits under. `isFirst`: the first of its section's, which has no rule over it.
            case question(ListPlacement, section: Node?, isFirst: Bool)
        }
        var content: Content

        var id: String {
            switch content {
            case .section(let node): Self.sectionID(node.id)
            case .question(let placement, _, _): Self.questionID(placement.item.id, groups: placement.groups)
            }
        }

        static func sectionID(_ id: String) -> String { "section:" + id }

        /// A question is known by its section too: a list may hold one question in two sections.
        static func questionID(_ id: String, groups: [String]) -> String { "question:" + groups.joined(separator: "/") + ":" + id }
    }

    /// What the page draws, top to bottom: the questions outside any section, then each top-level section with something to show and all
    /// its questions. A section inside a section has no heading: it is what its rows say they are about (`topic(of:under:)`).
    static func lines(_ root: Node, isVisible: (ListPlacement) -> Bool) -> [Line] {
        func questions(_ items: [ListPlacement], section: Node?) -> [Line] {
            let shown = items.filter(isVisible)
            return shown.indices.map { Line(content: .question(shown[$0], section: section, isFirst: $0 == 0)) }
        }
        return questions(root.items, section: nil) + root.children.flatMap { node in
            let rows = questions(node.allItems, section: node)
            return rows.isEmpty ? [] : [Line(content: .section(node))] + rows
        }
    }

    /// The section inside its section that a question sits in; nil when it is straight under the heading.
    static func topic(of placement: ListPlacement, under section: Node?) -> String? {
        guard let section, let last = placement.groups.last, "/" + placement.groups.joined(separator: "/") != section.id else { return nil }
        return last
    }

    /// The section the page is in: that of the first line in sight.
    static func section(inSight visible: Set<String>, of lines: [Line]) -> String? {
        var section: String?
        for line in lines {
            if case .section(let node) = line.content { section = node.id }
            if visible.contains(line.id) { return section }
        }
        return nil
    }

    /// Each question's place in `list`, from 1, when it has no section at all; nothing otherwise. Counted over the whole list, before any
    /// filter or tab, so a card opened from it counts the same whatever hides the rows above it.
    static func numbers(of list: [ListPlacement]) -> [String: Int] {
        guard !hasSections(list) else { return [:] }
        var out: [String: Int] = [:]
        for (index, placement) in list.enumerated() where out[placement.item.id] == nil { out[placement.item.id] = index + 1 }
        return out
    }

    /// Whether any of a list's questions sits in a section. Asked of the whole list, never of what a tab shows.
    static func hasSections(_ placements: [ListPlacement]) -> Bool { placements.contains { !$0.groups.isEmpty } }
}
