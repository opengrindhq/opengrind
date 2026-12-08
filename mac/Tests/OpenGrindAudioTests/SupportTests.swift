import CoreAudio
import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindAudio

@Suite struct SampleRingBufferTests {
    @Test func wrapsAroundAndKeepsOrder() {
        let ring = SampleRingBuffer(minimumCapacity: 10)
        #expect(ring.capacity == 16)
        var next: Float = 0
        var read: [Float] = []
        for _ in 0..<20 {
            let block = (0..<7).map { _ -> Float in next += 1; return next }
            #expect(ring.write(block) == 7)
            read += ring.readAll()
        }
        #expect(read == (1...140).map(Float.init))
        #expect(ring.dropped == 0)
    }

    @Test func dropsWhatDoesntFitInsteadOfBlocking() {
        let ring = SampleRingBuffer(minimumCapacity: 8)
        #expect(ring.write([Float](repeating: 1, count: 6)) == 6)
        #expect(ring.write([Float](repeating: 2, count: 6)) == 2)
        #expect(ring.dropped == 4)
        #expect(ring.readAll() == [1, 1, 1, 1, 1, 1, 2, 2])
    }

    @Test func survivesAProducerAndAConsumerOnDifferentThreads() async {
        let ring = SampleRingBuffer(minimumCapacity: 1 << 12)
        let total = 200_000
        let producer = Task.detached {
            var value: Float = 0
            var written = 0
            while written < total {
                let block = (0..<100).map { _ -> Float in value += 1; return value }
                var offset = 0
                while offset < block.count {
                    offset += block[offset...].withUnsafeBufferPointer { ring.write($0.baseAddress!, count: $0.count) }
                    if offset < block.count { await Task.yield() }
                }
                written += block.count
            }
        }
        var received: [Float] = []
        received.reserveCapacity(total)
        while received.count < total {
            received += ring.readAll()
            await Task.yield()
        }
        await producer.value
        #expect(received == (1...total).map(Float.init))
    }
}

@Suite struct ResamplerTests {
    private func sine(_ frequency: Double, rate: Double, seconds: Double) -> [Float] {
        (0..<Int(rate * seconds)).map { Float(sin(2 * .pi * frequency * Double($0) / rate)) * 0.5 }
    }

    private func zeroCrossings(_ x: ArraySlice<Float>) -> Int {
        zip(x, x.dropFirst()).filter { ($0 < 0) != ($1 < 0) }.count
    }

    @Test(arguments: [48_000.0, 44_100.0, 24_000.0])
    func downsamplesTo16kPreservingPitchAndLevel(rate: Double) {
        let output = StreamingResampler.resample(sine(1_000, rate: rate, seconds: 1), from: rate, to: 16_000)
        #expect(abs(output.count - 16_000) <= 32)
        // 1 kHz → 2000 zero crossings per second; skip the filter's edges.
        let middle = output[1_600..<14_400]
        #expect(abs(Double(zeroCrossings(middle)) - 1_600) <= 4)
        let peak = middle.map(abs).max()!
        #expect(abs(peak - 0.5) < 0.02)
    }

    @Test func removesContentAboveTheNewNyquist() {
        // 7 kHz survives 16 kHz (Nyquist 8 kHz); 12 kHz must not alias down to 4 kHz.
        let output = StreamingResampler.resample(sine(12_000, rate: 48_000, seconds: 1), from: 48_000, to: 16_000)
        let rms = (output[1_600..<14_400].map { $0 * $0 }.reduce(0, +) / 12_800).squareRoot()
        #expect(rms < 0.005)
    }

    @Test func streamingInOddBlocksMatchesOneShot() {
        let input = sine(440, rate: 48_000, seconds: 0.5) + sine(2_000, rate: 48_000, seconds: 0.5)
        let oneShot = StreamingResampler.resample(input, from: 48_000, to: 16_000)
        let streaming = StreamingResampler(inputRate: 48_000, outputRate: 16_000)
        var pieces: [Float] = []
        var offset = 0
        var size = 37
        while offset < input.count {
            let end = min(input.count, offset + size)
            pieces += streaming.process(Array(input[offset..<end]))
            offset = end
            size = size * 7 % 1_013 + 13
        }
        pieces += streaming.flush()
        #expect(pieces.count == oneShot.count)
        let maxDifference = zip(pieces, oneShot).map { abs($0 - $1) }.max() ?? 0
        #expect(maxDifference < 1e-5)
    }

    @Test func resamplingTheMicrophoneIsCheap() {
        let input = sine(440, rate: 48_000, seconds: 10)
        let resampler = StreamingResampler(inputRate: 48_000, outputRate: 16_000)
        let start = Date()
        for block in stride(from: 0, to: input.count, by: 480) {
            _ = resampler.process(Array(input[block..<min(input.count, block + 480)]))
        }
        let perSecond = Date().timeIntervalSince(start) / 10
        print("[resampler] \(String(format: "%.2f", perSecond * 1000)) ms per second of 48 kHz audio in 10 ms blocks")
        // Measured alone: ~5 ms per second of audio. A speed budget, judged by jobs/local/local.sh budgets.
        withinBudget(perSecond < 0.05, "\(perSecond * 1000) ms per second of audio")
    }

    @Test func sameRateIsAPassThrough() {
        let input: [Float] = [0.1, -0.2, 0.3]
        #expect(StreamingResampler.resample(input, from: 16_000, to: 16_000) == input)
    }

    @Test func writesAndReadsBackAFile() throws {
        let url = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-\(UUID().uuidString).wav")
        defer { try? FileManager.default.removeItem(at: url) }
        let input = sine(500, rate: 24_000, seconds: 0.5)
        try AudioFileReader.write(input, sampleRate: 24_000, to: url)
        let read = try AudioFileReader.readMono(url, sampleRate: 16_000)
        #expect(abs(read.count - 8_000) <= 16)
    }
}

@Suite struct SampleClockTests {
    @Test func takesTheEarliestBoundSoJitterDoesNotMoveEvents() {
        var clock = SampleClock()
        // Blocks of 160 samples (10 ms) delivered with 0–30 ms of random-ish delay; origin is 5.0.
        let delays = [0.012, 0.030, 0.001, 0.022, 0.017, 0.004, 0.026]
        for (i, delay) in delays.enumerated() {
            let count = (i + 1) * 160
            clock.observe(sampleCount: count, at: 5.0 + Double(count) / 16_000 + delay)
        }
        #expect(abs(clock.time(ofSample: 0) - 5.001) < 1e-9)
        #expect(abs(clock.time(ofSample: 16_000) - 6.001) < 1e-9)
    }

    @Test func followsDriftThroughItsWindow() {
        var clock = SampleClock(window: 2)
        // The device clock runs 100 ppm slow against the system clock.
        for i in 1...1_000 {
            let count = i * 160
            clock.observe(sampleCount: count, at: Double(count) / 16_000 * 1.0001)
        }
        // After 10 s the origin estimate has moved with the drift (≈ 0.8 ms of it).
        #expect(clock.origin! > 0.0007)
    }
}

@Suite struct HeardTextTests {
    private func chunk(_ text: String, heard: Int, complete: Bool = true, start: Int = 0, end: Int = 1_000) -> HeardText.Chunk {
        HeardText.Chunk(text: text, speechStart: start, speechEnd: end, heardSamples: heard, complete: complete, sampleRate: 24_000)
    }

    @Test func nothingHeardIsEmpty() {
        #expect(HeardText.estimate([chunk("What happens if the array is empty?", heard: 0)]) == "")
    }

    @Test func completedChunksAreHeardWhole() {
        let heard = HeardText.estimate([chunk("Okay.", heard: 1_000), chunk("What happens next?", heard: 0)])
        #expect(heard == "Okay.")
    }

    @Test func aWordCountsOncePastItsMiddle() {
        // Weights (letters + 1): 4, 4, 6, 5 of 19; middles at 105, 316, 579 and 868 of 1000.
        let text = "one two three four"
        #expect(HeardText.estimate([chunk(text, heard: 100)]) == "")
        #expect(HeardText.estimate([chunk(text, heard: 110)]) == "one")
        #expect(HeardText.estimate([chunk(text, heard: 320)]) == "one two")
        #expect(HeardText.estimate([chunk(text, heard: 580)]) == "one two three")
        #expect(HeardText.estimate([chunk(text, heard: 999)]) == "one two three four")
    }

    @Test func leadingSilenceIsNotSpeech() {
        let text = "one two"
        // Speech spans 500…1000; at 600 we're 20% in — not yet past the middle of "one" (25%).
        #expect(HeardText.estimate([chunk(text, heard: 600, start: 500)]) == "")
        #expect(HeardText.estimate([chunk(text, heard: 700, start: 500)]) == "one")
    }

    @Test func anUnfinishedChunkIsEstimatedFromItsTextLength() {
        // 20 characters at 0.065 s/char ≈ 1.3 s = 31 200 samples at 24 kHz.
        let text = "aaaa bbbb cccc dddd."
        let heard = HeardText.estimate([chunk(text, heard: 10_000, complete: false, end: 9_600)])
        #expect(heard == "aaaa")
    }

    @Test func anUnfinishedChunkPlayedSlowerIsEstimatedLonger() {
        // At 0.85 the 31 200 samples become 36 706: the second word's middle moves from 11 700 to 13 765.
        let text = "aaaa bbbb cccc dddd."
        let normal = HeardText.Chunk(text: text, speechStart: 0, speechEnd: 9_600, heardSamples: 12_000, complete: false, sampleRate: 24_000)
        var slower = normal
        slower.speed = 0.85
        #expect(HeardText.estimate([normal]) == "aaaa bbbb")
        #expect(HeardText.estimate([slower]) == "aaaa")
    }

    @Test func theTimelineMapsPlaybackBackToChunks() {
        var timeline = PlaybackTimeline(after: 1_000)
        let a = timeline.reserve(500, chunk: 0, renderPosition: 0, lead: 100)
        let b = timeline.reserve(500, chunk: 0, renderPosition: 1_200, lead: 100)  // contiguous
        let c = timeline.reserve(300, chunk: 1, renderPosition: 3_000, lead: 100)  // synthesis fell behind: a gap
        #expect(a == 1_000)
        #expect(b == 1_500)
        #expect(c == 3_100)
        #expect(timeline.heard(chunk: 0, at: 1_700) == 700)
        #expect(timeline.heard(chunk: 0, at: 5_000) == 1_000)
        #expect(timeline.heard(chunk: 1, at: 3_000) == 0)
        #expect(timeline.heard(chunk: 1, at: 3_200) == 100)
        #expect(timeline.firstSample == 1_000)
        #expect(timeline.endSample == 3_400)
        // Sample 600 of chunk 0 is 100 into its second segment; chunk 1's sample 50 is past the gap.
        #expect(timeline.position(of: 600, inChunk: 0) == 1_600)
        #expect(timeline.position(of: 50, inChunk: 1) == 3_150)
        #expect(timeline.position(of: 300, inChunk: 1) == nil)
    }

    @Test func aPauseOpensBeforeALaterChunkOnly() {
        var timeline = PlaybackTimeline(after: 0)
        let a = timeline.reserve(500, chunk: 0, renderPosition: 0, lead: 100, gap: 400)  // the line's first sound: no pause
        let b = timeline.reserve(500, chunk: 0, renderPosition: 0, lead: 100, gap: 400)  // the same sentence goes on
        let c = timeline.reserve(300, chunk: 1, renderPosition: 0, lead: 100, gap: 400)  // the next sentence waits
        let d = timeline.reserve(300, chunk: 1, renderPosition: 0, lead: 100, gap: 400)
        #expect([a, b, c, d] == [100, 600, 1_500, 1_800])
        // The pause is silence on the timeline: nothing of either chunk plays in it.
        #expect(timeline.heard(chunk: 0, at: 1_400) == 1_000)
        #expect(timeline.heard(chunk: 1, at: 1_400) == 0)
        #expect(timeline.heard(chunk: 1, at: 1_600) == 100)
        #expect(timeline.position(of: 0, inChunk: 1) == 1_500)
    }

    @Test func aSentenceWithNothingAudibleDoesNotHideTheNext() {
        // The first sentence's synthesis failed (no sound); the second played to its middle.
        let silent = HeardText.Chunk(text: "Okay.", speechStart: 0, speechEnd: 0, heardSamples: 0, complete: true, sampleRate: 24_000, audible: false, failed: true)
        #expect(HeardText.estimate([silent, chunk("one two three four", heard: 580)]) == "one two three")
        // A sentence still being synthesised, silent so far, does stop the estimate.
        let pending = HeardText.Chunk(text: "Okay.", speechStart: 0, speechEnd: 0, heardSamples: 0, complete: false, sampleRate: 24_000, audible: false)
        #expect(HeardText.estimate([pending, chunk("one two", heard: 1_000)]) == "")
    }

    @Test func aSentenceWhoseVoiceFailedPartwayIsHeardOnlyAsFarAsItGot() {
        // 20 characters ≈ 31 200 samples of speech expected; the audio stopped at 9 600, all played.
        let failed = HeardText.Chunk(text: "aaaa bbbb cccc dddd.", speechStart: 0, speechEnd: 9_600, heardSamples: 9_600, complete: true,
                                     sampleRate: 24_000, failed: true)
        #expect(HeardText.estimate([failed, chunk("next", heard: 1_000)]) == "aaaa next")
    }
}

@Suite struct PhraseCacheTests {
    @Test func keysDependOnEngineVoiceAndTextButNotWhitespace() {
        let base = PhraseCache.key(engineID: "pocket", voiceID: "alba", text: "Mm-hm.")
        #expect(base == PhraseCache.key(engineID: "pocket", voiceID: "alba", text: "  Mm-hm.\n"))
        #expect(base != PhraseCache.key(engineID: "pocket", voiceID: "paul", text: "Mm-hm."))
        #expect(base != PhraseCache.key(engineID: "kokoro", voiceID: "alba", text: "Mm-hm."))
        #expect(base != PhraseCache.key(engineID: "pocket", voiceID: "alba", text: "Mm-hm?"))
        // New weights under the same voice name never replay the old weights' audio.
        #expect(base != PhraseCache.key(engineID: "pocket", voiceID: "alba", weightsID: "english_2026-10", text: "Mm-hm."))
        #expect(base.count == 64)
        #expect(PhraseCache.normalize("Take   your\ttime.") == "Take your time.")
    }

    @Test func rendersOncePersistsAndReloadsFromDisk() async throws {
        let directory = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-cache-\(UUID().uuidString)")
        defer { try? FileManager.default.removeItem(at: directory) }
        let engine = ToneTTS(pieceDelay: .zero)
        let cache = PhraseCache(directory: directory)
        #expect(await cache.prepare(["Okay.", "Take your time.", "Okay."], with: engine) == 2)
        #expect(await cache.prepare(["Okay."], with: engine) == 0)

        // A fresh cache (new app launch) finds it on disk.
        let reopened = PhraseCache(directory: directory)
        let audio = await reopened.audio(for: "Take your time.", engine: engine)
        #expect(audio != nil)
        #expect(audio?.sampleRate == 24_000)
        // Trimmed: the engine's 40 ms of leading silence is gone (30 ms margin kept).
        let lead = SpeechTrimmer.speechSpan(audio!.samples, sampleRate: 24_000)!.lowerBound
        #expect(lead <= Int(0.031 * 24_000))
        #expect(await reopened.audio(for: "Okay.", engine: ToneTTS(voiceID: "b")) == nil)
    }

    @Test func memoryTierEvictsLeastRecentlyUsed() async {
        let engine = ToneTTS()
        let cache = PhraseCache(directory: nil, memoryLimitBytes: 2 * 4 * 1_000)
        let audio = TTSAudio(samples: [Float](repeating: 0.1, count: 1_000), sampleRate: 24_000)
        await cache.store(audio, for: "a", engine: engine)
        await cache.store(audio, for: "b", engine: engine)
        _ = await cache.audio(for: "a", engine: engine)
        await cache.store(audio, for: "c", engine: engine)
        #expect(await cache.contains("a", engine: engine))
        #expect(await !cache.contains("b", engine: engine))
        #expect(await cache.contains("c", engine: engine))
    }
}

@Suite struct VocabularyAndScoringTests {
    @Test func identifiersGetTheirSpokenForm() {
        #expect(VocabularyTerms.spokenForm(of: "maxProfit") == "max profit")
        #expect(VocabularyTerms.spokenForm(of: "left_index") == "left index")
        #expect(VocabularyTerms.spokenForm(of: "isBST") == "is BST")
        #expect(VocabularyTerms.spokenForm(of: "parseHTTPResponse") == "parse HTTP response")
        #expect(VocabularyTerms.spokenForm(of: "Dijkstra") == "Dijkstra")
        #expect(VocabularyTerms.spokenForm(of: "two pointers") == "two pointers")
    }

    @Test func vocabularyIsDedupedTrimmedAndCapped() {
        let terms = ["  memoization ", "Memoization", "dp", "heap"] + (0..<100).map { "term\($0)" }
        let prepared = VocabularyTerms.prepare(terms)
        #expect(prepared.prefix(2) == ["memoization", "heap"])
        #expect(prepared.count == VocabularyTerms.maximumCount)
    }

    @Test func wordErrorRateIgnoresCaseAndPunctuation() {
        #expect(AudioBench.wordErrorRate(reference: "Okay. What's next?", hypothesis: "okay what's next") == 0)
        #expect(AudioBench.wordErrorRate(reference: "store the complement", hypothesis: "store the compliment") == 1.0 / 3)
        #expect(AudioBench.wordErrorRate(reference: "a b c d", hypothesis: "a c d e") == 0.5)
        #expect(AudioBench.wordErrorRate(reference: "a b", hypothesis: "") == 1)
    }

    @Test func outputRoutesAreClassifiedByTransport() {
        let classify = OutputRouteMonitor.classify
        #expect(classify(kAudioDeviceTransportTypeBuiltIn, OutputRouteMonitor.internalSpeakerDataSource, true) == .speakers)
        #expect(classify(kAudioDeviceTransportTypeBuiltIn, OutputRouteMonitor.headphonesDataSource, true) == .headphones)
        #expect(classify(kAudioDeviceTransportTypeBuiltIn, nil, false) == .speakers)
        #expect(classify(kAudioDeviceTransportTypeBluetooth, nil, true) == .headphones)
        #expect(classify(kAudioDeviceTransportTypeBluetoothLE, nil, false) == .headphones)
        #expect(classify(kAudioDeviceTransportTypeUSB, nil, true) == .headphones)
        #expect(classify(kAudioDeviceTransportTypeUSB, nil, false) == .unknown)
        #expect(classify(kAudioDeviceTransportTypeHDMI, nil, false) == .speakers)
        #expect(classify(kAudioDeviceTransportTypeAggregate, nil, true) == .unknown)
        // Reading the real default device opens nothing and must not crash.
        _ = OutputRouteMonitor.currentRoute()
    }
}

@Suite struct TimeStretcherTests {
    /// A voice-like test signal: a 140 Hz fundamental and two harmonics.
    private func voiced(seconds: Double, rate: Double) -> [Float] {
        (0..<Int(rate * seconds)).map { i in
            let t = Double(i) / rate
            return Float(0.3 * sin(2 * .pi * 140 * t) + 0.15 * sin(2 * .pi * 280 * t + 0.5) + 0.08 * sin(2 * .pi * 420 * t + 1.1))
        }
    }

    private func zeroCrossings(_ x: ArraySlice<Float>) -> Int {
        zip(x, x.dropFirst()).filter { ($0 < 0) != ($1 < 0) }.count
    }

    private func largestStep(_ x: ArraySlice<Float>) -> Float {
        zip(x, x.dropFirst()).map { abs($1 - $0) }.max() ?? 0
    }

    @Test(arguments: [0.72, 0.85, 1.15])
    func theOutputIsTheInputOverTheSpeed(speed: Double) {
        let input = voiced(seconds: 1.3, rate: 24_000)
        let output = TimeStretcher.stretch(input, speed: speed, sampleRate: 24_000)
        #expect(output.count == Int((Double(input.count) / speed).rounded()))
    }

    @Test(arguments: [0.72, 0.85, 1.15])
    func thePitchStays(speed: Double) {
        let rate = 24_000.0
        let input = voiced(seconds: 2, rate: rate)
        let output = TimeStretcher.stretch(input, speed: speed, sampleRate: rate)
        // Zero crossings per second in the middle second: the fundamental's, whatever the speed.
        let before = zeroCrossings(input[Int(0.5 * rate)..<Int(1.5 * rate)])
        let start = output.count / 2 - Int(rate / 2)
        let after = zeroCrossings(output[start..<(start + Int(rate))])
        #expect(abs(Double(after - before)) / Double(before) < 0.02, "\(before) crossings a second became \(after)")
    }

    @Test(arguments: [0.72, 0.85, 1.15])
    func theJoinsDoNotClick(speed: Double) {
        let input = voiced(seconds: 1.5, rate: 24_000)
        let output = TimeStretcher.stretch(input, speed: speed, sampleRate: 24_000)
        // A frame joined out of phase jumps; in phase, no step is bigger than the signal's own. The last 40 ms are left out:
        // there the input itself stops mid-wave, as it does when played as it is.
        let steepest = largestStep(input[...])
        let body = output[..<(output.count - 960)]
        #expect(largestStep(body) <= steepest * 1.1, "largest step \(largestStep(body)) against \(steepest)")
    }

    @Test func streamingInOddBlocksMatchesOneShot() {
        let input = voiced(seconds: 1, rate: 24_000)
        let oneShot = TimeStretcher.stretch(input, speed: 0.85, sampleRate: 24_000)
        let stretcher = TimeStretcher(speed: 0.85, sampleRate: 24_000)
        var streamed: [Float] = []
        var offset = 0
        for size in [1, 37, 1_920, 5, 4_000, 333].cycled(until: input.count) {
            let end = min(input.count, offset + size)
            streamed += stretcher.process(Array(input[offset..<end]))
            offset = end
            if offset == input.count { break }
        }
        streamed += stretcher.flush()
        #expect(streamed == oneShot)
        // Flushed, it starts a new stream from scratch.
        #expect(stretcher.process(input) + stretcher.flush() == oneShot)
    }

    @Test func outputComesWhileTheStreamIsStillArriving() {
        let stretcher = TimeStretcher(speed: 0.85, sampleRate: 24_000)
        let first = stretcher.process(voiced(seconds: 0.2, rate: 24_000))
        // 200 ms in: all but the last frame's worth of what it can be sure of is already out.
        #expect(first.count > Int(0.1 * 24_000))
    }

    @Test func stretchingIsMuchFasterThanSpeech() {
        let input = voiced(seconds: 10, rate: 24_000)
        let stretcher = TimeStretcher(speed: 0.85, sampleRate: 24_000)
        let start = Date()
        // Pieces the size PocketTTS yields (80 ms).
        for block in stride(from: 0, to: input.count, by: 1_920) {
            _ = stretcher.process(Array(input[block..<min(input.count, block + 1_920)]))
        }
        _ = stretcher.flush()
        let perSecond = Date().timeIntervalSince(start) / 10
        print("[stretcher] \(String(format: "%.2f", perSecond * 1000)) ms per second of 24 kHz speech")
        // It runs beside synthesis, which must stay ahead of playback. A speed budget, judged by jobs/local/local.sh budgets.
        withinBudget(perSecond < 0.1, "\(perSecond * 1000) ms per second of audio")
    }

    @Test func aSpeedChangedMidStreamPlaysTheRestAtTheNewPace() {
        let rate = 24_000.0
        let input = voiced(seconds: 2, rate: rate)
        let stretcher = TimeStretcher(speed: 1, sampleRate: rate, changeable: true)
        var output = stretcher.process(Array(input[..<Int(rate)]))
        stretcher.setSpeed(2)
        output += stretcher.process(Array(input[Int(rate)...])) + stretcher.flush()
        // The first second as it was, give or take the frames not yet out at the change; the second at twice the pace.
        #expect(abs(Double(output.count) - 1.5 * rate) < 0.05 * rate, "\(Double(output.count) / rate) s")
        // The pitch stays, and the join doesn't click.
        let after = zeroCrossings(output[output.count - Int(0.4 * rate)..<output.count - Int(0.05 * rate)])
        let before = zeroCrossings(input[Int(0.2 * rate)..<Int(0.55 * rate)])
        #expect(abs(Double(after - before)) / Double(before) < 0.03, "\(before) crossings became \(after)")
        #expect(largestStep(output[..<(output.count - 960)]) <= largestStep(input[...]) * 1.1)
    }

    @Test func aChangeableStretcherAtSpeedOneKeepsTheLength() {
        let input = voiced(seconds: 1, rate: 24_000)
        let stretcher = TimeStretcher(speed: 1, sampleRate: 24_000, changeable: true)
        #expect(!stretcher.isPassThrough)
        #expect((stretcher.process(input) + stretcher.flush()).count == input.count)
    }

    @Test func speedOneIsAPassThrough() {
        let input = voiced(seconds: 0.5, rate: 24_000)
        let stretcher = TimeStretcher(speed: 1, sampleRate: 24_000)
        #expect(stretcher.process(input) == input)
        #expect(stretcher.flush().isEmpty)
    }
}

private extension Array where Element == Int {
    /// The sizes over and over, enough of them to cover `total`.
    func cycled(until total: Int) -> [Int] {
        var out: [Int] = []
        var sum = 0
        while sum < total {
            for size in self where sum < total {
                out.append(size)
                sum += size
            }
        }
        return out
    }
}
