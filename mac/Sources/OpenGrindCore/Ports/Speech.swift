import Foundation

// MARK: - Ears

/// Turns microphone audio into turn-taking events. OpenGrindAudio implements it with voice
/// processing IO + Silero VAD + Parakeet EOU (streaming) + Parakeet TDT (re-decode) +
/// Smart Turn. A file-fed implementation drives headless tests.
///
/// Time values are seconds on the engine's clock (`InterviewClock.now`).
public protocol SpeechInput: AnyObject, Sendable {
    var events: AsyncStream<SpeechInputEvent> { get }
    func start() async throws
    func stop() async
    /// The engine has consumed the current turn; start a fresh turn buffer.
    func commitTurn() async
    /// Lets the input raise its thresholds while the interviewer is talking (echo leakage). The
    /// engine says so only when echo can reach the microphone: never on headphones.
    func setInterviewerSpeaking(_ speaking: Bool) async
    /// Bias recognition toward these terms (identifiers from the code, algorithm names).
    func setVocabulary(_ terms: [String]) async
    /// Push-to-talk released, or muted mid-turn: speech in progress ends now, without waiting
    /// for a pause, and its turn is analysed as at any pause. Speech after it is no part of that
    /// turn until the next `commitTurn`; it is reported only as speech started.
    func endSpeech() async
    /// Whether `start()` begins with a room measurement that ends in `roomMeasured`. The engine
    /// holds the first line until it does, since the interviewer's voice would end it early.
    var measuresRoom: Bool { get }
}

extension SpeechInput {
    public func endSpeech() async {}
    public var measuresRoom: Bool { false }
}

public enum SpeechInputEvent: Sendable, Equatable, Codable {
    /// Voice activity confirmed (debounced onset).
    case speechStarted(at: TimeInterval)
    /// Streaming transcript of the current turn so far (cumulative, not a delta).
    case partial(text: String, at: TimeInterval)
    /// Voice activity stopped; `at` is when the silence began.
    case paused(at: TimeInterval)
    /// Speech resumed after a pause, inside the same turn.
    case resumed(at: TimeInterval)
    /// Probability (0…1) that the candidate has finished their turn, computed at a pause
    /// from the raw audio (Smart Turn) and the streaming decoder's end-of-utterance signal.
    case turnScore(probability: Double, at: TimeInterval)
    /// Accurate transcript of the whole current turn (re-decoded), up to `end`.
    case transcript(text: String, start: TimeInterval, end: TimeInterval)
    /// Mic level 0…1 for the UI meter (throttled).
    case level(Float)
    /// The input failed or the device changed; `message` is for the user.
    case problem(message: String)
    /// How voice-like the current turn's audio was, sent just before each `transcript`, so the
    /// engine can tell a noise the recogniser turned into a word from a short answer.
    case evidence(SpeechEvidence)
    /// The room's background level, measured when listening began (or why it wasn't).
    case roomMeasured(RoomMeasurement)
}

// MARK: - Mouth

/// Speaks interviewer lines. OpenGrindAudio implements it with streaming TTS + a phrase cache
/// on the same audio engine as the microphone (so echo cancellation has its reference).
public protocol SpeechOutput: AnyObject, Sendable {
    var events: AsyncStream<PlaybackEvent> { get }
    /// Pre-render lines that will likely be said (backchannels, stock lines, dossier hints).
    func prepare(phrases: [String]) async
    /// Start speaking. Text arrives as sentence-sized chunks while the talker streams;
    /// the chunk stream finishes when the line is complete.
    func speak(id: UUID, chunks: AsyncStream<String>) async
    /// Stop the current line (or a specific one) with a short fade. Emits `.finished` with
    /// what was actually heard.
    func stop(id: UUID?) async
    /// The pace from the next sentence not yet scheduled: `rate` times the voice's own, with `sentencePause` seconds more
    /// between sentences. A mouth with no pace of its own ignores it.
    func setPace(rate: Double, sentencePause: TimeInterval) async
}

extension SpeechOutput {
    public func setPace(rate: Double, sentencePause: TimeInterval) async {}
}

public enum PlaybackEvent: Sendable, Equatable, Codable {
    /// First audio sample of this line reached the speaker.
    case started(id: UUID, at: TimeInterval)
    /// Text heard so far (best estimate from sample position and per-chunk timings).
    case progress(id: UUID, heardText: String, at: TimeInterval)
    /// Line ended. `completed` is false if it was stopped early.
    case finished(id: UUID, heardText: String, completed: Bool, at: TimeInterval)
}

/// Output routing, which changes how aggressive barge-in can be.
public enum OutputRoute: String, Sendable, Codable {
    case speakers, headphones, unknown
}

// MARK: - Code runner

public protocol CodeRunner: Sendable {
    /// Languages whose toolchain is installed on this Mac.
    func availableLanguages() async -> [CodeLanguage]
    /// Run `code` against `tests` using the dossier's signature and compare mode.
    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult
    /// Run a project of several files the same way.
    func run(project: BuildProject, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult
    /// Run an app task's test files in its framework (`framework` is its word in `formats/stacks.json`): `files` is the whole project,
    /// `tests` the test files to run. Never throws: what stopped it is in the report.
    func run(app files: [String: String], framework: String, tests: [String]) async -> AppReport
    /// Whether `compare` accepts `actual` for `expected` on `args`, judged as a run judges one test (a custom test's answer against
    /// the reference's, `CustomTestRun`).
    func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], compare: CompareMode) async -> Bool
}

extension CodeRunner {
    /// Runners that compile nothing, the test doubles, only look at the entry file.
    public func run(project: BuildProject, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        await run(code: project.files[project.entry] ?? "", language: project.language, dossier: dossier, tests: tests)
    }

    /// Runners with no frameworks run no app.
    public func run(app files: [String: String], framework: String, tests: [String]) async -> AppReport {
        .unavailable("This runner has no framework runs.")
    }

    /// Runners with no comparator of their own, the test doubles, accept only an equal answer.
    public func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], compare: CompareMode) async -> Bool {
        actual == expected
    }
}

// MARK: - Clock

/// Monotonic seconds since the interview started. Injected so tests can drive time.
public protocol InterviewClock: Sendable {
    var now: TimeInterval { get }
    /// Suspend until `now >= deadline` (manual clocks resume when advanced).
    func sleep(until deadline: TimeInterval) async throws
}

public final class SystemClock: InterviewClock, @unchecked Sendable {
    private let origin: ContinuousClock.Instant
    public init() { origin = ContinuousClock.now }
    public var now: TimeInterval {
        let d = ContinuousClock.now - origin
        return Double(d.components.seconds) + Double(d.components.attoseconds) / 1e18
    }
    public func sleep(until deadline: TimeInterval) async throws {
        let wait = deadline - now
        if wait > 0 { try await Task.sleep(for: .milliseconds(Int(wait * 1000))) }
    }
}
