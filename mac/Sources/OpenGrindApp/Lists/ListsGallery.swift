import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A group of lists in a sheet's picker: your lists, or one category's.
enum ListGroup: Hashable {
    case mine
    case category(String)
}

/// One group with its lists, in order.
struct ListSection: Identifiable {
    var group: ListGroup
    var lists: [ListView]
    var id: ListGroup { group }
}

/// A list or track that can be picked in a sheet. `shownName` is what its row says under its heading; `name` is what is searched.
struct ListPickRow: Identifiable, Hashable {
    var source: ListSource
    var name: String
    var shownName: String
    var count: Int
    var id: ListSource { source }
    var listID: String? { if case .list(let id) = source { id } else { nil } }
}

/// One heading of a sheet's picker.
struct ListPickGroup: Identifiable {
    var group: ListGroup
    var title: String
    var rows: [ListPickRow]
    var id: ListGroup { group }
}

/// How a sheet's picker groups and orders lists. Pure, so the order is tested without a window.
enum ListsGallery {
    /// The categories that lead, in this order; any other follows in the catalog's order.
    static let leading = ["dsa", "system-design", "build", "sql", "behavioural", "fundamentals"]

    /// Every category in the order the picker shows them. `others` are ones the catalog doesn't name.
    static func categoryOrder(categories: [CatalogRepository.Category], others: [String]) -> [String] {
        let catalogOrder = categories.map(\.id)
        return leading + catalogOrder.filter { !leading.contains($0) } + others.filter { !leading.contains($0) && !catalogOrder.contains($0) }.sorted()
    }

    /// The groups that have lists, in order, each with its lists in order. `category` names a
    /// catalog list's category (nil for one across categories, which goes after the categories).
    static func groups(_ lists: [ListView], categories: [CatalogRepository.Category],
                       category: (ListView) -> String?) -> [ListSection] {
        var mine: [ListView] = [], byCategory: [String: [ListView]] = [:], other: [ListView] = []
        for list in lists {
            switch list.kind {
            case .mine: mine.append(list)
            case .company, .plan: continue            // a company's questions are on its page
            case .path, .classic:
                if let id = category(list) { byCategory[id, default: []].append(list) } else { other.append(list) }
            }
        }
        let order = categoryOrder(categories: categories, others: Array(byCategory.keys))
        var out: [ListSection] = []
        if !mine.isEmpty { out.append(.init(group: .mine, lists: mine)) }
        for id in order {
            if let lists = byCategory[id], !lists.isEmpty { out.append(.init(group: .category(id), lists: lists.sorted(by: starterFirst))) }
        }
        if !other.isEmpty { out.append(.init(group: .category(""), lists: other.sorted(by: starterFirst))) }
        return out
    }

    /// What a row under this heading calls a list.
    static func shownName(_ name: String, in group: ListGroup, title: String) -> String {
        if case .category(let id) = group, !id.isEmpty { return shortName(name, categoryName: title) }
        return name
    }

    /// "Coding", "System design".
    static func title(of group: ListGroup, categories: [CatalogRepository.Category]) -> String {
        switch group {
        case .mine: "Your lists"
        case .category(""): "Across categories"
        case .category(let id): categories.first { $0.id == id }?.name ?? id
        }
    }

    /// A name under its own category's heading, without repeating the category: "System Design: Caching" is "Caching" under System Design.
    static func shortName(_ name: String, categoryName: String) -> String {
        let prefix = categoryName + ":"
        guard name.range(of: prefix, options: [.anchored, .caseInsensitive]) != nil else { return name }
        let rest = name.dropFirst(prefix.count).trimmingCharacters(in: .whitespaces)
        return rest.isEmpty ? name : rest
    }

    /// What can be picked, in the picker's order, each category's lists and then its tracks. A track is a plain row like a list,
    /// and one a list of the category already stands for is left out: it has that list's name, or exactly its questions, which
    /// `sameQuestions` is asked only for a list of the track's size. Rows with no questions are left out unless `keeping` names them.
    static func pickGroups(lists: [ListView], tracks: [CatalogRepository.Track], categories: [CatalogRepository.Category],
                           category: (ListView) -> String?, count: (ListView) -> Int,
                           sameQuestions: (CatalogRepository.Track, ListView) -> Bool = { _, _ in false },
                           excluding: String? = nil, keeping: String? = nil) -> [ListPickGroup] {
        let sections = groups(lists.filter { $0.id != excluding }, categories: categories, category: category)
        let tracksByCategory = Dictionary(grouping: tracks.filter { $0.count > 0 }, by: \.categoryID)
        let named = sections.compactMap { section -> String? in
            if case .category(let id) = section.group, !id.isEmpty { id } else { nil }
        }
        let order = [ListGroup.mine] + categoryOrder(categories: categories, others: Array(Set(named + tracksByCategory.keys))).map(ListGroup.category) + [.category("")]
        var out: [ListPickGroup] = []
        for group in order {
            let title = title(of: group, categories: categories)
            let views = sections.first { $0.group == group }?.lists ?? []
            let counted = views.map { (view: $0, total: count($0)) }
            var rows = counted.compactMap { view, total -> ListPickRow? in
                guard total > 0 || view.id == keeping else { return nil }
                return ListPickRow(source: .list(view.id), name: view.name, shownName: shownName(view.name, in: group, title: title), count: total)
            }
            if case .category(let id) = group {
                let named = views.flatMap { [$0.name, shortName($0.name, categoryName: title)] }
                rows += (tracksByCategory[id] ?? [])
                    .filter { track in !named.contains { ListMaking.sameName($0, track.name) } }
                    .filter { track in !counted.contains { $0.total == track.count && sameQuestions(track, $0.view) } }
                    .map { ListPickRow(source: .track($0.id), name: $0.name, shownName: $0.name, count: $0.count) }
            }
            if !rows.isEmpty { out.append(ListPickGroup(group: group, title: title, rows: rows)) }
        }
        return out
    }

    /// `groups` narrowed to what holds what was typed, without the groups left empty. A row is searched as it is seen: its short name
    /// and the heading above it, so "coding" keeps every Coding list and "system hld" finds HLD Core. Names that hold the words come first.
    static func filtered(_ groups: [ListPickGroup], query: String) -> [ListPickGroup] {
        let words = CatalogRepository.searchWords(query)
        guard !words.isEmpty else { return groups }
        return groups.compactMap { group in
            let rows = CatalogRepository.closestNamesFirst(group.rows, words: words, keepingOthers: true, name: \.shownName)
                .filter { CatalogRepository.nameMatch($0.shownName + " " + group.title, words: words) != nil }
            return rows.isEmpty ? nil : ListPickGroup(group: group.group, title: group.title, rows: rows)
        }
    }

    /// Within a category the curated starters lead: the hand-picked paths, smallest first (each
    /// takes in the one before), then the starter, core or complete list they lead up to, then the rest by name.
    static func starterFirst(_ a: ListView, _ b: ListView) -> Bool {
        let (ra, rb) = (starterRank(a), starterRank(b))
        if ra != rb { return ra < rb }
        if ra == 0, a.list.allItems.count != b.list.allItems.count { return a.list.allItems.count < b.list.allItems.count }
        return a.name.localizedStandardCompare(b.name) == .orderedAscending
    }

    static func starterRank(_ list: ListView) -> Int {
        if list.list.kind == .path { return 0 }
        if ["-starter", "-core", "-complete"].contains(where: { list.id.hasSuffix($0) }) { return 1 }
        return 2
    }
}

extension AppModel {
    /// The category a catalog list's questions come from: the catalog says, or its first question does.
    func category(of view: ListView) -> String? {
        if let category = view.list.category, !category.isEmpty { return category }
        return view.list.allItems.first.flatMap { entry($0.id)?.category }
    }

    /// A curated list's name without the category that the words around it already give: "HLD Essential" under "System Design list".
    func shortName(of view: ListView) -> String {
        guard view.kind == .path || view.kind == .classic, let id = category(of: view),
              let name = repo?.categories().first(where: { $0.id == id })?.name else { return view.name }
        return ListsGallery.shortName(view.name, categoryName: name)
    }

    /// Everything New list and Bring in another list offer. `excluding` is the list being added to.
    func listPickGroups(excluding: String? = nil) -> [ListPickGroup] {
        ListsGallery.pickGroups(lists: allLists, tracks: listSourceTracks, categories: repo?.categories() ?? [], category: category(of:),
                                count: questionCount(of:), sameQuestions: holdsSameQuestions, excluding: excluding)
    }

    private func holdsSameQuestions(_ track: CatalogRepository.Track, as view: ListView) -> Bool {
        guard let questions = repo?.trackSource(track.id)?.questionIDs else { return false }
        return Set(questions) == Set(view.list.allItems.map(\.id))
    }

    /// "Coding list", "Loop plan", "Your list": what a list is, above its name.
    func listLabel(_ view: ListView) -> String {
        switch view.kind {
        case .mine: return "Your list"
        case .plan: return "Loop plan"
        case .company: return "Company list"
        case .path, .classic:
            let name = category(of: view).flatMap { id in repo?.categories().first { $0.id == id }?.name }
            return name.map { "\($0) list" } ?? "List"
        }
    }

    /// The rounds a list is for, in words: the one a curated list belongs to, else those its questions fall in. Empty with no questions.
    /// `rounds` is each question's round (`questionRounds`).
    func roundWords(of list: ListView, rounds: [String: String]) -> String {
        if !list.isMine, let round = HomeFile.shared.rounds.first(where: { $0.lists.contains(list.id) }) { return round.name }
        let parts = RoundTally.of(list.items.map(\.id), roundOf: { rounds[$0] }, isDone: { _ in false })
        return HomeFile.joined(parts.compactMap { HomeFile.shared.round($0.round)?.name })
    }
}
