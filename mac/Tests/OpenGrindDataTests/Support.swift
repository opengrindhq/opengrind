import Foundation
import XCTest
@testable import OpenGrindData

/// A folder that goes away with the test.
final class Scratch {
    let url: URL
    init() {
        url = FileManager.default.temporaryDirectory.appending(path: "opengrind-data-\(UUID().uuidString)", directoryHint: .isDirectory)
        try! FileManager.default.createDirectory(at: url, withIntermediateDirectories: true)
    }
    deinit { try? FileManager.default.removeItem(at: url) }
    func file(_ name: String) -> URL { url.appending(path: name) }
}

/// A clock a test moves by hand.
final class Clock: @unchecked Sendable {
    var date: Date
    init(_ iso: String = "2026-11-08T10:00:00Z") { date = UserTime.date(iso)! }
    func advance(days: Int = 0, hours: Int = 0) { date = date.addingTimeInterval(TimeInterval(days * 86_400 + hours * 3_600)) }
    var now: @Sendable () -> Date { { [self] in date } }
}

enum Fixtures {
    /// `shared/fixtures/data`: one copy, read by the Windows tests too.
    static let folder = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../../shared/fixtures/data").standardizedFileURL

    /// Every `user-vN.sql`: a database as version N of the app left it, with sample rows in each table.
    static func userVersions() -> [(version: Int, url: URL)] {
        let names = (try? FileManager.default.contentsOfDirectory(atPath: folder.path)) ?? []
        return names.compactMap { name in
            guard name.hasPrefix("user-v"), name.hasSuffix(".sql"), let version = Int(name.dropFirst(6).dropLast(4)) else { return nil }
            return (version, folder.appending(path: name))
        }.sorted { $0.version < $1.version }
    }

    static func makeUserDB(at url: URL, from script: URL) throws {
        let db = try SQLiteDatabase(path: url.path, create: true)
        try db.executeScript(String(contentsOf: script, encoding: .utf8))
        db.close()
    }

    /// Every row of every table, as text, keyed by table: what "progress reads back the same" compares.
    static func dump(_ db: SQLiteDatabase, columnsOf reference: SQLiteDatabase? = nil) throws -> [String: [String]] {
        var result: [String: [String]] = [:]
        for table in try (reference ?? db).tableNames() {
            let names = try (reference ?? db).columns(of: table).filter { !$0.hidden }.map(\.name)
            let order = names.map { "\"\($0)\"" }.joined(separator: ", ")
            result[table] = try db.query("SELECT \(order) FROM \"\(table)\" ORDER BY \(order)").map { row in row.map { "\($0)" }.joined(separator: "|") }
        }
        return result
    }
}

func XCTAssertNoThrowValue<T>(_ body: @autoclosure () throws -> T, file: StaticString = #filePath, line: UInt = #line) -> T? {
    do { return try body() } catch {
        XCTFail("\(error)", file: file, line: line)
        return nil
    }
}
