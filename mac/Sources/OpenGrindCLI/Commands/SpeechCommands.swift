import ArgumentParser
import FluidAudio
import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession
import Synchronization


/// `opengrind say`: one line through the interviewer's mouth and the speakers.
struct SayCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "say",
        abstract: "Speak a line through the speakers with the interviewer's voice.",
        discussion: """
            Goes through the same path as an interview line: sentence chunks into LocalSpeechOutput \
            (TTS, phrase cache, explicit-time scheduling) on the voice-processing audio engine. The \
            microphone is never opened. Prints when the first sound played.

            Examples:
              opengrind say "Okay. What happens if the array is empty?"
              opengrind say --engine kokoro --voice af_heart "Take your time."
              opengrind say --save line.wav "Let me stop you there."
              opengrind say --clone me.m4a --save cloned.wav "Walk me through your approach."
              opengrind say --learn --speed 1.5 --save lesson.wav "First, how much data is there? About ten billion carts."

            --speed and --learn pace the line as the app does. Without --learn, --speed is the interview \
            speaking speed (Settings → Voice): slower, normal or faster. With --learn it is the lesson speed of \
            the room's control, 0.75 to 2 (1 is the tuned lesson pace: 0.8 of the voice's own, 0.4 s between \
            sentences). With --save, the line then goes through the interviewer's mouth on an offline audio \
            engine rendered in real time, so the file holds exactly what the speakers would play.
            """)

    @OptionGroup var data: DataOptions

    @Argument(help: "What to say. Several sentences are spoken as one line.")
    var text: [String]

    @Option(help: "pocket, kokoro, system or phonon.")
    var engine: VoiceEngineChoice = .pocket

    @Option(help: "The engine's voice (e.g. alba, af_heart).")
    var voice: String?

    @Option(help: ArgumentHelp("Write the synthesised audio to this file (WAV/CAF/AIFF) instead of playing it.", valueName: "file"))
    var save: String?

    @Option(help: "Interview speaking speed (slower, normal or faster), or with --learn the lesson speed (0.75 to 2).")
    var speed: String?

    @Flag(help: "Pace the line as a lesson does, at --speed (1 by default): the tuned lesson pace, scaled.")
    var learn = false

    @Option(help: ArgumentHelp("Clone the voice from this recording (WAV, M4A, MP3, AIFF) and speak with it (PocketTTS).", valueName: "file"))
    var clone: String?

    @Option(name: .customLong("keep-embedding"), help: ArgumentHelp(
        "With --clone: also write the cloned voice's embedding here.",
        valueName: "file"))
    var keepEmbedding: String?

    @Option(help: ArgumentHelp("With --clone: where the 10 s the encoder hears starts in a longer recording.", valueName: "seconds"))
    var clipStart: Double = 0

    @Flag(help: "With --clone: also time a fresh download of the voice encoder into a temporary directory (44 MB, deleted after).")
    var measureEncoderDownload = false

    func run() async throws {
        let line = text.joined(separator: " ")
        let spoken = SpokenTextNormalizer().normalize(line)
        let tts: any TTSEngine
        if let clone {
            tts = try await cloneAndTime(spoken, from: URL(fileURLWithPath: (clone as NSString).expandingTildeInPath))
            if save != nil { return }
        } else {
            tts = try await SpeechKit(paths: data.paths).voice(engine, voice: voice)
        }
        let pace: SpeakingPace
        if learn {
            guard let lesson = Double(speed ?? "1"), lesson > 0 else { throw ValidationError("With --learn, --speed is a number: 0.75 to 2.") }
            pace = .lesson(speed: lesson)
        } else {
            guard let chosen = SpeakingSpeed(rawValue: speed ?? "normal") else { throw ValidationError("--speed is slower, normal or faster.") }
            pace = .interview(speed: chosen)
        }
        if let save, speed != nil || learn {
            try await saveThroughMouth(spoken, tts: tts, pace: pace, to: URL(fileURLWithPath: save))
            return
        }
        if let save {
            let audio = try await tts.render(spoken)
            try AudioFileReader.write(audio.samples, sampleRate: audio.sampleRate, to: URL(fileURLWithPath: save))
            Terminal.say(String(format: "Wrote %.1f s of audio to %@.", audio.duration, save))
            return
        }
        let audio = AudioIO()
        try audio.start()
        defer { audio.stop() }
        let clock = SystemClock()
        var configuration = LocalSpeechOutput.Configuration()
        configuration.speakingRate = pace.rate
        configuration.sentencePause = pace.sentencePause
        let output = LocalSpeechOutput(audio: audio, engine: tts, cache: PhraseCache(directory: nil), clock: clock, configuration: configuration)
        let id = UUID()
        let chunks = AsyncStream<String> { continuation in
            for sentence in SpeechTiming.sentences(spoken) { continuation.yield(sentence) }
            continuation.finish()
        }
        let asked = clock.now
        await output.speak(id: id, chunks: chunks)
        for await event in output.events {
            switch event {
            case .started(let lineID, let at) where lineID == id:
                Terminal.info(Terminal.dim("first sound after \(Terminal.ms(at - asked)) (\(tts.engineID)/\(tts.voiceID), route \(audio.route.rawValue))"))
            case .finished(let lineID, _, _, _) where lineID == id:
                return
            default:
                break
            }
        }
    }
}

extension SayCommand {
    /// The line spoken through `LocalSpeechOutput` at `pace`, on an offline engine rendered 10 ms at a time in real time (as
    /// `AudioRig` does), written from its first to its last sound.
    private func saveThroughMouth(_ spoken: String, tts: any TTSEngine, pace: SpeakingPace, to url: URL) async throws {
        let rate = 48_000.0
        let audio = AudioIO(mode: .offline(sampleRate: rate))
        try audio.start()
        defer { audio.stop() }
        var configuration = LocalSpeechOutput.Configuration()
        configuration.speakingRate = pace.rate
        configuration.sentencePause = pace.sentencePause
        let output = LocalSpeechOutput(audio: audio, engine: tts, cache: PhraseCache(directory: nil), clock: SystemClock(), configuration: configuration)
        let rendered = Mutex<[Float]>([])
        let render = Task.detached {
            let frames = Int(rate / 100)
            let start = Date()
            var count = 0
            while !Task.isCancelled {
                guard let block = try? audio.renderOffline(frames: frames) else { return }
                rendered.withLock { $0 += block }
                count += frames
                let wait = Double(count) / rate - Date().timeIntervalSince(start)
                if wait > 0 { try? await Task.sleep(nanoseconds: UInt64(wait * 1e9)) }
            }
        }
        let id = UUID()
        let chunks = AsyncStream<String> { continuation in
            for sentence in SpeechTiming.sentences(spoken) { continuation.yield(sentence) }
            continuation.finish()
        }
        await output.speak(id: id, chunks: chunks)
        for await event in output.events {
            if case .finished(id, _, _, _) = event { break }
        }
        render.cancel()
        _ = await render.value
        let samples = rendered.withLock { $0 }
        let span = SpeechTrimmer.speechSpan(samples, sampleRate: rate) ?? 0..<0
        let line = Array(samples[span])
        try AudioFileReader.write(line, sampleRate: rate, to: url)
        let seconds = Double(line.count) / rate
        let words = spoken.split(whereSeparator: \.isWhitespace).count
        Terminal.say(String(format: "Wrote %.2f s of audio to %@ (rate %.3f, pause %.2f s): %d words, %.0f words a minute.",
                            seconds, url.path, pace.rate, pace.sentencePause, words, Double(words) / seconds * 60))
    }

    /// `--clone`: the app's clone path step by step, timed, and the line rendered once to time
    /// its first audio (saved with `--save`). Returns the cloned voice.
    private func cloneAndTime(_ spoken: String, from reference: URL) async throws -> any TTSEngine {
        let kit = SpeechKit(paths: data.paths)
        let manager = kit.manager
        try kit.requireDownloaded(.pocketTTS, allowDownload: false)
        func timed<T>(_ body: () async throws -> T) async rethrows -> (T, TimeInterval) {
            let start = Date()
            let value = try await body()
            return (value, Date().timeIntervalSince(start))
        }
        func seconds(_ t: TimeInterval) -> String { String(format: "%.2f s", t) }

        let source = try VoiceClip.read(reference)
        let duration = Double(source.count) / VoiceClip.sampleRate
        let window = VoiceClip.window(start: clipStart, duration: duration)
        let prepared: [Float]
        do {
            prepared = try VoiceClip.prepare(source, start: clipStart)
        } catch let problem as VoiceClip.Problem {
            throw ValidationError(problem.localizedDescription)
        }
        let clip = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-clone-\(UUID().uuidString).wav")
        try VoiceClip.write(prepared, to: clip)
        defer { try? FileManager.default.removeItem(at: clip) }
        Terminal.info(String(format: "Clip: %.1f s of speech from %.1f–%.1f s of a %.1f s recording.",
                             Double(prepared.count) / VoiceClip.sampleRate, window.lowerBound, window.upperBound, duration))

        let (_, loadTime) = try await timed { try await manager.ensure(.pocketTTS) }
        Terminal.info("PocketTTS loaded in \(seconds(loadTime)).")
        if manager.isDownloaded(.voiceEncoder) {
            Terminal.info("Encoder: already on disk.")
        } else {
            let (_, download) = try await timed { try await manager.ensure(.voiceEncoder) }
            Terminal.info("Encoder: downloaded in \(seconds(download)).")
        }
        if measureEncoderDownload {
            let directory = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-encoder-\(UUID().uuidString)", isDirectory: true)
            defer { try? FileManager.default.removeItem(at: directory) }
            try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
            let (_, download) = try await timed {
                try await ModelHub.download(.pocketTts, subdirectory: ModelNames.PocketTTS.mimiEncoderFile, to: directory)
            }
            let bytes = (FileManager.default.enumerator(at: directory, includingPropertiesForKeys: [.fileSizeKey])?.allObjects as? [URL] ?? [])
                .reduce(0) { $0 + ((try? $1.resourceValues(forKeys: [.fileSizeKey]).fileSize) ?? 0) }
            Terminal.info("Encoder: a fresh download took \(seconds(download)) for \(ByteCountFormatter.string(fromByteCount: Int64(bytes), countStyle: .file)).")
        }

        let (voiceData, firstClone) = try await timed { try await manager.pocket.cloneVoice(from: clip) }
        Terminal.info("Clone: \(seconds(firstClone)) (loading the encoder and encoding), \(voiceData.promptLength) frames.")
        let (_, warmClone) = try await timed { try await manager.pocket.cloneVoice(from: clip) }
        Terminal.info("Clone again, encoder loaded: \(seconds(warmClone)).")

        // Cached where the engine looks, as the app's clone leaves it.
        let embedding = PocketTTSEngine.embeddingURL(forClip: clip, paths: data.paths.audio)
        try AudioPaths.ensureDirectory(embedding.deletingLastPathComponent())
        try manager.pocket.saveClonedVoice(voiceData, to: embedding)
        let engine = PocketTTSEngine(voice: .cloned(from: clip), manager: manager.pocket, paths: data.paths.audio)
        let (_, warm) = try await timed { try await engine.prepare() }
        Terminal.info("Voice ready (cached embedding, warm-up line) in \(seconds(warm)).")

        var samples: [Float] = []
        var firstAudio: TimeInterval?
        let start = Date()
        for sentence in SpeechTiming.sentences(spoken) {
            for try await piece in engine.synthesize(sentence) {
                if firstAudio == nil, !piece.isEmpty { firstAudio = Date().timeIntervalSince(start) }
                samples += piece
            }
        }
        let total = Date().timeIntervalSince(start)
        let audioSeconds = Double(samples.count) / engine.sampleRate
        Terminal.info(String(format: "First audio after %@; %.1f s of audio in %.2f s (%.1f× real time). Voice %@.",
                             Terminal.ms(firstAudio), audioSeconds, total, audioSeconds / max(total, 0.001), engine.voiceID))
        if let keepEmbedding {
            let out = URL(fileURLWithPath: (keepEmbedding as NSString).expandingTildeInPath)
            try? FileManager.default.removeItem(at: out)
            try FileManager.default.copyItem(at: embedding, to: out)
            Terminal.info("Embedding written to \(out.path).")
        }
        // The clip was temporary, so its cached embedding is no use to anything else.
        try? FileManager.default.removeItem(at: embedding)
        if let save {
            try AudioFileReader.write(samples, sampleRate: engine.sampleRate, to: URL(fileURLWithPath: save))
            Terminal.say(String(format: "Wrote %.1f s of audio to %@.", audioSeconds, save))
        }
        return engine
    }
}

/// `opengrind listen`: the ears on the live microphone, printing every event. For a person at the
/// Mac to check the microphone path (VPIO, voice activity, recognition, turn scores); never
/// run unattended.
struct ListenCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "listen",
        abstract: "Open the microphone and print what the ears hear (speech events, partials, turn scores, transcripts).",
        discussion: "Opens the live microphone (with echo cancellation). Stop with Ctrl-C or --seconds.")

    @OptionGroup var data: DataOptions

    @Option(help: "Stop after this many seconds.")
    var seconds: Double?

    @Flag(help: "Also print the level meter.")
    var levels = false

    func run() async throws {
        guard await SpeechKit.requestMicrophone() else {
            throw ValidationError("Microphone access was refused. Allow the terminal in System Settings → Privacy & Security → Microphone.")
        }
        let kit = SpeechKit(paths: data.paths)
        Terminal.info(Terminal.dim("Loading speech models…"))
        let models = try await kit.speechModels()
        let audio = AudioIO()
        try audio.start()
        defer { audio.stop() }
        let clock = SystemClock()
        let ears = LocalSpeechInput(audio: audio, models: models, clock: clock)
        try await ears.start()
        Terminal.info("Listening (route: \(audio.route.rawValue)). Speak; Ctrl-C to stop.")
        let stopAt = seconds.map { clock.now + $0 }
        let reader = Task {
            // Like the engine, start a new turn once a pause looks final, so transcripts don't
            // grow forever; a rough stand-in for the turn policy (score ≥ 0.5).
            var lastScore = 0.0
            for await event in ears.events {
                let at = String(format: "%7.2f", clock.now)
                switch event {
                case .speechStarted(let t): Terminal.say("\(at)  speech started (at \(String(format: "%.2f", t)))")
                case .partial(let text, _): Terminal.say("\(at)  partial: \(text)")
                case .paused(let t): Terminal.say("\(at)  paused (silence from \(String(format: "%.2f", t)))")
                case .resumed: Terminal.say("\(at)  resumed")
                case .turnScore(let p, _):
                    lastScore = p
                    Terminal.say("\(at)  turn score \(String(format: "%.3f", p))")
                case .transcript(let text, let start, let end):
                    Terminal.say("\(at)  transcript [\(String(format: "%.2f–%.2f", start, end))]: \(text)")
                    if lastScore >= 0.5 {
                        await ears.commitTurn()
                        Terminal.say(Terminal.dim("         (new turn)"))
                    }
                case .level(let level): if levels { Terminal.say("\(at)  level \(String(format: "%.2f", level))") }
                case .problem(let message): Terminal.say("\(at)  problem: \(message)")
                case .evidence(let evidence): Terminal.say(Terminal.dim("\(at)  evidence: \(evidence.summary)"))
                case .roomMeasured(let room): Terminal.say("\(at)  room: \(room.summary)")
                }
            }
        }
        while stopAt.map({ clock.now < $0 }) ?? true {
            try await Task.sleep(for: .milliseconds(100))
        }
        await ears.stop()
        reader.cancel()
    }
}

extension SpeechKit {
    /// Asks for microphone access if it hasn't been decided (the prompt names the terminal app).
    static func requestMicrophone() async -> Bool {
        await AudioIO.requestMicrophoneAccess()
    }
}
