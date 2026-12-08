import Foundation
import OpenGrindData

/// Question flags in user.db: the record in `my_flag`, and while the server hasn't got it, the request in the outbox with the
/// person's note. The note is kept nowhere else, and is deleted from the outbox when the flag is sent.
public final class UserFlagStore: @unchecked Sendable {
    public let user: UserStore
    public init(user: UserStore) { self.user = user }

    public func load() -> [LocalQuestionFlag] {
        guard let db = user.database else { return [] }
        var flags: [LocalQuestionFlag] = []
        let sql = "SELECT f.client_id, f.question_id, f.kind, f.test_id, f.status, f.reason, f.at, f.updated_at, o.body "
            + "FROM my_flag f LEFT JOIN outbox o ON o.id = f.client_id AND o.kind = 'flagQuestion' ORDER BY f.at, f.client_id"
        try? db.forEachRow(sql) { (row: SQLRow) in
            flags.append(Self.flag(from: row))
        }
        return flags
    }

    private static func flag(from row: SQLRow) -> LocalQuestionFlag {
        var note: String?
        if let body = row.optionalText(8), let data = body.data(using: .utf8),
           let json = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any]
        {
            note = json["note"] as? String
        }
        let at = UserTime.date(row.text(6)) ?? Date()
        let updated = row.optionalText(7).flatMap { UserTime.date($0) } ?? at
        return LocalQuestionFlag(
            clientID: row.text(0), questionID: row.text(1), kind: row.text(2), testID: row.optionalText(3), note: note,
            status: row.text(4), reason: row.optionalText(5), at: at, updatedAt: updated)
    }

    /// Writes the flags as given: one that is gone from the list is gone from the tables.
    public func save(_ flags: [LocalQuestionFlag]) throws {
        guard user.canWrite, let db = user.database else { throw UserProgressError.savingPaused }
        try db.transaction { try Self.write(flags, in: db) }
    }

    static func write(_ flags: [LocalQuestionFlag], in db: SQLiteDatabase) throws {
        let keep = Set(flags.map(\.clientID))
        for row in try db.query("SELECT client_id FROM my_flag") {
            guard let id = row[0].text, !keep.contains(id) else { continue }
            try db.execute("DELETE FROM my_flag WHERE client_id = ?", [.t(id)])
            try db.execute("DELETE FROM outbox WHERE id = ? AND kind = 'flagQuestion'", [.t(id)])
        }
        for flag in flags {
            try db.execute("""
                INSERT INTO my_flag (client_id, question_id, kind, test_id, status, reason, at, updated_at) VALUES (?, ?, ?, ?, ?, ?, ?, ?)
                ON CONFLICT(client_id) DO UPDATE SET question_id = excluded.question_id, kind = excluded.kind, test_id = excluded.test_id,
                  status = excluded.status, reason = excluded.reason, updated_at = excluded.updated_at
                """, [
                    .t(flag.clientID), .t(flag.questionID), .t(flag.kind), .t(flag.testID), .t(flag.status), .t(flag.reason),
                    .t(UserTime.string(flag.at)), .t(UserTime.string(flag.updatedAt)),
                ])
            if flag.isUnsent || flag.note != nil {
                var body: [String: Any] = ["client_id": flag.clientID, "question_id": flag.questionID, "kind": flag.kind]
                if let test = flag.testID { body["test_id"] = test }
                if let note = flag.note { body["note"] = note }
                let data = try JSONSerialization.data(withJSONObject: body, options: [.sortedKeys])
                // tries and next_at belong to whoever sends; only the words change here.
                try db.execute("""
                    INSERT INTO outbox (id, kind, target, body) VALUES (?, 'flagQuestion', ?, ?)
                    ON CONFLICT(id) DO UPDATE SET body = excluded.body, target = excluded.target
                    """, [.t(flag.clientID), .t(flag.questionID), .text(String(decoding: data, as: UTF8.self))])
            } else {
                try db.execute("DELETE FROM outbox WHERE id = ? AND kind = 'flagQuestion'", [.t(flag.clientID)])
            }
        }
    }
}
