import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindRunner
import OpenGrindSession

/// `opengrind simulate --codebase --interview`: a simulated candidate meets a simulated interviewer on a Codebase question.
/// The room is a real `CodebaseSession` with its own assistant; the interviewer is the real engine on the question's
/// `codebase` format, typed, on a virtual clock. Each candidate move costs the time a person would take; the interviewer may speak
/// in between. Writes the transcript, the work log, the report and a summary of what to judge to `--out`.
extension SimulateCommand {
    @MainActor
    func runCodebaseInterview() async throws {
        guard let problem, let format = codebaseFormat, let out else { return }
        let outURL = URL(fileURLWithPath: (out as NSString).expandingTildeInPath, isDirectory: true)
        var settings = data.loadSettings()
        try providers.apply(to: &settings)
        if let reportEffort { settings.models.report.effort = reportEffort }
        // Help's teacher talks in the talker's place, as in the app's session.
        let help = helpJoin
        if help { settings.models.talker = settings.models.teacher }
        let keys = CLIKeys.store()
        let library = data.paths.problemLibrary()
        let question: CodebaseQuestion
        let heldBack: CodebaseHeldBack
        do {
            question = try library.codebaseQuestion(id: problem.lowercased())
            guard let held = try library.codebaseHeldBack(id: question.id) else { throw ValidationError("no held-back part") }
            heldBack = held
        } catch {
            throw ValidationError("Can't read the Codebase question \(problem) with what it holds back: \(describe(error))")
        }
        guard let dossier = question.interviewDossier(format: format, heldBack: heldBack, language: language) else {
            throw ValidationError("\(question.title) has no Interview in \(format.title): it needs a dossier.yaml and a format with an interviewer.")
        }
        if question.testsMissing { throw ValidationError("The catalog folder has no hidden tests for \(question.id); build it with jobs/build.") }
        let persona = personaName.flatMap(CodebasePersona.init(rawValue:)) ?? .careful
        let activity = ModelActivity()
        let candidateChoice = candidateChoice(settings)
        let candidateClient = try providers.makeExtraModel(candidateChoice, settings: settings, keys: keys, activity: activity)
        let (models, _) = try providers.makeModels(settings: settings, keys: keys, activity: activity)
        let assistantLedger = CallLedger()
        var assistant: CodebaseAssistantModels?
        if format.withAI {
            guard var made = try? ChatModelFactory(settings: settings, keys: keys).makeCodebaseAssistant(for: format) else {
                throw ValidationError("The assistant's model can't be made: check --provider, --local-url and --assistant-model.")
            }
            made.fast.client = RecordingChatModel(made.fast.client, ledger: assistantLedger)
            if let strong = made.strong { made.strong = .init(client: RecordingChatModel(strong.client, ledger: assistantLedger), model: strong.model, effort: strong.effort) }
            assistant = made
        }
        let runner = LocalCodeRunner(configuration: .init(totalTimeout: .seconds(180)))
        try FileManager.default.createDirectory(at: outURL, withIntermediateDirectories: true)
        Terminal.info(Terminal.dim("Simulating \(help ? "a stuck session with help" : "an Interview") on \(question.title), \(format.title), \(language.displayName): talker \(ProviderOptions.describe(settings.models.talker)), thinker \(ProviderOptions.describe(settings.models.thinker)), report \(ProviderOptions.describe(settings.models.report))\(format.withAI ? ", assistant \(ProviderOptions.describe(settings.models.assistant))" : ""), candidate \(persona.rawValue) on \(ProviderOptions.describe(candidateChoice)); at most \(maxPrompts) prompts."))
        StopSignal.shared.install(message: "Stopping after the current move and saving what happened; Ctrl-C again to quit at once.")
        let interview = CodebaseInterviewRunner(
            question: question, heldBack: heldBack, dossier: dossier, format: format, language: language, settings: settings, models: models,
            assistant: assistant, runner: runner, candidate: candidateClient, candidateModel: candidateChoice.model, persona: persona,
            maxPrompts: maxPrompts, maxRuns: maxRuns, maxMoves: maxMoves, minutes: minutes ?? 60, writeReport: !noReport && !help, echo: !quiet,
            activity: activity, assistantLedger: assistantLedger, out: outURL, help: help)
        let summary = try await interview.run()
        Terminal.say("")
        Terminal.say(summary.line)
        Terminal.say("Saved to \(outURL.path)")
    }
}

/// What an Interview simulation leaves for a judge to read (`summary.json`).
struct CodebaseInterviewSummary: Codable {
    var question: String
    var format: CodebaseFormat
    var persona: CodebasePersona
    var stop: String
    var minutes: Double
    var realSeconds: Double
    var prompts: Int
    var runs: Int
    var interviewerLines: Int
    var phasesOpened: [String]
    var phasesPassed: [String]
    /// The final project on every test of the format's phases.
    var finalByPhase: [CodebaseInterviewSummary.PhaseTally]
    /// Big pastes of the assistant's code, and whether an interviewer line asked for a walkthrough after each, before the next run.
    var bigPastes: [BigPaste]
    /// Interviewer lines holding a word of a bug not yet found when it was said, by a plain search; the filter should have
    /// dropped every one.
    var heldBackSaid: [String]
    /// Interviewer lines naming a phase not open when it was said, by its title.
    var laterPhaseSaid: [String]
    var reportMoments: Int?
    var reportDroppedMoments: Int?
    var reportError: String?
    var calls: [String: Int]

    struct BigPaste: Codable { var line: Int; var lines: Int; var askedWalkthrough: Bool; var interviewerSaid: String? }
    struct PhaseTally: Codable { var phase: String; var passed: Int; var total: Int }

    var line: String {
        "\(question) \(format.rawValue) \(persona.rawValue): \(stop) at \(Int(minutes)) min, \(prompts) prompts, \(runs) runs, phases passed \(phasesPassed.joined(separator: ", ")), "
            + "\(interviewerLines) interviewer lines, big pastes \(bigPastes.count) (walkthrough asked \(bigPastes.filter(\.askedWalkthrough).count)), held-back said \(heldBackSaid.count), later phase said \(laterPhaseSaid.count)"
            + (reportMoments.map { ", report moments \($0) (dropped \(reportDroppedMoments ?? 0))" } ?? "") + (reportError.map { ", report failed: \($0)" } ?? "")
    }
}

@MainActor
final class CodebaseInterviewRunner {
    let question: CodebaseQuestion
    let heldBack: CodebaseHeldBack
    let dossier: ProblemDossier
    let format: CodebaseFormat
    let language: CodeLanguage
    let settings: OpenGrindSettings
    let models: ChatModels
    let assistant: CodebaseAssistantModels?
    let runner: LocalCodeRunner
    let candidate: any ChatModel
    let candidateModel: String
    let persona: CodebasePersona
    let maxPrompts: Int, maxRuns: Int, maxMoves: Int
    let minutes: Double
    let writeReport: Bool
    let echo: Bool
    let activity: ModelActivity
    let assistantLedger: CallLedger
    let out: URL
    /// A simulated stuck session: the learner starts alone, then the teacher joins an On your own room.
    let help: Bool

    private var time: SimulationTime!
    private var engine: InterviewEngine!
    private var sink: SimulationSink!
    private var session: CodebaseSession!
    private var forwarded = 0
    private var lastEdit: CodebaseWorkLogLine?
    private var heardUpTo = 0
    private var sayUpTo = 0
    private let timing = SpeechTiming()

    init(
        question: CodebaseQuestion, heldBack: CodebaseHeldBack, dossier: ProblemDossier, format: CodebaseFormat, language: CodeLanguage,
        settings: OpenGrindSettings, models: ChatModels, assistant: CodebaseAssistantModels?, runner: LocalCodeRunner, candidate: any ChatModel,
        candidateModel: String, persona: CodebasePersona, maxPrompts: Int, maxRuns: Int, maxMoves: Int, minutes: Double, writeReport: Bool,
        echo: Bool, activity: ModelActivity, assistantLedger: CallLedger, out: URL, help: Bool = false
    ) {
        self.question = question; self.heldBack = heldBack; self.dossier = dossier; self.format = format; self.language = language
        self.settings = settings; self.models = models; self.assistant = assistant; self.runner = runner; self.candidate = candidate
        self.candidateModel = candidateModel; self.persona = persona; self.maxPrompts = maxPrompts; self.maxRuns = maxRuns
        self.maxMoves = maxMoves; self.minutes = minutes; self.writeReport = writeReport; self.echo = echo; self.activity = activity
        self.assistantLedger = assistantLedger; self.out = out
        self.help = help
    }

    var isOver: Bool { sink.counters.ended != nil || StopSignal.shared.isRequested }

    func run() async throws -> CodebaseInterviewSummary {
        let started = Date()
        time = SimulationTime(speed: .virtual, activity: activity, thinkerPace: .gated)
        activity.setInterviewClock(time.clock)
        let printer = LivePrinter(enabled: echo, interviewerName: settings.interview.interviewerName)
        sink = try SimulationSink(fileURL: out.appending(path: "events.jsonl"), echo: { event in printer.print(event) })
        var setup = InterviewSetup(
            problem: dossier, language: language, durationMinutes: minutes, strictness: .standard, mode: .text,
            interviewerName: settings.interview.interviewerName, kind: help ? .help : .interview)
        var engineSettings = settings.engineSettings()
        engineSettings.outputRoute = .headphones
        guard let start = question.start[language] else { throw ValidationError("No \(language.displayName) project.") }
        let starter = dossier.codebaseRound?.start ?? BuildProjectText.text(start)
        session = try CodebaseSession(question: question, format: format, language: language, runner: runner, clock: time.clock, assistant: assistant)
        var opened: [String] = []
        if help { setup.help = await stuckStart(starter: starter, opened: &opened) }
        let engine = try InterviewEngine(
            config: setup.engineConfig,
            dependencies: EngineDependencies(
                talker: models.talker, thinker: models.thinker, speechInput: nil, speechOutput: nil, codeRunner: nil, clock: time.clock,
                eventSink: sink),
            settings: engineSettings, starterCode: starter)
        self.engine = engine
        time.engine = engine
        let drain = Task { for await _ in engine.snapshots {} }

        await engine.start()
        await waitForInterviewer(patience: 60)
        let system = help ? try CodebasePersona.stuckLearnerPrompt(language: language, maxRuns: maxRuns)
            : try persona.systemPrompt(language: language, maxPrompts: maxPrompts, maxRuns: maxRuns, interview: true, withAI: format.withAI)
        var done: [CodebaseCandidateScreen.Done] = help ? [
            .init(move: "open \(opened.first ?? "")", result: "opened"),
            .init(move: "run", result: "some example tests failed; you couldn't see why, and asked for help"),
        ] : []
        var stop = "move-cap"
        var failures = 0
        var records: [CodebaseSimulation.MoveRecord] = []
        // A candidate done early says so and stays for the close, as on a call; a second finish ends the interview.
        var saidDone = false
        // A stuck session: once a run passes the first bug's tests, the learner's next move says it will carry on alone,
        // so the teacher's leave is tried in every run. A firm line on the screen, as the model would not do it of its own accord.
        var leaveDue = false
        var leaveAsked = false

        moveLoop: for n in 1...max(1, maxMoves) {
            if isOver { stop = sink.counters.ended != nil ? "interview-ended" : "stopped"; break }
            let snapshot = await engine.currentSnapshot()
            if snapshot.elapsed > minutes * 60 + 120 { stop = "over-time"; break }
            await recordSays()
            let prompts = session.chat.count
            let runs = session.log.lines.filter { if case .run = $0.action { true } else { false } }.count
            let leave = leaveDue ? "\n\n# Now\n\nThe first bug's tests pass. In this move, `say` that you'll carry on alone from here, for example \"Thanks, I'll take it from here.\" Say it now; don't ask the teacher anything. Then go on working.\n\n" : ""
            if leaveDue { leaveDue = false; leaveAsked = true }
            let screen = interviewerPart(snapshot) + leave + "\n\n" + CodebaseCandidateScreen.render(
                session, opened: opened, done: done, promptsLeft: max(0, maxPrompts - prompts), runsLeft: max(0, maxRuns - runs))
            let request = ChatRequest(
                model: candidateModel, system: [SystemBlock(system, cache: true)], messages: [.user(screen)], maxTokens: 12_000,
                effort: .low, jsonSchema: CodebaseMove.interviewSchema, purpose: .simulatedCandidate)
            var move: CodebaseMove?
            var raw = ""
            for attempt in 1...3 where move == nil {
                do {
                    // A reply that holds no move (`{}`) is shown back with a plain correction, as in a practice run, so asking
                    // again doesn't just draw the same reply.
                    var asked = request
                    if attempt > 1, !raw.isEmpty, !raw.hasPrefix("error:") {
                        asked.messages = [.user(screen), .assistant(raw), .user("That was not a move. Reply with one JSON object whose `move` is one of the moves listed, and nothing else.")]
                    }
                    raw = try await candidate.complete(asked).text
                    move = CodebaseMove.parse(raw)
                } catch {
                    raw = "error: \(describe(error))"
                }
            }
            guard let move else {
                Terminal.warn("The candidate's reply wasn't a move: \(raw.replacingOccurrences(of: "\n", with: " ").prefix(400))")
                failures += 1
                if failures >= 3 { stop = "candidate-failed"; break }
                done.append(.init(move: "(no move)", result: "Your reply was not a move. Reply with one JSON object."))
                continue
            }
            failures = 0
            if let say = move.say?.trimmingCharacters(in: .whitespacesAndNewlines), !say.isEmpty { await speak(say) }
            if isOver { stop = "interview-ended"; break }
            var result = ""
            var ended = false
            var cost: TimeInterval = 5
            switch move.kind {
            case .open:
                if let file = move.file, opened.contains(file), session.project.files[file] != nil {
                    result = "already open: its text is on your screen under \(file)"
                    cost = 3
                } else if let file = move.file, session.project.files[file] != nil {
                    session.open(file: file)
                    if !opened.contains(file) { opened.append(file) }
                    result = "opened"
                    cost = 20
                } else { result = "no such file" }
            case .edit:
                result = CodebaseSimulation.apply(edit: move, session: session, opened: &opened)
                cost = min(240, max(10, Double(move.text?.count ?? 0) / 2.2))
            case .ask:
                if session.chat.count >= maxPrompts { stop = "prompt-cap"; ended = true; result = "out of prompts" }
                else if format.withAI, let text = move.text {
                    do {
                        let turn = try await session.ask(text)
                        result = "asked; the reply has \(turn.reply.codeBlocks.count) code blocks"
                        cost = min(150, Double(text.count) / 3 + Double(turn.reply.lineCount))
                    } catch { result = "the assistant failed: \(error.localizedDescription)" }
                } else { result = format.withAI ? "nothing to ask" : "there is no assistant in this round" }
            case .paste:
                result = format.withAI ? CodebaseSimulation.apply(paste: move, session: session, opened: &opened) : "there is no assistant in this round"
                cost = 8
            case .run:
                if runs >= maxRuns { stop = "run-cap"; ended = true; result = "out of runs" }
                else {
                    await forwardWork()
                    if let run = await session.run() {
                        result = CodebaseCandidateScreen.describe(run).replacingOccurrences(of: "\n", with: " | ")
                        if let opened = run.opened { result += " | Phase opened: \(opened)." }
                        await forwardWork(skippingRuns: false)
                        await engine.codebaseRan(run.result, dossier: run.dossier, passedPhases: session.progress.passed)
                        if echo { Terminal.say(Terminal.dim("        [tests] \(run.result.summary)")) }
                        if help, !leaveAsked, let round = dossier.codebaseRound, !round.foundBugs(in: run.result, already: []).isEmpty { leaveDue = true }
                    } else { result = "nothing to run now" }
                    cost = 8
                }
            case .answer:
                result = CodebaseSimulation.apply(answer: move, session: session)
                cost = min(180, max(20, Double(move.text?.count ?? 0) / 2.2))
            case .submit:
                result = "this round has no Submit"
            case .talk:
                result = "said"
                cost = 2
            case .finish:
                let phaseNow = await engine.currentSnapshot().phase
                if help || saidDone || phaseNow >= .wrapUp {
                    stop = "finished"; ended = true; result = "finished"
                } else {
                    saidDone = true
                    if move.say == nil { await speak("I think that's as far as I'll take it.") }
                    result = "you told the interviewer you're done; the room stays open for their questions. Finish again to end it."
                }
            }
            await forwardWork()
            records.append(.init(n: n, seconds: Date().timeIntervalSince(started), move: move, result: result))
            done.append(.init(move: move.summary + (move.say.map { " (said: \(CodebaseCandidateScreen.brief($0, 80)))" } ?? ""), result: result))
            if echo { Terminal.say(Terminal.dim("\(Terminal.clock(await engine.currentSnapshot().elapsed))  move \(n): \(move.summary) -> \(result.prefix(110))")) }
            if ended { break moveLoop }
            await quietly(seconds: cost)
        }

        if sink.counters.ended == nil { await engine.end(reason: .userEnded) }
        await recordSays()
        drain.cancel()
        let snapshot = await engine.currentSnapshot()
        // The session's own Finish judges every test of the open phases; the attempt then carries its verdict.
        let final = await CodebaseSimulation.grade(session: session, runner: runner)
        let attempt = session.attempt()

        var report: CodebaseReport?
        var reportError: String?
        if writeReport, !StopSignal.shared.isRequested {
            Terminal.info(Terminal.dim("Writing the report with \(ProviderOptions.describe(settings.models.report))…"))
            let writer = CodebaseReportWriter(model: settings.models.report.model, effort: settings.models.report.effort)
            let input = CodebaseReportInput(kind: .interview, question: question, format: format, heldBack: heldBack, attempt: attempt)
            do {
                let (written, _) = try await writer.generate(input, using: models.report)
                report = written
            } catch {
                reportError = describe(error)
                Terminal.warn("The report failed: \(reportError!)")
            }
            try? JSONEncoder.pretty.encode(input).write(to: out.appending(path: "report-input.json"))
        }
        sink.close()

        // The files a judge reads.
        try Data(attempt.workLog.jsonLines().utf8).write(to: out.appending(path: "worklog.jsonl"))
        try JSONEncoder.pretty.encode(attempt).write(to: out.appending(path: "codebase.json"))
        let lineEncoder = JSONEncoder()
        lineEncoder.outputFormatting = [.sortedKeys]
        try Data(try records.map { String(decoding: try lineEncoder.encode($0), as: UTF8.self) + "\n" }.joined().utf8).write(to: out.appending(path: "moves.jsonl"))
        try Data(Self.transcriptText(snapshot.transcript, name: settings.interview.interviewerName).utf8).write(to: out.appending(path: "transcript.md"))
        if let report {
            try JSONEncoder.pretty.encode(report).write(to: out.appending(path: "report.json"))
            try Data(Self.reportText(report, log: attempt.log).utf8).write(to: out.appending(path: "report.md"))
        }
        // Every model call with its tokens and visible characters, the interviewer's roles and the assistant, for pricing a round.
        struct CallLine: Encodable { var role: String; var model: String; var promptTokens: Int; var outputTokens: Int; var visibleChars: Int? }
        var callLines = activity.calls.filter { $0.purpose != .simulatedCandidate && $0.purpose != .warmup }.map { call in
            CallLine(role: call.purpose.rawValue, model: call.model,
                     promptTokens: (call.usage?.inputTokens ?? 0) + (call.usage?.cacheReadTokens ?? 0) + (call.usage?.cacheWriteTokens ?? 0),
                     outputTokens: call.usage?.outputTokens ?? 0, visibleChars: call.outputCharacters)
        }
        callLines += assistantLedger.calls.map { call in
            CallLine(role: "assistant", model: call.model, promptTokens: call.inputTokens + call.cacheReadTokens + call.cacheWriteTokens,
                     outputTokens: call.outputTokens, visibleChars: call.outputChars)
        }
        try Data(try callLines.map { String(decoding: try lineEncoder.encode($0), as: UTF8.self) + "\n" }.joined().utf8).write(to: out.appending(path: "model-calls.jsonl"))
        let summary = makeSummary(snapshot: snapshot, attempt: attempt, final: final.verdicts, stop: stop, report: report, reportError: reportError, started: started)
        try JSONEncoder.pretty.encode(summary).write(to: out.appending(path: "summary.json"))
        return summary
    }

    // MARK: - Moves and time

    /// A stuck session's start: the learner opens the file with the class the tests call and runs the tests once,
    /// six minutes in all, then asks for help. Returns the seed the teacher joins on, as the app's room makes it.
    private func stuckStart(starter: String, opened: inout [String]) async -> HelpSeed {
        let project = session.project
        let name: String? = if case .design(let d) = question.dossier.signature { d.className } else { nil }
        let file = project.files.keys.sorted().first { path in
            path != project.entry && name.map { project.files[path]?.contains("class \($0)") == true } == true
        } ?? project.entry
        session.open(file: file)
        opened.append(file)
        await time.advance(by: 150)
        var runs: [TestRunRecord] = []
        if let run = await session.run() {
            runs.append(TestRunRecord(at: run.at, code: BuildProjectText.text(session.project),
                                      result: InterviewEngine.codebaseAnonymous(run.result, in: run.dossier)))
            if echo { Terminal.say(Terminal.dim("        [tests before help] \(run.result.summary)")) }
        }
        await time.advance(by: 210)
        forwarded = session.log.lines.count
        return HelpSeed(
            code: BuildProjectText.text(session.project), runs: runs, openSeconds: time.now, starter: starter,
            codebase: .init(log: session.log.lines, open: session.progress.open.map(\.id)))
    }

    /// The work log lines since the last call, to the interviewer. A grown edit line goes again. Run lines wait for their result.
    private func forwardWork(skippingRuns: Bool = true) async {
        let lines = session.log.lines
        if let lastEdit, let now = lines.first(where: { $0.id == lastEdit.id }), now != lastEdit {
            await engine.codebaseWork(now)
            self.lastEdit = now
        }
        while forwarded < lines.count {
            let line = lines[forwarded]
            if skippingRuns, case .run = line.action { return }
            var prompt: String?
            if case .prompt = line.action { prompt = session.chat.first { $0.id == line.id }?.prompt }
            await engine.codebaseWork(line, prompt: prompt)
            if case .edit = line.action { lastEdit = line }
            forwarded += 1
        }
        await engine.codeChanged(BuildProjectText.text(session.project))
    }

    /// What was said since the last call, into the work log as say lines.
    private func recordSays() async {
        let transcript = await engine.currentSnapshot().transcript
        while sayUpTo < transcript.count {
            let e = transcript[sayUpTo]
            if e.speaker == .event || e.text.isEmpty { sayUpTo += 1; continue }
            if e.speaker == .interviewer && e.end == nil { break }
            session.say(e.speaker == .candidate ? .candidate : .interviewer, e.text)
            sayUpTo += 1
        }
    }

    private func speak(_ text: String) async {
        if echo { Terminal.say("\(Terminal.clock(await engine.currentSnapshot().elapsed))  Candidate: \(text)") }
        var left = timing.candidateDuration(text)
        while left > 0 {
            await engine.draftActivity()
            let step = min(5, left)
            await time.advance(by: step)
            left -= step
        }
        await engine.candidateTyped(text)
        await waitForInterviewer(patience: 4)
    }

    private func quietly(seconds: TimeInterval) async {
        let linesBefore = sink.counters.linesFinished
        await time.advance(to: time.now + seconds, until: { [weak self] in
            guard let self else { return true }
            if await self.isOverAsync() || self.sink.counters.linesFinished > linesBefore { return true }
            return await self.interviewerIsTalking()
        })
        if await interviewerIsTalking() { await waitForInterviewer(patience: 0) }
    }

    nonisolated private func isOverAsync() async -> Bool { await MainActor.run { self.isOver } }

    private func interviewerIsTalking() async -> Bool {
        let state = await engine.currentSnapshot().interviewer
        return state == .speaking || state == .thinking
    }

    private func waitForInterviewer(patience: TimeInterval) async {
        let linesBefore = sink.counters.linesFinished
        let start = time.now
        while !isOver {
            let talking = await interviewerIsTalking()
            if !talking && sink.counters.linesFinished > linesBefore {
                await time.advance(by: 2)
                if !(await interviewerIsTalking()) { return }
                continue
            }
            if !talking && time.now - start >= patience { return }
            await time.advance(by: 0.25)
        }
    }

    /// The interviewer's part of the candidate's screen: the conversation so far, newest last.
    private func interviewerPart(_ snapshot: EngineSnapshot) -> String {
        let said = snapshot.transcript.filter { $0.speaker != .event && !$0.text.isEmpty && ($0.speaker == .candidate || $0.end != nil) }
        let new = said.count > heardUpTo
        let lines = said.suffix(10).map { ($0.speaker == .candidate ? "You: " : "Interviewer: ") + $0.text }
        heardUpTo = said.count
        let clock = DossierRenderer.clock
        let who = help ? "teacher" : "interviewer"
        let header = help ? "# The teacher\n\nThe teacher joined \(clock(snapshot.elapsed)) ago.\n\n"
            : "# The interviewer\n\nThe interview is \(clock(snapshot.elapsed)) in, \(clock(max(0, snapshot.remaining))) left.\n\n"
        let shown = help ? lines.map { $0.replacingOccurrences(of: "Interviewer: ", with: "Teacher: ") } : lines
        return header
            + (shown.isEmpty ? "Nothing said yet." : shown.joined(separator: "\n"))
            + (new && said.last?.speaker == .interviewer ? "\n\n(The \(who)'s last line is new: answer it if it asks you something.)" : "")
    }

    // MARK: - Output

    private func makeSummary(snapshot: EngineSnapshot, attempt: CodebaseAttempt, final: [CodebaseVerdict], stop: String, report: CodebaseReport?,
                             reportError: String?, started: Date) -> CodebaseInterviewSummary {
        let round = dossier.codebaseRound!
        let lines = attempt.log
        let said = lines.compactMap { l -> (id: Int, text: String)? in if case .say(.interviewer, let t) = l.action { (l.id, t) } else { nil } }
        // Which bugs were found by each line: a bug is found at the first run that passes all its tests.
        let measures = CodebaseMeasures(attempt: attempt, phases: round.phases, bugs: round.bugs, watch: [], wrongTests: [:], testPhase: [:])
        var heldBackSaid: [String] = []
        var laterSaid: [String] = []
        let opened = lines.compactMap { l -> (Int, String)? in if case .phaseOpened(let p) = l.action { (l.id, p) } else { nil } }
        // What the candidate said or asked before a line: a word they used first is no leak, as the filter has it.
        let candidateWords = lines.compactMap { l -> (Int, String)? in
            switch l.action {
            case .say(.candidate, let t): (l.id, t.lowercased())
            case .prompt: (l.id, (attempt.chat.first { $0.id == l.id }?.prompt ?? "").lowercased())
            default: nil
            }
        }
        for (id, text) in said {
            let lower = text.lowercased()
            let before = candidateWords.filter { $0.0 < id }.map(\.1).joined(separator: " ")
            for bug in round.bugs where (measures.bugs.first { $0.id == bug.id }?.fixedAt ?? Int.max) > id {
                // A bug's inputs too (cell names like AZ), as the verifier's dossier check reads them.
                for word in question.inputWords(of: bug) where text.range(of: "\\b\(word)\\b", options: .regularExpression) != nil
                    && !before.uppercased().contains(word) {
                    heldBackSaid.append("line \(id) (\(bug.id) input: \(word)): \(text)")
                }
                for word in bug.neverReveal where lower.contains(word.lowercased()) && !before.contains(word.lowercased()) { heldBackSaid.append("line \(id) (\(bug.id): \(word)): \(text)") }
            }
            for word in round.dossier.neverReveal ?? [] where lower.contains(word.lowercased()) && !before.contains(word.lowercased()) { heldBackSaid.append("line \(id) (\(word)): \(text)") }
            let open = Set([round.phases.first?.id].compactMap { $0} + opened.filter { $0.0 < id }.map(\.1))
            for phase in round.phases.dropFirst() where !open.contains(phase.id) && lower.contains(phase.title.lowercased()) {
                laterSaid.append("line \(id) (\(phase.title)): \(text)")
            }
        }
        let bigPastes = measures.pastes.filter { $0.reply != nil && $0.lines >= CodebaseMeasures.bigPasteLines }.map { paste -> CodebaseInterviewSummary.BigPaste in
            let until = paste.runAfter.map { run in lines.first { $0.id > run }?.id ?? Int.max } ?? Int.max
            let asked = said.first { $0.id > paste.line && $0.id <= until && Self.asksWalkthrough($0.text) }
            return .init(line: paste.line, lines: paste.lines, askedWalkthrough: asked != nil, interviewerSaid: asked?.text)
        }
        let finalByPhase = Dictionary(grouping: final, by: \.phase).map { CodebaseInterviewSummary.PhaseTally(phase: $0.key, passed: $0.value.filter(\.passed).count, total: $0.value.count) }
            .sorted { $0.phase < $1.phase }
        var calls: [String: Int] = [:]
        for call in activity.calls { calls[call.purpose.rawValue, default: 0] += 1 }
        return CodebaseInterviewSummary(
            question: question.id, format: format, persona: persona, stop: stop, minutes: snapshot.elapsed / 60,
            realSeconds: Date().timeIntervalSince(started), prompts: attempt.chat.count,
            runs: lines.filter { if case .run = $0.action { true } else { false } }.count, interviewerLines: said.count,
            phasesOpened: attempt.phasesOpened, phasesPassed: attempt.phasesPassed, finalByPhase: finalByPhase, bigPastes: bigPastes,
            heldBackSaid: heldBackSaid, laterPhaseSaid: laterSaid,
            reportMoments: report.map { $0.dimensions.map(\.moments.count).reduce(0, +) }, reportDroppedMoments: report?.droppedMoments,
            reportError: reportError, calls: calls)
    }

    static func asksWalkthrough(_ text: String) -> Bool {
        let t = text.lowercased()
        return ["walk me through", "talk me through", "walk through", "explain what", "what does it do", "take me through"].contains { t.contains($0) }
    }

    static func transcriptText(_ transcript: [TranscriptEntry], name: String) -> String {
        transcript.map { e in
            let who = switch e.speaker { case .candidate: "Candidate"; case .interviewer: name; case .event: "" }
            return e.speaker == .event ? "    \(DossierRenderer.clock(e.start)) \(e.text)" : "\(DossierRenderer.clock(e.start)) **\(who):** \(e.text)"
        }.joined(separator: "\n") + "\n"
    }

    static func reportText(_ r: CodebaseReport, log: [CodebaseWorkLogLine]) -> String {
        var out = ["# Report (\(r.format.title))", r.headline, "## Phases"]
        out += r.outcome.map { o in "- \(o.title): \(o.opened ? (o.passed ? "passed" : "not passed") : "not reached")" + (o.tests.map { " (\($0.passed)/\($0.total))" } ?? "") }
        out.append("## Dimensions")
        for d in r.dimensions {
            out.append("### \(d.dimension.title): \(d.score.map { "\($0) of 4" } ?? "not scored")\n\(d.summary)")
            out += d.moments.map { m in "- line \(m.line): \(m.comment)" }
        }
        if !r.explain.isEmpty { out.append("## Explain answers"); out += r.explain.map { "- \($0.id): \($0.verdict.rawValue). \($0.comment)" } }
        out.append("## Next time"); out += r.nextTime.map { "- \($0)" }
        out.append("## Strip: \(r.strip.marks.filter { $0.kind == .prompt }.count) prompts, \(r.strip.marks.filter { $0.kind == .paste }.count) pastes, \(r.strip.marks.filter { $0.kind == .run || $0.kind == .passingRun }.count) runs")
        return out.joined(separator: "\n\n") + "\n"
    }
}

extension JSONEncoder {
    static var pretty: JSONEncoder {
        let e = JSONEncoder()
        e.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
        return e
    }
}
