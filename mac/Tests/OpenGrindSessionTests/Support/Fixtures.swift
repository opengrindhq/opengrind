import Foundation
import OpenGrindCore
import OpenGrindDossier
import Synchronization
import Testing
@testable import OpenGrindSession

// MARK: - Temporary directories

/// A fresh directory under the system temp directory, removed when the value goes away.
final class TemporaryDirectory: Sendable {
    let url: URL

    init(_ label: String = "opengrind-session-tests") {
        url = FileManager.default.temporaryDirectory
            .appending(path: "\(label)-\(UUID().uuidString)", directoryHint: .isDirectory)
        try? FileManager.default.createDirectory(at: url, withIntermediateDirectories: true)
    }

    deinit {
        try? FileManager.default.removeItem(at: url)
    }

    func file(_ path: String) -> URL { url.appending(path: path) }
}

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
    while ContinuousClock.now < deadline {
        if await condition() { return }
        try await Task.sleep(for: .milliseconds(5))
    }
    Issue.record("Timed out waiting for \(message())", sourceLocation: sourceLocation)
    throw TimedOut()
}

/// Lets background tasks run for a moment, for "nothing happens" checks.
func settle(_ ms: Int = 40) async {
    try? await Task.sleep(for: .milliseconds(ms))
}

// MARK: - Dossiers

enum Fixtures {
    /// A small, complete dossier in our own words (a pair-difference problem).
    static func dossier(
        id: String = "pair-gap", title: String = "Pair With Gap", difficulty: Difficulty = .easy,
        topics: [String] = ["arrays", "hashing"]
    ) -> ProblemDossier {
        ProblemDossier(
            id: id, title: title, difficulty: difficulty, topics: topics,
            statement: "Given a list of integers `nums` and an integer `k`, return true if two different positions hold values whose difference is exactly `k`.",
            examples: [
                Example(input: "nums = [1, 5, 3], k = 2", output: "true", explanation: "5 - 3 = 2"),
                Example(input: "nums = [4, 4], k = 1", output: "false"),
            ],
            constraints: ["1 <= len(nums) <= 10^5", "0 <= k <= 10^9"],
            signature: .function(FunctionSignature(name: "has_pair_with_gap", params: [
                Param(name: "nums", type: .list(.int)), Param(name: "k", type: .int),
            ], returns: .bool)),
            clarifications: [
                Clarification(question: "Can the list be empty?", answer: "No, it has at least one element."),
                Clarification(question: "Can k be zero?", answer: "Yes. Then you need two equal values.", volunteer: true),
            ],
            solutionLadder: [
                SolutionStep(id: "brute", name: "All pairs", idea: "Check every pair.", timeComplexity: "O(n^2)",
                             spaceComplexity: "O(1)", optimal: false, keyInsight: "Try everything."),
                SolutionStep(id: "set", name: "Seen set", idea: "Remember values; look up x - k and x + k.",
                             timeComplexity: "O(n)", spaceComplexity: "O(n)", optimal: true,
                             keyInsight: "Look up the partner value instead of scanning for it."),
            ],
            wrongApproaches: [],
            hints: [
                Hint(level: 1, text: "What do you know about the values you've already passed?", when: "stuck"),
                Hint(level: 2, text: "Could you keep the values you've seen in a hash set?", when: "still stuck"),
            ],
            tests: [
                TestCase(id: "ex1", args: [[1, 5, 3], 2], expected: true, visible: true),
                TestCase(id: "zero-k", args: [[4, 4], 0], expected: true, category: .edge),
            ],
            followUps: [FollowUp(question: "What if it doesn't fit in memory?", goodAnswer: "Sort externally.")],
            timePlan: .standard45,
            rubric: [RubricItem(dimension: .problemSolving, strong: "Finds the set idea", weak: "Needs hints")],
            neverReveal: ["hash set"],
            vocabulary: ["nums"],
            interviewerNotes: "Strong candidates handle k = 0 unprompted.",
            provenance: "test fixture")
    }

    static func notebookJSON(_ notebook: Notebook = .blank) -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = .sortedKeys
        return String(decoding: try! encoder.encode(notebook), as: UTF8.self)
    }

    static let report = Report(
        overall: .hire, headline: "Found the linear solution and tested it.",
        dimensions: [
            Report.DimensionAssessment(
                dimension: .problemSolving, signal: .hire, summary: "Moved from brute force to a set.",
                evidence: [Report.EvidenceQuote(minute: 1, quote: "", comment: "Clarified first.", cite: "T1")]),
        ],
        strengths: [Report.Insight(title: "Asked about edge cases")], focusAreas: [Report.Insight(title: "State complexity unprompted")],
        timeline: [Report.TimelineEntry(minute: 0, phase: .intro, event: "Started")],
        optimalSolution: Report.OptimalSolution(
            name: "Seen set", idea: "Look up partners.", timeComplexity: "O(n)", spaceComplexity: "O(n)",
            explanation: "Keep a set.", code: "def has_pair_with_gap(nums, k): ...", comparedToCandidate: "Same."))

    /// `report` as a session saves it: its citations resolved in that session's report input.
    static func checked(_ report: Report = Fixtures.report, in directory: SessionDirectory?) -> Report? {
        guard let input = try? directory?.readReportInput() else { return nil }
        return report.citing(input)
    }

    static var reportJSON: String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = .sortedKeys
        return String(decoding: try! encoder.encode(report), as: UTF8.self)
    }

    static let passingRun = RunResult(status: .passed, language: .python, cases: [
        CaseResult(testID: "ex1", passed: true, visible: true, args: [[1, 5, 3], 2], expected: true, actual: true),
        CaseResult(testID: "zero-k", passed: true, visible: false, args: [[4, 4], 0], expected: true, actual: true),
    ], wallTimeMs: 40)
}

// MARK: - Fakes

final class FakeCodeRunner: CodeRunner {
    private let result: RunResult
    private let languages: [CodeLanguage]
    private let codes = Mutex<[String]>([])

    init(result: RunResult = Fixtures.passingRun, languages: [CodeLanguage] = [.python]) {
        self.result = result
        self.languages = languages
    }

    func availableLanguages() async -> [CodeLanguage] { languages }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        codes.withLock { $0.append(code) }
        runLanguageLog.withLock { $0.append(language) }
        return result
    }

    private let runLanguageLog = Mutex<[CodeLanguage]>([])
    var runCodes: [String] { codes.withLock { $0 } }
    var runLanguages: [CodeLanguage] { runLanguageLog.withLock { $0 } }
}

final class FakeSpeechInput: SpeechInput {
    let events: AsyncStream<SpeechInputEvent>
    private let continuation: AsyncStream<SpeechInputEvent>.Continuation
    private let calls = Mutex<[String]>([])
    let measuresRoom: Bool

    init(measuresRoom: Bool = false) {
        (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
        self.measuresRoom = measuresRoom
    }

    func send(_ event: SpeechInputEvent) { continuation.yield(event) }

    func start() async throws { calls.withLock { $0.append("start") } }
    func stop() async { calls.withLock { $0.append("stop") } }
    func commitTurn() async { calls.withLock { $0.append("commit") } }
    func setInterviewerSpeaking(_ speaking: Bool) async { calls.withLock { $0.append("speaking:\(speaking)") } }
    func setVocabulary(_ terms: [String]) async { calls.withLock { $0.append("vocabulary:\(terms.count)") } }
    func endSpeech() async { calls.withLock { $0.append("endSpeech") } }

    var callLog: [String] { calls.withLock { $0 } }
}

/// A mouth that records what it was asked to prepare and to say, and finishes every line at once.
final class RecordingSpeechOutput: SpeechOutput {
    let events: AsyncStream<PlaybackEvent>
    private let continuation: AsyncStream<PlaybackEvent>.Continuation
    private let preparedPhrases = Mutex<[String]?>(nil)
    private let lines = Mutex<[String]>([])
    private let setPaces = Mutex<[SpeakingPace]>([])

    init() {
        (events, continuation) = AsyncStream.makeStream(of: PlaybackEvent.self)
    }

    func prepare(phrases: [String]) async { preparedPhrases.withLock { $0 = phrases } }

    func speak(id: UUID, chunks: AsyncStream<String>) async {
        var text: [String] = []
        for await chunk in chunks { text.append(chunk) }
        let line = text.joined(separator: " ")
        lines.withLock { $0.append(line) }
        continuation.yield(.started(id: id, at: 0))
        continuation.yield(.finished(id: id, heardText: line, completed: true, at: 0))
    }

    func stop(id: UUID?) async {}

    func setPace(rate: Double, sentencePause: TimeInterval) async {
        setPaces.withLock { $0.append(SpeakingPace(rate: rate, sentencePause: sentencePause)) }
    }

    var prepared: [String]? { preparedPhrases.withLock { $0 } }
    /// Every pace it was set to, in order.
    var paces: [SpeakingPace] { setPaces.withLock { $0 } }
    /// Every line spoken, in order.
    var spoken: [String] { lines.withLock { $0 } }
}

/// Collects a stream's elements in the background.
final class Collector<Element: Sendable>: Sendable {
    private let items = Mutex<[Element]>([])
    private let task: Mutex<Task<Void, Never>?> = Mutex(nil)

    init(_ stream: AsyncStream<Element>) {
        let t = Task { [weak self] in
            for await element in stream { self?.append(element) }
        }
        task.withLock { $0 = t }
    }

    deinit { task.withLock { $0?.cancel() } }

    private func append(_ element: Element) { items.withLock { $0.append(element) } }

    var elements: [Element] { items.withLock { $0 } }
}
