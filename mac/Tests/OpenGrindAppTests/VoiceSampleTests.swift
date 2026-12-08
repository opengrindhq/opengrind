import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// "Play sample": the player's states, driven by a fake voice through the silent mouth.
@Suite("Voice sample", .serialized)
@MainActor
struct VoiceSampleTests {
    @Test func theLineIsTheEnginesOwnIntroWithTheInterviewersName() {
        #expect(VoiceSamplePlayer.sentences(interviewer: "Sam").first == "Hi, I'm Sam, thanks for joining.")
        #expect(VoiceSamplePlayer.sentences(interviewer: "  Priya ").first == "Hi, I'm Priya, thanks for joining.")
        // Without a name it is exactly the line the engine says when the talker can't write one.
        #expect(VoiceSamplePlayer.sentences(interviewer: " ").joined(separator: " ") == StockLines().introFallback)
    }

    @Test(.timeLimit(.minutes(10)))
    func itLoadsThenPlaysThenGoesBackToIdle() async throws {
        let rig = Rig(secondsPerSentence: 0.4, held: true)
        let voice = VoiceSettings()
        rig.player.toggle(voice, interviewer: "Sam")
        #expect(rig.player.phase == .loading, "loading starts at the press")
        #expect(rig.player.phase(for: voice) == .loading)
        #expect(rig.player.phase(for: Self.kokoro) == .idle, "another voice's button stays idle")
        try await Task.sleep(for: .milliseconds(100))  // quiet: still loading while the voice warms
        #expect(rig.player.phase == .loading, "still loading while the voice warms")
        await rig.voiceGate.open()
        try await eventually { rig.player.phase == .playing }
        // The second sentence is held back, so "playing" can't come and go between two looks on a busy Mac.
        await rig.hold.open()
        try await eventually { rig.player.phase == .idle }
        #expect(rig.player.current == nil)
        #expect(rig.player.note == nil)
        #expect(rig.tts.spoken == VoiceSamplePlayer.sentences(interviewer: "Sam"))
        #expect(rig.closes.value == 1, "the audio engine is let go when the line ends")
    }

    @Test(.timeLimit(.minutes(10)))
    func pressingAgainWhilePlayingStopsIt() async throws {
        // Held after the first sentence: on a busy Mac the second could otherwise start before the press is seen.
        let rig = Rig(secondsPerSentence: 2, openVoice: true, held: true)
        let voice = VoiceSettings()
        rig.player.toggle(voice, interviewer: "Sam")
        try await eventually { rig.player.phase == .playing }
        rig.player.toggle(voice, interviewer: "Sam")
        #expect(rig.player.phase == .idle)
        #expect(rig.player.current == nil)
        try await eventually { rig.closes.value == 1 }
        try await Task.sleep(for: .milliseconds(200))  // quiet: the stopped line's end doesn't bring it back
        #expect(rig.player.phase == .idle, "the stopped line's end doesn't bring it back")
        #expect(rig.tts.spoken.count == 1, "nothing more is synthesised")
    }

    @Test(.timeLimit(.minutes(10)))
    func pressingAgainWhileLoadingCancelsAndTheLateVoiceIsIgnored() async throws {
        let rig = Rig(secondsPerSentence: 0.2)
        let voice = VoiceSettings()
        rig.player.toggle(voice, interviewer: "Sam")
        #expect(rig.player.phase == .loading)
        rig.player.toggle(voice, interviewer: "Sam")
        #expect(rig.player.phase == .idle)
        await rig.voiceGate.open()
        try await Task.sleep(for: .milliseconds(300))  // quiet: no output is opened for a cancelled sample
        #expect(rig.player.phase == .idle)
        #expect(rig.outputsMade.value == 0, "no output is opened for a cancelled sample")
        #expect(rig.tts.spoken.isEmpty)
    }

    @Test(.timeLimit(.minutes(10)))
    func aNewSampleReplacesTheOnePlaying() async throws {
        let rig = Rig(secondsPerSentence: 2, openVoice: true)
        rig.player.toggle(VoiceSettings(), interviewer: "Sam")
        try await eventually { rig.player.phase == .playing }
        rig.player.toggle(Self.kokoro, interviewer: "Sam")
        #expect(rig.player.current == Self.kokoro, "pressing another voice's button plays that voice")
        #expect(rig.player.phase(for: VoiceSettings()) == .idle)
        try await eventually { rig.closes.value >= 1 }
        try await eventually { rig.player.phase == .playing }
        rig.player.stop()
    }

    @Test(.timeLimit(.minutes(10)))
    func aVoiceThatIsntDownloadedPlaysInTheSystemVoiceAndSaysSo() async throws {
        let rig = Rig(secondsPerSentence: 0.1, openVoice: true, fallback: (reason: "PocketTTS isn't downloaded yet; using the system voice.", missing: .pocketTTS))
        let voice = VoiceSettings()
        rig.player.toggle(voice, interviewer: "Sam")
        try await eventually { rig.player.phase == .playing || rig.tts.spoken.count == 3 }
        try await eventually { rig.player.phase == .idle }
        #expect(rig.player.note(for: voice) == "PocketTTS isn't downloaded yet, so this is the built-in system voice, which sounds flat and robotic, as an interview would be.")
        #expect(rig.player.note(for: Self.kokoro) == nil)
        #expect(rig.tts.spoken.count == 3, "it still plays")
    }

    @Test(.timeLimit(.minutes(10)))
    func aVoiceThatFailedToLoadSaysWhy() async throws {
        let rig = Rig(secondsPerSentence: 0.05, openVoice: true, fallback: (reason: "PocketTTS didn't load (boom); using the system voice.", missing: nil))
        rig.player.toggle(VoiceSettings(), interviewer: "Sam")
        try await eventually { rig.player.phase == .idle && rig.tts.spoken.count == 3 }
        #expect(rig.player.note == "PocketTTS didn't load (boom); using the system voice.")
    }

    @Test(.timeLimit(.minutes(10)))
    func noAudioOutputEndsInANoteNotASpinner() async throws {
        let rig = Rig(secondsPerSentence: 0.05, openVoice: true, outputFails: true)
        rig.player.toggle(VoiceSettings(), interviewer: "Sam")
        try await eventually { rig.player.phase == .idle }
        #expect(rig.player.note?.hasPrefix("The sample couldn't play") == true)
    }

    @Test(.timeLimit(.minutes(10)))
    func anEngineThatSaysNothingIsReported() async throws {
        let rig = Rig(secondsPerSentence: 0.05, openVoice: true, engineFails: true)
        rig.player.toggle(VoiceSettings(), interviewer: "Sam")
        try await eventually { rig.player.phase == .idle && rig.player.note != nil }
        #expect(rig.player.note == "The sample made no sound.")
        #expect(rig.closes.value == 1)
    }

    /// The demo's player never makes a sound, but goes through every state for the tour.
    @Test(.timeLimit(.minutes(10)))
    func theDemoPlayerIsSilentButShowsEveryState() async throws {
        let player = VoiceSamplePlayer.silent()
        #expect(player.notice == "The demo makes no sound.")
        player.toggle(VoiceSettings(), interviewer: "Sam")
        #expect(player.phase == .loading)
        try await eventually { player.phase == .playing }
        player.stop()
        #expect(player.phase == .idle)
    }

    /// Entering a room stops a sample and refuses new ones until the room closes.
    @Test(.timeLimit(.minutes(10)))
    func samplesWaitWhileAnInterviewIsOpen() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        #expect(app.canPlayVoiceSample)
        app.voiceSample.toggle(VoiceSettings(), interviewer: "Sam")
        #expect(app.voiceSample.phase == .loading)
        let (room, _) = try await RoomFixtures.startedRoom()
        defer { room.close() }
        app.enterRoom(room)
        #expect(app.voiceSample.phase == .idle)
        #expect(!app.canPlayVoiceSample)
    }

    static let kokoro: VoiceSettings = {
        var voice = VoiceSettings()
        voice.engine = .kokoro
        return voice
    }()
}

// MARK: - Fakes

/// A fake voice and a silent mouth, with what happened counted.
@MainActor
private final class Rig {
    let tts: FakeTTS
    let voiceGate = Gate()
    /// With `held`, every sentence after the first waits for this, so the sample stays playing until the test lets it go on.
    let hold = Gate()
    let closes = Count()
    let outputsMade = Count()
    let player: VoiceSamplePlayer

    init(
        secondsPerSentence: Double, openVoice: Bool = false,
        fallback: (reason: String, missing: ModelManager.Model?)? = nil,
        outputFails: Bool = false, engineFails: Bool = false, held: Bool = false
    ) {
        let tts = FakeTTS(secondsPerSentence: secondsPerSentence, fails: engineFails, hold: held ? hold : nil)
        self.tts = tts
        let gate = voiceGate
        let closes = closes
        let outputsMade = outputsMade
        player = VoiceSamplePlayer(backend: .init(
            voice: { settings in
                await gate.wait()
                return VoiceChoice(engine: tts, requested: settings.engine, fallbackReason: fallback?.reason, missingModel: fallback?.missing)
            },
            makeOutput: { engine in
                if outputFails { throw SampleTestError.noDevice }
                outputsMade.add()
                return VoiceSampleOutput(output: SilentSpeechOutput(engine: engine)) { closes.add() }
            }))
        if openVoice { Task { await gate.open() } }
    }
}

private final class Count: Sendable {
    private let count = Mutex(0)
    func add() { count.withLock { $0 += 1 } }
    var value: Int { count.withLock { $0 } }
}

private enum SampleTestError: Error, LocalizedError {
    case noDevice
    var errorDescription: String? { "no output device" }
}

/// Suspends callers until opened; open for good after that.
private actor Gate {
    private var isOpen = false
    private var waiters: [CheckedContinuation<Void, Never>] = []

    func wait() async {
        if isOpen { return }
        await withCheckedContinuation { waiters.append($0) }
    }

    func open() {
        isOpen = true
        for waiter in waiters { waiter.resume() }
        waiters = []
    }
}

/// A TTS engine that "says" each sentence as `secondsPerSentence` of quiet noise, or fails.
private final class FakeTTS: TTSEngine, Sendable {
    let engineID = "fake"
    let voiceID = "fake"
    let sampleRate = 24_000.0
    let secondsPerSentence: Double
    let fails: Bool
    let hold: Gate?
    private let log = Mutex<[String]>([])
    private let asked = Mutex(0)

    init(secondsPerSentence: Double, fails: Bool, hold: Gate? = nil) {
        self.secondsPerSentence = secondsPerSentence
        self.fails = fails
        self.hold = hold
    }

    var spoken: [String] { log.withLock { $0 } }

    func prepare() async throws {}

    func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error> {
        let fails = fails
        // A held sentence counts as spoken once it is let go, so a sample stopped while it waits has spoken only the first.
        let held = hold != nil && asked.withLock { $0 += 1; return $0 > 1 }
        if !fails, !held { log.withLock { $0.append(text) } }
        let count = Int(secondsPerSentence * sampleRate)
        let hold = held ? hold : nil
        return AsyncThrowingStream { continuation in
            if fails {
                continuation.finish(throwing: SampleTestError.noDevice)
            } else if let hold {
                Task {
                    await hold.wait()
                    self.log.withLock { $0.append(text) }
                    continuation.yield([Float](repeating: 0.1, count: count))
                    continuation.finish()
                }
            } else {
                continuation.yield([Float](repeating: 0.1, count: count))
                continuation.finish()
            }
        }
    }
}
