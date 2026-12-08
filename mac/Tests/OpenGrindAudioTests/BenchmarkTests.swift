import CoreML
import FluidAudio
import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindAudio

/// Measurements for docs/mac/modules/audio.md, printed as Markdown. Runs with the integration tests
/// (`OPENGRIND_AUDIO_MODELS=1`); the assertions are loose sanity bounds, the printout is the point.
@Suite(.enabled(if: ProcessInfo.processInfo.environment["OPENGRIND_AUDIO_MODELS"] == "1"), .serialized)
struct BenchmarkTests {
    static let sentences = [
        "Okay.",
        "What happens if the array is empty?",
        "Can you walk me through your approach before you start coding?",
        "That works, but it's quadratic. Can you do better than O of n squared?",
    ]

    private func ms(_ seconds: Double) -> String { String(format: "%.0f", seconds * 1000) }
    private func median(_ values: [Double]) -> Double { values.sorted()[values.count / 2] }

    @Test func tts() async throws {
        let manager = ModelIntegrationTests.models
        var engines: [any TTSEngine] = [PocketTTSEngine(manager: manager.pocket), SystemTTSEngine()]
        try await manager.ensure(.kokoro)
        engines.append(KokoroEngine(manager: manager.kokoro))
        engines.append(PhononEngine())
        var lines = ["| Engine | Sentence | First audio (ms) | First audible (ms) | Total (ms) | Audio (s) | RTF |", "|---|---|---|---|---|---|---|"]
        for engine in engines {
            for result in try await AudioBench.tts(engine, sentences: Self.sentences) {
                lines.append("| \(result.engineID) | \(result.text.prefix(32))… | \(ms(result.firstAudio)) | \(ms(result.firstAudible)) | \(ms(result.total)) | \(String(format: "%.2f", result.audioDuration)) | \(String(format: "%.1f×", result.realTimeFactor)) |")
                #expect(result.audioDuration > 0.3)
            }
        }
        print("[bench tts]\n" + lines.joined(separator: "\n"))

        // Intelligibility proxy: what Parakeet TDT hears in each engine's rendering. It can't
        // judge naturalness (that needs ears), but it catches mumbling, skipped words and
        // mispronounced technical terms.
        let transcriber = try await manager.makeTurnTranscriber()
        var intelligibility = ["| Engine | Mean WER | Worst sentence |", "|---|---|---|"]
        for engine in engines {
            var errors: [(Double, String)] = []
            for sentence in Self.sentences {
                let audio = try await engine.render(sentence)
                let heard = try await transcriber.transcribe(StreamingResampler.resample(audio.samples, from: audio.sampleRate, to: 16_000))
                errors.append((AudioBench.wordErrorRate(reference: sentence, hypothesis: heard), heard))
            }
            let worst = errors.max { $0.0 < $1.0 }!
            intelligibility.append("| \(engine.engineID) | \(String(format: "%.3f", errors.map(\.0).reduce(0, +) / Double(errors.count))) | “\(worst.1)” |")
        }
        print("[bench tts intelligibility]\n" + intelligibility.joined(separator: "\n"))
    }

    @Test func recognition() async throws {
        let manager = ModelIntegrationTests.models
        let engine = PocketTTSEngine(manager: manager.pocket)
        try await engine.prepare()
        let reference = ModelIntegrationTests.sentence
        let speech = StreamingResampler.resample(try await engine.render(reference).samples, from: 24_000, to: 16_000)
        var lines = ["| Recogniser | Audio (s) | Time (ms) | WER |", "|---|---|---|---|"]

        // Streaming, both chunk sizes: per-append compute for one chunk's worth of audio.
        for chunk in [StreamingChunkSize.ms160, .ms320] {
            let eou = StreamingEouAsrManager(chunkSize: chunk, eouDebounceMs: 0)
            try await eou.loadModels()
            let transcriber = ParakeetEOUTranscriber(manager: eou)
            let seconds = chunk == .ms160 ? 0.08 : 0.32
            let result = try await AudioBench.recognition(audio: speech, reference: reference, streaming: transcriber, batch: nil, chunkSeconds: seconds)
            let times = result.streamingChunkTimes.filter { $0 > 0.001 }
            lines.append("| Parakeet EOU \(chunk.durationMs) ms (per \(Int(seconds * 1000)) ms hop, median / max) | \(String(format: "%.2f", result.audioDuration)) | \(ms(median(times))) / \(ms(times.max() ?? 0)) | \(String(format: "%.3f", result.streamingWER ?? -1)) |")
        }

        // Batch re-decode at typical turn lengths, with and without vocabulary boosting.
        let plain = try await manager.makeTurnTranscriber(vocabularyBoost: false)
        let boosted = try await manager.makeTurnTranscriber(vocabularyBoost: true)
        await boosted.setVocabulary(["hash map", "complement", "two pointers", "maxProfit", "Dijkstra", "memoization"])
        for repeats in [1, 3, 6, 12] {
            let audio = Array([[Float]](repeating: speech + silence(seconds: 0.3), count: repeats).joined())
            let ref = Array(repeating: reference, count: repeats).joined(separator: " ")
            let a = try await AudioBench.recognition(audio: audio, reference: ref, streaming: nil, batch: plain)
            lines.append("| Parakeet TDT \(ModelManager.Model.batchASR.asrVersion!) | \(String(format: "%.1f", a.audioDuration)) | \(ms(a.batchTime!)) | \(String(format: "%.3f", a.batchWER!)) |")
            if repeats <= 3 {
                let b = try await AudioBench.recognition(audio: audio, reference: ref, streaming: nil, batch: boosted)
                lines.append("| Parakeet TDT \(ModelManager.Model.batchASR.asrVersion!) + CTC vocabulary boost | \(String(format: "%.1f", b.audioDuration)) | \(ms(b.batchTime!)) | \(String(format: "%.3f", b.batchWER!)) |")
                if repeats == 1 { print("[bench recognition] boosted: \(b.batchText ?? "")") }
            }
        }
        print("[bench recognition]\n" + lines.joined(separator: "\n"))
    }

    @Test func smartTurnAndVAD() async throws {
        let manager = ModelIntegrationTests.models
        let engine = PocketTTSEngine(manager: manager.pocket)
        try await engine.prepare()
        let speech = StreamingResampler.resample(try await engine.render(ModelIntegrationTests.sentence).samples, from: 24_000, to: 16_000)
        var lines = ["| Model | Compute units | Features (ms) | Inference (ms, median) | p |", "|---|---|---|---|---|"]
        let units: [(String, MLComputeUnits)] = [("all", .all), ("CPU and GPU", .cpuAndGPU), ("CPU", .cpuOnly)]
        for (name, unit) in units {
            let detector = try SmartTurnDetector(computeUnits: unit)
            let result = try await AudioBench.smartTurn(detector, audio: speech, runs: 20)
            lines.append("| Smart Turn | \(name) | \(String(format: "%.1f", median(result.featureTimes) * 1000)) | \(String(format: "%.1f", median(result.inferenceTimes) * 1000)) | \(String(format: "%.3f", result.probability)) |")
        }

        let vad = try await manager.vadModel()
        var times: [Double] = []
        var offset = 0
        while offset + 4096 <= speech.count {
            let start = Date()
            _ = try await vad.probability(window: Array(speech[offset..<(offset + 4096)]), stream: 0)
            times.append(Date().timeIntervalSince(start))
            offset += 4096
        }
        lines.append("| Silero VAD (256 ms window) | — | — | \(String(format: "%.2f", median(times) * 1000)) | — |")
        print("[bench turn]\n" + lines.joined(separator: "\n"))
    }

    /// The whole ear in real time: speech is fed at wall-clock pace with pause analysis running
    /// concurrently (as with the microphone), and each event's arrival is timed against when the
    /// speech actually started or stopped.
    @Test func earLatenciesInRealTime() async throws {
        let manager = ModelIntegrationTests.models
        let engine = PocketTTSEngine(manager: manager.pocket)
        try await engine.prepare()
        let speech = StreamingResampler.resample(try await engine.render("Can I assume the input fits in memory?").samples, from: 24_000, to: 16_000)
        let span = SpeechTrimmer.speechSpan(speech, sampleRate: 16_000, thresholdDB: -40)!
        var configuration = SpeechInputConfiguration()
        configuration.analysis = .concurrent
        let clock = TestClock()
        let input = FileSpeechInput(models: try await manager.speechModels(vocabularyBoost: false), configuration: configuration, pace: .realTime, clock: clock)

        let arrivals = ArrivalLog()
        let events = input.events
        Task { for await event in events { await arrivals.record(event, at: clock.now) } }
        let lead = 1.0
        try await input.start()
        let fedFrom = clock.now
        await input.inject(samples: silence(seconds: lead) + speech + silence(seconds: 2.0))
        try await Task.sleep(for: .seconds(lead + Double(speech.count) / 16_000 + 2.2))
        await input.stop()

        let speechStart = fedFrom + lead + Double(span.lowerBound) / 16_000
        let speechEnd = fedFrom + lead + Double(span.upperBound) / 16_000
        let log = await arrivals.items
        func first(_ kind: String) -> Double? { log.first { $0.event.kind == kind }?.at }
        func last(_ kind: String) -> Double? { log.last { $0.event.kind == kind }?.at }
        var lines = ["| Stage | Delay (ms) |", "|---|---|"]
        if let at = first("started") { lines.append("| speech onset → speechStarted delivered | \(ms(at - speechStart)) |") }
        if let at = first("partial") { lines.append("| speech onset → first partial | \(ms(at - speechStart)) |") }
        if let at = last("paused") { lines.append("| end of speech → paused delivered | \(ms(at - speechEnd)) |") }
        let pausedAt = last("paused") ?? speechEnd
        if let at = log.first(where: { $0.event.kind == "score" && $0.at >= pausedAt })?.at { lines.append("| paused → turnScore (Smart Turn) | \(ms(at - pausedAt)) |") }
        if let at = log.first(where: { $0.event.kind == "transcript" && $0.at >= pausedAt })?.at { lines.append("| paused → transcript (TDT re-decode) | \(ms(at - pausedAt)) |") }
        if let at = log.last(where: { $0.event.kind == "score" })?.at, at > pausedAt { lines.append("| paused → end-of-utterance score update | \(ms(at - pausedAt)) |") }
        print("[bench ears]\n" + lines.joined(separator: "\n"))
        let transcript = log.compactMap { if case .transcript(let text, _, _) = $0.event { text } else { nil } }.last ?? ""
        print("[bench ears] transcript: \(transcript)")
        #expect(first("started") != nil)
        #expect(last("paused") != nil)
    }
}

private actor ArrivalLog {
    private(set) var items: [(event: SpeechInputEvent, at: TimeInterval)] = []
    func record(_ event: SpeechInputEvent, at time: TimeInterval) {
        if event.kind != "level" { items.append((event, time)) }
    }
}
