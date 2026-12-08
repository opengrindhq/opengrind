import Foundation
import OpenGrindCore
import OpenGrindDossier

/// The whole catalog as the server serves it, questions included: `scripts/bundle-catalog.sh`
/// builds it into `mac/build/catalog` and copies only the small files into the app.
enum BuiltCatalog {
    static let directory = URL(fileURLWithPath: #filePath)
        .deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .appending(path: "build/catalog", directoryHint: .isDirectory)

    /// Whether `scripts/bundle-catalog.sh` has been run. Tests that read the built catalog skip, with that reason, when it hasn't.
    static var exists: Bool {
        TestInputs.need(FileManager.default.fileExists(atPath: directory.appending(path: "index.json").path), "the built catalog",
                        run: "mac/scripts/bundle-catalog.sh")
    }

    /// How many questions the built catalog lists.
    static var questionCount: Int {
        ProblemLibrary(catalogDirectories: [directory]).catalogIndex()?.questions.count ?? 0
    }
}

/// Catalog directories in the built format (`index.json`), for listings only: a question
/// listed here has no `q/<id>.json` unless a test writes one.
enum CatalogFixtures {
    struct Listing {
        var id: String
        var title: String
        var summary = ""
        var knownAs: [String]? = nil
        var difficulty = Difficulty.easy
        var primary = "arrays"
        var also: [String]? = nil
        var status = "verified"
        var related: [(id: String, relation: String)] = []
    }

    static func writeIndex(_ listings: [Listing], to directory: URL) throws {
        func value(_ l: Listing) -> JSONValue {
            var fields: [String: JSONValue] = [
                "id": .string(l.id), "title": .string(l.title), "summary": .string(l.summary), "domain": "dsa",
                "difficulty": .string(l.difficulty.rawValue), "status": .string(l.status),
                "topics": .object(["primary": .string(l.primary), "also": l.also.map { .array($0.map(JSONValue.string)) } ?? .null]),
                "knownAs": l.knownAs.map { .array($0.map(JSONValue.string)) } ?? .null,
                "related": l.related.isEmpty ? .null
                    : .array(l.related.map { .object(["id": .string($0.id), "relation": .string($0.relation)]) }),
            ]
            if l.also == nil { fields["topics"] = .object(["primary": .string(l.primary)]) }
            return .object(fields)
        }
        try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        let index = JSONValue.object(["questions": .array(listings.map(value))])
        try JSONEncoder().encode(index).write(to: directory.appending(path: "index.json"))
    }

    /// A playable function question's file, `q/<id>.json`: `add_up(a: int, b: int) -> int`.
    static func writeQuestionFile(id: String, title: String, to directory: URL) throws {
        let json = """
            {
              "schema": 2, "id": "\(id)", "title": "\(title)", "summary": "Add two numbers.", "domain": "dsa",
              "difficulty": "easy", "topics": {"primary": "math/arithmetic", "also": []},
              "signature": {"kind": "function", "name": "add_up", "params": [{"name": "a", "type": "int"}, {"name": "b", "type": "int"}], "returns": "int"},
              "compare": {"mode": "exact"},
              "hints": [], "neverReveal": [],
              "provenance": {"by": "human", "author": "tests", "at": "2026-10-01", "reviewer": null},
              "status": "verified",
              "statement": "Return `a + b`.",
              "figures": [],
              "solutions": {"approaches": [{"id": "direct", "name": "Direct", "idea": "Add them.", "time": "O(1)", "space": "O(1)", "optimal": true,
                "keyInsight": "Nothing to it.", "code": {"python": "def add_up(a, b):\\n    return a + b\\n"}}]},
              "editorial": "Add them.",
              "tests": {"examples": [{"id": "example-1", "args": {"a": 2, "b": 3}, "expected": 5}], "hidden": []}
            }
            """
        try FileManager.default.createDirectory(at: directory.appending(path: "q"), withIntermediateDirectories: true)
        try Data(json.utf8).write(to: directory.appending(path: "q/\(id).json"))
    }
}
