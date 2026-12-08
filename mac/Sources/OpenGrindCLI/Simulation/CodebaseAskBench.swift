import ArgumentParser
import Foundation
import Synchronization
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession

/// `opengrind simulate --codebase --ask <file>`: how long the room's assistant takes to answer. No candidate: each question of the
/// file is asked in a fresh room of the question, with the room's own request, rights and lookups, and timed. The file is a JSON
/// list of questions:
///
///     [{"id": "where-booking", "prompt": "Where is booking handled?",
///       "open": {"java": "AppointmentController.java", "python": "views/appointments.py"},
///       "failure": "booking-the-slot-right-after-another-succeeds"}]
///
/// `open` names the file open in the editor by the ending of its path, per language; `--attach-open` attaches it, as the room's
/// open-file chip does. `failure` attaches that failing test as a run of the start lists it; the tests run once per language and
/// the failures are kept in `--out` (`failures-<language>.json`), so later benches attach the same ones. Each answer is one line of
/// `ask-<format>-<language>[-open].jsonl` in `--out`, and the command prints a table with the median and the worst.
/// Counts the calls a client was asked to make, so the bench knows how many the ledger must hold.
final class StartedCalls: ChatModel {
    let inner: any ChatModel
    private let count = Mutex(0)
    var providerName: String { inner.providerName }
    var started: Int { count.withLock { $0 } }

    init(_ inner: any ChatModel) { self.inner = inner }

    func acceptsImages(model: String) -> Bool { inner.acceptsImages(model: model) }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        count.withLock { $0 += 1 }
        return inner.stream(request)
    }
}

extension SimulateCommand {
    struct AskQuestion: Codable, Sendable {
        var id: String
        var prompt: String
        var open: [String: String]?
        var failure: String?
    }

    struct AskResult: Codable, Sendable {
        var id: String
        var attachedOpen: String?
        var attachedFailure: String?
        /// From Send to the first text the chat shows, and to the end of the answer.
        var firstTextSeconds: Double?
        var seconds: Double
        var calls: Int
        var lookups: Int
        var inputTokens: Int
        var outputTokens: Int
        var cacheReadTokens: Int
        var cacheWriteTokens: Int
        /// The visible characters the calls wrote, against the output tokens, which count hidden thinking too.
        var outputChars: Int
        var replyChars: Int
        var lookupLines: [String]
        var reply: String
        var error: String?
    }

    @MainActor
    func runCodebaseAsk() async throws {
        guard let askFile, let problem, let format = codebaseFormat else { return }
        let outURL = URL(fileURLWithPath: ((out ?? "") as NSString).expandingTildeInPath, isDirectory: true)
        try FileManager.default.createDirectory(at: outURL, withIntermediateDirectories: true)
        let questions = try JSONDecoder().decode([AskQuestion].self, from: Data(contentsOf: URL(fileURLWithPath: (askFile as NSString).expandingTildeInPath)))
        var settings = data.loadSettings()
        try providers.apply(to: &settings)
        let library = data.paths.problemLibrary()
        let question = try library.codebaseQuestion(id: problem.lowercased())
        guard format.withAI, question.formats.contains(format) else { throw ValidationError("\(question.title) has no assistant in \(format.title).") }
        guard let assistant = try ChatModelFactory(settings: settings, keys: CLIKeys.store()).makeCodebaseAssistant(for: format) else {
            throw ValidationError("The assistant's model can't be made: check --provider, --local-url and --assistant-model.")
        }
        let runner = LocalCodeRunner(configuration: .init(totalTimeout: .seconds(300)))
        let failures = try await askFailures(question: question, format: format, runner: runner, assistant: assistant, under: outURL)
        Terminal.info(Terminal.dim("Asking \(questions.count) questions on \(question.title), \(format.title), \(language.displayName), assistant \(ProviderOptions.describe(settings.models.assistant))\(attachOpen ? ", open file attached" : "")."))

        let language = self.language, attachOpen = self.attachOpen
        func ask(_ q: AskQuestion) -> Task<AskResult, Never> {
            Task { @MainActor in
                await Self.askOne(q, question: question, format: format, language: language, runner: runner, assistant: assistant,
                                  failures: failures, attachOpen: attachOpen)
            }
        }
        var results: [AskResult] = []
        var next = 0
        while next < questions.count {
            let batch = questions[next..<min(next + jobs, questions.count)].map(ask)
            for task in batch {
                let result = await task.value
                results.append(result)
                Terminal.say(String(format: "%@: %.1f s (first text %@), %d calls, %d lookups, %d in / %d out%@", result.id, result.seconds,
                                    result.firstTextSeconds.map { String(format: "%.1f s", $0) } ?? "none", result.calls, result.lookups,
                                    result.inputTokens + result.cacheReadTokens + result.cacheWriteTokens, result.outputTokens,
                                    result.error.map { ", \($0.prefix(120))" } ?? ""))
            }
            next += jobs
        }
        let name = "ask-\(format.rawValue)-\(language.rawValue)\(attachOpen ? "-open" : "").jsonl"
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys]
        var lines = Data()
        for result in results { lines.append(try encoder.encode(result)); lines.append(0x0A) }
        try lines.write(to: outURL.appending(path: name))
        Terminal.say("")
        Terminal.say(Self.askTable(results))
        Terminal.say("Saved to \(outURL.appending(path: name).path)")
    }

    @MainActor
    static func askOne(
        _ q: AskQuestion, question: CodebaseQuestion, format: CodebaseFormat, language: CodeLanguage, runner: LocalCodeRunner,
        assistant: CodebaseAssistantModels, failures: [String: CodebaseFailureNote], attachOpen: Bool
    ) async -> AskResult {
        let ledger = CallLedger()
        var models = assistant
        let counter = StartedCalls(RecordingChatModel(assistant.fast.client, ledger: ledger))
        models.fast.client = counter
        var result = AskResult(id: q.id, seconds: 0, calls: 0, lookups: 0, inputTokens: 0, outputTokens: 0, cacheReadTokens: 0,
                               cacheWriteTokens: 0, outputChars: 0, replyChars: 0, lookupLines: [], reply: "")
        do {
            let session = try CodebaseSession(question: question, format: format, language: language, runner: runner, assistant: models)
            var attaching: [CodebaseAttachment] = []
            if attachOpen, let ending = q.open?[language.rawValue] {
                guard let path = session.project.files.keys.sorted().first(where: { $0.hasSuffix(ending) }) else {
                    throw ValidationError("No file ends with \(ending).")
                }
                session.open(file: path)
                attaching.append(.file(path: path, around: nil))
                result.attachedOpen = path
            }
            if let test = q.failure {
                guard let note = failures[test] else { throw ValidationError("The start's run has no failing test \(test).") }
                attaching.append(.failure(note))
                result.attachedFailure = test
            }
            let started = Date()
            var firstText: Double?
            let watch = Task { @MainActor in
                while !Task.isCancelled, firstText == nil {
                    if let last = session.chat.last, !last.reply.text.isEmpty { firstText = Date().timeIntervalSince(started) }
                    try? await Task.sleep(for: .milliseconds(20))
                }
            }
            defer { watch.cancel() }
            let turn = try await session.ask(q.prompt, attaching: attaching)
            result.seconds = Date().timeIntervalSince(started)
            if firstText == nil, !turn.reply.text.isEmpty { firstText = result.seconds }
            result.firstTextSeconds = firstText
            result.lookups = turn.lookups.count
            result.lookupLines = turn.lookups.map(\.line)
            result.reply = turn.reply.text
            result.replyChars = turn.reply.text.count
        } catch {
            result.error = "\(error)"
        }
        // A call the room stopped reading (once its lookups were asked) is read to its end in the background before the ledger
        // has it: wait for every call started to be recorded, or the tokens come out short.
        let waitUntil = Date().addingTimeInterval(300)
        while ledger.calls.count < counter.started, Date() < waitUntil { try? await Task.sleep(for: .milliseconds(50)) }
        let calls = ledger.calls
        result.calls = calls.count
        result.inputTokens = calls.reduce(0) { $0 + $1.inputTokens }
        result.outputTokens = calls.reduce(0) { $0 + $1.outputTokens }
        result.cacheReadTokens = calls.reduce(0) { $0 + $1.cacheReadTokens }
        result.cacheWriteTokens = calls.reduce(0) { $0 + $1.cacheWriteTokens }
        result.outputChars = calls.reduce(0) { $0 + ($1.outputChars ?? 0) }
        return result
    }

    /// The start's failing tests as the room's output lists them, by test id: run once and kept in `folder`.
    @MainActor
    func askFailures(
        question: CodebaseQuestion, format: CodebaseFormat, runner: LocalCodeRunner, assistant: CodebaseAssistantModels, under folder: URL
    ) async throws -> [String: CodebaseFailureNote] {
        let file = folder.appending(path: "failures-\(language.rawValue).json")
        if let data = try? Data(contentsOf: file) { return try JSONDecoder().decode([String: CodebaseFailureNote].self, from: data) }
        Terminal.info(Terminal.dim("Running the start's tests once for the failures to attach…"))
        let session = try CodebaseSession(question: question, format: format, language: language, runner: runner, assistant: assistant)
        guard let run = await session.run() else { throw ValidationError("The start's tests didn't run.") }
        var notes: [String: CodebaseFailureNote] = [:]
        if let report = run.report {
            for line in CodebaseAppRun.output(report, tests: session.visibleTests, language: language) where line.kind == .failed {
                notes[line.title] = CodebaseFailureNote(line)
            }
        } else {
            for failed in run.result.cases where !failed.passed {
                notes[failed.testID] = CodebaseFailureNote(test: failed.testID, message: failed.error ?? "expected \(failed.expected), got \(failed.actual.map { "\($0)" } ?? "nothing")")
            }
        }
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
        try encoder.encode(notes).write(to: file)
        return notes
    }

    static func askTable(_ results: [AskResult]) -> String {
        func row(_ r: AskResult) -> [String] {
            [r.id, String(format: "%.1f", r.firstTextSeconds ?? .nan), String(format: "%.1f", r.seconds), "\(r.calls)", "\(r.lookups)",
             "\(r.inputTokens + r.cacheReadTokens + r.cacheWriteTokens)", "\(r.cacheReadTokens)", "\(r.outputTokens)", r.error == nil ? "" : "failed"]
        }
        func stat(_ name: String, _ pick: ([Double]) -> Double?) -> [String] {
            func f(_ k: (AskResult) -> Double) -> String { pick(results.map(k)).map { String(format: "%.1f", $0) } ?? "" }
            return [name, f { $0.firstTextSeconds ?? $0.seconds }, f(\.seconds), f { Double($0.calls) }, f { Double($0.lookups) },
                    f { Double($0.inputTokens + $0.cacheReadTokens + $0.cacheWriteTokens) }, f { Double($0.cacheReadTokens) },
                    f { Double($0.outputTokens) }, ""]
        }
        let header = ["question", "first text s", "answer s", "calls", "lookups", "input", "cache read", "output", ""]
        return Terminal.table(header, results.map(row) + [stat("median", Stats.median), stat("worst", { $0.max() })])
    }
}
