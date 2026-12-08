import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import Synchronization

/// The real speech stack with no devices, for `opengrind simulate --audio` and `bench e2e`:
///
/// - **Ears:** `FileSpeechInput` at real-time pace with live-style concurrent pause analysis,
///   fed the candidate's lines synthesised with a second TTS voice. Silero, Parakeet EOU and
///   TDT, and Smart Turn run on that audio exactly as on a microphone.
/// - **Mouth:** `LocalSpeechOutput` (TTS, phrase cache, explicit-time scheduling, heard-text
///   tracking) on an `AudioIO` in offline mode, which a task renders in real time, 10 ms at a
///   time, standing in for the sound card. Nothing touches the microphone or the speakers.
///
/// Both sides are recorded, and `stop(writingTo:)` mixes them into `conversation.wav` so the
/// interview can be listened to afterwards.
final class AudioRig: @unchecked Sendable {
    let ears: FileSpeechInput
    let mouth: LocalSpeechOutput
    let audio: AudioIO
    let candidateVoice: any TTSEngine
    let interviewerVoice: any TTSEngine
    private let clock: any InterviewClock
    private let renderRate = 24_000.0
    private var renderTask: Task<Void, Never>?
    /// Interviewer audio as rendered, and the clock time rendering began. A class around the
    /// `Mutex` so the render task can capture it (a `Mutex` can't be copied into a closure).
    private final class Recording: Sendable {
        let rendered = Mutex<(samples: [Float], startedAt: TimeInterval?)>(([], nil))
        /// Candidate clips (16 kHz) and the clock time each was injected.
        let clips = Mutex<[(start: TimeInterval, samples: [Float])]>([])
    }
    private let recording = Recording()
    private var injectedUntil: TimeInterval = 0

    private init(
        ears: FileSpeechInput, mouth: LocalSpeechOutput, audio: AudioIO, candidateVoice: any TTSEngine,
        interviewerVoice: any TTSEngine, clock: any InterviewClock
    ) {
        self.ears = ears; self.mouth = mouth; self.audio = audio; self.candidateVoice = candidateVoice
        self.interviewerVoice = interviewerVoice; self.clock = clock
    }

    /// Loads the speech models already on disk (never downloading), prepares both voices and
    /// builds the rig. Throws if Silero (the one model the ears can't do without) is missing.
    static func make(
        paths: OpenGrindPaths, voice: VoiceSettings, candidateVoice: String, clock: any InterviewClock, pace: SpeakingPace = .init()
    ) async throws -> AudioRig {
        SpeechKit.quietFluidAudio()
        var managerSettings = ModelManager.Settings()
        managerSettings.paths = paths.audio
        let manager = ModelManager(settings: managerSettings)
        guard manager.isDownloaded(.vad) else { throw AudioRigError.missingModel("Silero VAD") }
        Terminal.info(Terminal.dim("Loading speech models…"))
        let models = SpeechModels(
            voice: try await manager.vadModel(),
            streaming: manager.isDownloaded(.streamingASR) ? try? await manager.makeStreamingTranscriber() : nil,
            turnEnd: try? await manager.smartTurn(),
            transcriber: manager.isDownloaded(.batchASR) ? try? await manager.makeTurnTranscriber() : nil)
        if models.transcriber == nil { Terminal.warn("Parakeet TDT isn't available; transcripts will be the streaming text.") }
        if models.turnEnd == nil { Terminal.warn("Smart Turn isn't available; turn scores will be a neutral 0.5.") }

        Terminal.info(Terminal.dim("Preparing voices…"))
        let interviewer = try await Self.voice(voice, manager: manager, paths: paths)
        let candidate: any TTSEngine = manager.isDownloaded(.pocketTTS)
            ? PocketTTSEngine(voice: .named(candidateVoice), manager: manager.pocket, paths: paths.audio)
            : SystemTTSEngine()
        try await candidate.prepare()

        let audio = AudioIO(mode: .offline(sampleRate: 24_000))
        try audio.start()
        var mouthSettings = LocalSpeechOutput.Configuration()
        mouthSettings.speakingRate = pace.rate
        mouthSettings.sentencePause = pace.sentencePause
        let mouth = LocalSpeechOutput(
            audio: audio, engine: interviewer, cache: PhraseCache(directory: nil), clock: clock, configuration: mouthSettings)
        let ears = FileSpeechInput(models: models, configuration: SpeechInputConfiguration(), pace: .realTime, clock: clock)
        return AudioRig(ears: ears, mouth: mouth, audio: audio, candidateVoice: candidate, interviewerVoice: interviewer, clock: clock)
    }

    /// The interviewer's voice from the settings, falling back to the system voice.
    static func voice(_ settings: VoiceSettings, manager: ModelManager, paths: OpenGrindPaths) async throws -> any TTSEngine {
        switch settings.engine {
        case .pocket where manager.isDownloaded(.pocketTTS):
            try await manager.ensure(.pocketTTS)
            var engine = PocketTTSEngine(manager: manager.pocket, paths: paths.audio)
            if settings.isClone {
                let clip = settings.cloneID.map { ClonedVoiceFiles(paths: paths.audio).clip(for: $0) }
                if let clip, FileManager.default.fileExists(atPath: clip.path) {
                    engine = PocketTTSEngine(voice: .cloned(from: clip), manager: manager.pocket, paths: paths.audio)
                } else {
                    Terminal.warn("The cloned voice's recording is missing; using the default voice.")
                }
            } else if let name = settings.voice {
                engine = PocketTTSEngine(voice: .named(name), manager: manager.pocket, paths: paths.audio)
            }
            try await engine.prepare()
            return engine
        case .kokoro where manager.isDownloaded(.kokoro):
            try await manager.ensure(.kokoro)
            let engine = settings.voice.map { KokoroEngine(voice: $0, manager: manager.kokoro) } ?? KokoroEngine(manager: manager.kokoro)
            try await engine.prepare()
            return engine
        default:
            if settings.engine != .system { Terminal.warn("\(settings.engine.displayName) isn't downloaded; using the system voice.") }
            let engine = SystemTTSEngine(voiceIdentifier: settings.engine == .system ? settings.voice : nil)
            try await engine.prepare()
            return engine
        }
    }

    /// Starts the stand-in sound card: renders the offline engine 10 ms at a time in real time.
    func start() {
        let audio = audio
        let rate = renderRate
        let clock = clock
        let recording = recording
        renderTask = Task.detached(priority: .userInitiated) {
            let frames = Int(rate / 100)
            let start = Date()
            var done = 0
            recording.rendered.withLock { $0.startedAt = clock.now }
            while !Task.isCancelled {
                guard let block = try? audio.renderOffline(frames: frames) else { return }
                done += frames
                recording.rendered.withLock { $0.samples += block }
                let wait = Double(done) / rate - Date().timeIntervalSince(start)
                if wait > 0 { try? await Task.sleep(nanoseconds: UInt64(wait * 1e9)) }
            }
        }
    }

    /// Says `text` into the ears sentence by sentence, in real time, with only the voice's own
    /// silence between sentences (the ears decide where the turn ends, as they would with a
    /// person). Between sentences it checks `stopIf` (the interviewer is audibly talking: a
    /// polite candidate stops) and returns what had been said by then.
    ///
    /// Every sentence is synthesised before the first is heard, and each next one is queued
    /// 100 ms before the current one ends. The first version synthesised each sentence when
    /// the previous had finished playing, so the ears heard the synthesis time as a pause
    /// between sentences, ended the turn there, and the interviewer answered half-sentences
    /// and was then talked over (the first `--audio` run: eight barge-ins in five minutes).
    func speak(_ text: String, stopIf: () async -> Bool) async -> String? {
        var clips: [(sentence: String, samples: [Float])] = []
        for sentence in SpeechTiming.sentences(text) {
            guard let rendered = try? await candidateVoice.render(sentence) else { continue }
            clips.append((sentence, StreamingResampler.resample(rendered.samples, from: rendered.sampleRate, to: 16_000)))
        }
        var said: [String] = []
        for (index, clip) in clips.enumerated() {
            let start = max(clock.now, injectedUntil)
            let duration = Double(clip.samples.count) / 16_000
            injectedUntil = start + duration
            recording.clips.withLock { $0.append((start, clip.samples)) }
            await ears.inject(samples: clip.samples)
            // Real time: wait until it has nearly been "said" (all of it, for the last one).
            let lead = index < clips.count - 1 ? 0.1 : 0
            while clock.now < start + duration - lead {
                try? await Task.sleep(for: .milliseconds(10))
            }
            said.append(clip.sentence)
            if index < clips.count - 1, await stopIf() {
                // Let the queued remainder of this sentence finish; nothing more is queued.
                return said.joined(separator: " ")
            }
        }
        return nil
    }

    /// Stops rendering and writes `conversation.wav` (both voices, 24 kHz mono) to `directory`.
    func stop(writingTo directory: URL?) {
        renderTask?.cancel()
        renderTask = nil
        audio.stop()
        guard let directory else { return }
        let (interviewer, startedAt) = recording.rendered.withLock { ($0.samples, $0.startedAt ?? 0) }
        var mix = interviewer
        for clip in recording.clips.withLock({ $0 }) {
            let upsampled = StreamingResampler.resample(clip.samples, from: 16_000, to: renderRate)
            let offset = max(0, Int(((clip.start - startedAt) * renderRate).rounded()))
            if mix.count < offset + upsampled.count { mix += [Float](repeating: 0, count: offset + upsampled.count - mix.count) }
            for (i, sample) in upsampled.enumerated() { mix[offset + i] += sample }
        }
        do {
            try AudioFileReader.write(mix, sampleRate: renderRate, to: directory.appending(path: "conversation.wav"))
        } catch {
            Terminal.warn("conversation.wav couldn't be written: \(describe(error))")
        }
    }
}

enum AudioRigError: Error, LocalizedError {
    case missingModel(String)
    var errorDescription: String? {
        switch self {
        case .missingModel(let name): "\(name) isn't downloaded. Download the speech models in the app first."
        }
    }
}
