import Foundation
import SQLite3

/// One value in a SQLite cell.
public enum SQLValue: Sendable, Hashable {
    case null
    case int(Int64)
    case real(Double)
    case text(String)
    case blob(Data)

    /// Shorthands for binding Swift values: `.i(count)`, `.t(name)`, `.t(optionalName)`.
    public static func i(_ value: Int) -> SQLValue { .int(Int64(value)) }
    public static func i(_ value: Int?) -> SQLValue { value.map { .int(Int64($0)) } ?? .null }
    public static func t(_ value: String) -> SQLValue { .text(value) }
    public static func t(_ value: String?) -> SQLValue { value.map { .text($0) } ?? .null }
    public static func b(_ value: Bool) -> SQLValue { .int(value ? 1 : 0) }

    public var text: String? { if case .text(let value) = self { value } else { nil } }
    public var int: Int? {
        switch self {
        case .int(let value): Int(value)
        case .real(let value): Int(value)
        default: nil
        }
    }
    public var real: Double? {
        switch self {
        case .real(let value): value
        case .int(let value): Double(value)
        default: nil
        }
    }
    public var blob: Data? { if case .blob(let value) = self { value } else { nil } }
    public var isNull: Bool { if case .null = self { true } else { false } }
}

public struct SQLiteError: Error, LocalizedError, Sendable, Equatable {
    public var code: Int32
    public var message: String
    public var sql: String

    public var errorDescription: String? { "SQLite \(code): \(message)" }

    /// The file isn't a database, or is damaged beyond opening.
    public var isCorruption: Bool { code == SQLITE_CORRUPT || code == SQLITE_NOTADB }
    /// The disk is full.
    public var isFull: Bool { code == SQLITE_FULL }
}

/// A row while a query runs: values are read straight off the statement, so keep them, not the row.
public struct SQLRow {
    let statement: OpaquePointer

    public func value(_ index: Int) -> SQLValue {
        let i = Int32(index)
        switch sqlite3_column_type(statement, i) {
        case SQLITE_INTEGER: return .int(sqlite3_column_int64(statement, i))
        case SQLITE_FLOAT: return .real(sqlite3_column_double(statement, i))
        case SQLITE_TEXT: return .text(String(cString: sqlite3_column_text(statement, i)))
        case SQLITE_BLOB:
            let count = Int(sqlite3_column_bytes(statement, i))
            guard count > 0, let bytes = sqlite3_column_blob(statement, i) else { return .blob(Data()) }
            return .blob(Data(bytes: bytes, count: count))
        default: return .null
        }
    }

    public func int(_ index: Int) -> Int { Int(sqlite3_column_int64(statement, Int32(index))) }
    public func int64(_ index: Int) -> Int64 { sqlite3_column_int64(statement, Int32(index)) }
    public func double(_ index: Int) -> Double { sqlite3_column_double(statement, Int32(index)) }
    public func text(_ index: Int) -> String { sqlite3_column_text(statement, Int32(index)).map { String(cString: $0) } ?? "" }
    public func optionalText(_ index: Int) -> String? {
        sqlite3_column_type(statement, Int32(index)) == SQLITE_NULL ? nil : text(index)
    }
    public func optionalInt(_ index: Int) -> Int? {
        sqlite3_column_type(statement, Int32(index)) == SQLITE_NULL ? nil : int(index)
    }
    public func blob(_ index: Int) -> Data { value(index).blob ?? Data() }
    public var count: Int { Int(sqlite3_column_count(statement)) }
}

/// A thin wrapper over the system SQLite (3.37 or newer: STRICT tables, FTS5, JSON). One connection;
/// SQLite serialises calls on it, so it can be shared between threads.
public final class SQLiteDatabase: @unchecked Sendable {
    private var handle: OpaquePointer?
    public let path: String
    public let isReadOnly: Bool
    private var savepoints = 0
    /// One thing at a time on this connection, whole transactions included: a write from another thread must never join a
    /// transaction that thread didn't start. Recursive, so a query's callback may query again.
    private let gate = NSRecursiveLock()

    /// Opens (and with `create`, makes) the file. `readOnly` opens it so that nothing can write.
    public init(path: String, readOnly: Bool = false, create: Bool = false, uri: Bool = false, queryOnly: Bool = false) throws {
        self.path = path
        isReadOnly = readOnly || queryOnly
        var flags = SQLITE_OPEN_FULLMUTEX
        if uri { flags |= SQLITE_OPEN_URI }
        if readOnly {
            flags |= SQLITE_OPEN_READONLY
        } else {
            flags |= SQLITE_OPEN_READWRITE
            if create { flags |= SQLITE_OPEN_CREATE }
        }
        var opened: OpaquePointer?
        let code = sqlite3_open_v2(path, &opened, flags, nil)
        handle = opened
        guard code == SQLITE_OK else {
            let message = opened.map { String(cString: sqlite3_errmsg($0)) } ?? "could not open"
            if let opened { sqlite3_close(opened) }
            handle = nil
            throw SQLiteError(code: code, message: message, sql: "open \(path)")
        }
        sqlite3_busy_timeout(handle, 5_000)
        // Opened for writing so a WAL file can make its -shm, but unable to write: what a reader of catalog.db is.
        if queryOnly { sqlite3_exec(handle, "PRAGMA query_only = ON", nil, nil, nil) }
        // Opening a file that isn't a database succeeds until the first read; make it fail here.
        _ = try query("SELECT count(*) FROM sqlite_master")
    }

    public static func inMemory() throws -> SQLiteDatabase {
        try SQLiteDatabase(path: ":memory:", create: true)
    }

    deinit { if let handle { sqlite3_close_v2(handle) } }

    public func close() {
        gate.lock(); defer { gate.unlock() }
        if let handle { sqlite3_close_v2(handle) }
        handle = nil
    }

    public var isOpen: Bool { handle != nil }

    private func error(_ code: Int32, _ sql: String) -> SQLiteError {
        SQLiteError(code: code, message: handle.map { String(cString: sqlite3_errmsg($0)) } ?? "closed", sql: sql)
    }

    private func prepare(_ sql: String) throws -> OpaquePointer {
        guard let handle else { throw SQLiteError(code: SQLITE_MISUSE, message: "database is closed", sql: sql) }
        var statement: OpaquePointer?
        let code = sqlite3_prepare_v2(handle, sql, -1, &statement, nil)
        guard code == SQLITE_OK, let statement else { throw error(code, sql) }
        return statement
    }

    private func bind(_ statement: OpaquePointer, _ args: [SQLValue], _ sql: String) throws {
        for (offset, arg) in args.enumerated() {
            let i = Int32(offset + 1)
            let code: Int32
            switch arg {
            case .null: code = sqlite3_bind_null(statement, i)
            case .int(let value): code = sqlite3_bind_int64(statement, i, value)
            case .real(let value): code = sqlite3_bind_double(statement, i, value)
            case .text(let value): code = sqlite3_bind_text(statement, i, value, -1, Self.transient)
            case .blob(let value):
                code = value.withUnsafeBytes { sqlite3_bind_blob(statement, i, $0.baseAddress, Int32(value.count), Self.transient) }
            }
            guard code == SQLITE_OK else { throw error(code, sql) }
        }
    }

    private static let transient = unsafeBitCast(-1, to: sqlite3_destructor_type.self)

    /// Runs one statement that returns no rows (or ignores them).
    public func execute(_ sql: String, _ args: [SQLValue] = []) throws {
        gate.lock(); defer { gate.unlock() }
        let statement = try prepare(sql)
        defer { sqlite3_finalize(statement) }
        try bind(statement, args, sql)
        var code = sqlite3_step(statement)
        while code == SQLITE_ROW { code = sqlite3_step(statement) }
        guard code == SQLITE_DONE else { throw error(code, sql) }
    }

    /// Runs a script of statements separated by semicolons (no arguments).
    public func executeScript(_ script: String) throws {
        gate.lock(); defer { gate.unlock() }
        guard let handle else { throw SQLiteError(code: SQLITE_MISUSE, message: "database is closed", sql: script) }
        var message: UnsafeMutablePointer<CChar>?
        let code = sqlite3_exec(handle, script, nil, nil, &message)
        if code != SQLITE_OK {
            let text = message.map { String(cString: $0) } ?? "failed"
            sqlite3_free(message)
            throw SQLiteError(code: code, message: text, sql: String(script.prefix(200)))
        }
    }

    /// Calls `body` for each row, in order.
    public func forEachRow(_ sql: String, _ args: [SQLValue] = [], _ body: (SQLRow) throws -> Void) throws {
        gate.lock(); defer { gate.unlock() }
        let statement = try prepare(sql)
        defer { sqlite3_finalize(statement) }
        try bind(statement, args, sql)
        while true {
            let code = sqlite3_step(statement)
            if code == SQLITE_DONE { return }
            guard code == SQLITE_ROW else { throw error(code, sql) }
            try body(SQLRow(statement: statement))
        }
    }

    /// Every row, as values.
    public func query(_ sql: String, _ args: [SQLValue] = []) throws -> [[SQLValue]] {
        var rows: [[SQLValue]] = []
        try forEachRow(sql, args) { row in rows.append((0..<row.count).map { row.value($0) }) }
        return rows
    }

    public func scalar(_ sql: String, _ args: [SQLValue] = []) throws -> SQLValue {
        var result = SQLValue.null
        try forEachRow(sql, args) { row in
            if result.isNull, row.count > 0 { result = row.value(0) }
        }
        return result
    }

    public func scalarInt(_ sql: String, _ args: [SQLValue] = []) throws -> Int {
        try scalar(sql, args).int ?? 0
    }

    public func scalarText(_ sql: String, _ args: [SQLValue] = []) throws -> String? {
        try scalar(sql, args).text
    }

    /// Attaches another database file read-only under `alias` (needs `uri: true` at open). Fails alone: the main database is untouched.
    public func attachReadOnly(path: String, as alias: String) throws {
        let encoded = path.addingPercentEncoding(withAllowedCharacters: .urlPathAllowed) ?? path
        try execute("ATTACH DATABASE ? AS \(alias)", [.text("file:\(encoded)?mode=ro")])
    }

    /// How many rows the last write changed.
    public var changes: Int { handle.map { Int(sqlite3_changes($0)) } ?? 0 }

    public var userVersion: Int {
        get { (try? scalarInt("PRAGMA user_version")) ?? 0 }
    }

    public func setUserVersion(_ version: Int) throws {
        try execute("PRAGMA user_version = \(version)")
    }

    public var applicationID: Int { (try? scalarInt("PRAGMA application_id")) ?? 0 }

    /// Everything inside happens or nothing does. A call inside another becomes a savepoint, so a failure
    /// there undoes only its own part.
    public func transaction<T>(_ body: () throws -> T) throws -> T {
        gate.lock(); defer { gate.unlock() }
        if savepoints > 0 {
            let name = "sp\(savepoints)"
            savepoints += 1
            defer { savepoints -= 1 }
            try execute("SAVEPOINT \(name)")
            do {
                let value = try body()
                try execute("RELEASE \(name)")
                return value
            } catch {
                try? execute("ROLLBACK TO \(name)")
                try? execute("RELEASE \(name)")
                throw error
            }
        }
        try execute("BEGIN IMMEDIATE")
        savepoints = 1
        defer { savepoints = 0 }
        do {
            let value = try body()
            try execute("COMMIT")
            return value
        } catch {
            try? execute("ROLLBACK")
            throw error
        }
    }

    /// Copies this database into `destination` with SQLite's backup call, so the copy is whole even
    /// while the file is in use. An existing file at `destination` is replaced.
    public func backup(to destination: String) throws {
        gate.lock(); defer { gate.unlock() }
        guard let handle else { throw SQLiteError(code: SQLITE_MISUSE, message: "database is closed", sql: "backup") }
        try? FileManager.default.removeItem(atPath: destination)
        var target: OpaquePointer?
        var code = sqlite3_open_v2(destination, &target, SQLITE_OPEN_READWRITE | SQLITE_OPEN_CREATE | SQLITE_OPEN_FULLMUTEX, nil)
        defer { if let target { sqlite3_close(target) } }
        guard code == SQLITE_OK, let target else {
            throw SQLiteError(code: code, message: "could not create \(destination)", sql: "backup")
        }
        guard let copy = sqlite3_backup_init(target, "main", handle, "main") else {
            throw SQLiteError(code: sqlite3_errcode(target), message: String(cString: sqlite3_errmsg(target)), sql: "backup")
        }
        code = sqlite3_backup_step(copy, -1)
        let finish = sqlite3_backup_finish(copy)
        guard code == SQLITE_DONE, finish == SQLITE_OK else {
            try? FileManager.default.removeItem(atPath: destination)
            throw SQLiteError(code: code == SQLITE_DONE ? finish : code, message: "backup failed", sql: "backup")
        }
    }

    /// `PRAGMA quick_check`: nil when the file is sound, else what it found.
    public func quickCheck() -> String? {
        guard let rows = try? query("PRAGMA quick_check(10)") else { return "quick_check could not run" }
        let lines = rows.compactMap { $0.first?.text }
        return lines == ["ok"] ? nil : lines.joined(separator: "; ")
    }

    /// What a quick check found: sound, damaged (the file is bad), or unable to run for a reason that says nothing about the file
    /// (busy, an I/O error), which must never be taken for damage.
    public enum Health: Equatable, Sendable {
        case sound
        case damaged(String)
        case unknown(String)
    }

    public func health() -> Health {
        do {
            let rows = try query("PRAGMA quick_check(10)")
            let lines = rows.compactMap { $0.first?.text }
            return lines == ["ok"] ? .sound : .damaged(lines.joined(separator: "; "))
        } catch let error as SQLiteError {
            return error.isCorruption ? .damaged(error.message) : .unknown(error.message)
        } catch {
            return .unknown(error.localizedDescription)
        }
    }

    public func tableNames() throws -> [String] {
        try query("SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name").compactMap { $0[0].text }
    }

    public func tableExists(_ name: String, schema: String = "main") -> Bool {
        ((try? scalarInt("SELECT count(*) FROM \(schema).sqlite_master WHERE type IN ('table','view') AND name = ?", [.text(name)])) ?? 0) > 0
    }

    /// A column as `PRAGMA table_xinfo` reports it.
    public struct Column: Hashable, Sendable {
        public var name: String
        public var type: String
        public var notNull: Bool
        public var defaultValue: String?
        public var primaryKeyPosition: Int
        public var hidden: Bool
    }

    public func columns(of table: String, schema: String = "main") throws -> [Column] {
        try query("PRAGMA \(schema).table_xinfo(\"\(table)\")").map { row in
            Column(
                name: row[1].text ?? "", type: row[2].text ?? "", notNull: row[3].int == 1, defaultValue: row[4].text,
                primaryKeyPosition: row[5].int ?? 0, hidden: (row[6].int ?? 0) != 0)
        }
    }
}
