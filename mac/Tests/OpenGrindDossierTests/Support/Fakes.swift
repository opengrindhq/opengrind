import Foundation
import OpenGrindCore
import Synchronization
@testable import OpenGrindDossier

/// A `CodeRunner` that "runs" Python by looking the code up in a table of Swift closures.
/// Comparison follows the dossier's compare mode closely enough for the verifier's logic.
final class FakeCodeRunner: CodeRunner, Sendable {
    enum Program: Sendable {
        /// Called once per test with the test's arguments.
        case function(@Sendable ([JSONValue]) throws -> JSONValue)
        /// Like `function`, also saying how many milliseconds the test "took".
        case timed(@Sendable ([JSONValue]) throws -> (value: JSONValue, ms: Double))
        case compileError(String)
    }

    enum Failure: Error, CustomStringConvertible {
        case crash(String)
        /// Ends the whole run with `.timeout`, like a wall-clock kill.
        case timeout

        var description: String {
            switch self {
            case .crash(let message): message
            case .timeout: "timed out"
            }
        }
    }

    struct Call: Sendable {
        var code: String
        var tests: [TestCase]
    }

    private let programs: [(String, Program)]
    private let languages: [CodeLanguage]
    private let log = Mutex<[Call]>([])
    /// After a timeout, report the tests after the timed-out one as not run, as `LocalCodeRunner`
    /// does, instead of leaving them out (which reads the same: a missing test was not run).
    private let reportsSkippedTests: Bool

    init(languages: [CodeLanguage] = [.python], reportsSkippedTests: Bool = false, _ programs: [(String, Program)]) {
        self.programs = programs
        self.languages = languages
        self.reportsSkippedTests = reportsSkippedTests
    }

    var calls: [Call] { log.withLock { $0 } }

    func calls(running code: String) -> [Call] { calls.filter { $0.code == code } }

    func availableLanguages() async -> [CodeLanguage] { languages }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        log.withLock { $0.append(Call(code: code, tests: tests)) }
        // Exact match first; generators arrive wrapped in extra code.
        guard let program = programs.first(where: { $0.0 == code })?.1 ?? programs.first(where: { code.contains($0.0) })?.1 else {
            return RunResult(status: .compileError, language: language, cases: [], message: "SyntaxError: unknown program", wallTimeMs: 1)
        }
        let body: @Sendable ([JSONValue]) throws -> (value: JSONValue, ms: Double)
        switch program {
        case .compileError(let message):
            return RunResult(status: .compileError, language: language, cases: [], message: message, wallTimeMs: 1)
        case .function(let untimed):
            body = { (try untimed($0), 0) }
        case .timed(let timed):
            body = timed
        }
        var cases: [CaseResult] = []
        var status = RunResult.Status.passed
        for (index, test) in tests.enumerated() {
            do {
                let (actual, ms) = try body(test.args)
                let passed = Self.same(actual, test.expected, dossier.compare)
                if !passed && status == .passed { status = .failed }
                cases.append(CaseResult(testID: test.id, passed: passed, visible: test.visible, args: test.args, expected: test.expected,
                                        actual: actual, timeMs: ms))
            } catch Failure.timeout {
                cases.append(CaseResult(testID: test.id, passed: false, visible: test.visible, args: test.args,
                                        expected: test.expected, actual: nil, error: "Timed out: took longer than 2 s", outcome: .timeout))
                if reportsSkippedTests {
                    for skipped in tests[(index + 1)...] {
                        cases.append(CaseResult(notRun: skipped, error: "stopped after test \(index + 1) (timeout)"))
                    }
                }
                return RunResult(status: .timeout, language: language, cases: cases, wallTimeMs: 10_000)
            } catch {
                status = .runtimeError
                cases.append(CaseResult(testID: test.id, passed: false, visible: test.visible, args: test.args, expected: test.expected,
                                        actual: nil, error: "\(error)", outcome: .error))
            }
        }
        return RunResult(status: status, language: language, cases: cases, wallTimeMs: 5)
    }

    private static func same(_ actual: JSONValue, _ expected: JSONValue, _ mode: CompareMode) -> Bool {
        switch mode {
        case .unorderedList:
            guard let a = actual.arrayValue, let b = expected.arrayValue else { return actual == expected }
            return a.map(\.compactText).sorted() == b.map(\.compactText).sorted()
        default:
            return SchemaValidator.equal(actual, expected)
        }
    }
}

/// A `ChatModel` that replays canned completions in order, streaming each in chunks.
final class ScriptedChatModel: ChatModel, Sendable {
    let providerName = "scripted"
    private let script: Mutex<[ChatCompletion]>
    private let log = Mutex<[ChatRequest]>([])
    private let chunkSize: Int

    init(_ completions: [ChatCompletion], chunkSize: Int = 97) {
        script = Mutex(completions)
        self.chunkSize = chunkSize
    }

    convenience init(texts: [String]) {
        self.init(texts.map { ScriptedChatModel.completion($0) })
    }

    static func completion(_ text: String, stop: ChatCompletion.StopReason = .endTurn, outputTokens: Int = 1_000) -> ChatCompletion {
        ChatCompletion(text: text, stopReason: stop, usage: Usage(inputTokens: 5_000, outputTokens: outputTokens),
                       totalTime: 42, model: "claude-opus-5-5")
    }

    var requests: [ChatRequest] { log.withLock { $0 } }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        log.withLock { $0.append(request) }
        let next = script.withLock { $0.isEmpty ? nil : $0.removeFirst() }
        let size = chunkSize
        return AsyncThrowingStream { continuation in
            guard let next else {
                continuation.finish(throwing: ChatModelError.transport("script exhausted"))
                return
            }
            continuation.yield(.firstByte(latency: 0.3))
            var rest = Substring(next.text)
            while !rest.isEmpty {
                continuation.yield(.textDelta(String(rest.prefix(size))))
                rest = rest.dropFirst(size)
            }
            continuation.yield(.completed(next))
            continuation.finish()
        }
    }
}

/// Collects values from `@Sendable` callbacks.
final class Recorder<Value: Sendable>: Sendable {
    private let storage = Mutex<[Value]>([])
    func append(_ value: Value) { storage.withLock { $0.append(value) } }
    var values: [Value] { storage.withLock { $0 } }
}

extension ProblemDossier {
    /// The dossier with one test changed.
    func replacingTest(_ id: String, _ change: (inout TestCase) -> Void) -> ProblemDossier {
        var copy = self
        if let index = copy.tests.firstIndex(where: { $0.id == id }) { change(&copy.tests[index]) }
        return copy
    }

    func test(_ id: String) -> TestCase? { tests.first { $0.id == id } }
}

extension VerificationReport {
    func outcome(_ id: String) -> TestOutcome? { tests.first { $0.testID == id } }
    func has(_ code: Code, _ severity: Severity? = nil) -> Bool {
        issues.contains { $0.code == code && (severity == nil || $0.severity == severity) }
    }
}
