import Foundation
import OpenGrindCore
import OpenGrindData

/// What Share's "What did they ask?" box reads from the catalog on this Mac: the questions a few typed words may mean, over the names
/// people know them by and their summaries, in all seven categories.
extension CatalogRepository {
    public struct MatchCandidate: Sendable, Hashable, Identifiable {
        public var id: String
        public var title: String
        public var summary: String
        public var knownAs: [String]
        public var category: String
        public var difficulty: Difficulty

        public init(id: String, title: String, summary: String, knownAs: [String] = [], category: String, difficulty: Difficulty) {
            self.id = id; self.title = title; self.summary = summary; self.knownAs = knownAs; self.category = category; self.difficulty = difficulty
        }
    }

    /// The best `limit` questions for `text`, best first, over title, known names and summary. With `everyWordOptional` a question
    /// needs only one of the words, so a description that names none of them exactly still finds candidates: the matcher's shortlist.
    public func matchCandidates(_ text: String, limit: Int, everyWordOptional: Bool = false) -> [MatchCandidate] {
        guard let match = Self.matchQuery(text, everyWordOptional: everyWordOptional), let db = try? reader().database else { return [] }
        let sql = """
            SELECT q.id, q.title, q.summary, q.known_as, q.category_id, q.difficulty
            FROM (SELECT rowid AS rid, bm25(question_fts, 10.0, 8.0, 1.0, 0.0) AS rank FROM question_fts WHERE question_fts MATCH ? ORDER BY rank LIMIT ?) f
            JOIN question q ON q.rid = f.rid ORDER BY f.rank
            """
        var found: [MatchCandidate] = []
        try? db.forEachRow(sql, [.text(match), .i(limit)]) { row in
            found.append(MatchCandidate(
                id: row.text(0), title: row.text(1), summary: row.text(2),
                knownAs: row.text(3).split(separator: "\n").map(String.init).filter { !$0.isEmpty },
                category: row.text(4), difficulty: Self.difficulty(row.int(5))))
        }
        return found
    }

    /// Words that say nothing about which question it was: left out of the shortlist's search, where any one word is enough.
    static let matchStopWords: Set<String> = [
        "a", "an", "and", "the", "of", "to", "in", "on", "for", "with", "that", "this", "it", "its", "is", "was", "were", "be", "or", "if",
        "they", "them", "asked", "ask", "about", "one", "some", "which", "what", "how", "me", "my", "you", "your", "from", "by", "at", "as",
        "there", "then", "so", "we", "i", "had", "have", "like", "kind", "thing", "question", "problem",
    ]

    /// The full-text query over the three columns a person can mean: every word (as typed so far), or any one of the words that say
    /// something. Nil when nothing is left to look for.
    static func matchQuery(_ text: String, everyWordOptional: Bool) -> String? {
        var words = searchWords(text).map { $0.lowercased() }
        if everyWordOptional { words = words.filter { !matchStopWords.contains($0) && ($0.count > 1 || $0.first?.isNumber == true) } }
        var seen: Set<String> = []
        words = words.filter { seen.insert($0).inserted }
        guard !words.isEmpty else { return nil }
        let terms = words.map { "\"\($0)\"*" }.joined(separator: everyWordOptional ? " OR " : " ")
        return "{title known_as summary} : (\(terms))"
    }
}
