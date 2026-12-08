import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindAudio

/// Real models, real audio. Downloads ~1.5 GB on first run (into ~/Library/Application Support
/// and ~/.cache/fluidaudio), so it only runs with `OPENGRIND_AUDIO_MODELS=1`. Never opens the
/// microphone: speech is synthesised and fed through `FileSpeechInput`.
@Suite(.enabled(if: ProcessInfo.processInfo.environment["OPENGRIND_AUDIO_MODELS"] == "1"), .serialized)
struct ModelIntegrationTests {
    static let models = ModelManager()
    static let sentence = "I think I would use a hash map to store the complement of each number, and then check it as I go."
    static let question = "Can I assume that the input array always fits in memory?"

    private func listen(to audio: [Float], models: SpeechModels) async throws -> [SpeechInputEvent] {
        let input = FileSpeechInput(models: models)
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try await input.start()
        await input.inject(samples: audio)
        await input.waitUntilIdle()
        try await Task.sleep(for: .milliseconds(100))
        await input.stop()
        return await log.events.filter { $0.kind != "level" }
    }

    /// Checks the structural promises of the event stream: it opens with `speechStarted`, every
    /// `paused` is followed by a score and then a transcript before speech resumes, and the last
    /// transcript matches the reference closely.
    private func checkRoundTrip(_ events: [SpeechInputEvent], reference: String, speechStart: Double, speechEnd: Double, label: String) {
        let summary = events.map { event -> String in
            switch event {
            case .speechStarted(let at): String(format: "started %.2f", at)
            case .paused(let at): String(format: "paused %.2f", at)
            case .resumed(let at): String(format: "resumed %.2f", at)
            case .turnScore(let p, let at): String(format: "score %.3f @%.2f", p, at)
            case .transcript(let text, let start, let end): String(format: "transcript %.2f–%.2f “%@”", start, end, text)
            case .partial(let text, let at): String(format: "partial %.2f “%@”", at, text)
            case .level: "level"
            case .problem(let message): "PROBLEM \(message)"
            case .evidence(let evidence): "evidence \(evidence.summary)"
            case .roomMeasured(let room): "room \(room.summary)"
            }
        }
        print("[\(label)]\n  " + summary.joined(separator: "\n  "))

        #expect(!events.contains { $0.kind == "problem" }, "\(label): problems reported")
        guard case .speechStarted(let started) = events.first else {
            Issue.record("\(label): first event is \(String(describing: events.first))")
            return
        }
        #expect(abs(started - speechStart) < 0.1, "\(label): started at \(started), speech at \(speechStart)")

        var expectingAnalysis = false
        var sawScore = false
        for event in events {
            switch event.kind {
            case "paused": expectingAnalysis = true; sawScore = false
            case "score": sawScore = true
            case "transcript":
                #expect(expectingAnalysis && sawScore, "\(label): transcript without a preceding pause and score")
                expectingAnalysis = false
            case "resumed": expectingAnalysis = false
            default: break
            }
        }
        let pauses = events.compactMap { if case .paused(let at) = $0 { at } else { nil } }
        #expect(abs((pauses.last ?? 0) - speechEnd) < 0.15, "\(label): last pause at \(pauses.last ?? 0), speech ended \(speechEnd)")

        let transcripts = events.compactMap { if case .transcript(let text, _, _) = $0 { text } else { nil } }
        let wer = AudioBench.wordErrorRate(reference: reference, hypothesis: transcripts.last ?? "")
        #expect(wer <= 0.1, "\(label): WER \(wer) for “\(transcripts.last ?? "")”")
        let partials = events.compactMap { if case .partial(let text, _) = $0 { text } else { nil } }
        #expect(!partials.isEmpty, "\(label): no partials")
        let partialWER = AudioBench.wordErrorRate(reference: reference, hypothesis: partials.last ?? "")
        #expect(partialWER <= 0.3, "\(label): streaming WER \(partialWER) for “\(partials.last ?? "")”")
    }

    private func speechSpan(_ audio: [Float], offset: Double) -> (start: Double, end: Double) {
        let span = SpeechTrimmer.speechSpan(audio, sampleRate: 16_000, thresholdDB: -40)!
        return (offset + Double(span.lowerBound) / 16_000, offset + Double(span.upperBound) / 16_000)
    }

    @Test func modelManagerPreparesEverythingEssential() async throws {
        let manager = Self.models
        await manager.prepare()
        for model in ModelManager.Model.essential {
            #expect(await manager.status(of: model) == .ready, "\(model)")
            #expect(manager.isDownloaded(model), "\(model) not found on disk")
        }
        // A second input gets its own streaming recogniser, not the warm one already handed out.
        let first = try await manager.makeStreamingTranscriber()
        let second = try await manager.makeStreamingTranscriber()
        #expect(first !== second)
    }

    @Test func pocketTTSRoundTripThroughTheEars() async throws {
        let engine = PocketTTSEngine(manager: Self.models.pocket, temperature: 0)  // deterministic audio
        try await engine.prepare()
        let speech = StreamingResampler.resample(try await engine.render(Self.sentence).samples, from: 24_000, to: 16_000)
        let models = try await Self.models.speechModels(vocabularyBoost: false)
        let events = try await listen(to: silence(seconds: 0.6) + speech + silence(seconds: 1.5), models: models)
        let span = speechSpan(speech, offset: 0.6)
        checkRoundTrip(events, reference: Self.sentence, speechStart: span.start, speechEnd: span.end, label: "PocketTTS")

        // A complete sentence should read as a finished turn.
        let finalScore = events.compactMap { if case .turnScore(let p, _) = $0 { p } else { nil } }.last ?? 0
        #expect(finalScore > 0.5, "final turn score \(finalScore)")
    }

    @Test func systemVoiceRoundTripThroughTheEars() async throws {
        let engine = SystemTTSEngine()
        let audio = try await engine.render(Self.sentence)
        let speech = StreamingResampler.resample(audio.samples, from: audio.sampleRate, to: 16_000)
        let models = try await Self.models.speechModels(vocabularyBoost: false)
        let events = try await listen(to: silence(seconds: 0.6) + speech + silence(seconds: 1.5), models: models)
        let span = speechSpan(speech, offset: 0.6)
        checkRoundTrip(events, reference: Self.sentence, speechStart: span.start, speechEnd: span.end, label: "System voice \(engine.voiceID)")
    }

    /// Smart Turn on a whole statement vs the same audio cut mid-sentence. The renderings must be
    /// deterministic: PocketTTS at its default temperature (0.7) samples a different prosody each
    /// run, and one run in four scored the *whole* sentence 0.16 and the cut one 0.75. So: the
    /// system voice (deterministic) and PocketTTS at temperature 0. Measured on 29 Oct 2026:
    /// system 0.308 vs 0.033, PocketTTS 0.978 vs 0.007. The compact system voice's flat ending
    /// keeps its whole sentence under 0.5, so only the ordering is asserted for it.
    @Test(arguments: ["system", "pocket-t0"])
    func aSentenceCutOffMidwayScoresLowerThanTheWholeOne(engineName: String) async throws {
        let engine: any TTSEngine = engineName == "system"
            ? SystemTTSEngine()
            : PocketTTSEngine(manager: Self.models.pocket, temperature: 0)
        try await engine.prepare()
        let audio = try await engine.render(Self.sentence)
        let speech = StreamingResampler.resample(audio.samples, from: audio.sampleRate, to: 16_000)
        let span = SpeechTrimmer.speechSpan(speech, sampleRate: 16_000, thresholdDB: -40)!
        let detector = try await Self.models.smartTurn()
        let whole = try await detector.predict(Array(speech[..<span.upperBound]) + silence(seconds: 0.2)).probability
        // Cut at 45%: mid-sentence ("…store the comp-"), no final fall in pitch, no closure.
        let cut = Int(Double(span.lowerBound) + Double(span.count) * 0.45)
        let partial = try await detector.predict(Array(speech[..<cut]) + silence(seconds: 0.2)).probability
        print(String(format: "[Smart Turn] %@: whole sentence %.3f, cut at 45%% %.3f", engineName, whole, partial))
        #expect(whole > partial + 0.2)
        if engineName == "pocket-t0" { #expect(whole > 0.5) }
    }

    /// Recorded, not asserted: yes/no questions end with a rise, and on synthetic speech Smart
    /// Turn barely separates a whole question from a cut one (see docs/mac/modules/audio.md).
    @Test(arguments: ["system", "pocket-t0"])
    func aQuestionsRisingEnd(engineName: String) async throws {
        let engine: any TTSEngine = engineName == "system"
            ? SystemTTSEngine()
            : PocketTTSEngine(manager: Self.models.pocket, temperature: 0)
        try await engine.prepare()
        let audio = try await engine.render(Self.question)
        let speech = StreamingResampler.resample(audio.samples, from: audio.sampleRate, to: 16_000)
        let span = SpeechTrimmer.speechSpan(speech, sampleRate: 16_000, thresholdDB: -40)!
        let detector = try await Self.models.smartTurn()
        let whole = try await detector.predict(Array(speech[..<span.upperBound]) + silence(seconds: 0.2)).probability
        let cut = Int(Double(span.lowerBound) + Double(span.count) * 0.45)
        let partial = try await detector.predict(Array(speech[..<cut]) + silence(seconds: 0.2)).probability
        print(String(format: "[Smart Turn] %@: whole question %.3f, cut at 45%% %.3f", engineName, whole, partial))
        #expect((0...1).contains(whole))
    }

    @Test func twoTurnsWithACommitBetween() async throws {
        let engine = PocketTTSEngine(manager: Self.models.pocket, temperature: 0)  // deterministic audio
        try await engine.prepare()
        let first = StreamingResampler.resample(try await engine.render("Can I assume the array is sorted?").samples, from: 24_000, to: 16_000)
        let second = StreamingResampler.resample(try await engine.render("Then I would use two pointers.").samples, from: 24_000, to: 16_000)
        let input = FileSpeechInput(models: try await Self.models.speechModels(vocabularyBoost: false))
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try await input.start()
        await input.inject(samples: silence(seconds: 0.5) + first + silence(seconds: 1.2))
        await input.waitUntilIdle()
        await input.commitTurn()
        await input.inject(samples: second + silence(seconds: 1.2))
        await input.waitUntilIdle()
        try await Task.sleep(for: .milliseconds(100))
        let events = await log.events
        let transcripts = events.compactMap { if case .transcript(let text, _, _) = $0 { text } else { nil } }
        let starts = events.filter { $0.kind == "started" }.count
        print("[Two turns] \(transcripts)")
        #expect(starts == 2)
        #expect(AudioBench.wordErrorRate(reference: "Can I assume the array is sorted?", hypothesis: transcripts.first ?? "") <= 0.15)
        #expect(AudioBench.wordErrorRate(reference: "Then I would use two pointers.", hypothesis: transcripts.last ?? "") <= 0.15)
    }

    @Test func clonedVoiceIsCachedAndSpeaks() async throws {
        // Clone from the system voice's rendering of a few sentences: no recording needed.
        let system = SystemTTSEngine()
        let reference = try await system.render("This is a reference recording for the voice clone. It should be several seconds long, spoken clearly, with no music behind it.")
        let directory = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-clone-\(UUID().uuidString)")
        try AudioPaths.ensureDirectory(directory)
        defer { try? FileManager.default.removeItem(at: directory) }
        let wav = directory.appendingPathComponent("reference.wav")
        try AudioFileReader.write(reference.samples, sampleRate: reference.sampleRate, to: wav)

        let engine = PocketTTSEngine(voice: .cloned(from: wav), manager: Self.models.pocket, paths: AudioPaths(root: directory))
        try await engine.prepare()
        #expect(FileManager.default.fileExists(atPath: directory.appendingPathComponent("voices/\(engine.voiceID)-\(PocketTTSEngine.pack).bin").path))
        let audio = try await engine.render("What happens if the array is empty?")
        let transcript = try await Self.models.makeTurnTranscriber(vocabularyBoost: false)
            .transcribe(StreamingResampler.resample(audio.samples, from: 24_000, to: 16_000))
        print("[Clone] \(engine.voiceID): “\(transcript)”")
        #expect(AudioBench.wordErrorRate(reference: "What happens if the array is empty?", hypothesis: transcript) <= 0.15)
    }
}
