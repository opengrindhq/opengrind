import ArgumentParser
import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindSession

extension BenchCommand {
    /// `opengrind bench noise`: what the ears make of short answers and of noises, the evidence
    /// behind `NoiseFilter`'s numbers (docs/mac/modules/audio.md § Noise that became words).
    struct Noise: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "noise",
            abstract: "Short answers and room noises through the real ears: what starts a turn, what it is heard as, and the evidence.",
            discussion: """
                Short answers ("Yes.", "Okay.") are rendered with `say` voices and PocketTTS at three loudnesses; \
                noises (keyboard, a thump, breaths, a cough, a chair, reversed and muffled speech, a quiet echo of \
                the interviewer, macOS alert sounds) are synthesised. Each is mixed into a background (digital \
                silence as voice processing leaves a quiet room, a −62 dBFS room, a −48 dBFS fan), fed through \
                the ears from memory after 2.5 s of the background alone (so the room is measured first), and \
                the turn's evidence, transcript and the noise filter's verdict are printed. Nothing opens the \
                microphone or plays sound.
                """)

        @OptionGroup var data: DataOptions

        @Option(help: "Write one JSON object per clip to this file.")
        var json: String?

        @Flag(help: "Only the quick set: two voices, the normal and quiet levels, no fan.")
        var quick = false

        @Option(help: "Room sensitivity: quiet, normal or noisy (Settings → Voice).")
        var room: RoomSensitivity = .normal

        @Option(help: "Only these backgrounds: silence, room, fan (repeatable).")
        var background: [String] = []

        @Option(help: "Print every event for clips whose name contains this.")
        var trace: String?

        @Option(help: "Only clips whose name contains this.")
        var only: String?

        static let words = ["Yes.", "No.", "Okay.", "Yeah.", "Sure.", "Right.", "Mm-hmm.", "Hello?", "Got it.", "O of n."]
        static let sayVoices = ["Rishi", "Aman", "Samantha", "Daniel"]

        struct Clip {
            var kind: String
            var name: String
            var level: String
            var samples: [Float]
        }

        struct Row: Encodable {
            var kind: String
            var name: String
            var level: String
            var background: String
            var started: Bool
            var transcript: String?
            var evidence: SpeechEvidence?
            var room: RoomMeasurement?
            var dropped: String?
        }

        func run() async throws {
            let kit = SpeechKit(paths: data.paths)
            Terminal.info(Terminal.dim("Loading models and voices…"))
            let models = try await kit.speechModels()
            let scratch = FileManager.default.temporaryDirectory.appending(path: "opengrind-noise-bench-\(UUID().uuidString)")
            try FileManager.default.createDirectory(at: scratch, withIntermediateDirectories: true)
            defer { try? FileManager.default.removeItem(at: scratch) }

            var speech: [(name: String, samples: [Float])] = []
            let voices = quick ? Array(Self.sayVoices.prefix(2)) : Self.sayVoices
            for voice in voices {
                for word in Self.words {
                    speech.append(("\(word) (\(voice))", try Self.say(word, voice: voice, in: scratch)))
                }
            }
            if !quick, let pocket = try? await kit.voice(.pocket, voice: "alba", temperature: 0) {
                for word in Self.words {
                    let rendered = try await pocket.render(word)
                    speech.append(("\(word) (alba)", StreamingResampler.resample(rendered.samples, from: rendered.sampleRate, to: 16_000)))
                }
            }
            let levels: [(String, Float)] = quick ? [("normal", -20), ("quiet", -35)] : [("normal", -20), ("quiet", -35), ("very quiet", -45)]
            var clips: [Clip] = []
            for (name, samples) in speech {
                for (level, db) in levels { clips.append(Clip(kind: "speech", name: name, level: level, samples: Self.normalised(samples, peakFrameDB: db))) }
            }
            let sam = try Self.say("What's the time complexity of that?", voice: "Samantha", in: scratch)
            for (name, samples) in try Self.noises(speech: speech, sam: sam) {
                for (level, db) in [("loud", Float(-25)), ("soft", Float(-40))] {
                    clips.append(Clip(kind: "noise", name: name, level: level, samples: Self.normalised(samples, peakFrameDB: db)))
                }
            }
            var backgrounds: [(String, [Float]?)] = quick
                ? [("silence", nil), ("room −62", Self.roomNoise(rmsDB: -62))]
                : [("silence", nil), ("room −62", Self.roomNoise(rmsDB: -62)), ("fan −48", Self.roomNoise(rmsDB: -48))]
            if !background.isEmpty { backgrounds.removeAll { b in !background.contains { b.0.hasPrefix($0) } } }
            var filter = NoiseFilter()
            room.apply(to: &filter)

            if let only { clips.removeAll { !$0.name.contains(only) } }
            var rows: [Row] = []
            for (background, bed) in backgrounds {
                Terminal.info(Terminal.dim("Background: \(background) (\(clips.count) clips)…"))
                for clip in clips {
                    // Silero keeps recurrent state per stream: each clip gets fresh streams, as
                    // each interview does, so one clip's tail can't confirm the next one's onset.
                    var models = models
                    models.voice = try await kit.manager.vadModel()
                    rows.append(try await Self.listen(
                        clip, background: background, bed: bed, models: models, input: room.inputConfiguration, filter: filter,
                        trace: trace.map { clip.name.contains($0) } ?? false))
                }
            }
            if let json {
                let encoder = JSONEncoder()
                encoder.outputFormatting = [.sortedKeys]
                let lines = try rows.map { String(decoding: try encoder.encode($0), as: UTF8.self) }.joined(separator: "\n")
                try lines.write(toFile: (json as NSString).expandingTildeInPath, atomically: true, encoding: .utf8)
            }
            let table = rows.map { row -> [String] in
                [row.kind, row.name, row.level, row.background, row.started ? "yes" : "—", row.transcript ?? "",
                 row.evidence.map { String(format: "%.2f", $0.voicedSeconds) } ?? "",
                 row.evidence.map { String(format: "%.2f", $0.meanVoice) } ?? "",
                 row.evidence.map { String(format: "%.2f", $0.peakVoice) } ?? "",
                 row.evidence?.recognizerConfidence.map { String(format: "%.2f", $0) } ?? "",
                 row.dropped == nil ? (row.transcript == nil ? "" : "kept") : "DROPPED"]
            }
            Terminal.say(Terminal.table(
                ["Kind", "Clip", "Level", "Background", "Turn", "Heard", "Voiced s", "Voice mean", "peak", "Recogniser", "Filter"], table))
        }

        /// One clip after 2.5 s of background, then 1.5 s more; the last transcript and its evidence.
        static func listen(
            _ clip: Clip, background: String, bed: [Float]?, models: SpeechModels, input: SpeechInputConfiguration, filter: NoiseFilter,
            trace: Bool = false
        ) async throws -> Row {
            var configuration = input
            configuration.analysis = .inline
            let ears = FileSpeechInput(models: models, configuration: configuration)
            let collected = Collected()
            let label = "\(clip.name) \(clip.level) \(background)"
            let reader = Task {
                for await event in ears.events {
                    if trace, event != .level(0), !"\(event)".hasPrefix("level") { Terminal.say("  \(label): \(event)") }
                    await collected.add(event)
                }
            }
            try await ears.start()
            var audio = [Float](repeating: 0, count: 40_000) + clip.samples + [Float](repeating: 0, count: 24_000)
            if let bed {
                for i in audio.indices { audio[i] += bed[i % bed.count] }
            }
            await ears.inject(samples: audio)
            await ears.waitUntilIdle()
            try await Task.sleep(for: .milliseconds(30))
            await ears.stop()
            reader.cancel()
            let c = await collected.snapshot()
            let dropped = c.transcript.flatMap { filter.noiseReason(text: $0, evidence: c.evidence) }
            return Row(kind: clip.kind, name: clip.name, level: clip.level, background: background, started: c.started,
                       transcript: c.transcript, evidence: c.evidence, room: c.room, dropped: dropped)
        }

        actor Collected {
            var started = false
            var transcript: String?
            var evidence: SpeechEvidence?
            var room: RoomMeasurement?
            func add(_ event: SpeechInputEvent) {
                switch event {
                case .speechStarted: started = true
                case .transcript(let text, _, _): transcript = text
                case .evidence(let e): evidence = e
                case .roomMeasured(let r): room = r
                default: break
                }
            }
            func snapshot() -> (started: Bool, transcript: String?, evidence: SpeechEvidence?, room: RoomMeasurement?) {
                (started, transcript, evidence, room)
            }
        }

        // MARK: - Audio

        static func say(_ text: String, voice: String, in directory: URL) throws -> [Float] {
            let file = directory.appending(path: "\(UUID().uuidString).aiff")
            let process = Process()
            process.executableURL = URL(fileURLWithPath: "/usr/bin/say")
            process.arguments = ["-v", voice, "-o", file.path, text]
            try process.run()
            process.waitUntilExit()
            return try AudioFileReader.readMono(file, sampleRate: 16_000)
        }

        /// Scaled so the loudest 20 ms frame is at `peakFrameDB` dBFS.
        static func normalised(_ samples: [Float], peakFrameDB: Float) -> [Float] {
            var peak: Float = -200
            for start in stride(from: 0, to: max(0, samples.count - 320), by: 320) {
                var sum: Float = 0
                for i in start..<(start + 320) { sum += samples[i] * samples[i] }
                peak = max(peak, 10 * log10(sum / 320 + 1e-12))
            }
            let gain = pow(10, (peakFrameDB - peak) / 20)
            return samples.map { $0 * gain }
        }

        /// A seeded generator, so every run hears the same noises.
        struct Seeded: RandomNumberGenerator {
            var state: UInt64
            mutating func next() -> UInt64 {
                state &+= 0x9E37_79B9_7F4A_7C15
                var z = state
                z = (z ^ (z >> 30)) &* 0xBF58_476D_1CE4_E5B9
                z = (z ^ (z >> 27)) &* 0x94D0_49BB_1331_11EB
                return z ^ (z >> 31)
            }
            mutating func noise() -> Float { Float.random(in: -1...1, using: &self) }
        }

        /// Brown-ish noise with a 50 Hz hum: a room after voice processing, or a fan.
        static func roomNoise(rmsDB: Float) -> [Float] {
            var rng = Seeded(state: 7)
            var last: Float = 0
            var out = (0..<160_000).map { i -> Float in
                last = 0.97 * last + 0.03 * rng.noise() * 4
                return last + 0.2 * Float(sin(2 * Double.pi * 50 * Double(i) / 16_000)) * 0.05
            }
            let rms = sqrt(out.reduce(0) { $0 + $1 * $1 } / Float(out.count))
            let gain = pow(10, rmsDB / 20) / rms
            for i in out.indices { out[i] *= gain }
            return out
        }

        /// Noise through a two-pole resonator at `hz`.
        static func resonate(_ x: [Float], hz: Double, r: Double = 0.97) -> [Float] {
            let w = 2 * Double.pi * hz / 16_000
            var y1 = 0.0, y2 = 0.0
            return x.map { v in
                let y = Double(v) + 2 * r * cos(w) * y1 - r * r * y2
                y2 = y1; y1 = y
                return Float(y)
            }
        }

        static func envelope(_ count: Int, attack: Double, decay: Double) -> [Float] {
            (0..<count).map { i in
                let t = Double(i) / 16_000
                return Float(min(1, t / max(attack, 1e-4)) * exp(-max(0, t - attack) / decay))
            }
        }

        static func noises(speech: [(name: String, samples: [Float])], sam: [Float]) throws -> [(String, [Float])] {
            var rng = Seeded(state: 42)
            var out: [(String, [Float])] = []
            // Typing: six clicks, 4 ms each, 120 ms apart.
            var keys = [Float](repeating: 0, count: 16_000)
            for k in 0..<6 {
                for i in 0..<64 { keys[k * 1920 + i] = rng.noise() * Float(exp(-Double(i) / 16)) }
            }
            out.append(("keyboard", keys))
            // A thump on the desk: 70 Hz, 150 ms decay, a noisy attack.
            out.append(("thump", (0..<6400).map { i in
                let t = Double(i) / 16_000
                return Float(sin(2 * Double.pi * 70 * t) * exp(-t / 0.15)) + (i < 160 ? rng.noise() * 0.5 : 0)
            }))
            // A breath: 400 ms of hissy noise, swelling and fading.
            let breath = resonate((0..<6400).map { _ in rng.noise() }, hz: 1800, r: 0.8)
            out.append(("breath", zip(breath, (0..<6400).map { Float(sin(Double.pi * Double($0) / 6400)) }).map(*)))
            // A cough: a sharp burst coloured by two formants.
            let burst = (0..<4800).map { _ in rng.noise() }
            let cough = zip(resonate(burst, hz: 600, r: 0.95), resonate(burst, hz: 1500, r: 0.93)).map { $0 + $1 }
            out.append(("cough", zip(cough, envelope(4800, attack: 0.01, decay: 0.08)).map(*)))
            // A chair creak: a 170 Hz buzz wavering in pitch, 450 ms.
            var phase = 0.0
            let creak = (0..<7200).map { i -> Float in
                phase += 2 * Double.pi * (170 + 25 * sin(2 * Double.pi * 3 * Double(i) / 16_000)) / 16_000
                return Float(phase.truncatingRemainder(dividingBy: 2 * Double.pi) / Double.pi - 1)
            }
            out.append(("chair", zip(resonate(creak, hz: 900, r: 0.9), (0..<7200).map { Float(sin(Double.pi * Double($0) / 7200)) }).map(*)))
            // Speech-like nonsense: words played backwards.
            for name in ["Okay. (Rishi)", "Got it. (Samantha)", "O of n. (Aman)"] {
                if let word = speech.first(where: { $0.name == name }) { out.append(("reversed \(name)", word.samples.reversed())) }
            }
            // Someone in the next room: a sentence, low-passed hard.
            var smooth: Float = 0
            out.append(("muffled voice", sam.map { v in smooth = 0.92 * smooth + 0.08 * v; return smooth }))
            // The interviewer's echo: the last 0.5 s of their line.
            out.append(("echo tail", Array(sam.suffix(8000))))
            // macOS alert sounds.
            for name in ["Pop", "Tink", "Frog", "Bottle", "Purr"] {
                let url = URL(fileURLWithPath: "/System/Library/Sounds/\(name).aiff")
                if let samples = try? AudioFileReader.readMono(url, sampleRate: 16_000) { out.append(("alert \(name)", samples)) }
            }
            return out
        }
    }
}

extension RoomSensitivity: ExpressibleByArgument {}
