import Foundation
import OpenGrindCore
import Synchronization
import Testing
@testable import OpenGrindDossier

// The Codebase room's core with no view, on small pages made here in our own words. Every model is a fake:
// nothing here reaches a real model or an API key.

/// Passes the tests it is told to, and remembers what each run was given.
final class CodebaseFakeRunner: CodeRunner {
    struct Call: Sendable {
        var tests: [String]
        var methods: [String]
        var files: [String: String]
    }

    private let calls = Mutex<[Call]>([])
    private let failing = Mutex<Set<String>>([])
    private let outcomes = Mutex<[String: CaseResult.Outcome]>([:])

    func fail(_ ids: Set<String>) { failing.withLock { $0 = ids }; outcomes.withLock { $0 = [:] } }
    /// Fails `id` the way `outcome` says: a wrong answer, a timeout, a crash.
    func fail(_ id: String, as outcome: CaseResult.Outcome) {
        failing.withLock { _ = $0.insert(id) }
        outcomes.withLock { $0[id] = outcome }
    }
    var runs: [Call] { calls.withLock { $0 } }

    func availableLanguages() async -> [CodeLanguage] { [.python, .java] }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        await run(project: BuildProject(language: language, files: ["solution.py": code], entry: "solution.py"), dossier: dossier, tests: tests)
    }

    func run(project: BuildProject, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        let methods: [String] = if case .design(let d) = dossier.signature { d.methods.map(\.name) } else { [] }
        calls.withLock { $0.append(Call(tests: tests.map(\.id), methods: methods, files: project.files)) }
        let failing = failing.withLock { $0 }
        let outcomes = outcomes.withLock { $0 }
        let cases = tests.map { test in
            CaseResult(testID: test.id, passed: !failing.contains(test.id), visible: test.visible, args: test.args, expected: test.expected,
                       actual: failing.contains(test.id) ? .string("wrong") : test.expected, stdout: "", error: nil, timeMs: 1,
                       outcome: failing.contains(test.id) ? (outcomes[test.id] ?? .wrong) : .passed)
        }
        return RunResult(status: cases.allSatisfy(\.passed) ? .passed : .failed, language: project.language, cases: cases, wallTimeMs: 1)
    }
}

/// Answers every request with the next scripted text, word by word, and keeps the requests. Each event is handed out only when
/// the caller asks for it, so `read` says how far each call was read.
final class CodebaseFakeModel: ChatModel {
    let providerName = "fake"
    private let replies = Mutex<[String]>([])
    private let seen = Mutex<[ChatRequest]>([])
    private let stops = Mutex<[ChatCompletion.StopReason]>([])
    private let taken = Mutex<[(read: Int, of: Int)]>([])

    init(_ replies: String...) { self.replies.withLock { $0 = replies } }
    init(script replies: [String]) { self.replies.withLock { $0 = replies } }

    /// How each reply ends, in order; a reply past the list ends its turn.
    func ending(_ reasons: ChatCompletion.StopReason...) -> CodebaseFakeModel {
        stops.withLock { $0 = reasons }
        return self
    }

    var requests: [ChatRequest] { seen.withLock { $0 } }
    /// For each call, how many of its events the caller read, and how many it had.
    var read: [(read: Int, of: Int)] { taken.withLock { $0 } }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        seen.withLock { $0.append(request) }
        let text = replies.withLock { $0.isEmpty ? "All right." : $0.removeFirst() }
        let stop = stops.withLock { $0.isEmpty ? ChatCompletion.StopReason.endTurn : $0.removeFirst() }
        var events: [ChatEvent] = []
        var rest = Substring(text)
        while !rest.isEmpty {
            let word = rest.prefix(7)
            events.append(.textDelta(String(word)))
            rest = rest.dropFirst(word.count)
        }
        events.append(.completed(ChatCompletion(text: text, stopReason: stop, usage: Usage(), totalTime: 0.1, model: request.model)))
        let call = taken.withLock { $0.append((0, events.count)); return $0.count - 1 }
        return AsyncThrowingStream(unfolding: { [self, events] in
            let next = self.taken.withLock { counts -> Int in
                let next = counts[call].read
                if next < events.count { counts[call].read += 1 }
                return next
            }
            return next < events.count ? events[next] : nil
        })
    }
}

/// A chat model whose stream ends with text and no ending at all.
struct CodebaseNoEndingModel: ChatModel {
    let providerName = "no-ending"
    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        AsyncThrowingStream { continuation in
            continuation.yield(.textDelta("Some words"))
            continuation.finish()
        }
    }
}

/// A chat model that records a failure if anything asks it anything.
struct CodebaseTripwireModel: ChatModel {
    let providerName = "tripwire"
    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        Issue.record("a model was asked: \(request.purpose)")
        return AsyncThrowingStream { $0.finish(throwing: CancellationError()) }
    }
}

enum CodebasePages {
    /// Raw DEFLATE of `value`'s JSON in base64, as the catalog build stores a large test's calls.
    static func packed(_ value: Any) -> [String: Any] {
        let json = try! JSONSerialization.data(withJSONObject: value)
        let deflated = try! (json as NSData).compressed(using: .zlib) as Data
        return ["deflate": deflated.base64EncodedString(), "bytes": json.count]
    }

    static func test(_ id: String, _ phase: String, calls: [String] = ["Counter", "add", "total"], inputs: [[Any]] = [[], ["a"], []],
                     expected: [Any] = [NSNull(), NSNull(), 1]) -> [String: Any] {
        ["id": id, "phase": phase, "args": ["calls": calls, "inputs": inputs], "expected": expected]
    }

    /// A tally project: fix, build and scale, or explain, fix and speed-up.
    static func page(reading: Bool = false, longFile: Int = 3) -> Data {
        let phases: [[String: Any]] = reading
            ? [["id": "explain", "title": "Explain", "kind": "explain", "brief": "Say what the counter does."],
               ["id": "fix", "title": "Fix", "kind": "fix", "brief": "Make the failing tests pass."],
               ["id": "speed-up", "title": "Speed up", "kind": "speed-up", "brief": "Make it fast.", "stackMb": 8]]
            : [["id": "fix", "title": "Fix", "kind": "fix", "brief": "Make the failing tests pass."],
               ["id": "build", "title": "Build", "kind": "build", "brief": "Add reset."],
               ["id": "scale", "title": "Scale", "kind": "scale", "brief": "Make it fast.", "stackMb": 8]]
        let last = reading ? "speed-up" : "scale"
        let second = reading ? "fix" : "build"
        let methods: [[String: Any]] = [
            ["name": "add", "params": [["name": "word", "type": "string"]], "returns": "void", "phase": "fix"],
            ["name": "total", "params": [], "returns": "int", "phase": "fix"],
            ["name": "reset", "params": [], "returns": "void", "phase": reading ? "fix" : "build"],
        ]
        let body = (1...longFile).map { "    # line \($0)" }.joined(separator: "\n")
        var examples = [test("ex-fix", "fix"), test("ex-second", second), test("ex-last", last)]
        if !reading { examples.removeLast() }
        let page: [String: Any] = [
            "id": "tally", "title": "Tally", "summary": "A word counter.", "difficulty": "easy", "track": "projects", "topic": "tools",
            "domain": "codebase", "statement": "You have joined the team that owns a word counter.",
            "formats": reading ? ["code-reading", "on-your-own"] : ["inherited-project", "assessment", "on-your-own"],
            "signature": ["kind": "class", "name": "Counter", "constructor": [], "methods": methods],
            "compare": ["mode": "exact"], "limits": ["timeMs": 2000, "memoryMb": 256],
            "codebase": [
                "phases": phases,
                "start": [
                    "python": ["entry": "solution.py", "files": [
                        "solution.py": "from tally.counter import Counter\n",
                        "tally/counter.py": "class Counter:\n\(body)\n    def add(self, word):\n        pass\n",
                    ]],
                    "java": ["entry": "Counter.java", "files": ["Counter.java": "class Counter {}\n"]],
                ],
                "explain": reading ? [["id": "what-it-counts", "phase": "explain", "question": "What does add count?"],
                                      ["id": "when-it-resets", "phase": "explain", "question": "When does the total go back?"]] : [],
            ],
            "tests": [
                "examples": examples,
                "hidden": [test("hid-fix", "fix"), test("hid-second", second), test("hid-last", last),
                           ["id": "big-\(last)", "phase": last, "timeMs": ["python": 9000, "java": 3000],
                            "args": packed(["calls": ["Counter", "add", "total"], "inputs": [[], ["b"], []]]),
                            "expected": ["sha256": String(repeating: "0", count: 64), "bytes": 12]]],
            ],
            // A locally built file still carries what the room holds back; reading the question must leave it out.
            "heldBack": [
                "bugs": [["id": "T1", "what": "add skips every word", "tests": ["ex-fix"], "neverReveal": ["skips every word"], "phase": "fix"]],
                "explain": reading ? [["id": "what-it-counts", "phase": "explain", "key": "every word given, repeats included"]] : [],
                "reference": ["code": ["python": "class Counter: reference-only"], "files": ["python": ["tally/counter.py": "reference-only"]]],
            ],
        ]
        return try! JSONSerialization.data(withJSONObject: page)
    }

    static func question(reading: Bool = false, longFile: Int = 3) throws -> CodebaseQuestion {
        try CodebasePage.question(page: page(reading: reading, longFile: longFile))
    }

    static func assistant(_ fast: any ChatModel, strong: (any ChatModel)? = nil) -> CodebaseAssistantModels {
        CodebaseAssistantModels(fast: .init(client: fast, model: "fast-model"), strong: strong.map { .init(client: $0, model: "strong-model") })
    }
}

@Suite("Codebase: loading a page")
struct CodebaseLoadingTests {
    @Test func aPageReadsIntoPhasesProjectsAndTests() throws {
        let q = try CodebasePages.question()
        #expect(q.formats == [.inheritedProject, .assessment, .onYourOwn])
        #expect(q.phases.map(\.kind) == [.fix, .build, .scale])
        #expect(q.phases.last?.stackMb == 8)
        #expect(q.languages == [.python, .java])
        #expect(q.start[.python]?.entry == "solution.py")
        #expect(q.methodPhases["reset"] == "build")
        #expect(!q.testsMissing)
        let big = try #require(q.dossier.tests.first { $0.id == "big-scale" })
        #expect(big.timeMs?.milliseconds(for: .java) == 3000 && big.timeMs?.milliseconds(for: .python) == 9000)
        #expect(big.stackMb == 8, "a test runs on its phase's stack")
        #expect(big.args.isEmpty && q.packedTests["big-scale"] != nil, "a large test stays packed until a run needs it")
        #expect(q.dossier.tests.first { $0.id == "hid-fix" }?.stackMb == nil)
    }

    @Test func aLargeTestIsInflatedBeforeARun() throws {
        let q = try CodebasePages.question().inflated()
        let big = try #require(q.dossier.tests.first { $0.id == "big-scale" })
        #expect(big.args == [["Counter", "add", "total"], [[], ["b"], []]])
        #expect(q.packedTests.isEmpty)
        #expect(throws: CodebaseQuestion.InflateError.self) { try CodebaseQuestion.inflate("not base64!", test: "x") }
    }

    @Test func theHeldBackPartIsReadOnlyOnPurpose() throws {
        let held = try #require(try CodebasePage.heldBack(inQuestionFile: CodebasePages.page()))
        #expect(held.bugs.map(\.id) == ["T1"])
        #expect(held.reference.code["python"] == "class Counter: reference-only")
        // A served page has none.
        var object = try JSONSerialization.jsonObject(with: CodebasePages.page()) as! [String: Any]
        object["heldBack"] = nil
        #expect(try CodebasePage.heldBack(inQuestionFile: JSONSerialization.data(withJSONObject: object)) == nil)
    }

    @Test func withoutHiddenTestsTheQuestionStillReads() throws {
        var object = try JSONSerialization.jsonObject(with: CodebasePages.page()) as! [String: Any]
        var tests = object["tests"] as! [String: Any]
        tests["hidden"] = nil
        object["tests"] = tests
        let page = try JSONSerialization.data(withJSONObject: object)
        let q = try CodebasePage.question(page: page)
        #expect(q.testsMissing && q.dossier.tests.allSatisfy(\.visible))
        // The served hidden tests file puts them back.
        let hidden = try JSONSerialization.data(withJSONObject: [CodebasePages.test("hid-fix", "fix")])
        let joined = try CodebasePage.question(page: page, hiddenTests: hidden)
        #expect(!joined.testsMissing && joined.dossier.tests.contains { $0.id == "hid-fix" && !$0.visible })
    }

    @Test func formatsRunTheirPhases() throws {
        let q = try CodebasePages.question()
        #expect(q.phases(for: .inheritedProject).map(\.id) == ["fix", "build", "scale"])
        #expect(q.phases(for: .assessment).map(\.id) == ["fix", "build"], "Assessment shows only fix and build")
        let reading = try CodebasePages.question(reading: true)
        #expect(reading.phases(for: .codeReading).map(\.id) == ["explain", "fix", "speed-up"])
        #expect(reading.phases(for: .onYourOwn).map(\.id) == ["explain", "fix", "speed-up"])
        #expect(CodebaseFormat.inheritedProject.runs(reading.phases[0]) == false, "an explain phase runs only in Code reading and On your own")
        #expect(CodebaseFormat.formats(bits: 1 | 4 | 8) == [.inheritedProject, .assessment, .onYourOwn])
    }
}

@Suite("Codebase: phases")
@MainActor
struct CodebasePhaseTests {
    @Test func aRunJudgesTheExamplesAndAScalePhasesLargeTestsAndOpensTheNextWhenAllPass() async throws {
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(question: CodebasePages.question(), format: .onYourOwn, language: .python, runner: runner, clock: ManualClock())
        #expect(session.progress.open.map(\.id) == ["fix"])
        #expect(session.visibleTests.map(\.id) == ["ex-fix"], "the tests view shows only the open phases' examples")

        runner.fail(["ex-fix"])
        let first = try #require(await session.run())
        #expect(first.opened == nil)
        #expect(runner.runs[0].tests == ["ex-fix"], "a run of the round judges no hidden test")
        #expect(runner.runs[0].methods == ["add", "total"], "a method arrives with its phase")

        runner.fail([])
        let second = try #require(await session.run())
        #expect(second.opened == "build")
        #expect(session.progress.current?.brief == "Add reset.")
        #expect(session.progress.locked.map(\.title) == ["Scale"])

        _ = await session.run()
        #expect(runner.runs[2].tests == ["ex-fix", "ex-second"])
        #expect(runner.runs[2].methods == ["add", "total", "reset"])
        #expect(session.progress.open.map(\.id) == ["fix", "build", "scale"])

        _ = await session.run()
        #expect(runner.runs[3].tests == ["ex-fix", "ex-second", "big-scale"], "the scale phase's large test runs, its hidden edge test doesn't")
        #expect(session.progress.isComplete)
        let kinds = session.log.lines.map(\.action.kind)
        #expect(kinds == ["run", "run", "phase-opened", "run", "phase-opened", "run"])
        // A run line counts only what the run judged.
        var counts: [Int] = []
        for line in session.log.lines { if case .run(_, _, let of) = line.action { counts.append(of) } }
        #expect(counts == [1, 1, 2, 3])
        if case .run(let phase, let passed, let of) = session.log.lines[0].action {
            #expect(phase == "fix" && passed == 0 && of == 1)
        }
    }

    @Test func aFailingHiddenEdgeTestNeitherShowsNorHoldsAPhaseShut() async throws {
        let runner = CodebaseFakeRunner()
        runner.fail(["hid-fix", "hid-second", "hid-last"])
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python, runner: runner,
                                          clock: ManualClock(), assistant: CodebasePages.assistant(CodebaseFakeModel()))
        for _ in 0..<3 { _ = await session.run() }
        #expect(session.progress.isComplete, "the gate is the examples and the large tests")
        let judged = runner.runs.flatMap(\.tests)
        #expect(!judged.contains { $0.hasPrefix("hid-") }, "no hidden edge test ran during the round")
        let seen = "\(session.lastRun.map { $0.result.cases.map(\.testID) } ?? []) \(session.log.lines) \(session.attempt().lastRun?.phases ?? [])"
        #expect(!seen.contains("hid-"), "no hidden edge test's id or result reached the room before Finish")
        #expect(session.attempt().lastRun?.outcomes?.allSatisfy { $0.hidden.total == 0 } == true, "and none is counted")
        #expect(session.phasesPassed.isEmpty && session.attempt().phasesPassed.isEmpty, "nothing is passed before the judge")
    }

    // 27 Nov: two large tests failed on wrong answers, the room showed a time and a cross, and the person went after speed.
    @Test func aRunSaysWhyEachTestFailedAndTheWorkLogKeepsIt() async throws {
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(question: CodebasePages.question(), format: .onYourOwn, language: .python, runner: runner, clock: ManualClock())
        _ = await session.run(); _ = await session.run()
        runner.fail("big-scale", as: .wrong)
        runner.fail("ex-fix", as: .timeout)
        let run = try #require(await session.run())
        let line = try #require(session.log.lines.last)
        #expect(line.failed?.text == "1 wrong answer, 1 too slow")
        #expect(session.log.lines.dropLast().allSatisfy { $0.failed == nil }, "runs that passed say nothing")
        let json = try session.log.jsonLines()
        #expect(json.contains(#""failed":{"slow":1,"wrong":1}"#))
        #expect(try CodebaseWorkLog.parse(jsonLines: json).lines.last?.failed == line.failed, "it reads back")
        // The phase's verdict counts the same causes, and no test is named.
        let scale = try #require(run.outcomes(order: session.question.phases).first { $0.phase == "scale" })
        #expect(scale.failed?.text == "1 wrong answer")
        #expect(!json.contains("big-scale") && !json.contains("ex-fix"))
        // A project that never built says its tests didn't run, not that they were slow.
        #expect(CodebaseFailures([CaseResult(notRun: session.question.dossier.tests[0])]).text == "1 didn't run")
        #expect(CodebaseTestFailure(.memoryLimit)?.label == "out of memory" && CodebaseTestFailure(.error)?.label == "crashed")
    }

    @Test func aFailingLargeTestHoldsTheScaleOrSpeedUpPhaseShut() async throws {
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(question: CodebasePages.question(), format: .onYourOwn, language: .python, runner: runner, clock: ManualClock())
        _ = await session.run(); _ = await session.run()
        runner.fail(["big-scale"])
        let run = try #require(await session.run())
        #expect(!session.progress.isDone(try #require(session.question.phase("scale"))))
        #expect(run.outcomes(order: session.question.phases).last?.large == .init(passed: 0, total: 1))

        // Code reading's speed-up phase runs its large tests too; its fix phase runs only its examples.
        let reading = try CodebaseSession(question: CodebasePages.question(reading: true), format: .onYourOwn, language: .python,
                                          runner: runner, clock: ManualClock())
        try reading.answer("what-it-counts", "words")
        try reading.answer("when-it-resets", "on reset")
        runner.fail([])
        _ = await reading.run()
        #expect(runner.runs.last?.tests == ["ex-fix", "ex-second"])
        runner.fail(["big-speed-up"])
        _ = await reading.run()
        #expect(runner.runs.last?.tests == ["ex-fix", "ex-second", "ex-last", "big-speed-up"])
        #expect(!reading.progress.isComplete)
    }

    @Test func finishJudgesEveryTestOfTheOpenPhasesAndThatVerdictIsTheRecord() async throws {
        let runner = CodebaseFakeRunner()
        let clock = ManualClock()
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python, runner: runner,
                                          clock: clock, assistant: CodebasePages.assistant(CodebaseFakeModel()))
        for _ in 0..<3 { _ = await session.run() }
        let lines = session.log.lines.count
        runner.fail(["hid-second"])
        let verdict = try #require(await session.finish())
        #expect(runner.runs.last?.tests == ["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"])
        #expect(session.log.lines.count == lines, "Finish's judge is no line of the work log")
        let outcomes = verdict.outcomes(order: session.question.phases)
        #expect(outcomes.map(\.phase) == ["fix", "build", "scale"])
        #expect(outcomes[1].hidden == .init(passed: 0, total: 1) && outcomes[1].examples == .init(passed: 1, total: 1) && !outcomes[1].passed)
        #expect(outcomes[2].large == .init(passed: 1, total: 1) && outcomes[2].hidden == .init(passed: 1, total: 1))
        #expect(session.progress.passed == ["fix", "build", "scale"], "the gate passed all three")
        #expect(session.phasesPassed == ["fix", "scale"], "the judge didn't pass build")
        let attempt = session.attempt()
        #expect(attempt.phasesPassed == ["fix", "scale"] && attempt.verdict?.outcomes == outcomes)
        #expect(attempt.verdict?.result.cases.first { $0.testID == "hid-second" }?.args == [], "hidden inputs aren't kept in the record")
        // Finish judges once; the room runs nothing after it.
        #expect(await session.finish() == verdict && runner.runs.count == 4)
        #expect(await session.run() == nil)
    }

    @Test func finishWithoutTheHiddenTestsJudgesNothing() async throws {
        var question = try CodebasePages.question()
        question.testsMissing = true
        question.dossier.tests.removeAll { !$0.visible }
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: runner, clock: ManualClock())
        _ = await session.run()
        #expect(await session.finish() == nil && runner.runs.count == 1)
        #expect(session.attempt().verdict == nil && session.phasesPassed.isEmpty)
    }

    @Test func aRunStoppedEarlyOpensNothing() throws {
        let q = try CodebasePages.question()
        var progress = CodebaseProgress(question: q, format: .inheritedProject)
        let tests = q.tests(ofPhases: ["fix"])
        let dossier = q.dossier(forPhases: ["fix"], tests: tests)
        let compiled = RunResult(status: .compileError, language: .python, cases: [], wallTimeMs: 1).covering(tests)
        #expect(progress.record(compiled, dossier: dossier) == nil)
        #expect(progress.open.count == 1)
    }

    @Test func assessmentSubmitJudgesEveryHiddenTestScaleIncluded() async throws {
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(
            question: CodebasePages.question(), format: .assessment, language: .python, runner: runner, clock: ManualClock(),
            assistant: CodebasePages.assistant(CodebaseFakeModel()))
        #expect(session.phases.map(\.id) == ["fix", "build"])
        _ = await session.run()
        _ = await session.run()
        #expect(session.progress.isComplete)
        #expect(runner.runs.map(\.tests) == [["ex-fix"], ["ex-fix", "ex-second"]], "an assessment's runs judge the examples only")
        runner.fail(["hid-second"])
        let submitted = try await session.submit()
        #expect(runner.runs.last?.tests == ["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"])
        #expect(submitted.result.cases.count == 6)
        #expect(session.submission != nil && session.verdict == nil)
        #expect(!session.log.lines.contains { $0.action.kind == "run" && $0.id > 4 }, "Submit isn't a run of the open phases")
        #expect(session.phasesPassed == ["fix"], "Submit's verdict, over the two phases an assessment shows")
        #expect(await session.finish() == submitted)
        #expect(runner.runs.count == 3, "Finish after Submit judges nothing more")
    }

    @Test func assessmentFinishWithoutSubmitHandsTheWorkIn() async throws {
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(
            question: CodebasePages.question(), format: .assessment, language: .python, runner: runner, clock: ManualClock(),
            assistant: CodebasePages.assistant(CodebaseFakeModel()))
        _ = await session.run()
        let finished = try #require(await session.finish(), "Finish without Submit submits, so the attempt is judged")
        #expect(runner.runs.last?.tests == ["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"])
        #expect(session.submission == finished && session.verdict == nil)
        #expect(await session.finish() == finished)
        #expect(runner.runs.count == 2)
    }

    @Test func submitIsAssessmentsOnly() async throws {
        let session = try CodebaseSession(question: CodebasePages.question(), format: .onYourOwn, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock())
        await #expect(throws: CodebaseSessionError.notAnAssessment) { try await session.submit() }
    }

    @Test func explainOpensTheNextPhaseOnceEveryQuestionHasAnAnswer() async throws {
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(question: CodebasePages.question(reading: true), format: .onYourOwn, language: .python,
                                          runner: runner, clock: ManualClock(), heldBack: {
                                              try #require(try CodebasePage.heldBack(inQuestionFile: CodebasePages.page(reading: true)))
                                          })
        #expect(await session.run() == nil, "an explain phase has nothing to run")
        #expect(session.openQuestions.map(\.id) == ["what-it-counts", "when-it-resets"])
        #expect(try await session.revealKey(for: "what-it-counts") == nil, "no key before an answer")
        try session.answer("what-it-counts", "every word")
        #expect(session.progress.open.count == 1)
        #expect(try await session.revealKey(for: "what-it-counts") == "every word given, repeats included", "On your own shows the key after an answer")
        try session.answer("when-it-resets", "   ")
        #expect(session.progress.open.count == 1, "an empty answer isn't one")
        try session.answer("when-it-resets", "on reset")
        #expect(session.progress.open.map(\.id) == ["explain", "fix"])
        #expect(session.log.lines.last?.action == .phaseOpened(phase: "fix"))
        #expect(throws: CodebaseSessionError.unknownQuestion("nope")) { try session.answer("nope", "x") }
    }

    @Test func withAIExplainAnswersAreKeptAndNoKeyIsShown() async throws {
        let session = try CodebaseSession(
            question: CodebasePages.question(reading: true), format: .codeReading, language: .python, runner: CodebaseFakeRunner(),
            clock: ManualClock(), assistant: CodebasePages.assistant(CodebaseFakeModel()),
            heldBack: { Issue.record("a With AI room loaded what it holds back"); throw CancellationError() })
        try session.answer("what-it-counts", "every word")
        try session.answer("when-it-resets", "on reset")
        #expect(try await session.revealKey(for: "what-it-counts") == nil)
        #expect(session.attempt().answers == ["what-it-counts": "every word", "when-it-resets": "on reset"])
    }
}

@Suite("Codebase: the assistant")
@MainActor
struct CodebaseAssistantTests {
    @Test func onYourOwnNeverReachesAModel() async throws {
        let q = try CodebasePages.question()
        #expect(throws: CodebaseSessionError.assistantNotAllowed) {
            try CodebaseSession(question: q, format: .onYourOwn, language: .python, runner: CodebaseFakeRunner(),
                                assistant: CodebasePages.assistant(CodebaseTripwireModel()))
        }
        let session = try CodebaseSession(question: q, format: .onYourOwn, language: .python, runner: CodebaseFakeRunner(), clock: ManualClock())
        await #expect(throws: CodebaseSessionError.noAssistant) { try await session.ask("help") }
        #expect(throws: CodebaseSessionError.assistantMissing) {
            try CodebaseSession(question: q, format: .inheritedProject, language: .python, runner: CodebaseFakeRunner())
        }
    }

    @Test func theRequestHoldsTheBriefAndTheFileListAndNothingElse() async throws {
        // A search for everything and a read of every file: what comes back is the project's files and nothing else.
        let model = CodebaseFakeModel("LOOKUP search .", "LOOKUP read tally/counter.py", "LOOKUP read solution.py", "Look at add in tally/counter.py:3.")
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        session.edit(file: "tally/counter.py", text: "class Counter:\n    edited now\n")
        try await session.ask("Why does total stay at zero?")
        #expect(model.requests.count == 4)
        let request = try #require(model.requests.first)
        #expect(request.purpose == .assistant && request.model == "fast-model")
        let system = request.system.map(\.text).joined()
        #expect(system.contains("You have joined the team that owns a word counter."))
        #expect(system.contains("Make the failing tests pass."))
        #expect(!system.contains("Add reset."), "a locked phase's brief stays out")
        #expect(system.contains("tally/counter.py (2 lines)") && system.contains("solution.py (1 line)"), "the file list, with lengths")
        #expect(!system.contains("edited now") && !system.contains("from tally.counter import"), "no file's text")
        #expect(!system.contains("=== tally/counter.py ==="))
        #expect(model.requests.last?.messages.map(\.text).joined().contains("edited now") == true, "a lookup reads the files as they are now")
        for request in model.requests {
            let sent = request.system.map(\.text).joined() + request.messages.map(\.text).joined()
            for held in ["skips every word", "T1", "reference-only", "hid-fix", "big-scale", "ex-fix", "every word given"] {
                #expect(!sent.contains(held), "\(held) reached the assistant")
            }
        }
        #expect(PromptLibrary.placeholders(in: system).isEmpty)
    }

    @Test func aReadGivesAtMost200LinesAndSaysWhenItCuts() async throws {
        let model = CodebaseFakeModel("LOOKUP read tally/counter.py", "It is long.")
        let session = try CodebaseSession(question: CodebasePages.question(longFile: 260), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        try await session.ask("What is in counter.py?")
        #expect(try #require(model.requests.first).system.map(\.text).joined().contains("tally/counter.py (263 lines)"))
        let result = try #require(model.requests.last?.messages.last?.text)
        #expect(result.contains("200: ") && result.contains("# line 199") && !result.contains("201: "))
        #expect(result.contains("Cut at 200 lines. Read from line 201 for more."))
        #expect(session.chat[0].lookups.first?.summary == "Read counter.py, lines 1–200")
    }

    @Test func assessmentRepliesHaveTheirCodeBlocksCutToThreeLines() async throws {
        let long = (1...10).map { "    step_\($0)()" }.joined(separator: "\n")
        let model = CodebaseFakeModel("Try this:\n```python\n\(long)\n```\nThen run it.\n```python\nx = 1\n```")
        let session = try CodebaseSession(question: CodebasePages.question(), format: .assessment, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        let turn = try await session.ask("Write it all for me")
        #expect(turn.reply.codeBlocks[0].split(separator: "\n").count == 3)
        #expect(turn.reply.text.contains("step_3()") && !turn.reply.text.contains("step_4()"))
        #expect(turn.reply.text.contains(CodebaseReply.cutNote(limit: 3)))
        #expect(turn.reply.text.contains("Then run it."), "text after a cut block stays")
        #expect(turn.reply.codeBlocks[1] == "x = 1")
        #expect(turn.reply.cutBlocks == [0])
        let system = try #require(model.requests.first).system.map(\.text).joined()
        #expect(system.contains("at most 3 lines"), "the model is told the limit too")
        if case .reply(_, _, let codeLines) = session.log.lines.last?.action { #expect(codeLines == 4) }
        // In the other formats a block is left whole.
        let open = CodebaseReply(raw: "```python\n\(long)\n```", codeBlockLines: nil)
        #expect(open.codeBlocks[0].split(separator: "\n").count == 10)
    }

    @Test func aCutBlockIsNeverShownWholeWhileItStreams() {
        let partial = "```python\n" + (1...9).map { "a\($0)" }.joined(separator: "\n")
        let reply = CodebaseReply(raw: partial, codeBlockLines: 6)
        #expect(!reply.text.contains("a7"))
        #expect(reply.text.contains(CodebaseReply.cutNote(limit: 6)))
    }

    // The 27 Nov cut: a reply of 468 characters stopped at the output limit inside a code block and was kept as done.
    @Test func aReplyThatStopsAtTheLimitIsKeptAndMarkedCut() async throws {
        let model = CodebaseFakeModel("The fix:\n```python\ndef add(self, word):\n    self.n +").ending(.maxTokens)
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        let turn = try await session.ask("Give me the fix")
        #expect(turn.cut == .limit && turn.state == .done)
        #expect(turn.reply.text.hasSuffix("self.n +"))
        #expect(try #require(model.requests.first).maxTokens >= 16_000, "thinking counts against the cap")
        #expect(session.log.lines.map(\.action.kind) == ["prompt", "reply"])
        // Saved with the chat, and a turn saved before `cut` existed still reads.
        let data = try JSONEncoder().encode(turn)
        #expect(try JSONDecoder().decode(CodebaseChatTurn.self, from: data).cut == .limit)
        var old = try #require(JSONSerialization.jsonObject(with: data) as? [String: Any])
        old.removeValue(forKey: "cut")
        #expect(try JSONDecoder().decode(CodebaseChatTurn.self, from: JSONSerialization.data(withJSONObject: old)).cut == nil)
    }

    @Test func continueCarriesTheSameReplyOnFromWhereItStopped() async throws {
        let model = CodebaseFakeModel("The fix:\n```python\ndef add(self, word):\n    self.n +", " 1\n```\nThat is all.").ending(.maxTokens, .endTurn)
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        var seen: [CodebaseWorkLogLine] = []
        session.onLine = { seen.append($0) }
        let first = try await session.ask("Give me the fix")
        let line = try #require(first.replyLine)
        let linesBefore = session.log.lines.count
        let turn = try await session.continueReply()
        #expect(session.chat.count == 1 && turn.id == first.id, "one reply, grown")
        #expect(turn.cut == nil && turn.state == .done && turn.replyLine == line)
        #expect(turn.raw == "The fix:\n```python\ndef add(self, word):\n    self.n + 1\n```\nThat is all.")
        #expect(turn.reply.codeBlocks == ["def add(self, word):\n    self.n + 1"])
        #expect(session.log.lines.count == linesBefore, "the reply's own line grows; no new one")
        if case .reply(_, let lines, let codeLines) = session.log.lines[line - 1].action { #expect(lines == turn.reply.lineCount && codeLines == 2) }
        #expect(seen.last?.id == line, "the interviewer hears the line again")
        // What the model was sent: the prompt, the partial reply as its own, and the ask to carry on.
        let sent = try #require(model.requests.last).messages
        #expect(sent.map(\.role) == [.user, .assistant, .user])
        #expect(sent[0].text == "Give me the fix" && sent[1].text == first.raw)
        #expect(sent[2].text.contains("stopped before it was finished") && PromptLibrary.placeholders(in: sent[2].text).isEmpty)
        await #expect(throws: CodebaseSessionError.nothingToContinue) { try await session.continueReply() }
        // The next prompt carries the whole reply as history.
        try await session.ask("Thanks")
        #expect(model.requests.last?.messages.map(\.text).contains(turn.raw) == true)
    }

    @Test func aCutReplyCanBeCutAgainAndOnlyTheNewestCanContinue() async throws {
        let model = CodebaseFakeModel("one two", " three", "other").ending(.maxTokens, .maxTokens, .endTurn)
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        try await session.ask("a")
        let again = try await session.continueReply()
        #expect(again.cut == .limit && again.raw == "one two three", "cut again: Continue stays")
        try await session.ask("b")
        await #expect(throws: CodebaseSessionError.nothingToContinue) { try await session.continueReply() }
        #expect(session.chat[0].cut == .limit && session.chat[1].cut == nil)
    }

    @Test func aReplyThatLostTheWholeCapToThinkingFailsInsteadOfBeingKeptEmpty() async throws {
        let model = CodebaseFakeModel("").ending(.maxTokens)
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        await #expect(throws: CodebaseSessionError.outOfRoom) { try await session.ask("Why?") }
        #expect(session.chat[0].state == .failed(CodebaseSessionError.outOfRoom.localizedDescription) && session.chat[0].cut == nil)
        #expect(session.chat[0].replyLine == nil, "nothing was answered")
    }

    // Any ending but a finished turn is a reply that may stop short: the context window, a pause, a stream that sent no ending.
    @Test func aReplyThatEndsAnyWayButFinishedIsMarkedAndCanContinue() async throws {
        for stop in [ChatCompletion.StopReason.other, .stopSequence, .cancelled] {
            let model = CodebaseFakeModel("Half of it", " and the rest.").ending(stop, .endTurn)
            let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                              runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
            let turn = try await session.ask("Explain")
            #expect(turn.cut == .early && turn.state == .done, "\(stop)")
            #expect(turn.cut?.line == "This reply stopped early." && CodebaseChatTurn.Cut.limit.line == "This reply was cut short.")
            let after = try await session.continueReply()
            #expect(after.cut == nil && after.raw == "Half of it and the rest.")
        }
        // A finished turn is not marked, and a stream that ended with no completion at all is.
        let done = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                       runner: CodebaseFakeRunner(), clock: ManualClock(),
                                       assistant: CodebasePages.assistant(CodebaseFakeModel("All of it.")))
        #expect(try await done.ask("Explain").cut == nil)
        let silent = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                         runner: CodebaseFakeRunner(), clock: ManualClock(),
                                         assistant: CodebasePages.assistant(CodebaseNoEndingModel()))
        #expect(try await silent.ask("Explain").cut == .early)
    }

    @Test func aContinuationThatAddsNothingKeepsTheMarkAndSaysSo() async throws {
        let model = CodebaseFakeModel("Half of it", "").ending(.maxTokens, .maxTokens)
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        try await session.ask("Explain")
        await #expect(throws: CodebaseSessionError.outOfRoom) { try await session.continueReply() }
        #expect(session.chat[0].cut == .limit && session.chat[0].state == .done && session.chat[0].raw == "Half of it", "still cut, Continue stays")
    }

    @Test func aRefusalIsDroppedUnreadNotShown() async throws {
        let model = CodebaseFakeModel("Half of something").ending(.refusal)
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(model))
        await #expect(throws: CodebaseSessionError.declined) { try await session.ask("Why?") }
        #expect(session.chat[0].reply.text.isEmpty && session.chat[0].raw.isEmpty)
        if case .failed = session.chat[0].state {} else { Issue.record("a refusal is a failed turn") }
    }

    @Test func strongOnlyWhereTheFormatAllowsIt() async throws {
        let fast = CodebaseFakeModel(), strong = CodebaseFakeModel("Strong answer.")
        let inherited = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                            runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(fast, strong: strong))
        try inherited.choose(.strong)
        try await inherited.ask("Plan the build phase")
        #expect(strong.requests.first?.model == "strong-model" && fast.requests.isEmpty)
        #expect(inherited.log.lines.map(\.action.kind) == ["model-switched", "prompt", "reply"])
        if case .prompt(let model, let words) = inherited.log.lines[1].action { #expect(model == .strong && words == 4) }

        let reading = try CodebaseSession(question: CodebasePages.question(reading: true), format: .codeReading, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(fast, strong: strong))
        #expect(throws: CodebaseSessionError.strongNotAllowed) { try reading.choose(.strong) }
    }
}

@Suite("Codebase: the work log")
@MainActor
struct CodebaseWorkLogTests {
    @Test func aPasteIsTheAssistantsWhenItMatchesACodeBlockItWrote() async throws {
        let model = CodebaseFakeModel("Change add:\n```python\n    def add(self, word):\n        self.n += 1\n```", "No code here.")
        let clock = ManualClock()
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: clock, assistant: CodebasePages.assistant(model))
        let turn = try await session.ask("How do I count?")
        try await session.ask("Thanks")
        clock.advance(by: 3)
        #expect(session.copy(turn: turn.id, block: 0) == "    def add(self, word):\n        self.n += 1")
        // Re-indented, with a blank line: still the assistant's.
        let reply = session.paste("def add(self, word):\n\n    self.n += 1\n", into: "tally/counter.py", text: "class Counter:\n    def add(self, word):\n        self.n += 1\n")
        #expect(reply == turn.replyLine)
        #expect(session.project.files["tally/counter.py"]?.contains("self.n += 1") == true)
        // A line of its own isn't.
        #expect(session.paste("print('mine')", into: "tally/counter.py", text: "x") == nil)
        // Part of a block counts.
        #expect(session.paste("self.n += 1\n", into: "tally/counter.py", text: "y") == nil, "one line alone matches only a whole block")
        var pastes: [Int?] = []
        for line in session.log.lines { if case .paste(_, _, let reply) = line.action { pastes.append(reply) } }
        #expect(pastes == [turn.replyLine, nil, nil])
        let copy = try #require(session.log.lines.first { $0.action.kind == "copy" })
        #expect(copy.action == .copy(reply: turn.replyLine!, block: 0, lines: 2))
    }

    @Test func idsRunFromOneAndTimesNeverGoBack() throws {
        var log = CodebaseWorkLog()
        #expect(log.record(.open(file: "a.py"), at: 2) == 1)
        #expect(log.record(.open(file: "b.py"), at: 1) == 2)
        #expect(log.lines.map(\.at) == [2000, 2000])
        // Typing in one file is gathered until a pause or another action.
        log.record(.edit(file: "b.py", added: 1, removed: 0), at: 3)
        log.record(.edit(file: "b.py", added: 2, removed: 1), at: 5)
        #expect(log.lines.count == 3 && log.lines[2].action == .edit(file: "b.py", added: 3, removed: 1))
        log.record(.edit(file: "b.py", added: 1, removed: 0), at: 30)
        #expect(log.lines.count == 4, "a pause starts a new edit line")
        log.record(.open(file: "a.py"), at: 31)
        log.record(.edit(file: "b.py", added: 1, removed: 0), at: 32)
        #expect(log.lines.map(\.id) == [1, 2, 3, 4, 5, 6])
    }

    @Test func linesAreWrittenInTheFormatsShape() throws {
        var log = CodebaseWorkLog()
        log.record(.prompt(model: .fast, words: 3), at: 1)
        log.record(.reply(prompt: 1, lines: 4, codeLines: 2), at: 2)
        log.record(.paste(file: "a.py", lines: 2, reply: nil), at: 3)
        log.record(.phaseOpened(phase: "build"), at: 4)
        log.record(.lookup(prompt: 1, tool: .read, target: "a.py", results: 12), at: 5)
        let text = try log.jsonLines()
        let lines = text.split(separator: "\n").map { try! JSONSerialization.jsonObject(with: Data($0.utf8)) as! [String: Any] }
        #expect(lines[0]["kind"] as? String == "prompt" && lines[0]["model"] as? String == "fast" && lines[0]["at"] as? Int == 1000)
        #expect(lines[2].keys.contains("reply") && lines[2]["reply"] is NSNull, "a paste names its reply, or null")
        #expect(lines[3]["kind"] as? String == "phase-opened")
        #expect(lines[4]["kind"] as? String == "lookup" && lines[4]["tool"] as? String == "read" && lines[4]["target"] as? String == "a.py"
            && lines[4]["results"] as? Int == 12 && lines[4]["prompt"] as? Int == 1)
        #expect(try CodebaseWorkLog.parse(jsonLines: text) == log)
        // The format's own example reads.
        let example = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../../formats/examples/worklog.jsonl").standardized
        let parsed = try CodebaseWorkLog.parse(jsonLines: String(contentsOf: example, encoding: .utf8))
        #expect(parsed.lines.first?.action == .phaseOpened(phase: "fix"))
        #expect(parsed.lines.contains { $0.action == .lookup(prompt: 15, tool: .search, target: "def total", results: 2) })
    }

    @Test func editsCountWholeLines() {
        #expect(CodebaseWorkLog.lineChanges(from: "a\nb\nc", to: "a\nB\nc\nd") == (2, 1))
    }

    @Test func theAttemptKeepsFormatAnswersChatAndLog() async throws {
        let session = try CodebaseSession(question: CodebasePages.question(), format: .inheritedProject, language: .python,
                                          runner: CodebaseFakeRunner(), clock: ManualClock(), assistant: CodebasePages.assistant(CodebaseFakeModel()))
        session.open(file: "tally/counter.py")
        _ = await session.run()
        try await session.ask("What next?")
        let attempt = session.attempt()
        #expect(attempt.format == .inheritedProject && attempt.phasesOpened == ["fix", "build"] && attempt.phasesPassed == [])
        #expect(attempt.chat.count == 1 && attempt.log.count == session.log.lines.count)
        let decoded = try JSONDecoder().decode(CodebaseAttempt.self, from: JSONEncoder().encode(attempt))
        #expect(decoded == attempt)
        #expect(decoded.lastRun?.result.cases.allSatisfy(\.visible) == true, "a run of the round has no hidden test")
    }
}

@Suite("Codebase: starting over in another language")
@MainActor
struct CodebaseFreshTests {
    @Test func aFreshSessionKeepsTheAssistantAndStartsEmpty() async throws {
        let question = try CodebasePages.question()
        let fast = CodebaseFakeModel("one")
        let strong = CodebaseFakeModel("two")
        let session = try CodebaseSession(
            question: question, format: .inheritedProject, language: .python, runner: CodebaseFakeRunner(),
            assistant: CodebasePages.assistant(fast, strong: strong))
        try session.choose(.strong)
        session.edit(file: "tally/counter.py", text: "class Counter:\n    pass\n")
        #expect(!session.log.lines.isEmpty)

        let next = try session.fresh(in: .java)
        #expect(next.language == .java && next.format == .inheritedProject)
        #expect(next.project == question.start[.java])
        // The Strong pick is the new log's only line, as it is when a room opens on Strong.
        #expect(next.log.lines.map(\.action) == [.modelSwitched(to: .strong)] && next.chat.isEmpty && next.lastRun == nil)
        #expect(next.rights != nil, "the assistant came along")
        #expect(next.model == .strong, "the model picked stays picked")
        #expect(session.language == .python, "the old attempt is as it was")

        try await next.ask("What does add do?")
        #expect(strong.requests.count == 1 && fast.requests.isEmpty, "the same models answer")
    }

    @Test func aLanguageTheProjectLacksThrows() throws {
        let question = try CodebasePages.question()
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: CodebaseFakeRunner())
        #expect(throws: CodebaseSessionError.self) { try session.fresh(in: .cpp) }
    }
}
