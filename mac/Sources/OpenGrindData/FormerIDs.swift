import Foundation

/// A question merged into another keeps its old id as a former id (`question_former`). Progress under the old id moves to the kept one.
extension UserStore {
    /// Re-points everything user.db keeps under a former id to the question that stayed, in one transaction. Safe to run again:
    /// a second run finds nothing to change. When both ids have progress, every attempt is kept and the better status wins; a
    /// list holding both ends with one item.
    @discardableResult
    public func repoint(former: [String: String]) throws -> Int {
        guard canWrite, let db = database, !former.isEmpty else { return 0 }
        var touched = 0
        try db.transaction { touched = try Self.repoint(former: former, in: db) }
        return touched
    }

    /// The same inside a transaction that is already open: an upgrade runs it as its last step (`UserStoreConfig.afterSteps`).
    @discardableResult
    public static func repoint(former: [String: String], in db: SQLiteDatabase) throws -> Int {
        let map = resolve(former)
        var touched = 0
        for oldID in map.keys.sorted() {
            guard let kept = map[oldID], kept != oldID else { continue }
            touched += try move(oldID, to: kept, in: db)
        }
        return touched
    }

    /// Follows old -> kept -> kept's own new id to the end, and drops loops.
    public static func resolve(_ former: [String: String]) -> [String: String] {
        var result: [String: String] = [:]
        for (start, first) in former {
            var seen: Set<String> = [start]
            var current = first
            while let next = former[current], !seen.contains(current) {
                seen.insert(current)
                current = next
            }
            if current != start { result[start] = current }
        }
        return result
    }

    private static func move(_ oldID: String, to kept: String, in db: SQLiteDatabase) throws -> Int {
        var touched = 0
        let args: [SQLValue] = [.text(kept), .text(oldID)]
        // mark: one row per question; the better status wins, the later time breaks a tie.
        if let old = try db.query("SELECT status, at FROM mark WHERE question_id = ?", [.text(oldID)]).first {
            if let keep = try db.query("SELECT status, at FROM mark WHERE question_id = ?", [.text(kept)]).first {
                if Self.markBeats(old, keep) {
                    try db.execute("UPDATE mark SET status = ?, at = ? WHERE question_id = ?", [old[0], old[1], .text(kept)])
                }
                try db.execute("DELETE FROM mark WHERE question_id = ?", [.text(oldID)])
            } else {
                try db.execute("UPDATE mark SET question_id = ? WHERE question_id = ?", args)
            }
            touched += 1
        }
        // question_status: the higher status, the later solve.
        if let old = try db.query("SELECT status, last_solved FROM question_status WHERE question_id = ?", [.text(oldID)]).first {
            if let keep = try db.query("SELECT status, last_solved FROM question_status WHERE question_id = ?", [.text(kept)]).first {
                let status = max(old[0].int ?? 0, keep[0].int ?? 0)
                let solved = [old[1].text, keep[1].text].compactMap { $0 }.max()
                try db.execute("UPDATE question_status SET status = ?, last_solved = ? WHERE question_id = ?", [.i(status), .t(solved), .text(kept)])
                try db.execute("DELETE FROM question_status WHERE question_id = ?", [.text(oldID)])
            } else {
                try db.execute("UPDATE question_status SET question_id = ? WHERE question_id = ?", args)
            }
            touched += 1
        }
        try db.execute("UPDATE attempt SET question_id = ? WHERE question_id = ?", args)
        touched += db.changes
        // A list that holds both ends with one item, the earlier one.
        try db.execute("UPDATE my_list_item SET question_id = ? WHERE question_id = ?", args)
        touched += db.changes
        try db.execute("""
            DELETE FROM my_list_item WHERE question_id = ? AND pos > (
              SELECT MIN(pos) FROM my_list_item AS other WHERE other.list_id = my_list_item.list_id AND other.question_id = my_list_item.question_id)
            """, [.text(kept)])
        // "I was asked this too": one per question, company and month.
        try db.execute("UPDATE OR IGNORE my_tap SET question_id = ? WHERE question_id = ?", args)
        try db.execute("DELETE FROM my_tap WHERE question_id = ?", [.text(oldID)])
        // A flag about the old id is still about the question that stayed.
        try db.execute("UPDATE my_flag SET question_id = ? WHERE question_id = ?", args)
        touched += db.changes
        // JSON the app keeps: the share draft (`id`), your posts and the writes waiting in the outbox (`question_id`).
        for (table, key, fields) in [("draft", "id", ["id"]), ("my_post", "client_id", ["question_id"]), ("outbox", "id", ["question_id", "id"])] {
            let bodies = try db.query("SELECT \(key), body FROM \(table) WHERE instr(body, ?) > 0", [.text("\"\(oldID)\"")])
            for row in bodies {
                guard let text = row[1].text, let rewritten = rewrite(json: text, fields: Set(fields), from: oldID, to: kept), rewritten != text else { continue }
                try db.execute("UPDATE \(table) SET body = ? WHERE \(key) = ?", [.text(rewritten), row[0]])
                touched += 1
            }
        }
        // A write waiting to retry holds back later writes with the same target: its target follows the question.
        try db.execute("UPDATE outbox SET target = ? WHERE target = ?", args)
        try db.execute("UPDATE outbox SET target = replace(target, ?, ?) WHERE target LIKE ? ESCAPE '\\'", [.text(":" + oldID), .text(":" + kept), .text("%:" + oldID.replacingOccurrences(of: "\\", with: "\\\\").replacingOccurrences(of: "%", with: "\\%").replacingOccurrences(of: "_", with: "\\_"))])
        return touched
    }

    /// `json` with every string under one of `fields` that equals `from` replaced by `to`; nil if it isn't JSON.
    static func rewrite(json: String, fields: Set<String>, from: String, to: String) -> String? {
        guard let data = json.data(using: .utf8), let root = try? JSONSerialization.jsonObject(with: data, options: [.fragmentsAllowed]) else { return nil }
        func walk(_ value: Any) -> Any {
            if let object = value as? [String: Any] {
                var out: [String: Any] = [:]
                for (key, inner) in object {
                    if fields.contains(key), let text = inner as? String, text == from { out[key] = to } else { out[key] = walk(inner) }
                }
                return out
            }
            if let array = value as? [Any] { return array.map(walk) }
            return value
        }
        guard let out = try? JSONSerialization.data(withJSONObject: walk(root), options: [.sortedKeys]) else { return nil }
        return String(decoding: out, as: UTF8.self)
    }

    private static func markBeats(_ a: [SQLValue], _ b: [SQLValue]) -> Bool {
        let rank = ["none": 0, "attempted": 1, "solvedWithHelp": 2, "solved": 3]
        let ra = rank[a[0].text ?? ""] ?? 0, rb = rank[b[0].text ?? ""] ?? 0
        if ra != rb { return ra > rb }
        return (a[1].text ?? "") > (b[1].text ?? "")
    }
}
