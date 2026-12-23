import Foundation
import OpenGrindDossier

/// Something a list of your own can be made from: another list of any kind, or a whole track, such as Build.
public enum ListSource: Hashable, Sendable {
    case list(String)
    case track(String)
}

/// Copies questions into a list of your own. A copy is taken at that moment and never follows its source.
/// A list holds two levels of sections at most (`my_list_item`), and a section's name is what joins its rows, so names in one
/// level never repeat: a new section with a name already there is the same section.
public enum ListMaking {
    /// A source as read now: its name, the questions outside any section and its sections.
    public struct Source: Hashable, Sendable {
        public var name: String
        public var items: [CatalogLists.Item]
        public var groups: [CatalogLists.Group]

        public init(name: String, items: [CatalogLists.Item] = [], groups: [CatalogLists.Group] = []) {
            self.name = name; self.items = items; self.groups = groups
        }

        /// Every question in the source, in order, a repeated one repeated.
        public var questionIDs: [String] { placed.map(\.item.id) }

        /// Every question in order, with the names of the sections it sits under.
        public var placed: [(item: CatalogLists.Item, trail: [String])] {
            func walk(_ group: CatalogLists.Group, _ trail: [String]) -> [(item: CatalogLists.Item, trail: [String])] {
                let here = trail + [group.name]
                return (group.items ?? []).map { ($0, here) } + (group.groups ?? []).flatMap { walk($0, here) }
            }
            return items.map { ($0, []) } + groups.flatMap { walk($0, []) }
        }

        /// From questions in order, each with the sections it sits under. A third level folds into the second.
        public init(name: String, placed: [(item: CatalogLists.Item, trail: [String])]) {
            var items: [CatalogLists.Item] = []
            var groups: [CatalogLists.Group] = []
            for (item, trail) in placed {
                guard !trail.isEmpty else { items.append(item); continue }
                ListMaking.place(item, at: trail, in: &groups)
            }
            self.init(name: name, items: items, groups: groups)
        }
    }

    /// Where a question lands, decided once for a whole adding. With no way to tell categories apart a question keeps its sections.
    private struct Placing {
        let categoryOf: ((String) -> String?)?
        /// True when a list that starts empty gets more than one category.
        let freshSpansCategories: Bool
        let listIsEmpty: Bool
        /// The one category the list holds; nil when it holds several, or none it can name.
        let onlyCategory: String?

        init(_ sources: [Source], list: CatalogLists.List, categoryOf: ((String) -> String?)?) {
            self.categoryOf = categoryOf
            let had = list.allItems.map(\.id)
            listIsEmpty = had.isEmpty
            let inList = Set(had.compactMap { categoryOf?($0) })
            onlyCategory = inList.count == 1 ? inList.first : nil
            var seen = Set(had)
            let fresh = sources.flatMap(\.questionIDs).filter { seen.insert($0).inserted }
            freshSpansCategories = Set(fresh.compactMap { categoryOf?($0) }).count > 1
        }

        /// The category heading a question goes under, nil when it goes in with the sections it has.
        func heading(of id: String) -> String? {
            guard let category = categoryOf?(id) else { return nil }
            let wraps = listIsEmpty ? freshSpansCategories : category != onlyCategory
            return wraps ? category : nil
        }

        /// The source's sections under a heading: a heading already there isn't repeated, so a combined list can be combined again.
        func below(_ heading: String, _ trail: [String]) -> ArraySlice<String> {
            trail.first == heading ? trail.dropFirst() : trail[...]
        }

        func path(of id: String, trail: [String]) -> [String] {
            guard let heading = heading(of: id) else { return Array(trail.prefix(2)) }
            return [heading] + below(heading, trail).prefix(1)
        }

        /// Whether putting this question under a heading loses one of its sections.
        func losesSubTopic(_ id: String, trail: [String]) -> Bool {
            guard let heading = heading(of: id) else { return false }
            return below(heading, trail).count > 1
        }
    }

    /// An adding worked out before anything is placed: the sources in order, the list they go into and where each question lands.
    /// With no way to tell categories apart nothing is moved or named: a question keeps its sections, as for a duplicate.
    private struct Plan {
        let sources: [Source]
        let list: CatalogLists.List
        let placing: Placing
        /// The lists whose run becomes a section of their name, for the note.
        let named: [String]

        init(_ sources: [Source], into list: CatalogLists.List, categoryOf: ((String) -> String?)?) {
            let (sources, list) = categoryOf == nil ? (sources, list) : Self.regrouped(sources, into: list, categoryOf: categoryOf) ?? (sources, list)
            let placing = Placing(sources, list: list, categoryOf: categoryOf)
            self.list = list
            self.placing = placing
            guard categoryOf != nil, Self.makesSections(sources, into: list, placing) else { self.sources = sources; named = []; return }
            // Questions left outside any section would sit above the sections with no heading and no number, neither a run nor a
            // section. A list with no sections of its own becomes one section, named after it, or joins the section
            // named for its category where the list has one. A source with sections and questions outside them keeps its own look.
            let sections = Set((list.groups ?? []).map(\.name))
            var seen = Set(list.allItems.map(\.id))
            var named: [String] = []
            self.sources = sources.map { source in
                guard source.groups.isEmpty else { source.questionIDs.forEach { seen.insert($0) }; return source }
                var namesItself = false
                let placed = source.items.map { item -> (item: CatalogLists.Item, trail: [String]) in
                    let fresh = seen.insert(item.id).inserted
                    guard placing.heading(of: item.id) == nil else { return (item, []) }
                    if let category = placing.categoryOf?(item.id), sections.contains(category) { return (item, [category]) }
                    if fresh { namesItself = true }
                    return (item, [source.name])
                }
                if namesItself { named.append(source.name) }
                return Source(name: source.name, placed: placed)
            }
            self.named = named
        }

        /// Whether the list will have any section once the sources are in.
        private static func makesSections(_ sources: [Source], into list: CatalogLists.List, _ placing: Placing) -> Bool {
            guard (list.groups ?? []).isEmpty else { return true }
            var seen = Set(list.allItems.map(\.id))
            return sources.flatMap(\.placed).contains { seen.insert($0.item.id).inserted && !placing.path(of: $0.item.id, trail: $0.trail).isEmpty }
        }

        /// A list with no sections that is getting sections is made again as if combined from nothing, its own run first: under its
        /// category's heading when categories split it, or as a section named after it beside another list's sections. Left where they
        /// were its questions would sit with no heading above the new ones, which no longer reads as the run it was.
        /// Nil when nothing new comes, or nothing new brings a section.
        private static func regrouped(_ sources: [Source], into list: CatalogLists.List, categoryOf: ((String) -> String?)?) -> ([Source], CatalogLists.List)? {
            let own = list.items ?? []
            guard (list.groups ?? []).isEmpty, !own.isEmpty else { return nil }
            let had = Set(own.map(\.id))
            guard sources.flatMap(\.questionIDs).contains(where: { !had.contains($0) }) else { return nil }
            var emptied = list
            emptied.items = nil
            let again = [Source(name: list.name, items: own)] + sources
            return makesSections(again, into: emptied, Placing(again, list: emptied, categoryOf: categoryOf)) ? (again, emptied) : nil
        }
    }

    /// `list` with the sources added in order. A question already in it, or in an earlier source, is not added again. What is
    /// added keeps no core or stretch mark: `my_list_item` has no place for one.
    ///
    /// `categoryOf` names a question's category when sources are being combined. A list that starts empty and gets more than one
    /// category is grouped by category, then by each source's own top-level sections. One category needs no extra level. Added to
    /// a list that has questions, a question of the list's only category joins its sections and any other goes under its
    /// category's heading, so nothing already there moves. A list with no sections is the one exception (`Plan.regrouped`). No
    /// question is left outside every section of a list that has some (`Plan`). Without `categoryOf`, as for a duplicate, a
    /// question keeps its sections.
    public static func adding(_ sources: [Source], to list: CatalogLists.List, categoryOf: ((String) -> String?)? = nil) -> CatalogLists.List {
        let plan = Plan(sources, into: list, categoryOf: categoryOf)
        var out = plan.list
        var seen = Set(plan.list.allItems.map(\.id))
        var top: [CatalogLists.Item] = []
        var groups = out.groups ?? []
        for (item, trail) in plan.sources.flatMap(\.placed) where seen.insert(item.id).inserted {
            let plain = CatalogLists.Item(id: item.id)
            if let heading = plan.placing.heading(of: item.id), !groups.contains(where: { $0.name == heading }) {
                groups.insert(.init(name: heading), at: placeOfHeading(heading, among: groups))
            }
            let path = plan.placing.path(of: item.id, trail: trail)
            if path.isEmpty { top.append(plain) } else { place(plain, at: path, in: &groups) }
        }
        if !top.isEmpty { out.items = (out.items ?? []) + top }
        out.groups = groups.isEmpty ? nil : groups
        return out
    }

    /// The section one question goes into on a list whose sections are all something else.
    private static let ownSection = "Added"

    /// `list` with one question put in on its own, from its menu, its page or the list's finder. It goes where a list's question of its
    /// category would: into the run of a list with no sections, under its category's heading, or into a section of its own ("Added") beside
    /// topics. And it goes first there, so it is at the top of the page for whoever just added it: at the end of a long list it looked lost.
    public static func adding(question id: String, to list: CatalogLists.List, categoryOf: ((String) -> String?)?) -> CatalogLists.List {
        guard !list.allItems.contains(where: { $0.id == id }) else { return list }
        var out = adding([Source(name: ownSection, items: [.init(id: id)])], to: list, categoryOf: categoryOf)
        if let at = out.items?.firstIndex(where: { $0.id == id }), let item = out.items?.remove(at: at) {
            out.items?.insert(item, at: 0)
            return out
        }
        guard var groups = out.groups, let at = groups.firstIndex(where: { $0.items?.contains { $0.id == id } == true }) else { return out }
        var group = groups.remove(at: at)
        let item = CatalogLists.Item(id: id)
        group.items?.removeAll { $0.id == id }
        if var topics = group.groups, !topics.isEmpty {
            // Beside topics a question with none would stand last, under "Other questions".
            var own = topics.firstIndex { $0.name == ownSection }.map { topics.remove(at: $0) } ?? .init(name: ownSection)
            own.items = [item] + (own.items ?? [])
            group.groups = [own] + topics
            if group.items?.isEmpty == true { group.items = nil }
        } else {
            group.items = [item] + (group.items ?? [])
        }
        // A section made for it, or for others like it, goes before the first that holds its category. No other section moves.
        let isOwn = group.name == ownSection || group.allItems.count == 1
        let category = categoryOf?(id)
        let first = category == nil ? nil : groups.prefix(at).firstIndex { $0.allItems.contains { categoryOf?($0.id) == category } }
        groups.insert(group, at: isOwn ? first ?? at : at)
        out.groups = groups
        return out
    }

    /// A new category heading goes before the first heading that comes after it in the categories' order, whatever order the lists were picked in.
    /// A section that isn't a category has no place in that order, and nothing already in the list moves.
    private static func placeOfHeading(_ name: String, among groups: [CatalogLists.Group]) -> Int {
        func rank(_ name: String) -> Int? { WorkKind.allCases.firstIndex { $0.title == name } }
        guard let own = rank(name) else { return groups.count }
        return groups.firstIndex { rank($0.name).map { $0 > own } ?? false } ?? groups.count
    }

    /// Puts a question at a path of one or two section names, joining sections of those names.
    fileprivate static func place(_ item: CatalogLists.Item, at path: [String], in groups: inout [CatalogLists.Group]) {
        let inner = path.count > 1 ? [CatalogLists.Group(name: path[1], items: [item])] : nil
        merge(CatalogLists.Group(name: path[0], items: inner == nil ? [item] : nil, groups: inner), into: &groups)
    }

    fileprivate static func merge(_ group: CatalogLists.Group, into groups: inout [CatalogLists.Group]) {
        guard let at = groups.firstIndex(where: { $0.name == group.name }) else { groups.append(group); return }
        if let items = group.items {
            if groups[at].items == nil { groups[at].items = items } else { groups[at].items?.append(contentsOf: items) }
        }
        guard let inner = group.groups else { return }
        var subs = groups[at].groups ?? []
        for sub in inner { merge(sub, into: &subs) }
        groups[at].groups = subs
    }

    /// How many questions the sources bring, and how many of their entries are repeats of one already counted or, with `list`, already in it.
    public static func tally(_ sources: [Source], addingTo list: CatalogLists.List? = nil) -> (questions: Int, repeats: Int) {
        let all = sources.flatMap(\.questionIDs)
        var seen = Set(list?.allItems.map(\.id) ?? [])
        let fresh = all.filter { seen.insert($0).inserted }.count
        return (fresh, all.count - fresh)
    }

    /// What a sheet says about a list that starts as a copy of `source`.
    public static func copyNote(of source: String) -> String { "Later changes to \(source) won't change your copy." }

    /// What a list made from these names is called until the person calls it something else.
    public static func suggestedName(for names: [String]) -> String {
        switch names.count {
        case 0: ""
        case 1: "\(names[0]) copy"
        case 2: "\(names[0]) + \(names[1])"
        default: "\(names[0]) + \(names[1]) + \(names.count - 2) more"
        }
    }

    /// What combining these does to their sections, said before it is done. Nil when it leaves them as they are.
    public static func combineNote(_ sources: [Source], to list: CatalogLists.List? = nil, categoryOf: ((String) -> String?)?) -> String? {
        let plan = Plan(sources, into: list ?? CatalogLists.List(id: "", name: "", kind: .mine, description: ""), categoryOf: categoryOf)
        let placing = plan.placing
        var seen = Set(plan.list.allItems.map(\.id))
        let fresh = plan.sources.flatMap(\.placed).filter { seen.insert($0.item.id).inserted }
        let named = plan.named.isEmpty ? nil : plan.named.count == 1 ? "A list with no sections becomes a section with its name." : "Lists with no sections each become a section with their name."
        // Sections are spoken of only where there are some: a list with none, such as an easiest-first one, has none to join.
        let headed = fresh.compactMap { placed in placing.heading(of: placed.item.id).map { (heading: $0, placed: placed) } }
        let said: String?
        if !headed.isEmpty {
            let keepsSections = headed.contains { !placing.below($0.heading, $0.placed.trail).isEmpty }
            let loses = fresh.contains { placing.losesSubTopic($0.item.id, trail: $0.trail) }
            said = (keepsSections ? "Grouped by category, then by each list's sections." : "Grouped by category.")
                + (loses ? " Sub-topics aren't kept, because a list has two levels." : "")
        } else {
            let withSections = sources.filter { !$0.groups.isEmpty }.count + ((list?.groups ?? []).isEmpty ? 0 : 1)
            said = withSections > 1 ? "Sections with the same name become one." : nil
        }
        let words = [said, named].compactMap { $0 }
        return words.isEmpty ? nil : words.joined(separator: " ")
    }

    /// `list` without a question, wherever it sits. A section left empty goes: an empty one can't be saved.
    public static func removing(_ question: String, from list: CatalogLists.List) -> CatalogLists.List {
        func prune(_ groups: [CatalogLists.Group]?) -> [CatalogLists.Group]? {
            let kept = (groups ?? []).compactMap { group -> CatalogLists.Group? in
                var group = group
                group.items?.removeAll { $0.id == question }
                group.groups = prune(group.groups)
                return group.allItems.isEmpty ? nil : group
            }
            return kept.isEmpty ? nil : kept
        }
        var out = list
        out.items?.removeAll { $0.id == question }
        out.groups = prune(out.groups)
        return out
    }

    /// Two names are the same whatever their case or the spaces around them.
    public static func sameName(_ a: String, _ b: String) -> Bool { key(a) == key(b) }

    /// `wanted`, or "wanted 2", "wanted 3", the first that isn't taken.
    public static func uniqueName(_ wanted: String, among taken: [String]) -> String {
        let name = wanted.trimmingCharacters(in: .whitespacesAndNewlines)
        let keys = Set(taken.map(key))
        guard keys.contains(key(name)) else { return name }
        var n = 2
        while keys.contains(key("\(name) \(n)")) { n += 1 }
        return "\(name) \(n)"
    }

    private static func key(_ name: String) -> String {
        name.trimmingCharacters(in: .whitespacesAndNewlines).folding(options: [.caseInsensitive, .diacriticInsensitive], locale: nil)
    }
}
