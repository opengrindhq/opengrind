import Foundation
import Observation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession

/// The start sheet for one question, or a random pick: the session, the format, the language, how an interview
/// runs, what is still missing, and starting, which for Learn and Interview runs `InterviewSession.prepare()` behind a short
/// "Connecting…" checklist and then `start()`. The same model drives help's sheet.
@MainActor @Observable
final class SetupModel: Identifiable {
    enum Stage: Equatable {
        case choosing
        /// Reading the dossier, or checking the key.
        case loading
        /// `prepare()` is running; `preparation` has the checklist.
        case preparing
        /// Prepared with warnings the user should see before starting.
        case ready(warnings: [String])
        case blocked(SessionBlocker)
        case failed(String)
        /// `start()` is running; the room opens next.
        case starting
    }

    let id = UUID()
    let entry: CatalogEntry
    /// The problem's identity stays hidden: "Mystery problem · Medium".
    let isRandom: Bool
    /// A system design question: no language, and Practice is the screen they came from.
    let designLevel: SystemDesignDifficulty?
    var isDesign: Bool { designLevel != nil }
    /// A SQL question: answered in SQL, so there is no language to choose.
    var isSQL: Bool { entry.isSQL }

    /// Learn, Practice or Interview: the button that opened the sheet, and changeable on it. Remembered as soon as it is chosen,
    /// except in System Design, which has no Practice to come back to as the default.
    var kind: SessionKind {
        didSet {
            guard kind != oldValue else { return }
            if !isDesign, kind != .help { app?.settings.interview.kind = kind }
            // Learn and Interview never run a format that is a round alone: the sheet moves to the first that has an Interview, so
            // the Interview tile is never off where the format can't be changed (Learn has no Format row).
            if kind != .practice { leavePracticeOnlyFormat() }
            app?.preloadSpeech(kind: kind, mode: mode, voice: voice)
        }
    }
    var language: CodeLanguage
    /// A Build question's format: Practice runs any of them, an Interview implementation or classic. Learn is staged.
    var buildFormat: BuildFormat = .implementation
    /// A converted low-level design question: a project in a language, and a round of fixed length.
    var isBuild: Bool { entry.isBuild }
    /// A Codebase question's part of the sheet: its format, Fast or Strong, and the project's languages. In an online assessment,
    /// part 2's app task in the Assessment format.
    let codebase: CodebaseStartModel?
    /// An online assessment's sheet: both parts, picked as it opened and never named. `entry` is part 2's app task, `language` part 1's.
    let run: AssessmentRunSheet?
    /// Start is checking the person's own key.
    private(set) var isCheckingKey = false
    /// Start went ahead without knowing whether a key works: the provider couldn't be reached in time. Said quietly.
    private(set) var keyCheckNote: String?
    var durationMinutes: Double
    var strictness: Strictness
    /// How Learn's teacher runs the lesson, as last chosen. Start sends `teachingToStart`, never this alone.
    var teaching: TeachingStyle
    var mode: IOMode {
        didSet { if mode != oldValue { app?.preloadSpeech(kind: kind, mode: mode, voice: voice) } }
    }
    var voice: VoiceSettings
    private(set) var stage = Stage.choosing
    private(set) var preparation: PreparationProgress?
    /// When this preparation began: the Connecting card's clock counts from it.
    private(set) var preparationStarted: Date?

    let meter = MicrophoneLevelMeter()
    let route = OutputRouteWatcher()

    @ObservationIgnored private weak var app: AppModel?
    /// Help's start sheet: the attempt the teacher joins (`HelpedAttempt`). The same checks and Connecting card as
    /// Learn's setup; Start puts the help room over this attempt instead of opening a room of its own.
    @ObservationIgnored private(set) weak var helpFor: (any HelpedAttempt)?
    /// Made for help: stays so if the attempt goes (the weak link above), so Start never turns into a session of its own.
    private let madeForHelp: Bool
    var isHelp: Bool { madeForHelp }
    @ObservationIgnored private var session: InterviewSession?
    @ObservationIgnored private var stateTask: Task<Void, Never>?
    /// Set when another problem replaced this screen. Every step of `start()` checks it after
    /// its awaits, so a start already under way never opens a room for a problem the user left.
    @ObservationIgnored private(set) var isDiscarded = false

    nonisolated static let durations: [Double] = [30, 45, 60]

    /// - Parameters:
    ///   - kind: the session the button that opened the sheet starts; nil is the one last chosen.
    ///   - prefill: an "again" from an attempt: its session, format, language, talk mode, length and strictness.
    init(app: AppModel, entry: CatalogEntry, isRandom: Bool, designLevel: SystemDesignDifficulty? = nil, help attempt: (any HelpedAttempt)? = nil,
         kind chosen: SessionKind? = nil, prefill: StartPrefill? = nil, run: AssessmentRunSheet? = nil) {
        self.app = app
        self.run = run
        helpFor = attempt
        madeForHelp = attempt != nil
        self.entry = entry
        self.isRandom = isRandom
        self.designLevel = designLevel
        let defaults = app.settings.interview
        let wanted = prefill?.kind ?? chosen ?? defaults.kind
        kind = designLevel != nil && wanted == .practice ? .interview : wanted
        language = entry.isSQL ? .sql : Self.resolvedLanguage(preferred: prefill?.language ?? defaults.language, installed: app.toolchains?.runnable)
        let minutes = prefill?.durationMinutes ?? defaults.durationMinutes
        durationMinutes = Self.durations.contains(minutes) ? minutes : 45
        strictness = prefill?.strictness ?? defaults.strictness
        teaching = prefill?.teaching ?? defaults.teaching
        // Talk and read is help's alone: a Learn or Interview sheet that finds it remembered opens in voice, as the person talks.
        let remembered = prefill?.mode ?? defaults.mode
        mode = app.options.demo ? .text : attempt == nil ? remembered.offeredOrNearest : remembered
        voice = app.settings.voice
        if entry.isBuild {
            let offered = entry.formats
            buildFormat = prefill?.buildFormat.flatMap { offered.contains($0) ? $0 : nil }
                ?? app.buildFormat(forQuestion: entry.id, offered: offered) ?? .implementation
        }
        if entry.isCodebase, attempt == nil {
            let offered = entry.codebaseFormats
            let format = run != nil ? .assessment : prefill?.codebaseFormat.flatMap { offered.contains($0) ? $0 : nil }
                ?? app.codebaseFormat(forQuestion: entry.id, offered: offered) ?? .onYourOwn
            let part = CodebaseStartModel(entry: entry, format: format)
            part.preferredLanguage = prefill?.language
            codebase = part
            // A Codebase Interview is typed or aloud: aloud, unless typed was the last choice.
            if !app.options.demo { mode = remembered == .text ? .text : .voice }
        } else {
            codebase = nil
        }
        if let attempt {
            kind = .help
            language = attempt.helpLanguage
        }
        // The run is fixed: part 1 in Practice's room, part 2 in the Assessment format, which is a round alone.
        if run != nil { kind = .practice }
        if kind != .practice { leavePracticeOnlyFormat() }
        // The person is about to start: the speech models load while they choose (`AppModel.preloadSpeech`).
        app.preloadSpeech(kind: kind, mode: mode, voice: voice)
    }

    // MARK: - Teaching style

    /// Whether the sheet has a Teaching row: a Learn lesson on a question whose kind has its walkthrough built. Today that is a
    /// system design question (HLD, ML and GenAI), a DSA question, a SQL one or a Build round; not a Codebase question. Widen
    /// the walkthrough to another kind here, and only here.
    var offersTeachingStyle: Bool {
        guard kind == .learn, !entry.isCodebase, run == nil else { return false }
        return isDesign || isSQL || isBuild || entry.domain == "dsa"
    }

    /// The style Start sends: the one chosen where the row is offered, Socratic everywhere else, so a remembered Walkthrough
    /// never starts a lesson style that isn't built for the question.
    var teachingToStart: TeachingStyle { offersTeachingStyle ? teaching : .socratic }

    // MARK: - Formats

    /// Whether the sheet has a Format row: a Codebase question's formats, or a Build question's outside Learn (which is staged).
    var hasFormats: Bool {
        if run != nil { return false }
        if let codebase { return codebase.entry.codebaseFormats.count > 1 }
        return isBuild && entry.formats.count > 1 && kind != .learn
    }

    /// A format that is a round alone, with no Interview: machine coding and Assessment.
    nonisolated static func isPracticeOnly(_ format: BuildFormat) -> Bool { !BuildRoundNotes.interviewFormats.contains(format) }
    nonisolated static func isPracticeOnly(_ format: CodebaseFormat) -> Bool { !CodebaseRoundNotes.interviewFormats.contains(format) }

    /// The format chosen has no Interview, so the Interview tile is off while it is chosen.
    var formatIsPracticeOnly: Bool {
        if let codebase { return Self.isPracticeOnly(codebase.format) }
        return isBuild && Self.isPracticeOnly(buildFormat)
    }

    /// The session tiles: the question's rooms in their order, without a system design question's Practice (its
    /// Practice is the board itself) and without help.
    var kinds: [SessionKind] {
        // An online assessment has no Session row: the run is fixed.
        if run != nil { return [.practice] }
        // A random pick is an interview: Learn or Practice would name the question in the room.
        if isRandom { return [.interview] }
        return [SessionKind.learn, .practice, .interview].filter { kind in
            if isDesign { return kind != .practice && entry.supports(kind) }
            if codebase != nil { return kind == .practice || kind == .interview && entry.supports(.interview) }
            return entry.supports(kind)
        }
    }

    /// Why a session tile can't be chosen now, or nil when it can.
    func kindUnavailable(_ kind: SessionKind) -> String? {
        guard kind == .interview, self.kind == .practice, formatIsPracticeOnly else { return nil }
        return "\(codebase?.format.title ?? buildFormat.title) is a round alone, so it has no interview."
    }

    /// Chooses a Codebase format. An Interview keeps to the formats it can run.
    func choose(_ format: CodebaseFormat) {
        guard let codebase, !(kind == .interview && Self.isPracticeOnly(format)) else { return }
        codebase.format = format
    }

    /// Chooses a Build format. An Interview keeps to the formats it can run.
    func choose(_ format: BuildFormat) {
        guard isBuild, !(kind == .interview && Self.isPracticeOnly(format)) else { return }
        buildFormat = format
    }

    private func leavePracticeOnlyFormat() {
        if let codebase, Self.isPracticeOnly(codebase.format),
           let first = entry.codebaseFormats.first(where: { !Self.isPracticeOnly($0) }) {
            codebase.format = first
        }
        if isBuild, Self.isPracticeOnly(buildFormat), let first = entry.formats.first(where: { !Self.isPracticeOnly($0) }) {
            buildFormat = first
        }
    }

    /// The languages the Language row offers: the project's own for a Codebase question once it is read, every programming
    /// language otherwise, and none in SQL or System Design.
    var languages: [CodeLanguage] {
        // An online assessment's Language row is part 1's: every coding language; the Framework row is part 2's.
        if run != nil { return CodeLanguage.programming }
        if let codebase { return codebase.frameworks.isEmpty ? codebase.languages : [] }
        return isDesign || isSQL ? [] : CodeLanguage.programming
    }

    /// What is still missing before Start, as the sheet's "Before you start" rows show it. Read in the view's body so every key,
    /// download and setting it depends on is observed.
    func readiness(in app: AppModel) -> SessionReadiness {
        if let run, let codebase {
            return app.codebaseReadiness(format: .assessment).adding(codebase.frameworkState).adding(run: app.assessmentReadiness(run, language: language))
        }
        if let codebase {
            let readiness = kind == .interview ? app.codebaseInterviewReadiness(format: codebase.format, mode: codebaseMode, voice: voice) : app.codebaseReadiness(format: codebase.format)
            return readiness.adding(codebase.frameworkState)
        }
        return app.sessionReadiness(kind: kind, mode: mode, voice: voice, speaksWithTeacher: speaksWithTeacher)
    }

    /// A Codebase Interview's way of talking: typed, or aloud.
    var codebaseMode: IOMode { mode == .text ? .text : .voice }

    /// Whether a session needs a model at all: Practice doesn't, but a With AI format's assistant does.
    var needsModels: Bool {
        if let codebase { return kind == .interview || codebase.format.withAI }
        return kind != .practice
    }

    // MARK: - What the screen shows

    /// "Mystery problem", or the title.
    var title: String {
        run != nil ? Self.runTitle : isRandom ? ProblemPresentation.hiddenTitle : entry.title
    }

    /// An online assessment's sheet: its name, and the two parts in one line, never the questions.
    nonisolated static let runTitle = "Online assessment"
    nonisolated static let runParts = "Coding · 45 min, then App task · 60 min"

    var isBusy: Bool {
        if isCheckingKey || codebase?.isStarting == true { return true }
        switch stage {
        case .loading, .preparing, .starting: return true
        default: return false
        }
    }

    /// Whether the microphone check may be opened: not while connecting or starting, when the
    /// interview's own voice-processing input is coming up and two inputs would compete.
    var allowsAudioCheck: Bool { Self.allowsAudioCheck(in: stage) }

    nonisolated static func allowsAudioCheck(in stage: Stage) -> Bool {
        switch stage {
        case .choosing, .blocked, .failed: true
        case .loading, .preparing, .starting, .ready: false
        }
    }

    /// Modes the demo can run: it has no speech stack, so text only.
    var availableModes: [IOMode] { app?.options.demo == true ? [.text] : offeredModes }

    /// The tiles the screen draws: Learn and Interview offer three modes; help's start sheet adds talk and read.
    var offeredModes: [IOMode] { isHelp ? IOMode.allCases : IOMode.offered }

    var interviewerName: String { app?.settings.interview.interviewerName ?? "Sam" }

    // MARK: - Before Start

    /// The teacher's model speaks: Learn, and every Build round (`InterviewSetup.speaksWithTeacher`).
    var speaksWithTeacher: Bool { kind.speaksWithTeacher || isBuild }

    /// Whether Start may be pressed: Practice always; Learn and Interview once nothing is missing.
    /// Only the button asks; `start()` itself doesn't, so tours and the demo start as they always did.
    nonisolated static func canStart(kind: SessionKind, readiness: SessionReadiness) -> Bool {
        kind == .practice || readiness.isReady
    }

    /// The sheet's Start: anything that needs no model always; the rest once nothing is missing. An app task waits for its
    /// framework either way.
    func canStart(_ readiness: SessionReadiness) -> Bool {
        Self.canStart(needsModels: needsModels, readiness: readiness, waitsForFramework: codebase?.waitsForFramework == true)
    }

    nonisolated static func canStart(needsModels: Bool, readiness: SessionReadiness, waitsForFramework: Bool = false) -> Bool {
        !waitsForFramework && !readiness.blocksEveryStart && (!needsModels || readiness.isReady)
    }

    /// The line beside a disabled Start: "Add the key and download the voice to start."
    nonisolated static func waitingLine(_ readiness: SessionReadiness, downloading: Bool) -> String? {
        let parts = readiness.items.map { item -> String in
            switch item.fix {
            case .chatKey:
                item.title.hasSuffix("use the plan")
                    ? (item.title.hasPrefix("Check") ? "check the key or use the plan" : "add a key or use the plan")
                    : (item.title.hasPrefix("Check") ? "check the key" : "add the key")
            case .modelSettings: "finish the model settings"
            case .planSignIn: "sign in or use your own key"
            case .planBuy: "get a plan or use your own key"
            case .planUsedUp: "buy a pack or use your own key"
            case .planFixPayment: "fix the payment or use your own key"
            case .planUnknown(let checking): checking ? "wait for the plan's check" : "check your plan again or use your own key"
            case .planSignInAgain: "sign in again or use your own key"
            case .planRefused: "use your own key"
            case .planUpdateRequired: "update the app or use your own key"
            case .planNoAssistant: "use your own key"
            case .voiceDownload: downloading ? "wait for the voice download" : "download the voice"
            case .microphoneDenied: "allow the microphone"
            case .frameworkRuntime: "install what the framework runs on"
            case .frameworkPackages(let packages):
                if case .downloading = packages { "wait for the packages" } else { "download the packages" }
            case .toolchain(let language): "install \(language.displayName)"
            case .assessmentTests(let checking): checking ? "wait for the tests" : "download the tests"
            }
        }
        guard let last = parts.last else { return nil }
        let joined = parts.count == 1 ? last : parts.dropLast().joined(separator: ", ") + " and " + last
        return joined.prefix(1).uppercased() + joined.dropFirst() + " to start."
    }

    /// The readiness item that answers `blocker`, if any: a blocked card whose item goes away was fixed elsewhere.
    nonisolated static func readinessItemID(for blocker: SessionBlocker) -> String? {
        switch blocker {
        case .missingAPIKey, .apiKeyRejected: "chatKey"
        case .modelConfiguration: "modelSettings"
        case .speechModelsMissing: "voiceDownload"
        case .microphoneDenied: "microphone"
        case .speechModelsFailed, .speechUnavailable, .setupFailed, .modelsUnavailable: nil
        // Signing in or buying shows as the plan row's going, so the card goes back too.
        case .plan: "plan"
        }
    }

    /// Whether a card blocked by `blocker` should go back to the choices: what readiness said was
    /// missing for it, and no longer is. Only on that change, never because readiness never saw
    /// the problem (a key refused by the server that the key field hasn't heard of).
    nonisolated static func blockerFixed(_ blocker: SessionBlocker, from old: SessionReadiness, to new: SessionReadiness) -> Bool {
        guard let id = readinessItemID(for: blocker) else { return false }
        return old.item(id) != nil && new.item(id) == nil
    }

    /// Readiness changed while the screen shows: a blocked card whose cause was just fixed (a key
    /// saved, a download finished) goes back to the choices, where Start lights up. Never starts.
    func readinessChanged(from old: SessionReadiness, to new: SessionReadiness) async {
        guard case .blocked(let blocker) = stage, Self.blockerFixed(blocker, from: old, to: new) else { return }
        await cancel()
    }

    /// The blocked card's "Download speech models": the voice download for this setup, then back to
    /// the choices, where the Before you start box shows its progress.
    func downloadVoiceInstead() async {
        app?.startVoiceDownload(mode: mode, voice: voice)
        await cancel()
    }

    /// The preferred language if its toolchain is installed (or detection hasn't finished),
    /// else the first installed one. A language that can't run would make Run useless.
    nonisolated static func resolvedLanguage(preferred: CodeLanguage, installed: [CodeLanguage]?) -> CodeLanguage {
        guard let installed, !installed.isEmpty, !installed.contains(preferred) else { return preferred }
        return installed[0]
    }

    /// Called when toolchain detection finishes after the screen opened.
    func toolchainsDetected(_ report: ToolchainReport) {
        guard stage == .choosing, !isDesign, !isSQL else { return }
        language = Self.resolvedLanguage(preferred: language, installed: report.runnable)
    }

    /// Opens the microphone level meter (voice mode's audio check), only when allowed. Never
    /// in practice.
    func checkMicrophone() async {
        guard kind != .practice, allowsAudioCheck, mode.hearsSpeech, let app else { return }
        await app.factories.openMicrophone(meter)
        // Opening it may have asked macOS for the microphone.
        app.refreshMicrophone()
    }

    // MARK: - The interviewer's notes

    /// The dossier while the inspector is open over the sheet.
    var inspectedDossier: ProblemDossier?

    /// Whether the sheet offers the interviewer's notes: a named question's Learn or Interview, where there is an interviewer.
    var offersNotes: Bool { !isRandom && !isDesign && codebase == nil && !isHelp && kind != .practice }

    func inspectDossier() async {
        guard let app else { return }
        do {
            inspectedDossier = try await app.loadDossier(id: entry.id)
        } catch {
            app.appProblem = error.localizedDescription
        }
    }

    // MARK: - Starting

    func start() async {
        if madeForHelp, helpFor == nil {
            stage = .failed("The page this help was for has been closed, so there is nothing to help with.")
            return
        }
        guard !isBusy, !isDiscarded else { return }
        // A key the provider refuses is found now, with one free request, and its row says so with the fix.
        if needsModels, await keyRefused() { return }
        guard !isDiscarded else { return }
        if run != nil {
            await app?.beginAssessmentRun(self)
            return
        }
        if let codebase {
            // Looked up again now: Start may come before the sheet's own lookup, and a random practice has its question here too.
            if kind == .practice, codebase.kept == nil, let app { codebase.kept = await app.keptCodebase(for: entry.id) }
            return startCodebase(codebase)
        }
        if kind == .practice { return await startPractice() }
        guard let app, !isBusy, !isDiscarded else { return }
        meter.stop()
        // The interview's own audio engine comes up next; a sample would talk over it.
        app.stopVoiceSample()
        stage = .loading
        preparation = nil
        preparationStarted = nil
        var dossier: ProblemDossier
        do {
            // Help is on the attempt's own problem, already loaded, in the round it teaches.
            if let attempt = helpFor {
                guard let round = attempt.helpDossier else {
                    stage = .failed("This question has no interviewer's notes yet, so help can't join it.")
                    return
                }
                dossier = round
                language = attempt.helpLanguage
            } else {
                dossier = try await app.loadDossier(id: entry.id)
            }
        } catch {
            guard case .loading = stage else { return }
            stage = .failed(Self.loadFailure(error))
            return
        }
        // The board: used when the question's page has `board`; without it nothing is drawn for the session.
        // Read before the guards below, so a Cancel during the read is still seen.
        let id = entry.id
        let board: BoardData? = await Task.detached { [repo = app.repo] in
            repo?.boardData(id: id)
        }.value
        guard !isDiscarded else { return abandon() }
        // Cancel on the Connecting card while the tests were fetched: that was the answer.
        guard case .loading = stage else { return }
        if dossier.isBuild, !isHelp {
            guard let round = dossier.buildRound(format: kind == .learn ? .implementation : buildFormat) else {
                stage = .failed("This question has no interviewer's notes yet, so it opens in Practice only.")
                return
            }
            dossier = round
        }
        // Help remembers only how to talk: the language and the rest are the practice's, not a choice made here.
        app.rememberChoices(language: isDesign || isSQL || isHelp ? app.settings.interview.language : language,
                            durationMinutes: isHelp ? app.settings.interview.durationMinutes : durationMinutes,
                            strictness: isHelp ? app.settings.interview.strictness : strictness,
                            teaching: offersTeachingStyle ? teaching : app.settings.interview.teaching, mode: mode, voice: voice)
        var setup = InterviewSetup(
            problem: dossier, language: language, durationMinutes: dossier.buildRound.map { $0.format.minutes } ?? durationMinutes, strictness: strictness, mode: mode,
            isRandom: isRandom, interviewerName: app.settings.interview.interviewerName,
            candidateName: app.settings.interview.candidateName, kind: kind,
            priorProblems: kind.speaksWithTeacher ? app.priorProblems(excluding: dossier.id) : [])
        setup.teaching = teachingToStart
        // A Codebase room draws on no board, as its Interview doesn't.
        setup.board = dossier.isCodebaseRound ? nil : board
        if let attempt = helpFor {
            // Read now, as Start is pressed: the code on screen, its runs and hints, and what History has of the question.
            setup.help = await app.helpSeed(for: attempt)
            guard !isDiscarded else { return abandon() }
            guard case .loading = stage else { return }
        }
        if setup.board == nil {
            Log.notice("\(id)'s page has no board data: nothing is drawn for this session", Log.interview)
        }
        // An undecided choice is written down now, so a key pasted later doesn't move what this person runs on.
        app.settleChoice()
        var settings = app.settings
        settings.voice = voice
        // On the plan, the plan's table fills every role for this session only.
        do {
            settings = try await app.sessionSettings(from: settings)
        } catch let error as PlanSessionError where error.failure != nil {
            // The plan said no: its own card, with its fix (sign in again, see options, use my own key), not a bare Try again.
            guard case .loading = stage, let failure = error.failure else { return }
            stage = .blocked(.plan(failure))
            return
        } catch {
            guard case .loading = stage else { return }
            stage = .failed(error.localizedDescription)
            return
        }
        guard !isDiscarded else { return abandon() }
        guard case .loading = stage else { return }
        var services = app.services(for: setup)
        // Help in a Codebase room: the room runs the tests and keeps the work log, as for its Interview; the session saves itself.
        if dossier.isCodebaseRound { services.runner = nil }
        let session = InterviewSession(setup: setup, settings: settings, services: services)
        self.session = session
        // Ask and Never leave the report (or Learn's summary) to the end screen; only Always
        // writes it as the session ends. One setting for both (amended).
        await session.setReportAtEnd(settings.reportAfterInterview == .always)
        stage = .preparing
        preparation = PreparationProgress(mode: mode)
        preparationStarted = Date()
        let states = session.stateUpdates()
        stateTask = Task { [weak self] in
            for await state in states { self?.preparation = state.preparation }
        }
        Log.notice("Preparing \(isRandom ? "a random interview" : entry.id)\(kind == .learn ? " to learn" : kind == .help ? " for help" : "") (\(Format.mode(mode)), \(language.displayName))", Log.interview)
        await session.prepare()
        guard !isDiscarded else { return abandon() }
        let state = await session.state
        preparation = state.preparation
        switch state.status {
        case .ready:
            let warnings = state.preparation.warnings
            if warnings.isEmpty {
                await begin()
            } else {
                for warning in warnings { Log.notice("Preparation warning: \(warning)", Log.interview) }
                stage = .ready(warnings: warnings)
            }
        case .blocked(let blocker):
            Log.notice("Preparation blocked: \(blocker.message)", Log.interview)
            stopObserving()
            // The session may just have asked for the microphone: readiness then sees the refusal,
            // and its card goes back to the choices once it's allowed.
            if blocker == .microphoneDenied { app.refreshMicrophone() }
            stage = .blocked(blocker)
        case .cancelled:
            stopObserving()
            stage = .choosing
        default:
            stopObserving()
            stage = .failed("Preparation ended unexpectedly.")
        }
    }

    /// Practice: read the dossier and open the practice room. Nothing to prepare, so nothing
    /// can block it: no key, no speech models, no microphone, no model call.
    private func startPractice() async {
        guard let app, !isBusy, !isDiscarded else { return }
        meter.stop()
        stage = .loading
        let dossier: ProblemDossier
        do {
            dossier = try await app.loadDossier(id: entry.id)
        } catch {
            guard case .loading = stage else { return }
            stage = .failed(Self.loadFailure(error))
            return
        }
        // Cancel on the Connecting card while the tests were fetched: that was the answer.
        guard case .loading = stage else { return }
        stage = .choosing
        guard !isDiscarded else { return }
        if !isSQL { app.settings.interview.language = language }
        // The room opens on the format chosen here, and the question's page remembers it.
        if isBuild { app.buildFormatChoice[entry.id] = buildFormat }
        if !isRandom { app.standOnQuestion(entry.id) }
        app.enterPractice(problem: dossier, language: language, isRandom: isRandom)
    }

    /// A Codebase question: its room, through the app's own Codebase start, with the sheet's choices.
    private func startCodebase(_ sheet: CodebaseStartModel) {
        guard let app else { return }
        // A practice kept on this question isn't thrown away by Start alone: the sheet asks first (its Resume card).
        if Self.asksBeforeStartingFresh(kind: kind, hasKept: sheet.kept != nil) {
            sheet.asksToDiscard = true
            return
        }
        sheet.kind = kind == .interview ? .interview : .practice
        sheet.mode = codebaseMode
        sheet.isRandom = isRandom
        if !isRandom { app.codebaseFormatChoice[entry.id] = sheet.format }
        if kind == .interview {
            // The voice picked on the sheet is the room's, as for every other interview.
            app.settings.voice = voice
            if !app.options.demo { app.settings.interview.mode = Self.rememberedMode(codebaseMode, over: app.settings.interview.mode) }
        }
        if kind == .interview {
            app.startCodebaseInterviewFromSheet(sheet)
        } else if sheet.format.withAI {
            app.startCodebaseFromSheet(sheet)
        } else {
            app.openCodebaseRoom(on: entry.id, format: sheet.format, model: .fast, sheet: sheet)
        }
    }

    /// Start over a practice kept on the question asks first: starting fresh throws the kept one away. An Interview leaves it be.
    nonisolated static func asksBeforeStartingFresh(kind: SessionKind, hasKept: Bool) -> Bool { kind == .practice && hasKept }

    /// What a Codebase Interview's two-way choice leaves remembered: Voice over a remembered "Text in, voice out" keeps it, since
    /// both talk aloud and the other interviews offer the third; anything else is the choice made.
    nonisolated static func rememberedMode(_ chosen: IOMode, over remembered: IOMode) -> IOMode {
        chosen == .voice && remembered != .text ? remembered : chosen
    }

    /// The roles whose models this session uses: the interviewer's (or the teacher's) and the report's, and a With AI format's
    /// assistant, with the thinker's model behind its Strong.
    var modelRoles: [ModelRole] {
        var roles: [ModelRole] = []
        if kind != .practice { roles += [speaksWithTeacher ? .teacher : .talker, .thinker, .report] }
        if let format = codebase?.format, format.withAI {
            roles.append(.assistant)
            if format.assistant?.strongOnRequest == true { roles.append(.thinker) }
        }
        return roles
    }

    /// Start's key check: true when the provider refused one of the person's own keys. The key's field then says so, and the
    /// sheet's "Before you start" shows the row with its fix in place of starting.
    private func keyRefused() async -> Bool {
        guard let app else { return false }
        isCheckingKey = true
        defer { isCheckingKey = false }
        let check = await app.checkKeysAtStart(roles: modelRoles)
        keyCheckNote = check.unreached.isEmpty ? nil
            : "Couldn't reach \(check.unreached.map(\.provider.displayName).sorted().joined(separator: " or ")) to check the key, so this starts without the check."
        return check.refused != nil
    }

    /// What Start says when the dossier can't be read. Not downloaded and offline says so on
    /// its own; anything else is the problem's.
    nonisolated static func loadFailure(_ error: Error) -> String {
        if case ProblemLibraryError.notDownloaded = error { return error.localizedDescription }
        return "The problem couldn't be loaded: \(error.localizedDescription)"
    }

    /// Start, after reading the warnings the preparation gave.
    func startAnyway() async {
        guard case .ready = stage, !isDiscarded else { return }
        await begin()
    }

    private func begin() async {
        guard let app, let session else { return }
        // The level meter's plain input tap must be closed before the interview's
        // voice-processing input opens.
        meter.stop()
        stage = .starting
        // A system design page's drawing is told to the engine before it starts, so the teacher's first turn sees it.
        if let attempt = helpFor, attempt.helpDesign != nil { session.setJoinBoard(attempt.helpHandover.boardPicture) }
        do {
            try await session.start()
        } catch {
            stopObserving()
            if isDiscarded { return abandon() }
            if case .blocked(let blocker) = await session.state.status {
                if blocker == .microphoneDenied { app.refreshMicrophone() }
                stage = .blocked(blocker)
            } else {
                stage = .failed(error.localizedDescription)
            }
            return
        }
        stopObserving()
        guard !isDiscarded else {
            // Started for a problem the user has already left: end it quietly and remove it,
            // rather than pulling them into a live room.
            Log.notice("Start finished after the setup was left; ending that interview", Log.interview)
            await Self.throwAway(session, store: app.store)
            self.session = nil
            return
        }
        if let attempt = helpFor {
            // The code on screen as the room opens, not the debounced copy the practice last heard.
            if let practice = attempt as? PracticeModel, practice.build == nil { _ = await practice.currentCode() }
            guard !isDiscarded, app.canEnterHelp(attempt) else {
                // The attempt is gone or finished since Start was pressed: no help room over nothing.
                Log.notice("Help started after its attempt had gone; ending that session", Log.interview)
                await Self.throwAway(session, store: app.store)
                self.session = nil
                stage = .choosing
                app.helpStart = nil
                return
            }
        }
        // A Codebase room keeps its own room: the teacher joins it at the right, as its Interview's interviewer does.
        if let practice = helpFor as? PracticeModel, practice.codebase != nil {
            self.session = nil
            stage = .choosing
            app.enterCodebaseHelp(session, over: practice)
            return
        }
        Log.notice("Interview started", Log.interview)
        let room = InterviewModel(
            session: session, initialState: await session.state, settings: app.settings, isDemo: app.options.demo,
            store: app.store, joining: helpFor.map { ($0, $0.helpHandover) })
        room.writeReportAgain = { [weak app] id in try await app?.writeReport(sessionID: id) }
        room.rememberLessonSpeed = { [weak app] speed in app?.settings.lessonSpeed = speed }
        room.codeReadTimeout = app.roomCodeReadTimeout
        self.session = nil
        stage = .choosing
        if let attempt = helpFor {
            app.enterHelp(room, over: attempt)
        } else {
            // The question's page goes under the room, so leaving it lands there; a random pick keeps its secret.
            if !isRandom { app.standOnQuestion(entry.id, design: isDesign) }
            app.enterRoom(room)
        }
    }

    /// Ends a session nobody will see and deletes what it saved.
    private static func throwAway(_ session: InterviewSession, store: SessionStore) async {
        await session.cancel()
        if let id = await session.state.directory?.lastPathComponent {
            try? store.delete(id: id)
        }
    }

    /// Stops preparing and returns to the choices.
    func cancel() async {
        let session = session
        self.session = nil
        stopObserving()
        await session?.cancel()
        stage = .choosing
        preparation = nil
        preparationStarted = nil
    }

    /// The blocker can be got around in text mode: make a new text session (mode is fixed per
    /// session; see docs/mac/modules/session.md § Preparation).
    func continueInTextMode() async {
        await cancel()
        mode = .text
        await start()
    }

    /// Called synchronously when another problem replaces this screen, before `discard()`
    /// runs, so a `start()` suspended at any await sees it when it resumes.
    func markDiscarded() {
        isDiscarded = true
    }

    /// The screen is going away (another problem was chosen): release the microphone and any
    /// half-prepared session.
    func discard() async {
        isDiscarded = true
        meter.stop()
        route.stop()
        if session != nil, stage != .starting { await cancel() }
    }

    /// `start()` resumed after the screen was left, before the room existed.
    private func abandon() {
        let session = session
        self.session = nil
        stopObserving()
        stage = .choosing
        if let session, let store = app?.store {
            Task { await Self.throwAway(session, store: store) }
        }
    }

    private func stopObserving() {
        stateTask?.cancel()
        stateTask = nil
    }
}

/// What an "again" carries onto the start sheet from the attempt it repeats: the session, the format, the
/// language, how it talked, the length, the strictness and a lesson's teaching style. The sheet still shows each, and any can be changed before Start.
struct StartPrefill: Equatable {
    var kind: SessionKind?
    var language: CodeLanguage?
    var mode: IOMode?
    var durationMinutes: Double?
    var strictness: Strictness?
    var teaching: TeachingStyle?
    var buildFormat: BuildFormat?
    var codebaseFormat: CodebaseFormat?

    init(kind: SessionKind? = nil, language: CodeLanguage? = nil, mode: IOMode? = nil, durationMinutes: Double? = nil,
         strictness: Strictness? = nil, teaching: TeachingStyle? = nil, buildFormat: BuildFormat? = nil, codebaseFormat: CodebaseFormat? = nil) {
        self.kind = kind
        self.language = language
        self.mode = mode
        self.durationMinutes = durationMinutes
        self.strictness = strictness
        self.teaching = teaching
        self.buildFormat = buildFormat
        self.codebaseFormat = codebaseFormat
    }

    /// An attempt's choices. Help ran over a practice, so it repeats as Practice; a practice's talk mode and length aren't choices
    /// it made, so they stay the person's last ones.
    init(record: SessionRecord) {
        let kind = record.kind == .help ? SessionKind.practice : record.kind
        self.init(kind: kind, language: record.language == .sql ? nil : record.language,
                  mode: kind == .practice ? nil : record.mode,
                  durationMinutes: kind == .interview ? record.durationMinutes : nil,
                  strictness: kind == .interview ? record.strictness : nil,
                  // A lesson from before there were two styles was Socratic.
                  teaching: kind == .learn ? record.teaching ?? .socratic : nil,
                  buildFormat: record.buildFormat, codebaseFormat: record.codebaseFormat)
    }

    /// A History row's choices: as its record's, with what the practice file adds. A Codebase Interview is kept as a Codebase
    /// attempt, and an attempt that switched language ends in the one it was finished in.
    init(entry: SessionHistoryEntry) {
        self.init(record: entry.record)
        guard let practice = entry.practice else { return }
        if entry.kind == .interview {
            kind = .interview
            mode = entry.record.mode
        }
        if let finished = practice.finalLanguage, finished != .sql { language = finished }
        buildFormat = practice.buildFormat ?? buildFormat
        codebaseFormat = practice.codebaseFormat ?? codebaseFormat
    }
}

/// The "Connecting…" card's three rows: the session's preparation steps
/// folded into what a person cares about, whatever the mode.
struct ConnectingRow: Equatable, Identifiable {
    enum Kind: String, CaseIterable {
        case speech, claude, runner

        var title: String {
            switch self {
            case .speech: "Speech models"
            case .claude: "Claude"
            case .runner: "Code runner"
            }
        }

        var steps: [PreparationProgress.StepKind] {
            switch self {
            case .speech: [.speechModels, .voice, .phrases, .microphone]
            case .claude: [.chatModels, .modelCheck, .connection, .promptCache]
            case .runner: [.runner]
            }
        }
    }

    enum State: Equatable {
        case pending, running, done, skipped(String), warning(String), failed(String)
    }

    var kind: Kind
    var state: State
    /// Who answers the session: "Claude", "Gemini", "OpenGrind plan". The models' row is named for it.
    var modelsName = "Claude"
    var id: Kind { kind }
    var title: String { kind == .claude ? modelsName : kind.title }

    /// The warning or failure text, if any.
    var reason: String? {
        switch state {
        case .warning(let why), .failed(let why): why
        default: nil
        }
    }

    /// The rows for a preparation in progress. A row whose steps don't apply to the mode
    /// (speech in text mode) says so instead of disappearing, so the card's shape is stable.
    static func rows(for progress: PreparationProgress, modelsName: String = "Claude") -> [ConnectingRow] {
        Kind.allCases.map { kind in
            let states = kind.steps.compactMap { progress[$0] }
            return ConnectingRow(kind: kind, state: combined(states, kind: kind), modelsName: modelsName)
        }
    }

    /// Where the connecting has got, for the loading orb's second line: "Step 2 of 3 · Claude", counting the rows that apply, at the
    /// first one still running. Nil when none is running.
    static func stepLine(_ rows: [ConnectingRow]) -> String? {
        let applying = rows.filter { if case .skipped = $0.state { false } else { true } }
        guard let at = applying.firstIndex(where: { $0.state == .running }) else { return nil }
        return "Step \(at + 1) of \(applying.count) · \(applying[at].title)"
    }

    /// How long the speech row runs before its parts and its clock show: a fast computer is done before then and sees no change.
    static let partsAfter: TimeInterval = 2

    /// Whether `row` shows its parts and its clock, `elapsed` seconds into the preparation. Only the speech row has parts, and only
    /// while it runs: loading the models can take a minute on a slow computer, and a lone spinner that long looks stuck.
    static func showsParts(_ row: ConnectingRow, elapsed: TimeInterval) -> Bool {
        row.kind == .speech && row.state == .running && elapsed >= partsAfter
    }

    /// The speech row's parts, in order, each with its own state: the steps that apply to the mode, skipped ones left out.
    static func speechParts(for progress: PreparationProgress) -> [ConnectingPart] {
        Kind.speech.steps.compactMap { step in
            guard let state = progress[step] else { return nil }
            if case .skipped = state { return nil }
            var percent: Int?
            if case .running(let fraction?) = state, fraction > 0 { percent = Int((min(fraction, 1) * 100).rounded(.down)) }
            return ConnectingPart(step: step, state: combined([state], kind: .speech), percent: percent)
        }
    }

    /// "0:07", "1:15": the clock beside the speech row.
    static func elapsedText(_ seconds: TimeInterval) -> String {
        let whole = max(0, Int(seconds))
        return "\(whole / 60):" + String(format: "%02d", whole % 60)
    }

    private static func combined(_ states: [PreparationProgress.StepState], kind: Kind) -> State {
        if states.isEmpty { return .skipped(kind == .speech ? "Not needed in text mode" : "Not needed") }
        for state in states { if case .failed(let why) = state { return .failed(why) } }
        if states.contains(where: { if case .running = $0 { true } else { false } }) { return .running }
        if states.contains(.pending) {
            return states.allSatisfy { $0 == .pending } ? .pending : .running
        }
        for state in states { if case .warning(let why) = state { return .warning(why) } }
        if states.allSatisfy({ if case .skipped = $0 { true } else { false } }), case .skipped(let why) = states[0] {
            return .skipped(why)
        }
        return .done
    }
}

/// One part of the speech row, listed under it while it loads.
struct ConnectingPart: Equatable, Identifiable {
    var step: PreparationProgress.StepKind
    var state: ConnectingRow.State
    /// How far a counted part has got (the models loaded, the stock lines rendered), while it runs.
    var percent: Int?
    var id: PreparationProgress.StepKind { step }

    var title: String {
        switch step {
        case .speechModels: "Loading the speech models"
        case .voice: "Warming up the voice"
        case .phrases: "Preparing the usual lines"
        case .microphone: "Microphone access"
        default: step.title
        }
    }
}
