import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindRunner
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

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

    /// Whether the Publisher's dry run left hidden tests here. Only `scripts/bundle-shards.sh` with no flag does; the app build's `--live`
    /// bundle has the catalog without them, and a test that needs them skips, with that reason.
    static var hasPublishedTests: Bool {
        let folder = directory.deletingLastPathComponent().appending(path: "publish-work/out/t")
        return TestInputs.need(((try? FileManager.default.contentsOfDirectory(atPath: folder.path)) ?? []).isEmpty == false,
                               "the Publisher's hidden tests", run: "mac/scripts/bundle-shards.sh (with no flag)")
    }

    /// A question's hidden tests, as the Publisher's last dry run left them (`scripts/bundle-shards.sh`), put where the app keeps downloaded
    /// tests, as if the question had been practised before. False when there is no such file.
    @MainActor
    static func installTests(for id: String, in app: AppModel) -> Bool {
        guard let file = app.repo?.testsFile(id: id) else { return false }
        let source = directory.deletingLastPathComponent().appending(path: "publish-work/out/t/\(file.hash)")
        let folder = app.paths.root.appending(path: "tests", directoryHint: .isDirectory)
        try? FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
        return (try? FileManager.default.copyItem(at: source, to: folder.appending(path: file.hash))) != nil
    }

    /// The built catalog.
    static func library() -> ProblemLibrary {
        ProblemLibrary(catalogDirectories: [directory])
    }

    /// `transform` of every question of the built catalog, in the listing's order. Questions are read a few at a time, one per core,
    /// and each is dropped once `transform` has run: holding every dossier at once took several GB in each test that did.
    /// `hiddenTests: false` reads each without its hidden tests, nearly all of its bytes, for a check that doesn't look at them.
    static func eachDossier<T: Sendable>(hiddenTests: Bool, _ transform: @escaping @Sendable (ProblemDossier) throws -> T) async throws -> [T] {
        let library = library()
        let ids = library.list().problems.map(\.id)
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

    /// Puts every built question in the download folder under `root`, as if each had been
    /// opened once (a link, so nothing is copied).
    static func link(into root: URL) throws {
        let catalog = root.appending(path: "catalog", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: catalog, withIntermediateDirectories: true)
        try FileManager.default.createSymbolicLink(at: catalog.appending(path: "q"), withDestinationURL: directory.appending(path: "q"))
    }
}

/// Every request fails as it does with no connection, so an app under test never reaches a
/// real server.
final class OfflineURLProtocol: URLProtocol, @unchecked Sendable {
    static let session: URLSession = {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [OfflineURLProtocol.self]
        return URLSession(configuration: configuration)
    }()

    override class func canInit(with request: URLRequest) -> Bool { true }
    override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
    override func startLoading() { client?.urlProtocol(self, didFailWithError: URLError(.notConnectedToInternet)) }
    override func stopLoading() {}
}

/// A fresh temporary directory, removed when the value goes away.
/// Removed when the process ends, not when the test does: a test app's launch work can outlive a short test, and with its folder
/// gone it built catalog.db again from the shards (seconds of CPU, 160 MB) in a folder made anew, which nothing removed. 1,800 such
/// folders filled the disk on 28 Nov. Kept to the end, the folder still holds its clone of catalog.db, so that work finds it.
final class TemporaryDirectory: Sendable {
    let url: URL

    init(_ label: String = "opengrind-app-tests") {
        url = FileManager.default.temporaryDirectory.appending(path: "\(label)-\(UUID().uuidString)", directoryHint: .isDirectory)
        try? FileManager.default.createDirectory(at: url, withIntermediateDirectories: true)
        Self.made.withLock { $0.append(url) }
    }

    private static let made: Mutex<[URL]> = {
        atexit { for url in TemporaryDirectory.made.withLock({ $0 }) { try? FileManager.default.removeItem(at: url) } }
        sweepLeftovers()
        return Mutex([])
    }()

    /// What a process's last moments wrote after its folders went (a `tmp` folder, a sync state): small, but every run adds some.
    /// Folders of an earlier run, a day old, are removed at the first one made.
    private static func sweepLeftovers() {
        let temporary = FileManager.default.temporaryDirectory
        let dayAgo = Date().addingTimeInterval(-86_400)
        for name in (try? FileManager.default.contentsOfDirectory(atPath: temporary.path)) ?? [] where name.hasPrefix("opengrind-app-tests-") {
            let url = temporary.appending(path: name)
            guard let modified = (try? url.resourceValues(forKeys: [.contentModificationDateKey]))?.contentModificationDate, modified < dayAgo else { continue }
            try? FileManager.default.removeItem(at: url)
        }
    }
}

/// The app under test, as a test makes it: catalog.db comes from one copy made per test process, and the runner never asks this Mac
/// what is installed. Every test that needs an `AppModel` makes it here, so no test pays for the catalog build or a toolchain probe.
@MainActor
enum TestApp {
    static func make(options: LaunchOptions, runner: LocalCodeRunner = TestRunners.fake, defaults: UserDefaults = TestApp.defaults()) -> AppModel {
        if let root = options.resolvedDataRoot { FixtureCatalog.seed(root) }
        let app = AppModel(options: options, runner: runner, defaults: defaults)
        app.demoAssistantPacing = .instant
        app.preloadsSpeech = false
        app.codebaseKeepPause = nil
        app.roomCodeReadTimeout = hangLimit
        return app
    }

    /// A defaults suite of its own, empty: what one test app remembers is never read by another running beside it. A suite is a
    /// file in ~/Library/Preferences; it is removed when the process ends.
    nonisolated static func defaults() -> UserDefaults {
        let name = "opengrind-tests-\(UUID().uuidString)"
        Suites.made.withLock { $0.append(name) }
        let defaults = UserDefaults(suiteName: name) ?? .standard
        // As a Mac that has used the app: onboarding seen. A test of onboarding asks for it (`--onboarding`).
        defaults.set(true, forKey: AppModel.onboardingDefaultsKey)
        return defaults
    }

    private enum Suites {
        static let made: Mutex<[String]> = {
            atexit { for name in Suites.made.withLock({ $0 }) { UserDefaults.standard.removePersistentDomain(forName: name) } }
            return Mutex([])
        }()
    }
}

/// catalog.db built from the bundled shards once per test process, then cloned into each test app's data root before the app opens,
/// so `CatalogFile.ensureUsable` finds a good file and returns at once. Building it takes several seconds of CPU; done in every test
/// app at once, it starved everything else (seen 28 Nov). Tests of the build itself use `CatalogFile` directly.
enum FixtureCatalog {
    private static let template: URL? = {
        let folder = FileManager.default.temporaryDirectory.appending(path: "opengrind-fixture-catalog-\(UUID().uuidString)", directoryHint: .isDirectory)
        try? FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
        defer { if (try? FileManager.default.contentsOfDirectory(atPath: folder.path))?.contains("catalog.db") != true { try? FileManager.default.removeItem(at: folder) } }
        let server = ServerFile.config() ?? ServerConfig(host: ServerFile.defaultBaseURL.host() ?? "", fallback: nil, pointerKeys: [:], rescueKey: nil)
        guard let config = try? CatalogConfig.standard(directory: folder, server: server) else { return nil }
        let file = CatalogFile(config: config)
        guard (try? file.ensureUsable()) != nil || file.isUsable() else { return nil }
        atexit { FixtureCatalog.removeTemplate() }
        return folder
    }()

    private static func removeTemplate() {
        if let template { try? FileManager.default.removeItem(at: template) }
    }

    /// Puts the process's catalog.db (and the sync state that goes with it) into `root`, unless it has one.
    static func seed(_ root: URL) {
        guard let template, !FileManager.default.fileExists(atPath: root.appending(path: "catalog.db").path) else { return }
        try? FileManager.default.createDirectory(at: root, withIntermediateDirectories: true)
        for name in ["catalog.db", "sync-state.json"] {
            let source = template.appending(path: name)
            guard FileManager.default.fileExists(atPath: source.path) else { continue }
            // A clone: no blocks are copied until one side writes (APFS), so 150 apps cost the space of one.
            _ = copyfile(source.path, root.appending(path: name).path, nil, copyfile_flags_t(COPYFILE_CLONE))
        }
    }
}

/// Runners for test apps.
enum TestRunners {
    /// Says every language is installed and runs nothing: a test that isn't about running code never starts a process. The Python is
    /// one the run recorder won't use (below 3.9), so lessons have no live try. A test that runs code passes `real`.
    static let fake = LocalCodeRunner(
        configuration: LocalCodeRunner.Configuration(sandbox: false),
        toolchains: [
            Toolchain(language: .python, version: "Python 3.8.0", executable: "/usr/bin/false"),
            Toolchain(language: .cpp, version: "Apple clang 0 (test)", executable: "/usr/bin/false"),
            Toolchain(language: .java, version: "Java 0 (test)", executable: "/usr/bin/false", compiler: "/usr/bin/false"),
            Toolchain(language: .javascript, version: "Node 0 (test)", executable: "/usr/bin/false"),
        ])

    /// The real runner, one per test process, so this Mac is asked once what it has.
    static let real = LocalCodeRunner()
}

struct TimedOut: Error {}

/// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac with
/// every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
let hangLimit: Duration = .seconds(240)

/// Polls `condition` until it holds, failing the test as hung after `hangLimit`. Where the code under test can say when the thing
/// happened (a snapshot stream, a gate), await that instead.
func eventually(
    _ message: @autoclosure () -> String = "condition",
    sourceLocation: SourceLocation = #_sourceLocation, _ condition: () async -> Bool
) async throws {
    let deadline = ContinuousClock.now + hangLimit
    while ContinuousClock.now < deadline {
        if await condition() { return }
        try await Task.sleep(for: .milliseconds(20))
    }
    Issue.record("Timed out waiting for \(message())", sourceLocation: sourceLocation)
    throw TimedOut()
}

enum AppFixtures {
    /// A built catalog folder (`index.json`, `q/<id>.json`) holding one playable question, `add_up(a: int, b: int) -> int`.
    static func writeQuestion(id: String, title: String, to directory: URL) throws {
        let listing = """
            {"questions": [{"id": "\(id)", "title": "\(title)", "summary": "Add two numbers.", "domain": "dsa", "difficulty": "easy",
              "topics": {"primary": "math/arithmetic"}, "status": "verified", "modes": ["practice"]}]}
            """
        let page = """
            {
              "schema": 2, "id": "\(id)", "title": "\(title)", "summary": "Add two numbers.", "domain": "dsa",
              "difficulty": "easy", "topics": {"primary": "math/arithmetic", "also": []},
              "signature": {"kind": "function", "name": "add_up", "params": [{"name": "a", "type": "int"}, {"name": "b", "type": "int"}], "returns": "int"},
              "compare": {"mode": "exact"}, "hints": [], "neverReveal": [],
              "provenance": {"by": "human", "author": "tests", "at": "2026-10-01", "reviewer": null},
              "status": "verified", "statement": "Return `a + b`.", "figures": [],
              "solutions": {"approaches": [{"id": "direct", "name": "Direct", "idea": "Add them.", "time": "O(1)", "space": "O(1)", "optimal": true,
                "keyInsight": "Nothing to it.", "code": {"python": "def add_up(a, b):\\n    return a + b\\n"}}]},
              "editorial": "Add them.",
              "tests": {"examples": [{"id": "example-1", "args": {"a": 2, "b": 3}, "expected": 5}], "hidden": []}
            }
            """
        try FileManager.default.createDirectory(at: directory.appending(path: "q"), withIntermediateDirectories: true)
        try Data(listing.utf8).write(to: directory.appending(path: "index.json"))
        try Data(page.utf8).write(to: directory.appending(path: "q/\(id).json"))
    }

    /// A small dossier in our own words.
    static func dossier(id: String = "pair-gap", title: String = "Pair With Gap") -> ProblemDossier {
        ProblemDossier(
            id: id, title: title, difficulty: .easy, topics: ["arrays", "hashing"],
            statement: "Given a list of integers `nums` and an integer `k`, return true if two different positions hold values whose difference is exactly `k`.",
            examples: [Example(input: "nums = [1, 5, 3], k = 2", output: "true", explanation: "5 - 3 = 2")],
            constraints: ["1 <= len(nums) <= 10^5"],
            signature: .function(FunctionSignature(name: "has_pair_with_gap", params: [
                Param(name: "nums", type: .list(.int)), Param(name: "k", type: .int),
            ], returns: .bool)),
            clarifications: [Clarification(question: "Can the list be empty?", answer: "No.")],
            solutionLadder: [
                SolutionStep(id: "set", name: "Seen set", idea: "Remember values; look up x - k and x + k.",
                             timeComplexity: "O(n)", spaceComplexity: "O(n)", optimal: true,
                             keyInsight: "Look up the partner instead of scanning for it.",
                             referencePython: "def has_pair_with_gap(nums, k):\n    return True\n"),
            ],
            wrongApproaches: [],
            hints: [Hint(level: 1, text: "What do you know about the values you've passed?", when: "stuck")],
            tests: [TestCase(id: "ex1", args: [[1, 5, 3], 2], expected: true, visible: true)],
            followUps: [FollowUp(question: "What if it doesn't fit in memory?", goodAnswer: "Sort externally.")],
            timePlan: .standard45,
            rubric: [RubricItem(dimension: .problemSolving, strong: "Finds the set idea", weak: "Needs hints")],
            neverReveal: ["hash set"], vocabulary: ["nums"], interviewerNotes: "", provenance: "test fixture")
    }

    static func run(_ cases: [(id: String, passed: Bool, visible: Bool)], status: RunResult.Status, message: String? = nil) -> RunResult {
        RunResult(status: status, language: .python, cases: cases.map {
            CaseResult(testID: $0.id, passed: $0.passed, visible: $0.visible, args: [1], expected: 1, actual: $0.passed ? 1 : 2)
        }, message: message, wallTimeMs: 1500)
    }
}
