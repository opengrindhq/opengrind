import Foundation
import OpenGrindCore
import OpenGrindData

/// What the search box (⌘K) reads on every keystroke: a few of each kind, best first. It goes through the same full-text indexes
/// as Explore and the company filter.
extension CatalogRepository {
    public struct QuickSearch: Sendable, Equatable {
        public struct Question: Sendable, Equatable {
            public var row: ExploreRow
            /// The names people know it by, when it has any.
            public var knownAs: [String]
        }

        public struct List: Sendable, Equatable {
            public var id: String
            public var name: String
            public var questions: Int
        }

        public var companies: [CompanyRow] = []
        public var lists: [List] = []
        public var questions: [Question] = []

        public init() {}
    }

    /// How a name holds what was typed, best first. Questions get this order from their index; list names have no index, so it is worked out here.
    public enum NameMatch: Int, Comparable, Sendable {
        case exact, wholeWords, wordStarts

        public static func < (a: NameMatch, b: NameMatch) -> Bool { a.rawValue < b.rawValue }
    }

    /// Nil when a typed word isn't in the name, or is only inside a longer word: "two" is not in "Networks".
    public static func nameMatch(_ name: String, words typed: [String]) -> NameMatch? {
        func folded(_ text: String) -> [String] {
            text.split(whereSeparator: { !$0.isLetter && !$0.isNumber }).map { $0.folding(options: [.caseInsensitive, .diacriticInsensitive], locale: nil) }
        }
        let inName = folded(name), words = typed.flatMap(folded)
        guard !words.isEmpty, words.allSatisfy({ word in inName.contains { $0.hasPrefix(word) } }) else { return nil }
        if words == inName { return .exact }
        return words.allSatisfy { inName.contains($0) } ? .wholeWords : .wordStarts
    }

    /// The words of what was typed, as every name search splits them.
    public static func searchWords(_ text: String) -> [String] {
        text.split(whereSeparator: { !$0.isLetter && !$0.isNumber }).map(String.init)
    }

    /// `items` by how closely their names hold the words, in their given order within each kind of match. The one rule for names no
    /// index orders. Whatever the words aren't in goes, or comes last with `keepingOthers` (a company found by another name it has).
    public static func closestNamesFirst<Item>(_ items: [Item], words: [String], keepingOthers: Bool = false, name: (Item) -> String) -> [Item] {
        items.enumerated()
            .compactMap { item -> (item: Item, rank: Int, place: Int)? in
                if let match = nameMatch(name(item.element), words: words) { return (item.element, match.rawValue, item.offset) }
                return keepingOthers ? (item.element, Int.max, item.offset) : nil
            }
            .sorted { ($0.rank, $0.place) < ($1.rank, $1.place) }
            .map(\.item)
    }

    /// Companies for a box that names them: the closest name first, then the biggest. Read whole and cut after: the cut must not lose the
    /// company whose name was typed to bigger ones that only start with it.
    public func closestCompanies(search text: String, limit: Int) -> [CompanyRow] {
        Array(Self.closestNamesFirst(companies(search: text, mostQuestionsFirst: true), words: Self.searchWords(text), keepingOthers: true, name: \.name).prefix(limit))
    }

    public func quickSearch(_ text: String, companies: Int, lists: Int, questions: Int) -> QuickSearch {
        guard Self.ftsQuery(text) != nil else { return QuickSearch() }
        var found = QuickSearch()
        found.companies = closestCompanies(search: text, limit: companies)
        found.lists = quickLists(text, limit: lists)
        var query = ExploreQuery()
        query.search = text
        query.sort = .relevance
        query.everyCategory = true
        query.limit = questions
        var rows = explore(query)
        // "AI" finds the Codebase questions that offer a With AI format, before what the words match.
        if Self.asksForAI(text) {
            var withAI = ExploreQuery()
            withAI.restrictTo = withAIQuestions()
            withAI.everyCategory = true
            withAI.sort = .relevance
            let found = withAI.restrictTo?.isEmpty == false ? explore(withAI) : []
            let ids = Set(found.map(\.id))
            rows = Array((found + rows.filter { !ids.contains($0.id) }).prefix(questions))
        }
        let names = knownNames(rids: rows.map(\.rid))
        found.questions = rows.map { QuickSearch.Question(row: $0, knownAs: names[$0.rid] ?? []) }
        return found
    }

    /// Lists named by the words, as questions are: the exact name, then whole words, then the starts of words; within each, paths, the
    /// biggest first. A match inside a word is no match. A list the app names itself is found by the catalog's name too, after the
    /// others. A company has no list of its own.
    private func quickLists(_ text: String, limit: Int) -> [QuickSearch.List] {
        let words = Self.searchWords(text)
        guard !words.isEmpty, let db = try? reader().database, db.tableExists("list") else { return [] }
        let sql = """
            SELECT id, name, n FROM list WHERE n > 0 AND kind NOT IN ('company', 'loop-plan')
            ORDER BY CASE kind WHEN 'path' THEN 0 WHEN 'category' THEN 1 ELSE 2 END, n DESC, name COLLATE NOCASE
            """
        var found: [QuickSearch.List] = []
        try? db.forEachRow(sql) { row in
            let name = HomeFile.shared.name(ofList: row.text(0), catalogName: row.text(1))
            guard Self.nameMatch(name, words: words) != nil || Self.nameMatch(row.text(1), words: words) != nil else { return }
            found.append(.init(id: row.text(0), name: name, questions: row.int(2)))
        }
        return Array(Self.closestNamesFirst(found, words: words, keepingOthers: true, name: \.name).prefix(limit))
    }

    /// Whether what was typed asks for the AI-assisted rounds: the word "AI" on its own or in "with AI", "AI rounds" and so on.
    public static func asksForAI(_ text: String) -> Bool {
        searchWords(text).contains { $0.lowercased() == "ai" }
    }

    /// The Codebase questions with a With AI format: every format bit but On your own's.
    func withAIQuestions() -> Set<String> {
        guard let db = try? reader().database else { return [] }
        let bits = CodebaseFormat.allCases.filter(\.withAI).reduce(0) { $0 | $1.bit }
        var ids: Set<String> = []
        try? db.forEachRow("SELECT id FROM question WHERE answer = 'fix' AND (formats & ?) <> 0", [.i(bits)]) { ids.insert($0.text(0)) }
        return ids
    }

    private func knownNames(rids: [Int]) -> [Int: [String]] {
        guard !rids.isEmpty, let db = try? reader().database else { return [:] }
        var names: [Int: [String]] = [:]
        let marks = rids.map { _ in "?" }.joined(separator: ",")
        try? db.forEachRow("SELECT rid, known_as FROM question WHERE rid IN (\(marks)) AND known_as <> ''", rids.map { .i($0) }) { row in
            names[row.int(0)] = row.text(1).split(separator: "\n").map(String.init)
        }
        return names
    }
}
