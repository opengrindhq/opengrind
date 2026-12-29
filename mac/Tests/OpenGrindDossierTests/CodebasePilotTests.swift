import Foundation
import OpenGrindCore
import OpenGrindRunner
import Testing
@testable import OpenGrindDossier

/// The two pilot questions as the catalog build writes them (`jobs/build/build.py <dir> --ids=spreadsheet-formulas,trace-explorer`;
/// the directory in `OPENGRIND_CODEBASE_DIST`, else `dist/`). A locally built file still has its hidden tests and what the room
/// holds back, which is what these tests need: the room's own loading must leave the held-back part out.
enum CodebasePilots {
    static let ids = ["spreadsheet-formulas", "trace-explorer"]

    static let repository = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent()
        .deletingLastPathComponent().deletingLastPathComponent()

    static var directory: URL {
        if let path = ProcessInfo.processInfo.environment["OPENGRIND_CODEBASE_DIST"] { return URL(fileURLWithPath: path) }
        return repository.appending(path: "dist")
    }

    /// With `OPENGRIND_CODEBASE_DIST` set (`jobs/local/local.sh check` sets it) the suite always runs, and missing pages fail it.
    static var available: Bool {
        ProcessInfo.processInfo.environment["OPENGRIND_CODEBASE_DIST"] != nil
            || TestInputs.need(ids.allSatisfy { FileManager.default.fileExists(atPath: file($0).path) }, "the built Codebase questions",
                               run: "jobs/local/local.sh tests (it builds them into a folder of their own)")
    }

    static func file(_ id: String) -> URL { directory.appending(path: "q/\(id).json") }

    static func question(_ id: String) throws -> CodebaseQuestion { try CodebasePage.question(page: Data(contentsOf: file(id))) }

    static func held(_ id: String) throws -> CodebaseHeldBack {
        try #require(try CodebasePage.heldBack(inQuestionFile: Data(contentsOf: file(id))))
    }

    /// A project from the catalog's source folder: a wrong version, say.
    static func project(_ id: String, _ folder: String, language: CodeLanguage, entry: String) throws -> BuildProject {
        let root = repository.appending(path: "catalog/questions/codebase/\(id)/\(folder)/\(language.rawValue)")
        var files: [String: String] = [:]
        let walker = FileManager.default.enumerator(at: root, includingPropertiesForKeys: nil)
        while let url = walker?.nextObject() as? URL {
            guard !url.hasDirectoryPath, ["py", "java"].contains(url.pathExtension) else { continue }
            files[String(url.standardizedFileURL.path.dropFirst(root.standardizedFileURL.path.count + 1))] = try String(contentsOf: url, encoding: .utf8)
        }
        return BuildProject(language: language, files: files, entry: entry)
    }
}

@Suite("Codebase pilots", .enabled(if: CodebasePilots.available), .serialized)
@MainActor
struct CodebasePilotTests {
    @Test(arguments: CodebasePilots.ids)
    func aPilotLoadsWithItsLargeTestsPacked(id: String) throws {
        let q = try CodebasePilots.question(id)
        let shipped = try FileManager.default.contentsOfDirectory(atPath: CodebasePilots.repository.appending(path: "catalog/questions/codebase/\(id)/start").path)
        #expect(Set(q.languages.map(\.rawValue)) == Set(shipped.filter { !$0.hasPrefix(".") }), "every language the project has a start folder for")
        #expect(!q.testsMissing)
        #expect(!q.packedTests.isEmpty)
        let inflated = try q.inflated()
        for test in inflated.dossier.tests where test.timeMs != nil {
            guard case .array(let calls)? = test.args.first else { Issue.record("\(test.id) has no calls"); continue }
            #expect(calls.count > 100, "\(test.id) inflated to its calls")
        }
    }

    /// Everything a pilot holds back, in pieces long enough to mean something, leaving out what the project or the brief says
    /// itself (a bug's held-back words may be a file's name).
    static func heldPieces(_ q: CodebaseQuestion, _ held: CodebaseHeldBack) throws -> [String] {
        let open = (q.start.values.flatMap { $0.files.values } + q.start.values.flatMap { $0.files.keys } + [q.statement]
            + q.phases.flatMap { [$0.title, $0.brief] }).joined(separator: "\n")
        var pieces: [String] = []
        for bug in held.bugs { pieces += [bug.what] + bug.neverReveal + (bug.reported.map { [$0] } ?? []) }
        pieces += held.explain.map(\.key)
        pieces += q.dossier.tests.filter { !$0.visible }.map(\.id)
        let inflated = try q.inflated()
        for test in inflated.dossier.tests where test.timeMs != nil {
            let text = JSONValue.array(test.args).compactText
            pieces.append(String(text.dropFirst(text.count / 2).prefix(60)))
        }
        for files in held.reference.files.values {
            for (path, text) in files where !(q.start.values.contains { $0.files[path] == text }) {
                let startLines = Set(q.start.values.flatMap { $0.files.values }.flatMap { $0.split(separator: "\n").map { $0.trimmingCharacters(in: .whitespaces) } })
                pieces += text.split(separator: "\n").map { $0.trimmingCharacters(in: .whitespaces) }.filter { $0.count >= 30 && !startLines.contains($0) }
            }
        }
        for format in (held.chapter?.formats ?? [:]).values {
            for part in format.parts {
                let plain = part.html.replacingOccurrences(of: "<[^>]+>", with: " ", options: .regularExpression)
                pieces += plain.components(separatedBy: ". ").map { $0.trimmingCharacters(in: .whitespacesAndNewlines) }.filter { $0.count >= 40 }
            }
        }
        return pieces.filter { !$0.isEmpty && !open.localizedCaseInsensitiveContains($0) }
    }

    @Test(arguments: CodebasePilots.ids)
    func theAssistantsRequestHoldsNothingFromOutsideTheProject(id: String) async throws {
        let q = try CodebasePilots.question(id)
        let pieces = try Self.heldPieces(q, CodebasePilots.held(id))
        #expect(pieces.count > 20, "the check has something to look for")
        for format in q.formats where format.withAI {
            for language in q.languages {
                // The assistant searches everything and reads the files: what its lookups bring back is the project only.
                let files = (q.start[language]?.files.keys.sorted() ?? []).prefix(CodebaseLookup.maxLookups - 1)
                let model = CodebaseFakeModel(script: ["LOOKUP search ."] + files.map { "LOOKUP read \($0)" } + ["Done."])
                let session = try CodebaseSession(question: q, format: format, language: language, runner: CodebaseFakeRunner(),
                                                  clock: ManualClock(), assistant: CodebasePages.assistant(model))
                // Open every phase the format runs, so every brief is in the request.
                for _ in session.phases {
                    for question in session.openQuestions { try session.answer(question.id, "an answer") }
                    _ = await session.run()
                }
                #expect(session.progress.open.count == session.phases.count)
                try await session.ask("Walk me through the project.")
                #expect(session.chat.last?.lookups.count == files.count + 1)
                let request = try #require(model.requests.last)
                let sent = (request.system.map(\.text) + request.messages.map(\.text)).joined(separator: "\n")
                for piece in pieces {
                    #expect(!sent.localizedCaseInsensitiveContains(piece), "\(id) \(format) \(language): \"\(piece.prefix(80))\" reached the assistant")
                }
                #expect(!sent.contains("neverReveal") && !sent.contains("heldBack"))
            }
        }
    }

    // MARK: - The runner's limits on a real pilot

    static let runner = LocalCodeRunner(configuration: .forTests())
    /// The app's own limits (2 s a test), for the test that a scale test's own longer limit replaces them.
    static let appLimits = LocalCodeRunner(configuration: .init(workDirectory: TestCaches.runs, cacheDirectory: TestCaches.cppRuntime))

    static func require(_ language: CodeLanguage) async throws {
        if !TestInputs.need(await runner.availableLanguages().contains(language), language.displayName, run: "an install of \(language.displayName)") {
            try Test.cancel("\(language.displayName) is not installed on this Mac")
        }
    }

    /// Spreadsheet's long chain, with the dossier a scale run uses.
    static func longChain(stackMb: Int?) throws -> (ProblemDossier, TestCase) {
        let q = try CodebasePilots.question("spreadsheet-formulas").inflated()
        var chain = try #require(q.dossier.tests.first { $0.id == "scale-long-chain" })
        #expect(chain.stackMb == 8, "the scale phase's stack reaches its tests")
        chain.stackMb = stackMb
        let phases = Set(q.phases.map(\.id))
        return (q.dossier(forPhases: phases, tests: [chain]), chain)
    }

    @Test func aRecursiveSheetFailsTheLongChainOnAnEightMegabyteJavaStackAndTheReferencePasses() async throws {
        try await Self.require(.java)
        let (dossier, chain) = try Self.longChain(stackMb: 8)
        let recursive = try CodebasePilots.project("spreadsheet-formulas", "wrong/recursive-with-cache", language: .java, entry: "Sheet.java")
        let caught = await Self.runner.run(project: recursive, dossier: dossier, tests: [chain])
        #expect(caught.cases.first?.passed == false, "\(caught.summary) \(caught.message ?? "")")
        #expect(caught.cases.first?.status != .notRun, "it ran and failed: \(caught.summary)")

        let held = try CodebasePilots.held("spreadsheet-formulas")
        let reference = BuildProject(language: .java, files: try #require(held.reference.files["java"]), entry: "Sheet.java")
        let passed = await Self.runner.run(project: reference, dossier: dossier, tests: [chain])
        #expect(passed.status == .passed, "\(passed.summary) \(passed.message ?? "")")

        // The same recursion survives on a roomy stack: the phase's stackMb is what stops it. Not on the harness's own 64 MB, which it
        // only just fits: a machine slow to compile the methods runs more of them interpreted, on bigger frames, and overflows it.
        let (open, roomy) = try Self.longChain(stackMb: 256)
        let survives = await Self.runner.run(project: recursive, dossier: open, tests: [roomy])
        #expect(survives.status == .passed, "\(survives.summary) \(survives.message ?? "")")
    }

    @Test func testsOfPhasesWithDifferentStacksRunApartAndComeBackInOrder() async throws {
        try await Self.require(.java)
        let q = try CodebasePilots.question("spreadsheet-formulas").inflated()
        let held = try CodebasePilots.held("spreadsheet-formulas")
        let reference = BuildProject(language: .java, files: try #require(held.reference.files["java"]), entry: "Sheet.java")
        let tests = q.tests(ofPhases: ["fix", "scale"]).filter { $0.id == "scale-long-chain" || $0.id == "fix-column-after-z" || $0.id == "fix-column-zz" }
        #expect(Set(tests.map(\.stackMb)).count == 2)
        let result = await Self.runner.run(project: reference, dossier: q.dossier(forPhases: Set(q.phases.map(\.id)), tests: tests), tests: tests)
        #expect(result.status == .passed, "\(result.summary)")
        #expect(result.cases.map(\.testID) == tests.map(\.id))
    }

    @Test func theReferencePassesEveryScaleTestWithinItsOwnLimitNotTheRunnersTwoSeconds() async throws {
        try await Self.require(.python)
        let q = try CodebasePilots.question("spreadsheet-formulas").inflated()
        let held = try CodebasePilots.held("spreadsheet-formulas")
        let reference = BuildProject(language: .python, files: try #require(held.reference.files["python"]), entry: "solution.py")
        let tests = q.tests(ofPhases: ["scale"], examples: false)
        #expect(tests.contains { ($0.timeMs?.milliseconds(for: .python) ?? 0) > 2000 })
        let result = await Self.appLimits.run(project: reference, dossier: q.dossier(forPhases: Set(q.phases.map(\.id)), tests: tests), tests: tests)
        #expect(result.status == .passed, "\(result.summary) \(result.message ?? "")")
    }
}
