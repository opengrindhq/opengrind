import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindAudio

/// The ears end to end with fake models: event order, timing, fusion, commit and staleness.
@Suite struct SpeechPipelineTests {
    private func makeInput(
        turnEnd: (any TurnEndModel)? = FixedTurnEnd(value: 0.7),
        transcriber: (any TurnTranscriber)? = FakeTranscriber(),
        streaming: (any StreamingTranscriber)? = FakeStreaming(),
        configuration: SpeechInputConfiguration = .fileInput
    ) -> FileSpeechInput {
        FileSpeechInput(
            models: SpeechModels(voice: FakeVoice(), streaming: streaming, turnEnd: turnEnd, transcriber: transcriber),
            configuration: configuration)
    }

    private func run(_ input: FileSpeechInput, _ audio: [Float]) async -> [SpeechInputEvent] {
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try? await input.start()
        await input.inject(samples: audio)
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        return await log.events.filter { $0.kind != "level" && $0.kind != "evidence" }
    }

    @Test func oneUtteranceProducesEventsInOrderWithAudioTimes() async {
        let input = makeInput()
        let events = await run(input, silence(seconds: 0.5) + tone(seconds: 1.5) + silence(seconds: 1.0))

        let kinds = events.map(\.kind).filter { $0 != "partial" }
        #expect(kinds == ["started", "paused", "score", "transcript", "score"])
        #expect(events.first == .speechStarted(at: 0.5))
        #expect(events.contains(.paused(at: 2.0)))
        let scores = events.compactMap { if case .turnScore(let p, let at) = $0 { (p, at) } else { nil } }
        // Smart Turn's 0.7 first, then raised by Parakeet's end-of-utterance: 0.7 + 0.3 · 0.5.
        #expect(scores.map(\.0) == [0.7, 0.85])
        #expect(scores.allSatisfy { $0.1 == 2.0 })
        // The re-decode saw the turn from 0.3 s of pre-roll before the onset to the pause decision
        // (200 ms after the speech stopped): 0.2 s … 2.2 s.
        #expect(events.contains(.transcript(text: "audio 32000", start: 0.5, end: 2.0)))

        let partials = events.compactMap { if case .partial(let text, _) = $0 { text } else { nil } }
        #expect(partials.first == "word")
        #expect(partials.last == "word word word")
        // Partials stop before the pause is reported… more precisely, all come before "paused".
        let pausedIndex = events.firstIndex(of: .paused(at: 2.0))!
        #expect(events.lastIndex { $0.kind == "partial" }! < pausedIndex)
    }

    @Test func speechAfterAPauseResumesAndTheNextTranscriptCoversTheWholeTurn() async {
        let transcriber = FakeTranscriber()
        let input = makeInput(transcriber: transcriber)
        let events = await run(input, silence(seconds: 0.5) + tone(seconds: 1.0) + silence(seconds: 0.5) + tone(seconds: 0.8) + silence(seconds: 1.0))

        let kinds = events.map(\.kind).filter { $0 != "partial" && $0 != "score" }
        #expect(kinds == ["started", "paused", "transcript", "resumed", "paused", "transcript"])
        #expect(events.contains(.resumed(at: 2.0)))
        let transcripts = events.compactMap { if case .transcript(let text, let start, let end) = $0 { (text, start, end) } else { nil } }
        #expect(transcripts.count == 2)
        #expect(transcripts[1].1 == 0.5)
        #expect(transcripts[1].2 == 2.8)
        // Second decode: 0.2 s … 3.0 s, the whole turn so far.
        #expect(transcripts[1].0 == "audio 44800")

        // The streaming text carries across the pause: words from both stretches.
        let partials = events.compactMap { if case .partial(let text, _) = $0 { text } else { nil } }
        #expect(partials.last == "word word word word")
    }

    @Test func aCaptureGapDoesNotStampLaterSpeechEarly() async {
        let events = Recorder<SpeechInputEvent>()
        let pipeline = SpeechPipeline(
            models: SpeechModels(voice: FakeVoice(), streaming: nil, turnEnd: nil, transcriber: nil),
            configuration: .fileInput) { events.append($0) }
        /// Live delivery: 10 ms blocks, each 5 ms after its last sample was captured.
        func capture(_ samples: [Float], startingAt start: TimeInterval, afterGap: Bool = false) {
            for offset in stride(from: 0, to: samples.count, by: 160) {
                let block = Array(samples[offset..<min(samples.count, offset + 160)])
                let captured = start + Double(offset + block.count) / 16_000
                pipeline.ingest(block, capturedBy: captured + 0.005, afterGap: afterGap && offset == 0)
            }
        }
        capture(silence(seconds: 2), startingAt: 0)
        // A device change: no audio for 1.5 s, then capture restarts and the candidate speaks.
        capture(silence(seconds: 0.5) + tone(seconds: 1) + silence(seconds: 1), startingAt: 3.5, afterGap: true)
        await pipeline.drain()

        let started = events.items.compactMap { if case .speechStarted(let at) = $0 { at } else { nil } }
        let paused = events.items.compactMap { if case .paused(let at) = $0 { at } else { nil } }
        #expect(started.count == 1 && abs(started[0] - 4.0) < 0.03, "started at \(started)")
        #expect(paused.count == 1 && abs(paused[0] - 5.0) < 0.03, "paused at \(paused)")
    }

    @Test func commitStartsANewTurn() async {
        let input = makeInput()
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try? await input.start()
        await input.inject(samples: silence(seconds: 0.5) + tone(seconds: 1.0) + silence(seconds: 1.0))
        await input.waitUntilIdle()
        await input.commitTurn()
        await input.inject(samples: tone(seconds: 0.6) + silence(seconds: 1.0))
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        let events = await log.events.filter { $0.kind != "level" && $0.kind != "partial" && $0.kind != "score" && $0.kind != "evidence" }

        #expect(events.map(\.kind) == ["started", "paused", "transcript", "started", "paused", "transcript"])
        #expect(events[3] == .speechStarted(at: 2.5))
        // The new turn's transcript covers only the new speech (+ pre-roll).
        if case .transcript(let text, let start, let end) = events[5] {
            #expect(text == "audio 17600")  // 0.3 s pre-roll + 0.6 s speech + 0.2 s to the pause
            #expect(start == 2.5)
            #expect(end == 3.1)
        } else {
            Issue.record("expected a transcript, got \(events[5])")
        }
    }

    @Test func aPauseThatEndsBeforeItsAnalysisGetsNoScoreOrTranscript() async {
        var configuration = SpeechInputConfiguration.fileInput
        configuration.analysis = .concurrent
        let input = makeInput(turnEnd: SlowTurnEnd(), configuration: configuration)
        let events = await run(input, silence(seconds: 0.5) + tone(seconds: 1.0) + silence(seconds: 0.3) + tone(seconds: 1.0) + silence(seconds: 0.5))

        // The first pause's analysis was still running when the speech resumed: it is dropped.
        let kinds = events.map(\.kind).filter { $0 != "partial" }
        #expect(kinds.prefix(3) == ["started", "paused", "resumed"])
    }

    @Test func withoutTurnAndBatchModelsTheStreamingTextStandsIn() async {
        let input = makeInput(turnEnd: nil, transcriber: nil)
        let events = await run(input, silence(seconds: 0.5) + tone(seconds: 1.3) + silence(seconds: 1.0))
        let scores = events.compactMap { if case .turnScore(let p, _) = $0 { p } else { nil } }
        #expect(scores == [0.5, 0.75])
        #expect(events.contains { if case .transcript("word word word", 0.5, 1.8) = $0 { true } else { false } })
    }

    @Test func longTurnsReDecodeOnlySinceTheLastPause() async {
        var configuration = SpeechInputConfiguration.fileInput
        configuration.maxRedecodeSeconds = 2.0
        let transcriber = FakeTranscriber()
        let input = makeInput(transcriber: transcriber, configuration: configuration)
        let events = await run(input, silence(seconds: 0.5) + tone(seconds: 1.5) + silence(seconds: 0.5) + tone(seconds: 1.5) + silence(seconds: 1.0))
        let transcripts = events.compactMap { if case .transcript(let text, _, _) = $0 { text } else { nil } }
        // First pause: the whole 2.0 s turn (0.2…2.2 s). Second: the turn is 4.0 s, so only the
        // 2.0 s since the first decode point (2.2…4.2 s) is decoded and appended to its text.
        #expect(transcripts == ["audio 32000", "audio 32000 audio 32000"])
        #expect(await transcriber.calls == [32_000, 32_000])  // not 64 000: the whole turn
    }

    @Test func vocabularyReachesBothRecognisers() async {
        let transcriber = FakeTranscriber()
        let streaming = FakeStreaming()
        let input = makeInput(transcriber: transcriber, streaming: streaming)
        try? await input.start()
        await input.setVocabulary(["two pointers", "maxProfit"])
        await input.inject(samples: silence(seconds: 0.1))
        await input.waitUntilIdle()
        #expect(await transcriber.vocabulary == ["two pointers", "maxProfit"])
        #expect(await streaming.vocabulary == ["two pointers", "maxProfit"], "a streaming recogniser with keyterms gets them too")
    }

    @Test func levelMeterIsThrottledAndTracksLoudness() async {
        let input = makeInput()
        let log = EventLog<SpeechInputEvent>()
        await log.follow(input.events)
        try? await input.start()
        await input.inject(samples: silence(seconds: 1) + tone(seconds: 1))
        await input.waitUntilIdle()
        await log.catchUp(to: input.eventsSent)
        let levels = await log.events.compactMap { if case .level(let value) = $0 { value } else { nil } }
        #expect(levels.count >= 28 && levels.count <= 32, "\(levels.count) levels")  // 15 Hz over 2 s
        #expect(levels.first! == 0)
        #expect(levels.last! > 0.6)
    }
}

/// Smart Turn that takes 300 ms, to let the speech resume while it's still thinking.
struct SlowTurnEnd: TurnEndModel {
    func probability(turnAudio: [Float]) async throws -> Double {
        try await Task.sleep(for: .milliseconds(300))
        return 0.9
    }
}
