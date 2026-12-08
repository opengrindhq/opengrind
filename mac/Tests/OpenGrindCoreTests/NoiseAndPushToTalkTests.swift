import Foundation
import Testing
@testable import OpenGrindCore

/// Evidence as the noise bench measured it (docs/mac/modules/audio.md § Noise that became words).
enum Heard {
    /// A plain "Yes." into a laptop microphone: Silero certain, the recogniser sure.
    static let plainYes = SpeechEvidence(speechSeconds: 0.3, voicedSeconds: 0.5, peakVoice: 1, meanVoice: 1, peakAboveFloorDB: 40, recognizerConfidence: 0.9)
    /// A very quiet "Yes." (−45 dBFS): little speech by Silero's count, but all of it voice.
    static let quietYes = SpeechEvidence(speechSeconds: 0.15, voicedSeconds: 0.14, peakVoice: 1, meanVoice: 0.99, peakAboveFloorDB: 14, recognizerConfidence: 0.75)
    /// A soft "Hello?" the recogniser heard as "Club.", unsure of it, with Silero certain.
    static let unsureButVoice = SpeechEvidence(speechSeconds: 0.2, voicedSeconds: 0.14, peakVoice: 1, meanVoice: 0.97, peakAboveFloorDB: 16, recognizerConfidence: 0.42)
    /// A chair creak heard as "Mm.".
    static let chair = SpeechEvidence(speechSeconds: 0.26, voicedSeconds: 0.18, peakVoice: 0.56, meanVoice: 0.28, peakAboveFloorDB: 19, recognizerConfidence: 0.66, streamingHeard: false)
    /// An alert sound heard as "Okay.": Silero half sure, the recogniser unsure.
    static let alert = SpeechEvidence(speechSeconds: 0.18, voicedSeconds: 0.24, peakVoice: 0.85, meanVoice: 0.81, peakAboveFloorDB: 31, recognizerConfidence: 0.56, streamingHeard: false)
    /// A real "Seven." in a recorded Learn session, 4.2 s after "…which number sits in third
    /// place?": both recognisers heard it, Silero barely did.
    static let seven = SpeechEvidence(speechSeconds: 0.6, voicedSeconds: 0.14, peakVoice: 0.78, meanVoice: 0.37, peakAboveFloorDB: 79, recognizerConfidence: 0.77)
    /// A real "Hello." (31 Oct): the recogniser sure, no partial.
    static let hello = SpeechEvidence(speechSeconds: 0.18, voicedSeconds: 0.08, peakVoice: 0.88, meanVoice: 0.72, peakAboveFloorDB: 61, recognizerConfidence: 0.81, streamingHeard: false)
}

@Suite struct NoiseFilterTests {
    let filter = NoiseFilter()

    @Test func aPlainShortAnswerCounts() {
        #expect(filter.noiseReason(text: "Yes.", evidence: Heard.plainYes) == nil)
        #expect(filter.noiseReason(text: "Okay.", evidence: Heard.quietYes) == nil, "quiet, but Silero is certain it was a voice")
        #expect(filter.noiseReason(text: "Club.", evidence: Heard.unsureButVoice) == nil, "the recogniser's doubt doesn't outweigh a certain voice")
    }

    @Test func weakShortFragmentsAreNoise() {
        #expect(filter.noiseReason(text: "Mm.", evidence: Heard.chair) == "1 word, 0.18 s voiced, voice 0.28")
        #expect(filter.noiseReason(text: "Okay.", evidence: Heard.alert) == "1 word, 0.24 s voiced, recogniser 0.56")
        #expect(filter.noiseReason(text: "Be okay.", evidence: Heard.chair) != nil)
    }

    @Test func threeWordsOrEnoughSpeechAlwaysCount() {
        #expect(filter.noiseReason(text: "That is it.", evidence: Heard.chair) == nil)
        var long = Heard.chair
        long.voicedSeconds = 0.4
        #expect(filter.noiseReason(text: "Mm.", evidence: long) == nil)
    }

    @Test func withoutEvidenceNothingIsNoise() {
        #expect(filter.noiseReason(text: "Mm.", evidence: nil) == nil)
        var off = filter
        off.isEnabled = false
        #expect(off.noiseReason(text: "Mm.", evidence: Heard.chair) == nil)
    }

    // MARK: Context (amended 31 Oct)

    let afterQuestion = FragmentContext(answersQuestion: true)

    @Test func aWordBothRecognisersHeardAnswersAQuestion() {
        #expect(filter.verdict(text: "Seven.", evidence: Heard.seven) == .noise(reason: "1 word, 0.14 s voiced, voice 0.37"))
        #expect(filter.verdict(text: "Seven.", evidence: Heard.seven, context: afterQuestion) == .turn)
    }

    @Test func aBorderlineWordAfterAQuestionIsUnclear() {
        var unsure = Heard.seven
        unsure.recognizerConfidence = 0.5
        #expect(filter.verdict(text: "Seven.", evidence: unsure, context: afterQuestion) == .unclear(reason: "1 word, 0.14 s voiced, voice 0.37, recogniser 0.50"))
        #expect(filter.verdict(text: "Hello.", evidence: Heard.hello, context: afterQuestion) == .unclear(reason: "1 word, 0.08 s voiced, voice 0.72"), "no partial, but the recogniser is sure")
    }

    @Test func noiseAfterAQuestionIsStillNoise() {
        // No partial and a recogniser no surer than the bench's noises.
        #expect(filter.verdict(text: "Mm.", evidence: Heard.chair, context: afterQuestion) == .noise(reason: "1 word, 0.18 s voiced, voice 0.28"))
        #expect(filter.verdict(text: "Okay.", evidence: Heard.alert, context: afterQuestion) == .noise(reason: "1 word, 0.24 s voiced, recogniser 0.56"))
    }

    @Test func theThirtiethsPhantomsStillDropWithNoQuestion() {
        for text in ["Be okay.", "Orfend.", "That is", "Mm.", "That's", "Some five."] {
            for evidence in [Heard.chair, Heard.alert, Heard.seven, Heard.hello] {
                #expect(filter.verdict(text: text, evidence: evidence, context: FragmentContext(sessionVoices: [0.95, 0.9, 1])) != .turn, "\(text)")
            }
        }
    }

    @Test func weakVoiceIsJudgedAgainstTheSessionsOwn() {
        #expect(filter.calibratedStrongVoice([]) == 0.8)
        #expect(filter.calibratedStrongVoice([0.3, 0.3]) == 0.8, "too few turns to judge the microphone by")
        #expect(filter.calibratedStrongVoice([1, 1, 1]) == 0.8, "never stricter than the fixed line")
        #expect(abs(filter.calibratedStrongVoice([0.6, 0.62, 0.3, 0.95]) - 0.519) < 0.001, "85% of the median, 0.61")
        #expect(filter.calibratedStrongVoice([0.3, 0.32, 0.35]) == 0.45, "never below the floor")

        var right = Heard.hello
        right.meanVoice = 0.55
        right.recognizerConfidence = 0.9
        #expect(filter.verdict(text: "Right.", evidence: right) != .turn)
        #expect(filter.verdict(text: "Right.", evidence: right, context: FragmentContext(sessionVoices: [0.6, 0.62, 0.65])) == .turn)
        var noisy = NoiseFilter()
        noisy.strongVoice = 0.7
        #expect(noisy.calibratedStrongVoice([0.95, 0.95, 0.95]) == 0.7, "a room's lower line stays the ceiling")
    }
}

@Suite(.serialized) struct EngineNoiseTests {
    /// One utterance with its evidence, as the ears send it: the evidence just before the transcript.
    func say(_ h: Harness, _ text: String, evidence: SpeechEvidence, score: Double = 0.95) async throws {
        let input = try #require(h.input)
        let start = h.clock.now
        input.send(.speechStarted(at: start))
        try await eventually { await h.engine.turn != nil }
        try await h.advance(by: 0.25)
        let pause = h.clock.now
        input.send(.paused(at: pause))
        input.send(.turnScore(probability: score, at: pause))
        input.send(.evidence(evidence))
        input.send(.transcript(text: text, start: start, end: pause))
        try await eventually {
            let turn = await h.engine.turn
            return turn == nil || turn?.decoded == text
        }
    }

    @Test func aNoiseFragmentIsDroppedAndLogged() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        try await say(h, "Mm.", evidence: Heard.chair)
        try await h.advance(by: 1)
        try await eventually { await h.engine.turn == nil }
        await settle()  // quiet: no reply, not even a speculative one
        #expect(h.talker.requestCount == 1, "no reply, not even a speculative one")
        let snap = await h.snapshot()
        #expect(snap.transcript.map(\.speaker) == [.interviewer])
        #expect(snap.droppedFragments.map(\.text) == ["Mm."])
        #expect(snap.droppedFragments.first?.evidence == Heard.chair)
        #expect(h.sink.events.contains { if case .fragmentDropped("Mm.", _) = $0.kind { true } else { false } })
        #expect(h.sink.events.contains { $0.kind == .speechInput(event: .evidence(Heard.chair)) })
        #expect(h.input!.commitCount == 1, "the ears start a fresh turn")
    }

    /// A recorded Learn session: a turn's reply was cancelled when speech began just
    /// after it, and that speech ("Okay.", then an empty one) was dropped. The reply never came
    /// until they asked "Hello, are you there?".
    @Test(arguments: ["Okay.", ""]) func aReplyCancelledForNoiseIsStillGiven(_ noise: String) async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        let gate = Gate()
        h.talker.enqueue(.text("Never heard.", gate: gate))
        try await h.say("Can you show it to me on board?", score: 0.9)
        try await h.advance(by: 0.75)
        try await eventually { await h.snapshot().interviewer == .thinking }
        h.talker.enqueue("Sure, here it is.")
        try await say(h, noise, evidence: Heard.chair)
        try await eventually { h.talker.cancelledCount == 1 }
        try await h.advance(by: 1)
        try await h.spokenLine(2)
        gate.open()
        #expect(h.output!.lines[1].text == "Sure, here it is.")
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["Can you show it to me on board?"])
        #expect(await h.snapshot().transcript.filter { $0.speaker == .candidate }.map(\.text) == ["Can you show it to me on board?"])
    }

    @Test func aPlainYesIsAnswered() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Great, go ahead.")
        try await say(h, "Yes.", evidence: Heard.plainYes)
        try await h.advance(by: 1)
        try await h.spokenLine(2)
        let snap = await h.snapshot()
        #expect(snap.transcript.map(\.text).contains("Yes."))
        #expect(snap.droppedFragments.isEmpty)
    }

    // The intro ends "Any questions before you start?": a question is pending after it.

    @Test func aWordAnsweringTheQuestionIsAnswered() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Right, seven.")
        try await h.advance(by: 4)
        try await say(h, "Seven.", evidence: Heard.seven)
        try await h.advance(by: 1)
        try await h.spokenLine(2)
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["Seven."])
        #expect(await h.snapshot().droppedFragments.isEmpty)
    }

    @Test func theSameWordWithNoQuestionIsDropped() async throws {
        let h = try Harness()
        try await h.startThroughIntro("Hi, I'm Sam. The problem is on your screen; take your time reading it.")
        try await say(h, "Seven.", evidence: Heard.seven)
        try await h.advance(by: 1)
        try await eventually("the word is dropped") { await h.snapshot().droppedFragments.map(\.text) == ["Seven."] }
        #expect(h.talker.requestCount == 1)
        #expect(await h.snapshot().droppedFragments.map(\.text) == ["Seven."])
    }

    @Test func theSameWordLongAfterTheQuestionIsDropped() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        try await h.advance(by: 9)
        try await say(h, "Seven.", evidence: Heard.seven)
        try await h.advance(by: 1)
        try await eventually("the word is dropped") { await h.snapshot().droppedFragments.map(\.text) == ["Seven."] }
        #expect(h.talker.requestCount == 1)
        #expect(await h.snapshot().droppedFragments.map(\.text) == ["Seven."])
    }

    @Test func aBorderlineWordAfterTheQuestionReachesTheTalkerAsUnclear() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Seven?")
        var unsure = Heard.seven
        unsure.recognizerConfidence = 0.5
        try await say(h, "Seven.", evidence: unsure)
        try await h.advance(by: 1)
        try await h.spokenLine(2)
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["[possibly said: \"Seven.\" (unclear)]"])
        let snap = await h.snapshot()
        #expect(!snap.transcript.contains { $0.speaker == .candidate })
        #expect(snap.transcript.contains { $0.speaker == .event && $0.text == "[possibly said: \"Seven.\" (unclear)]" })
        #expect(snap.droppedFragments.first?.reason.hasSuffix("passed on as unclear") == true)
    }

    @Test func aMicrophoneThatScoresLowIsJudgedByItsOwnVoice() async throws {
        let h = try Harness(settings: {
            var s = EngineSettings()
            s.thinkerSchedule.enabled = false
            s.speculativeStart = false
            return s
        }())
        try await h.startThroughIntro("Hi, I'm Sam. The problem is on your screen; take your time reading it.")
        let low = SpeechEvidence(speechSeconds: 2, voicedSeconds: 1.2, peakVoice: 0.9, meanVoice: 0.5, peakAboveFloorDB: 40, recognizerConfidence: 0.9)
        for (i, text) in ["I think we keep a heap.", "A min heap of size k.", "The top is the answer."].enumerated() {
            h.talker.enqueue("Okay.")
            try await say(h, text, evidence: low)
            try await h.advance(by: 1)
            try await h.spokenLine(i + 2)
        }
        // 0.5 × 0.85 is under the floor: the line is 0.45, and a "Right." at 0.48 counts.
        h.talker.enqueue("Go on.")
        var right = Heard.hello
        right.meanVoice = 0.48
        try await say(h, "Right.", evidence: right)
        try await h.advance(by: 1)
        try await h.spokenLine(5)
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["Right."])
    }

    @Test func theRoomMeasurementReachesTheSnapshot() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        let room = RoomMeasurement(outcome: .measured, seconds: 2, floorDB: -64, noiseDB: -58, peakVoice: 0.2, marginDB: 10, thresholdDB: -54)
        h.input!.send(.roomMeasured(room))
        try await eventually { await h.snapshot().room == room }
    }
}

/// The room is measured before the interviewer's first line. On 31 Oct the intro
/// played 0.9–1.8 s into every interview, before the microphone had given the ears 0.25 s of
/// audio, and every measurement ended "too short" with nothing measured.
@Suite(.serialized) struct EngineRoomWaitTests {
    static let room = RoomMeasurement(outcome: .measured, seconds: 2, floorDB: -64, noiseDB: -58, peakVoice: 0.2, marginDB: 10, thresholdDB: -54)

    @Test func theIntroWaitsForTheRoomMeasurement() async throws {
        let h = try Harness(measuresRoom: true)
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually("intro written") { await h.engine.utterance?.feedDone == true }
        try await h.advance(by: 2.5)
        #expect(h.output!.lines.isEmpty, "the intro waits while the room is measured")
        #expect(!h.input!.speakingCalls.contains(true), "and the ears aren't told the interviewer is speaking")
        #expect(await h.phase() == .intro)

        h.input!.send(.roomMeasured(Self.room))
        try await eventually("intro spoken") { h.output!.lines.count == 1 }
        try await eventually { h.input!.speakingCalls == [true, false] }
        try await eventually { await h.phase() == .clarify }
        #expect(await h.snapshot().transcript.first?.text == Harness.intro)
    }

    @Test func noMeasurementWaitsAtMostTheLimit() async throws {
        let h = try Harness(measuresRoom: true)
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually("intro written") { await h.engine.utterance?.feedDone == true }
        try await h.advance(by: 2.75)
        #expect(h.output!.lines.isEmpty)
        try await h.advance(by: 0.25)
        try await eventually("intro spoken at the limit") { h.output!.lines.count == 1 }
        try await eventually { await h.phase() == .clarify }
    }

    @Test func earsThatDontMeasureDontHoldTheIntro() async throws {
        let h = try Harness()
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually("intro spoken at once") { h.output!.lines.count == 1 }
    }

    @Test func aLineDroppedWhileWaitingIsNeverSpoken() async throws {
        let h = try Harness(measuresRoom: true)
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually("intro written") { await h.engine.utterance?.feedDone == true }
        await h.engine.pause()
        h.input!.send(.roomMeasured(Self.room))
        try await eventually { await h.snapshot().room == Self.room }
        #expect(h.output!.lines.isEmpty)
    }
}

@Suite(.serialized) struct EnginePushToTalkTests {
    func harness() throws -> Harness {
        var s = EngineSettings()
        s.thinkerSchedule.enabled = false
        s.pushToTalk = true
        return try Harness(settings: s)
    }

    @Test func aPauseWhileHeldIsNotTheEndAndReleaseEndsAtOnce() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Okay, go on.")
        await h.engine.setTalkHeld(true)
        try await h.say("I think we sort it first.", score: 0.99)
        try await h.advance(by: 3)
        await settle()  // quiet: no reply while the key is held
        #expect(h.talker.requestCount == 1, "held: a confident pause, three seconds of silence, still their turn")

        await h.engine.setTalkHeld(false)
        try await eventually("reply on release") { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["I think we sort it first."])
    }

    @Test func releasingMidWordEndsTheTurnWhenItsTextArrives() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        await h.engine.setTalkHeld(true)
        let input = try #require(h.input)
        let start = h.clock.now
        input.send(.speechStarted(at: start))
        input.send(.partial(text: "so the answer is", at: start))
        try await eventually { await h.engine.turn != nil }
        try await h.advance(by: 1)
        await h.engine.setTalkHeld(false)
        let released = h.clock.now
        // The ears end the speech on the release and decode it: well within the transcript wait.
        try await h.advance(by: 0.1, step: 0.05)
        input.send(.paused(at: released))
        input.send(.turnScore(probability: 0.2, at: released))
        input.send(.transcript(text: "So the answer is six.", start: start, end: released))
        try await eventually("reply") { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["So the answer is six."], "a low score and no silence don't hold a released turn")
    }

    @Test func pressingAgainBeforeTheTextArrivesCarriesTheTurnOn() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        await h.engine.setTalkHeld(true)
        h.input!.send(.speechStarted(at: h.clock.now))
        try await eventually { await h.engine.turn != nil }
        try await h.advance(by: 0.5)
        await h.engine.setTalkHeld(false)
        await h.engine.setTalkHeld(true)
        try await h.advance(by: 2)
        await settle()  // quiet: no reply while the key is held again
        #expect(h.talker.requestCount == 1, "held again: the pause is theirs, however long")
        #expect(await h.engine.turn?.released == false)
    }

    @Test func heldTurnsAreNeverNoise() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        await h.engine.setTalkHeld(true)
        try await EngineNoiseTests().say(h, "Mm.", evidence: Heard.chair)
        await h.engine.setTalkHeld(false)
        try await eventually { h.talker.requestCount == 2 }
        #expect(await h.snapshot().droppedFragments.isEmpty)
    }

    @Test func holdingOverTheInterviewerTakesTheFloor() async throws {
        let h = try Harness(outputMode: .manual, settings: {
            var s = EngineSettings()
            s.thinkerSchedule.enabled = false
            s.pushToTalk = true
            return s
        }())
        try await h.startThroughIntro()
        h.talker.enqueue("So the first thing to notice is that values can repeat. That matters for how you store them.")
        await h.engine.setTalkHeld(true)
        try await h.say("Where should I start?", score: 0.9)
        await h.engine.setTalkHeld(false)
        let output = try #require(h.output)
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        try await eventually { await h.engine.utterance?.audibleAt != nil }
        await h.engine.setTalkHeld(true)
        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "wait", at: h.clock.now))
        try await eventually("taken over on the onset") { await h.engine.utterance?.stopRequested == true }
    }
}
