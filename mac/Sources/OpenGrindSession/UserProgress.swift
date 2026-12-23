import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier

public enum UserProgressError: Error, LocalizedError, Sendable, Equatable {
    /// user.db can't be written (a newer app made it, an upgrade failed, no room): saving waits.
    case savingPaused
    case unsavable(String)

    public var errorDescription: String? {
        switch self {
        case .savingPaused: "Saving is paused: your progress file can't be written right now."
        case .unsavable(let what): "Couldn't save \(what)."
        }
    }
}

/// `LocalProgress` kept in user.db: the same value the screens already hold, saved table by table.
/// A save writes only the tables that changed, in one transaction. When user.db can't be written (a newer app made it, an upgrade
/// failed), saving waits and the screens go on with what is in memory.
public final class UserProgressStore: @unchecked Sendable {
    public let user: UserStore
    public init(user: UserStore) { self.user = user }

    public var canSave: Bool { user.canWrite }

    // MARK: Load

    /// What user.db holds. A table that can't be read leaves its part empty and the rest as it was.
    public func load() -> LocalProgress {
        var progress = LocalProgress()
        guard let db = user.database else { return progress }
        func read(_ name: String, _ body: () throws -> Void) {
            do { try body() } catch { Self.log("\(name): \(error.localizedDescription)") }
        }
        read("mark") {
            try db.forEachRow("SELECT question_id, status, at FROM mark") { row in
                guard let status = QuestionStatus(rawValue: row.text(1)) else { return }
                progress.marks[row.text(0)] = .init(status: status, at: UserTime.date(row.text(2)) ?? Date())
            }
        }
        read("my_list") { progress.myLists = try Self.loadLists(db) }
        read("pinned_list") {
            progress.pinnedLists = try db.query("SELECT list_id FROM pinned_list ORDER BY pos").compactMap { $0[0].text }
        }
        read("follow") { progress.pinnedCompanies = try db.query("SELECT company_id FROM follow ORDER BY company_id").compactMap { $0[0].text } }
        read("saved_post") {
            try db.forEachRow("SELECT post_id, saved, helpful, flagged FROM saved_post ORDER BY post_id") { row in
                if row.int(1) != 0 { progress.savedExperiences.append(row.int(0)) }
                if row.int(2) != 0 { progress.helpfulExperiences.append(row.int(0)) }
                if row.int(3) != 0 { progress.reportedExperiences.append(row.int(0)) }
            }
        }
        read("my_post") { progress.myPosts = try Self.loadPosts(db) }
        read("my_tap") {
            try db.forEachRow("SELECT question_id, company_id, month, stage, at FROM my_tap ORDER BY at, question_id") { row in
                progress.taps.append(.init(
                    question: row.text(0), company: row.text(1), month: row.text(2), round: row.optionalText(3),
                    at: UserTime.date(row.text(4)) ?? Date()))
            }
        }
        read("draft") {
            if let body = try db.scalarText("SELECT body FROM draft WHERE id = 1"), let data = body.data(using: .utf8) {
                progress.draft = try? Self.decoder.decode(ShareDraft.self, from: data)
            }
        }
        read("goal") {
            // `active_list` is the goal's list. With no goal it is the list you last worked in, which is also what an older
            // app's active list becomes.
            if let row = try db.query("SELECT company_id, target_on, active_list, title, family, band FROM goal WHERE id = 1").first {
                if row[0].text != nil || row[1].text != nil || row[3].text != nil {
                    progress.goal = .init(
                        title: row[3].text ?? "", date: row[1].text.flatMap { Self.day($0) }, company: row[0].text,
                        family: row[4].text, band: row[5].text, list: row[2].text)
                } else {
                    progress.lastList = row[2].text
                }
            }
        }
        return progress
    }

    // MARK: Save

    /// Writes what differs between `old` and `new`. Does nothing, and says so, when saving is paused.
    @discardableResult
    public func save(_ new: LocalProgress, replacing old: LocalProgress) throws -> Bool {
        guard user.canWrite, let db = user.database else { return false }
        try db.transaction { try Self.write(new, replacing: old, in: db) }
        return true
    }

    /// The writes of `save`, on any connection: the importer uses it on a file that isn't live yet.
    static func write(_ new: LocalProgress, replacing old: LocalProgress, in db: SQLiteDatabase) throws {
        do {
            if new.marks != old.marks { try Self.saveMarks(new.marks, in: db) }
            if new.myLists != old.myLists { try Self.saveLists(new.myLists, in: db) }
            if new.pinnedLists != old.pinnedLists {
                try db.execute("DELETE FROM pinned_list")
                for (pos, id) in new.pinnedLists.enumerated() where pos >= 0 {
                    try db.execute("INSERT OR IGNORE INTO pinned_list VALUES (?, ?)", [.t(id), .i(pos)])
                }
            }
            if new.pinnedCompanies != old.pinnedCompanies {
                try db.execute("DELETE FROM follow")
                for id in new.pinnedCompanies { try db.execute("INSERT OR IGNORE INTO follow VALUES (?)", [.t(id)]) }
            }
            if new.savedExperiences != old.savedExperiences || new.helpfulExperiences != old.helpfulExperiences
                || new.reportedExperiences != old.reportedExperiences
            {
                try db.execute("DELETE FROM saved_post")
                let ids = Set(new.savedExperiences).union(new.helpfulExperiences).union(new.reportedExperiences)
                for id in ids.sorted() {
                    try db.execute("INSERT INTO saved_post VALUES (?, ?, ?, ?)", [
                        .i(id), .b(new.savedExperiences.contains(id)), .b(new.helpfulExperiences.contains(id)), .b(new.reportedExperiences.contains(id)),
                    ])
                }
            }
            if new.myPosts != old.myPosts { try Self.savePosts(new.myPosts, in: db) }
            if new.taps != old.taps { try Self.saveTaps(new.taps, in: db) }
            if new.draft != old.draft {
                if let draft = new.draft, let data = try? Self.encoder.encode(draft) {
                    try db.execute("INSERT INTO draft VALUES (1, ?) ON CONFLICT(id) DO UPDATE SET body = excluded.body", [.text(String(decoding: data, as: UTF8.self))])
                } else {
                    try db.execute("DELETE FROM draft")
                }
            }
            let list = Self.goalRowList(new)
            if new.goal != old.goal || list != Self.goalRowList(old) {
                if new.goal == nil, list == nil {
                    try db.execute("DELETE FROM goal")
                } else {
                    try db.execute("""
                        INSERT INTO goal (id, company_id, family, band, target_on, active_list, title) VALUES (1, ?, ?, ?, ?, ?, ?)
                        ON CONFLICT(id) DO UPDATE SET company_id = excluded.company_id, family = excluded.family, band = excluded.band,
                          target_on = excluded.target_on, active_list = excluded.active_list, title = excluded.title
                        """, [.t(new.goal?.company), .t(new.goal?.family), .t(new.goal?.band), .t(new.goal?.date.map { Self.dayString($0) }), .t(list), .t(new.goal?.title)])
                }
            }
        }
    }

    /// What the goal row's `active_list` holds: the goal's list, or with no goal the list you last worked in.
    private static func goalRowList(_ progress: LocalProgress) -> String? {
        progress.goal != nil ? progress.goal?.list : progress.lastList
    }

    // MARK: Status and attempts

    /// What each question's status is, as `question_status` last stored it. Explore filters by it without reading History.
    public func statuses() -> [String: QuestionStatus] {
        guard let db = user.database else { return [:] }
        var result: [String: QuestionStatus] = [:]
        try? db.forEachRow("SELECT question_id, status FROM question_status") { row in
            result[row.text(0)] = [QuestionStatus.none, .attempted, .solvedWithHelp, .solved][max(0, min(3, row.int(1)))]
        }
        return result
    }

    /// Keeps `question_status` current for one question.
    public func setStatus(_ status: QuestionStatus, lastSolved: Date?, for question: String) {
        guard user.canWrite, let db = user.database else { return }
        let rank = [QuestionStatus.none: 0, .attempted: 1, .solvedWithHelp: 2, .solved: 3][status] ?? 0
        try? db.execute("""
            INSERT INTO question_status VALUES (?, ?, ?) ON CONFLICT(question_id) DO UPDATE SET status = excluded.status, last_solved = excluded.last_solved
            """, [.t(question), .i(rank), .t(lastSolved.map(UserTime.string))])
    }

    /// Makes `question_status` say what History and the marks say, for `questions` (or for every question that has either).
    /// Only rows that differ are written, so calling this after every session costs a read.
    public func refreshStatuses(history: [SessionHistoryEntry], marks: [String: LocalProgress.Mark], only questions: Set<String>? = nil, former: [String: String] = [:]) {
        guard user.canWrite, let db = user.database else { return }
        try? db.transaction { try Self.refresh(history: history, marks: marks, only: questions, former: former, in: db) }
    }

    static func refresh(history: [SessionHistoryEntry], marks: [String: LocalProgress.Mark], only questions: Set<String>?, former: [String: String] = [:], in db: SQLiteDatabase) throws {
        let former = UserStore.resolve(former)
        var stored: [String: (status: Int, solved: String?)] = [:]
        try db.forEachRow("SELECT question_id, status, last_solved FROM question_status") { stored[$0.text(0)] = ($0.int(1), $0.optionalText(2)) }
        // A session of a merged question counts for the question that stayed.
        let byQuestion = Dictionary(grouping: history, by: { former[$0.problem.id] ?? $0.problem.id })
        let ids = questions ?? Set(byQuestion.keys).union(marks.keys).union(stored.keys)
        for id in ids {
            let entries = byQuestion[id] ?? []
            let status = QuestionStatus.from(history: entries, mark: marks[id])
            let solved = LegacyImport.lastSolved(entries: entries, mark: marks[id], status: status).map(UserTime.string)
            if status == .none, marks[id] == nil {
                if stored[id] != nil { try db.execute("DELETE FROM question_status WHERE question_id = ?", [.t(id)]) }
            } else if stored[id]?.status != status.rank || stored[id]?.solved != solved {
                try db.execute("INSERT OR REPLACE INTO question_status VALUES (?, ?, ?)", [.t(id), .i(status.rank), .t(solved)])
            }
        }
    }

    /// Records every session in History as an attempt, new ones only. The files stay where they are.
    public func indexAttempts(_ history: [SessionHistoryEntry], former: [String: String] = [:]) {
        guard user.canWrite, let db = user.database else { return }
        try? db.transaction { try Self.index(history, former: former, in: db) }
    }

    static func index(_ history: [SessionHistoryEntry], former: [String: String] = [:], in db: SQLiteDatabase) throws {
        let former = UserStore.resolve(former)
        do {
            for entry in history {
                let id = entry.record.sessionID.uuidString.lowercased()
                let kind = entry.kind.rawValue
                let ended = entry.outcome?.endedAt ?? entry.practice?.endedAt
                try db.execute("""
                    INSERT INTO attempt (session_id, question_id, kind, started_at, ended_at, outcome, path, format) VALUES (?, ?, ?, ?, ?, ?, ?, ?)
                    ON CONFLICT(session_id) DO UPDATE SET kind = excluded.kind, ended_at = excluded.ended_at, outcome = excluded.outcome, question_id = excluded.question_id, format = excluded.format
                    """, [
                        .t(id), .t(former[entry.problem.id] ?? entry.problem.id), .t(kind), .t(UserTime.string(entry.record.startedAt)), .t(ended.map(UserTime.string)),
                        .t(Self.outcomeWord(entry)), .t("sessions/" + entry.directory.lastPathComponent), .t(entry.record.buildFormat?.rawValue ?? entry.record.codebaseFormat?.rawValue),
                    ])
            }
        }
    }

    /// The format of the newest attempt on a question that has one: where its page starts.
    public func lastBuildFormat(question: String) -> BuildFormat? {
        guard let db = user.database else { return nil }
        let word = try? db.scalarText("SELECT format FROM attempt WHERE question_id = ? AND format IS NOT NULL ORDER BY started_at DESC LIMIT 1", [.text(question)])
        return word.flatMap { $0 }.flatMap(BuildFormat.init(rawValue:))
    }

    static func outcomeWord(_ entry: SessionHistoryEntry) -> String? {
        if let practice = entry.practice {
            guard let run = practice.finalTally else { return "attempted" }
            return run.total > 0 && run.passed == run.total ? "passed" : "failed"
        }
        if entry.record.kind == .learn { return entry.outcome == nil ? nil : "learned" }
        if entry.record.kind == .help { return entry.outcome == nil ? nil : "helped" }
        guard let outcome = entry.outcome else { return nil }
        return outcome.overall.map { "\($0)" } ?? "ended"
    }

    // MARK: Tables

    static func saveMarks(_ marks: [String: LocalProgress.Mark], in db: SQLiteDatabase) throws {
        try db.execute("DELETE FROM mark")
        for (id, mark) in marks.sorted(by: { $0.key < $1.key }) {
            try db.execute("INSERT INTO mark VALUES (?, ?, ?)", [.t(id), .t(mark.status.rawValue), .t(UserTime.string(mark.at))])
        }
    }

    static func loadLists(_ db: SQLiteDatabase) throws -> [CatalogLists.List] {
        var lists: [CatalogLists.List] = []
        try db.forEachRow("SELECT id, name, description FROM my_list ORDER BY created_at, id") { row in
            // Lists made before November 2026 carry the placeholder an empty description now is.
            let description = row.optionalText(2) ?? ""
            lists.append(.init(id: row.text(0), name: row.text(1), kind: .mine, description: description == "Your list." ? "" : description))
        }
        for index in lists.indices {
            var top: [CatalogLists.Item] = []
            var groups: [(name: String, items: [CatalogLists.Item], subs: [(name: String, items: [CatalogLists.Item])])] = []
            try db.forEachRow("SELECT question_id, group_name, subgroup_name FROM my_list_item WHERE list_id = ? ORDER BY pos", [.text(lists[index].id)]) { row in
                let item = CatalogLists.Item(id: row.text(0))
                // A section named for a category goes by the category's name of today.
                guard let group = row.optionalText(1).map(HomeFile.shared.presentName) else { top.append(item); return }
                let g: Int
                if let found = groups.firstIndex(where: { $0.name == group }) { g = found } else { groups.append((group, [], [])); g = groups.count - 1 }
                if let sub = row.optionalText(2) {
                    if let s = groups[g].subs.firstIndex(where: { $0.name == sub }) { groups[g].subs[s].items.append(item) } else { groups[g].subs.append((sub, [item])) }
                } else {
                    groups[g].items.append(item)
                }
            }
            if !top.isEmpty { lists[index].items = top }
            if !groups.isEmpty {
                lists[index].groups = groups.map { g in
                    CatalogLists.Group(
                        name: g.name, items: g.items.isEmpty ? nil : g.items,
                        groups: g.subs.isEmpty ? nil : g.subs.map { CatalogLists.Group(name: $0.name, items: $0.items) })
                }
            }
        }
        return lists
    }

    static func saveLists(_ lists: [CatalogLists.List], in db: SQLiteDatabase) throws {
        var made = Date.distantPast
        try saveLists(lists, in: db, keepingOthers: false, createdAt: &made)
    }

    /// Writes lists in order. `keepingOthers` leaves the lists already there alone (the import adds one at a time); `createdAt` is
    /// the time of the last list made, so a new one is always a second after it and the order survives.
    static func saveLists(_ lists: [CatalogLists.List], in db: SQLiteDatabase, keepingOthers: Bool, createdAt last: inout Date) throws {
        let existing = Dictionary(uniqueKeysWithValues: try db.query("SELECT id, created_at FROM my_list").compactMap { row in
            row[0].text.map { ($0, row[1].text ?? "") }
        })
        if !keepingOthers {
            try db.execute("DELETE FROM my_list_item")
            try db.execute("DELETE FROM my_list")
            last = (existing.values.compactMap { UserTime.date($0) }.max()) ?? Date.distantPast
        } else {
            for list in lists {
                try db.execute("DELETE FROM my_list_item WHERE list_id = ?", [.t(list.id)])
                try db.execute("DELETE FROM my_list WHERE id = ?", [.t(list.id)])
            }
        }
        for list in lists {
            var created = keepingOthers ? nil : existing[list.id]
            if created == nil {
                var date = max(Date(), last.addingTimeInterval(1))
                if keepingOthers { date = last.addingTimeInterval(1) }
                last = date
                created = UserTime.string(date)
            }
            try db.execute("INSERT INTO my_list VALUES (?, ?, ?, ?)", [.t(list.id), .t(list.name), .t(list.description), .t(created)])
            var pos = 0
            func add(_ items: [CatalogLists.Item]?, _ group: String?, _ sub: String?) throws {
                for item in items ?? [] {
                    try db.execute("INSERT INTO my_list_item VALUES (?, ?, ?, ?, ?)", [.t(list.id), .i(pos), .t(item.id), .t(group), .t(sub)])
                    pos += 1
                }
            }
            try add(list.items, nil, nil)
            for group in list.groups ?? [] {
                try add(group.items, group.name, nil)
                for sub in group.groups ?? [] { try add(sub.allItems.isEmpty ? nil : sub.items ?? sub.allItems, group.name, sub.name) }
            }
        }
    }

    static func loadPosts(_ db: SQLiteDatabase) throws -> [LocalProgress.MyPost] {
        var posts: [LocalProgress.MyPost] = []
        try db.forEachRow("SELECT client_id, server_id, status, reason, body FROM my_post ORDER BY COALESCE(server_id, 9223372036854775807), client_id") { row in
            guard let experience = PostBody.experience(fromBody: row.text(4), serverID: row.optionalInt(1), clientID: row.text(0)) else { return }
            posts.append(.init(experience: experience, status: row.text(2), reason: row.optionalText(3), clientID: row.text(0)))
        }
        return posts
    }

    static func savePosts(_ posts: [LocalProgress.MyPost], in db: SQLiteDatabase) throws {
        // Rows that were written are replaced; a row whose body can't be read here is kept, not deleted with the rest.
        for row in try db.query("SELECT client_id, body FROM my_post") {
            guard let id = row[0].text, let body = row[1].text else { continue }
            if PostBody.experience(fromBody: body, serverID: nil, clientID: id) != nil { try db.execute("DELETE FROM my_post WHERE client_id = ?", [.t(id)]) }
        }
        for post in posts {
            // A post from before client ids gets one that is the same every time it is saved.
            let clientID = post.clientID ?? PostBody.stableUUID("post|\(post.experience.id)|\(post.experience.company)")
            let serverID: Int? = post.experience.id > 0 ? post.experience.id : nil
            guard let body = PostBody.body(from: post.experience, clientID: clientID, local: true) else {
                throw UserProgressError.unsavable("a post to \(post.experience.company)")
            }
            try db.execute("INSERT OR REPLACE INTO my_post VALUES (?, ?, ?, ?, ?)", [.t(clientID), .i(serverID), .t(post.status), .t(post.reason), .t(body)])
        }
    }

    static func saveTaps(_ taps: [LocalProgress.Tap], in db: SQLiteDatabase) throws {
        try db.execute("DELETE FROM my_tap")
        for tap in taps {
            try db.execute("INSERT OR REPLACE INTO my_tap (question_id, company_id, month, stage, at) VALUES (?, ?, ?, ?, ?)", [
                .t(tap.question), .t(tap.company), .t(tap.month), .t(tap.round), .t(UserTime.string(tap.at)),
            ])
        }
    }

    // MARK: Helpers

    static let encoder: JSONEncoder = {
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        encoder.outputFormatting = [.sortedKeys]
        return encoder
    }()
    static let decoder: JSONDecoder = {
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        return decoder
    }()

    /// A goal's day is the calendar day the person picked, in their own time zone, and comes back as the start of that day there.
    static func dayString(_ date: Date, calendar: Calendar = .current) -> String {
        let c = calendar.dateComponents([.year, .month, .day], from: date)
        return String(format: "%04d-%02d-%02d", c.year ?? 1970, c.month ?? 1, c.day ?? 1)
    }

    static func day(_ text: String, calendar: Calendar = .current) -> Date? {
        let parts = text.split(separator: "-").compactMap { Int($0) }
        guard parts.count == 3 else { return nil }
        return calendar.date(from: DateComponents(year: parts[0], month: parts[1], day: parts[2]))
    }

    static func log(_ message: String) {
        FileHandle.standardError.write(Data("user.db: \(message)\n".utf8))
    }
}
