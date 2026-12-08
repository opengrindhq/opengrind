import Foundation
import OpenGrindCore
@testable import OpenGrindDossier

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

    /// The built catalog.
    static func library() -> ProblemLibrary {
        ProblemLibrary(catalogDirectories: [directory])
    }

    /// `transform` of every question of the built catalog, in the listing's order. Questions are read a few at a time, one per core,
    /// and each is dropped once `transform` has run: holding every dossier at once took several GB in each test that did.
    /// `hiddenTests: false` reads each without its hidden tests, nearly all of its bytes, for a check that doesn't look at them.
    /// `ids` reads only those questions, in that order.
    static func eachDossier<T: Sendable>(ids: [String]? = nil, hiddenTests: Bool,
                                         _ transform: @escaping @Sendable (ProblemDossier) throws -> T) async throws -> [T] {
        let library = library()
        let ids = ids ?? library.list().problems.map(\.id)
        let lanes = max(1, ProcessInfo.processInfo.activeProcessorCount)
        return try await withThrowingTaskGroup(of: (Int, T).self) { group in
            var results = [T?](repeating: nil, count: ids.count)
            var next = 0
            var running = 0
            while next < ids.count || running > 0 {
                if next < ids.count, running < lanes {
                    let index = next
                    next += 1
                    running += 1
                    group.addTask { (index, try transform(try library.load(id: ids[index], hiddenTests: hiddenTests))) }
                } else if let (index, value) = try await group.next() {
                    running -= 1
                    results[index] = value
                }
            }
            return results.map { $0! }
        }
    }
}

/// Tiny catalog directories in the built format (`index.json`, `q/<id>.json`, schema 2), the
/// shape `jobs/build` writes.
enum CatalogFixtures {
    /// A playable function question: `add_up(a: int, b: int) -> int`.
    static func questionJSON(id: String, title: String, difficulty: String = "easy", topic: String = "math/arithmetic") -> String {
        """
        {
          "schema": 2, "id": "\(id)", "title": "\(title)", "summary": "Add two numbers.", "domain": "dsa",
          "difficulty": "\(difficulty)", "topics": {"primary": "\(topic)", "also": []},
          "signature": {"kind": "function", "name": "add_up", "params": [{"name": "a", "type": "int"}, {"name": "b", "type": "int"}], "returns": "int"},
          "compare": {"mode": "exact"},
          "hints": [], "neverReveal": [],
          "provenance": {"by": "human", "author": "tests", "at": "2026-10-01", "reviewer": null},
          "status": "verified",
          "statement": "Return `a + b`.\\n\\n## Constraints\\n\\n- `-100 <= a, b <= 100`\\n",
          "figures": [],
          "learn": "## Pattern\\n\\nArithmetic.\\n",
          "solutions": {"approaches": [{"id": "direct", "name": "Direct", "idea": "Add them.", "time": "O(1)", "space": "O(1)", "optimal": true,
            "keyInsight": "Nothing to it.", "code": {"python": "def add_up(a, b):\\n    return a + b\\n"}}]},
          "editorial": "Add them.",
          "tests": {
            "examples": [{"id": "example-1", "args": {"b": 3, "a": 2}, "expected": 5, "explain": "2 + 3 = 5."}],
            "hidden": [{"id": "negative", "args": {"a": -4, "b": 1}, "expected": -3, "covers": ["negative"]}]
          }
        }
        """
    }

    struct Question {
        var id: String
        var title: String
        var difficulty = "easy"
        var topic = "math/arithmetic"
        var status = "verified"
        /// Written to `q/<id>.json` when given; a Reported question has none.
        var file: String?
    }

    static func question(id: String, title: String, difficulty: String = "easy") -> Question {
        Question(id: id, title: title, difficulty: difficulty, file: questionJSON(id: id, title: title, difficulty: difficulty))
    }

    /// Writes `index.json` and the question files into `directory`.
    static func write(_ questions: [Question], to directory: URL) throws {
        try FileManager.default.createDirectory(at: directory.appending(path: "q"), withIntermediateDirectories: true)
        let listings = questions.map { q in
            """
            {"id": "\(q.id)", "title": "\(q.title)", "summary": "Add two numbers.", "knownAs": null, "domain": "dsa",
             "difficulty": "\(q.difficulty)", "topics": {"primary": "\(q.topic)", "also": []}, "status": "\(q.status)", "related": null}
            """
        }
        try Data("{\"questions\": [\(listings.joined(separator: ",\n"))]}".utf8).write(to: directory.appending(path: "index.json"))
        for q in questions {
            if let file = q.file { try Data(file.utf8).write(to: directory.appending(path: "q/\(q.id).json")) }
        }
    }
}
