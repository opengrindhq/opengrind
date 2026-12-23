import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier

extension CatalogRepository {
    // MARK: Lists

    static func listKind(_ kind: String) -> CatalogLists.Kind {
        switch kind {
        case "company": .company
        case "loop-plan": .plan
        case "category": .classic
        default: .path
        }
    }

    /// The lists in the `lists` shard, without their items.
    public func lists() -> [CatalogLists.List] {
        guard let db = try? reader().database, db.tableExists("list") else { return [] }
        var lists: [CatalogLists.List] = []
        try? db.forEachRow("SELECT id, name, kind, description, category_id FROM list ORDER BY kind, name COLLATE NOCASE") { row in
            let shown = Self.shownList(id: row.text(0), name: row.text(1), description: row.text(3))
            lists.append(.init(id: row.text(0), name: shown.name, kind: Self.listKind(row.text(2)), description: shown.about, category: row.optionalText(4)))
        }
        return lists

    }

    /// A catalog list's name and what its page says, in the app's words (`HomeFile.lists`).
    static func shownList(id: String, name: String, description: String) -> (name: String, about: String) {
        (HomeFile.shared.name(ofList: id, catalogName: name), HomeFile.shared.lists[id]?.about ?? description)
    }

    /// The company a company list was built for, and how many questions it holds.
    func companyRule(listID: String) -> CatalogLists.Rule? {
        guard let db = try? reader().database, db.tableExists("list"),
              let row = try? db.query("SELECT c.id, l.n FROM list l JOIN company c ON c.cid = l.cid WHERE l.id = ? AND l.kind = 'company'", [.text(listID)]).first,
              let company = row[0].text
        else { return nil }
        return CatalogLists.Rule(company: company, window: EvidenceWindow.months12.rawValue, size: row[1].int ?? 0, groupBy: nil)
    }

    /// The lists (not yours) that hold a question, with the group it sits in.
    public func lists(containing question: String) -> [(listID: String, group: String?)] {
        guard let db = try? reader().database, db.tableExists("list_item") else { return [] }
        var found: [(String, String?)] = []
        let sql = "SELECT l.id, g.name FROM list_item i JOIN list l ON l.lid = i.lid JOIN question q ON q.rid = i.rid LEFT JOIN list_group g ON g.gid = i.gid WHERE q.id = ? ORDER BY l.name"
        try? db.forEachRow(sql, [.text(question)]) { found.append(($0.text(0), $0.optionalText(1))) }
        return found.map { (listID: $0.0, group: $0.1) }
    }

    /// A list with its groups and items (question ids, with their tier).
    public func list(id: String) -> CatalogLists.List? {
        guard let db = try? reader().database, db.tableExists("list"), let head = try? db.query("SELECT lid, id, name, kind, description, category_id FROM list WHERE id = ?", [.text(id)]).first,
              let lid = head[0].int
        else { return nil }
        var groups: [Int: (name: String, parent: Int?, pos: Int)] = [:]
        try? db.forEachRow("SELECT gid, parent, pos, name FROM list_group WHERE lid = ?", [.i(lid)]) { groups[$0.int(0)] = ($0.text(3), $0.optionalInt(1), $0.int(2)) }
        var itemsByGroup: [Int?: [CatalogLists.Item]] = [:]
        let sql = "SELECT q.id, i.gid, i.tier FROM list_item i JOIN question q ON q.rid = i.rid WHERE i.lid = ? ORDER BY i.pos"
        try? db.forEachRow(sql, [.i(lid)]) { row in
            itemsByGroup[row.optionalInt(1), default: []].append(.init(id: row.text(0), tier: row.int(2) == 2 ? .stretch : nil))
        }
        func build(parent: Int?) -> [CatalogLists.Group] {
            groups.filter { $0.value.parent == parent }.sorted { $0.value.pos < $1.value.pos }.map { gid, value in
                let children = build(parent: gid)
                return CatalogLists.Group(name: value.name, items: itemsByGroup[gid], groups: children.isEmpty ? nil : children)
            }
        }
        let top = build(parent: nil)
        let shown = Self.shownList(id: id, name: head[2].text ?? id, description: head[4].text ?? "")
        return CatalogLists.List(
            id: head[1].text ?? id, name: shown.name, kind: Self.listKind(head[3].text ?? ""), description: shown.about,
            groups: top.isEmpty ? nil : top, items: itemsByGroup[nil], rule: companyRule(listID: id), category: head[5].text)
    }

    /// A company list's members as of its last build, with how often each was asked, and what changed.
    public func companyMembers(listID: String) -> CompanyListMembers? {
        guard let db = try? reader().database, db.tableExists("list"), let head = try? db.query("SELECT lid, cid, built_on FROM list WHERE id = ?", [.text(listID)]).first,
              let lid = head[0].int
        else { return nil }
        let cid = head[1].int
        var items: [CompanyListMembers.Member] = []
        let sql = """
            SELECT q.id, COALESCE(qc.n_all, 0), g.name FROM list_item i JOIN question q ON q.rid = i.rid
            LEFT JOIN qc ON qc.rid = i.rid AND qc.cid = ? LEFT JOIN list_group g ON g.gid = i.gid WHERE i.lid = ? ORDER BY i.pos
            """
        try? db.forEachRow(sql, [.i(cid), .i(lid)]) { items.append(.init(id: $0.text(0), times: $0.int(1), group: $0.optionalText(2))) }
        var added: [String] = [], dropped: [String] = []
        try? db.forEachRow("SELECT q.id, c.change FROM list_change c JOIN question q ON q.rid = c.rid WHERE c.lid = ? ORDER BY c.on_date", [.i(lid)]) { row in
            if row.text(1) == "add" { added.append(row.text(0)) } else { dropped.append(row.text(0)) }
        }
        return CompanyListMembers(builtAt: head[2].text.flatMap(EvidenceDate.parse), items: items, added: added.isEmpty ? nil : added, dropped: dropped.isEmpty ? nil : dropped)
    }

    /// The company list for a company, when there is one.
    public func companyList(for company: String) -> String? {
        guard let db = try? reader().database, db.tableExists("list") else { return nil }
        return try? db.scalarText("SELECT l.id FROM list l JOIN company c ON c.cid = l.cid WHERE c.id = ? AND l.kind = 'company' ORDER BY l.n DESC LIMIT 1", [.text(company)])
    }

    // MARK: Feed

    /// The newest community posts (the feed shard keeps 300), as the screens show them.
    public func posts(limit: Int = 300) -> [Experience] {
        guard let db = try? reader().database, db.tableExists("post") else { return [] }
        var posts: [Experience] = []
        try? db.forEachRow("\(Self.postSelect) ORDER BY p.posted_at DESC, p.post_id DESC LIMIT ?", [.i(limit)]) { posts.append(Self.post($0)) }
        for index in posts.indices { posts[index].rounds = rounds(of: posts[index].id, in: db) }
        return posts
    }

    /// A company's posts, newest first. The feed holds only the newest few hundred of all companies; a company's page reads its own.
    public func posts(company: String, limit: Int) -> [Experience] {
        guard let db = try? reader().database, db.tableExists("post") else { return [] }
        var posts: [Experience] = []
        try? db.forEachRow("\(Self.postSelect) WHERE c.id = ? ORDER BY p.posted_at DESC, p.post_id DESC LIMIT ?", [.text(company), .i(limit)]) { posts.append(Self.post($0)) }
        for index in posts.indices { posts[index].rounds = rounds(of: posts[index].id, in: db) }
        return posts
    }

    public func postCount(company: String) -> Int {
        guard let db = try? reader().database, db.tableExists("post") else { return 0 }
        return (try? db.scalarInt("SELECT count(*) FROM post WHERE cid = (SELECT cid FROM company WHERE id = ?)", [.text(company)])) ?? 0
    }

    /// One post, read on its own: a sighting may point at any post the catalog keeps, not only those the feed lists.
    public func post(id: Int) -> Experience? {
        guard let db = try? reader().database, db.tableExists("post") else { return nil }
        var found: Experience?
        try? db.forEachRow("\(Self.postSelect) WHERE p.post_id = ?", [.i(id)]) { found = Self.post($0) }
        found?.rounds = rounds(of: id, in: db)
        return found
    }

    private static let postSelect = "SELECT p.post_id, COALESCE(c.id, ''), p.role, p.level, p.location, p.on_date, p.outcome, p.notes, p.name, p.helpful, p.posted_at FROM post p LEFT JOIN company c ON c.cid = p.cid"

    private static func post(_ row: SQLRow) -> Experience {
        let on = row.optionalText(5) ?? ""
        return Experience(
            id: row.int(0), company: row.text(1), role: row.optionalText(2), level: row.optionalText(3), location: row.optionalText(4),
            date: EvidenceDate.parse(on) ?? Date(timeIntervalSince1970: 0), precision: on.count > 7 ? "day" : "month", outcome: row.optionalText(6),
            notes: row.optionalText(7), name: row.optionalText(8), helpful: row.int(9), postedAt: EvidenceDate.parse(row.text(10)) ?? Date(), rounds: [])
    }

    private func rounds(of post: Int, in db: SQLiteDatabase) -> [Experience.Round] {
        var rounds: [Experience.Round] = []
        try? db.forEachRow("SELECT pos, stage, kind, minutes, notes FROM post_round WHERE post_id = ? ORDER BY pos", [.i(post)]) { row in
            let stage = row.optionalText(1), kind = row.optionalText(2) ?? ""
            rounds.append(.init(
                position: row.int(0) + 1, kind: PostBody.legacyKind(stage: stage ?? "", kind: kind), minutes: row.optionalInt(3), notes: row.optionalText(4),
                stage: stage?.isEmpty == false ? stage : nil, category: RoundWords.category(forKind: kind)))
        }
        let sql = "SELECT pq.pos, q.id, pq.title, pq.variant FROM post_question pq LEFT JOIN question q ON q.rid = pq.rid WHERE pq.post_id = ? ORDER BY pq.pos, pq.seq"
        try? db.forEachRow(sql, [.i(post)]) { row in
            let ref = Experience.QuestionRef(id: row.optionalText(1), title: row.optionalText(2), variant: row.optionalText(3))
            if let at = rounds.firstIndex(where: { $0.position == row.int(0) + 1 }) { rounds[at].questions.append(ref) }
        }
        return rounds
    }

    // MARK: System design

    /// The design questions as the System Design list shows them: one row each, grouped by track and topic.
    public func systemDesignListings() -> [SystemDesignListing] {
        guard let db = try? reader().database else { return [] }
        var rows: [SystemDesignListing] = []
        let sql = """
            SELECT q.id, q.title, q.known_as, q.track_id, q.topic_id, q.difficulty, q.modes,
              COALESCE(json_type(p.page, '$.solution'), 'null') <> 'null'
            FROM question q LEFT JOIN question_page p ON p.rid = q.rid WHERE q.answer = 'design' OR q.category_id = 'system-design'
            ORDER BY q.difficulty, q.title COLLATE NOCASE
            """
        try? db.forEachRow(sql) { row in
            let level = [SystemDesignDifficulty.easy, .medium, .hard, .expert][max(0, min(3, row.int(5) - 1))]
            let bits = row.int(6)
            rows.append(SystemDesignListing(
                id: row.text(0), title: row.text(1), knownAs: row.text(2).split(separator: "\n").map(String.init), track: row.text(3), category: row.text(4),
                difficulty: level, hasSolution: row.int(7) == 1, modes: (bits & 2 != 0 ? ["learn"] : []) + (bits & 4 != 0 ? ["interview"] : [])))
        }
        return rows
    }
}

extension CatalogRepository {
    /// System Design's tracks (with their topics as categories) and its listing, as the screens expect them.
    public func systemDesignIndex() -> SystemDesignIndex {
        let listings = systemDesignListings()
        guard let db = try? reader().database else { return SystemDesignIndex(tracks: [:], questions: listings) }
        var tracks: [String: SystemDesignIndex.Track] = [:]
        for track in Set(listings.map(\.track)) {
            let name = (try? db.scalarText("SELECT name FROM track WHERE id = ?", [.text(track)])) ?? track
            var categories: [String: String] = [:]
            try? db.forEachRow("SELECT id, name FROM topic WHERE track_id = ?", [.text(track)]) { categories[$0.text(0)] = $0.text(1) }
            tracks[track] = SystemDesignIndex.Track(name: name, categories: categories)
        }
        return SystemDesignIndex(tracks: tracks, questions: listings)
    }

    /// A design question's page, decoded.
    public func systemDesignQuestion(id: String) throws -> SystemDesignQuestion {
        guard let page = page(id: id) else { throw ProblemLibraryError.notFound(id: id) }
        do { return try JSONDecoder().decode(SystemDesignQuestion.self, from: page) } catch {
            throw ProblemLibraryError.unreadable(file: id, reason: error.localizedDescription)
        }
    }

    /// A coding or SQL question as published, with its hidden tests put back when they are given.
    public func catalogQuestion(id: String, hiddenTests: Data?) throws -> CatalogQuestion {
        guard let page = page(id: id) else { throw ProblemLibraryError.notFound(id: id) }
        do { return try CatalogQuestion.decode(Self.joined(page: page, hiddenTests: hiddenTests)) } catch {
            throw ProblemLibraryError.unreadable(file: id, reason: error.localizedDescription)
        }
    }
}
