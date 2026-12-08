import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// An app task's page as `jobs/verify/apps.py` builds it from the small fixture app (`shared/fixtures/dossier/codebase-app-page.json`,
/// recorded by `jobs/verify/test_apps.py`), read into the question the room runs on. What it reads is recorded too
/// (`codebase-app-decoded.json`, by `OPENGRIND_RECORD_APP_DECODED=1 swift test --filter CodebaseAppPageTests`), and the Windows
/// app's twin of this test reads the same page into the same record.
@Suite struct CodebaseAppPageTests {
    static let folder = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../../shared/fixtures/dossier").standardized
    static let page = folder.appending(path: "codebase-app-page.json")
    static let decoded = folder.appending(path: "codebase-app-decoded.json")

    /// What the room reads from an app task, as plain JSON: the frameworks, each start's files and rules, the phases and the tests.
    static func summary(_ q: CodebaseQuestion) -> JSONValue {
        let frameworks: [JSONValue] = q.frameworks.map { f in
            let project = q.start(for: f.id)
            return [
                "id": .string(f.id), "title": .string(f.title), "language": .string(f.language.rawValue),
                "readOnly": .array(f.readOnly.map(JSONValue.string)), "entry": .string(project?.entry ?? ""),
                "rules": .string(project?.rules?.rawValue ?? "standard"), "files": .array((project?.files.keys.sorted() ?? []).map(JSONValue.string)),
                "problem": project?.problem().map(JSONValue.string) ?? .null,
            ]
        }
        return [
            "id": .string(q.id), "track": .string(q.track), "topic": .string(q.topic), "isApp": .bool(q.isApp),
            "app": q.app.map { ["id": .string($0.id), "title": .string($0.title), "summary": .string($0.summary)] } ?? .null,
            "formats": .array(q.formats.map { .string($0.rawValue) }),
            "languages": .array(q.languages.map { .string($0.rawValue) }),
            "frameworks": .array(frameworks),
            "phases": .array(q.phases.map { ["id": .string($0.id), "kind": .string($0.kind.rawValue), "tests": .array(($0.tests ?? []).map(JSONValue.string))] }),
            "tests": .array(q.dossier.tests.map { ["id": .string($0.id), "stage": .string($0.stage ?? ""), "visible": .bool($0.visible)] }),
            "testsMissing": .bool(q.testsMissing),
            "hiddenFiles": .object((q.hiddenFiles?.files ?? [:]).mapValues { .array($0.keys.sorted().map(JSONValue.string)) }),
        ]
    }

    static func record(_ value: JSONValue) throws -> Data {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
        return try encoder.encode(value) + Data("\n".utf8)
    }

    @Test func anAppTaskReadsWithItsFrameworks() throws {
        let q = try CodebasePage.question(page: Data(contentsOf: Self.page))
        let got = Self.summary(q)
        if ProcessInfo.processInfo.environment["OPENGRIND_RECORD_APP_DECODED"] != nil {
            try Self.record(got).write(to: Self.decoded)
        }
        #expect(got == (try JSONValue.parse(Data(contentsOf: Self.decoded))))
        #expect(q.frameworks.map(\.id) == ["spring-boot", "django", "express"])
        #expect(q.start(for: "django")?.problem() == nil)
        #expect(q.readOnly(in: .javascript) == ["test/inject.js", "test/task.test.js"])
        #expect(q.tests(ofPhases: ["fix"], hidden: false).map(\.id) == ["creates-a-note", "lists-notes-newest-first", "rejects-an-empty-title"])
    }

    @Test func theServedHiddenFileBringsTheHiddenTests() throws {
        let page = try JSONValue.parse(Data(contentsOf: Self.page))
        guard case .object(var fields) = page, case .object(var tests)? = fields["tests"], let hidden = tests["hidden"] else {
            Issue.record("the fixture page has tests.hidden"); return
        }
        tests["hidden"] = nil
        fields["tests"] = .object(tests)
        let served = try JSONEncoder().encode(JSONValue.object(fields))
        let without = try CodebasePage.question(page: served)
        #expect(without.testsMissing)
        #expect(without.dossier.tests.allSatisfy { $0.visible })
        let with = try CodebasePage.question(page: served, hiddenTests: JSONEncoder().encode(hidden))
        #expect(!with.testsMissing)
        #expect(with.hiddenFiles?.files["spring-boot"]?.keys.sorted() == ["src/test/java/com/example/notes/NotesHiddenTest.java"])
        #expect(with.dossier.tests.filter { !$0.visible }.map(\.id) == ["rejects-a-blank-title", "keeps-the-title-trimmed", "archiving-an-unknown-note-is-not-found"])
    }

    @Test func theHeldBackPartHasTheBugsAndTheAppAsTheReference() throws {
        let held = try #require(try CodebasePage.heldBack(inQuestionFile: Data(contentsOf: Self.page)))
        #expect(held.bugs.map(\.id) == ["N1", "N2"])
        #expect(held.bugs.first?.phase == "fix")
        #expect(held.reference.files.keys.sorted() == ["django", "express", "spring-boot"])
        #expect(held.reference.code.isEmpty)
    }

    @Test func theAppRulesTakeAnAppsShape() {
        var files = ["README.md": "# Notes\n", "src/main/java/com/example/notes/deep/er/still/Note.java": "package com.example.notes;\n"]
        for i in 0..<120 { files["src/f\(i).json"] = "{}" }
        let app = BuildProject(language: .java, files: files, entry: "README.md", rules: .app)
        #expect(app.problem() == nil)
        #expect(BuildProject(language: .java, files: files, entry: "README.md").problem() != nil, "the standard rules refuse it")
        var many = files
        for i in 0..<40 { many["src/g\(i).java"] = "" }
        #expect(BuildProject(language: .java, files: many, entry: "README.md", rules: .app).problem() == "a project has at most 150 files")
        #expect(BuildProject.pathProblem("clinic/migrations/0001_initial.py", language: .python, entry: "README.md", rules: .app) == nil)
        #expect(BuildProject.pathProblem("run.sh", language: .python, entry: "README.md", rules: .app) != nil)
        #expect(BuildProject.pathProblem(Array(repeating: "a", count: 12).joined(separator: "/") + "/x.js", language: .javascript, entry: "README.md", rules: .app) != nil)
    }
}
