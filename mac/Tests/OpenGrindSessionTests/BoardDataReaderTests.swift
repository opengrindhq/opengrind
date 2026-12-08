import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import Testing
@testable import OpenGrindSession

/// The two readers of a page's `board` key: the app's, from catalog.db, and the command line's, from the catalog
/// folder. Both decode format 1 alone and skip every other key, read nothing newer, and give no board for a question the user
/// keeps their own copy of. The pages are made up, in neutral words.
@Suite struct BoardDataReaderTests {
    static let board: JSONValue = [
        "format": 1, "facts": ["kind": "function", "has": ["tests": true]], "figures": [["id": "f-a"]],
        "values": ["estimates": ["e-a": 1]],
    ]

    /// Every page by id: one with a board and other keys, one with a board of a later format, one with none, and one whose
    /// board has facts alone.
    static let pages: [String: JSONValue] = [
        "q-a": ["id": "q-a", "title": "A", "statement": "words", "board": board, "later": ["key": true]],
        "q-b": ["id": "q-b", "board": ["format": .int(Int64(BoardData.format + 1)), "facts": [:], "unknown": 1]],
        "q-c": ["id": "q-c", "title": "C"],
        "q-d": ["id": "q-d", "board": ["format": 1, "facts": ["kind": nil]]],
    ]

    static func json(_ value: JSONValue) throws -> Data { try JSONEncoder().encode(value) }

    /// A catalog.db holding the pages, and a library whose catalog folder holds the same pages and whose user folder is empty.
    static func make() throws -> (CatalogRepository, ProblemLibrary, TemporaryDirectory) {
        let temp = TemporaryDirectory("opengrind-board-data")
        let config = CatalogConfig(
            directory: temp.url, server: .init(host: "x.invalid", fallback: nil, pointerKeys: [:], rescueKey: nil),
            schema: try CatalogSchema.bundled(), rules: try .bundled(), bundled: nil)
        let file = CatalogFile(config: config)
        try file.makeEmpty()
        let db = try SQLiteDatabase(path: config.file.path)
        try db.execute("INSERT INTO category VALUES ('c', 'C', 'code', 1, \(pages.count))")
        try db.execute("INSERT INTO track VALUES ('t', 'c', 'T', 1, \(pages.count))")
        try db.execute("INSERT INTO topic VALUES ('t/p', 't', 'P')")
        let catalog = temp.url.appending(path: "catalog-folder", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: catalog.appending(path: "q"), withIntermediateDirectories: true)
        for (rid, (id, page)) in pages.sorted(by: { $0.key < $1.key }).enumerated() {
            try db.execute("""
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                  VALUES (\(rid + 1), '\(id)', 'c', 't', 't/p', '\(id)', '', '', 1, 'code', 'verified', 7)
                """)
            try db.execute("INSERT INTO question_page VALUES (?, ?)", [.i(rid + 1), .blob(json(page))])
            try json(page).write(to: catalog.appending(path: "q/\(id).json"))
        }
        db.close()
        let library = ProblemLibrary(catalogDirectories: [catalog])
        return (CatalogRepository(file: file, userDatabase: nil), library, temp)
    }

    static let want = BoardData(
        facts: ["kind": "function", "has": ["tests": true]], figures: [["id": "f-a"]], values: ["estimates": ["e-a": 1]])

    @Test func bothReadersDecodeTheBoardAloneAndNothingNewer() throws {
        let (repo, library, temp) = try Self.make()
        defer { withExtendedLifetime(temp) {} }
        let readers: [(String, (String) -> BoardData?)] = [
            ("catalog.db", { repo.boardData(id: $0) }),
            ("catalog folder", { library.boardData(id: $0) }),
        ]
        for (name, read) in readers {
            #expect(read("q-a") == Self.want, "\(name)")
            #expect(read("q-b") == nil, "\(name): a later format is not read")
            #expect(read("q-c") == nil, "\(name): a page with no board")
            #expect(read("q-d") == BoardData(facts: ["kind": nil]), "\(name): facts alone")
            #expect(read("q-z") == nil, "\(name): no such question")
        }
    }
}
