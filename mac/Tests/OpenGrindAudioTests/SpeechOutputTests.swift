import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindAudio

/// Renders an offline `AudioIO` in pseudo real time (10 ms every 10 ms), standing in for the
/// sound card so playback timing, positions and fades can be checked without a device. The mouth's
/// clock is the driver's (`clock`): it moves with what was rendered, so a busy machine that holds
/// the driver back never looks like a device that stopped rendering.
private actor RenderDriver {
    private(set) var output: [Float] = []
    private var task: Task<Void, Never>?
    let rate: Double
    nonisolated let clock: RenderClock

    init(rate: Double) {
        self.rate = rate
        clock = RenderClock(rate: rate)
    }

    func start(_ audio: AudioIO) {
        let frames = Int(rate / 100)
        let clock = clock
        task = Task.detached { [weak self] in
            let start = Date()
            var rendered = 0
            while !Task.isCancelled {  // waits: a fake device rendering at real speed
                guard let block = try? audio.renderOffline(frames: frames) else { return }
                rendered += frames
                clock.add(frames)
                await self?.append(block)
                let due = Double(rendered) / (self?.rate ?? 48_000)
                let wait = due - Date().timeIntervalSince(start)
                if wait > 0 { try? await Task.sleep(nanoseconds: UInt64(wait * 1e9)) }
            }
        }
    }

    func stop() { task?.cancel() }
    private func append(_ block: [Float]) { output += block }

    /// The longest run of silence between the first and last sound, in 10 ms windows.
    func longestSilence() -> Double {
        let window = Int(rate / 100)
        let loud = stride(from: 0, to: output.count - window, by: window).map { i in (output[i..<(i + window)].map(abs).max() ?? 0) > 0.01 }
        guard let first = loud.firstIndex(of: true), let last = loud.lastIndex(of: true) else { return 0 }
        var longest = 0, run = 0
        for isLoud in loud[first...last] {
            run = isLoud ? 0 : run + 1
            longest = max(longest, run)
        }
        return Double(longest) / 100
    }

    /// Seconds of output louder than −40 dBFS, in 10 ms windows.
    func audibleSeconds(from: Double = 0) -> Double {
        let window = Int(rate / 100)
        var count = 0
        var i = Int(from * rate)
        while i + window <= output.count {
            let peak = output[i..<(i + window)].map(abs).max() ?? 0
            if peak > 0.01 { count += 1 }
            i += window
        }
        return Double(count) / 100
    }
}

/// Seconds of audio a `RenderDriver` has rendered so far. A sleeper is resumed by the render that
/// reaches its deadline, so it waits for the frames themselves, never on the wall clock.
private final class RenderClock: InterviewClock, @unchecked Sendable {
    private struct Sleeper {
        let id: UUID
        let deadline: TimeInterval
        let continuation: CheckedContinuation<Void, any Error>
    }

    private let lock = NSLock()
    private var rendered = 0
    private var sleepers: [Sleeper] = []
    private let rate: Double

    init(rate: Double) { self.rate = rate }

    func add(_ frames: Int) {
        let due: [Sleeper] = lock.withLock {
            rendered += frames
            let now = Double(rendered) / rate
            let due = sleepers.filter { $0.deadline <= now }
            sleepers.removeAll { $0.deadline <= now }
            return due
        }
        for sleeper in due { sleeper.continuation.resume() }
    }

    var now: TimeInterval { lock.withLock { Double(rendered) / rate } }

    func sleep(until deadline: TimeInterval) async throws {
        let id = UUID()
        try await withTaskCancellationHandler {
            try await withCheckedThrowingContinuation { (continuation: CheckedContinuation<Void, any Error>) in
                enum Outcome { case waiting, due, cancelled }
                let outcome: Outcome = lock.withLock {
                    if Task.isCancelled { return .cancelled }
                    if Double(rendered) / rate >= deadline { return .due }
                    sleepers.append(Sleeper(id: id, deadline: deadline, continuation: continuation))
                    return .waiting
                }
                switch outcome {
                case .waiting: break
                case .due: continuation.resume()
                case .cancelled: continuation.resume(throwing: CancellationError())
                }
            }
        } onCancel: {
            let sleeper: Sleeper? = lock.withLock {
                guard let index = sleepers.firstIndex(where: { $0.id == id }) else { return nil }
                return sleepers.remove(at: index)
            }
            sleeper?.continuation.resume(throwing: CancellationError())
        }
    }
}

private func chunks(_ texts: [String], gap: Duration = .zero) -> AsyncStream<String> {
    AsyncStream { continuation in
        Task {
            for text in texts {
                if gap > .zero { try? await Task.sleep(for: gap) }
                continuation.yield(text)
            }
            continuation.finish()
        }
    }
}

@Suite(.serialized) struct SpeechOutputTests {
    private func setUp(
        cache: PhraseCache = PhraseCache(directory: nil), engine: any TTSEngine = ToneTTS(), fallback: (any TTSEngine)? = nil,
        configuration: LocalSpeechOutput.Configuration = .init(), wallClock: Bool = false
    ) async throws -> (AudioIO, RenderDriver, LocalSpeechOutput, EventLog<PlaybackEvent>) {
        let audio = AudioIO(mode: .offline(sampleRate: 48_000))
        try audio.start()
        let driver = RenderDriver(rate: 48_000)
        await driver.start(audio)
        let output = LocalSpeechOutput(audio: audio, engine: engine, cache: cache, clock: wallClock ? TestClock() : driver.clock, configuration: configuration, fallback: fallback)
        let log = EventLog<PlaybackEvent>()
        await log.follow(output.events)
        return (audio, driver, output, log)
    }

    @Test func aLinePlaysToTheEndAndReportsWhatWasHeard() async throws {
        let (_, driver, output, log) = try await setUp()
        let id = UUID()
        await output.speak(id: id, chunks: chunks(["Okay.", "What happens if it's empty?"], gap: .milliseconds(50)))
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        guard case .started(let startedID, _) = events.first else {
            Issue.record("first event: \(String(describing: events.first))")
            return
        }
        #expect(startedID == id)
        let progress = events.compactMap { if case .progress(_, let text, _) = $0 { text } else { nil } }
        #expect(progress.count >= 3)
        // Progress only ever grows, word by word, and ends on the whole line.
        for (a, b) in zip(progress, progress.dropFirst()) { #expect(b.hasPrefix(a)) }
        #expect(progress.last == "Okay. What happens if it's empty?")
        #expect(events.last == .finished(id: id, heardText: "Okay. What happens if it's empty?", completed: true, at: lastTime(events)))

        // ToneTTS speaks 60 ms per character: 5 + 27 characters ≈ 1.92 s of tone.
        let audible = await driver.audibleSeconds()
        #expect(abs(audible - 1.92) < 0.08, "audible \(audible) s")
    }

    @Test func stopFadesOutAndReportsAPrefix() async throws {
        let (_, driver, output, log) = try await setUp()
        let id = UUID()
        let line = "This is a long line that the candidate is going to interrupt halfway through."
        await output.speak(id: id, chunks: chunks([line]))
        _ = await log.waitFor { $0.contains { if case .progress(_, let text, _) = $0 { text.split(separator: " ").count >= 3 } else { false } } }
        await output.stop(id: nil)
        // The fade's steps are real sleeps, which a busy Mac stretches, so silence counts from the end of the stop, not from the ask.
        let stopped = await driver.output.count
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        try await Task.sleep(for: .milliseconds(200))
        await driver.stop()

        guard case .finished(_, let heard, let completed, _) = events.last else {
            Issue.record("last event: \(String(describing: events.last))")
            return
        }
        #expect(!completed)
        #expect(line.hasPrefix(heard))
        #expect(heard.split(separator: " ").count >= 3)
        #expect(heard.count < line.count)
        // Silent once the fade is over, give or take a render quantum or two.
        let after = Double(stopped) / 48_000 + 0.05
        let tail = await driver.audibleSeconds(from: after)
        #expect(tail == 0, "audible for \(tail) s after the fade")
    }

    @Test func linesQueueAndPlayInOrder() async throws {
        let (_, driver, output, log) = try await setUp()
        let first = UUID(), second = UUID()
        await output.speak(id: first, chunks: chunks(["First line."]))
        await output.speak(id: second, chunks: chunks(["Second."]))
        let events = await log.waitFor { $0.filter { if case .finished = $0 { true } else { false } }.count == 2 }
        await driver.stop()
        let order = events.compactMap { event -> String? in
            switch event {
            case .started(let id, _): id == first ? "start1" : "start2"
            case .finished(let id, _, _, _): id == first ? "end1" : "end2"
            default: nil
            }
        }
        #expect(order == ["start1", "end1", "start2", "end2"])
    }

    @Test func stoppingAQueuedLineRemovesOnlyIt() async throws {
        let (_, driver, output, log) = try await setUp()
        let first = UUID(), second = UUID()
        await output.speak(id: first, chunks: chunks(["First line."]))
        await output.speak(id: second, chunks: chunks(["Second."]))
        await output.stop(id: second)
        let events = await log.waitFor { $0.contains { if case .finished(first, _, true, _) = $0 { true } else { false } } }
        await driver.stop()
        #expect(events.contains(.finished(id: second, heardText: "", completed: false, at: finishedTime(events, second))))
        #expect(!events.contains { if case .started(second, _) = $0 { true } else { false } })
    }

    @Test func cachedPhrasesStartSoonerThanSynthesis() async throws {
        let cache = PhraseCache(directory: nil)
        // A slow engine: 40 ms per 80 ms piece.
        let said = Recorder<String>()
        let slow = ToneTTS(pieceDelay: .milliseconds(40), said: said)
        await cache.prepare(["Mm-hm."], with: slow)
        said.reset()
        let audio = AudioIO(mode: .offline(sampleRate: 48_000))
        try audio.start()
        let driver = RenderDriver(rate: 48_000)
        await driver.start(audio)
        let clock = driver.clock
        let output = LocalSpeechOutput(audio: audio, engine: slow, cache: cache, clock: clock)
        let log = EventLog<PlaybackEvent>()
        await log.follow(output.events)

        let asked = clock.now
        await output.speak(id: UUID(), chunks: chunks(["Mm-hm."]))
        let events = await log.waitFor { $0.contains { if case .started = $0 { true } else { false } } }
        await driver.stop()
        guard case .started(_, let at) = events.first else {
            Issue.record("no start")
            return
        }
        #expect(said.items.isEmpty, "played from the cache: nothing synthesised")
        // Cached and trimmed: playback begins within the scheduling lead and a tick.
        withinBudget(at - asked < 0.08, "started \(at - asked) s after speak")
    }

    // MARK: - Short sentences

    @Test func aShortSentenceIsSaidWithTheNextOne() async throws {
        let said = Recorder<String>()
        let (_, driver, output, log) = try await setUp(engine: ToneTTS(shortestSentenceWords: 6, said: said))
        let id = UUID()
        await output.speak(id: id, chunks: chunks(["Hi Asha, I'm Pooja.", "This is a relaxed session.", "Ready?"], gap: .milliseconds(20)))
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        // The greeting waits for the next sentence; a short last sentence is said on its own.
        #expect(said.items == ["Hi Asha, I'm Pooja. This is a relaxed session.", "Ready?"])
        let line = "Hi Asha, I'm Pooja. This is a relaxed session. Ready?"
        #expect(events.last == .finished(id: id, heardText: line, completed: true, at: lastTime(events)))
    }

    @Test func aShortSentenceInThePhraseCachePlaysAlone() async throws {
        let said = Recorder<String>()
        let engine = ToneTTS(shortestSentenceWords: 6, said: said)
        let cache = PhraseCache(directory: nil)
        await cache.store(try await engine.render("Okay."), for: "Okay.", engine: engine, persist: false)
        said.reset()
        let (_, driver, output, log) = try await setUp(cache: cache, engine: engine)
        let id = UUID()
        await output.speak(id: id, chunks: chunks(["Okay.", "What happens if it's empty?"]))
        _ = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        #expect(said.items == ["What happens if it's empty?"])
    }

    // MARK: - When the voice or the engine fails

    @Test func aSentenceTheVoiceFailsOnIsSaidByTheFallback() async throws {
        let flaky = FlakyTTS(failing: ["What happens if it's empty?"])
        let (audio, driver, output, log) = try await setUp(engine: flaky, fallback: ToneTTS(engineID: "fallback"))
        let problems = Recorder<String>()
        audio.observe { if case .problem(let message) = $0 { problems.append(message) } }
        let id = UUID()
        await output.speak(id: id, chunks: chunks(["Okay.", "What happens if it's empty?"]))
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        #expect(events.last == .finished(id: id, heardText: "Okay. What happens if it's empty?", completed: true, at: lastTime(events)))
        // Both sentences were heard: 32 characters of tone at 60 ms each.
        let audible = await driver.audibleSeconds()
        #expect(abs(audible - 1.92) < 0.08, "audible \(audible) s")
        #expect(problems.items.count == 1, "\(problems.items)")
    }

    @Test func aSentenceNoVoiceCouldSayIsNotReportedAsHeard() async throws {
        // The first sentence fails and there is no fallback: the second still plays, and is all
        // that was heard.
        let flaky = FlakyTTS(failing: ["Okay."])
        let (_, driver, output, log) = try await setUp(engine: flaky)
        let id = UUID()
        await output.speak(id: id, chunks: chunks(["Okay.", "What happens if it's empty?"]))
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        #expect(events.contains { if case .started(id, _) = $0 { true } else { false } }, "\(events)")
        let progress = events.compactMap { if case .progress(_, let text, _) = $0 { text } else { nil } }
        #expect(progress.last == "What happens if it's empty?")
        #expect(events.last == .finished(id: id, heardText: "What happens if it's empty?", completed: false, at: lastTime(events)))
    }

    @Test func aBargeInAfterASilentFirstSentenceReportsWhatPlayed() async throws {
        let line = "This is a long line that the candidate is going to interrupt halfway through."
        let (_, driver, output, log) = try await setUp(engine: FlakyTTS(failing: ["Okay."]))
        await output.speak(id: UUID(), chunks: chunks(["Okay.", line]))
        _ = await log.waitFor { $0.contains { if case .progress(_, let text, _) = $0 { text.split(separator: " ").count >= 3 } else { false } } }
        await output.stop(id: nil)
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        guard case .finished(_, let heard, let completed, _) = events.last else {
            Issue.record("last event: \(String(describing: events.last))")
            return
        }
        #expect(!completed)
        #expect(line.hasPrefix(heard) && heard.split(separator: " ").count >= 3, "heard \(heard.debugDescription)")
    }

    // MARK: - Pace

    private func paced(rate: Double, pause: Double = 0) -> LocalSpeechOutput.Configuration {
        var configuration = LocalSpeechOutput.Configuration()
        configuration.speakingRate = rate
        configuration.sentencePause = pause
        return configuration
    }

    @Test func aSlowerLineLastsLongerAndIsHeardWhole() async throws {
        let (_, driver, output, log) = try await setUp(configuration: paced(rate: 0.85))
        let id = UUID()
        await output.speak(id: id, chunks: chunks(["Okay.", "What happens if it's empty?"], gap: .milliseconds(50)))
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        let progress = events.compactMap { if case .progress(_, let text, _) = $0 { text } else { nil } }
        for (a, b) in zip(progress, progress.dropFirst()) { #expect(b.hasPrefix(a)) }
        #expect(events.last == .finished(id: id, heardText: "Okay. What happens if it's empty?", completed: true, at: lastTime(events)))
        // 1.92 s of tone at 0.85 is 2.26 s.
        let audible = await driver.audibleSeconds()
        #expect(abs(audible - 1.92 / 0.85) < 0.08, "audible \(audible) s")
    }

    @Test func aStoppedSlowerLineReportsTheWordsThatPlayed() async throws {
        let (_, driver, output, log) = try await setUp(configuration: paced(rate: 0.85))
        let line = "aaaa bbbb cccc dddd eeee ffff gggg hhhh iiii jjjj."
        await output.speak(id: UUID(), chunks: chunks([line]))
        _ = await log.waitFor { $0.contains { if case .progress(_, let text, _) = $0 { text.split(separator: " ").count >= 4 } else { false } } }
        await output.stop(id: nil)
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        try await Task.sleep(for: .milliseconds(150))
        await driver.stop()

        guard case .finished(_, let heard, false, _) = events.last else {
            Issue.record("last event: \(String(describing: events.last))")
            return
        }
        #expect(line.hasPrefix(heard))
        // The words heard are the share of the stretched tone that played (50 characters at 60 ms, over 0.85), give or take one.
        let played = await driver.audibleSeconds()
        let expected = played / (Double(line.count) * 0.06 / 0.85) * 10
        #expect(abs(Double(heard.split(separator: " ").count) - expected) <= 1.2, "heard \"\(heard)\" after \(played) s")
    }

    @Test func aPaceChangedMidLineReachesTheNextSentence() async throws {
        let (_, driver, output, log) = try await setUp(configuration: paced(rate: 1))
        let id = UUID()
        // The second sentence comes after the change, as a reply's next sentence would.
        await output.speak(id: id, chunks: chunks(["Okay.", "What happens if it's empty?"], gap: .milliseconds(400)))
        _ = await log.waitFor { $0.contains { if case .started = $0 { true } else { false } } }
        await output.setPace(rate: 0.5, sentencePause: 0)
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        let progress = events.compactMap { if case .progress(_, let text, _) = $0 { text } else { nil } }
        for (a, b) in zip(progress, progress.dropFirst()) { #expect(b.hasPrefix(a)) }
        #expect(events.last == .finished(id: id, heardText: "Okay. What happens if it's empty?", completed: true, at: lastTime(events)))
        // "Okay." at its own pace (0.3 s), the rest at half (1.62 s becomes 3.24 s).
        let audible = await driver.audibleSeconds()
        #expect(abs(audible - (0.3 + 1.62 / 0.5)) < 0.1, "audible \(audible) s")
    }

    @Test func aPaceChangedMidSentenceIsHeardWithinAFractionOfASecond() async throws {
        let (_, driver, output, log) = try await setUp(configuration: paced(rate: 1))
        let id = UUID()
        let line = "aaaa bbbb cccc dddd eeee ffff gggg hhhh iiii jjjj."
        await output.speak(id: id, chunks: chunks([line]))
        _ = await log.waitFor { $0.contains { if case .started = $0 { true } else { false } } }
        await output.setPace(rate: 0.5, sentencePause: 0)
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()

        #expect(events.last == .finished(id: id, heardText: line, completed: true, at: lastTime(events)))
        // 3 s of tone at its own pace. At most the 0.3 s scheduled ahead, and what played before the change, keeps it; the
        // rest plays at half.
        let audible = await driver.audibleSeconds()
        #expect(audible > 0.5 + (3 - 0.5) / 0.5 - 0.1 && audible < 3 / 0.5 + 0.1, "audible \(audible) s")
    }

    @Test func aPauseSeparatesTheSentencesOfALine() async throws {
        func gap(pause: Double) async throws -> Double {
            let (_, driver, output, log) = try await setUp(configuration: paced(rate: 1, pause: pause))
            await output.speak(id: UUID(), chunks: chunks(["Okay.", "Right."]))
            _ = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
            await driver.stop()
            return await driver.longestSilence()
        }
        let without = try await gap(pause: 0)
        let with = try await gap(pause: 0.4)
        #expect(abs(with - without - 0.4) < 0.03, "silence between sentences: \(without) s, then \(with) s")
    }

    @Test func aLineEndsWhenTheEngineIsNotRendering() async throws {
        // On the wall's clock: the driver's own stands still while nothing renders.
        let (audio, driver, output, log) = try await setUp(wallClock: true)
        // The engine is down (a device change it couldn't restart from): nothing renders.
        audio.stop()
        let id = UUID()
        await output.speak(id: id, chunks: chunks(["Okay.", "What happens if it's empty?"]))
        let events = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()
        // Delivered as text: the line is on screen even though nothing could be heard.
        #expect(events == [.finished(id: id, heardText: "Okay. What happens if it's empty?", completed: true, at: lastTime(events))], "\(events)")
    }

    // MARK: - Cushion

    @Test func aLineThatStartsWithAShortPieceDoesNotBreakAfterIt() async throws {
        // A first piece of 160 ms (40 of them silence), then 320 ms every 180 ms: made 1.8 times faster than it plays, but the second
        // piece comes after the first has played out, as Pocket TTS's did on a slow PC.
        let engine = ToneTTS(pieceDelay: .milliseconds(180), pieceSeconds: 0.32, firstPieceSeconds: 0.16)
        let (_, driver, output, log) = try await setUp(engine: engine)
        await output.speak(id: UUID(), chunks: chunks(["A sentence of about forty characters ok."]))
        _ = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()
        let silence = await driver.longestSilence()
        #expect(silence <= 0.01, "a break of \(silence) s")
    }

    @Test func aVoiceSlowerThanThePacePlaysEachSentenceWhole() async throws {
        // 80 ms of speech every 100 ms: the speaker would catch up partway through any sentence started early.
        let engine = ToneTTS(pieceDelay: .milliseconds(100))
        let (audio, driver, output, log) = try await setUp(engine: engine)
        let problems = Recorder<String>()
        audio.observe { if case .problem(let message) = $0 { problems.append(message) } }
        await output.speak(id: UUID(), chunks: chunks(["Twenty five characters ok."]))
        _ = await log.waitFor { $0.contains { if case .finished = $0 { true } else { false } } }
        await driver.stop()
        let silence = await driver.longestSilence()
        #expect(silence <= 0.01, "a break of \(silence) s")
        try await eventually("the too-slow notice") { !problems.items.isEmpty }
        #expect(problems.items == [LocalSpeechOutput.tooSlow], "\(problems.items)")
    }

    @Test func aFastVoiceStartsAsSoonAsBefore() async throws {
        let (_, driver, output, log) = try await setUp()
        let asked = driver.clock.now
        await output.speak(id: UUID(), chunks: chunks(["What happens if it's empty?"]))
        let events = await log.waitFor { $0.contains { if case .started = $0 { true } else { false } } }
        await driver.stop()
        guard case .started(_, let at) = events.first else {
            Issue.record("no start")
            return
        }
        // Three 5 ms pieces make the cushion: the line starts within the lead, a tick and the tone's own 40 ms of silence.
        withinBudget(at - asked < 0.15, "started \(at - asked) s after speak")
    }

    @Test func theSpeedIsLearnedFromTheSentencesMade() {
        let speed = SynthesisSpeed()
        #expect(speed.estimate(engine: "pocket") == .init(rate: nil, longestWait: nil, secondsPerCharacter: HeardText.secondsPerCharacter))
        // 0.16 s, then 0.32 s every 0.16 s: twice real time, 0.16 s the longest wait.
        let arrivals = (0..<5).map { SynthesisSpeed.Arrival(at: 1 + Double($0) * 0.16, seconds: $0 == 0 ? 0.16 : 0.32) }
        speed.record(engine: "pocket", arrivals: arrivals, characters: 25)
        let estimate = speed.estimate(engine: "pocket")
        #expect(abs((estimate.rate ?? 0) - 2) < 1e-9)
        #expect(abs((estimate.longestWait ?? 0) - 0.16) < 1e-9)
        // 1.44 s over 25 characters moves the guess of 0.065 s a third of the way to 0.0576.
        #expect(abs(estimate.secondsPerCharacter - (0.065 + 0.3 * (1.44 / 25 - 0.065))) < 1e-9)
        #expect(speed.estimate(engine: "system").rate == nil)
    }
}

@Suite(.serialized) struct AudioIORecoveryTests {
    @Test func aRestartThatFailsIsTriedAgain() async throws {
        let audio = AudioIO(mode: .offline(sampleRate: 48_000))
        try audio.start()
        let events = Recorder<String>()
        audio.observe { event in
            switch event {
            case .problem: events.append("problem")
            case .graphRebuilt: events.append("rebuilt")
            case .routeChanged: break
            }
        }
        audio.failNextStarts(2)
        audio.simulateConfigurationChange()
        // Two failures: retried after 0.3 s, then 1 s.
        let deadline = ContinuousClock.now + hangLimit
        while !events.items.contains("rebuilt"), ContinuousClock.now < deadline { try await Task.sleep(for: .milliseconds(20)) }  // waits: bounded by hangLimit

        #expect(events.items == ["problem", "rebuilt"])
        #expect(audio.isRunning)
        let before = audio.playbackSampleTime ?? 0
        _ = try audio.renderOffline(frames: 4_800)
        #expect((audio.playbackSampleTime ?? 0) > before)
    }

    @Test func theFirstBlockAfterCaptureStartsIsMarked() async throws {
        let ring = SampleRingBuffer(minimumCapacity: 1 << 14)
        let wake = DispatchSemaphore(value: 0)
        let resampler = StreamingResampler(inputRate: 16_000, outputRate: 16_000)
        let flags = Recorder<Bool>()
        let handler: AudioIO.CaptureHandler = { _, afterGap in flags.append(afterGap) }
        func capture(blocks: Int) async throws {
            let thread = Thread { AudioIO.captureLoop(ring: ring, wake: wake) { (resampler, handler) } }
            thread.start()
            for _ in 0..<blocks {
                // One block at a time, each read before the next is written: two in the ring at once would be read as one.
                let read = flags.items.count
                _ = ring.write([Float](repeating: 0.1, count: 160))
                wake.signal()
                try await eventually("the block was read") { flags.items.count == read + 1 }
            }
            thread.cancel()
            wake.signal()
            try await eventually("the capture thread ended") { thread.isFinished }
        }
        try await capture(blocks: 3)
        try await capture(blocks: 2)  // a device change restarted capture
        #expect(flags.items == [true, false, false, true, false])
    }
}

private func lastTime(_ events: [PlaybackEvent]) -> TimeInterval {
    if case .finished(_, _, _, let at) = events.last { return at }
    return -1
}

private func finishedTime(_ events: [PlaybackEvent], _ id: UUID) -> TimeInterval {
    for event in events { if case .finished(id, _, _, let at) = event { return at } }
    return -1
}
