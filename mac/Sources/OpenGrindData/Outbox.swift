import Foundation

/// Writes waiting to go to the API (posts, taps, votes): saved first, sent when the API answers, oldest first, with the same
/// client id every time so a lost reply duplicates nothing. The rows hold no host: the address comes from the signed pointer
/// when a write is sent (formats/api.yaml).
public struct OutboxItem: Sendable, Equatable {
    public var seq: Int
    public var id: String
    /// An operationId in formats/api.yaml.
    public var kind: String
    public var target: String?
    public var body: String
    public var tries: Int
    public var nextAt: Date?

    /// A write the API refused for good (a 4xx that isn't about sign-in or limits) waits until the person acts; it is never deleted.
    public var isStopped: Bool { nextAt.map { $0 >= Outbox.stoppedAt } ?? false }
}

public enum OutboxResult: Sendable, Equatable {
    /// The API has it (or already had it). The row goes.
    case sent
    /// A network error, a 5xx, or an answer that isn't the API's JSON: keep it and try later.
    case retryLater
    /// A 429: keep it and wait this long.
    case rateLimited(after: TimeInterval)
    /// A 401: keep it, ask the person to sign in, send it afterwards.
    case signInNeeded
    /// A 426: keep it and show the update screen.
    case updateNeeded
    /// Any other 4xx: stop sending this write and show the message. Never deleted.
    case rejected(message: String)
}

public final class Outbox: @unchecked Sendable {
    /// The time a stopped write is parked at.
    public static let stoppedAt = UserTime.date("9999-01-01T00:00:00Z")!
    public static let backoffCap: TimeInterval = 6 * 3_600

    private let database: SQLiteDatabase
    private let now: @Sendable () -> Date

    public init(database: SQLiteDatabase, now: @escaping @Sendable () -> Date = { Date() }) {
        self.database = database
        self.now = now
    }

    /// Saves a write. The same `id` again changes nothing, so a repeated enqueue can't send twice.
    /// True when the write is now queued, false when one with this id already was. A write the table refuses throws: it is never
    /// reported as queued, and never swallowed.
    @discardableResult
    public func enqueue(id: String, kind: String, target: String?, body: String) throws -> Bool {
        if try database.scalarInt("SELECT count(*) FROM outbox WHERE id = ?", [.t(id)]) > 0 { return false }
        try database.execute("INSERT INTO outbox (id, kind, target, body) VALUES (?, ?, ?, ?)", [.t(id), .t(kind), .t(target), .t(body)])
        return true
    }

    public var count: Int { (try? database.scalarInt("SELECT count(*) FROM outbox")) ?? 0 }

    public func items(kind: String? = nil) -> [OutboxItem] {
        var items: [OutboxItem] = []
        let sql = "SELECT seq, id, kind, target, body, tries, next_at FROM outbox" + (kind == nil ? "" : " WHERE kind = ?") + " ORDER BY seq"
        try? database.forEachRow(sql, kind.map { [.text($0)] } ?? []) { row in
            items.append(OutboxItem(seq: row.int(0), id: row.text(1), kind: row.text(2), target: row.optionalText(3), body: row.text(4), tries: row.int(5), nextAt: row.optionalText(6).flatMap { UserTime.date($0) }))
        }
        return items
    }

    /// Writes to send now, oldest first. A write waiting to retry (or stopped) holds back later writes with the same target, so
    /// order on one subject is kept. `kinds` limits to the ones a sender handles.
    public func due(kinds: Set<String>? = nil) -> [OutboxItem] {
        let all = items()
        let current = now()
        var held: Set<String> = []
        var due: [OutboxItem] = []
        for item in all {
            let waiting = item.nextAt.map { $0 > current } ?? false
            if let target = item.target, held.contains(target) { continue }
            if waiting {
                if let target = item.target { held.insert(target) }
                continue
            }
            if kinds == nil || kinds!.contains(item.kind) { due.append(item) }
        }
        return due
    }

    public func remove(seq: Int) throws { try database.execute("DELETE FROM outbox WHERE seq = ?", [.i(seq)]) }
    public func remove(id: String) throws { try database.execute("DELETE FROM outbox WHERE id = ?", [.t(id)]) }

    /// Records a failed try: one more, and the next attempt at an exponential backoff (1 minute, 2, 4, up to 6 hours), or after `wait`.
    public func retryLater(_ item: OutboxItem, after wait: TimeInterval? = nil) throws {
        let delay = wait ?? min(Self.backoffCap, 60 * pow(2, Double(min(item.tries, 12))))
        try database.execute("UPDATE outbox SET tries = tries + 1, next_at = ? WHERE seq = ?", [.t(UserTime.string(now().addingTimeInterval(delay))), .i(item.seq)])
    }

    /// Parks a write the API refused until the person edits or discards it.
    public func stop(_ item: OutboxItem) throws {
        try database.execute("UPDATE outbox SET tries = tries + 1, next_at = ? WHERE seq = ?", [.t(UserTime.string(Self.stoppedAt)), .i(item.seq)])
    }

    /// The person acted (signed in, updated, edited): every write that was waiting on that may go at once.
    public func releaseAll(kinds: Set<String>? = nil) throws {
        // Free to go at once, and the backoff starts again.
        let limit = kinds.map { "AND kind IN (\($0.map { _ in "?" }.joined(separator: ",")))" } ?? ""
        try database.execute("UPDATE outbox SET next_at = NULL, tries = 0 WHERE next_at IS NOT NULL AND next_at < ? \(limit)", [.t(UserTime.string(Self.stoppedAt))] + (kinds ?? []).sorted().map { .text($0) })
    }

    /// Sends what is due, oldest first, until one cannot go (it holds back its own target only). `send` does the request.
    /// Returns what stopped the flush early, if anything the person must act on.
    @discardableResult
    public func flush(kinds: Set<String>, send: (OutboxItem) async -> OutboxResult) async -> OutboxResult? {
        var attention: OutboxResult?
        var tried: Set<Int> = []
        while let next = due(kinds: kinds).first(where: { !tried.contains($0.seq) }) {
            tried.insert(next.seq)
            let result = await send(next)
            switch result {
            case .sent: try? remove(seq: next.seq)
            case .retryLater: try? retryLater(next)
            case .rateLimited(let after):
                try? retryLater(next, after: after)
                return result  // the API said slow down: nothing else goes now
            case .signInNeeded:
                // Nothing was tried, so the count of tries doesn't grow: it waits for a session.
                try? database.execute("UPDATE outbox SET next_at = ? WHERE seq = ?", [.t(UserTime.string(now().addingTimeInterval(30))), .i(next.seq)])
                attention = result
                return attention  // nothing else will go without a session
            case .updateNeeded:
                try? retryLater(next, after: 3_600)
                attention = result
                return attention
            case .rejected: try? stop(next); attention = attention ?? result
            }
        }
        return attention
    }
}
