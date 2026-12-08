import Foundation
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession
import Synchronization

/// How the simulated candidate reaches the interviewer.
enum SimulationChannel: String, CaseIterable, Sendable {
    /// Simulated ears and mouth: the engine's voice path (turn-taking, speculative starts,
    /// breath-pause cut-ins, lines that take time to say) without any audio.
    case voice
    /// Typed turns (`candidateTyped`), as in the app's text modes.
    case typed
    /// Real audio: the candidate's lines through TTS into the real ears (`FileSpeechInput`),
    /// the interviewer through the real mouth (`LocalSpeechOutput`) on an offline audio
    /// engine. Real time only.
    case audio
}

/// Knobs for one simulated interview.
struct SimulationConfig: Sendable {
    var persona: CandidatePersona
    var language: CodeLanguage
    var minutes: Double
    var strictness: Strictness
    var channel: SimulationChannel
    var speed: SimulationSpeed
    var thinkerPace: ThinkerPace = .gated
    /// Overrides the engine's wait after a candidate turn before the thinker runs (1 s).
    /// Longer coalesces several turns into one run: fewer, slower thinker calls.
    var thinkerDebounce: TimeInterval?
    var timing = SpeechTiming()
    /// How fast the candidate types, thinking included. A 15-line solution (~400 characters)
    /// then takes about three minutes.
    var typingCharactersPerSecond = 2.2
    /// How long the candidate stays quiet when they choose to say nothing and change nothing.
    var silentMoveSeconds = 15.0
    /// After the candidate speaks, how long to wait for the interviewer to start before the
    /// candidate goes on (the interviewer may `[WAIT]`).
    var replyPatienceSeconds = 4.0
    /// Gap between the end of an interviewer line and the candidate's answer.
    var reactionSeconds = 0.6
    var maxMoves = 300
    /// Record the learner's runs for the board when a Python 3 is found (live try), as the app does.
    var records = true
    var writeReport = true
    var candidateModel: String
    var interviewerName = "Sam"
    var echo = true
    /// A Learn session: the teacher's prompts and policies, a learner playing
    /// the candidate, and a summary in place of the report. `minutes` then only caps the run.
    var learn = false
    /// The question's board data when its page has it: the session reads cues and drives the board as the
    /// app's does. Nil: nothing is drawn.
    var board: BoardData?
    /// Help: the attempt the teacher joins. Set with `learn`; the session is of kind help, from this seed's work.
    var help: HelpSeed?
    /// A Learn session's style. A walkthrough on a question kind with no outline runs as Socratic, as the app does (`listening`).
    var teaching: TeachingStyle = .socratic
}

/// One candidate move and what came of it, for the output files.
struct CandidateMove: Codable, Sendable {
    var index: Int
    /// Interview seconds when the candidate was asked.
    var at: TimeInterval
    var interviewerSaid: String
    var events: [String]
    var say: String
    var codeChanged: Bool
    var code: String?
    /// Interview seconds when the typing finished.
    var codeAt: TimeInterval?
    var ranTests: Bool
    var testSummary: String?
    /// What the candidate's model wrote but the driver didn't say (after a question).
    var unsaid: String?
    var interruptedAfter: String?
    /// A walkthrough listener: seconds into the teacher's line when the learner started speaking over it.
    var spokeOverAfter: TimeInterval?
    /// A walkthrough listener: what the learner heard of that line before it stopped; nil when the teacher kept talking.
    var teacherStoppedAfter: String?
    /// A walkthrough listener asked to speak over the line but it had already ended, or the channel is typed: they spoke after it.
    var spokeAfterLine: Bool?
    /// A typed walkthrough, read mode: the learner pressed Go on.
    var pressedGoOn: Bool?
    /// The model's raw text when it couldn't be read as a move.
    var unreadable: String?
    /// The move was read only leniently (`LenientJSON`: missing properties defaulted, raw
    /// newlines in strings escaped).
    var repaired: Bool?
    /// Real seconds the candidate's model took.
    var modelSeconds: TimeInterval
}

/// Everything a simulation produced.
struct SimulationResult: Sendable {
    var dossier: ProblemDossier
    var config: SimulationConfig
    var reportInput: ReportInput
    var snapshot: EngineSnapshot
    var report: Report?
    /// A Learn run's summary, in place of the report.
    var summary: LearnSummary?
    var reportError: String?
    var moves: [CandidateMove]
    var events: [SessionEvent]
    var counters: SimulationSink.Counters
    var calls: [ModelActivity.Call]
    var realSeconds: TimeInterval
    var frozenRealSeconds: TimeInterval
    var latency: LatencySummary
    var cost: CostSummary
    var startedAt: Date
    /// The new board's cues, one entry a cue (`cues.jsonl`); empty without board data.
    var cues: [CueLogEntry] = []
    /// The new board, when the session had one.
    var board: SimulatedBoard?
}

/// Runs one interview unattended: the real engine (talker, thinker, turn-taking, phases,
/// time limits, the code runner) against a `SimulatedCandidate` played by a model.
///
/// The driver is the candidate's body: it asks the candidate's model for a move whenever the
/// interviewer has finished speaking (or stayed quiet), then performs it in order: types the
/// code over a believable time, presses Run, says the line. Time is the interview clock,
/// virtual or real (`SimulationTime`).
final class SimulationRunner: @unchecked Sendable {
    let dossier: ProblemDossier
    let config: SimulationConfig
    let settings: OpenGrindSettings
    let models: ChatModels
    let candidateModel: any ChatModel
    let runner: (any CodeRunner)?
    let activity: ModelActivity
    let outDirectory: URL?
    /// Builds the real-audio rig (`--audio`); nil otherwise.
    let makeAudioRig: ((any InterviewClock) async throws -> AudioRig)?
    /// The app's board page in a headless browser, for a session with board data; nil runs the board with no page.
    let boardPage: BoardPage?
    private var board: SimulatedBoard?
    /// The lesson is a walkthrough that the engine walks: the learner is a listener (`listenerLoop`).
    private var listening = false

    private var time: SimulationTime!
    private var engine: InterviewEngine!
    private var sink: SimulationSink!
    private var ears: SimulatedEars?
    private var rig: AudioRig?
    private var candidate: SimulatedCandidate!
    private var code = ""
    /// A staged Build round: the stage the candidate's spec shows, to tell them when the next opens.
    private var buildStage: String?
    /// What the cache priming used, for the ledger (nil: nothing was primed).
    private var primingUsage: Usage?
    private var transcriptCursor = 0
    /// The interviewer's drawings the candidate has been told of: a person sees the shared board, so the candidate model is told
    /// what went up on it (round four: in its first sessions it asked for a case it could not see).
    private var drawingsTold = 0
    /// What the candidate was last told the board shows, from the page's report (`BoardSight`).
    private var boardSight = BoardSight()
    private var moves: [CandidateMove] = []
    private var pendingEvents: [String] = []
    private var unreadableInARow = 0
    private var engineHasCode = false
    /// The code at the last Run, so a repeated Run on unchanged code is skipped.
    private var lastRunCode: String?
    /// A walkthrough: the line the learner last spoke over, and how many seconds into it.
    private var spokenOver: (id: UUID, after: TimeInterval)?

    init(
        dossier: ProblemDossier, config: SimulationConfig, settings: OpenGrindSettings, models: ChatModels,
        candidateModel: any ChatModel, runner: (any CodeRunner)?, activity: ModelActivity, outDirectory: URL?,
        makeAudioRig: ((any InterviewClock) async throws -> AudioRig)? = nil, boardPage: BoardPage? = nil
    ) {
        self.dossier = dossier; self.config = config; self.settings = settings; self.models = models
        self.candidateModel = candidateModel; self.runner = runner; self.activity = activity
        self.outDirectory = outDirectory; self.makeAudioRig = makeAudioRig; self.boardPage = boardPage
    }

    func run() async throws -> SimulationResult {
        let startedAt = Date()
        time = SimulationTime(
            speed: config.channel == .audio ? .real : config.speed, activity: activity, thinkerPace: config.thinkerPace)
        activity.setInterviewClock(time.clock)
        if let outDirectory { try FileManager.default.createDirectory(at: outDirectory, withIntermediateDirectories: true) }
        let printer = LivePrinter(enabled: config.echo, interviewerName: config.interviewerName)
        sink = try SimulationSink(
            fileURL: outDirectory?.appending(path: "events.jsonl"), echo: { event in printer.print(event) })

        var speechInput: (any SpeechInput)?
        var speechOutput: (any SpeechOutput)?
        switch config.channel {
        case .voice:
            let ears = SimulatedEars()
            self.ears = ears
            speechInput = ears
            speechOutput = SimulatedMouth(clock: time.clock, timing: config.timing)
        case .typed:
            break
        case .audio:
            guard let makeAudioRig else { throw SimulationError.audioUnavailable }
            let rig = try await makeAudioRig(time.clock)
            self.rig = rig
            speechInput = rig.ears
            speechOutput = rig.mouth
        }

        // The engine's config as the app's session makes it, board data included.
        var setup = InterviewSetup(
            problem: dossier, language: config.language, durationMinutes: config.minutes, strictness: config.strictness,
            mode: config.channel == .typed ? .text : .voice, interviewerName: config.interviewerName,
            kind: config.help != nil ? .help : config.learn ? .learn : .interview)
        setup.board = config.board
        setup.help = config.help
        setup.teaching = config.teaching
        var interview = setup.engineConfig
        // Live try: the simulated lesson records the learner's runs as the app does, with the real recorder on this
        // simulator's own code runner, when a Python 3 is found and the board has a page to hold them.
        var found: SimulationRecorder?
        if config.records, interview.board != nil, boardPage != nil, let local = runner as? LocalCodeRunner {
            let candidate = TraceRecorder(runner: local)
            if await candidate.canRecord() {
                found = SimulationRecorder(candidate)
                interview.recordsRuns = true
            }
        }
        let recorder = found
        var engineSettings = settings.engineSettings()
        if config.learn {
            engineSettings.adaptForLearning(sql: dossier.sql != nil)
            engineSettings.silence.lessonSpeed = LessonSpeed.nearest(settings.lessonSpeed)
        }
        // Simulated speech has no echo; the cautious speaker rule would only slow barge-in.
        if config.channel != .typed { engineSettings.outputRoute = .headphones }
        if config.thinkerPace == .off { engineSettings.thinkerSchedule.enabled = false }
        if let debounce = config.thinkerDebounce { engineSettings.thinkerSchedule.turnDebounce = debounce }
        // A Build round's editor is a project, written as one text.
        // A walkthrough opens every stage from the start (`InterviewConfig.openingBuildStage`).
        let starter = dossier.isBuildRound
            ? ProblemCatalog.buildRoundStarter(for: dossier, language: config.language, through: interview.openingBuildStage)
            : LocalCodeRunner.starterCode(for: dossier, language: config.language)
        buildStage = dossier.isBuildRound ? interview.openingBuildStage ?? dossier.build?.stages.first?.id : nil
        // A Claude talker's cache is primed with the engine's own config and settings, as the app's session does, so the first talker
        // call reads the prefix this writes. Its usage is in the log and the ledger like any other call.
        let started = Date()
        if let usage = try? await models.primeTalkerCache(config: interview, settings: engineSettings) {
            primingUsage = usage
            sink.record(SessionEvent(t: 0, clock: time.now, kind: .modelCall(
                purpose: .warmup, model: engineSettings.talkerModel, usage: usage, stopReason: .maxTokens, timeToFirstToken: nil,
                totalTime: Date().timeIntervalSince(started))))
        }
        let engine = try InterviewEngine(
            config: interview,
            dependencies: EngineDependencies(
                talker: models.talker, thinker: models.thinker, speechInput: speechInput, speechOutput: speechOutput,
                codeRunner: runner, clock: time.clock, eventSink: sink, runRecorder: recorder, drawer: models.drawer),
            settings: engineSettings,
            starterCode: starter)
        self.engine = engine
        time.engine = engine
        // The engine's snapshot stream allows one consumer and buffers the newest value;
        // draining it keeps that buffer from holding a stale snapshot.
        let snapshots = engine.snapshots
        // The new board: opened before the session starts, as the room opens it, then fed each snapshot's drawings, as the
        // room is. Virtual time waits for the page (`SimulationTime.boardBehind`), which also takes the drawings it sees.
        var boardQueue: Task<Void, Never>?
        if let data = interview.board {
            let board = SimulatedBoard(data: data, room: CueRights.room(purpose: interview.purpose), problem: dossier, page: boardPage)
            self.board = board
            boardQueue = await board.start(feedback: engine)
            // The trace, forget and args calls of live try go through the same chain of calls as the cues, in order.
            await engine.setBoardPage { op in await board.engineCall(op) }
            time.boardBehind = { snapshot in board.take(snapshot) || (recorder?.busy ?? false) }
        }
        let board = self.board
        let drain = Task { for await snapshot in snapshots { board?.take(snapshot) } }

        listening = config.learn && interview.teachesAlone && LessonOutline(dossier: dossier) != nil
        candidate = try SimulatedCandidate(
            dossier: dossier, language: config.language, persona: config.persona, durationMinutes: config.minutes,
            model: config.candidateModel, learning: config.learn, listening: listening)
        // Help starts from the attempt's editor, which the engine already holds from the seed.
        code = config.help?.code ?? starter
        engineHasCode = config.help != nil
        if let last = config.help?.lastRunOfCodeNow { lastRunCode = last.code }

        rig?.start()
        await engine.start()
        if listening {
            // The teacher runs the lesson: the learner is asked as each of its lines begins.
            try await listenerLoop()
        } else {
            await waitForInterviewer(patience: 120)
            try await candidateLoop()
        }

        if sink.counters.ended == nil {
            await engine.end(reason: .userEnded)
        }
        drain.cancel()
        let snapshot = await engine.currentSnapshot()
        if let board {
            board.take(snapshot)
            board.finish()
            await boardQueue?.value
            boardPage?.close()
        }
        var input = await engine.reportInput()
        // The final quiet check, as the app's session makes it. Timing in a simulation runs on its
        // own clock, so quiet-check timing and wake counts are measured in real-time runs only.
        if input.quietChecks != nil { input.quietChecks = await engine.finalQuietCheck(code: nil) ?? input.quietChecks }
        rig?.stop(writingTo: outDirectory)

        var report: Report?
        var summary: LearnSummary?
        var reportError: String?
        if StopSignal.shared.isRequested {
            Terminal.warn("Stopped early; the report is skipped (report-input.json has what it needs).")
        } else if config.writeReport && config.learn {
            let writer = ProviderOptions.describe(settings.models.report)
            Terminal.info(Terminal.dim("Writing the summary with \(writer)…"))
            do {
                let generator = try LearnSummaryGenerator(settings.reportGenerator())
                let (written, completion) = try await generator.generate(input, using: models.report)
                summary = written
                sink.record(SessionEvent(t: input.elapsed, clock: time.now, kind: .modelCall(
                    purpose: .report, model: completion.model, usage: completion.usage, stopReason: completion.stopReason,
                    timeToFirstToken: completion.timeToFirstToken, totalTime: completion.totalTime)))
            } catch {
                reportError = describe(error)
                Terminal.warn("The summary failed: \(reportError!)")
            }
        } else if config.writeReport {
            let writer = ProviderOptions.describe(settings.models.report)
            Terminal.info(Terminal.dim("Writing the report with \(writer)…"))
            do {
                let generator = try settings.reportGenerator()
                let (written, completion) = try await generator.generate(input, using: models.report)
                report = written
                sink.record(SessionEvent(t: input.elapsed, clock: time.now, kind: .modelCall(
                    purpose: .report, model: completion.model, usage: completion.usage, stopReason: completion.stopReason,
                    timeToFirstToken: completion.timeToFirstToken, totalTime: completion.totalTime)))
            } catch {
                reportError = describe(error)
                Terminal.warn("The report failed: \(reportError!)")
            }
        }
        sink.close()

        var ledger = snapshot.usage
        if let primingUsage { ledger.record(primingUsage, model: engineSettings.talkerModel, purpose: .warmup) }
        for call in activity.calls where call.purpose == .report || call.purpose == .simulatedCandidate {
            if let usage = call.usage { ledger.record(usage, model: call.model, purpose: call.purpose) }
        }
        let latencies = sink.events.compactMap { event -> TurnLatency? in
            if case .latency(let turn) = event.kind { return turn } else { return nil }
        }
        return SimulationResult(
            dossier: dossier, config: config, reportInput: input, snapshot: snapshot, report: report, summary: summary,
            reportError: reportError, moves: moves, events: sink.events, counters: sink.counters, calls: activity.calls,
            realSeconds: Date().timeIntervalSince(startedAt), frozenRealSeconds: time.frozenRealSeconds,
            latency: LatencySummary(turns: latencies), cost: CostSummary(ledger: ledger), startedAt: startedAt,
            cues: board.map { CueLog.entries(events: sink.events, drawings: snapshot.boardDrawings, page: $0.outcomes) } ?? [],
            board: board)
    }

    // MARK: - The candidate

    private var isOver: Bool { sink.counters.ended != nil || StopSignal.shared.isRequested }

    private func candidateLoop() async throws {
        let hardStop = config.minutes * 60 + 120
        for index in 0..<config.maxMoves {
            if isOver { return }
            let snapshot = await engine.currentSnapshot()
            if snapshot.elapsed > hardStop {
                Terminal.warn("The interview ran \(Int(hardStop - config.minutes * 60)) s past its end; stopping it.")
                return
            }
            let heard = interviewerLinesSinceLastMove(snapshot)
            await noteBoard(snapshot)
            let events = pendingEvents
            pendingEvents = []
            let request = candidate.request(
                interviewerSaid: heard, events: events, currentCode: code, elapsed: snapshot.elapsed,
                remaining: snapshot.remaining)
            let asked = Date()
            guard let completion = await askCandidate(request) else { return }
            var move = CandidateMove(
                index: index, at: snapshot.elapsed, interviewerSaid: heard, events: events, say: "", codeChanged: false,
                ranTests: false, modelSeconds: Date().timeIntervalSince(asked))
            var reply: SimulatedCandidateReply
            do {
                reply = try candidate.record(completion)
                unreadableInARow = 0
            } catch {
                if let repaired = LenientJSON.candidateMove(from: completion.text) {
                    reply = repaired
                    move.repaired = true
                    unreadableInARow = 0
                } else {
                    // A small local model sometimes writes prose or broken JSON. Treat it as a
                    // silent beat rather than ending the interview; give up after five in a row.
                    unreadableInARow += 1
                    move.unreadable = String(completion.text.prefix(2000))
                    moves.append(move)
                    let excerpt = completion.text.replacingOccurrences(of: "\n", with: " ").prefix(160)
                    Terminal.warn("The candidate's reply wasn't a valid move (\(unreadableInARow) in a row): \(excerpt)")
                    if unreadableInARow >= 5 { return }
                    await quietly(seconds: config.silentMoveSeconds)
                    continue
                }
            }
            try await perform(reply, move: &move)
            moves.append(move)
        }
        Terminal.warn("Stopped after \(config.maxMoves) candidate moves.")
    }

    /// What the candidate is told of the shared board before their move: the page's own report of it, or the drawings taken
    /// since their last move when the session has no page.
    private func noteBoard(_ snapshot: EngineSnapshot) async {
        if let board, boardPage != nil {
            // The board as the page holds it now, every drawing taken so far through it: a person in the room sees it whole,
            // the drawer's figures and those that landed after the line included.
            await time.waitUntilQuiet()
            board.take(await engine.currentSnapshot())
            await waitForBoard(board)
            if let seen = boardSight.event(for: board.report) { pendingEvents.append(seen) }
        } else {
            let outcomes = board?.outcomes ?? [:]
            pendingEvents += Self.boardEvents(Array(snapshot.boardDrawings.dropFirst(drawingsTold)), runLine: { id in
                if case .performed(_, let run)? = outcomes[id] { return run }
                return nil
            })
        }
        drawingsTold = snapshot.boardDrawings.count
    }

    /// Performs a move. Before coding starts, the candidate talks first and then types ("let me
    /// write that out"); from coding on, they type and run first and then talk ("okay, I think
    /// that's it"), so the interviewer's answer sees the code and the test results.
    /// The candidate's model call, retried twice: a busy local server can time out a request
    /// that a second attempt gets through, and losing the whole run to one timeout is worse.
    private func askCandidate(_ request: ChatRequest) async -> ChatCompletion? {
        for attempt in 1...3 {
            do {
                return try await candidateModel.complete(request)
            } catch {
                if attempt == 3 || StopSignal.shared.isRequested {
                    Terminal.warn("The candidate's model failed: \(describe(error)). Stopping.")
                    return nil
                }
                Terminal.warn("The candidate's model failed (\(describe(error))); trying again.")
                try? await Task.sleep(for: .seconds(5 * attempt))
            }
        }
        return nil
    }

    private func perform(_ reply: SimulatedCandidateReply, move: inout CandidateMove) async throws {
        let (say, unsaid) = Self.spokenPart(reply.say.trimmingCharacters(in: .whitespacesAndNewlines), persona: config.persona)
        move.say = say
        if let unsaid {
            move.unsaid = unsaid
            pendingEvents.append("You stopped after your question to let the interviewer answer, so you didn't say: \"\(unsaid)\"")
        }
        let phase = await engine.currentSnapshot().phase
        let talkFirst = phase < .coding
        var reply = reply
        if dossier.isBuildRound, let edits = reply.files, !edits.isEmpty {
            reply.code = Self.applying(edits, to: code, dossier: dossier, language: config.language)
        } else if dossier.isBuildRound {
            reply.code = nil
        }
        let changesCode = reply.code.map { Self.normalized($0) != Self.normalized(code) } ?? false

        if talkFirst, !say.isEmpty {
            await sayAndListen(say, move: &move)
            if isOver { return }
        }
        if changesCode, let newCode = reply.code {
            move.codeChanged = true
            move.code = newCode
            await type(newCode)
            move.codeAt = await engine.currentSnapshot().elapsed
            if isOver { return }
        }
        // Pressing Run again on code that already ran is a beat of silence, not a run: a small
        // candidate model did it every two seconds for minutes, and each run starts a thinker
        // call (one simulation sent 30 in a row).
        let runs = reply.runTests && code != lastRunCode
        if runs {
            move.ranTests = true
            // The engine only knows code from `codeChanged`; Run on an untouched editor runs
            // the starter, as in the app (InterviewSession.runTests does the same).
            if !engineHasCode { await sendCode(code) }
            lastRunCode = code
            if let result = await engine.runTests() {
                move.testSummary = result.summary
                let stages = BuildSpec.tallyLine(result, in: dossier).map { " By stage: \($0)." } ?? ""
                pendingEvents.append("You pressed Run. \(result.summary)\(stages)")
                // The results strip shows a failing example's calls; a hidden test only says it failed.
                if dossier.isBuildRound, let failed = result.cases.first(where: { $0.ranAndFailed && $0.visible }), failed.args.count == 2 {
                    pendingEvents.append("The first failing example, \(failed.testID): calls \(failed.args[0].compactText) with inputs "
                        + "\(failed.args[1].compactText); expected \(failed.expected.compactText), got \(failed.actual?.compactText ?? failed.error ?? "nothing").")
                }
                await noteOpenedStage()
                if config.echo { Terminal.say(Terminal.dim("        [tests] \(result.summary)")) }
            }
        } else if reply.runTests {
            pendingEvents.append("You pressed Run again on the same code; the results are the ones you already saw.")
        }
        if !talkFirst, !say.isEmpty {
            await sayAndListen(say, move: &move)
        } else if say.isEmpty && !changesCode && !runs {
            await quietly(seconds: config.silentMoveSeconds)
        } else if say.isEmpty || talkFirst {
            // Typed or ran tests (or already spoke): a beat, unless the interviewer speaks up.
            await quietly(seconds: 2)
        }
    }

    /// A staged Build round opened its next stage after a run: the candidate's spec now shows it.
    private func noteOpenedStage() async {
        guard let round = dossier.buildRound, round.staged else { return }
        let now = await engine.currentSnapshot().buildStage
        guard now != buildStage else { return }
        buildStage = now
        let spec = BuildSpec.markdown(problem: dossier, format: round.format, stage: now, language: config.language)
            + SimulatedCandidate.examplesText(BuildSpec.examples(problem: dossier, format: round.format, stage: now))
        pendingEvents.append("A new stage opened, and your spec now reads:\n\(spec)")
    }

    /// The project text after a Build move's file edits: each file replaced in full, an empty one removed (never the entry).
    static func applying(_ edits: [SimulatedCandidateReply.FileEdit], to text: String, dossier: ProblemDossier, language: CodeLanguage) -> String {
        var project = BuildProjectText.project(from: text, language: language, signature: dossier.signature)
        for edit in edits {
            let path = edit.path.trimmingCharacters(in: .whitespaces).trimmingCharacters(in: CharacterSet(charactersIn: "/"))
            guard !path.isEmpty else { continue }
            if edit.text.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty, path != project.entry {
                project.files[path] = nil
            } else {
                project.files[path] = edit.text
            }
        }
        return BuildProjectText.text(project)
    }

    private func sayAndListen(_ say: String, move: inout CandidateMove) async {
        if config.echo { Terminal.say("\(Terminal.clock(await engine.currentSnapshot().elapsed))  Candidate: \(say)") }
        if let interrupted = await speak(say) {
            move.interruptedAfter = interrupted
            pendingEvents.append("The interviewer cut in after you had said: \"\(interrupted)\"")
        }
        await waitForInterviewer(patience: config.replyPatienceSeconds)
    }

    /// The part of a reply a person would say before stopping: up to the first question, if
    /// more follows it (people stop to hear the answer; a small model tends to ask and then
    /// answer itself), and at most 8 sentences (12 for the rambler). Returns the rest.
    static func spokenPart(_ text: String, persona: CandidatePersona) -> (say: String, unsaid: String?) {
        let sentences = SpeechTiming.sentences(text)
        guard sentences.count > 1 else { return (text, nil) }
        var keep = sentences.count
        if let question = sentences.firstIndex(where: { $0.hasSuffix("?") }), question < sentences.count - 1 {
            keep = question + 1
        }
        keep = min(keep, persona == .rambler ? 12 : 8)
        guard keep < sentences.count else { return (text, nil) }
        return (sentences[..<keep].joined(separator: " "), sentences[keep...].joined(separator: " "))
    }

    /// The interviewer's finished lines since the candidate last moved, in order.
    /// What the candidate sees go up on the shared board: an input put up, a test's input shown, a one-line note, a clear, and a
    /// run stepped, which shows what the run line says of it. Marks and the laser are left out; an interview
    /// has none but the laser. `runLine` gives the page's run line after a drawing, by its id, when the page has answered.
    static func boardEvents(_ drawings: [InterviewerDrawing], runLine: (Int) -> String? = { _ in nil }) -> [String] {
        var out: [String] = []
        for item in drawings {
            guard case .cues(let tag) = item.drawing else { continue }
            var stepped = false
            for cue in tag.cues {
                let rest = String(cue.text.drop { $0 != " " }.dropFirst())
                switch cue.verb {
                case "put": out.append("The interviewer put this input up on the shared whiteboard: \(rest)")
                case "see": out.append("The interviewer put the first example's \(rest) up on the shared whiteboard.")
                case "note": out.append("The interviewer wrote a note on the shared whiteboard: \(rest)")
                case "clear": out.append("The interviewer cleared what they had put on the shared whiteboard.")
                case "run", "step": stepped = true
                default: break
                }
            }
            if stepped {
                let shown = runLine(item.id).map { " The board now shows: \($0)" } ?? ""
                out.append("The interviewer is stepping a run on the shared whiteboard.\(shown)")
            }
        }
        return out
    }

    private func interviewerLinesSinceLastMove(_ snapshot: EngineSnapshot) -> String {
        let entries = snapshot.transcript
        guard transcriptCursor <= entries.count else { transcriptCursor = entries.count; return "" }
        var lines: [String] = []
        var cursor = transcriptCursor
        for (offset, entry) in entries[transcriptCursor...].enumerated() {
            // Stop at a line still being spoken; it will be heard next time.
            if entry.speaker == .interviewer && entry.end == nil { break }
            cursor = transcriptCursor + offset + 1
            if entry.speaker == .interviewer, !entry.text.isEmpty {
                lines.append(entry.interrupted ? entry.text + " —" : entry.text)
            }
        }
        transcriptCursor = cursor
        return lines.joined(separator: " ")
    }

    // MARK: - Acting

    /// Waits (real time, up to 30 s) until every drawing taken has been through the page and no call of the engine's own is out.
    private func waitForBoard(_ board: SimulatedBoard) async {
        let started = Date()
        while Date().timeIntervalSince(started) < 30, !StopSignal.shared.isRequested {
            let snapshot = await engine.currentSnapshot()
            if !board.take(snapshot) { return }
            try? await Task.sleep(for: .milliseconds(10))
        }
    }

    /// Says `text`. Returns what had been said when the interviewer cut in, or nil. `overTeacher`: the learner speaks into a line
    /// still playing, so the interviewer starting to talk is no reason to stop.
    private func speak(_ text: String, overTeacher: Bool = false) async -> String? {
        switch config.channel {
        case .typed:
            // The room reports the reply box being written in at most every 5 s (`draftActivity`), from the first keystroke.
            var left = config.timing.candidateDuration(text)
            while left > 0 {
                await engine.draftActivity()
                let step = min(5, left)
                await time.advance(by: step)
                left -= step
            }
            await engine.candidateTyped(text)
            return nil
        case .voice:
            return await speakIntoSimulatedEars(text, overTeacher: overTeacher)
        case .audio:
            let engine = engine!
            return await rig?.speak(text, stopIf: {
                if overTeacher { return false }
                return await engine.currentSnapshot().interviewer == .speaking
            })
        }
    }

    /// `overTeacher`: the words begin while the teacher's line is playing, so the recogniser gives partials as the words come, two at
    /// a time, as a streaming one does. That is what the engine decides a barge-in on: with one partial a sentence, the teacher
    /// would talk on for the whole of the learner's first sentence.
    private func speakIntoSimulatedEars(_ text: String, overTeacher: Bool = false) async -> String? {
        guard let ears else { return nil }
        let sentences = SpeechTiming.sentences(text)
        let commitsBefore = await ears.commits
        let start = time.now
        var said: [String] = []
        await ears.emit(.speechStarted(at: start))
        for (index, sentence) in sentences.enumerated() {
            let duration = config.timing.candidateDuration(sentence)
            let words = sentence.split(separator: " ")
            if overTeacher, index == 0, words.count > 2 {
                var spoken = 0
                let begun = time.now
                while spoken < words.count {
                    let next = min(words.count, spoken + 2)
                    await time.advance(to: begun + duration * Double(next) / Double(words.count), until: { await ears.commits != commitsBefore })
                    if await ears.commits != commitsBefore { return Self.heardSoFar(said, sentence, fraction: 0.5) }
                    if next < words.count {
                        await ears.emit(.partial(text: words[..<next].joined(separator: " "), at: time.now))
                    }
                    spoken = next
                }
            } else {
                await time.advance(to: time.now + duration, until: { await ears.commits != commitsBefore })
                if await ears.commits != commitsBefore {
                    return Self.heardSoFar(said, sentence, fraction: 0.5)
                }
            }
            said.append(sentence)
            let soFar = said.joined(separator: " ")
            let pauseAt = time.now
            await ears.emit(.partial(text: soFar, at: pauseAt))
            await ears.emit(.paused(at: pauseAt))
            let last = index == sentences.count - 1
            await ears.emit(.turnScore(probability: last ? Self.finalTurnScore(soFar) : 0.3, at: pauseAt))
            await ears.emit(.transcript(text: soFar, start: start, end: pauseAt))
            if last { return nil }
            await time.advance(to: pauseAt + config.timing.breathSeconds, until: { await ears.commits != commitsBefore })
            if await ears.commits != commitsBefore { return soFar }
            await ears.emit(.resumed(at: time.now))
        }
        return nil
    }

    /// What Smart Turn would roughly say at the end of the candidate's line: a question or a
    /// finished sentence is a confident end; trailing off ("so we take the…") is not.
    static func finalTurnScore(_ text: String) -> Double {
        let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
        if trimmed.hasSuffix("?") { return 0.95 }
        if trimmed.hasSuffix(".") || trimmed.hasSuffix("!") { return 0.9 }
        return 0.45
    }

    static func heardSoFar(_ said: [String], _ current: String, fraction: Double) -> String {
        let words = current.split(separator: " ")
        let partial = words.prefix(Int(Double(words.count) * fraction)).joined(separator: " ")
        return (said + (partial.isEmpty ? [] : [partial])).joined(separator: " ")
    }

    /// Types `newCode` over a believable time, telling the engine every ~10 s (typing counts
    /// as activity for its silence rules, and the thinker sees work in progress). If the
    /// interviewer starts talking, the rest is "typed" at once and the candidate listens.
    private func type(_ newCode: String) async {
        let old = code
        let (prefix, suffix) = Self.commonEnds(old, newCode)
        let middle = max(1, newCode.count - prefix - suffix)
        let seconds = min(300, max(3, Double(middle) / config.typingCharactersPerSecond))
        let steps = max(1, Int((seconds / 10).rounded(.up)))
        for step in 1...steps {
            let target = time.now + seconds / Double(steps)
            await time.advance(to: target, until: { [weak self] in await self?.interviewerIsTalking() ?? false })
            let fraction = Double(step) / Double(steps)
            let partial = String(newCode.prefix(prefix + Int(Double(middle) * fraction))) + String(newCode.suffix(suffix))
            code = step == steps ? newCode : partial
            await sendCode(code)
            if isOver { return }
            if await interviewerIsTalking() { break }
        }
        if code != newCode {
            code = newCode
            await sendCode(code)
        }
        if await interviewerIsTalking() { await waitForInterviewer(patience: 0) }
    }

    /// Stays quiet for `seconds`, or until the interviewer says something (then listens to it).
    private func quietly(seconds: TimeInterval) async {
        let linesBefore = sink.counters.linesFinished
        await time.advance(to: time.now + seconds, until: { [weak self] in
            guard let self else { return true }
            if self.isOver || self.sink.counters.linesFinished > linesBefore { return true }
            return await self.interviewerIsTalking()
        })
        if await interviewerIsTalking() { await waitForInterviewer(patience: 0) }
    }

    private func sendCode(_ text: String) async {
        engineHasCode = true
        await engine.codeChanged(text)
    }

    private func interviewerIsTalking() async -> Bool {
        let state = await engine.currentSnapshot().interviewer
        return state == .speaking || state == .thinking
    }

    /// Waits for the interviewer to answer: until a line has finished (plus a reaction gap),
    /// or `patience` seconds pass with nothing started (a `[WAIT]`, or no reply needed).
    private func waitForInterviewer(patience: TimeInterval) async {
        let linesBefore = sink.counters.linesFinished
        let start = time.now
        while !isOver {
            let talking = await interviewerIsTalking()
            if !talking && sink.counters.linesFinished > linesBefore {
                if config.channel == .typed, let line = lastInterviewerLine() {
                    // Typed mode shows a line at once; give the candidate time to read it.
                    await time.advance(by: config.timing.interviewerDuration(line))
                }
                await time.advance(by: config.reactionSeconds)
                if !(await interviewerIsTalking()) { return }
                continue
            }
            if !talking && time.now - start >= patience { return }
            await time.advance(by: 0.25)
            if !time.isVirtual && time.now - start > 600 { return }
        }
    }

    private func lastInterviewerLine() -> String? {
        for event in sink.events.reversed() {
            if case .transcript(let entry) = event.kind, entry.speaker == .interviewer, entry.end != nil { return entry.text }
        }
        return nil
    }

    // MARK: - The listener (a walkthrough)

    /// A line of the teacher's as the learner meets it.
    private struct TeacherLine {
        var id: UUID
        var text: String
        /// Still playing when the learner is asked, so they may speak over it.
        var live: Bool
        /// Interview seconds when it began.
        var began: TimeInterval
    }

    /// A walkthrough: the teacher runs the lesson, a stretch at a time, and carries on by itself, so the learner is asked as each
    /// line of the teacher's begins, with the whole line in front of them, and may start speaking some seconds into it. That goes
    /// through the path real speech takes (`speak`). Saying nothing is the usual move. A typed run has no line to speak over: the
    /// learner reads it, and presses Go on when the lesson waits for it.
    private func listenerLoop() async throws {
        var seen = Set<UUID>()
        var silent = 0
        var patience = 120.0
        var unreadable = 0
        for index in 0..<config.maxMoves {
            if isOver { return }
            let line = await nextTeacherLine(excluding: seen, quietFor: patience)
            if isOver { return }
            let snapshot = await engine.currentSnapshot()
            if snapshot.elapsed > config.minutes * 60 {
                Terminal.warn("The lesson ran past the \(Int(config.minutes)) minutes it is capped at; stopping it.")
                return
            }
            if let line {
                seen.insert(line.id)
                silent = 0
            } else {
                silent += 1
                // The recap was heard and the teacher says nothing more: the learner has nothing left to say.
                if silent >= 3, let lesson = snapshot.lesson, lesson.current == lesson.titles.count - 1 { return }
                if silent >= 8 {
                    Terminal.warn("The teacher said nothing for \(silent) moves in a row; stopping.")
                    return
                }
            }
            resolveSpokenOver(snapshot)
            await noteBoard(snapshot)
            let events = pendingEvents
            pendingEvents = []
            let seconds = line.map { config.timing.interviewerDuration($0.text) }
            let request = candidate.request(
                interviewerSaid: line?.text, events: events, currentCode: "", elapsed: snapshot.elapsed, remaining: 0, lineSeconds: seconds)
            let asked = Date()
            guard let completion = await askCandidate(request) else { return }
            var move = CandidateMove(
                index: index, at: snapshot.elapsed, interviewerSaid: line?.text ?? "", events: events, say: "", codeChanged: false,
                ranTests: false, modelSeconds: Date().timeIntervalSince(asked))
            guard let reply = decodeMove(completion, move: &move) else {
                moves.append(move)
                unreadable += 1
                if unreadable >= 5 { return }
                patience = config.silentMoveSeconds
                continue
            }
            unreadable = 0
            await performListening(reply, line: line, move: &move)
            moves.append(move)
            patience = move.say.isEmpty ? config.silentMoveSeconds : config.replyPatienceSeconds
        }
        Terminal.warn("Stopped after \(config.maxMoves) learner moves.")
    }

    /// The next line of the teacher's that the learner hasn't met, as it begins to play, or nil when the teacher stays quiet for
    /// `quietFor` seconds. Time runs while it waits; it only counts while the teacher is neither speaking nor working on a reply.
    private func nextTeacherLine(excluding seen: Set<UUID>, quietFor limit: TimeInterval) async -> TeacherLine? {
        var quiet = 0.0
        while !isOver {
            if !time.isVirtual {
                // In real time a line's text grows while the talker streams; a learner hears it as it comes, but is asked on all of it.
                var waited = 0.0
                while activity.inFlight([.talker]) > 0, waited < 20, !isOver {
                    try? await Task.sleep(for: .milliseconds(50))
                    waited += 0.05
                }
            }
            let snapshot = await engine.currentSnapshot()
            if let entry = snapshot.transcript.first(where: { $0.speaker == .interviewer && !seen.contains($0.id) && !$0.text.isEmpty }) {
                return TeacherLine(id: entry.id, text: entry.text, live: entry.end == nil, began: entry.start)
            }
            let busy = snapshot.interviewer == .speaking || snapshot.interviewer == .thinking
            if busy {
                quiet = 0
            } else if quiet >= limit {
                return nil
            }
            await time.advance(by: 0.25)
            if !busy { quiet += 0.25 }
        }
        return nil
    }

    /// A line is over (played out, or cut), or `seconds` have passed.
    private func lineOver(_ line: TeacherLine) async -> Bool {
        let snapshot = await engine.currentSnapshot()
        guard let entry = snapshot.transcript.first(where: { $0.id == line.id }) else { return true }
        return entry.end != nil
    }

    /// Lets a line play out (the learner is listening), then a person's pause before they speak.
    private func letLinePlay(_ line: TeacherLine?) async {
        guard let line else { return }
        if config.channel == .typed {
            // A typed line is on the screen at once: the learner reads it.
            await time.advance(by: config.timing.interviewerDuration(line.text))
            return
        }
        var waited = 0.0
        var over = await lineOver(line)
        while !isOver, waited < 300, !over {
            await time.advance(by: 0.25)
            waited += 0.25
            over = await lineOver(line)
        }
        if !isOver { await time.advance(by: config.reactionSeconds) }
    }

    private func performListening(_ reply: SimulatedCandidateReply, line: TeacherLine?, move: inout CandidateMove) async {
        let (say, unsaid) = Self.spokenPart(reply.say.trimmingCharacters(in: .whitespacesAndNewlines), persona: config.persona)
        move.say = say
        if let unsaid {
            move.unsaid = unsaid
            pendingEvents.append("You stopped after your question to let the tutor answer, so you didn't say: \"\(unsaid)\"")
        }
        guard !say.isEmpty else {
            // Staying silent: the line plays out. A typed lesson that waits for Go on goes on when they have read it.
            await letLinePlay(line)
            if config.channel == .typed, await engine.currentSnapshot().lesson?.waitingForGoOn == true {
                move.pressedGoOn = true
                await engine.goOn()
            }
            return
        }
        // Over the line when they chose to and the line is still long enough to be spoken over; else once it has ended.
        let length = line.map { config.timing.interviewerDuration($0.text) } ?? 0
        if let line, line.live, config.channel != .typed, let after = reply.interruptAfterSeconds, length >= 1.2 {
            let into = min(max(after, 0.2), length - 0.6)
            await time.advance(to: time.now + into, until: { [weak self] in await self?.lineOver(line) ?? true })
            if await lineOver(line) {
                move.spokeAfterLine = true
            } else {
                move.spokeOverAfter = max(0, time.now - line.began)
                spokenOver = (line.id, move.spokeOverAfter ?? 0)
            }
        } else {
            await letLinePlay(line)
            if line != nil, reply.interruptAfterSeconds != nil { move.spokeAfterLine = true }
        }
        if config.echo {
            let marker = move.spokeOverAfter.map { String(format: " [over the teacher, %.0f s into its line]", $0) } ?? ""
            let at = await engine.currentSnapshot().elapsed
            Terminal.say("\(Terminal.clock(at))  Learner:\(marker) \(say)")
        }
        if let cut = await speak(say, overTeacher: move.spokeOverAfter != nil) {
            move.interruptedAfter = cut
            pendingEvents.append("The tutor cut in after you had said: \"\(cut)\"")
        }
    }

    /// What became of a line the learner spoke over, told to them at their next turn: the teacher stopped after these words, or
    /// went on. The move's own record is filled in too.
    private func resolveSpokenOver(_ snapshot: EngineSnapshot) {
        guard let over = spokenOver else { return }
        spokenOver = nil
        guard let entry = snapshot.transcript.first(where: { $0.id == over.id }) else {
            pendingEvents.append("You spoke over the tutor's line about \(Int(over.after.rounded())) seconds in, and it stopped before you heard any of it.")
            return
        }
        if entry.interrupted {
            if !moves.isEmpty { moves[moves.count - 1].teacherStoppedAfter = entry.text }
            pendingEvents.append("You spoke over the tutor's line about \(Int(over.after.rounded())) seconds in. It stopped, and you had heard: \"\(entry.text)\"")
        } else {
            pendingEvents.append("You spoke over the tutor's line about \(Int(over.after.rounded())) seconds in, but it kept talking and finished the line.")
        }
    }

    /// The learner's move from the model's reply, read leniently as a small model's replies need; nil, and the reason on the move,
    /// when it can't be read.
    private func decodeMove(_ completion: ChatCompletion, move: inout CandidateMove) -> SimulatedCandidateReply? {
        do {
            let reply = try candidate.record(completion)
            unreadableInARow = 0
            return reply
        } catch {
            if let repaired = LenientJSON.candidateMove(from: completion.text) {
                move.repaired = true
                unreadableInARow = 0
                return repaired
            }
            unreadableInARow += 1
            move.unreadable = String(completion.text.prefix(2000))
            let excerpt = completion.text.replacingOccurrences(of: "\n", with: " ").prefix(160)
            Terminal.warn("The candidate's reply wasn't a valid move (\(unreadableInARow) in a row): \(excerpt)")
            return nil
        }
    }

    // MARK: - Helpers

    static func normalized(_ code: String) -> String {
        code.trimmingCharacters(in: .whitespacesAndNewlines)
    }

    /// Lengths of the common prefix and suffix of two strings (not overlapping).
    static func commonEnds(_ a: String, _ b: String) -> (prefix: Int, suffix: Int) {
        let x = Array(a), y = Array(b)
        var prefix = 0
        while prefix < x.count, prefix < y.count, x[prefix] == y[prefix] { prefix += 1 }
        var suffix = 0
        while suffix < x.count - prefix, suffix < y.count - prefix, x[x.count - 1 - suffix] == y[y.count - 1 - suffix] {
            suffix += 1
        }
        return (prefix, suffix)
    }
}

enum SimulationError: Error, LocalizedError {
    case audioUnavailable
    case boardPage(String)
    var errorDescription: String? {
        switch self {
        case .audioUnavailable: "The audio rig couldn't be built."
        case .boardPage(let why): "The board page: \(why)."
        }
    }
}

/// Prints the interview as it happens: interviewer lines when they finish, phase changes,
/// cut-ins, nudges and notices. Candidate lines are printed by the driver when said.
final class LivePrinter: Sendable {
    let enabled: Bool
    let interviewerName: String

    init(enabled: Bool, interviewerName: String) {
        self.enabled = enabled
        self.interviewerName = interviewerName
    }

    func print(_ event: SessionEvent) {
        guard enabled else { return }
        let at = Terminal.clock(event.t)
        switch event.kind {
        case .transcript(let entry) where entry.speaker == .interviewer && entry.end != nil:
            Terminal.say("\(at)  \(Terminal.bold(interviewerName)): \(entry.text)\(entry.interrupted ? " —" : "")")
        case .phaseChanged(let from, let to, let reason):
            Terminal.say(Terminal.dim("\(at)  [phase] \(from.displayName) → \(to.displayName) (\(reason))"))
        case .cutIn(let reason, _):
            Terminal.say(Terminal.dim("\(at)  [cut-in] \(reason.rawValue)"))
        case .nudge(let situation):
            Terminal.say(Terminal.dim("\(at)  [nudge] \(situation)"))
        case .talkerReply(let record) where record.tags.contains(.wait):
            Terminal.say(Terminal.dim("\(at)  [\(interviewerName) waits]"))
        case .notice(let notice):
            Terminal.say(Terminal.dim("\(at)  [notice] \(notice.message)"))
        case .notebook(let notebook):
            Terminal.say(Terminal.dim("\(at)  [thinker] \(notebook.summary)"))
        case .lessonStep(let number, let title):
            Terminal.say(Terminal.dim("\(at)  [step \(number)] \(title)"))
        case .lessonNote(_, let by, let text):
            Terminal.say(Terminal.dim("\(at)  [note, \(by)] \(text ?? "")"))
        case .bargeIn(let outcome, let heard):
            Terminal.say(Terminal.dim("\(at)  [barge-in] \(outcome); heard: \(heard)"))
        case .backchannel:
            Terminal.say(Terminal.dim("\(at)  [backchannel]"))
        case .ended(let reason):
            Terminal.say(Terminal.dim("\(at)  [ended] \(reason.rawValue)"))
        default:
            break
        }
    }
}
