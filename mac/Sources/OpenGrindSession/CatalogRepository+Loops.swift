import Foundation
import OpenGrindData

/// What to expect at a company: its ladder, the Loop page for a role and level, and the lists made for
/// it. Every figure here is a count or a share of real reports; a contributed page carries none, and the rank score is never read.
extension CatalogRepository {
    /// One rung of a company's ladder: the role family and band it stands for, and what the company calls it.
    public struct Rung: Sendable, Equatable, Hashable, Identifiable {
        public var family: String
        public var band: String
        public var label: String
        public var id: String { family + "/" + band }
    }

    public struct Family: Sendable, Equatable, Hashable, Identifiable {
        public var id: String
        public var name: String
    }

    /// The role families a company has rungs or pages for, and each family's rungs from junior to senior.
    public func ladder(company: String) -> [(family: Family, rungs: [Rung])] {
        guard let db = try? reader().database, db.tableExists("ladder") else { return [] }
        var rows: [(Family, Rung)] = []
        let sql = """
            SELECT d.family, COALESCE(f.name, d.family), d.band, d.label FROM ladder d
            LEFT JOIN role_family f ON f.id = d.family LEFT JOIN level_band b ON b.id = d.band
            WHERE d.cid = (SELECT cid FROM company WHERE id = ?) ORDER BY COALESCE(f.sort, 99), COALESCE(b.sort, 99)
            """
        try? db.forEachRow(sql, [.text(company)]) { row in
            rows.append((Family(id: row.text(0), name: row.text(1)), Rung(family: row.text(0), band: row.text(2), label: row.text(3))))
        }
        // A family with Loop pages but no ladder rows still gets a place, its levels named by the taxonomy.
        let paged = """
            SELECT DISTINCT l.family, COALESCE(f.name, l.family), l.band, COALESCE(b.name, l.band) FROM loop l
            LEFT JOIN role_family f ON f.id = l.family LEFT JOIN level_band b ON b.id = l.band
            WHERE l.cid = (SELECT cid FROM company WHERE id = ?) AND l.family IS NOT NULL ORDER BY COALESCE(f.sort, 99), COALESCE(b.sort, 99)
            """
        let laddered = Set(rows.map { $0.0.id })
        var extra: [(Family, Rung?)] = []
        try? db.forEachRow(paged, [.text(company)]) { row in
            guard !laddered.contains(row.text(0)) else { return }
            let family = Family(id: row.text(0), name: row.text(1))
            extra.append((family, row.optionalText(2).map { Rung(family: family.id, band: $0, label: row.text(3)) }))
        }
        var order: [Family] = []
        var rungs: [String: [Rung]] = [:]
        for (family, rung) in rows.map({ ($0.0, Optional($0.1)) }) + extra {
            if rungs[family.id] == nil { order.append(family); rungs[family.id] = [] }
            if let rung, !(rungs[family.id] ?? []).contains(rung) { rungs[family.id, default: []].append(rung) }
        }
        return order.map { (family: $0, rungs: rungs[$0.id] ?? []) }
    }

    /// A Loop page as the screen shows it.
    public struct LoopPage: Sendable, Equatable {
        public enum Basis: String, Sendable { case reports, contributed }
        public enum Scope: String, Sendable { case level, family, company }

        public var family: String?
        public var band: String?
        public var basis: Basis
        public var label: String
        /// Reports behind the figures, all time and recent; nil on a contributed page.
        public var reports: Int?
        public var recentReports: Int?
        /// True below the solid tier (fewer than 20 reports).
        public var isEarly: Bool
        /// "Usually N rounds", when at least 5 whole loops say so.
        public var rounds: Double?
        /// What the figures come from: this level, the family's every level, or the whole company.
        public var scope: Scope
        public var changedOn: String
        public var stages: [Stage]
        public var themes: [Theme]
        /// The figures come from more than the level asked for: another key's page (the family's, the company's), or the
        /// level's own row widened because it had too few whole loops (its `scope`).
        public var isWider = false

        public struct Stage: Sendable, Equatable, Identifiable {
            public var id: String
            public var name: String
            public var rounds: [Round]
        }

        public struct Round: Sendable, Equatable, Identifiable {
            public var kind: String
            public var kindName: String
            public var category: String?
            public var perLoop: Double?
            public var also: [String]
            /// Rounds people named: bar raiser, hiring manager. A count only on a counted page.
            public var named: [(name: String, n: Int?)]
            public var questions: [Question]
            public var id: String { kind }

            public static func == (a: Round, b: Round) -> Bool {
                a.kind == b.kind && a.perLoop == b.perLoop && a.questions == b.questions && a.named.map(\.name) == b.named.map(\.name)
            }
        }

        public struct Question: Sendable, Equatable, Identifiable {
            public var id: String
            public var title: String
            public var level: Int
            public var category: String
        }

        public struct Theme: Sendable, Equatable, Identifiable {
            public var id: String
            public var name: String
            public var n: Int
        }
    }

    /// A round's kind in the category names the app uses. The catalog names the kinds itself.
    static func roundKindName(id: String, catalogName: String) -> String {
        switch id {
        case "dsa", "system-design", "fundamentals": HomeFile.shared.name(ofCategory: id)
        case "lld": HomeFile.shared.name(ofCategory: "build")
        default: catalogName
        }
    }

    /// A track in the category name the app uses: Low-level design's only track is the whole category, written another way in the taxonomy.
    public static func shownTrackName(id: String, catalogName: String) -> String { id == "lld" ? HomeFile.shared.name(ofCategory: "build") : catalogName }

    /// The page for a role and level: the level's own, else the family's, else the company's. Computed beats
    /// contributed at the same key; nothing is borrowed from another company.
    public func loopPage(company: String, family: String?, band: String?) -> LoopPage? {
        guard let db = try? reader().database, db.tableExists("loop") else { return nil }
        var candidates: [(id: Int, family: String?, band: String?, basis: String)] = []
        let sql = "SELECT loop_id, family, band, basis FROM loop WHERE cid = (SELECT cid FROM company WHERE id = ?)"
        try? db.forEachRow(sql, [.text(company)]) { candidates.append(($0.int(0), $0.optionalText(1), $0.optionalText(2), $0.text(3))) }
        let keys: [(String?, String?)] = [(family, band), (family, nil), (nil, nil)].filter { key in key.0 != nil || key.1 == nil }
        for (index, key) in keys.enumerated() where index == 0 || key != keys[index - 1] {
            let here = candidates.filter { $0.family == key.0 && $0.band == key.1 }
            if let pick = here.first(where: { $0.basis == "reports" }) ?? here.first, var page = loopPage(id: pick.id, db: db) {
                let otherKey = key.0 != family || key.1 != band
                // A level's own row may carry its family's or company's figures (too few whole loops at the level).
                let widenedScope = (band != nil && page.scope != .level) || (family != nil && band == nil && page.scope == .company)
                page.isWider = otherKey || widenedScope
                return page
            }
        }
        return nil
    }

    func loopPage(id: Int, db: SQLiteDatabase) -> LoopPage? {
        var page: LoopPage?
        try? db.forEachRow("SELECT family, band, basis, label, n_reports, n_recent, confidence, rounds, scope, changed_on FROM loop WHERE loop_id = ?", [.i(id)]) { row in
            page = LoopPage(
                family: row.optionalText(0), band: row.optionalText(1), basis: LoopPage.Basis(rawValue: row.text(2)) ?? .contributed,
                label: row.text(3), reports: row.optionalInt(4), recentReports: row.optionalInt(5), isEarly: row.optionalInt(6) == 1,
                rounds: row.value(7).real, scope: LoopPage.Scope(rawValue: row.text(8)) ?? .level,
                changedOn: row.text(9), stages: [], themes: [])
        }
        guard var page else { return nil }
        var questions: [String: [LoopPage.Question]] = [:]
        let questionSQL = """
            SELECT lq.stage, lq.kind, q.id, q.title, q.difficulty, q.category_id FROM loop_question lq JOIN question q ON q.rid = lq.rid
            WHERE lq.loop_id = ? ORDER BY COALESCE(lq.n, 0) DESC, q.title COLLATE NOCASE
            """
        try? db.forEachRow(questionSQL, [.i(id)]) { row in
            questions[row.text(0) + "/" + row.text(1), default: []].append(.init(id: row.text(2), title: row.text(3), level: row.int(4), category: row.text(5)))
        }
        var kindNames: [String: (String, String?)] = [:]
        try? db.forEachRow("SELECT id, name, category_id FROM round_kind") { kindNames[$0.text(0)] = (Self.roundKindName(id: $0.text(0), catalogName: $0.text(1)), $0.optionalText(2)) }
        var namedRounds: [String: String] = [:]
        try? db.forEachRow("SELECT id, name FROM named_round") { namedRounds[$0.text(0)] = $0.text(1) }
        var rounds: [String: [LoopPage.Round]] = [:]
        try? db.forEachRow("SELECT stage, kind, per_loop, also, named FROM loop_round WHERE loop_id = ? ORDER BY stage, pos", [.i(id)]) { row in
            let stage = row.text(0), kind = row.text(1)
            let also = (try? JSONSerialization.jsonObject(with: Data(row.text(3).utf8))) as? [String] ?? []
            let named = ((try? JSONSerialization.jsonObject(with: Data(row.text(4).utf8))) as? [[String: Any]] ?? []).compactMap { item -> (String, Int?)? in
                guard let id = item["id"] as? String else { return nil }
                return (namedRounds[id] ?? id, item["n"] as? Int)
            }
            rounds[stage, default: []].append(.init(
                kind: kind, kindName: kindNames[kind]?.0 ?? kind, category: kindNames[kind]?.1, perLoop: row.value(2).real,
                also: also.map { kindNames[$0]?.0 ?? $0 }, named: named.map { (name: $0.0, n: $0.1) }, questions: questions[stage + "/" + kind] ?? []))
        }
        try? db.forEachRow("SELECT s.stage, COALESCE(t.name, s.stage) FROM loop_stage s LEFT JOIN stage t ON t.id = s.stage WHERE s.loop_id = ? ORDER BY s.pos", [.i(id)]) { row in
            page.stages.append(.init(id: row.text(0), name: row.text(1), rounds: rounds[row.text(0)] ?? []))
        }
        try? db.forEachRow("SELECT t.theme_id, COALESCE(h.name, t.theme_id), t.n FROM loop_theme t LEFT JOIN theme h ON h.id = t.theme_id WHERE t.loop_id = ? ORDER BY t.n DESC", [.i(id)]) { row in
            page.themes.append(.init(id: row.text(0), name: row.text(1), n: row.int(2)))
        }
        return page
    }

    /// One question linked to a company, by its reports, a tag, or both.
    public struct CompanyQuestion: Sendable, Equatable, Identifiable {
        public var id: String
        public var title: String
        public var level: Int
        public var category: String
        public var reports: Int
        /// Reports at the level asked for, when the list is the level's.
        public var levelReports: Int?
        public var lastOn: String?
        public var tagged: Bool
        public var tagWindow: String?
        public var tagBand: String?
        public var status: QuestionStatus
        /// How it is answered (`question.answer`), which with the category says whose page it opens on.
        public var answer = ""
        /// The family of room it belongs in, as `CatalogEntry.domain`.
        public var domain: String { CatalogRepository.domain(category: category, answer: answer) }
    }

    /// A company's questions in one category, the likeliest to come up first (the rank sorts and is never shown). With a family
    /// and band that reports name, the level's own questions (`qc_level`), the likeliest there first; otherwise every one the
    /// company is linked to. `atLevel` says which. One read down an index, so a company linked to thousands reads only what shows.
    public func companyQuestions(company: String, category: String, family: String? = nil, band: String? = nil, limit: Int? = 25)
        -> (rows: [CompanyQuestion], atLevel: Bool)
    {
        guard let reader = try? reader(), let cid = try? reader.database.scalar("SELECT cid FROM company WHERE id = ?", [.text(company)]).int
        else { return ([], false) }
        let db = reader.database
        let status = reader.hasUser ? "COALESCE(us.status, 0)" : "0"
        let join = reader.hasUser ? "LEFT JOIN u.question_status us ON us.question_id = q.id" : ""
        let cap = limit.map { " LIMIT \($0)" } ?? ""
        var atLevel = false
        if let family, let band, db.tableExists("qc_level"),
           (try? db.scalarInt("SELECT count(*) FROM qc_level WHERE cid = ? AND family = ? AND band = ?", [.i(cid), .text(family), .text(band)])) ?? 0 > 0 {
            atLevel = true
        }
        let sql = atLevel
            ? """
              SELECT q.id, q.title, q.difficulty, q.category_id, COALESCE(qc.n_all, 0), qc.last_on, COALESCE(qc.tag, 0), qc.tag_window, qc.tag_band, \(status), l.n, q.answer
              FROM qc_level l JOIN question q ON q.rid = l.rid LEFT JOIN qc ON qc.cid = l.cid AND qc.rid = l.rid \(join)
              WHERE l.cid = ? AND l.family = ? AND l.band = ? AND q.category_id = ? ORDER BY l.score DESC, q.title\(cap)
              """
            : """
              SELECT q.id, q.title, q.difficulty, q.category_id, qc.n_all, qc.last_on, qc.tag, qc.tag_window, qc.tag_band, \(status), NULL, q.answer
              FROM qc JOIN question q ON q.rid = qc.rid \(join)
              WHERE qc.cid = ? AND q.category_id = ? ORDER BY qc.score DESC, q.title\(cap)
              """
        let args: [SQLValue] = atLevel ? [.i(cid), .text(family ?? ""), .text(band ?? ""), .text(category)] : [.i(cid), .text(category)]
        var rows: [CompanyQuestion] = []
        try? db.forEachRow(sql, args) { row in
            rows.append(.init(id: row.text(0), title: row.text(1), level: row.int(2), category: row.text(3), reports: row.int(4),
                              levelReports: row.optionalInt(10), lastOn: row.optionalText(5), tagged: row.int(6) == 1, tagWindow: row.optionalText(7),
                              tagBand: row.optionalText(8), status: Self.statuses[max(0, min(3, row.int(9)))], answer: row.text(11)))
        }
        return (rows, atLevel)
    }

    /// How many questions a company is linked to in each category, for "Show all": the level's own when reports name it, as
    /// `companyQuestions` lists them, else every one linked by reports or tags.
    public func companyQuestionCounts(company: String, family: String? = nil, band: String? = nil) -> [String: Int] {
        guard let db = try? reader().database else { return [:] }
        var counts: [String: Int] = [:]
        if let family, let band, db.tableExists("qc_level") {
            let sql = """
                SELECT q.category_id, count(*) FROM qc_level l JOIN question q ON q.rid = l.rid
                WHERE l.cid = (SELECT cid FROM company WHERE id = ?) AND l.family = ? AND l.band = ? GROUP BY q.category_id
                """
            try? db.forEachRow(sql, [.text(company), .text(family), .text(band)]) { counts[$0.text(0)] = $0.int(1) }
            if !counts.isEmpty { return counts }
        }
        let sql = "SELECT q.category_id, count(*) FROM qc JOIN question q ON q.rid = qc.rid WHERE qc.cid = (SELECT cid FROM company WHERE id = ?) GROUP BY q.category_id"
        try? db.forEachRow(sql, [.text(company)]) { counts[$0.text(0)] = $0.int(1) }
        return counts
    }
}
