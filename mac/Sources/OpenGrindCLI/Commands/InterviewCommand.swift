import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession
import Synchronization

extension IOMode: ExpressibleByArgument {}

/// `opengrind interview`: a real interview in the terminal, for people who prefer their own editor.
///
/// The same `InterviewSession` the app drives (preparation checklist, the voice and phrase cache,
/// the microphone behind the mute gate, saving to History, the report), with the editor replaced
/// by a file: write your code in any editor, and every save reaches the interviewer.
struct InterviewCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "interview",
        abstract: "A real interview in the terminal: microphone and speakers, your code in a file you edit.",
        discussion: """
            Speak to the interviewer (voice mode), or type (--mode text, textInVoiceOut to hear it, or voiceInTextOut to talk and read). \
            Your code lives in a file (--code, default ./opengrind-<problem>.<ext>, created with the starter \
            code); edit it in any editor and it is sent on every save. Type a command and Return:
              run      run the tests on the file (as ⌘↩ in the app)
              mute     mute the microphone / unmute
              pause    pause the clock / resume
              time     time left and the phase
              end      end the interview and write the report
            Anything else is sent to the interviewer as a typed message. Ctrl-D also ends.
            The session is saved to History like an app session.

            Examples:
              opengrind interview --problem 42 --language cpp
              opengrind interview --random --difficulty medium
              opengrind interview --problem coin-change --mode text --provider local --local-model mlx-community/Qwen3-4B-Instruct-2507-4bit
            """)

    @OptionGroup var data: DataOptions
    @OptionGroup var providers: ProviderOptions

    @Option(help: "A library problem (id).")
    var problem: String?

    @Option(help: ArgumentHelp("A dossier file instead.", valueName: "path"))
    var dossier: String?

    @Flag(help: "A random problem from the filters below, its name hidden until the report.")
    var random = false

    @Option(help: "With --random: difficulties to choose from (repeatable).")
    var difficulty: [Difficulty] = []


    @Option(help: "Seed for --random, for a reproducible pick.")
    var seed: UInt64?

    @Option(help: "python, cpp, java or javascript. Default: the saved setting.")
    var language: CodeLanguage?

    @Option(help: "Interview length in minutes. Default: the saved setting.")
    var minutes: Double?

    @Option(help: "supportive, standard or demanding. Default: the saved setting.")
    var strictness: Strictness?

    @Option(help: "voice, textInVoiceOut, text or voiceInTextOut. Default: voice.")
    var mode: IOMode = .voice

    @Option(help: ArgumentHelp("Your code file. Created with the starter code if it doesn't exist.", valueName: "file"))
    var code: String?

    @Flag(name: .customLong("no-report"), help: "Don't write the report at the end.")
    var noReport = false

    func validate() throws {
        if random && (problem != nil || dossier != nil) { throw ValidationError("--random picks the problem; drop --problem/--dossier.") }
    }

    func run() async throws {
        let paths = data.paths
        var settings = data.loadSettings()
        try providers.apply(to: &settings)
        let (dossier, isRandom) = try await pickProblem()
        let keys = CLIKeys.store()
        let activity = ModelActivity()
        let (wrapped, raw) = try providers.makeModels(settings: settings, keys: keys, activity: activity)
        // A cloud talker goes through the factory so the session warms the connection (and primes
        // Claude's cache); a local one is given ready-made, instrumented.
        let models: SessionServices.Models = raw.talkerWarmsUp ? .factory(keys) : .provided(wrapped)
        let speech = mode == .text ? nil : SpeechStack(paths: paths)
        let services = SessionServices(
            models: models, speech: speech, runner: LocalCodeRunner(), store: SessionStore(paths: paths), clock: SystemClock())
        var setup = InterviewSetup(problem: dossier, defaults: settings.interview, isRandom: isRandom)
        if let language { setup.language = language }
        if let minutes { setup.durationMinutes = minutes }
        if let strictness { setup.strictness = strictness }
        setup.mode = mode
        // The board: used when the page has `board`; without it nothing is drawn for the session.
        setup.board = data.boardData(id: dossier.id)
        if setup.board == nil { Terminal.info("\(dossier.id) has no board data: nothing is drawn for this session.") }
        let session = InterviewSession(setup: setup, settings: settings, services: services)

        let file = codeFile(for: dossier, language: setup.language, hidden: isRandom)
        let starter = await session.problem.starterCode
        if !FileManager.default.fileExists(atPath: file.path) || ((try? String(contentsOf: file, encoding: .utf8)) ?? "").isEmpty {
            try starter.write(to: file, atomically: true, encoding: .utf8)
        }

        Terminal.info("Preparing (\(setup.mode.rawValue), \(setup.language.displayName), \(Int(setup.durationMinutes)) min)…")
        await session.prepare()
        let state = await session.state
        for step in state.preparation.steps {
            switch step.state {
            case .done(let detail): Terminal.info("  ✓ \(step.title)\(detail.map { ": \($0)" } ?? "")")
            case .warning(let message): Terminal.info("  ! \(step.title): \(message)")
            case .failed(let message): Terminal.info("  ✗ \(step.title): \(message)")
            case .skipped(let why): Terminal.info(Terminal.dim("  - \(step.title): \(why)"))
            default: break
            }
        }
        if case .blocked(let blocker) = state.status {
            throw ValidationError(blocker.commandLineMessage + (blocker.textModeWouldHelp ? " (--mode text would work.)" : ""))
        }
        let title = await session.problem.title
        Terminal.say("\n\(Terminal.bold(title)) · \(dossier.difficulty.rawValue). Your code: \(file.path)")
        Terminal.say(Terminal.dim("Commands: run, mute, pause, time, end. Anything else is sent as a typed message.\n"))

        try await session.start()
        let printer = Task { await Self.follow(session) }
        let watcher = Task { await Self.watch(file, session: session) }
        await commandLoop(session, file: file)
        let result = try await session.end(generateReport: !noReport)
        watcher.cancel()
        _ = await printer.value
        Self.summarize(result, language: setup.language, interviewerName: setup.interviewerName)
    }

    // MARK: - Problem

    private func pickProblem() async throws -> (ProblemDossier, Bool) {
        guard random else { return (try await ProblemLocator.dossier(problem: problem, dossierPath: dossier, data: data), false) }
        let catalog = data.catalog()
        let practiced = SessionStore(paths: data.paths).practicedProblemIDs()
        let filter = ProblemFilter(difficulties: Set(difficulty))
        var entry: CatalogEntry?
        if let seed {
            var generator = SeededRandomNumberGenerator(seed: seed)
            entry = catalog.randomPick(matching: filter, practiced: practiced, using: &generator)
        } else {
            entry = catalog.randomPick(matching: filter, practiced: practiced)
        }
        guard let entry else { throw ValidationError("No problem matches those filters.") }
        return (try await data.dossier(id: entry.id, in: catalog), true)
    }

    private func codeFile(for dossier: ProblemDossier, language: CodeLanguage, hidden: Bool) -> URL {
        if let code { return URL(fileURLWithPath: (code as NSString).expandingTildeInPath) }
        let name = hidden ? "opengrind-interview" : "opengrind-\(dossier.id)"
        return URL(fileURLWithPath: FileManager.default.currentDirectoryPath)
            .appending(path: "\(name).\(SessionDirectory.fileExtension(for: language))")
    }

    // MARK: - Terminal input

    private func commandLoop(_ session: InterviewSession, file: URL) async {
        let ended = Task {
            for await _ in session.snapshotUpdates() {}
        }
        let input = Task {
            do {
                for try await line in FileHandle.standardInput.bytes.lines {
                    let text = line.trimmingCharacters(in: .whitespaces)
                    switch text.lowercased() {
                    case "": continue
                    case "end", "quit", "exit": return
                    case "run":
                        let code = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
                        if let result = await session.runTests(code: code) { Self.printRun(result) }
                    case "mute":
                        await session.setMicrophoneMuted(true)
                        Terminal.say(Terminal.dim("[muted]"))
                    case "unmute":
                        await session.setMicrophoneMuted(false)
                        Terminal.say(Terminal.dim("[unmuted]"))
                    case "pause":
                        await session.pause()
                        Terminal.say(Terminal.dim("[paused]"))
                    case "resume":
                        await session.resume()
                        Terminal.say(Terminal.dim("[resumed]"))
                    case "time":
                        if let snapshot = await session.latestSnapshot {
                            Terminal.say(Terminal.dim("[\(Terminal.clock(snapshot.remaining)) left, \(snapshot.phase.displayName)]"))
                        }
                    default:
                        await session.send(text)
                    }
                }
            } catch {}
        }
        // Whichever comes first: the user ends it, stdin closes, or the interviewer ends it.
        // Not a task group: a group waits for every child, and a child awaiting `ended.value`
        // doesn't stop when cancelled (the unstructured task it awaits keeps running), so
        // typing `end` hung until the interview ended on its own.
        let first = FirstOf()
        await withCheckedContinuation { (done: CheckedContinuation<Void, Never>) in
            Task { _ = await input.value; if first.claim() { done.resume() } }
            Task { _ = await ended.value; if first.claim() { done.resume() } }
        }
        input.cancel()
        ended.cancel()
    }

    /// Sends the file to the interviewer whenever it changes (checked every 300 ms).
    static func watch(_ file: URL, session: InterviewSession) async {
        var lastModified: Date?
        var lastText: String?
        while !Task.isCancelled {
            let modified = (try? FileManager.default.attributesOfItem(atPath: file.path))?[.modificationDate] as? Date
            if modified != lastModified {
                lastModified = modified
                if let text = try? String(contentsOf: file, encoding: .utf8), text != lastText {
                    if lastText != nil { await session.codeChanged(text) }
                    lastText = text
                }
            }
            try? await Task.sleep(for: .milliseconds(300))
        }
    }

    // MARK: - Terminal output

    /// Prints the statement when the interviewer presents it, and every line as it finishes.
    static func follow(_ session: InterviewSession) async {
        var printed = Set<UUID>()
        var shownStatement = false
        var lastPhase: Phase?
        let problem = await session.problem
        let interviewer = session.setup.interviewerName
        for await snapshot in session.snapshotUpdates() {
            if snapshot.problemRevealed && !shownStatement {
                shownStatement = true
                var text = "\n" + problem.statement
                for (i, example) in problem.examples.enumerated() {
                    text += "\n\nExample \(i + 1): \(example.input) → \(example.output)"
                    if let explanation = example.explanation { text += "\n  \(explanation)" }
                }
                if !problem.constraints.isEmpty { text += "\n\nConstraints:\n" + problem.constraints.map { "- \($0)" }.joined(separator: "\n") }
                Terminal.say(Terminal.dim(text) + "\n")
            }
            if snapshot.phase != lastPhase {
                lastPhase = snapshot.phase
                Terminal.say(Terminal.dim("[\(snapshot.phase.displayName) · \(Terminal.clock(snapshot.remaining)) left]"))
            }
            for entry in snapshot.transcript where !printed.contains(entry.id) {
                switch entry.speaker {
                case .interviewer:
                    guard entry.end != nil else { continue }
                    Terminal.say("\(Terminal.bold(interviewer)): \(entry.text)\(entry.interrupted ? " —" : "")")
                case .candidate:
                    Terminal.say(Terminal.dim("you: \(entry.text)"))
                case .event:
                    Terminal.say(Terminal.dim(entry.text))
                }
                printed.insert(entry.id)
            }
        }
    }

    static func printRun(_ result: RunResult) {
        Terminal.say(Terminal.dim("[tests] \(result.summary)"))
        if let message = result.message, result.status == .compileError || result.status == .runtimeError {
            Terminal.say(Terminal.dim(message))
        }
    }

    static func summarize(_ result: SessionResult, language: CodeLanguage, interviewerName: String) {
        Terminal.say("")
        Terminal.say("Interview over: \(result.problem.title), \(Terminal.clock(result.outcome.elapsed)) used, ended \(result.outcome.endReason?.rawValue ?? "—").")
        if let run = result.lastRun { Terminal.say("Last run: \(run.summary)") }
        if let report = result.report {
            Terminal.say("Report: \(Terminal.bold(report.overall.displayName)). \(report.headline)")
        } else if let error = result.outcome.reportError {
            Terminal.say("The report failed: \(error)")
        }
        Terminal.say(String(format: "Estimated cost: $%.2f.", result.outcome.cost.totalUSD))
        guard let directory = result.directory else { return }
        let transcript = TranscriptMarkdown.render(
            transcript: result.transcript, phases: [], code: result.finalCode.map { [.init(at: result.outcome.elapsed, code: $0)] } ?? [],
            language: language, interviewerName: interviewerName, candidateName: "You")
        try? Data(("# \(result.problem.title)\n\n" + transcript).utf8).write(to: directory.url.appending(path: "transcript.md"))
        if let report = result.report {
            try? Data(ReportMarkdown.render(report, title: result.problem.title, language: language).utf8)
                .write(to: directory.url.appending(path: "report.md"))
        }
        Terminal.say("Saved to \(directory.url.path) (transcript.md\(result.report == nil ? "" : ", report.md") and the app's files).")
    }
}

/// True for the first caller only.
final class FirstOf: Sendable {
    private let claimed = Atomic<Bool>(false)
    func claim() -> Bool { !claimed.exchange(true, ordering: .relaxed) }
}
