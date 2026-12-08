import Foundation
import Synchronization
import Testing
@testable import OpenGrindCore

// MARK: - Waiting

struct TimedOut: Error {}

/// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac with
/// every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
let hangLimit: Duration = .seconds(240)

/// Polls `condition` until it holds, failing the test as hung after `hangLimit`.
func eventually(
    _ message: @autoclosure () -> String = "condition",
    sourceLocation: SourceLocation = #_sourceLocation, _ condition: () async -> Bool
) async throws {
    let deadline = ContinuousClock.now + hangLimit
    var spins = 0
    while ContinuousClock.now < deadline {
        if await condition() { return }
        spins += 1
        if spins < 100 { await Task.yield() } else { try await Task.sleep(for: .milliseconds(1)) }
    }
    Issue.record("Timed out waiting for \(message())", sourceLocation: sourceLocation)
    throw TimedOut()
}

/// Lets background tasks run for a moment, for "nothing happens" checks.
func settle(_ ms: Int = 30) async {
    try? await Task.sleep(for: .milliseconds(ms))
}

// MARK: - A gate a scripted reply can wait on

final class Gate: Sendable {
    private let state = Mutex<(open: Bool, waiters: [CheckedContinuation<Void, Never>])>((false, []))

    func open() {
        let waiters = state.withLock { s -> [CheckedContinuation<Void, Never>] in
            s.open = true
            defer { s.waiters = [] }
            return s.waiters
        }
        for w in waiters { w.resume() }
    }

    /// Lets everyone waiting now through, leaving the gate shut for later waiters.
    func release() {
        let waiters = state.withLock { s -> [CheckedContinuation<Void, Never>] in
            defer { s.waiters = [] }
            return s.waiters
        }
        for w in waiters { w.resume() }
    }

    /// Waits until the gate opens or the calling task is cancelled.
    func waitUnlessCancelled() async {
        await withTaskCancellationHandler {
            await withCheckedContinuation { (c: CheckedContinuation<Void, Never>) in
                let now = state.withLock { s -> Bool in
                    if s.open { return true }
                    s.waiters.append(c)
                    return false
                }
                if now { c.resume() } else if Task.isCancelled { release() }
            }
        } onCancel: {
            release()
        }
    }

    func wait() async {
        await withCheckedContinuation { (c: CheckedContinuation<Void, Never>) in
            let now = state.withLock { s -> Bool in
                if s.open { return true }
                s.waiters.append(c)
                return false
            }
            if now { c.resume() }
        }
    }
}

// MARK: - Scripted chat model

/// Replies from a queue (then from a fallback), streaming word by word. Records requests
/// and how many streams the consumer cancelled. The notes fallback's calls (`lessonNote`) always go to the fallback: they run
/// beside the talker's, and would otherwise take a reply queued for it.
final class ScriptedChatModel: ChatModel {
    struct Reply: Sendable {
        var deltas: [String]
        var stopReason: ChatCompletion.StopReason = .endTurn
        var gate: Gate?
        var error: ChatModelError?
        var usage = Usage(inputTokens: 200, outputTokens: 20, cacheReadTokens: 3000, cacheWriteTokens: 0)
        var rawContent: [JSONValue] = []
        /// Stream this many deltas, then wait for `midGate` before the rest.
        var pauseAfter: Int?
        var midGate: Gate?

        /// Splits text into small deltas (about one word each) like a real stream.
        static func text(_ s: String, gate: Gate? = nil, stopReason: ChatCompletion.StopReason = .endTurn) -> Reply {
            var deltas: [String] = []
            var current = ""
            for ch in s {
                current.append(ch)
                if ch == " " { deltas.append(current); current = "" }
            }
            if !current.isEmpty { deltas.append(current) }
            return Reply(deltas: deltas, stopReason: stopReason, gate: gate)
        }

        static func failure(_ error: ChatModelError) -> Reply { Reply(deltas: [], error: error) }
    }

    private struct State {
        var queue: [Reply] = []
        var requests: [ChatRequest] = []
        var cancelled = 0
        var completed = 0
    }

    let providerName = "scripted"
    /// Answers `acceptsImages(model:)`: a vision model, or a text-only one.
    let seesImages: Bool
    private let state = Mutex(State())
    private let fallback: @Sendable (ChatRequest) -> Reply

    init(seesImages: Bool = false, fallback: @escaping @Sendable (ChatRequest) -> Reply = { _ in .text("[WAIT]") }) {
        self.seesImages = seesImages
        self.fallback = fallback
    }

    func acceptsImages(model: String) -> Bool { seesImages }

    func enqueue(_ replies: Reply...) { state.withLock { $0.queue += replies } }
    func enqueue(_ texts: String...) { state.withLock { $0.queue += texts.map { Reply.text($0) } } }

    var requests: [ChatRequest] { state.withLock { $0.requests } }
    var requestCount: Int { state.withLock { $0.requests.count } }
    var cancelledCount: Int { state.withLock { $0.cancelled } }
    var completedCount: Int { state.withLock { $0.completed } }
    var queued: Int { state.withLock { $0.queue.count } }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        let reply = state.withLock { s -> Reply in
            s.requests.append(request)
            return s.queue.isEmpty || request.purpose == .lessonNote ? fallback(request) : s.queue.removeFirst()
        }
        let (stream, continuation) = AsyncThrowingStream.makeStream(of: ChatEvent.self)
        let task = Task { [self] in
            if let gate = reply.gate { await gate.wait() }
            if Task.isCancelled { return }
            continuation.yield(.firstByte(latency: 0.05))
            for (i, delta) in reply.deltas.enumerated() {
                if i == reply.pauseAfter, let midGate = reply.midGate { await midGate.wait() }
                if Task.isCancelled { return }
                continuation.yield(.textDelta(delta))
                await Task.yield()
            }
            if let error = reply.error {
                continuation.finish(throwing: error)
                return
            }
            continuation.yield(.completed(ChatCompletion(
                text: reply.deltas.joined(), stopReason: reply.stopReason, usage: reply.usage,
                rawContent: reply.rawContent, timeToFirstToken: 0.1, totalTime: 0.2, model: request.model)))
            continuation.finish()
            state.withLock { $0.completed += 1 }
        }
        continuation.onTermination = { [self] termination in
            if case .cancelled = termination {
                state.withLock { $0.cancelled += 1 }
                task.cancel()
            }
        }
        return stream
    }
}

// MARK: - Ears

final class FakeSpeechInput: SpeechInput {
    let events: AsyncStream<SpeechInputEvent>
    private let continuation: AsyncStream<SpeechInputEvent>.Continuation
    private struct State {
        var commits = 0
        var speaking: [Bool] = []
        var vocabulary: [[String]] = []
        var started = false
        var stopped = false
    }
    private let state = Mutex(State())
    let measuresRoom: Bool

    init(measuresRoom: Bool = false) {
        (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
        self.measuresRoom = measuresRoom
    }

    func send(_ event: SpeechInputEvent) { continuation.yield(event) }

    func start() async throws { state.withLock { $0.started = true } }
    func stop() async { state.withLock { $0.stopped = true } }
    func commitTurn() async { state.withLock { $0.commits += 1 } }
    func setInterviewerSpeaking(_ speaking: Bool) async { state.withLock { $0.speaking.append(speaking) } }
    func setVocabulary(_ terms: [String]) async { state.withLock { $0.vocabulary.append(terms) } }

    var commitCount: Int { state.withLock { $0.commits } }
    var speakingCalls: [Bool] { state.withLock { $0.speaking } }
    var vocabularyCalls: [[String]] { state.withLock { $0.vocabulary } }
    var started: Bool { state.withLock { $0.started } }
    var stopped: Bool { state.withLock { $0.stopped } }
}

// MARK: - Mouth

final class FakeSpeechOutput: SpeechOutput {
    enum Mode: Sendable { case autoComplete, manual }

    struct Line: Sendable {
        let id: UUID
        var chunks: [String] = []
        var feedFinished = false
        var heard = ""
        var finished = false
        var stopped = false
        var text: String { chunks.joined(separator: " ") }
    }

    let events: AsyncStream<PlaybackEvent>
    private let continuation: AsyncStream<PlaybackEvent>.Continuation
    private struct State {
        var mode: Mode
        var lines: [Line] = []
        var prepared: [String] = []
        var stops: [UUID?] = []
        /// A line's audio doesn't start until `start(_:)`: speech still being synthesised.
        var holdStarts = false
    }
    private let state: Mutex<State>

    init(mode: Mode = .autoComplete) {
        state = Mutex(State(mode: mode))
        (events, continuation) = AsyncStream.makeStream(of: PlaybackEvent.self)
    }

    func prepare(phrases: [String]) async { state.withLock { $0.prepared = phrases } }

    func speak(id: UUID, chunks: AsyncStream<String>) async {
        state.withLock { $0.lines.append(Line(id: id)) }
        var started = false
        for await chunk in chunks {
            let stopped = state.withLock { s -> Bool in
                guard let i = s.lines.firstIndex(where: { $0.id == id }) else { return true }
                if s.lines[i].stopped { return true }
                s.lines[i].chunks.append(chunk)
                return false
            }
            if stopped { break }
            if !started {
                started = true
                if !state.withLock({ $0.holdStarts }) { continuation.yield(.started(id: id, at: 0)) }
            }
        }
        let finish: (heard: String, auto: Bool)? = state.withLock { s in
            guard let i = s.lines.firstIndex(where: { $0.id == id }) else { return nil }
            s.lines[i].feedFinished = true
            guard s.mode == .autoComplete, !s.lines[i].finished else { return nil }
            s.lines[i].finished = true
            s.lines[i].heard = s.lines[i].text
            return (s.lines[i].heard, true)
        }
        if let finish { continuation.yield(.finished(id: id, heardText: finish.heard, completed: true, at: 0)) }
    }

    func stop(id: UUID?) async {
        let heard: (UUID, String)? = state.withLock { s in
            s.stops.append(id)
            guard let i = s.lines.lastIndex(where: { (id == nil || $0.id == id) && !$0.finished }) else { return nil }
            s.lines[i].finished = true
            s.lines[i].stopped = true
            return (s.lines[i].id, s.lines[i].heard)
        }
        if let (lineID, text) = heard {
            continuation.yield(.finished(id: lineID, heardText: text, completed: false, at: 0))
        }
    }

    // Test controls (manual mode).

    /// From now on a line is silent until `start(_:)`, as while the voice is still being made.
    func holdStarts() { state.withLock { $0.holdStarts = true } }

    /// The line's first audio plays.
    func start(_ id: UUID) { continuation.yield(.started(id: id, at: 0)) }

    func progress(_ id: UUID, heard: String) {
        state.withLock { s in
            if let i = s.lines.firstIndex(where: { $0.id == id }) { s.lines[i].heard = heard }
        }
        continuation.yield(.progress(id: id, heardText: heard, at: 0))
    }

    /// Plays the line to the end.
    func complete(_ id: UUID) {
        let text: String? = state.withLock { s in
            guard let i = s.lines.firstIndex(where: { $0.id == id }), !s.lines[i].finished else { return nil }
            s.lines[i].finished = true
            s.lines[i].heard = s.lines[i].text
            return s.lines[i].heard
        }
        if let text { continuation.yield(.finished(id: id, heardText: text, completed: true, at: 0)) }
    }

    var lines: [Line] { state.withLock { $0.lines } }
    var stops: [UUID?] { state.withLock { $0.stops } }
    var prepared: [String] { state.withLock { $0.prepared } }
    var lastLine: Line? { lines.last }
}

// MARK: - Runner

final class FakeCodeRunner: CodeRunner {
    private let result: Mutex<RunResult>
    private let calls = Mutex<[String]>([])
    private let languageCalls = Mutex<[CodeLanguage]>([])
    private let gates = Mutex<[Gate?]>([])
    private let cancelled = Mutex<[Bool]>([])
    private let testCounts = Mutex<[Int]>([])

    init(result: RunResult) { self.result = Mutex(result) }

    /// What the next runs return.
    func setResult(_ new: RunResult) { result.withLock { $0 = new } }

    /// The next calls wait, in order, on these gates (nil: that call doesn't wait). A held call
    /// that is cancelled returns at once with the runner's cancelled result, as `LocalCodeRunner` does.
    func hold(nextCalls: [Gate?]) { gates.withLock { $0 += nextCalls } }

    func availableLanguages() async -> [CodeLanguage] { [.python] }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        calls.withLock { $0.append(code) }
        languageCalls.withLock { $0.append(language) }
        testCounts.withLock { $0.append(tests.count) }
        let gate = gates.withLock { $0.isEmpty ? nil : $0.removeFirst() }
        if let gate {
            await gate.waitUnlessCancelled()
        }
        let wasCancelled = Task.isCancelled
        cancelled.withLock { $0.append(wasCancelled) }
        if wasCancelled {
            return RunResult(status: .internalError, language: language, cases: [], message: "cancelled", wallTimeMs: 1)
        }
        return result.withLock { $0 }
    }

    var runCodes: [String] { calls.withLock { $0 } }
    var runLanguages: [CodeLanguage] { languageCalls.withLock { $0 } }
    /// Whether each call that returned had been cancelled, in the order they returned.
    var cancelledCalls: [Bool] { cancelled.withLock { $0 } }
    /// How many tests each call was given.
    var runTestCounts: [Int] { testCounts.withLock { $0 } }
}

// MARK: - Fixtures

enum Fixtures {
    /// A SQL question with one table: SQL's prompts and rooms.
    static let sqlDossier: ProblemDossier = {
        var d = ProblemDossier(
            id: "sql-t", schemaVersion: 2, title: "T", difficulty: .easy, topics: [], statement: "S", examples: [], constraints: [],
            signature: .function(FunctionSignature(name: "query", params: [], returns: .void)), compare: .exact,
            clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: .standard45,
            rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "")
        d.sql = SQLTask(schema: "CREATE TABLE t (a INTEGER);", columns: ["a"], ordered: false)
        return d
    }()

    /// The SQL question with a ladder of two queries and a wrong one, for a SQL walkthrough.
    static let sqlWalkDossier: ProblemDossier = {
        var d = sqlDossier
        d.solutionLadder = [
            SolutionStep(id: "q-best", name: "Group and filter", idea: "Group the rows, keep the groups that qualify.", timeComplexity: "",
                         spaceComplexity: "", optimal: true, keyInsight: "A group's own count decides it.",
                         referencePython: "SELECT a FROM t GROUP BY a HAVING COUNT(*) > 1;"),
            SolutionStep(id: "q-sub", name: "A subquery per row", idea: "Count each value's rows in a subquery.", timeComplexity: "",
                         spaceComplexity: "", optimal: false, keyInsight: "Correct, but it asks the same count again for every row.",
                         referencePython: "SELECT DISTINCT a FROM t x WHERE (SELECT COUNT(*) FROM t y WHERE y.a = x.a) > 1;"),
        ]
        d.solutionLadder[0].referenceCode = ["sql": d.solutionLadder[0].referencePython!]
        d.wrongApproaches = [WrongApproach(id: "q-where", idea: "Filter with WHERE before grouping.", whyWrong: "WHERE sees rows, not groups.",
                                           counterexample: "a table where one value repeats", probe: "What does WHERE see?")]
        return d
    }()

    /// The coding fixture with what a walkthrough adds: the editorial and the best approach's code in every language.
    static var codingWalkDossier: ProblemDossier {
        var d = dossier
        d.editorial = "## All pairs\n\nEDITORIAL-TEXT: check every pair.\n\n## Seen set\n\nRemember what you passed."
        d.solutionLadder[1].referenceCode = [
            "python": d.solutionLadder[1].referencePython!,
            "java": "class Solution {\n    public boolean hasPairWithGap(int[] nums, int k) {\n        return false;\n    }\n}",
        ]
        return d
    }

    /// The same problem with no code for its best approach, so it has no lesson outline: a Socratic lesson on it is today's,
    /// with no steps (a lesson on `dossier` goes by its outline's steps).
    static var socraticDossier: ProblemDossier {
        var d = dossier
        d.solutionLadder[1].referencePython = nil
        return d
    }

    /// A small original problem with every dossier field filled in.
    static let dossier = ProblemDossier(
        id: "pair-gap", title: "Pair With Gap", difficulty: .easy, topics: ["arrays", "hashing"],
        statement: "Given a list of integers `nums` and an integer `k`, return true if two different positions hold values whose difference is exactly `k`.",
        examples: [
            Example(input: "nums = [1, 5, 3], k = 2", output: "true", explanation: "5 - 3 = 2"),
            Example(input: "nums = [4, 4], k = 1", output: "false"),
        ],
        constraints: ["1 <= len(nums) <= 10^5", "-10^9 <= nums[i] <= 10^9", "0 <= k <= 10^9"],
        signature: .function(FunctionSignature(name: "has_pair_with_gap", params: [
            Param(name: "nums", type: .list(.int)), Param(name: "k", type: .int),
        ], returns: .bool)),
        clarifications: [
            Clarification(question: "Can the list be empty?", answer: "No, it has at least one element."),
            Clarification(question: "Can k be zero?", answer: "Yes. Then you need two equal values at different positions.", volunteer: true),
        ],
        solutionLadder: [
            SolutionStep(id: "brute", name: "All pairs", idea: "Check every pair.", timeComplexity: "O(n^2)",
                         spaceComplexity: "O(1)", optimal: false, keyInsight: "Try everything.",
                         referencePython: "def has_pair_with_gap(nums, k):\n    return any(abs(a-b)==k for i,a in enumerate(nums) for b in nums[i+1:])"),
            SolutionStep(id: "set", name: "Seen set", idea: "Remember values seen so far; look up x - k and x + k.",
                         timeComplexity: "O(n)", spaceComplexity: "O(n)", optimal: true,
                         keyInsight: "Look up the partner value instead of scanning for it.",
                         referencePython: "def has_pair_with_gap(nums, k):\n    seen = set()\n    for x in nums:\n        if x - k in seen or x + k in seen:\n            return True\n        seen.add(x)\n    return False",
                         commonBugs: ["k = 0 matches an element with itself"]),
        ],
        wrongApproaches: [
            WrongApproach(id: "adjacent", idea: "Sort and only compare neighbours with a fixed step.",
                          whyWrong: "Misses pairs that aren't adjacent after sorting when duplicates sit between.",
                          counterexample: "one, five, three with k equal to two", probe: "What would that give you for one, five, three?"),
        ],
        hints: [
            Hint(level: 1, text: "What do you know about the values you've already passed?", when: "stuck on brute force"),
            Hint(level: 2, text: "Could you keep the values you've seen in a hash set?", when: "still stuck"),
            Hint(level: 3, text: "For each value, look up its partner in the set.", when: "late"),
        ],
        tests: [
            TestCase(id: "ex1", args: [[1, 5, 3], 2], expected: true, visible: true),
            TestCase(id: "zero-k", args: [[4, 4], 0], expected: true, category: .edge),
        ],
        followUps: [FollowUp(question: "What if the list doesn't fit in memory?", goodAnswer: "Sort externally, then two pointers.")],
        timePlan: .standard45,
        rubric: [
            RubricItem(dimension: .problemSolving, strong: "Finds the set idea unaided", weak: "Needs the hint ladder"),
            RubricItem(dimension: .coding, strong: "Clean, correct", weak: "Buggy"),
        ],
        neverReveal: ["hash set", "partner value"],
        vocabulary: ["nums", "has_pair_with_gap"],
        interviewerNotes: "Strong candidates handle k = 0 without prompting.",
        provenance: "test fixture")

    static func notebookJSON(_ n: Notebook) -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = .sortedKeys
        return String(decoding: try! encoder.encode(n), as: UTF8.self)
    }

    static func notebook(cutIn: Notebook.CutInAdvice = .none, hint: Notebook.HintAdvice? = nil,
                         phaseAdvice: Phase? = nil, evidence: [Notebook.EvidenceNote] = []) -> Notebook {
        var n = Notebook.blank
        n.summary = "Working through it."
        n.cutIn = cutIn
        if let hint { n.hint = hint }
        n.phaseAdvice = Notebook.PhaseAdvice(moveTo: phaseAdvice, reason: phaseAdvice == nil ? "" : "ready")
        n.evidence = evidence
        return n
    }

    /// Despite the name, one of two tests fails (the hidden k = 0 case).
    static let passingRun = RunResult(status: .failed, language: .python, cases: [
        CaseResult(testID: "ex1", passed: true, visible: true, args: [[1, 5, 3], 2], expected: true, actual: true),
        CaseResult(testID: "zero-k", passed: false, visible: false, args: [[4, 4], 0], expected: true, actual: false),
    ], wallTimeMs: 40)

    /// Every test passes, the hidden one too.
    static let allPassRun = RunResult(status: .passed, language: .python, cases: [
        CaseResult(testID: "ex1", passed: true, visible: true, args: [[1, 5, 3], 2], expected: true, actual: true),
        CaseResult(testID: "zero-k", passed: true, visible: false, args: [[4, 4], 0], expected: true, actual: true),
    ], wallTimeMs: 40)

    /// What the Python editor opens with: the signature `solution` is written under.
    static let pythonStarter = "def has_pair_with_gap(nums, k):\n    pass\n"

    /// A correct solution: six lines of the candidate's own code under the signature.
    static let solution = """
        def has_pair_with_gap(nums, k):
            seen = set()
            for x in nums:
                if x - k in seen or x + k in seen:
                    return True
                seen.add(x)
            return False
        """
}

// MARK: - Harness

/// Wires an engine to fakes and a manual clock.
struct Harness {
    let clock = ManualClock()
    let talker: ScriptedChatModel
    let thinker: ScriptedChatModel
    let input: FakeSpeechInput?
    let output: FakeSpeechOutput?
    let runner: FakeCodeRunner
    let sink = RecordingEventSink()
    let engine: InterviewEngine
    let tickInterval: TimeInterval
    let outputMode: FakeSpeechOutput.Mode

    static let intro = "Hi, I'm Sam, thanks for joining. We have about 45 minutes for one problem. It's on your screen now: find two values that differ by k. Any questions before you start?"
    /// An approach long enough for the phase guards to accept `[TO_CODING]` after it.
    static let approach = "I'll keep a set of the values I've seen, and for each new value check whether x minus k or x plus k is already in it. That's linear."

    init(
        mode: IOMode = .voice, outputMode: FakeSpeechOutput.Mode = .autoComplete, settings: EngineSettings? = nil,
        notebook: Notebook = Fixtures.notebook(), durationMinutes: Double = 45, strictness: Strictness = .standard,
        thinkerEnabled: Bool = false, thinkerGate: Gate? = nil, starterCode: String = "",
        talkerFallback: (@Sendable (ChatRequest) -> ScriptedChatModel.Reply)? = nil,
        talkerSeesImages: Bool = false, thinkerSeesImages: Bool = false, measuresRoom: Bool = false,
        boardDrawing: BoardDrawingPolicy? = nil,
        purpose: SessionPurpose = .interview, dossier: ProblemDossier = Fixtures.dossier,
        quietChecks: Bool = false, help: HelpSeed? = nil, board: BoardData? = nil, teachingStyle: TeachingStyle? = nil,
        lessonNotes: Bool = false, lost: Bool = false
    ) throws {
        var s = settings ?? EngineSettings()
        if settings == nil { s.thinkerSchedule.enabled = thinkerEnabled }
        // Off unless a test asks, whatever settings it passes: they add runner calls of their own.
        s.quietChecks.enabled = quietChecks
        // Off unless a test asks: the notes fallback adds a talker-model call to every teaching reply on a board.
        s.lessonNotes.enabled = lessonNotes
        // Off unless a test asks: the lost switch adds directives and cuts closing questions in every Learn and help session.
        s.lost.enabled = lost
        tickInterval = s.tickInterval
        self.outputMode = outputMode
        talker = talkerFallback.map { ScriptedChatModel(seesImages: talkerSeesImages, fallback: $0) }
            ?? ScriptedChatModel(seesImages: talkerSeesImages)
        let json = Fixtures.notebookJSON(notebook)
        thinker = ScriptedChatModel(seesImages: thinkerSeesImages, fallback: { _ in .text(json, gate: thinkerGate) })
        input = mode.hearsSpeech ? FakeSpeechInput(measuresRoom: measuresRoom) : nil
        output = mode.speaksAloud ? FakeSpeechOutput(mode: outputMode) : nil
        runner = FakeCodeRunner(result: Fixtures.passingRun)
        var config = InterviewConfig(
            dossier: dossier, durationMinutes: durationMinutes, mode: mode, strictness: strictness,
            boardDrawing: boardDrawing, purpose: purpose, board: board)
        config.help = help
        config.teachingStyle = teachingStyle
        engine = try InterviewEngine(config: config, dependencies: EngineDependencies(
            talker: talker, thinker: thinker, speechInput: input, speechOutput: output, codeRunner: runner,
            clock: clock, eventSink: sink), settings: s, starterCode: starterCode)
    }

    // MARK: Driving

    /// Starts the interview and waits until the intro has been spoken and heard.
    func startThroughIntro(_ intro: String = Harness.intro) async throws {
        talker.enqueue(intro)
        await engine.start()
        if let output, outputMode == .manual {
            try await eventually("intro line") { output.lines.count == 1 && output.lines[0].feedFinished }
            output.complete(output.lines[0].id)
        }
        try await eventually("phase clarify") { await engine.phase == .clarify }
    }

    /// Advances the clock in steps, waiting for each tick the step crosses to be processed.
    func advance(by seconds: TimeInterval, step: TimeInterval = 0.25) async throws {
        var left = seconds
        while left > 1e-9 {
            let d = min(step, left)
            left -= d
            let before = clock.now
            clock.advance(by: d)
            let after = clock.now
            if (after / tickInterval + 1e-9).rounded(.down) > (before / tickInterval + 1e-9).rounded(.down) {
                try await eventually("tick at \(after)") {
                    let ticked = await engine.lastTickClock
                    let ended = await engine.ended
                    return ticked >= after - 1e-9 || ended
                }
            }
            await Task.yield()
        }
    }

    /// One candidate utterance as the ears report it: onset, partial, pause, score, re-decode.
    func say(_ text: String, score: Double, speakingFor duration: TimeInterval = 1.0) async throws {
        guard let input else { return }
        let start = clock.now
        input.send(.speechStarted(at: start))
        input.send(.partial(text: text.lowercased(), at: start))
        try await eventually("speech started") { await engine.turn != nil }
        try await advance(by: duration, step: min(0.25, duration))
        let pause = clock.now
        input.send(.paused(at: pause))
        input.send(.turnScore(probability: score, at: pause))
        input.send(.transcript(text: text, start: start, end: pause))
        try await eventually("pause seen") {
            let turn = await engine.turn
            let meant = await engine.rewriteHeard(text)
            return turn == nil || turn?.decoded == meant
        }
    }

    /// Waits until the `n`th interviewer line has been fully handed to the mouth and (in
    /// auto mode) heard to the end, and returns its spoken text.
    @discardableResult
    func spokenLine(_ n: Int, sourceLocation: SourceLocation = #_sourceLocation) async throws -> String {
        guard let output else { return "" }
        try await eventually("line \(n)", sourceLocation: sourceLocation) {
            output.lines.count >= n && output.lines[n - 1].feedFinished
        }
        if outputMode == .autoComplete {
            try await eventually("line \(n) finished", sourceLocation: sourceLocation) { await engine.utterance == nil }
        }
        return output.lines[n - 1].text
    }

    // MARK: Inspection

    var talkerRequests: [ChatRequest] { talker.requests }
    /// The talker replies the engine logged, in order: one per finished reply or `[WAIT]`.
    var replyRecords: [TalkerReplyRecord] {
        sink.events.compactMap { e -> TalkerReplyRecord? in
            if case .talkerReply(let r) = e.kind { r } else { nil }
        }
    }
    func phase() async -> Phase { await engine.phase }
    func snapshot() async -> EngineSnapshot { await engine.currentSnapshot() }
}
