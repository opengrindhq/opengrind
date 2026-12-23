import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier

/// Every screen's reads of catalog.db, with user.db joined where a mark or status is wanted. A query returns
/// rows, not a copy of the catalog: nothing is held in memory but the connection. If user.db can't be attached the same rows
/// come back without status (rule 6), and if catalog.db is replaced the next query opens the new file.
public final class CatalogRepository: @unchecked Sendable {
    public let file: CatalogFile
    public let userDatabase: URL?
    private let lock = NSLock()
    private var current: CatalogReader?

    public init(file: CatalogFile, userDatabase: URL?) {
        self.file = file
        self.userDatabase = userDatabase
    }

    /// The reader for the file as it is now.
    func reader() throws -> CatalogReader {
        try lock.withLock {
            if let current, current.generation == file.generation { return current }
            // The old reader is not closed: a query may still be running on it. It closes when the last holder lets go.
            let opened = try file.openReader(userDatabase: userDatabase)
            current = opened
            return opened
        }
    }

    public func close() {
        lock.withLock { current?.close(); current = nil }
    }

    /// Whether user.db is joined into the rows right now.
    public var hasUser: Bool { (try? reader().hasUser) ?? false }

    // MARK: Ids

    static func sqlText(_ column: String, _ ids: [String]) -> String { "\(column) IN (\(ids.map { _ in "?" }.joined(separator: ",")))" }

    public func rid(of id: String) -> Int? {
        try? reader().database.scalar("SELECT rid FROM question WHERE id = ?", [.text(id)]).int
    }

    /// An id as it is today: a former id of a merged question answers with the question that stayed.
    public func canonicalID(_ id: String) -> String {
        guard let db = try? reader().database else { return id }
        if db.tableExists("question_former"), let kept = try? db.scalarText("SELECT qid FROM question_former WHERE old_id = ?", [.text(id)]) { return kept }
        return id
    }

    /// Former id -> kept id, for re-pointing progress.
    public func formerIDs() -> [String: String] {
        guard let db = try? reader().database, db.tableExists("question_former") else { return [:] }
        var map: [String: String] = [:]
        try? db.forEachRow("SELECT old_id, qid FROM question_former") { map[$0.text(0)] = $0.text(1) }
        return map
    }

    // MARK: Questions

    static func difficulty(_ level: Int) -> Difficulty { level <= 1 ? .easy : level == 2 ? .medium : .hard }

    /// The family of room a question belongs in. A design answer is a discussion (a board and a conversation): no code judge.
    public static func domain(category: String, answer: String) -> String {
        if answer == "query" || category == "sql" { return "sql" }
        if answer == "design" || category == "system-design" { return "system-design" }
        if answer == "story" || category == "behavioural" { return "behavioural" }
        if answer == "card" || category == "fundamentals" { return "fundamentals" }
        if answer == "build" { return "build" }
        if answer == "fix" || category == "debug-review" { return "codebase" }
        return "dsa"
    }

    static func entry(from row: SQLRow, topics: [String]) -> CatalogEntry {
        let answer = row.text(7), category = row.text(2)
        return CatalogEntry(
            id: row.text(0), title: row.text(1), difficulty: difficulty(row.int(3)), topics: topics, summary: row.text(4),
            knownAs: row.text(5).split(separator: "\n").map(String.init), status: row.text(6), related: [],
            modes: modes(bits: row.int(8)), domain: domain(category: category, answer: answer), category: category, answer: answer,
            // The same column holds a Codebase question's formats, in bits of their own.
            formats: answer == "fix" ? [] : BuildFormat.formats(bits: row.optionalInt(11)),
            codebaseFormats: answer == "fix" ? CodebaseFormat.formats(bits: row.optionalInt(11)) : [])
    }

    /// The eight possible mode sets, made once: a row picks one.
    static let modeSets: [Set<SessionKind>] = (0..<8).map { bits in
        var kinds: Set<SessionKind> = [.practice]
        if bits & 2 != 0 { kinds.insert(.learn) }
        if bits & 4 != 0 { kinds.insert(.interview) }
        return kinds
    }
    static let statuses: [QuestionStatus] = [.none, .attempted, .solvedWithHelp, .solved]

    static func modes(bits: Int) -> Set<SessionKind> { modeSets[bits & 7] }

    static let entryColumns = "q.id, q.title, q.category_id, q.difficulty, q.summary, q.known_as, q.status, q.answer, q.modes, q.topic_id, q.rid, q.formats"

    /// One question's listing fields, or nil if the catalog doesn't have it.
    public func entry(id: String) -> CatalogEntry? {
        guard let db = try? reader().database else { return nil }
        var found: CatalogEntry?
        try? db.forEachRow("SELECT \(Self.entryColumns) FROM question q WHERE q.id = ?", [.text(id)]) { row in
            var topics = [row.text(9)]
            topics += (try? db.query("SELECT topic_id FROM question_topic WHERE rid = ? ORDER BY topic_id", [.i(row.int(10))]).compactMap { $0[0].text }) ?? []
            found = Self.entry(from: row, topics: topics)
        }
        return found
    }

    public func entries(ids: [String]) -> [CatalogEntry] { ids.compactMap(entry(id:)) }

    /// Questions asked about in the last 90 days.
    public func recentlyAskedCount() -> Int { (try? reader().database.scalarInt("SELECT count(*) FROM q_stats WHERE n_90d > 0")) ?? 0 }

    public var questionCount: Int { (try? reader().database.scalarInt("SELECT count(*) FROM question")) ?? 0 }

    // MARK: Explore

    public struct ExploreQuery: Sendable, Equatable {
        public var search = ""
        public var difficulties: Set<Difficulty> = []
        public var category: String?
        public var domain: String?
        /// A topic group (a track id) or a topic.
        public var track: String?
        public var company: String?
        public var askedWithin: EvidenceWindow?
        public var countWindow = EvidenceWindow.months6
        public var status: Status = .any
        public var modes: Set<SessionKind> = []
        public var restrictTo: Set<String>?
        /// Only Codebase questions that offer a With AI format.
        public var withAI = false
        public var sort: Sort = .lastAsked
        /// The sort's first key the other way round: oldest first, fewest first, hardest first, Z to A.
        public var reversed = false
        /// Every category, stories and cards included: the share form's search, where any question may have been asked.
        public var everyCategory = false
        public var limit: Int?

        /// The last four are for Behavioural and Fundamentals, which are answered with a story or a card mark, not solved.
        public enum Status: Sendable, Hashable { case any, notStarted, attempted, solved, notSolved, storyWritten, noStory, marked(CardMark), unmarked }
        /// `relevance` puts the best search match first; with no search it is `timesAsked`.
        public enum Sort: Sendable, Equatable { case lastAsked, timesAsked, difficulty, title, relevance }

        public init() {}
    }

    /// One Explore row: everything the list shows, in one read.
    public struct ExploreRow: Sendable, Equatable, Identifiable {
        public var id: String
        public var title: String
        public var difficulty: Difficulty
        public var category: String
        public var topic: String
        public var answer: String
        public var domain: String { CatalogRepository.domain(category: category, answer: answer) }
        public var status: QuestionStatus
        /// The three companies that ask it most, as names.
        public var companies: String
        /// The newest report's month, `YYYY-MM`.
        public var lastOn: String?
        public var modes: Set<SessionKind>
        public var catalogStatus: String
        public var rid = 0
        /// 1 easy to 4 expert, as the catalog stores it (`difficulty` folds expert into hard).
        public var level = 0
        /// The question's topic as people read it ("Putting users first").
        public var topicName = ""
        /// A Behavioural question that one of your stories answers.
        public var hasStory = false
        /// A Fundamentals card's latest mark; nil while you haven't marked it.
        public var cardMark: CardMark?
        /// The question's track as people read it: a card's subject ("Operating systems").
        public var trackName = ""
        /// Times asked in the last 12 months, and by how many companies. For a wide row.
        public var asked12 = 0
        public var companies12 = 0
        /// Reports per month, `YYYY-MM:n,…`, as `q_stats` keeps them. A wide row draws the last 12.
        public var months = ""

        public init(
            id: String, title: String, difficulty: Difficulty, category: String, topic: String, answer: String, status: QuestionStatus,
            companies: String, lastOn: String?, modes: Set<SessionKind>, catalogStatus: String, rid: Int = 0, level: Int = 0,
            topicName: String = "", hasStory: Bool = false, cardMark: CardMark? = nil, trackName: String = "",
            asked12: Int = 0, companies12: Int = 0, months: String = ""
        ) {
            self.id = id; self.title = title; self.difficulty = difficulty; self.category = category; self.topic = topic; self.answer = answer
            self.status = status; self.companies = companies; self.lastOn = lastOn; self.modes = modes
            self.catalogStatus = catalogStatus; self.rid = rid; self.level = level; self.topicName = topicName; self.hasStory = hasStory
            self.cardMark = cardMark; self.trackName = trackName
            self.asked12 = asked12; self.companies12 = companies12; self.months = months
        }
    }

    /// The window's column in `q_stats`, or in `qc` when a company is chosen (which has no 90-day count).
    static func countColumn(_ window: EvidenceWindow, company: Bool) -> String {
        switch window {
        case .days30, .days90: company ? "n_6mo" : "n_90d"
        case .months6: "n_6mo"
        case .months12: "n_12mo"
        case .ever: "n_all"
        }
    }

    static func ftsQuery(_ text: String) -> String? {
        let tokens = text.split(whereSeparator: { !$0.isLetter && !$0.isNumber }).map(String.init)
        return tokens.isEmpty ? nil : tokens.map { "\"\($0)\"*" }.joined(separator: " ")
    }

    /// The same words, asked of the names only (title and known names): whole words, or the starts of words. FTS has no mid-word match.
    static func ftsNameQuery(_ text: String, wholeWords: Bool) -> String? {
        let tokens = text.split(whereSeparator: { !$0.isLetter && !$0.isNumber })
        guard !tokens.isEmpty else { return nil }
        return "{title known_as} : (" + tokens.map { "\"\($0)\"" + (wholeWords ? "" : "*") }.joined(separator: " ") + ")"
    }

    /// What one Explore query joins, filters and sorts by, shared by the three reads below.
    struct ExploreSQL {
        var joins: [String] = []
        var wheres: [String] = []
        var args: [SQLValue] = []
        var statusColumn = "0"
        var times = ""
        var last = ""
        var order = ""
        /// Nil when the query can match nothing (an empty `restrictTo`).
        var isEmpty = false
        var whereClause: String { wheres.isEmpty ? "" : "WHERE " + wheres.joined(separator: " AND ") }
    }

    func exploreSQL(_ query: ExploreQuery, hasUser: Bool) -> ExploreSQL {
        var sql = ExploreSQL()
        sql.joins = ["LEFT JOIN q_stats s ON s.rid = q.rid"]
        if hasUser {
            sql.joins.append("LEFT JOIN u.question_status us ON us.question_id = q.id")
            sql.statusColumn = "COALESCE(us.status, 0)"
        }
        sql.times = "COALESCE(s.\(Self.countColumn(query.countWindow, company: false)), 0)"
        sql.last = "s.last_on"
        var tiebreak = "COALESCE(s.score, 0) DESC"
        let fts = Self.ftsQuery(query.search)
        if let fts, query.sort == .relevance {
            // Joined, not filtered with IN, so the order can use the match's rank: title and known names count most.
            sql.joins.append("JOIN (SELECT rowid AS rid, bm25(question_fts, 10.0, 8.0, 1.0, 2.0) AS rank FROM question_fts WHERE question_fts MATCH ?) f ON f.rid = q.rid")
            sql.args.append(.text(fts))
            // How well the name matches, for the order. These are joins so that their arguments stay with the joins: `exploreModes` reads
            // the joins and not the order, and an argument in the order would shift every placeholder after it. LIMIT -1 keeps each subquery a
            // table of its own: flattened, SQLite runs the match again for every row, and one typed letter takes over a second.
            if let whole = Self.ftsNameQuery(query.search, wholeWords: true), let start = Self.ftsNameQuery(query.search, wholeWords: false) {
                sql.joins.append("LEFT JOIN question x ON x.rid = q.rid AND x.title = ? COLLATE NOCASE")
                sql.args.append(.text(query.search.trimmingCharacters(in: .whitespacesAndNewlines)))
                sql.joins.append("LEFT JOIN (SELECT rowid AS rid FROM question_fts WHERE question_fts MATCH ? LIMIT -1) w ON w.rid = q.rid")
                sql.args.append(.text(whole))
                sql.joins.append("LEFT JOIN (SELECT rowid AS rid FROM question_fts WHERE question_fts MATCH ? LIMIT -1) p ON p.rid = q.rid")
                sql.args.append(.text(start))
            }
        }
        if let company = query.company {
            sql.joins.append("JOIN qc ON qc.rid = q.rid AND qc.cid = (SELECT cid FROM company WHERE id = ?)")
            sql.args.append(.text(company))
            sql.times = "COALESCE(qc.\(Self.countColumn(query.countWindow, company: true)), 0)"
            sql.last = "qc.last_on"
            tiebreak = "qc.score DESC"
            if let within = query.askedWithin { sql.wheres.append("qc.\(Self.countColumn(within, company: true)) > 0") }
        } else if let within = query.askedWithin {
            sql.wheres.append("COALESCE(s.\(Self.countColumn(within, company: false)), 0) > 0")
        }
        if !query.difficulties.isEmpty {
            let levels = query.difficulties.flatMap { d -> [Int] in d == .easy ? [1] : d == .medium ? [2] : [3, 4] }
            sql.wheres.append("q.difficulty IN (\(levels.sorted().map(String.init).joined(separator: ",")))")
        }
        if let category = query.category { sql.wheres.append("q.category_id = ?"); sql.args.append(.text(category)) }
        // Stories and cards have rooms of their own: no coding list or search offers one, unless it is asked for by name.
        if !query.everyCategory, query.domain != "behavioural", query.domain != "fundamentals", query.category != "behavioural", query.category != "fundamentals" {
            sql.wheres.append("q.answer NOT IN ('story', 'card') AND q.category_id NOT IN ('behavioural', 'fundamentals')")
        }
        if let domain = query.domain {
            switch domain {
            case "behavioural": sql.wheres.append("q.category_id = 'behavioural'")
            case "fundamentals": sql.wheres.append("q.category_id = 'fundamentals'")
            case "sql": sql.wheres.append("(q.answer = 'query' OR q.category_id = 'sql')")
            case "system-design": sql.wheres.append("(q.answer = 'design' OR q.category_id = 'system-design') AND q.answer NOT IN ('query', 'build')")
            case "build": sql.wheres.append("q.answer = 'build'")
            default: sql.wheres.append("q.answer NOT IN ('query', 'design', 'build') AND q.category_id NOT IN ('sql', 'system-design')")
            }
        }
        if let track = query.track {
            // Compared by prefix, not LIKE: an underscore or percent sign in an id is not a wildcard.
            let prefix = track + "/"
            sql.wheres.append("(q.track_id = ? OR q.topic_id = ? OR substr(q.topic_id, 1, ?) = ? OR q.rid IN (SELECT rid FROM question_topic WHERE topic_id = ? OR substr(topic_id, 1, ?) = ?))")
            sql.args += [.text(track), .text(track), .i(prefix.count), .text(prefix), .text(track), .i(prefix.count), .text(prefix)]
        }
        if let fts, query.sort != .relevance {
            sql.wheres.append("q.rid IN (SELECT rowid FROM question_fts WHERE question_fts MATCH ?)")
            sql.args.append(.text(fts))
        }
        for mode in query.modes {
            switch mode {
            case .learn: sql.wheres.append("q.modes & 2 <> 0")
            case .interview: sql.wheres.append("q.modes & 4 <> 0")
            default: break
            }
        }
        switch query.status {
        case .any: break
        case .notStarted: sql.wheres.append("\(sql.statusColumn) = 0")
        case .attempted: sql.wheres.append("\(sql.statusColumn) = 1")
        case .solved: sql.wheres.append("\(sql.statusColumn) >= 2")
        case .notSolved: sql.wheres.append("\(sql.statusColumn) < 2")
        case .storyWritten: sql.wheres.append("\(Self.storyColumn(hasUser: hasUser)) = 1")
        case .noStory: sql.wheres.append("\(Self.storyColumn(hasUser: hasUser)) = 0")
        case .marked(let mark):
            sql.wheres.append("\(Self.markColumn(hasUser: hasUser)) = ?")
            sql.args.append(.text(mark.rawValue))
        case .unmarked: sql.wheres.append("\(Self.markColumn(hasUser: hasUser)) IS NULL")
        }
        if query.withAI {
            sql.wheres.append("q.answer = 'fix' AND COALESCE(q.formats, 0) & ? <> 0")
            sql.args.append(.i(CodebaseFormat.allCases.filter(\.withAI).reduce(0) { $0 | $1.bit }))
        }
        if let only = query.restrictTo {
            if only.isEmpty { sql.isEmpty = true }
            sql.wheres.append("q.id IN (\(only.map { _ in "?" }.joined(separator: ",")))")
            sql.args += only.sorted().map { .text($0) }
        }
        let flip = query.reversed
        let down = flip ? "ASC" : "DESC", up = flip ? "DESC" : "ASC"
        switch query.sort {
        case .lastAsked: sql.order = "\(sql.last) IS NULL, \(sql.last) \(down), q.title COLLATE NOCASE"
        case .timesAsked: sql.order = "\(sql.times) \(down), \(tiebreak), q.title COLLATE NOCASE"
        case .difficulty: sql.order = "q.difficulty \(up), \(sql.times) DESC, q.title COLLATE NOCASE"
        case .title: sql.order = "q.title COLLATE NOCASE \(up)"
        case .relevance:
            // bm25 alone favours short rows, so a word in a short summary beat the question named by it. The name comes first: exactly as typed,
            // then whole words, then word starts, the most asked of each first. bm25 only separates what is left.
            sql.order = fts == nil
                ? "\(sql.times) DESC, \(tiebreak), q.title COLLATE NOCASE"
                : "x.rid IS NULL, w.rid IS NULL, p.rid IS NULL, \(sql.times) DESC, \(tiebreak), f.rank, q.title COLLATE NOCASE"
        }
        return sql
    }

    /// 1 when one of your stories answers the question, else 0 (always 0 without user.db).
    static func storyColumn(hasUser: Bool) -> String {
        hasUser ? "EXISTS (SELECT 1 FROM u.story_use su WHERE su.question_id = q.id)" : "0"
    }

    /// A card's latest mark, NULL when it has none (always NULL without user.db).
    static func markColumn(hasUser: Bool) -> String {
        hasUser ? "(SELECT cm.mark FROM u.card_mark cm WHERE cm.question_id = q.id)" : "NULL"
    }

    /// The columns of a row; the `%@`s are the status, the last month, and whether a story answers it and the card's mark.
    static let exploreColumns = "q.id, q.title, q.category_id, q.difficulty, q.answer, q.modes, q.status, %@, COALESCE(s.top_companies, ''), %@, q.topic_id, q.rid, COALESCE((SELECT tp.name FROM topic tp WHERE tp.id = q.topic_id), ''), %@, %@, q.track_id, COALESCE((SELECT tr.name FROM track tr WHERE tr.id = q.track_id), ''), COALESCE(s.n_12mo, 0), (SELECT COUNT(*) FROM qc qn WHERE qn.rid = q.rid AND qn.n_12mo > 0), COALESCE(s.months, '')"

    static func exploreColumns(status: String, last: String, hasUser: Bool) -> String {
        String(format: exploreColumns, status, last, storyColumn(hasUser: hasUser), markColumn(hasUser: hasUser))
    }

    static func exploreRow(_ row: SQLRow) -> ExploreRow {
        let rank = max(0, min(3, row.int(7)))
        return ExploreRow(
            id: row.text(0), title: row.text(1), difficulty: difficulty(row.int(3)), category: row.text(2), topic: row.text(10), answer: row.text(4),
            status: statuses[rank], companies: row.text(8), lastOn: row.optionalText(9), modes: modes(bits: row.int(5)),
            catalogStatus: row.text(6), rid: row.int(11), level: row.int(3), topicName: row.text(12), hasStory: row.int(13) != 0,
            cardMark: row.optionalText(14).flatMap(CardMark.init(rawValue:)), trackName: shownTrackName(id: row.text(15), catalogName: row.text(16)),
            asked12: row.int(17), companies12: row.int(18), months: row.text(19))
    }

    /// Every row that matches, built at once. Fine for a list of a few hundred; Explore itself reads `exploreIDs` and then
    /// `exploreRows` for the rows near the screen, so memory stays flat however long the list.
    public func explore(_ query: ExploreQuery) -> [ExploreRow] {
        guard let reader = try? reader() else { return [] }
        let sql = exploreSQL(query, hasUser: reader.hasUser)
        if sql.isEmpty { return [] }
        let text = """
            SELECT \(Self.exploreColumns(status: sql.statusColumn, last: sql.last, hasUser: reader.hasUser))
            FROM question q \(sql.joins.joined(separator: " ")) \(sql.whereClause)
            ORDER BY \(sql.order), q.rid\(query.limit.map { " LIMIT \($0)" } ?? "")
            """
        var rows: [ExploreRow] = []
        do {
            try reader.database.forEachRow(text, sql.args) { rows.append(Self.exploreRow($0)) }
        } catch {
            return []
        }
        return rows
    }

    /// Every matching question's `rid`, in Explore's order. No row is built: 10,000 ids are 80 KB.
    public func exploreIDs(_ query: ExploreQuery) -> [Int] {
        guard let reader = try? reader() else { return [] }
        let sql = exploreSQL(query, hasUser: reader.hasUser)
        if sql.isEmpty { return [] }
        let text = "SELECT q.rid FROM question q \(sql.joins.joined(separator: " ")) \(sql.whereClause) ORDER BY \(sql.order), q.rid\(query.limit.map { " LIMIT \($0)" } ?? "")"
        var ids: [Int] = []
        ids.reserveCapacity(1_024)
        try? reader.database.forEachRow(text, sql.args) { ids.append($0.int(0)) }
        return ids
    }

    /// How many questions match `query`: what `exploreIDs` would list, without reading the ids.
    public func exploreCount(_ query: ExploreQuery) -> Int {
        guard let reader = try? reader() else { return 0 }
        let sql = exploreSQL(query, hasUser: reader.hasUser)
        if sql.isEmpty { return 0 }
        return (try? reader.database.scalarInt("SELECT COUNT(*) FROM question q \(sql.joins.joined(separator: " ")) \(sql.whereClause)", sql.args)) ?? 0
    }

    /// The rooms that some playable question matching `query` has, practice among them while any does. Random asks it, so it
    /// never offers a room that no listed question has.
    public func exploreModes(_ query: ExploreQuery) -> Set<SessionKind> {
        guard let reader = try? reader() else { return [] }
        let sql = exploreSQL(query, hasUser: reader.hasUser)
        if sql.isEmpty { return [] }
        let text = "SELECT DISTINCT q.modes, q.status FROM question q \(sql.joins.joined(separator: " ")) \(sql.whereClause)"
        var found: Set<SessionKind> = []
        try? reader.database.forEachRow(text, sql.args) { row in
            if row.text(1) != "reported" { found.formUnion(Self.modes(bits: row.int(0))) }
        }
        return found
    }

    /// The rows for these `rid`s, in the order given, with the counts and status `query` asks for (its window, its company). Ids
    /// the catalog no longer has are left out. Explore asks for about 100 at a time, the ones near the screen.
    public func exploreRows(rids: [Int], for query: ExploreQuery) -> [ExploreRow] {
        guard !rids.isEmpty, let reader = try? reader() else { return [] }
        let hasUser = reader.hasUser
        var joins = ["LEFT JOIN q_stats s ON s.rid = q.rid"]
        var args: [SQLValue] = []
        var statusColumn = "0", last = "s.last_on"
        if hasUser {
            joins.append("LEFT JOIN u.question_status us ON us.question_id = q.id")
            statusColumn = "COALESCE(us.status, 0)"
        }
        if let company = query.company {
            joins.append("LEFT JOIN qc ON qc.rid = q.rid AND qc.cid = (SELECT cid FROM company WHERE id = ?)")
            args.append(.text(company))
            last = "qc.last_on"
        }
        args.append(.text("[" + rids.map(String.init).joined(separator: ",") + "]"))
        let text = """
            SELECT \(Self.exploreColumns(status: statusColumn, last: last, hasUser: hasUser))
            FROM question q \(joins.joined(separator: " ")) WHERE q.rid IN (SELECT value FROM json_each(?))
            """
        var byRID: [Int: ExploreRow] = [:]
        byRID.reserveCapacity(rids.count)
        try? reader.database.forEachRow(text, args) { row in
            let made = Self.exploreRow(row)
            byRID[made.rid] = made
        }
        return rids.compactMap { byRID[$0] }
    }

    /// The ids of these `rid`s, in the order given; ones the catalog no longer has are left out. A card's panel steps through
    /// Explore's list with them.
    public func questionIDs(rids: [Int]) -> [String] {
        guard !rids.isEmpty, let db = try? reader().database else { return [] }
        var byRID: [Int: String] = [:]
        byRID.reserveCapacity(rids.count)
        let json = "[" + rids.map(String.init).joined(separator: ",") + "]"
        try? db.forEachRow("SELECT rid, id FROM question WHERE rid IN (SELECT value FROM json_each(?))", [.text(json)]) { byRID[$0.int(0)] = $0.text(1) }
        return rids.compactMap { byRID[$0] }
    }

    // MARK: Topics and companies

    /// A category of the one library, named and ordered as `HomeFile.names` has them, with its real row count: zero while it has none.
    public struct Category: Sendable, Equatable, Identifiable { public var id: String; public var name: String; public var answer: String; public var count: Int }

    public func categories() -> [Category] {
        guard let db = try? reader().database else { return [] }
        let found = ((try? db.query("SELECT id, name, answer, n FROM category ORDER BY sort, name")) ?? []).map {
            Category(id: $0[0].text ?? "", name: HomeFile.shared.name(ofCategory: $0[0].text ?? "", catalogName: $0[1].text ?? ""),
                     answer: $0[2].text ?? "", count: $0[3].int ?? 0)
        }
        let order = HomeFile.shared.names.map(\.category)
        return order.compactMap { id in found.first { $0.id == id } } + found.filter { !order.contains($0.id) }
    }

    /// Every question's kind of work, read in one go, for counts over a long list.
    public func workKinds() -> [String: WorkKind] {
        guard let db = try? reader().database else { return [:] }
        var kinds: [String: WorkKind] = [:]
        try? db.forEachRow("SELECT id, category_id, answer FROM question") { kinds[$0.text(0)] = WorkKind.of(category: $0.text(1), answer: $0.text(2)) }
        return kinds
    }

    /// What a long list asks of every row as it draws.
    public struct QuestionTraits: Sendable, Equatable {
        public var difficulty: Difficulty
        public var canBeInterview: Bool
        /// It opens Learn and Interview, for a list's Learn & Interview filter.
        public var opensLessons = false
    }

    /// Every question's traits, read in one go. A list of thousands asks for each row on every drawing, so it must not read them one by one.
    public func questionTraits() -> [String: QuestionTraits] {
        guard let db = try? reader().database else { return [:] }
        var traits: [String: QuestionTraits] = [:]
        try? db.forEachRow("SELECT id, difficulty, status, modes FROM question") { row in
            let entry = CatalogEntry(id: row.text(0), title: "", difficulty: Self.difficulty(row.int(1)), topics: [], status: row.text(2), modes: Self.modes(bits: row.int(3)))
            traits[entry.id] = QuestionTraits(difficulty: entry.difficulty, canBeInterview: entry.supports(.interview),
                                              opensLessons: entry.supports(.learn) && entry.supports(.interview))
        }
        return traits
    }

    /// Every question's category, read in one go, for Home's count of what you have done in each.
    public func questionCategories() -> [String: String] {
        guard let db = try? reader().database else { return [:] }
        var categories: [String: String] = [:]
        try? db.forEachRow("SELECT id, category_id FROM question") { categories[$0.text(0)] = $0.text(1) }
        return categories
    }

    /// A whole track as a source for a list of your own: its questions under their topics, easiest first.
    public func trackSource(_ track: String) -> ListMaking.Source? {
        guard let db = try? reader().database, let catalogName = try? db.scalarText("SELECT name FROM track WHERE id = ?", [.text(track)]) else { return nil }
        let name = Self.shownTrackName(id: track, catalogName: catalogName)
        var groups: [CatalogLists.Group] = []
        let sql = """
            SELECT q.id, COALESCE(p.name, '') FROM question q LEFT JOIN topic p ON p.id = q.topic_id
            WHERE q.track_id = ? ORDER BY COALESCE(p.name, ''), q.difficulty, q.title COLLATE NOCASE
            """
        try? db.forEachRow(sql, [.text(track)]) { row in
            let topic = row.text(1), item = CatalogLists.Item(id: row.text(0))
            if groups.last?.name == topic { groups[groups.count - 1].items?.append(item) } else { groups.append(.init(name: topic, items: [item])) }
        }
        guard !groups.isEmpty else { return nil }
        // One unnamed topic is no section at all.
        if groups.count == 1, groups[0].name.isEmpty { return .init(name: name, items: groups[0].items ?? []) }
        return .init(name: name, groups: groups.map { $0.name.isEmpty ? .init(name: name, items: $0.items) : $0 })
    }

    public struct Track: Sendable, Equatable, Identifiable { public var id: String; public var name: String; public var categoryID: String; public var count: Int }

    public func tracks() -> [Track] {
        guard let db = try? reader().database else { return [] }
        return ((try? db.query("SELECT id, name, category_id, n FROM track ORDER BY sort, name")) ?? []).map {
            Track(id: $0[0].text ?? "", name: Self.shownTrackName(id: $0[0].text ?? "", catalogName: $0[1].text ?? ""), categoryID: $0[2].text ?? "", count: $0[3].int ?? 0)
        }
    }

    public func topicName(_ topic: String) -> String? {
        try? reader().database.scalarText("SELECT name FROM topic WHERE id = ?", [.text(topic)])
    }

    /// The taxonomy's name for each level band: `mid` is "Mid level".
    public func levelBandNames() -> [String: String] {
        guard let db = try? reader().database, db.tableExists("level_band") else { return [:] }
        var names: [String: String] = [:]
        try? db.forEachRow("SELECT id, name FROM level_band") { names[$0.text(0)] = $0.text(1) }
        return names
    }

    public func topicGroupName(_ topic: String) -> String? {
        guard let db = try? reader().database, let track = try? db.scalarText("SELECT track_id FROM topic WHERE id = ?", [.text(topic)]),
              let name = try? db.scalarText("SELECT name FROM track WHERE id = ?", [.text(track)]) else { return nil }
        return Self.shownTrackName(id: track, catalogName: name)
    }

    public struct CompanyRow: Sendable, Hashable, Identifiable {
        public var id: String
        public var name: String
        public var tier: Int
        public var reports: Int
        public var questions: Int
        public var times: Int
        public var lastOn: String?
    }

    /// Companies by tier and reports, narrowed by a search over names and aliases (prefix, as you type). `mostQuestionsFirst` is for a
    /// list that shows each row's question count, so a smaller number never sits above a bigger one.
    public func companies(search: String = "", limit: Int? = nil, mostQuestionsFirst: Bool = false) -> [CompanyRow] {
        guard let db = try? reader().database else { return [] }
        var args: [SQLValue] = []
        var filter = ""
        if let fts = Self.ftsQuery(search) {
            filter = "WHERE c.cid IN (SELECT rowid FROM company_fts WHERE company_fts MATCH ?)"
            args.append(.text(fts))
        }
        let sql = """
            SELECT c.id, c.name, COALESCE(s.tier, 9), COALESCE(s.reports, 0), COALESCE(s.questions, 0), COALESCE(s.times, 0), s.last_on
            FROM company c LEFT JOIN c_stats s ON s.cid = c.cid \(filter)
            ORDER BY \(mostQuestionsFirst ? "COALESCE(s.questions, 0) DESC" : "COALESCE(s.tier, 9)"), COALESCE(s.reports, 0) DESC, c.name COLLATE NOCASE\(limit.map { " LIMIT \($0)" } ?? "")
            """
        var rows: [CompanyRow] = []
        try? db.forEachRow(sql, args) { row in
            rows.append(CompanyRow(id: row.text(0), name: row.text(1), tier: row.int(2), reports: row.int(3), questions: row.int(4), times: row.int(5), lastOn: row.optionalText(6)))
        }
        return rows
    }

    public func company(id: String) -> CompanyRow? {
        guard let db = try? reader().database else { return nil }
        var found: CompanyRow?
        let sql = "SELECT c.id, c.name, COALESCE(s.tier, 9), COALESCE(s.reports, 0), COALESCE(s.questions, 0), COALESCE(s.times, 0), s.last_on FROM company c LEFT JOIN c_stats s ON s.cid = c.cid WHERE c.id = ?"
        try? db.forEachRow(sql, [.text(id)]) { row in
            found = CompanyRow(id: row.text(0), name: row.text(1), tier: row.int(2), reports: row.int(3), questions: row.int(4), times: row.int(5), lastOn: row.optionalText(6))
        }
        return found
    }

    public func companyName(_ id: String) -> String? {
        try? reader().database.scalarText("SELECT name FROM company WHERE id = ?", [.text(id)])
    }

    public func companyNames(_ ids: [String]) -> [String: String] {
        guard !ids.isEmpty, let db = try? reader().database else { return [:] }
        var names: [String: String] = [:]
        try? db.forEachRow("SELECT id, name FROM company WHERE \(Self.sqlText("id", ids))", ids.map { .text($0) }) { names[$0.text(0)] = $0.text(1) }
        return names
    }

    // MARK: Evidence on one question

    /// What the reports say about one question: counts, the months chart, and who asked it. No sentence from a report is here.
    public struct QuestionFacts: Sendable, Equatable {
        public var total = 0, last90d = 0, last6mo = 0, last12mo = 0
        /// Companies with reports. How many companies tag it is never read: no screen shows a count of tags.
        public var companyCount = 0
        public var lastOn: String?
        /// `YYYY-MM` and how many reports, oldest first.
        public var months: [(month: String, n: Int)] = []
        public var companies: [CompanyFact] = []
        public var isEmpty: Bool { total == 0 && companies.isEmpty }

        public static func == (a: QuestionFacts, b: QuestionFacts) -> Bool {
            a.total == b.total && a.last6mo == b.last6mo && a.companies == b.companies && a.months.map(\.month) == b.months.map(\.month) && a.months.map(\.n) == b.months.map(\.n)
        }
    }

    public struct CompanyFact: Sendable, Equatable, Identifiable {
        public var id: String
        public var name: String
        public var total: Int, last6mo: Int, last12mo: Int
        public var lastOn: String?
        /// A company known to ask it. It adds nothing to any count above.
        public var tagged: Bool
        public var tagBand: String?
        /// Reports in each month, from the question's sightings; empty when none are kept by month.
        public var months: [String: Int] = [:]
    }

    /// The names Explore shows for a question, as the catalog already has them joined. One indexed read, cheap enough for a row of a long list.
    public func topCompanies(of id: String) -> [String] {
        guard let db = try? reader().database, let text = try? db.scalar("SELECT s.top_companies FROM q_stats s JOIN question q ON q.rid = s.rid WHERE q.id = ?", [.text(id)]).text else { return [] }
        return text.isEmpty ? [] : text.components(separatedBy: ", ")
    }

    public func facts(for id: String) -> QuestionFacts? {
        guard let db = try? reader().database, let rid = rid(of: id) else { return nil }
        var facts = QuestionFacts()
        try? db.forEachRow("SELECT n_all, n_90d, n_6mo, n_12mo, companies, last_on, months FROM q_stats WHERE rid = ?", [.i(rid)]) { row in
            facts.total = row.int(0); facts.last90d = row.int(1); facts.last6mo = row.int(2); facts.last12mo = row.int(3)
            facts.companyCount = row.int(4); facts.lastOn = row.optionalText(5)
            facts.months = row.text(6).split(separator: ",").compactMap { part in
                let pair = part.split(separator: ":")
                return pair.count == 2 ? (String(pair[0]), Int(pair[1]) ?? 0) : nil
            }
        }
        let sql = "SELECT c.id, c.name, qc.n_all, qc.n_6mo, qc.n_12mo, qc.last_on, qc.tag, qc.tag_band FROM qc JOIN company c ON c.cid = qc.cid WHERE qc.rid = ? ORDER BY qc.score DESC, c.name"
        try? db.forEachRow(sql, [.i(rid)]) { row in
            facts.companies.append(CompanyFact(
                id: row.text(0), name: row.text(1), total: row.int(2), last6mo: row.int(3), last12mo: row.int(4), lastOn: row.optionalText(5),
                tagged: row.int(6) == 1, tagBand: row.optionalText(7)))
        }
        // Each company's months, counted from the sightings: the split the month marks on the Asked at tab are drawn from.
        var byCompany: [String: [String: Int]] = [:]
        let monthly = "SELECT c.id, substr(s.on_date, 1, 7), count(*) FROM sighting s JOIN company c ON c.cid = s.cid WHERE s.rid = ? GROUP BY s.cid, substr(s.on_date, 1, 7)"
        try? db.forEachRow(monthly, [.i(rid)]) { row in byCompany[row.text(0), default: [:]][row.text(1)] = row.int(2) }
        for index in facts.companies.indices { facts.companies[index].months = byCompany[facts.companies[index].id] ?? [:] }
        return facts
    }

    /// One report of a question: a month, or for a post a day.
    public struct SightingRow: Sendable, Equatable {
        public var company: String
        public var companyName: String
        public var on: String
        public var stage: String?, family: String?, band: String?
        /// The post it came from, if it came from one.
        public var postID: Int?
        public var variant: String?
        public var location: String?
        /// The post is in the catalog to be read: the feed keeps only the newest, and an older post's sightings stay.
        public var postKept = false
    }

    public func sightings(for id: String, limit: Int = 200) -> [SightingRow] {
        guard let db = try? reader().database, let rid = rid(of: id) else { return [] }
        var rows: [SightingRow] = []
        let kept = db.tableExists("post") ? "EXISTS (SELECT 1 FROM post p WHERE p.post_id = s.post_id)" : "0"
        let sql = "SELECT c.id, c.name, s.on_date, s.stage, s.family, s.band, s.post_id, s.variant, s.location, \(kept) FROM sighting s JOIN company c ON c.cid = s.cid WHERE s.rid = ? ORDER BY s.on_date DESC LIMIT ?"
        try? db.forEachRow(sql, [.i(rid), .i(limit)]) { row in
            rows.append(SightingRow(
                company: row.text(0), companyName: row.text(1), on: row.text(2), stage: row.optionalText(3), family: row.optionalText(4), band: row.optionalText(5),
                postID: row.optionalInt(6), variant: row.optionalText(7), location: row.optionalText(8), postKept: row.int(9) != 0))
        }
        return rows
    }

    /// A company's questions, most asked first, with how often.
    public func questions(of company: String, limit: Int = 500) -> [(id: String, times: Int, lastOn: String?, tagged: Bool)] {
        guard let db = try? reader().database else { return [] }
        var rows: [(String, Int, String?, Bool)] = []
        let sql = "SELECT q.id, qc.n_all, qc.last_on, qc.tag FROM qc JOIN question q ON q.rid = qc.rid WHERE qc.cid = (SELECT cid FROM company WHERE id = ?) ORDER BY qc.score DESC, q.title LIMIT ?"
        try? db.forEachRow(sql, [.text(company), .i(limit)]) { rows.append(($0.text(0), $0.int(1), $0.optionalText(2), $0.int(3) == 1)) }
        return rows.map { (id: $0.0, times: $0.1, lastOn: $0.2, tagged: $0.3) }
    }

    // MARK: Pages and dossiers

    /// The question's page as published, without hidden tests.
    public func page(id: String) -> Data? {
        guard let db = try? reader().database, let rid = rid(of: id) else { return nil }
        return (try? db.scalar("SELECT page FROM question_page WHERE rid = ?", [.i(rid)]))?.blob
    }

    /// The hash of the question's hidden tests in `core`, and their size on the wire; nil for a question with none.
    public func testsFile(id: String) -> (hash: String, bytes: Int)? {
        guard let db = try? reader().database else { return nil }
        var found: (String, Int)?
        try? db.forEachRow("SELECT tests_hash, tests_bytes FROM question WHERE id = ? AND tests_hash IS NOT NULL", [.text(id)]) { found = ($0.text(0), $0.int(1)) }
        return found.map { (hash: $0.0, bytes: $0.1) }
    }

    /// Every hidden-tests file the catalog names, for Download all.
    public func allTestsFiles() -> [(hash: String, bytes: Int)] {
        guard let db = try? reader().database else { return [] }
        var all: [(String, Int)] = []
        try? db.forEachRow("SELECT tests_hash, tests_bytes FROM question WHERE tests_hash IS NOT NULL") { all.append(($0.text(0), $0.int(1))) }
        return all.map { (hash: $0.0, bytes: $0.1) }
    }

    /// The hash of what a Codebase question holds back (`t/<held_hash>`), and its size on the wire; nil for every other question.
    /// Only the code that needs it loads the file: never the room's views before Finish, never the assistant.
    public func heldFile(id: String) -> (hash: String, bytes: Int)? {
        guard let db = try? reader().database else { return nil }
        var found: (String, Int)?
        try? db.forEachRow("SELECT held_hash, held_bytes FROM question WHERE id = ? AND held_hash IS NOT NULL", [.text(id)]) { found = ($0.text(0), $0.int(1)) }
        return found.map { (hash: $0.0, bytes: $0.1) }
    }

    /// A Codebase question from its page, with its hidden tests when they are given.
    public func codebaseQuestion(id: String, hiddenTests: Data?) throws -> CodebaseQuestion {
        guard let page = page(id: id) else { throw ProblemLibraryError.notFound(id: id) }
        do { return try CodebasePage.question(page: page, hiddenTests: hiddenTests) } catch {
            throw ProblemLibraryError.unreadable(file: id, reason: error.localizedDescription)
        }
    }

    /// The page with its hidden tests put back where the question file had them, ready for `CatalogQuestion`.
    public static func joined(page: Data, hiddenTests: Data?) throws -> Data {
        guard var object = try JSONSerialization.jsonObject(with: page) as? [String: Any] else { return page }
        // A page with tests carries the examples only; with no hidden tests on this Mac yet the question reads (and Run works on its
        // examples), and Submit says it needs one download.
        guard var tests = object["tests"] as? [String: Any] else { return page }
        tests["hidden"] = try hiddenTests.map { try JSONSerialization.jsonObject(with: $0) } ?? []
        object["tests"] = tests
        return try JSONSerialization.data(withJSONObject: object)
    }
}
