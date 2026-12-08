import Foundation
import Observation
import OpenGrindAudio
import OpenGrindSession
import Synchronization

/// Microphone permission as voice mode handles it: ask once if undecided, otherwise say where
/// to change it. Shared by the level meter and the voice recorder.
enum MicrophonePermission {
    static let deniedMessage = "OpenGrind isn't allowed to use the microphone. Allow it in System Settings → Privacy & Security → Microphone."
    static let refusedMessage = "Microphone access was refused."

    /// Nil when the microphone may be used; otherwise what to tell the user.
    static func problem(
        authorization: MicrophoneAuthorization = SpeechStack.microphoneAuthorization,
        request: () async -> Bool = { await SpeechStack.requestMicrophoneAccess() }
    ) async -> String? {
        switch authorization {
        case .authorized: nil
        case .notDetermined: await request() ? nil : refusedMessage
        case .denied, .restricted: deniedMessage
        }
    }
}

/// Where a recording's samples come from: the microphone, or a stand-in in tests and the demo.
@MainActor
protocol VoiceRecordingInput: AnyObject {
    /// Starts delivering mono blocks and their sample rate, on any thread. `onProblem` is called
    /// (on any thread) if the input stops for good after it started.
    func start(
        _ receive: @escaping @Sendable (_ block: [Float], _ sampleRate: Double) -> Void,
        onProblem: @escaping @Sendable (_ message: String) -> Void
    ) async throws
    func stop()
}

/// "Record" in Add a voice: up to 10 s from the microphone, with a live level and a countdown,
/// then checked for what cloning needs (`VoiceClip`).
///
/// idle → asking (permission) → recording → recorded, or failed with a reason (refused, no
/// microphone, too short, silent, too quiet). A recording that failed the check is kept, so it
/// can be played back to hear what went wrong. Recording stops by itself at 10 s, the most the
/// voice encoder hears.
///
/// The microphone opens only in `record()`, which only the Record button calls, and closes on
/// `stop()`, `discard()` or the 10 s limit. Like the level meter it is a plain input tap, not
/// the interview's `AudioIO`: voice processing's noise suppression and gain control would be
/// cloned along with the voice.
@MainActor @Observable
final class VoiceRecorder {
    enum Phase: Equatable { case idle, asking, recording, recorded, failed }

    struct Environment {
        var authorization: () -> MicrophoneAuthorization
        var requestAccess: () async -> Bool
        var makeInput: @MainActor () -> any VoiceRecordingInput

        /// The real microphone.
        static var microphone: Environment {
            Environment(
                authorization: { SpeechStack.microphoneAuthorization },
                requestAccess: { await SpeechStack.requestMicrophoneAccess() },
                makeInput: { MicrophoneRecordingInput() })
        }

        /// The demo's: allowed, and "speech" made up in memory. Never touches the microphone.
        static var demo: Environment {
            Environment(authorization: { .authorized }, requestAccess: { true }, makeInput: { SyntheticRecordingInput() })
        }
    }

    private(set) var phase = Phase.idle
    /// Seconds recorded so far (or in the finished recording).
    private(set) var elapsed: Double = 0
    /// 0…1, smoothed like the level meter's.
    private(set) var level: Double = 0
    private(set) var problem: String?
    /// The latest recording at 24 kHz mono.
    private(set) var recording: [Float]?
    let limit = VoiceClip.maximumSeconds
    /// Seconds with no sound from the microphone before the recording gives up: a device that
    /// went away mid-recording must not leave the countdown standing still.
    static let silenceTimeout: Double = 5

    var remaining: Double { max(0, limit - elapsed) }
    /// A recording that passed the check.
    var isUsable: Bool { phase == .recorded && recording != nil }

    @ObservationIgnored private let environment: Environment
    @ObservationIgnored private var input: (any VoiceRecordingInput)?
    @ObservationIgnored private var sink: RecordingSink?
    /// Bumped by every record and discard; callbacks from an older one are ignored.
    @ObservationIgnored private var generation = 0
    @ObservationIgnored private var lastBlockAt = Date()
    @ObservationIgnored private var watchdog: Task<Void, Never>?

    init(environment: Environment) {
        self.environment = environment
    }

    /// Asks for the microphone if needed, then records until `stop()` or the limit.
    func record() async {
        guard phase != .asking, phase != .recording else { return }
        generation += 1
        let generation = generation
        problem = nil
        recording = nil
        elapsed = 0
        level = 0
        phase = .asking
        if let refusal = await MicrophonePermission.problem(authorization: environment.authorization(), request: environment.requestAccess) {
            guard generation == self.generation else { return }
            fail(refusal)
            return
        }
        guard generation == self.generation, phase == .asking else { return }
        let sink = RecordingSink()
        let input = environment.makeInput()
        // Held from here, so a stop or discard while it opens closes it.
        self.input = input
        do {
            try await input.start(
                { [weak self] block, rate in
                    let total = sink.append(block, sampleRate: rate)
                    let rms = Self.rms(block)
                    Task { @MainActor in self?.received(total: total, rms: rms, generation: generation) }
                },
                onProblem: { [weak self] message in
                    Task { @MainActor in self?.lost(message, generation: generation) }
                })
        } catch {
            guard generation == self.generation else { return }
            fail("The microphone couldn't start: \(error.localizedDescription)")
            return
        }
        guard generation == self.generation, phase == .asking else {
            input.stop()
            return
        }
        self.sink = sink
        phase = .recording
        lastBlockAt = Date()
        watchdog = Task { [weak self] in
            while !Task.isCancelled {
                try? await Task.sleep(for: .milliseconds(500))
                guard let self, generation == self.generation, self.phase == .recording else { return }
                if Date().timeIntervalSince(self.lastBlockAt) > Self.silenceTimeout {
                    self.lost("The microphone stopped sending sound. Check the input in System Settings → Sound, then record again.", generation: generation)
                    return
                }
            }
        }
    }

    /// The input stopped for good while recording: keep what was recorded if it is usable.
    private func lost(_ message: String, generation: Int) {
        guard generation == self.generation, phase == .recording else { return }
        stop()
        if phase != .recorded { problem = message }
    }

    /// Ends the recording and checks it.
    func stop() {
        guard phase == .recording, let sink else {
            if phase == .asking { discard() }
            return
        }
        watchdog?.cancel()
        watchdog = nil
        input?.stop()
        input = nil
        self.sink = nil
        level = 0
        let (samples, rate) = sink.take()
        guard rate > 0 else {
            fail(VoiceClip.Problem.silent.localizedDescription)
            return
        }
        let kept = Array(samples.prefix(Int(limit * rate)))
        let audio = StreamingResampler.resample(kept, from: rate, to: VoiceClip.sampleRate)
        recording = audio
        elapsed = Double(audio.count) / VoiceClip.sampleRate
        if let problem = VoiceClip.problem(in: audio) {
            fail(problem.localizedDescription)
        } else {
            phase = .recorded
        }
    }

    /// Back to the start, closing the microphone if it is open.
    func discard() {
        generation += 1
        watchdog?.cancel()
        watchdog = nil
        input?.stop()
        input = nil
        sink = nil
        phase = .idle
        recording = nil
        problem = nil
        elapsed = 0
        level = 0
    }

    private func fail(_ message: String) {
        watchdog?.cancel()
        watchdog = nil
        input?.stop()
        input = nil
        sink = nil
        level = 0
        problem = message
        phase = .failed
    }

    private func received(total: (samples: Int, rate: Double), rms: Float, generation: Int) {
        guard generation == self.generation, phase == .recording, total.rate > 0 else { return }
        lastBlockAt = Date()
        let seconds = Double(total.samples) / total.rate
        elapsed = max(elapsed, min(limit, seconds))
        level = MicrophoneLevelMeter.smoothed(previous: level, new: MicrophoneLevelMeter.normalizedLevel(rms: rms))
        if seconds >= limit { stop() }
    }

    nonisolated static func rms(_ block: [Float]) -> Float {
        guard !block.isEmpty else { return 0 }
        var sum: Float = 0
        for sample in block { sum += sample * sample }
        return (sum / Float(block.count)).squareRoot()
    }
}

/// The samples of one recording, appended from the input's thread.
final class RecordingSink: Sendable {
    private let state = Mutex<(samples: [Float], rate: Double)>(([], 0))

    /// Appends a block; returns the total so far and the rate. A device change can bring a new
    /// rate mid-recording: what came before is converted to it, so the recording stays one piece.
    func append(_ block: [Float], sampleRate: Double) -> (samples: Int, rate: Double) {
        state.withLock { state in
            if state.rate > 0, state.rate != sampleRate, !state.samples.isEmpty {
                state.samples = StreamingResampler.resample(state.samples, from: state.rate, to: sampleRate)
            }
            state.rate = sampleRate
            state.samples += block
            return (state.samples.count, state.rate)
        }
    }

    func take() -> (samples: [Float], rate: Double) {
        state.withLock { state in
            defer { state = ([], state.rate) }
            return state
        }
    }
}

/// The microphone through a plain input tap (`MicrophoneTap`), as the level meter reads it. It
/// opens off the main thread and comes back by itself after a device change.
@MainActor
final class MicrophoneRecordingInput: VoiceRecordingInput {
    private var microphone: MicrophoneTap?

    func start(
        _ receive: @escaping @Sendable ([Float], Double) -> Void,
        onProblem: @escaping @Sendable (String) -> Void
    ) async throws {
        let microphone = MicrophoneTap(bufferSize: 4096)
        self.microphone = microphone
        do {
            try await microphone.start(onBlock: receive, onProblem: onProblem)
        } catch {
            self.microphone = nil
            throw error
        }
    }

    func stop() {
        microphone?.stop()
        microphone = nil
    }
}

/// The demo's microphone: made-up speech-like sound delivered in real time, so the tour can
/// show a recording in progress. It is never played and no device is opened.
@MainActor
final class SyntheticRecordingInput: VoiceRecordingInput {
    private var task: Task<Void, Never>?

    func start(
        _ receive: @escaping @Sendable ([Float], Double) -> Void,
        onProblem: @escaping @Sendable (String) -> Void
    ) async throws {
        let rate = VoiceClip.sampleRate
        task = Task.detached {
            var offset = 0
            let block = Int(rate / 10)
            while !Task.isCancelled {
                receive(DemoSpeech.samples(count: block, from: offset, sampleRate: rate), rate)
                offset += block
                try? await Task.sleep(for: .milliseconds(100))
            }
        }
    }

    func stop() {
        task?.cancel()
        task = nil
    }
}

/// Speech-like sound made up in memory for the demo (a recording, an upload, the demo's cloned
/// voice): a voiced buzz in syllables and words, at a speaking level. Nothing plays it.
enum DemoSpeech {
    static func samples(seconds: Double, sampleRate: Double = VoiceClip.sampleRate) -> [Float] {
        samples(count: Int(seconds * sampleRate), from: 0, sampleRate: sampleRate)
    }

    static func samples(count: Int, from offset: Int, sampleRate: Double) -> [Float] {
        (0..<count).map { index in
            let t = Double(offset + index) / sampleRate
            // 0.2 s syllables, a 0.35 s pause after every fourth; pitch drifting around 150 Hz.
            let word = t.truncatingRemainder(dividingBy: 1.15)
            let syllable = word.truncatingRemainder(dividingBy: 0.2)
            let voiced = word < 0.8 && syllable < 0.16
            guard voiced else { return Float(sin(t * 9_000) * 0.002) }
            let envelope = sin(Double.pi * syllable / 0.16)
            let pitch = 150 + 25 * sin(t * 1.7)
            let phase = 2 * Double.pi * pitch * t
            let buzz = sin(phase) + 0.5 * sin(2 * phase) + 0.25 * sin(3 * phase)
            return Float(0.18 * envelope * buzz)
        }
    }
}
