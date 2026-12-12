import Foundation
import OpenGrindAudio
import OpenGrindCore

/// Where an `InterviewSession` is in its life.
public enum SessionStatus: Sendable, Hashable {
    /// Made, not prepared.
    case created
    /// `prepare()` is running; `SessionState.preparation` has the steps.
    case preparing
    /// Prepared; `start()` will begin at once. Warnings, if any, are in `preparation.warnings`.
    case ready
    /// Preparation found something the user has to fix first (`SessionBlocker`). `prepare()`
    /// can be called again once it is fixed.
    case blocked(SessionBlocker)
    /// The interview is on.
    case running
    /// The interview has ended; saving and writing the report.
    case finishing
    case finished(SessionResult)
    /// Given up before it started (`cancel()`).
    case cancelled
}

/// Something that stops an interview from starting, in words the setup screen can show, with
/// whether switching to text mode would get around it.
public enum SessionBlocker: Error, Sendable, Hashable, LocalizedError {
    /// No key for a chosen provider in the Keychain or the environment. The message speaks to the
    /// app; the command line says how to set it there (`commandLineMessage`).
    case missingAPIKey(APIKeyAccount)
    /// The API rejected the key (401/403 while priming the cache).
    case apiKeyRejected(String)
    /// The model settings can't work: a bad local server URL, no local model name, a Keychain
    /// that won't open.
    case modelConfiguration(String)
    /// Speech models a voice interview needs aren't downloaded yet.
    case speechModelsMissing([ModelManager.Model])
    /// Required speech models are on disk but failed to load.
    case speechModelsFailed([String])
    /// A voice mode was chosen but the session has no `SpeechStack`.
    case speechUnavailable
    /// Microphone access was refused (voice mode).
    case microphoneDenied
    /// Something unexpected: prompt templates missing from the bundle, a file that can't be written.
    case setupFailed(String)
    /// A chosen model isn't in its provider's list for this key, or the list refused the key
    /// (`ModelAvailabilityChecker`). The setup screen offers a model switcher per role.
    case modelsUnavailable([ModelProblem])
    /// The plan refused while the session was being prepared (`formats/plan.yaml`): signed out, nothing left, an old app, this
    /// account. Its words and its fix are the plan's own (`PlanFailure.sentences`), never a key's.
    case plan(PlanFailure)

    public var message: String {
        switch self {
        case .missingAPIKey(let account):
            "No \(account.displayName). Add it in Settings → Keys, or use a model server on this Mac in Settings → Models."
        case .apiKeyRejected(let detail):
            "The Claude API rejected the key (\(detail)). Check it in Settings."
        case .modelConfiguration(let detail):
            detail
        case .speechModelsMissing(let models):
            "Speech models still to download: \(models.map(\.displayName).joined(separator: ", ")). Text mode works meanwhile."
        case .speechModelsFailed(let reasons):
            "Speech models failed to load: \(reasons.joined(separator: "; "))."
        case .speechUnavailable:
            "Speech isn't available in this session."
        case .microphoneDenied:
            "OpenGrind isn't allowed to use the microphone. Allow it in System Settings → Privacy & Security → Microphone, or use a typed mode."
        case .setupFailed(let detail):
            detail
        case .modelsUnavailable(let problems):
            problems.map(\.message).joined(separator: " ")
        case .plan(let failure):
            failure.line
        }
    }

    /// `message`, naming the OpenGrind plan as the other way out of a missing or refused key when the app offers it.
    public func message(offersPlan: Bool) -> String {
        guard offersPlan else { return message }
        switch self {
        case .missingAPIKey(let account):
            return "No \(account.displayName). Add it in Settings → Keys, or use the OpenGrind plan, which needs no key."
        case .apiKeyRejected(let detail):
            return "The Claude API rejected the key (\(detail)). Check it in Settings → Keys, or use the OpenGrind plan."
        default:
            return message
        }
    }

    public var errorDescription: String? { message }

    /// `message` for the command line, where a key is set differently.
    public var commandLineMessage: String {
        guard case .missingAPIKey(let account) = self else { return message }
        let name = account == .anthropic ? "" : " \(account.rawValue)"
        return "No \(account.displayName). Set \(account.environmentVariable), or store it with `opengrind keys set\(name)`."
    }

    /// Whether the same interview in `.text` mode would get past this (offer "Continue in text mode").
    public var textModeWouldHelp: Bool {
        switch self {
        case .speechModelsMissing, .speechModelsFailed, .speechUnavailable, .microphoneDenied: true
        case .missingAPIKey, .apiKeyRejected, .modelConfiguration, .setupFailed, .modelsUnavailable, .plan: false
        }
    }
}

/// The preparation checklist, for the "Connecting…" state.
public struct PreparationProgress: Sendable, Hashable {
    public enum StepKind: String, Sendable, Hashable, CaseIterable {
        /// Building the chat models: keys and provider settings.
        case chatModels
        /// Opening the TLS + HTTP/2 connection to the Claude API.
        case connection
        /// Writing the talker's frozen prompt into the prompt cache.
        case promptCache
        /// Loading (never downloading) the speech recognition and turn models.
        case speechModels
        /// Loading and warming the interviewer's voice.
        case voice
        /// Pre-rendering stock lines, clarification answers and hints.
        case phrases
        /// Checking the language's toolchain and warming the runner.
        case runner
        /// Microphone permission.
        case microphone
        /// Each chosen model is in its provider's list for this key.
        case modelCheck

        public var title: String {
            switch self {
            case .chatModels: "Language models"
            case .connection: "Connecting to the talker's server"
            case .promptCache: "Priming the prompt cache"
            case .speechModels: "Loading speech models"
            case .voice: "Warming up the voice"
            case .phrases: "Rendering stock lines"
            case .runner: "Preparing the code runner"
            case .microphone: "Microphone access"
            case .modelCheck: "Checking the models"
            }
        }
    }

    public enum StepState: Sendable, Hashable {
        case pending
        /// `fraction` is nil when unknown.
        case running(fraction: Double?)
        case done(String?)
        /// Not needed in this setup (e.g. no connection to warm for a local talker).
        case skipped(String)
        /// Finished with a problem the interview can live with.
        case warning(String)
        /// Finished with a problem that blocks the interview (see `SessionStatus.blocked`).
        case failed(String)

        public var isFinished: Bool {
            switch self {
            case .pending, .running: false
            case .done, .skipped, .warning, .failed: true
            }
        }
    }

    public struct Step: Sendable, Hashable, Identifiable {
        public var kind: StepKind
        public var state: StepState
        public var id: StepKind { kind }
        public var title: String { kind.title }
    }

    public var steps: [Step]

    /// The steps that apply to `mode`.
    public init(mode: IOMode) {
        var kinds: [StepKind] = [.chatModels, .modelCheck, .connection, .promptCache]
        // Ears need their models; a mouth needs its voice and its lines. Talk and read has the ears only.
        if mode.hearsSpeech { kinds.append(.speechModels) }
        if mode.speaksAloud { kinds += [.voice, .phrases] }
        kinds.append(.runner)
        if mode.hearsSpeech { kinds.append(.microphone) }
        steps = kinds.map { Step(kind: $0, state: .pending) }
    }

    public subscript(kind: StepKind) -> StepState? {
        get { steps.first { $0.kind == kind }?.state }
        set {
            guard let newValue, let index = steps.firstIndex(where: { $0.kind == kind }) else { return }
            steps[index].state = newValue
        }
    }

    /// 0…1 across all steps, counting a running step's own fraction when known.
    public var fraction: Double {
        guard !steps.isEmpty else { return 1 }
        let total = steps.reduce(0.0) { sum, step in
            switch step.state {
            case .pending: sum
            case .running(let fraction): sum + (fraction ?? 0) * 0.9
            case .done, .skipped, .warning, .failed: sum + 1
            }
        }
        return total / Double(steps.count)
    }

    public var isFinished: Bool { steps.allSatisfy(\.state.isFinished) }

    /// Problems the interview can live with, for a note under the Start button.
    public var warnings: [String] {
        steps.compactMap { if case .warning(let message) = $0.state { "\($0.title): \(message)" } else { nil } }
    }
}

/// Everything the UI observes about a session except the engine's snapshots.
public struct SessionState: Sendable, Hashable {
    public var status: SessionStatus
    public var preparation: PreparationProgress
    /// The problem as the room may show it (identity hidden in a random interview until finished).
    public var problem: ProblemPresentation
    public var isMicrophoneMuted: Bool
    /// The microphone is muted and the candidate was heard talking in the last few seconds: the
    /// room says "You're muted".
    public var isTalkingWhileMuted = false
    /// Push-to-talk's key, when this interview listens only while it is held (voice mode).
    public var talkKey: TalkKey? = nil
    /// The talk key or the room's hold button is down.
    public var isTalkHeld = false
    /// The TTS engine and voice in use ("pocket/alba"); nil in text mode or before preparation.
    public var voice: String?
    /// Why the voice isn't the one in Settings, if it isn't.
    public var voiceFallbackReason: String?
    /// Where the session is being saved, once started.
    public var directory: URL?
    /// Problems saving files; the interview goes on regardless.
    public var saveProblems: [String]
    /// What writing the report is expected to cost with the report model in use; set once the
    /// interview has ended and its report input is known.
    public var reportEstimate: ReportCostEstimate? = nil
}

/// What an interview produced.
public struct SessionResult: Sendable, Hashable {
    public var problem: SessionProblem
    /// Where it was saved; nil when the session had no store.
    public var directory: SessionDirectory?
    public var outcome: SessionOutcome
    public var report: Report?
    /// Learn's summary, in place of a report.
    public var summary: LearnSummary? = nil
    public var transcript: [TranscriptEntry]
    public var finalCode: String?
    public var lastRun: RunResult?

    /// Takes in a report or summary just written, with what the outcome keeps of it.
    mutating func apply(_ writeUp: WriteUp) {
        switch writeUp {
        case .report(let report):
            self.report = report
            outcome.overall = report.overall
        case .summary(let summary):
            self.summary = summary
            outcome.pattern = summary.patternName
        }
    }
}

/// What a session ends with: an interview's report, or Learn's summary.
public enum WriteUp: Sendable, Hashable {
    case report(Report)
    case summary(LearnSummary)
}

public enum SessionError: Error, Sendable, Hashable, LocalizedError {
    /// `start()` needs a prepared session; the status says why it isn't.
    case notReady(SessionBlocker?)
    case alreadyStarted
    /// `end()` before `start()`.
    case notStarted
    /// The interview couldn't be set up (audio engine, prompt templates).
    case startFailed(String)
    /// `retryReport()` with nothing to write it from.
    case noReportInput
    /// The report model failed.
    case reportFailed(String)
    /// `switchModel` on a session whose models were supplied without a way to make others.
    case cannotSwitchModel

    public var errorDescription: String? {
        switch self {
        case .notReady(let blocker): blocker?.message ?? "The interview isn't prepared."
        case .alreadyStarted: "The interview has already started."
        case .notStarted: "The interview hasn't started."
        case .startFailed(let detail): "The interview couldn't start: \(detail)"
        case .noReportInput: "There is nothing to write a report from."
        case .reportFailed(let detail): "The report couldn't be written: \(detail)"
        case .cannotSwitchModel: "This session can't switch models."
        }
    }
}
