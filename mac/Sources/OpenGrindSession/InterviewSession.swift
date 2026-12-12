import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindLLM
import OpenGrindRunner
import Synchronization

/// One interview, from the setup screen to the saved report: the object the app and the
/// `opengrind` CLI drive.
///
/// ```swift
/// let session = InterviewSession(setup: setup, settings: settings, services: .live(speech: speech))
/// Task { for await state in session.stateUpdates() { model.state = state } }        // status, checklist
/// await session.prepare()                       // keys, connection, cache, models, voice, phrases, runner, mic
/// try await session.start()                     // the interviewer opens
/// Task { for await snapshot in session.snapshotUpdates() { model.snapshot = snapshot } }
/// await session.codeChanged(editorText)         // debounced by the editor
/// let run = await session.runTests(code: editorText)
/// await session.send("Can k be zero?")          // typed modes
/// await session.setMicrophoneMuted(true)
/// let result = try await session.end()          // saves, writes the report, returns it
/// ```
///
/// Lifecycle (`SessionStatus`): created → preparing → ready (or blocked, fixable and
/// re-preparable) → running → finishing → finished. The engine may end the interview by
/// itself (the interviewer closes, or time runs out); the session then saves and writes the
/// report on its own, and `end()` returns the same result.
///
/// Preparation never downloads anything and never fails silently: a missing key, missing
/// speech models or a refused microphone become a `SessionBlocker` the setup screen can show
/// (with `textModeWouldHelp` when a text interview would work instead); problems the interview
/// can live with (no connection warm-up, a fallback voice, no toolchain for the language)
/// become warnings in `PreparationProgress`.
public actor InterviewSession {
    public nonisolated let id: UUID
    public nonisolated let setup: InterviewSetup
    public nonisolated let settings: OpenGrindSettings
    /// What the engine runs with: the setup, with the title hidden in a random interview.
    public nonisolated let engineConfig: InterviewConfig
    /// `settings.engineSettings()`, computed once.
    public nonisolated let engineSettings: EngineSettings
    private let services: SessionServices

    /// The latest state; also delivered by `stateUpdates()`.
    public private(set) var state: SessionState
    /// The engine's latest snapshot; nil before `start()`.
    public private(set) var latestSnapshot: EngineSnapshot?
    /// When each phase began, on this Mac's clock, so a lesson's board picture is filed under the phase it was drawn in.
    private var phaseStarts: [(at: ContinuousClock.Instant, phase: Phase)] = []

    private nonisolated let stateBroadcast = Broadcast<SessionState>()
    private nonisolated let snapshotBroadcast = Broadcast<EngineSnapshot>()

    private var models: ChatModels?
    private var voiceChoice: VoiceChoice?
    /// The turn recogniser preparation settled on (voice mode).
    private var recognizerChoice: RecognizerChoice?
    private var io: SpeechIO?
    /// Keeps the speech models loaded from preparation until the audio is let go (`SpeechStack.hold()`).
    private var speechHold: SpeechHold?
    private var engine: InterviewEngine?
    private var recorder: SessionRecorder?
    private var directory: SessionDirectory?
    private var warmUpRoundTrip: TimeInterval?
    /// Model calls the engine doesn't see (cache priming, the report), for the cost summary.
    private var extraCalls: [(usage: Usage, model: String, purpose: ChatRequest.Purpose)] = []
    /// The first cache priming, made while preparing, before the log is open: written to `events.jsonl` when the interview starts.
    private var primingCall: (usage: Usage, model: String, seconds: TimeInterval)?
    private var prepareTask: Task<Void, Never>?
    private var finishTask: Task<SessionResult, Never>?
    private var snapshotTask: Task<Void, Never>?
    /// Re-primes the talker's prompt cache after long silences, while the interview runs.
    private var cacheKeeperTask: Task<Void, Never>?
    /// Follows the gate's `speechWhileMuted`, for "You're muted".
    private var mutedSpeechTask: Task<Void, Never>?
    /// Takes "You're muted" down a while after the last speech heard while muted.
    private var mutedHintTimer: Task<Void, Never>?
    private var reportInput: ReportInput?
    private var engineHasCode = false
    /// The report (or summary) call while `finish` waits on it, so a quit can cancel it.
    private var reportTask: Task<Result<WriteUp, Error>, Never>?
    /// `end(generateReport: false)` arrived while finishing: the report is abandoned.
    private var reportSkippedAtQuit = false
    /// The final quiet check while `finish` waits on it, so a quit can cancel it.
    private var finalCheckTask: Task<[QuietCheck]?, Never>?
    /// The app is quitting: the final quiet check is skipped, as is anything else that can wait.
    private var quitting = false
    /// Whether the report is written when the interview ends and nobody said otherwise (the
    /// engine ending it, or `end()` without an argument); see `setReportAtEnd(_:)`.
    private var reportAtEnd = true
    /// The models in use: the settings' at first, then whatever the room switched to after a
    /// failure (`switchModel`). The report uses this one, so a switched report model sticks.
    public private(set) var currentModels: ModelSettings
    /// The talker's cache keeper's client is the one it was started with; a switch stops it.
    private var talkerCacheWatcher: TalkerCacheKeeper?
    /// The interviewer's voice level as it leaves the speaker, for the orb (read, never
    /// observed: it changes 60 times a second). Silent in text mode and with supplied ports.
    public nonisolated let voiceLevel = VoiceLevelMeter()
    /// Reads the editor's text when the interview ends; see `setCodeSource(timeout:_:)`.
    private nonisolated let codeSource = Mutex<(read: CodeSource, timeout: Duration)?>(nil)
    private nonisolated let boardPage = Mutex<BoardPageCall?>(nil)
    private nonisolated let joinBoard = Mutex<BoardSnapshot?>(nil)
    private nonisolated let hintObserver = Mutex<(@Sendable (Int) -> Void)?>(nil)

    /// Reads the editor's current text; nil when it can't (the page isn't loaded).
    public typealias CodeSource = @Sendable () async -> String?

    public init(setup: InterviewSetup, settings: OpenGrindSettings, services: SessionServices) {
        id = UUID()
        self.setup = setup
        // Learn's teacher speaks in the talker's place (`ModelRole.voice(for:)`): from here on
        // the session's "talker" is the teacher's model, for the engine, the cache, the model
        // check and a switch after a failure alike. The record keeps it that way, as it ran.
        var settings = settings
        if setup.speaksWithTeacher { settings.models.talker = settings.models.teacher }
        self.settings = settings
        self.services = services
        var config = setup.engineConfig
        config.speechDictionary = SpeechVocabulary.cleanDictionary(settings.recognition.dictionary)
        // A recorder means a Python 3 was found: the rights give a lesson try and its sheet runs.
        if services.runRecorder != nil { config.recordsRuns = true }
        engineConfig = config
        var engineSettings = settings.engineSettings(base: services.baseEngineSettings)
        // Push-to-talk is for the microphone; typed turns don't hold a key.
        engineSettings.pushToTalk = settings.hearing.holdToTalk && setup.mode.hearsSpeech
        // Learn's drawing policy, `teaching`, follows from its purpose (`InterviewConfig.drawingPolicy`).
        if setup.isLearn { engineSettings.adaptForLearning(sql: setup.problem.sql != nil) }
        // A lesson's beats follow the room's speed control, from the speed last chosen.
        if setup.purpose == .learn { engineSettings.silence.lessonSpeed = LessonSpeed.nearest(settings.lessonSpeed) }
        self.engineSettings = engineSettings
        currentModels = settings.models
        state = SessionState(
            status: .created, preparation: PreparationProgress(mode: setup.mode),
            problem: ProblemPresentation(setup: setup, revealIdentity: false), isMicrophoneMuted: false, voice: nil,
            voiceFallbackReason: nil, directory: nil, saveProblems: [])
        stateBroadcast.yield(state)
    }

    deinit {
        // A session dropped without `end()` mustn't leave the keeper priming a cache nobody reads.
        cacheKeeperTask?.cancel()
    }

    /// A session from the setup screen's choices.
    public init(
        problem: ProblemDossier, language: CodeLanguage, durationMinutes: Double, strictness: Strictness, mode: IOMode,
        settings: OpenGrindSettings, isRandom: Bool = false, services: SessionServices
    ) {
        self.init(
            setup: InterviewSetup(
                problem: problem, language: language, durationMinutes: durationMinutes, strictness: strictness, mode: mode,
                isRandom: isRandom, interviewerName: settings.interview.interviewerName,
                candidateName: settings.interview.candidateName),
            settings: settings, services: services)
    }

    // MARK: - Observing

    /// The session's state now and after every change. Any number of subscribers; each gets
    /// the latest state first and then only the newest unread one.
    public nonisolated func stateUpdates() -> AsyncStream<SessionState> {
        stateBroadcast.subscribe()
    }

    /// The engine's snapshots (transcript, clock, phase, who is speaking, latency, notebook,
    /// usage), from `start()` until the interview ends, when the stream finishes. Any number of
    /// subscribers; slow ones skip intermediate snapshots.
    public nonisolated func snapshotUpdates() -> AsyncStream<EngineSnapshot> {
        snapshotBroadcast.subscribe()
    }

    /// The problem as the room may show it.
    public var problem: ProblemPresentation { state.problem }

    /// Spend so far: the engine's talker and thinker calls plus cache priming and the report.
    public func costSummary() -> CostSummary {
        CostSummary(ledger: ledger(engineUsage: latestSnapshot?.usage ?? UsageLedger()))
    }

    /// Reply latency so far.
    public func latencySummary() -> LatencySummary {
        LatencySummary(turns: recorder?.latencies ?? [], connectionRoundTrip: warmUpRoundTrip)
    }

    // MARK: - Preparing

    /// Gets everything ready so the first line is fast: chat models (and the key), the API
    /// connection, the talker's prompt cache, speech models, the voice and its phrase cache,
    /// the code runner and the microphone permission. Progress is in `state.preparation`.
    ///
    /// Ends in `.ready` or `.blocked`. Call again after the user fixes a blocker; concurrent
    /// calls share one run. Safe to skip: `start()` prepares if needed.
    public func prepare() async {
        switch state.status {
        case .created, .blocked:
            break
        case .preparing:
            await prepareTask?.value
            return
        case .ready, .running, .finishing, .finished, .cancelled:
            return
        }
        state.preparation = PreparationProgress(mode: setup.mode)
        setStatus(.preparing)
        let task = Task { await self.runPreparation() }
        prepareTask = task
        await task.value
    }

    private func runPreparation() async {
        step(.chatModels, .running(fraction: nil))
        let models: ChatModels
        switch buildModels() {
        case .failure(let blocker):
            block(.chatModels, blocker)
            return
        case .success(let built):
            models = built
        }
        do {
            // The engine and the report load these templates later; a missing bundle resource
            // is better found now than at the end of a 45-minute interview.
            _ = try TalkerPrompt(config: engineConfig)
            _ = try ThinkerSession(config: engineConfig)
            if setup.isLearn { _ = try LearnSummaryGenerator(settings.reportGenerator()) } else { _ = try settings.reportGenerator() }
        } catch {
            block(.chatModels, .setupFailed("The interviewer's prompts couldn't be loaded: \(ErrorText.describe(error))"))
            return
        }
        self.models = models
        step(.chatModels, .done(Self.describe(models)))

        let mode = setup.mode
        let blockers = await withTaskGroup(of: SessionBlocker?.self) { group in
            group.addTask { await self.prepareModelCheck() }
            group.addTask { await self.prepareConnection(models) }
            if mode != .text { group.addTask { await self.prepareSpeech() } }
            group.addTask { await self.prepareRunner() }
            if mode.hearsSpeech { group.addTask { await self.prepareMicrophone() } }
            var found: [SessionBlocker] = []
            for await blocker in group {
                if let blocker { found.append(blocker) }
            }
            return found
        }
        // Problems text mode can't fix come first: they need the user's attention either way.
        if let blocker = blockers.sorted(by: { !$0.textModeWouldHelp && $1.textModeWouldHelp }).first {
            setStatus(.blocked(blocker))
        } else {
            setStatus(.ready)
        }
    }

    private func buildModels() -> Result<ChatModels, SessionBlocker> {
        switch services.models {
        case .provided(let models):
            return .success(models)
        case .factory(let keys, let transport):
            do {
                return .success(try ChatModelFactory(settings: settings, keys: keys, transport: transport, plan: services.plan).makeModels())
            } catch let error as ChatModelFactoryError {
                switch error {
                case .missingAPIKey(let account): return .failure(.missingAPIKey(account))
                default: return .failure(.modelConfiguration(error.localizedDescription))
                }
            } catch {
                return .failure(.modelConfiguration(ErrorText.describe(error)))
            }
        }
    }

    private static func describe(_ models: ChatModels) -> String {
        "\(models.talker.providerName) talker, \(models.thinker.providerName) thinker"
    }

    /// Whether each chosen model is in its provider's list for the key (talker, thinker and
    /// report: the roles an interview uses). Runs beside the connection warm-up with a short
    /// timeout, so it adds nothing to the start; only a list that came back without the model,
    /// or a refused key, blocks. No answer is noted quietly and never blocks.
    private func prepareModelCheck() async -> SessionBlocker? {
        guard let check = services.effectiveModelCheck else {
            step(.modelCheck, .skipped("The models are supplied with the session."))
            return nil
        }
        step(.modelCheck, .running(fraction: nil))
        let roles: [ModelRole] = [.talker, .thinker, .report]
        let results = await check(settings, roles)
        let problems = roles.compactMap { role -> ModelProblem? in
            guard let result = results[role], result.blocksStart else { return nil }
            return ModelProblem(role: role, choice: settings.models[role], result: result)
        }
        if !problems.isEmpty {
            let blocker = SessionBlocker.modelsUnavailable(problems)
            step(.modelCheck, .failed(blocker.message))
            return blocker
        }
        // The plan's server has no list to ask: it chooses the models and refuses any other.
        if roles.allSatisfy({ settings.models[$0].plan != nil }) {
            step(.modelCheck, .done("The plan chooses the models"))
            return nil
        }
        let unconfirmed = roles.filter { if case .unknown = results[$0] { true } else { false } }
        step(.modelCheck, .done(unconfirmed.isEmpty ? "In the providers' lists" : "Not confirmed for \(unconfirmed.map(\.displayName).joined(separator: ", ").lowercased())"))
        return nil
    }

    /// The speech and microphone steps' note when `SessionServices.speechPorts` is set.
    private static let portsSupplied = "The ears and mouth are supplied with the session."

    /// Connection warm-up, then cache priming. Only the key being refused blocks.
    private func prepareConnection(_ models: ChatModels) async -> SessionBlocker? {
        let provider = settings.models.talker.provider
        // Two gates, not one: a connection can be warmed only where there is somewhere to warm it, and a Claude talker's prompt cache
        // is primed whether or not it is (the plan's server has no model-list route, yet its Claude route has a cache).
        if models.talkerWarmsUp {
            step(.connection, .running(fraction: nil))
            let roundTrip = await models.warmUp()
            warmUpRoundTrip = roundTrip
            if let roundTrip {
                step(.connection, .done(String(format: "%.0f ms round trip", roundTrip * 1000)))
            } else {
                step(.connection, .warning("Couldn't reach the \(provider.displayName) API. The first reply may be slow or fail."))
            }
        } else {
            step(.connection, .skipped("The talker has no connection to warm up."))
        }

        guard models.talkerIsClaude else {
            if models.talkerWarmsUp {
                // Gemini and OpenAI cache a repeated prefix by themselves from the first real call.
                step(.promptCache, .skipped("\(provider.displayName) caches the prompt by itself."))
            } else {
                step(.promptCache, .skipped("The talker has no prompt cache to prime."))
            }
            return nil
        }
        step(.promptCache, .running(fraction: nil))
        do {
            let started = services.clock.now
            if let usage = try await models.primeTalkerCache(config: engineConfig, settings: engineSettings) {
                // Counted in the cost summary and logged once the log is open, like every other model call.
                extraCalls.append((usage, engineSettings.talkerModel, .warmup))
                primingCall = (usage, engineSettings.talkerModel, services.clock.now - started)
                let detail = usage.cacheWriteTokens > 0
                    ? "\(usage.cacheWriteTokens) tokens written"
                    : "already warm (\(usage.cacheReadTokens) tokens)"
                step(.promptCache, .done(detail))
            } else {
                step(.promptCache, .skipped("Nothing to prime."))
            }
        } catch let error as ChatModelError where settings.models.talker.plan != nil {
            // On the plan a refusal is the plan's: its own words and fix, never "the key". One that can pass is only a warning.
            if let blocker = Self.planBlocker(error) {
                step(.promptCache, .failed(blocker.message))
                return blocker
            }
            step(.promptCache, .warning("The prompt cache couldn't be primed (\(ErrorText.describe(error))); the first reply will be slower."))
        } catch ChatModelError.http(let status, _, let message) where status == 401 || status == 403 {
            let blocker = SessionBlocker.apiKeyRejected("HTTP \(status): \(message)")
            step(.promptCache, .failed(blocker.message))
            return blocker
        } catch ChatModelError.missingAPIKey {
            let blocker = SessionBlocker.missingAPIKey(.anthropic)
            step(.promptCache, .failed(blocker.message))
            return blocker
        } catch {
            step(.promptCache, .warning("The prompt cache couldn't be primed (\(ErrorText.describe(error))); the first reply will be slower."))
        }
        return nil
    }

    /// What a refusal of the plan's while preparing means for the start: a blocker when the session can't run on the plan as it
    /// stands (signed out, nothing left, this account, an old app), nil when the first reply may still work (busy, a moment's limit).
    static func planBlocker(_ error: ChatModelError) -> SessionBlocker? {
        let failure: PlanFailure
        switch error {
        case .http(let status, let type, let message): failure = PlanFailure.read(status: status, code: type, message: message)
        case .missingAPIKey: failure = .unauthorized
        default: return nil
        }
        switch failure {
        case .unauthorized, .forbidden, .noPlan, .usedUp, .dailyLimit, .updateRequired: return .plan(failure)
        case .wrongModel, .conflict, .rateLimited, .unavailable, .other, .offline: return nil
        }
    }

    /// Speech models (voice mode), the voice, and the phrase cache.
    private func prepareSpeech() async -> SessionBlocker? {
        let mode = setup.mode
        if services.speechPorts != nil {
            for kind in [PreparationProgress.StepKind.speechModels, .voice, .phrases] {
                step(kind, .skipped(Self.portsSupplied))
            }
            return nil
        }
        guard let speech = services.speech else {
            for kind in [PreparationProgress.StepKind.speechModels, .voice, .phrases] {
                step(kind, .failed(SessionBlocker.speechUnavailable.message))
            }
            return .speechUnavailable
        }
        // A second preparation (after a blocker) takes a new hold; the old one goes.
        let previousHold = speechHold
        speechHold = speech.hold()
        previousHold?.release()
        if mode.hearsSpeech {
            // The recogniser in Settings, or a downloaded stand-in with a notice; never a download.
            let recognition = await speech.recognizer(for: settings.recognition)
            recognizerChoice = recognition
            let recognizer = recognition.recognizer ?? recognition.requested
            var missing = speech.missingRequiredModels(for: mode, recognizer: recognizer)
            if let model = recognition.missingModel, !missing.contains(model) { missing.append(model) }
            if !missing.isEmpty {
                let blocker = SessionBlocker.speechModelsMissing(missing)
                step(.speechModels, .failed(blocker.message))
                step(.voice, .skipped("Waiting for speech models."))
                step(.phrases, .skipped("Waiting for speech models."))
                return blocker
            }
            step(.speechModels, .running(fraction: 0))
            let failures = await speech.loadModels(for: mode, voice: settings.voice, recognizer: recognizer) { done, total in
                await self.step(.speechModels, .running(fraction: Double(done) / Double(max(total, 1))))
            }
            let required = Set(speech.requiredModels(for: mode, recognizer: recognizer))
            var requiredFailures = failures.filter { required.contains($0.key) }
                .sorted { $0.key.rawValue < $1.key.rawValue }.map { "\($0.key.displayName): \($0.value)" }
            if recognizer == .apple {
                do {
                    try await speech.warmAppleSpeech()
                } catch {
                    requiredFailures.append("\(recognizer.displayName): \(ErrorText.describe(error))")
                }
            }
            if !requiredFailures.isEmpty {
                let blocker = SessionBlocker.speechModelsFailed(requiredFailures)
                step(.speechModels, .failed(blocker.message))
                step(.voice, .skipped("Waiting for speech models."))
                step(.phrases, .skipped("Waiting for speech models."))
                return blocker
            }
            // TTS models are the voice step's business (it falls back to the system voice).
            let ttsModels: Set<ModelManager.Model> = [.pocketTTS, .kokoro]
            let degraded = failures.keys.filter { !ttsModels.contains($0) }.map(\.displayName).sorted()
            var warnings: [String] = []
            if let reason = recognition.fallbackReason { warnings.append(reason) }
            if !degraded.isEmpty {
                warnings.append("Running without \(degraded.joined(separator: ", ")); turn-taking will be less precise.")
            }
            step(.speechModels, warnings.isEmpty ? .done(recognizer.displayName) : .warning(warnings.joined(separator: " ")))
        }

        // Talk and read has no voice to load and no lines to render: it reads its replies.
        guard mode.speaksAloud else { return nil }
        step(.voice, .running(fraction: nil))
        let choice = await speech.voice(for: settings.voice)
        voiceChoice = choice
        let voiceName = "\(choice.engine.engineID)/\(choice.engine.voiceID)"
        state.voice = voiceName
        state.voiceFallbackReason = choice.fallbackReason
        step(.voice, choice.fallbackReason.map { .warning($0) } ?? .done(voiceName))

        step(.phrases, .running(fraction: 0))
        let phrases = InterviewPhrases.phrases(for: engineConfig, settings: engineSettings)
        let rendered = await speech.prerender(phrases, with: choice.engine) { done, total in
            await self.step(.phrases, .running(fraction: Double(done) / Double(max(total, 1))))
        }
        step(.phrases, .done("\(phrases.count) lines ready, \(rendered) rendered now"))
        return nil
    }

    /// Whether the language can run here, and the runner's one-time warm-up (C++'s
    /// precompiled runtime). A missing toolchain is a warning: the interview works, Run doesn't.
    private func prepareRunner() async -> SessionBlocker? {
        if setup.problem.isDesign || setup.problem.isTalk {
            step(.runner, .skipped(setup.problem.isTalk ? "Nothing to run: help on this question is talk only." : "Nothing to run in a system design session."))
            return nil
        }
        guard let runner = services.runner else {
            step(.runner, .skipped("No code runner in this session."))
            return nil
        }
        step(.runner, .running(fraction: nil))
        let language = setup.language
        guard await runner.availableLanguages().contains(language) else {
            step(.runner, .warning("\(language.displayName) isn't installed on this Mac, so running code won't work."))
            return nil
        }
        if let local = runner as? LocalCodeRunner, !(await local.warmUp(language)) {
            step(.runner, .warning("Warming up \(language.displayName) failed; the first run may be slow."))
            return nil
        }
        step(.runner, .done(language.displayName))
        return nil
    }

    /// Microphone permission (voice mode). Asks the first time; never opens the microphone.
    private func prepareMicrophone() async -> SessionBlocker? {
        if services.speechPorts != nil {
            step(.microphone, .skipped(Self.portsSupplied))
            return nil
        }
        step(.microphone, .running(fraction: nil))
        let granted: Bool
        switch SpeechStack.microphoneAuthorization {
        case .authorized: granted = true
        case .notDetermined: granted = await SpeechStack.requestMicrophoneAccess()
        case .denied, .restricted: granted = false
        }
        guard granted else {
            step(.microphone, .failed(SessionBlocker.microphoneDenied.message))
            return .microphoneDenied
        }
        step(.microphone, .done(nil))
        return nil
    }

    // MARK: - Running

    /// Starts the interview: creates the session directory (`config.json`, `events.jsonl`),
    /// the audio, and the engine, and has the interviewer open. Prepares first if needed.
    ///
    /// - Throws: `SessionError.notReady` with the blocker if preparation didn't succeed,
    ///   `.alreadyStarted`, or `.startFailed` if the audio engine or the interview engine
    ///   couldn't be created.
    public func start() async throws {
        switch state.status {
        case .created, .blocked:
            await prepare()
        case .preparing:
            await prepareTask?.value
        case .ready:
            break
        case .running, .finishing, .finished:
            throw SessionError.alreadyStarted
        case .cancelled:
            throw SessionError.notReady(nil)
        }
        switch state.status {
        case .ready: break
        case .blocked(let blocker): throw SessionError.notReady(blocker)
        case .running, .finishing, .finished: throw SessionError.alreadyStarted
        default: throw SessionError.notReady(nil)
        }
        guard let models else { throw SessionError.notReady(nil) }
        // Before the first await, so a second caller sees `.running`.
        setStatus(.running)
        do {
            try await begin(with: models)
        } catch {
            cacheKeeperTask?.cancel()
            cacheKeeperTask = nil
            engine = nil
            io?.shutdown()
            io = nil
            recorder?.close()
            recorder = nil
            // Nothing happened yet: an empty folder would show in History as an interrupted interview.
            if let directory, let store = services.store {
                try? store.delete(id: directory.id)
            }
            directory = nil
            state.directory = nil
            // `begin` throws `startFailed` itself for its own checks; don't say "couldn't start" twice.
            let message: String
            if case SessionError.startFailed(let detail) = error {
                message = detail
            } else {
                message = ErrorText.describe(error)
            }
            setStatus(.blocked(.setupFailed(message)))
            throw SessionError.startFailed(message)
        }
    }

    private func begin(with models: ChatModels) async throws {
        var record = SessionRecord(
            sessionID: id, startedAt: .nowInWholeSeconds, problem: SessionProblem(setup.problem), isRandom: setup.isRandom,
            language: setup.language, durationMinutes: setup.durationMinutes, strictness: setup.strictness,
            mode: setup.mode, interviewerName: setup.interviewerName, candidateName: setup.candidateName,
            settings: settings, voiceUsed: setup.mode.speaksAloud ? state.voice : nil)
        record.kind = setup.kind
        if setup.kind == .learn { record.teaching = setup.teaching }
        if let store = services.store {
            do {
                let created = try store.create(record)
                directory = created
                state.directory = created.url
                // `.running` was published before the folder existed, and nothing else would
                // publish until the interview ended: the room had no folder all interview.
                publish()
            } catch {
                state.saveProblems.append("The session folder couldn't be created: \(error.localizedDescription)")
            }
        }
        do {
            recorder = try SessionRecorder(fileURL: directory?.eventsURL)
        } catch {
            state.saveProblems.append("The session log couldn't be opened: \(error.localizedDescription)")
            recorder = try SessionRecorder(fileURL: nil)
        }
        if let call = primingCall {
            primingCall = nil
            log(.modelCall(purpose: .warmup, model: call.model, usage: call.usage, stopReason: .maxTokens, timeToFirstToken: nil,
                           totalTime: call.seconds), at: 0)
        }

        if setup.mode != .text {
            if let makePorts = services.speechPorts {
                let ports = try await makePorts(setup.mode, services.clock)
                guard !setup.mode.hearsSpeech || ports.input != nil else {
                    throw SessionError.startFailed("A voice interview needs ears, and the supplied speech ports have none.")
                }
                io = SpeechIO(ports: ports, mode: setup.mode, clock: services.clock)
            } else {
                guard let speech = services.speech, voiceChoice != nil || !setup.mode.speaksAloud else {
                    throw SessionError.startFailed(SessionBlocker.speechUnavailable.message)
                }
                io = try await speech.makeIO(
                    mode: setup.mode, voice: voiceChoice?.engine, recognizer: recognizerChoice?.recognizer, clock: services.clock,
                    outputLevel: voiceLevel, listening: settings.hearing.room.inputConfiguration,
                    pace: .of(settings, purpose: setup.purpose))
            }
            if engineSettings.pushToTalk, let input = io?.input {
                await input.setPushToTalk(true)
                state.talkKey = settings.hearing.talkKey
            }
            if let input = io?.input {
                let heard = input.speechWhileMuted
                mutedSpeechTask = Task { [weak self] in
                    for await _ in heard { await self?.heardWhileMuted() }
                }
            }
        }

        var talker = models.talker
        var keeper: TalkerCacheKeeper?
        if let cache = models.talkerCache {
            let watcher = TalkerCacheKeeper(
                client: cache, clock: services.clock,
                initialRequest: try ChatModels.talkerPrimingRequest(config: engineConfig, settings: engineSettings),
                idleLimit: services.talkerCacheIdleLimit
            ) { [weak self] outcome in
                await self?.talkerCacheReprimed(outcome)
            }
            talker = watcher.watching(talker)
            keeper = watcher
            talkerCacheWatcher = watcher
        }

        let engine = try InterviewEngine(
            config: engineConfig,
            dependencies: EngineDependencies(
                talker: talker, thinker: models.thinker, speechInput: io?.input, speechOutput: io?.output,
                codeRunner: services.runner, clock: services.clock, eventSink: recorder, runRecorder: services.runRecorder,
                drawer: models.drawer),
            settings: engineSettings, starterCode: state.problem.starterCode)
        self.engine = engine
        // Help joins with the attempt's code in the engine already: a Run before any edit runs it, not the starter.
        if setup.isHelp { engineHasCode = true }
        if let observer = hintObserver.withLock({ $0 }) { await engine.setHintObserver(observer) }
        if let page = boardPage.withLock({ $0 }) { await engine.setBoardPage(page) }
        if let picture = joinBoard.withLock({ $0 }) { await engine.setJoinBoard(picture) }
        if let keeper { cacheKeeperTask = Task { await keeper.run() } }
        let snapshots = engine.snapshots
        snapshotTask = Task { [weak self] in
            for await snapshot in snapshots {
                await self?.received(snapshot)
            }
            await self?.engineEnded()
        }
        if let io { await io.attach(to: engine) }
        await engine.start()
    }

    private func received(_ snapshot: EngineSnapshot) {
        latestSnapshot = snapshot
        if phaseStarts.last?.phase != snapshot.phase { phaseStarts.append((.now, snapshot.phase)) }
        snapshotBroadcast.yield(snapshot)
    }

    /// The engine's snapshot stream finished: the interview is over, however it ended.
    private func engineEnded() {
        snapshotBroadcast.finish()
        guard finishTask == nil else { return }
        finishTask = Task { await self.finish(reason: .completed, generateReport: self.reportAtEnd) }
    }

    private var isRunning: Bool {
        if case .running = state.status { return true }
        return false
    }

    // MARK: - Editor and candidate input

    /// Where the session reads the editor's text when the interview ends, however it ends.
    ///
    /// The editor's change feed is debounced (the app's sends at most every 2 s while typing),
    /// and when the engine ends the interview itself (time up, the interviewer's close) nobody
    /// flushed it: without this the saved final code, and the report's, could be seconds old.
    /// A source that hasn't answered within `timeout` is skipped, so a stuck page can't hold up
    /// the end. Set it any time before the end; nil removes it.
    public nonisolated func setCodeSource(timeout: Duration = .seconds(2), _ source: CodeSource?) {
        codeSource.withLock { $0 = source.map { ($0, timeout) } }
    }

    /// The room's chain of calls to the board page's engine, for the trace and args calls a lesson that records makes.
    /// Set it any time; the engine gets it when it starts, or at once when it is running.
    /// Help on a system design page: the page's picture of the drawing, set before `start()` so the teacher's first turn sees it.
    public nonisolated func setJoinBoard(_ snapshot: BoardSnapshot?) {
        joinBoard.withLock { $0 = snapshot }
    }

    public nonisolated func setBoardPage(_ call: BoardPageCall?) {
        boardPage.withLock { $0 = call }
        Task { await self.passBoardPage(call) }
    }

    private func passBoardPage(_ call: BoardPageCall?) async {
        await engine?.setBoardPage(call)
    }

    /// The editor's contents changed (debounce keystrokes in the editor, ~300 ms).
    public func codeChanged(_ code: String) async {
        guard isRunning, let engine else { return }
        engineHasCode = true
        await engine.codeChanged(code)
    }

    /// The whiteboard has been still for a moment after a change: `snapshot` is its picture
    /// for the interviewer's models, `scene` the Excalidraw scene JSON to keep with the
    /// session (`board.excalidraw`, `board.png`; docs/mac/modules/board.md). The interviewer sees
    /// the picture when it next speaks or thinks; it never prompts a line by itself.
    public func boardChanged(_ snapshot: BoardSnapshot, scene: String) async {
        guard isRunning, let engine else { return }
        save("the whiteboard") { try directory?.writeBoard(scene: scene, picture: snapshot) }
        // A lesson keeps the board as each stage ends, for its summary's steps: nothing else saves the board along the way.
        // Filed under the phase of its last stroke, not the one it settled in: the page waits for the board to be still.
        let now = ContinuousClock.now
        let starts = phaseStarts.map { (at: -Self.seconds(now - $0.at), phase: $0.phase) }
        if setup.kind == .learn, let phase = Self.phase(ofPictureSettledAt: 0, starts: starts) ?? latestSnapshot?.phase {
            save("the whiteboard's step") { try directory?.writeStageBoard(snapshot, phase: phase) }
        }
        // A walkthrough keeps it by lesson step too, filed under the step on screen when the picture settled.
        if setup.kind == .learn, let current = latestSnapshot?.lesson?.current {
            save("the whiteboard's lesson step") { try directory?.writeStepBoard(snapshot, step: current + 1) }
        }
        await engine.boardChanged(snapshot)
    }

    /// How long the board page waits for the board to be still before it takes a picture (`stillMs` in the page's reporter.js).
    static let boardStillSeconds = 2.0

    /// The phase a picture that settled at `settled` was drawn in: the one under way `boardStillSeconds` before, when its last
    /// stroke was at the latest. `starts` are when each phase began, in order, on the same clock.
    static func phase(ofPictureSettledAt settled: Double, starts: [(at: Double, phase: Phase)]) -> Phase? {
        let drawn = settled - boardStillSeconds
        return starts.last { $0.at <= drawn }?.phase ?? starts.first?.phase
    }

    private static func seconds(_ d: Duration) -> Double {
        Double(d.components.seconds) + Double(d.components.attoseconds) / 1e18
    }

    /// The board page refused one of the interviewer's drawings; the engine tells the teacher. With `boardReport` and
    /// `boardCuesFailed`, what makes the session a `BoardFeedback`.
    public func drawingFailed(tag: String, reason: String) async {
        await engine?.drawingFailed(tag: tag, reason: reason)
    }

    /// The page took an older mark off to make room for a cue's; the engine tells the teacher.
    public func boardTookOff(cue: String, did: String) async {
        await engine?.boardTookOff(cue: cue, did: did)
    }

    /// What a cue did beyond what it asked, typed (a figure replaced, a mark taken off and why); the engine tells the models.
    public func boardEffects(cue: String, effects: [BoardEffect]) async {
        await engine?.boardEffects(cue: cue, effects: effects)
    }

    /// The board page refused a cue after its word was said, with its typed refusal; the engine tells the models.
    public func drawingRefused(_ result: BoardResult, seq: Int) async {
        await engine?.drawingRefused(result, seq: seq)
    }

    /// The new board's report, after it opened or applied a tag of cues: the engine keeps the newest for the
    /// models' board line.
    public func boardReport(_ report: BoardReport) async {
        await engine?.boardReport(report)
    }

    /// A tag of cues the page never performed: the call failed, or the page refused it whole. Each cue is told
    /// as a refused drawing, and the tag stops counting as still to be drawn.
    public func boardCuesFailed(seq: Int, cues: [String], reason: String) async {
        await engine?.boardCuesFailed(seq: seq, cues: cues, reason: reason)
    }

    /// The candidate is drawing on the whiteboard (the page sends the first stroke at once,
    /// then at most one every 5 s). Drawing counts as working, as typing does: it holds off
    /// the silence nudges, and starts nothing.
    public func boardActivity() async {
        guard isRunning, let engine else { return }
        await engine.boardActivity()
    }

    /// The candidate edited an unsent reply in the reply box (the room sends at most one every 5 s). Like speech, it holds off
    /// the silence nudges, and starts nothing.
    public func draftActivity() async {
        guard isRunning, let engine else { return }
        await engine.draftActivity()
    }

    /// Runs the candidate's code against the dossier's tests and tells the interviewer.
    ///
    /// - Parameter code: the editor's current text. Pass it: the engine only knows code from
    ///   `codeChanged`, and a debounced change may not have arrived yet. Without it, and before
    ///   any edit, the starter code runs (so Run on an untouched editor shows the starter failing
    ///   rather than running an empty file).
    @discardableResult
    public func runTests(code: String? = nil) async -> RunResult? {
        guard isRunning, let engine else { return nil }
        if let code {
            engineHasCode = true
            await engine.codeChanged(code)
        } else if !engineHasCode {
            engineHasCode = true
            await engine.codeChanged(state.problem.starterCode)
        }
        return await engine.runTests()
    }

    /// A Codebase Interview: a work log line from the room's `CodebaseSession`, for the interviewer.
    public func codebaseWork(_ line: CodebaseWorkLogLine, prompt: String? = nil) async {
        guard isRunning, let engine else { return }
        await engine.codebaseWork(line, prompt: prompt)
    }

    /// A Codebase Interview: the room's Run, with the project it ran as the code the interviewer sees.
    public func codebaseRan(_ result: RunResult, dossier: ProblemDossier, passedPhases: [String], project: String) async {
        guard isRunning, let engine else { return }
        engineHasCode = true
        await engine.codeChanged(project)
        await engine.codebaseRan(result, dossier: dossier, passedPhases: passedPhases)
    }

    /// The candidate switched the editor to `language`; `code` is what it now shows (that
    /// language's draft, or its starter the first time) and `leaving` the code the previous
    /// language was left with. The engine logs it, tells the models in one event line, and
    /// runs and judges the new language from then on. A C++ or Java runtime is warmed in the
    /// background, as preparation does for the starting language.
    public func switchLanguage(to language: CodeLanguage, code: String, leaving: String?) async {
        guard isRunning, let engine else { return }
        engineHasCode = true
        await engine.languageChanged(
            to: language, code: code, starterCode: ProblemCatalog.starterCode(for: setup.problem, language: language),
            leaving: leaving)
        if let local = services.runner as? LocalCodeRunner {
            Task.detached(priority: .utility) { _ = await local.warmUp(language) }
        }
    }

    // MARK: - Help

    /// Told each hint level the teacher gives in a help session, so the room's footer moves on (`InterviewEngine.setHintObserver`).
    /// Set it any time; the engine gets it when it starts, or at once when it is running.
    public nonisolated func setHintObserver(_ observer: (@Sendable (Int) -> Void)?) {
        hintObserver.withLock { $0 = observer }
        Task { await self.engine?.setHintObserver(observer) }
    }

    /// The learner opened hint `level` in the room during help: the teacher's ladder goes on from it.
    public func hintShown(level: Int) async {
        guard isRunning, let engine else { return }
        await engine.hintShown(level: level)
    }

    /// The learner showed the solution in the room during help: the teacher may walk through it from now on.
    public func solutionShown() async {
        guard isRunning, let engine else { return }
        await engine.solutionShown()
    }

    /// A typed message from the candidate: a complete turn (typed modes; also accepted in voice
    /// mode, for a quick note without speaking).
    public func send(_ text: String) async {
        guard isRunning, let engine else { return }
        await engine.candidateTyped(text)
    }

    /// Mutes or unmutes the microphone (voice mode; a no-op otherwise). See `MicrophoneGate`.
    public func setMicrophoneMuted(_ muted: Bool) async {
        guard let input = io?.input else { return }
        await input.setMuted(muted)
        state.isMicrophoneMuted = muted
        if !muted { stopMutedHint() }
        // A mute ends a held turn the way a release does.
        if muted, state.isTalkHeld { await engine?.setTalkHeld(false) }
        if !muted, state.isTalkHeld { await engine?.setTalkHeld(true) }
        publish()
    }

    /// How long "You're muted" stays up after the last speech heard while muted.
    static let mutedHintSeconds: Double = 4

    /// The gate dropped speech because the microphone is muted: say so, for a few seconds.
    private func heardWhileMuted() {
        guard state.isMicrophoneMuted, isRunning else { return }
        mutedHintTimer?.cancel()
        mutedHintTimer = Task { [weak self] in
            try? await Task.sleep(for: .seconds(Self.mutedHintSeconds))
            guard !Task.isCancelled else { return }
            await self?.stopMutedHint()
        }
        guard !state.isTalkingWhileMuted else { return }
        state.isTalkingWhileMuted = true
        publish()
    }

    private func stopMutedHint() {
        mutedHintTimer?.cancel()
        mutedHintTimer = nil
        guard state.isTalkingWhileMuted else { return }
        state.isTalkingWhileMuted = false
        publish()
    }

    /// The talk key or the room's hold button went down or up (push-to-talk; a no-op
    /// otherwise). Down opens the microphone; up ends the turn on the spot.
    public func setTalkHeld(_ held: Bool) async {
        guard engineSettings.pushToTalk, isRunning, let input = io?.input, state.isTalkHeld != held else { return }
        state.isTalkHeld = held
        // Down: the engine first, so the speech the gate lets through finds it holding.
        // Up: the gate first, so the ears end the speech before the engine stops waiting for it.
        if held {
            if !state.isMicrophoneMuted { await engine?.setTalkHeld(true) }
            await input.setTalkHeld(true)
        } else {
            await input.setTalkHeld(false)
            await engine?.setTalkHeld(false)
        }
        publish()
    }

    /// Freezes the interview clock and silences the interviewer.
    public func pause() async {
        await engine?.pause()
    }

    public func resume() async {
        await engine?.resume()
    }

    /// The lesson speed chosen in the room (`LessonSpeed`): the voice from its next sentence, and the teacher's beats from the
    /// next one that starts. Lessons only: an interview's pace is the setting's.
    public func setLessonSpeed(_ speed: Double) async {
        guard setup.purpose == .learn else { return }
        let speed = LessonSpeed.nearest(speed)
        let pace = SpeakingPace.lesson(speed: speed)
        await io?.output?.setPace(rate: pace.rate, sentencePause: pace.sentencePause)
        await engine?.setLessonSpeed(speed)
    }

    /// A walkthrough's Go on: the next stretch now, ending a pause or a hold.
    public func goOn() async {
        await engine?.goOn()
    }

    /// A walkthrough's step picked in the room's list, numbered from 1.
    public func pickStep(_ number: Int) async {
        await engine?.pickStep(number)
    }

    /// A walkthrough's code step: the room put the solution in the editor, read only, in `language`. It is the teacher's code,
    /// so the engine keeps it out of theirs, and the end doesn't read it as theirs either.
    public func showSolution(language: CodeLanguage) async {
        await engine?.showSolution(language: language)
    }

    /// A walkthrough's Your turn: the learner writes the code themselves, from the starter the room brought back.
    public func yourTurn() async {
        await engine?.yourTurn()
    }

    // MARK: - Model failures

    /// Asks the interviewer's model again after it failed (the room's Retry): the interview
    /// resumes and the failed request goes out again on the same model.
    public func retryTalker() async {
        await engine?.retryTalker()
    }

    /// Starts the background analysis again after it stopped on a failure.
    public func retryThinker() async {
        await engine?.retryThinker()
    }

    /// Puts `choice` in `role`'s place for the rest of this session (the room's Switch model).
    /// Nothing switches by itself: this runs only when the person picks a model.
    ///
    /// The talker and thinker are swapped inside the engine, which keeps the transcript, the
    /// code and the conversation; a talker failure stays paused until `retryTalker()`. The
    /// report model is used by the next `retryReport()`.
    ///
    /// - Throws: `ChatModelFactoryError` when the new choice can't be built (no key, no
    ///   address), or `SessionError.cannotSwitchModel` for supplied models with no switcher.
    public func switchModel(_ role: ModelRole, to choice: RoleModel) async throws {
        guard let makeModel = services.effectiveModelSwitch else { throw SessionError.cannotSwitchModel }
        // The teacher is this session's talker (see `init`).
        let role = role == .teacher ? ModelRole.talker : role
        var updated = settings
        updated.models = currentModels
        updated.models.choose(choice, for: role)
        let model = try makeModel(role, updated)
        currentModels = updated.models
        switch role {
        case .talker:
            // The keeper re-primes the old client's cache; the new talker warms its own.
            cacheKeeperTask?.cancel()
            cacheKeeperTask = nil
            talkerCacheWatcher = nil
            let tuned = updated.engineSettings(base: services.baseEngineSettings)
            await engine?.replaceTalker(model, modelID: tuned.talkerModel, effort: tuned.talkerEffort,
                                        thinking: tuned.talkerThinking, maxTokens: tuned.talkerMaxTokens)
        case .thinker:
            await engine?.replaceThinker(model, modelID: updated.models.thinker.model, effort: updated.models.thinker.effort)
        case .report:
            models?.report = model
            // The report still to write is now this model's to price.
            if let reportInput { state.reportEstimate = ReportCostEstimator.estimate(for: reportInput, settings: currentSettings) }
        case .teacher:
            break  // mapped to the talker above
        case .assistant:
            break  // an interview has no assistant yet
        }
        publish()
    }

    /// The settings with the models in use now.
    private var currentSettings: OpenGrindSettings {
        var current = settings
        current.models = currentModels
        return current
    }

    // MARK: - Ending

    /// Ends the interview (if the engine hasn't already), saves everything, writes the report
    /// with the report model, and returns the result. Idempotent: every caller gets the same
    /// result, including when the interviewer ended the interview itself.
    ///
    /// - Parameter generateReport: false skips the report (a dry run, a cancelled session, the
    ///   person's choice); it can be written later with `retryReport()`. Nil follows
    ///   `setReportAtEnd(_:)` (true unless told otherwise). While the session is already
    ///   finishing (the app is quitting during the report), false cancels the report call in
    ///   flight and the outcome says `SessionOutcome.reportSkippedAtQuit`.
    /// - Parameter quitting: the app is quitting: the final quiet check is skipped (or abandoned,
    ///   while finishing), as the quit waits on this call.
    @discardableResult
    public func end(generateReport: Bool? = nil, quitting: Bool = false) async throws -> SessionResult {
        if quitting {
            self.quitting = true
            finalCheckTask?.cancel()
        }
        if let finishTask {
            if generateReport == false { skipReport() }
            return await finishTask.value
        }
        guard engine != nil else { throw SessionError.notStarted }
        let write = generateReport ?? reportAtEnd
        let task = Task { await self.finish(reason: .userEnded, generateReport: write) }
        finishTask = task
        return await task.value
    }

    /// Whether the interview's end writes the report by itself: when the engine ends it (time
    /// up, the interviewer's close) and on `end()` without an argument. True by default (the
    /// CLI, tests); the app sets it from `OpenGrindSettings.reportAfterInterview`, and when it is
    /// false the session saves everything the report needs, publishes the estimate
    /// (`SessionState.reportEstimate`) and finishes without it, for `retryReport()` to write.
    public func setReportAtEnd(_ write: Bool) {
        reportAtEnd = write
    }

    /// A quit while the report is being written: cancel the call (the clients stop the HTTP
    /// request when their stream's consumer is cancelled) and let `finish` save the outcome.
    private func skipReport() {
        guard case .finishing = state.status, !reportSkippedAtQuit else { return }
        reportSkippedAtQuit = true
        finalCheckTask?.cancel()
        reportTask?.cancel()
    }

    /// Abandons the session: before `start()` it stops preparation and releases the audio;
    /// while running it ends the interview without a report (what was said is still saved),
    /// and while finishing it abandons the report being written.
    public func cancel() async {
        switch state.status {
        case .running, .finishing:
            _ = try? await end(generateReport: false)
        case .finished, .cancelled:
            return
        case .created, .preparing, .ready, .blocked:
            prepareTask?.cancel()
            await prepareTask?.value
            setStatus(.cancelled)
            letGoOfSpeech()
        }
    }

    /// The speech models may go once nothing else holds them (`SpeechIdleRelease`).
    private func letGoOfSpeech() {
        speechHold?.release()
        speechHold = nil
    }

    /// Leaves a session where nothing happened yet: it ends without a report, then its folder is
    /// deleted, as a start that failed deletes it, so History doesn't list an interview nobody did.
    public func discard() async {
        let id = directory?.id ?? state.directory?.lastPathComponent
        await cancel()
        if let id, let store = services.store {
            try? store.delete(id: id)
        }
        directory = nil
        state.directory = nil
    }

    /// Writes the report again (after it failed, e.g. offline), saves it and updates the result.
    @discardableResult
    public func retryReport() async throws -> Report {
        guard !setup.isLearn else { throw SessionError.noReportInput }
        guard case .report(let report) = try await retryWriteUp() else { throw SessionError.noReportInput }
        return report
    }

    /// Writes Learn's summary again (after it failed), saves it and updates the result.
    @discardableResult
    public func retrySummary() async throws -> LearnSummary {
        guard setup.isLearn, !setup.isHelp else { throw SessionError.noReportInput }
        guard case .summary(let summary) = try await retryWriteUp() else { throw SessionError.noReportInput }
        return summary
    }

    private func retryWriteUp() async throws -> WriteUp {
        guard case .finished(var result) = state.status, let input = reportInput else { throw SessionError.noReportInput }
        switch await writeReport(input) {
        case .failure(let error):
            // A failed attempt may still have been billed (a cut-off or refused answer).
            result.outcome.reportError = ErrorText.describe(error)
            result.outcome.reportFailure = reportFailure(error)
            result.outcome.cost = costSummary()
            save("the outcome") { try directory?.writeOutcome(result.outcome) }
            setStatus(.finished(result))
            throw SessionError.reportFailed(ErrorText.describe(error))
        case .success(let writeUp):
            result.apply(writeUp)
            result.outcome.reportError = nil
            result.outcome.reportFailure = nil
            result.outcome.cost = costSummary()
            save("the outcome") { try directory?.writeOutcome(result.outcome) }
            setStatus(.finished(result))
            return writeUp
        }
    }

    private func finish(reason: EndReason, generateReport: Bool) async -> SessionResult {
        // Help writes no summary: the practice goes on, and nobody would read it.
        let generateReport = generateReport && !setup.isHelp
        setStatus(.finishing)
        cacheKeeperTask?.cancel()
        cacheKeeperTask = nil
        guard let engine else {
            // Unreachable: finishing is only scheduled once an engine exists.
            preconditionFailure("finish() without an engine")
        }
        // The code on screen, which the debounced change feed may not have delivered. Before
        // the engine ends it is simply the last change; after (the engine ended the interview
        // itself) the engine takes no more code, so the timeline is corrected below.
        // A walkthrough's solution on screen is the teacher's code, not the code they end with.
        let showsSolution = await engine.currentSnapshot().lesson?.codeShown != nil
        let screenCode = showsSolution ? nil : await readCodeSource()
        if let screenCode { await engine.codeChanged(screenCode) }
        await engine.end(reason: reason)
        let snapshot = await engine.currentSnapshot()
        latestSnapshot = snapshot
        var input = await engine.reportInput()
        let finalLanguage = input.finalLanguage
        if let screenCode, let timeline = Self.timeline(
            input.codeTimeline, endingWith: screenCode, at: input.elapsed,
            language: finalLanguage == setup.language ? nil : finalLanguage) {
            input.codeTimeline = timeline
            log(.code(text: screenCode), at: input.elapsed)
        }
        // The engine saw a hidden title in a random interview; the report names the problem. Saved without the wrong ideas' code.
        input.config.dossier = setup.problem.savedForHistory
        reportInput = input
        // What the report would cost, for the end screen, before anything is spent on it. Help has none to write.
        state.reportEstimate = setup.isHelp ? nil : ReportCostEstimator.estimate(for: input, settings: currentSettings)
        publish()
        io?.shutdown()
        io = nil
        letGoOfSpeech()
        mutedSpeechTask?.cancel()
        mutedSpeechTask = nil
        mutedHintTimer?.cancel()
        mutedHintTimer = nil
        state.isMicrophoneMuted = false
        state.isTalkingWhileMuted = false
        state.isTalkHeld = false

        let language = setup.language
        save("the transcript") { try directory?.writeTranscript(input.transcript) }
        save("the code") { try directory?.writeCode(input.codeTimeline, language: language) }
        let drafts = input.otherDrafts
        save("the other languages' drafts") { try directory?.writeDrafts(drafts) }
        if let notebook = input.finalNotebook { save("the notebook") { try directory?.writeNotebook(notebook) } }
        save("the report input") { try directory?.writeReportInput(input) }

        // The quiet check of the code as it stood at the end, for the report's fact
        // sheet. After the files are saved, so a crash meanwhile still leaves a finished session;
        // the report input is saved again with it. Skipped when the app is quitting.
        if input.quietChecks != nil, !quitting, !reportSkippedAtQuit {
            let task = Task { await engine.finalQuietCheck(code: screenCode) }
            finalCheckTask = task
            let checks = await task.value
            finalCheckTask = nil
            if let checks, checks != input.quietChecks {
                input.quietChecks = checks
                reportInput = input
                if !setup.isHelp { state.reportEstimate = ReportCostEstimator.estimate(for: input, settings: currentSettings) }
                publish()
                save("the report input") { try directory?.writeReportInput(input) }
            }
        }

        var writeUp: WriteUp?
        var reportError: String?
        var reportFailure: ModelFailure?
        if generateReport && !reportSkippedAtQuit {
            // Saved before the report call (a minute of Opus) and again after it, so a quit or
            // a crash meanwhile leaves a finished session that History can write the report
            // for, not an "interrupted" one.
            let pending = outcome(snapshot, input, report: nil, reportError: SessionOutcome.reportPending)
            save("the outcome") { try directory?.writeOutcome(pending) }
            let task = Task { await self.writeReport(input) }
            reportTask = task
            switch await task.value {
            case .success(let written): writeUp = written
            case .failure(let error):
                reportError = ErrorText.describe(error)
                reportFailure = self.reportFailure(error)
            }
            reportTask = nil
        }
        if generateReport, reportSkippedAtQuit, writeUp == nil {
            reportError = SessionOutcome.reportSkippedAtQuit
            log(.notice(notice: EngineNotice(at: input.elapsed, kind: .modelError, message: reportError!)), at: input.elapsed)
        }

        var outcome = outcome(snapshot, input, report: nil, reportError: reportError)
        outcome.reportFailure = reportFailure
        var result = SessionResult(
            problem: SessionProblem(setup.problem), directory: directory, outcome: outcome, report: nil,
            transcript: input.transcript, finalCode: input.codeTimeline.last?.code, lastRun: input.testRuns.last?.result)
        if let writeUp { result.apply(writeUp) }
        outcome = result.outcome
        save("the outcome") { try directory?.writeOutcome(outcome) }
        recorder?.close()
        state.problem = ProblemPresentation(setup: setup, revealIdentity: true)
        setStatus(.finished(result))
        return result
    }

    /// Runs the report model, records its usage, logs the call and saves `report.json`; in
    /// Learn, the same for the summary and `summary.json`.
    private func writeReport(_ input: ReportInput) async -> Result<WriteUp, Error> {
        guard let models else { return .failure(SessionError.noReportInput) }
        do {
            let call = ReportCall(generator: try currentSettings.reportGenerator(), model: models.report)
            let completion = setup.isLearn ? try await call.completeSummary(input) : try await call.complete(input)
            // Billed whether or not it decodes (cut off, refused, unreadable), so it is counted
            // and logged before it is read.
            extraCalls.append((completion.usage, completion.model, .report))
            log(ReportCall.logLine(completion), at: input.elapsed)
            if setup.isLearn {
                let (summary, repairs) = try call.readSummary(completion, at: input.elapsed)
                if let repairs { log(repairs, at: input.elapsed) }
                save("the summary") { try directory?.writeSummary(summary) }
                return .success(.summary(summary))
            }
            let (report, notices) = try call.read(completion, for: input)
            for notice in notices { log(notice, at: input.elapsed) }
            save("the report") { try directory?.writeReport(report) }
            return .success(.report(report))
        } catch {
            return .failure(error)
        }
    }

    /// A report failure sorted for the report screen's card; nil for a cancelled call.
    private func reportFailure(_ error: Error) -> ModelFailure? {
        guard !(error is CancellationError) else { return nil }
        return ModelFailure(error, role: .report, choice: currentModels.report)
    }

    private func outcome(_ snapshot: EngineSnapshot, _ input: ReportInput, report: Report?, reportError: String?) -> SessionOutcome {
        SessionOutcome(
            endedAt: .nowInWholeSeconds, endReason: snapshot.endReason ?? input.endReason, elapsed: input.elapsed,
            lastPhase: input.phaseTimeline.last { $0.phase != .ended }?.phase ?? .notStarted, overall: report?.overall,
            reportError: reportError, lastRun: input.testRuns.last.map { TestTally($0.result) },
            cost: CostSummary(ledger: ledger(engineUsage: snapshot.usage)),
            latency: LatencySummary(turns: recorder?.latencies ?? [], connectionRoundTrip: warmUpRoundTrip),
            finalLanguage: input.languageSwitches == nil ? nil : input.finalLanguage)
    }

    /// The editor's text from the code source, or nil when there is none, it has no text, or it
    /// doesn't answer within its timeout (real time: the interview clock may be a test's).
    private func readCodeSource() async -> String? {
        guard let source = codeSource.withLock({ $0 }) else { return nil }
        return await withCheckedContinuation { continuation in
            let answer = OneAnswer(continuation)
            let timer = Task {
                try? await Task.sleep(for: source.timeout)
                answer.give(nil)
            }
            Task {
                let code = await source.read()
                answer.give(code)
                timer.cancel()
            }
        }
    }

    /// The code timeline with the editor's text as its last snapshot, or nil if it already is.
    /// A snapshot the engine took at the very end (the code it last heard, which the screen had
    /// moved past) is replaced rather than followed, so the end doesn't save two files for one
    /// moment. Empty code is left out, as the engine leaves it out.
    static func timeline(
        _ timeline: [CodeSnapshot], endingWith code: String, at end: TimeInterval, language: CodeLanguage? = nil
    ) -> [CodeSnapshot]? {
        guard !code.isEmpty, timeline.last?.code != code else { return nil }
        var timeline = timeline
        // Only a snapshot of the same language is a stale copy of this moment: the one before a
        // switch is the draft left behind.
        if let last = timeline.last, last.at >= end, last.language == language { timeline.removeLast() }
        timeline.append(CodeSnapshot(at: end, code: code, language: language))
        return timeline
    }

    /// The keeper re-primed the talker's cache (or tried to): counted under `warmup` in the cost
    /// summary and logged like any model call, so the log still accounts for every token.
    private func talkerCacheReprimed(_ outcome: TalkerCacheKeeper.Outcome) {
        let elapsed = latestSnapshot?.elapsed ?? 0
        switch outcome {
        case .primed(let usage, let model, let seconds):
            extraCalls.append((usage, model, .warmup))
            log(.modelCall(purpose: .warmup, model: model, usage: usage, stopReason: .maxTokens, timeToFirstToken: nil,
                           totalTime: seconds), at: elapsed)
        case .failed(let message, _):
            log(.notice(notice: EngineNotice(
                at: elapsed, kind: .modelError, message: "Re-priming the talker's prompt cache failed: \(message)")), at: elapsed)
        }
    }

    /// Appends a line to `events.jsonl`. After the session's log is closed (a retried report),
    /// the line is appended through a short-lived sink.
    private func log(_ kind: SessionEvent.Kind, at elapsed: TimeInterval) {
        let event = SessionEvent(t: elapsed, clock: services.clock.now, kind: kind)
        if let recorder, !recorder.isClosed {
            recorder.record(event)
        } else if let url = directory?.eventsURL, let sink = try? JSONLinesEventSink(url: url) {
            sink.record(event)
            sink.close()
        }
    }

    // MARK: - Helpers

    private func ledger(engineUsage: UsageLedger) -> UsageLedger {
        var ledger = engineUsage
        for call in extraCalls { ledger.record(call.usage, model: call.model, purpose: call.purpose) }
        return ledger
    }

    /// Saving is best effort: a full disk mustn't lose the interview's result in memory.
    private func save(_ what: String, _ body: () throws -> Void) {
        do {
            try body()
        } catch {
            state.saveProblems.append("Couldn't save \(what): \(ErrorText.describe(error))")
            publish()
        }
    }

    private func step(_ kind: PreparationProgress.StepKind, _ stepState: PreparationProgress.StepState) {
        state.preparation[kind] = stepState
        publish()
    }

    private func block(_ kind: PreparationProgress.StepKind, _ blocker: SessionBlocker) {
        state.preparation[kind] = .failed(blocker.message)
        let skipped = Self.skippedReason(blocker)
        for index in state.preparation.steps.indices where !state.preparation.steps[index].state.isFinished {
            state.preparation.steps[index].state = .skipped(skipped)
        }
        setStatus(.blocked(blocker))
    }

    /// What the steps after a blocked one say: when they'll be checked, which depends on what blocked.
    static func skippedReason(_ blocker: SessionBlocker) -> String {
        switch blocker {
        case .missingAPIKey(let account) where account != .anthropic: "Checked once the key is added."
        case .missingAPIKey, .apiKeyRejected: "Checked once Claude is set up."
        case .modelConfiguration: "Checked once the model settings are fixed."
        default: "Not checked."
        }
    }

    private func setStatus(_ status: SessionStatus) {
        state.status = status
        publish()
    }

    private func publish() {
        stateBroadcast.yield(state)
    }
}

/// Resumes a continuation with the first answer given and ignores the rest: a race between a
/// reader and its timeout, neither of which has to stop for the other.
private final class OneAnswer: Sendable {
    private let continuation: Mutex<CheckedContinuation<String?, Never>?>

    init(_ continuation: CheckedContinuation<String?, Never>) {
        self.continuation = Mutex(continuation)
    }

    func give(_ answer: String?) {
        continuation.withLock { pending in
            pending?.resume(returning: answer)
            pending = nil
        }
    }
}

/// The new board page's answers reach the engine through the session.
extension InterviewSession: BoardFeedback {}
