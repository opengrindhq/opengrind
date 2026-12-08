import Foundation
import OpenGrindCore
import SQLite3
import Synchronization

/// Judges the answer to a SQL question: one query, run on a fresh in-memory database for each test,
/// and the table it returns compared with the expected one.
///
/// It uses the SQLite library the app links, which is the engine `jobs/verify/sql.py` runs, never the `sqlite3` tool,
/// which adds functions the library lacks. Nothing leaves the process, so there is no sandbox to set up: the query may
/// only read and compute (an authorizer denies everything else), it is stopped by a clock, and the rows it may return
/// are capped. The rules, and the way tables are compared, are the verifier's; `SQLiteJudgeTests` runs the catalog's
/// questions through both.
struct SQLiteJudge: Sendable {
    /// The most rows read from a result.
    static let maxRows = 10_000
    var perTestTimeout: Duration = .seconds(2)
    /// Set from another thread to stop the run: the query in progress is interrupted and the run
    /// returns the runner's cancelled result. The runner sets it when the calling task is cancelled.
    var stop: Stop? = nil

    /// A flag the clock's progress handler reads.
    final class Stop: Sendable {
        private let flag = Atomic<Bool>(false)
        func set() { flag.store(true, ordering: .relaxed) }
        var isSet: Bool { flag.load(ordering: .relaxed) }
    }

    func run(code: String, task: SQLTask, tests: [TestCase]) -> RunResult {
        let started = ContinuousClock.now
        // One result per test: after a timeout, or when no query ran, the rest are not run.
        func finish(_ status: RunResult.Status, _ cases: [CaseResult] = [], message: String? = nil,
                    rejected: RunResult.Rejection? = nil) -> RunResult {
            RunResult(status: status, language: .sql, cases: cases, message: message,
                      wallTimeMs: Self.milliseconds(ContinuousClock.now - started), rejected: rejected).covering(tests)
        }
        guard !code.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty else {
            return finish(.compileError, message: "Write a query first.", rejected: .empty)
        }
        var cases: [CaseResult] = []
        for test in tests {
            if stop?.isSet == true { return finish(.internalError, message: "cancelled") }
            guard case .string(let dataset)? = test.args.first else {
                return finish(.internalError, message: "test \(test.id) has no dataset")
            }
            let begun = ContinuousClock.now
            let outcome = Self.query(code, schema: task.schema, dataset: dataset, timeout: perTestTimeout, stop: stop)
            if stop?.isSet == true { return finish(.internalError, message: "cancelled") }
            let ms = Self.milliseconds(ContinuousClock.now - begun)
            switch outcome {
            case .syntax(let message):
                // The same text everywhere; there is no use in running the other tests.
                return finish(.compileError, message: message)
            case .internal(let message):
                return finish(.internalError, message: message)
            case .failed(let message, let timedOut):
                cases.append(CaseResult(testID: test.id, passed: false, visible: test.visible, args: test.args, expected: test.expected,
                                        actual: nil, error: message, timeMs: ms, outcome: timedOut ? .timeout : .error))
                if timedOut { return finish(.timeout, cases, message: message) }
            case .table(let columns, let rows):
                let actual = Self.json(columns: columns, rows: rows)
                let why = Self.difference(expected: test.expected, columns: columns, rows: rows, task: task)
                cases.append(CaseResult(testID: test.id, passed: why == nil, visible: test.visible, args: test.args,
                                        expected: test.expected, actual: actual, error: why, timeMs: ms, outcome: why == nil ? .passed : .wrong))
            }
        }
        let status: RunResult.Status = cases.allSatisfy(\.passed) ? .passed : (cases.contains { $0.error != nil && $0.actual == nil } ? .runtimeError : .failed)
        return finish(status, cases)
    }

    static func milliseconds(_ d: Duration) -> Double { Double(d.components.seconds) * 1000 + Double(d.components.attoseconds) / 1e15 }

    // MARK: - Running one query

    enum Outcome {
        /// The query does not parse, or is not one read-only statement.
        case syntax(String)
        /// It parsed and then failed: a run-time error, the clock, or too many rows.
        case failed(String, timedOut: Bool)
        case table(columns: [String], rows: [[JSONValue]])
        /// The question's own schema or dataset would not load: not the candidate's mistake.
        case `internal`(String)
    }

    /// What the clock watches.
    private final class Deadline: @unchecked Sendable {
        let at: ContinuousClock.Instant
        let stop: Stop?
        init(after: Duration, stop: Stop?) { at = ContinuousClock.now + after; self.stop = stop }
        var passed: Bool { stop?.isSet == true || ContinuousClock.now > at }
    }

    static func query(_ sql: String, schema: String, dataset: String, timeout: Duration, stop: Stop? = nil) -> Outcome {
        var db: OpaquePointer?
        guard sqlite3_open_v2(":memory:", &db, SQLITE_OPEN_READWRITE | SQLITE_OPEN_CREATE | SQLITE_OPEN_NOMUTEX, nil) == SQLITE_OK, let db else {
            return .internal("SQLite would not open a database")
        }
        defer { sqlite3_close(db) }
        sqlite3_limit(db, SQLITE_LIMIT_LENGTH, 4_000_000)

        // The question's own tables and rows come from the catalog, which the verifier has already run.
        var error: UnsafeMutablePointer<CChar>?
        if sqlite3_exec(db, schema + "\n" + dataset, nil, nil, &error) != SQLITE_OK {
            let message = error.map { String(cString: $0) } ?? "unknown"
            sqlite3_free(error)
            return .internal("this question's data would not load: \(message)")
        }

        // The candidate's query may read and compute.
        sqlite3_set_authorizer(db, { _, action, _, _, _, _ in
            switch action {
            case SQLITE_SELECT, SQLITE_READ, SQLITE_FUNCTION, SQLITE_RECURSIVE: return SQLITE_OK
            default: return SQLITE_DENY
            }
        }, nil)
        let deadline = Deadline(after: timeout, stop: stop)
        let box = Unmanaged.passRetained(deadline)
        defer { box.release() }
        sqlite3_progress_handler(db, 2000, { context in
            guard let context else { return 0 }
            return Unmanaged<Deadline>.fromOpaque(context).takeUnretainedValue().passed ? 1 : 0
        }, box.toOpaque())

        var statement: OpaquePointer?
        var tail: UnsafePointer<CChar>?
        let status = sql.withCString { sqlite3_prepare_v2(db, $0, -1, &statement, &tail) }
        if status == SQLITE_AUTH { return .syntax("Only reading is allowed: write one SELECT, or WITH … SELECT.") }
        if status != SQLITE_OK {
            return .syntax(describe(db, sql: sql))
        }
        guard let statement else { return .syntax("There is no query in the text.") }
        defer { sqlite3_finalize(statement) }
        // One statement: whatever follows the first may only be a semicolon, space or comment.
        var more: OpaquePointer?
        if let tail, sqlite3_prepare_v2(db, tail, -1, &more, nil) == SQLITE_OK, more != nil {
            sqlite3_finalize(more)
            return .syntax("Only one statement is allowed: a single SELECT, or WITH … SELECT.")
        }
        guard sqlite3_column_count(statement) > 0 else { return .syntax("The query has to return a table.") }

        let columns = (0..<sqlite3_column_count(statement)).map { String(cString: sqlite3_column_name(statement, $0)) }
        var rows: [[JSONValue]] = []
        while true {
            let step = sqlite3_step(statement)
            if step == SQLITE_DONE { break }
            if step != SQLITE_ROW {
                let timedOut = step == SQLITE_INTERRUPT
                return .failed(timedOut ? "The query ran for more than \(Int(timeout.components.seconds)) s and was stopped." : String(cString: sqlite3_errmsg(db)), timedOut: timedOut)
            }
            if rows.count == maxRows { return .failed("The query returned more than \(maxRows) rows.", timedOut: false) }
            rows.append((0..<sqlite3_column_count(statement)).map { value(statement, $0) })
        }
        return .table(columns: columns, rows: rows)
    }

    /// SQLite's message, with where in the text it went wrong when it says.
    private static func describe(_ db: OpaquePointer, sql: String) -> String {
        let message = String(cString: sqlite3_errmsg(db))
        let offset = Int(sqlite3_error_offset(db))
        guard offset >= 0 else { return message }
        let upTo = sql.utf8.prefix(offset)
        let line = upTo.filter { $0 == UInt8(ascii: "\n") }.count + 1
        let column = offset - (upTo.lastIndex(of: UInt8(ascii: "\n")).map { upTo.distance(from: upTo.startIndex, to: $0) + 1 } ?? 0) + 1
        return "\(message) (line \(line), column \(column))"
    }

    private static func value(_ statement: OpaquePointer, _ index: Int32) -> JSONValue {
        switch sqlite3_column_type(statement, index) {
        case SQLITE_INTEGER: return .int(sqlite3_column_int64(statement, index))
        case SQLITE_FLOAT: return .double(sqlite3_column_double(statement, index))
        case SQLITE_TEXT: return .string(String(cString: sqlite3_column_text(statement, index)))
        case SQLITE_BLOB:
            let count = Int(sqlite3_column_bytes(statement, index))
            let bytes = sqlite3_column_blob(statement, index).map { Data(bytes: $0, count: count) } ?? Data()
            return .string(bytes.map { String(format: "%02x", $0) }.joined())
        default: return .null
        }
    }

    static func json(columns: [String], rows: [[JSONValue]]) -> JSONValue {
        .object(["columns": .array(columns.map { .string($0) }), "rows": .array(rows.map { .array($0) })])
    }

    // MARK: - Comparing tables

    /// Nil when the table is the expected one, else why not. Names: case aside, in order. Rows: a bag unless the
    /// statement fixes the order. Numbers: 2 equals 2.0, within the question's tolerance; text is exact; NULL is only NULL.
    static func difference(expected: JSONValue, columns: [String], rows: [[JSONValue]], task: SQLTask) -> String? {
        guard case .object(let table) = expected, case .array(let names)? = table["columns"], case .array(let wanted)? = table["rows"] else {
            return "the expected table is missing"
        }
        let expectedNames = names.compactMap { value -> String? in if case .string(let s) = value { s } else { nil } }
        if expectedNames.map({ $0.lowercased() }) != columns.map({ $0.lowercased() }) {
            return "Your columns are \(columns.joined(separator: ", ")); expected \(expectedNames.joined(separator: ", "))."
        }
        var want = wanted.compactMap { value -> [JSONValue]? in if case .array(let r) = value { r } else { nil } }
        var got = rows
        if want.count != got.count { return "Your query returned \(got.count) \(got.count == 1 ? "row" : "rows"); expected \(want.count)." }
        if !task.ordered {
            want.sort { keys($0).lexicographicallyPrecedes(keys($1)) }
            got.sort { keys($0).lexicographicallyPrecedes(keys($1)) }
        }
        for (index, (a, b)) in zip(want, got).enumerated() where a.count != b.count || !zip(a, b).allSatisfy({ same($0, $1, tolerance: task.tolerance) }) {
            return "Row \(index + 1) is \(JSONValue.array(b).compactText); expected \(JSONValue.array(a).compactText)."
        }
        return nil
    }

    private static func keys(_ row: [JSONValue]) -> [String] { row.map(key) }

    /// A text form in which equal values look equal, so that rows can be put in an order both tables share.
    private static func key(_ value: JSONValue) -> String {
        switch value {
        case .null: return "n"
        case .int(let i): return "d" + String(i)
        case .double(let d): return "d" + (d == d.rounded() && abs(d) < 9_007_199_254_740_992 ? String(Int64(d)) : String(format: "%.12g", d))
        case .string(let s): return "s" + s
        case .bool(let b): return b ? "d1" : "d0"
        case .array, .object: return "s" + value.compactText
        }
    }

    private static func same(_ a: JSONValue, _ b: JSONValue, tolerance: Double) -> Bool {
        if case .null = a { if case .null = b { return true } else { return false } }
        if case .null = b { return false }
        if let x = a.doubleValue, let y = b.doubleValue, isNumber(a), isNumber(b) {
            return x == y || abs(x - y) <= tolerance * max(1, abs(x), abs(y))
        }
        return a == b
    }

    private static func isNumber(_ value: JSONValue) -> Bool {
        switch value {
        case .int, .double: true
        default: false
        }
    }
}
