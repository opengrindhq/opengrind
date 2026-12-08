import Foundation
import Testing
@testable import OpenGrindCore

/// The user content of a request's last user message, block by block.
func lastUserBlocks(_ r: ChatRequest) -> [String] {
    guard let m = r.messages.last(where: { $0.role == .user }) else { return [] }
    return m.content.compactMap { if case .text(let t) = $0 { t } else { nil } }
}

func stateText(_ r: ChatRequest) -> String { r.messages.last?.text ?? "" }

// MARK: - Intro and turn-taking

@Suite(.serialized) struct EngineTurnTakingTests {
    @Test func introPresentsTheProblemAndMovesToClarify() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        let snap = await h.snapshot()
        #expect(snap.problemRevealed)
        #expect(snap.phase == .clarify)
        let r = try #require(h.talkerRequests.first)
        #expect(r.model == "claude-haiku-5-5" && r.thinking == .disabled && r.effort == .low && r.maxTokens == 250)
        #expect(r.purpose == .talker && r.system.count == 1 && r.system[0].cache)
        #expect(r.messages.first?.text == "[the candidate joins the call]")
        #expect(r.messages.last?.role == .system && r.messages.last?.turnScoped == true)
        #expect(stateText(r).contains("Open the interview"))
        let output = try #require(h.output)
        #expect(output.lines.first?.text.contains("It's on your screen now") == true)
        #expect(snap.transcript.first?.speaker == .interviewer)
        #expect(snap.transcript.first?.text == Harness.intro)
        #expect(output.prepared.contains("Okay.") && output.prepared.contains("I see.")
            && output.prepared.contains("Sorry, let me stop you there."))
        let input = try #require(h.input)
        #expect(input.started)
        try await eventually {
            input.vocabularyCalls.first == SpeechVocabulary.terms(dictionary: [], dossier: Fixtures.dossier.vocabulary, identifiers: [])
        }
        try await eventually { Array(input.speakingCalls.prefix(2)) == [true, false] }
        #expect(snap.usage.byPurpose[.talker]?.calls == 1)
        #expect(snap.estimatedCostUSD > 0)
    }

    @Test func clarifyingQuestionIsAnsweredWithASpeculativeStart() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("No, there's always at least one value.")
        try await h.say("Can the list be empty?", score: 0.9)
        try await eventually("speculative request") { h.talker.requestCount == 2 }
        await settle()  // quiet: nothing is spoken before the end of the turn
        #expect(h.output!.lines.count == 1, "nothing is spoken before end of turn")

        try await h.advance(by: 0.25)
        try await eventually("answer spoken") { h.output!.lines.count == 2 }
        try await eventually { await h.engine.utterance == nil }
        #expect(h.talker.requestCount == 2, "the speculative request was reused, not repeated")
        let r = h.talkerRequests[1]
        #expect(r.messages.map(\.role) == [.user, .system, .assistant, .user, .system])
        #expect(r.messages[2].text == Harness.intro)
        #expect(lastUserBlocks(r) == ["Can the list be empty?"])
        #expect(r.messages[3].cacheBreakpoint && !r.messages[0].cacheBreakpoint)
        let snap = await h.snapshot()
        #expect(snap.latestLatency?.speculative == true)
        #expect(snap.latestLatency?.firstAudioAt != nil)
        #expect(snap.transcript.map(\.speaker) == [.interviewer, .candidate, .interviewer])
        #expect(snap.transcript[1].text == "Can the list be empty?")
        #expect(h.input!.commitCount == 1)
    }

    @Test func speculativeRequestIsCancelledWhenTheCandidateResumes() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        let gate = Gate()
        h.talker.enqueue(.text("This should never be heard.", gate: gate))
        h.talker.enqueue("Okay. What does sorting cost you?")
        try await h.say("So I think we sort it", score: 0.7)
        try await eventually("speculative request") { h.talker.requestCount == 2 }

        h.input!.send(.resumed(at: h.clock.now))
        try await eventually("cancelled") { h.talker.cancelledCount == 1 }
        gate.open()
        try await h.advance(by: 1)
        #expect(h.output!.lines.count == 1)

        h.input!.send(.partial(text: "so i think we sort it and scan from both ends", at: h.clock.now))
        let pause = h.clock.now
        h.input!.send(.paused(at: pause))
        h.input!.send(.turnScore(probability: 0.9, at: pause))
        h.input!.send(.transcript(text: "So I think we sort it and scan from both ends.", start: 0, end: pause))
        try await eventually { h.talker.requestCount == 3 }
        try await h.advance(by: 0.75)   // a statement waits the mid-score silence even at 0.9
        try await h.spokenLine(2)
        #expect(h.output!.lines[1].text == "Okay. What does sorting cost you?")
        #expect(lastUserBlocks(h.talkerRequests[2]) == ["So I think we sort it and scan from both ends."])
        try await eventually { await h.engine.utterance == nil }
        let history = await h.engine.conversation.messages
        #expect(!history.contains { $0.text.contains("This should never") })
        #expect(history.filter { $0.role == .user }.last?.content == [.text("So I think we sort it and scan from both ends.")])
    }

    @Test func midScoreWaitsSevenHundredMilliseconds() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        try await h.say("I want to check all pairs first.", score: 0.55)
        try await h.advance(by: 0.5)
        await settle()  // quiet: no speculative start this early
        #expect(h.talker.requestCount == 1, "0.55 is below the speculative threshold and 0.5 s is too early")
        try await h.advance(by: 0.25)
        try await eventually { h.talker.requestCount == 2 }
        #expect(h.talkerRequests[1].messages.count == 5)
    }

    @Test func continuationWordExtendsTheWait() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        try await h.say("So I would sort it with", score: 0.9)
        await settle()  // quiet: no speculative start on a dangling clause
        #expect(h.talker.requestCount == 1, "no speculative start on a dangling clause")
        try await h.advance(by: 0.75)
        await settle()  // quiet: still no request before the pause is long enough
        #expect(h.talker.requestCount == 1)
        try await h.advance(by: 0.25)
        try await eventually { h.talker.requestCount == 2 }
    }

    /// A recorded interview: "Then we" got a new question 4 s later.
    @Test func stoppingMidThoughtWaitsTwelveSecondsAndSaysSo() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("[WAIT]")
        try await h.say("If it's bigger than the top, then we", score: 0.97)
        try await h.advance(by: 11.5, step: 0.5)
        await settle()  // quiet: no reply this soon
        #expect(h.talker.requestCount == 1, "a reply this soon would take the thought away")
        try await h.advance(by: 0.75)
        try await eventually { h.talker.requestCount == 2 }
        #expect(stateText(h.talkerRequests[1]).contains("They stopped mid-sentence"))
    }

    @Test func resumingWithinTheWaitIsOneTurn() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Mm-hm.")
        try await h.say("So when a bigger value comes in, then we", score: 0.9)
        try await h.advance(by: 8, step: 0.5)
        try await h.say("So when a bigger value comes in, then we pop the top and push it.", score: 0.95)
        try await h.advance(by: 1)
        try await eventually { h.talker.requestCount == 2 }
        #expect(!stateText(h.talkerRequests[1]).contains("They stopped mid-sentence"))
    }

    /// The voices can't say "Hmm" (docs/mac/modules/audio.md): the caption and history keep it,
    /// the mouth never gets it, and a line that is only "Hmm." still ends.
    @Test func hmmIsShownButNotSaid() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Hmm.")
        try await h.say("I'd sort it first and then scan from both ends.", score: 0.9)
        try await h.advance(by: 0.75)
        try await h.spokenLine(2)
        #expect(h.output!.lines[1].chunks.isEmpty)
        #expect(await h.snapshot().transcript.last?.text == "Hmm.")

        h.talker.enqueue("Okay. Hmm, what does the sort cost you?")
        try await h.say("Then the scan is linear.", score: 0.9)
        try await h.advance(by: 0.75)
        try await h.spokenLine(3)
        #expect(h.output!.lines[2].chunks == ["Okay.", "What does the sort cost you?"])
        #expect(await h.snapshot().transcript.last?.text == "Okay. Hmm, what does the sort cost you?")
        #expect(await h.engine.conversation.messages.last?.text == "Okay. Hmm, what does the sort cost you?")
    }

    @Test func thinkingAloudWhileCodingGetsWaitAndStaysInHistory() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("[TO_CODING] Sounds good. Go ahead and code it.")
        try await h.say("I'll keep the values I've seen in a set and check both partners for each new one. That's linear.",
                        score: 0.9)
        try await h.advance(by: 0.75)
        try await eventually { await h.phase() == .coding }
        try await h.spokenLine(2)
        #expect(h.output!.lines[1].text == "Sounds good. Go ahead and code it.")

        h.talker.enqueue("[WAIT]")
        try await h.say("okay so now I loop over each of", score: 0.3)
        try await h.advance(by: 3)
        await settle()  // quiet: no request before 3.3 s
        #expect(h.talker.requestCount == 2, "coding + low score + continuation = 3.3 s")
        try await h.advance(by: 0.5)
        try await eventually { h.talker.requestCount == 3 }
        try await eventually { await h.engine.run == nil }
        await settle()  // quiet: [WAIT] says nothing
        #expect(h.output!.lines.count == 2, "[WAIT] says nothing")
        #expect(await h.snapshot().interviewer == .listening)
        let history = await h.engine.conversation.messages
        #expect(history.last?.role == .user)
        #expect(history.last?.text.contains("loop over each of") == true)
        #expect(placementViolations(history).isEmpty)
        let record = h.sink.events.compactMap { e -> TalkerReplyRecord? in
            if case .talkerReply(let r) = e.kind { r } else { nil }
        }.last
        #expect(record?.tags == [.wait] && record?.spoken == nil)
    }

    @Test func emptyRecognitionIsNotATurn() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.input!.send(.speechStarted(at: h.clock.now))
        try await eventually { await h.engine.turn != nil }
        h.input!.send(.paused(at: h.clock.now))
        h.input!.send(.turnScore(probability: 0.9, at: h.clock.now))
        try await h.advance(by: 1.5)
        try await eventually { await h.engine.turn == nil }
        await settle()  // quiet: no request and no line for it
        #expect(h.talker.requestCount == 1)
        #expect(await h.snapshot().transcript.count == 1)
    }

    @Test func speakingAgainBeforeTheReplyIsHeardKeepsBothParts() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        let gate = Gate()
        h.talker.enqueue(.text("Never heard.", gate: gate))
        try await h.say("I'd use a set.", score: 0.9)
        try await h.advance(by: 0.75)
        try await eventually { await h.snapshot().interviewer == .thinking }
        h.talker.enqueue("Okay. Why a set?")
        try await h.say("Because lookups are constant time.", score: 0.9)
        try await eventually { h.talker.cancelledCount == 1 }
        try await h.advance(by: 0.75)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        gate.open()
        #expect(h.output!.lines[1].text == "Okay. Why a set?")
        let r = h.talkerRequests.last!
        #expect(lastUserBlocks(r) == ["I'd use a set.", "Because lookups are constant time."])
        #expect(placementViolations(r.messages).isEmpty)
    }

    /// The structural rules. A refused tag's reply is never spoken: the talker is asked again
    /// (the second reply in each `turn`); the guards' other rules are in EngineGuardTests.
    @Test func phaseTagsMoveForwardOnlyAndCannotSkipCoding() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        func turn(_ say: String, replies: String..., lines: Int) async throws {
            for reply in replies { h.talker.enqueue(reply) }
            try await h.say(say, score: 0.9)
            try await h.advance(by: 0.75)
            try await eventually("line \(lines)") { h.output!.lines.count == lines }
            try await eventually { await h.engine.utterance == nil }
        }
        try await turn("Can we skip to the follow-ups?",
                       replies: "[TO_FOLLOWUPS] Let's talk about scale.", "Let's stay with this one. Any questions?", lines: 2)
        #expect(await h.phase() == .clarify)
        #expect(h.output!.lines[1].text == "Let's stay with this one. Any questions?")
        try await turn("I think I've got it.", replies: "[END] Thanks, that's all.", "Okay. What's your first idea?", lines: 3)
        await settle()  // quiet: [END] isn't accepted in clarify
        #expect(await h.engine.ended == false, "[END] isn't accepted in clarify")
        #expect(!h.output!.lines.contains { $0.text.contains("that's all") })
        try await turn("I'll keep a set of the values I've seen, and for each new value check whether its partner is in it.",
                       replies: "[TO_CODING] Go ahead.", lines: 4)
        #expect(await h.phase() == .coding)
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    seen = set()\n    return False")
        try await turn("I'm done.", replies: "[TO_TESTING] Walk me through the first example.", lines: 5)
        #expect(await h.phase() == .testing)
        try await turn("Back to approach?", replies: "[TO_CODING] Sure.", lines: 6)
        #expect(await h.phase() == .testing, "phases never go back")
        #expect(h.output!.lines[5].text == "Sure.", "a tag that isn't a move is dropped and the rest is said")
        let marks = await h.engine.reportInput().phaseTimeline.map(\.phase)
        #expect(marks == [.intro, .clarify, .coding, .testing])
    }
}

// MARK: - Barge-in

@Suite(.serialized) struct EngineBargeInTests {
    /// Starts an interview and leaves a long interviewer line playing (manual playback).
    func harnessWithLinePlaying(
        _ reply: String = "So the first thing to notice is that values can repeat. That matters for how you store them."
    ) async throws -> (Harness, FakeSpeechOutput.Line) {
        let h = try Harness(outputMode: .manual)
        try await h.startThroughIntro()
        h.talker.enqueue(reply)
        try await h.say("Where should I start?", score: 0.9)
        try await h.advance(by: 0.25)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        // The engine must have heard that the line is audible: speech over a line nobody has heard
        // yet abandons it (`abandonUnheardReply`), so a test that talked over it before the
        // playback event arrived saw the line stopped by one word (about one run in 25).
        try await eventually { await h.engine.utterance?.audibleAt != nil }
        return (h, h.output!.lines[1])
    }

    @Test func backchannelAndEchoDoNotStopTheInterviewer() async throws {
        let (h, _) = try await harnessWithLinePlaying()
        let commitsBefore = h.input!.commitCount
        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "mm-hm", at: h.clock.now))
        try await h.advance(by: 0.5)
        h.input!.send(.paused(at: h.clock.now))
        try await eventually { await h.engine.turn == nil }
        #expect(h.output!.stops.isEmpty)
        try await eventually { h.input!.commitCount == commitsBefore + 1 }

        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "values can repeat", at: h.clock.now))
        try await h.advance(by: 0.75)
        await settle()  // quiet: the line isn't stopped by its own echo
        #expect(h.output!.stops.isEmpty, "the interviewer's own words are echo on speakers")
        h.input!.send(.paused(at: h.clock.now))
        try await eventually { await h.engine.turn == nil }
        #expect(await h.engine.utterance != nil, "still speaking")
        let outcomes = h.sink.events.compactMap { e -> String? in
            if case .bargeIn(let outcome, _) = e.kind { outcome } else { nil }
        }
        #expect(outcomes == ["backchannel", "echo"])
    }

    @Test func takeoverStopsTheLineAndHistoryKeepsOnlyWhatWasHeard() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        h.output!.progress(line.id, heard: "So the first thing to notice")
        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "wait", at: h.clock.now))
        try await h.advance(by: 0.5)
        await settle()  // quiet: one word doesn't stop the line
        #expect(h.output!.stops.isEmpty, "one word isn't enough on speakers")
        h.input!.send(.partial(text: "wait can they be negative", at: h.clock.now))
        try await eventually("stopped") { h.output!.stops == [line.id] }
        try await eventually { await h.engine.utterance == nil }

        let cut = try #require(await h.snapshot().transcript.last { $0.speaker == .interviewer })
        #expect(cut.text == "So the first thing to notice")
        #expect(cut.interrupted)
        #expect(cut.plannedText?.hasPrefix("So the first thing to notice is that values can repeat.") == true)
        // Truncated before it went into history, never rewritten after.
        let history = await h.engine.conversation.messages
        #expect(history.last == .assistant("So the first thing to notice —"))

        h.talker.enqueue("They can, yes.")
        let pause = h.clock.now
        h.input!.send(.paused(at: pause))
        h.input!.send(.turnScore(probability: 0.9, at: pause))
        h.input!.send(.transcript(text: "Wait, can they be negative?", start: 0, end: pause))
        try await h.advance(by: 0.25)
        try await eventually { h.talker.requestCount == 3 }
        let r = h.talkerRequests[2]
        #expect(r.messages.map(\.role) == [.user, .system, .assistant, .user, .system, .assistant, .user, .system])
        #expect(r.messages[5] == .assistant("So the first thing to notice —"))
        #expect(lastUserBlocks(r) == ["[cuts in]", "Wait, can they be negative?"])
        #expect(placementViolations(r.messages).isEmpty)
        try await eventually { h.output!.lines.count == 3 }
    }

    @Test func headphonesTakeOverOnOneWord() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        await h.engine.setOutputRoute(.headphones)
        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "wait", at: h.clock.now))
        await settle()  // quiet: the line isn't stopped before 250 ms
        #expect(h.output!.stops.isEmpty, "not before 250 ms")
        try await h.advance(by: 0.25)
        try await eventually { h.output!.stops == [line.id] }
    }

    // MARK: Short answers over the line
    //
    // The streaming recogniser often gives a short phrase no partial, and the pause is reported
    // before the re-decode: the turn used to be committed, and so thrown away, at that pause. The
    // recorded Learn session lost two short answers that way. These tests send the ears'
    // events in the order a real pause brings them: onset, pause, score, then evidence and re-decode.

    /// A weak voice that the recogniser was sure of: a thump heard as words.
    static let thump = SpeechEvidence(
        speechSeconds: 0.5, voicedSeconds: 0.1, peakVoice: 0.6, meanVoice: 0.3, peakAboveFloorDB: 25,
        recognizerConfidence: 0.85, streamingHeard: false)
    /// Speech over the line that pauses with no partial; the re-decode comes only when
    /// `decode` says so. Returns the turn's onset and pause.
    func speechOverTheLine(_ h: Harness, for duration: TimeInterval = 0.6) async throws -> (start: TimeInterval, pause: TimeInterval) {
        let start = h.clock.now
        h.input!.send(.speechStarted(at: start))
        try await eventually { await h.engine.turn != nil }
        try await h.advance(by: duration)
        let pause = h.clock.now
        h.input!.send(.paused(at: pause))
        h.input!.send(.turnScore(probability: 0.9, at: pause))
        await settle()
        return (start, pause)
    }

    func decode(_ h: Harness, _ text: String, _ evidence: SpeechEvidence, _ at: (start: TimeInterval, pause: TimeInterval)) {
        h.input!.send(.evidence(evidence))
        h.input!.send(.transcript(text: text, start: at.start, end: at.pause))
    }

    func bargeInOutcomes(_ h: Harness) -> [String] {
        h.sink.events.compactMap { e -> String? in
            if case .bargeIn(let outcome, _) = e.kind { outcome } else { nil }
        }
    }

    @Test func aShortAnswerWithNoPartialStopsTheLineAndIsAnswered() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        h.output!.progress(line.id, heard: "So the first thing to notice")
        let commits = h.input!.commitCount
        let at = try await speechOverTheLine(h)
        #expect(await h.engine.turn?.overlap == true, "no words yet: kept for its re-decode, not committed")
        #expect(h.input!.commitCount == commits)
        #expect(h.output!.stops.isEmpty)

        h.talker.enqueue("Right, a hash map.")
        decode(h, "Use a hash map.", Heard.plainYes, at)
        try await eventually("stopped") { h.output!.stops == [line.id] }
        try await h.advance(by: 1)
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["[cuts in]", "Use a hash map."])
        try await eventually { h.output!.lines.count == 3 }
        #expect(await h.snapshot().transcript.contains { $0.speaker == .candidate && $0.text == "Use a hash map." })
    }

    // MARK: A stop that wasn't speech
    //
    // A recorded Learn session, on speakers: seven of eight stops were the line's own
    // echo, re-decoded as new words the recogniser was unsure of ("There's an excuse.", 0.60). The echo filter dropped each once the line had stopped, and the room then sat silent
    // until the learner spoke ("Why do you pause?").

    /// Echo over the line that stops it, then is dropped as echo once the line has stopped. The
    /// live recogniser heard words in it, so it isn't caught before the stop
    /// (`echoOnlyTheRedecodeHeardDoesNotStopTheLine`).
    func echoStopsTheLine(_ h: Harness, _ line: FakeSpeechOutput.Line) async throws {
        let at = try await speechOverTheLine(h)
        var echo = Heard.plainYes
        echo.recognizerConfidence = 0.6
        echo.streamingHeard = true
        decode(h, "There's an excuse.", echo, at)
        try await eventually("stopped") { h.output!.stops.contains(line.id) }
        try await eventually { await h.engine.utterance == nil }
    }

    @Test func aStopThatTurnsOutToBeEchoIsCarriedOnFrom() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        h.output!.progress(line.id, heard: "So the first thing to notice")
        h.talker.enqueue("So the first thing to notice is that values can repeat.")
        try await echoStopsTheLine(h, line)
        try await h.advance(by: 1)
        try await eventually { h.talker.requestCount == 3 }
        #expect(await h.snapshot().droppedFragments.map(\.text) == ["There's an excuse."])
        let r = h.talkerRequests[2]
        #expect(stateText(r).contains("A sound on their side stopped your last line partway through"))
        #expect(!lastUserBlocks(r).contains("[cuts in]"), "they didn't cut in")
        #expect(bargeInOutcomes(h).suffix(2) == ["takeOver", "falseCut"])
        try await eventually { h.output!.lines.count == 3 }
    }

    @Test func aSecondFalseStopSoonAfterWaitsAsBefore() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        h.output!.progress(line.id, heard: "So the first thing to notice")
        h.talker.enqueue("So the first thing to notice is that values can repeat. Can they?")
        try await echoStopsTheLine(h, line)
        try await h.advance(by: 1)
        try await eventually { h.output!.lines.count == 3 && h.output!.lines[2].feedFinished }
        let again = h.output!.lines[2]
        try await eventually { await h.engine.utterance?.audibleAt != nil }
        h.output!.progress(again.id, heard: "So the first thing")
        try await echoStopsTheLine(h, again)
        try await h.advance(by: 1)
        await settle()  // quiet: no third request within ten seconds
        #expect(h.talker.requestCount == 3, "within ten seconds of the last: no loop")
    }

    @Test func aShortAnswerDecodedAfterTheLineHasEndedIsAnswered() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        let at = try await speechOverTheLine(h)
        h.output!.complete(line.id)
        try await eventually { await h.engine.utterance == nil }
        h.talker.enqueue("Right, a hash map.")
        decode(h, "Use a hash map.", Heard.plainYes, at)
        try await h.advance(by: 1)
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["Use a hash map."], "an ordinary turn: the line was not cut")
        #expect(h.output!.stops.isEmpty)
    }

    @Test func oneWordTooLittleToStopTheLineIsAnsweredWhenTheLineEnds() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        let at = try await speechOverTheLine(h)
        decode(h, "Seven.", Heard.plainYes, at)
        await settle()  // quiet: one word doesn't stop the line on speakers
        #expect(h.output!.stops.isEmpty, "one word isn't enough to stop the line on speakers")
        #expect(await h.engine.turn?.overlap == true, "…but it stays a turn")
        h.talker.enqueue("Seven, yes.")
        h.output!.complete(line.id)
        try await h.advance(by: 1)
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["Seven."])
        #expect(h.output!.stops.isEmpty)
    }

    /// The line's own words, or ones that sound like them, are echo however sure the recogniser was.
    @Test(arguments: ["Values can repeat.", "Value can repeats."])
    func theLinesOwnEchoWithNoPartialIsStillDropped(_ words: String) async throws {
        let (h, _) = try await harnessWithLinePlaying()
        let commits = h.input!.commitCount
        let at = try await speechOverTheLine(h, for: 0.75)
        decode(h, words, Heard.plainYes, at)
        try await eventually { await h.engine.turn == nil }
        #expect(h.output!.stops.isEmpty, "the interviewer's own words are echo on speakers")
        // The ears get commands through a stream of their own, so the count can trail the engine's state for a moment.
        try await eventually("the ears start a fresh turn") { h.input!.commitCount == commits + 1 }
        await settle()  // quiet: no second fresh turn
        #expect(h.input!.commitCount == commits + 1, "one fresh turn, not two")
        #expect(bargeInOutcomes(h) == ["echo"])
        #expect(await h.engine.utterance != nil, "still speaking")
        #expect(h.talker.requestCount == 2)
    }

    /// Short answers are the ones the recogniser finds hardest: most real turns in the recorded sessions
    /// with no partial (2 Nov) scored under the 0.8 that marks a tail of the line as echo. Words
    /// the line doesn't have, over its middle, that the live recogniser heard too, are not judged
    /// on that.
    @Test func anAnswerTheRecogniserWasUnsureOfIsStillHeardOverTheLine() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        let at = try await speechOverTheLine(h)
        var unsure = Heard.plainYes
        unsure.recognizerConfidence = 0.62
        unsure.streamingHeard = true
        decode(h, "Use a hash map.", unsure, at)
        try await eventually("stopped") { h.output!.stops == [line.id] }
    }

    /// A recorded Learn session, on speakers: ten stops in four minutes, seven of them
    /// the line's echo that only the re-decode made words of, each dropped once the line had
    /// stopped and followed by the cut sentence said again. Now the line plays on.
    @Test func echoOnlyTheRedecodeHeardDoesNotStopTheLine() async throws {
        let (h, _) = try await harnessWithLinePlaying()
        let commits = h.input!.commitCount
        let at = try await speechOverTheLine(h, for: 1.2)
        var echo = Heard.plainYes
        echo.recognizerConfidence = 0.59
        echo.streamingHeard = false
        decode(h, "If you open the dollar, we've got a lot of red.", echo, at)
        try await eventually { await h.engine.turn == nil }
        #expect(h.output!.stops.isEmpty)
        // The ears get commands through a stream of their own, so the count can trail the engine's state for a moment.
        try await eventually("the ears start a fresh turn") { h.input!.commitCount == commits + 1 }
        await settle()  // quiet: no second fresh turn
        #expect(h.input!.commitCount == commits + 1, "one fresh turn, not two")
        #expect(bargeInOutcomes(h) == ["echo"])
        #expect(await h.snapshot().droppedFragments.map(\.text) == ["If you open the dollar, we've got a lot of red."])
        #expect(await h.engine.utterance != nil, "still speaking")
        try await h.advance(by: 1)
        await settle()  // quiet: nothing is asked again
        #expect(h.talker.requestCount == 2, "nothing to answer, nothing to say again")
    }

    /// "My category." over the line, 12 Nov: no partial, but the re-decode was sure of it (0.82).
    @Test func wordsOnlyTheRedecodeHeardStillStopTheLineWhenItIsSure() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        let at = try await speechOverTheLine(h)
        var sure = Heard.plainYes
        sure.recognizerConfidence = 0.82
        sure.streamingHeard = false
        h.talker.enqueue("Your category, right.")
        decode(h, "My category.", sure, at)
        try await eventually("stopped") { h.output!.stops == [line.id] }
    }

    @Test func aThumpHeardAsWordsDoesNotStopTheLine() async throws {
        let (h, _) = try await harnessWithLinePlaying()
        let at = try await speechOverTheLine(h, for: 0.75)
        decode(h, "Orfend lasted.", Self.thump, at)
        try await eventually { await h.engine.turn == nil }
        #expect(h.output!.stops.isEmpty)
        #expect(await h.snapshot().droppedFragments.map(\.text) == ["Orfend lasted."])
        #expect(h.talker.requestCount == 2)
    }

    @Test(arguments: ["Mm-hm.", "Okay.", "Yeah, got it."])
    func aBackchannelWithNoPartialDoesNotInterrupt(_ words: String) async throws {
        let (h, _) = try await harnessWithLinePlaying()
        let commits = h.input!.commitCount
        let at = try await speechOverTheLine(h)
        decode(h, words, Heard.plainYes, at)
        try await eventually { await h.engine.turn == nil }
        #expect(h.output!.stops.isEmpty)
        try await eventually("the ears start a fresh turn") { h.input!.commitCount == commits + 1 }
        #expect(bargeInOutcomes(h) == ["backchannel"])
        #expect(await h.engine.utterance != nil, "still speaking")
    }

    @Test func aRedecodeWithNoWordsEndsTheTurn() async throws {
        let (h, _) = try await harnessWithLinePlaying()
        let commits = h.input!.commitCount
        let at = try await speechOverTheLine(h)
        h.input!.send(.transcript(text: "", start: at.start, end: at.pause))
        try await eventually { await h.engine.turn == nil }
        try await eventually("the ears start a fresh turn") { h.input!.commitCount == commits + 1 }
        #expect(h.output!.stops.isEmpty)
        #expect(bargeInOutcomes(h) == ["keepListening"])
    }

    @Test func headphonesTakeOverOnAWordWithNoPartialToo() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        h.output!.progress(line.id, heard: "So the first thing to notice")
        await h.engine.setOutputRoute(.headphones)
        let at = try await speechOverTheLine(h, for: 0.5)
        #expect(h.output!.stops.isEmpty, "no words yet")
        h.talker.enqueue("Seven, yes.")
        decode(h, "Seven.", Heard.plainYes, at)
        try await eventually("stopped") { h.output!.stops == [line.id] }
        try await h.advance(by: 1)
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests.last!) == ["[cuts in]", "Seven."])
    }

    // The ears raise their thresholds while the interviewer talks so that his echo isn't heard as
    // the candidate. Headphones carry no echo: the engine doesn't ask for the raise there.

    @Test func theEarsAreToldTheInterviewerIsSpeakingOnSpeakersAndUnknownRoutes() async throws {
        for route in [OutputRoute.speakers, .unknown] {
            var s = EngineSettings()
            s.outputRoute = route
            let h = try Harness(settings: s)
            try await h.startThroughIntro()
            try await eventually("\(route)") { h.input!.speakingCalls.contains(true) }
        }
    }

    @Test func theEarsKeepTheirThresholdsOnHeadphones() async throws {
        var s = EngineSettings()
        s.outputRoute = .headphones
        let h = try Harness(settings: s)
        try await h.startThroughIntro()
        h.talker.enqueue("Right, go on.")
        try await h.say("A hash map.", score: 0.9)
        try await h.advance(by: 1)
        try await h.spokenLine(2)
        await settle()  // quiet: nothing raises the echo guard
        #expect(!h.input!.speakingCalls.contains(true), "no echo to guard against: nothing raised")
    }

    @Test func aRouteChangeDuringALineMovesTheEarsAtOnce() async throws {
        let (h, _) = try await harnessWithLinePlaying()
        try await eventually { h.input!.speakingCalls.last == true }
        await h.engine.setOutputRoute(.headphones)
        try await eventually("lowered") { h.input!.speakingCalls.last == false }
        await h.engine.setOutputRoute(.speakers)
        try await eventually("raised again") { h.input!.speakingCalls.last == true }
    }

    @Test func nothingHeardMeansNoInterviewerTurnInHistory() async throws {
        let (h, line) = try await harnessWithLinePlaying()
        await h.engine.setOutputRoute(.headphones)
        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "sorry go on", at: h.clock.now))
        try await h.advance(by: 0.25)
        try await eventually { h.output!.stops == [line.id] }
        try await eventually { await h.engine.utterance == nil }
        let snap = await h.snapshot()
        #expect(!snap.transcript.contains { $0.speaker == .interviewer && $0.text.isEmpty })
        #expect(snap.transcript.filter { $0.speaker == .interviewer }.count == 1)
        let history = await h.engine.conversation.messages
        #expect(history.last?.role == .user, "the unheard reply left no assistant turn")
        #expect(placementViolations(history).isEmpty)
    }
}

// MARK: - Silence, cut-ins, backchannels

@Suite(.serialized) struct EngineTimingTests {
    @Test func silenceGetsOneNudgeThenWaitsLonger() async throws {
        let h = try Harness(talkerFallback: { _ in .text("Take your time. What are you thinking?") })
        try await h.startThroughIntro()
        try await h.advance(by: 74, step: 1)
        #expect(h.talker.requestCount == 1)
        try await h.advance(by: 1.5, step: 0.5)
        try await eventually { h.talker.requestCount == 2 }
        let r = h.talkerRequests[1]
        #expect(lastUserBlocks(r) == ["[silent for 75 s]"])
        #expect(stateText(r).contains("Nudge gently"))
        try await h.spokenLine(2)
        try await h.advance(by: 80, step: 1)
        #expect(h.talker.requestCount == 2, "after a nudge the next one waits 90 s")
        try await h.advance(by: 11, step: 1)
        try await eventually { h.talker.requestCount == 3 }
    }

    @Test func nudgeAnsweredWithWaitIsNotRetriedEveryTick() async throws {
        let h = try Harness()   // talker falls back to [WAIT]
        try await h.startThroughIntro()
        try await h.advance(by: 76, step: 1)
        try await eventually { h.talker.requestCount == 2 }
        try await h.advance(by: 60, step: 1)
        #expect(h.talker.requestCount == 2)
        try await h.advance(by: 31, step: 1)
        try await eventually { h.talker.requestCount == 3 }
    }

    @Test func letMeThinkPausesTheSilenceTimers() async throws {
        let h = try Harness(talkerFallback: { _ in .text("Sure, take your time.") })
        try await h.startThroughIntro()
        try await h.say("Hmm, let me think about this for a moment.", score: 0.9)
        try await h.advance(by: 0.75)
        try await eventually { h.talker.requestCount == 2 }
        #expect(stateText(h.talkerRequests[1]).contains("They asked for time to think"))
        try await h.spokenLine(2)
        #expect(h.talker.requestCount == 2, "the speculative request already carried the directive")
        try await h.advance(by: 100, step: 1)
        #expect(h.talker.requestCount == 2, "no nudge inside the 90 s pause")
        try await h.advance(by: 55, step: 1)
        #expect(h.talker.requestCount == 2, "the nudge's own 75 s start when the pause ends")
        try await h.advance(by: 12, step: 1)
        try await eventually { h.talker.requestCount == 3 }
        #expect(!stateText(h.talkerRequests[2]).contains("They asked for time to think"))
    }

    @Test func codingSilenceCountsTypingAsActivity() async throws {
        let h = try Harness(talkerFallback: { _ in .text("Talk me through where you are.") })
        try await h.startThroughIntro()
        h.talker.enqueue("[TO_CODING] Go ahead.")
        try await h.say(Harness.approach, score: 0.9)
        try await h.advance(by: 0.75)
        try await eventually { await h.phase() == .coding }
        try await eventually { await h.engine.utterance == nil }
        try await h.advance(by: 100, step: 5)
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    seen = set()")
        try await h.advance(by: 140, step: 5)
        #expect(h.talker.requestCount == 2, "typing reset the 150 s timer")
        try await h.advance(by: 15, step: 5)
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests[2]).last == "[no typing or talking for 2:30]")
        #expect(stateText(h.talkerRequests[2]).contains("Talk me through where you are."))
    }

    @Test func misunderstandingCutsInAtABreathPause() async throws {
        let advice = Notebook.CutInAdvice(should: true, reason: .misunderstanding, confidence: 0.9, line: "What does the function need to return?")
        let h = try Harness(notebook: Fixtures.notebook(cutIn: advice), thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        try await h.say("So I need to return the two positions.", score: 0.9)
        try await h.advance(by: 0.75)
        try await h.spokenLine(2)
        try await h.advance(by: 1.25)
        try await eventually("notebook") { await h.engine.pendingCutIn != nil }

        h.talker.enqueue("What does the function need to return?")
        let start = h.clock.now
        h.input!.send(.speechStarted(at: start))
        h.input!.send(.partial(text: "so i'll collect the indices of every pair that", at: start))
        try await h.advance(by: 5)
        let pause = h.clock.now
        h.input!.send(.paused(at: pause))
        h.input!.send(.turnScore(probability: 0.2, at: pause))
        h.input!.send(.transcript(text: "So I'll collect the indices of every pair that", start: start, end: pause))
        try await h.advance(by: 0.25)
        await settle()  // quiet: no line before the breath pause
        #expect(h.output!.lines.count == 2, "not before a 300 ms breath pause")
        try await h.advance(by: 0.25)
        try await eventually { h.output!.lines.count == 3 && h.output!.lines[2].feedFinished }
        #expect(h.output!.lines[2].chunks == ["Sorry, let me stop you there.", "What does the function need to return?"])
        let r = h.talkerRequests.last!
        #expect(stateText(r).contains("You have just interrupted them"))
        #expect(stateText(r).contains("solving a different problem"))
        #expect(lastUserBlocks(r).last == "So I'll collect the indices of every pair that")
        try await eventually { await h.engine.utterance == nil }
        #expect(await h.engine.pendingCutIn == nil)
        let history = await h.engine.conversation.messages
        #expect(history.last == .assistant("Sorry, let me stop you there. What does the function need to return?"))
    }

    @Test func neverCutsInWhileCodingForAWrongApproach() async throws {
        let advice = Notebook.CutInAdvice(should: true, reason: .wrongApproach, confidence: 0.95, line: "What about duplicates?")
        let h = try Harness(notebook: Fixtures.notebook(cutIn: advice), thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("[TO_CODING] Go ahead.")
        try await h.say("I'll sort the values first, then compare each one with its neighbour and check the gap is k.",
                        score: 0.9)
        try await h.advance(by: 0.75)
        try await eventually { await h.phase() == .coding }
        try await h.advance(by: 1.5)
        try await eventually { await h.engine.pendingCutIn != nil }
        let lines = h.output!.lines.count
        let start = h.clock.now
        h.input!.send(.speechStarted(at: start))
        h.input!.send(.partial(text: "so now i compare each neighbour with the next one", at: start))
        try await h.advance(by: 6)
        h.input!.send(.paused(at: h.clock.now))
        h.input!.send(.turnScore(probability: 0.1, at: h.clock.now))
        h.input!.send(.transcript(text: "So now I compare each neighbour with the next one", start: start, end: h.clock.now))
        try await h.advance(by: 1)
        await settle()  // quiet: no cut-in and no new line
        #expect(h.output!.lines.count == lines)
        #expect(!h.sink.events.contains { if case .cutIn = $0.kind { true } else { false } })
    }

    @Test func longExplanationGetsASparseBackchannel() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        let start = h.clock.now
        h.input!.send(.speechStarted(at: start))
        h.input!.send(.partial(text: "so the way i'd think about it is", at: start))
        try await h.advance(by: 10)
        var pause = h.clock.now
        h.input!.send(.paused(at: pause))
        h.input!.send(.turnScore(probability: 0.3, at: pause))
        h.input!.send(.transcript(text: "So the way I'd think about it is", start: start, end: pause))
        try await h.advance(by: 0.25)
        await settle()  // quiet: no backchannel on top of the pause
        #expect(h.output!.lines.count == 1, "a beat after the pause, not on top of it")
        try await h.advance(by: 0.25)
        try await h.spokenLine(2)
        #expect(h.output!.lines[1].text == "Okay.")
        #expect(!(await h.snapshot().transcript.contains { $0.text == "Okay." }))

        h.input!.send(.resumed(at: h.clock.now))
        try await h.advance(by: 5)
        pause = h.clock.now
        h.input!.send(.paused(at: pause))
        h.input!.send(.turnScore(probability: 0.3, at: pause))
        h.input!.send(.transcript(text: "So the way I'd think about it is that we", start: start, end: pause))
        try await h.advance(by: 1)
        await settle()  // quiet: no second backchannel within 20 s
        #expect(h.output!.lines.count == 2, "at most one per 20 s")
        #expect(h.talker.requestCount == 1)

        h.input!.send(.resumed(at: h.clock.now))
        try await h.advance(by: 16)
        pause = h.clock.now
        h.input!.send(.paused(at: pause))
        h.input!.send(.turnScore(probability: 0.3, at: pause))
        h.input!.send(.transcript(text: "So the way I'd think about it is that we keep a window", start: start, end: pause))
        try await h.advance(by: 0.5)
        #expect(try await h.spokenLine(3) == "I see.", "the next one is the other word")
        #expect(h.talker.requestCount == 1)
    }
}

// MARK: - Clock limits

@Suite(.serialized) struct EngineClockTests {
    @Test func hardTimeLimitsWarnForceAndEnd() async throws {
        var settings = EngineSettings()
        settings.thinkerSchedule.enabled = false
        settings.silence.discussionNudgeAfter = 100_000
        settings.silence.repeatNudgeAfter = 100_000
        settings.silence.wrapUpNudgeAfter = 100_000
        let h = try Harness(settings: settings, talkerFallback: { r in
            stateText(r).contains("Time is up") ? .text("[END] Thanks for your time today.") : .text("Okay, noted.")
        })
        // Each reply takes no clock time but some real time. Moving the clock on while one is still
        // streaming made the line end at the next limit's tick, which was then no opening (the
        // interviewer had just spoken) and the last tick of the step: about one run in 40.
        func lineDone() async throws {
            try await eventually("the line ended") {
                let run = await h.engine.run
                let line = await h.engine.utterance
                return run == nil && line == nil
            }
        }
        try await h.startThroughIntro()
        try await h.advance(by: 35 * 60 - 3, step: 5)
        #expect(await h.phase() == .approach, "clarify moves on by itself when its budget is spent")
        let before = h.talker.requestCount
        try await h.advance(by: 5, step: 1)
        try await eventually { h.talker.requestCount == before + 1 }
        #expect(stateText(h.talkerRequests.last!).contains("About 10 minutes are left"))
        #expect(lastUserBlocks(h.talkerRequests.last!).last == "[clock: 10:00 left]")

        try await lineDone()
        try await h.advance(by: 5 * 60, step: 5)
        #expect(await h.phase() == .followUps)
        try await eventually { h.talkerRequests.contains { stateText($0).contains("About 5 minutes are left") } }

        try await lineDone()
        try await h.advance(by: 3 * 60, step: 5)
        #expect(await h.phase() == .wrapUp)
        try await eventually { h.talkerRequests.contains { stateText($0).contains("moved to wrap-up") } }

        try await lineDone()
        try await h.advance(by: 2 * 60, step: 5)
        try await eventually { await h.engine.ended }
        let snap = await h.snapshot()
        #expect(snap.endReason == .timeUp)
        #expect(snap.phase == .ended)
        #expect(snap.transcript.last { $0.speaker == .interviewer }?.text == "Thanks for your time today.")
        #expect(h.input!.stopped)
    }

    @Test func timeUpEndsEvenIfTheTalkerStaysSilent() async throws {
        let h = try Harness(durationMinutes: 10)
        try await h.startThroughIntro()
        try await h.advance(by: 10 * 60 + 10, step: 5)
        #expect(await h.engine.ended == false)
        try await h.advance(by: 25, step: 5)
        try await eventually { await h.engine.ended }
        #expect(await h.snapshot().endReason == .timeUp)
    }

    @Test func pauseFreezesTheClock() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.advance(by: 10, step: 1)
        await h.engine.pause()
        try await h.advance(by: 100, step: 5)
        var snap = await h.snapshot()
        #expect(abs(snap.elapsed - 10) < 0.01)
        #expect(snap.isPaused && snap.interviewer == .idle)
        await h.engine.resume()
        try await h.advance(by: 5, step: 1)
        snap = await h.snapshot()
        #expect(abs(snap.elapsed - 15) < 0.01)
        #expect(h.talker.requestCount == 1, "no nudge: the pause didn't count as silence")
    }
}

// MARK: - Text mode, failures, thinker

@Suite(.serialized) struct EngineTextModeTests {
    @Test func typedMessagesAreAnsweredAtOnce() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        #expect(await h.snapshot().problemRevealed)
        h.talker.enqueue("No, there's always at least one value.")
        await h.engine.candidateTyped("Can the list be empty?")
        try await eventually { await h.snapshot().transcript.count == 3 }
        let snap = await h.snapshot()
        #expect(snap.transcript[2].text == "No, there's always at least one value.")
        #expect(!snap.transcript[2].interrupted)
        #expect(snap.interviewer == .listening)
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["Can the list be empty?"])
    }

    @Test func typingWhileTheTalkerThinksKeepsTheEarlierMessage() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        let gate = Gate()
        h.talker.enqueue(.text("Never shown.", gate: gate))
        await h.engine.candidateTyped("Can k be zero?")
        try await eventually { h.talker.requestCount == 2 }
        h.talker.enqueue("Yes to both.")
        await h.engine.candidateTyped("And can values repeat?")
        try await eventually { h.talker.requestCount == 3 }
        gate.open()
        #expect(lastUserBlocks(h.talkerRequests[2]) == ["Can k be zero?", "And can values repeat?"])
        try await eventually { await h.snapshot().transcript.last?.text == "Yes to both." }
        #expect(!(await h.snapshot().transcript.contains { $0.text.contains("Never shown") }))
    }

    @Test func typingMidReplyCutsTheLineWhereItWas() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        let mid = Gate()
        var reply = ScriptedChatModel.Reply.text("Okay. Here's a second sentence you never see.")
        reply.pauseAfter = 2
        reply.midGate = mid
        h.talker.enqueue(reply)
        await h.engine.candidateTyped("Is it sorted?")
        try await eventually { await h.snapshot().transcript.last?.text == "Okay." }
        h.talker.enqueue("No, it isn't.")
        await h.engine.candidateTyped("Actually, never mind.")
        try await eventually { await h.snapshot().transcript.last?.text == "No, it isn't." }
        mid.open()
        let r = h.talkerRequests[2]
        #expect(r.messages[5] == .assistant("Okay. —"))
        #expect(lastUserBlocks(r) == ["[cuts in]", "Actually, never mind."])
        let cut = await h.snapshot().transcript.first { $0.text == "Okay." }
        #expect(cut?.interrupted == true)
    }

    /// A slow model was still writing the intro when the candidate typed; the cut intro must
    /// still end the intro phase.
    @Test func typingOverTheIntroStillEndsTheIntro() async throws {
        let h = try Harness(mode: .text)
        let mid = Gate()
        var intro = ScriptedChatModel.Reply.text("Hi, I'm Sam. Here is the problem, and here is more about it.")
        intro.pauseAfter = 4
        intro.midGate = mid
        h.talker.enqueue(intro)
        await h.engine.start()
        try await eventually { await h.snapshot().transcript.first?.text.hasPrefix("Hi, I'm Sam.") == true }
        h.talker.enqueue("Yes, it can.")
        await h.engine.candidateTyped("Can the list be empty?")
        try await eventually { await h.phase() == .clarify }
        try await eventually { await h.snapshot().transcript.last?.text == "Yes, it can." }
        mid.open()
        #expect(await h.snapshot().transcript.first?.interrupted == true)
    }

    @Test func refusalFallsBackToANeutralLine() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue(ScriptedChatModel.Reply(deltas: [], stopReason: .refusal))
        await h.engine.candidateTyped("Say something you shouldn't.")
        try await eventually { await h.snapshot().transcript.last?.text == EngineSettings().lines.refusal }
    }

    /// A talker failure pauses the interview and its clock; Retry asks the same turn again and
    /// the interview carries on with the transcript as it was.
    @Test func modelErrorPausesAndRetryAsksTheSameTurnAgain() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue(.failure(.http(status: 529, type: "overloaded_error", message: "Overloaded")))
        await h.engine.candidateTyped("Can k be zero?")
        try await eventually { await h.snapshot().talkerFailure != nil }
        var snap = await h.snapshot()
        #expect(snap.isPaused)
        #expect(snap.talkerFailure?.kind == .temporary)
        let elapsed = snap.elapsed
        try await h.advance(by: 30)
        #expect(await h.snapshot().elapsed == elapsed, "the clock stops while paused")
        await h.engine.resume()
        #expect(await h.snapshot().isPaused, "only Retry ends a pause for a failure")

        h.talker.enqueue("Yes, k can be zero.")
        await h.engine.retryTalker()
        try await eventually { await h.snapshot().transcript.last?.text == "Yes, k can be zero." }
        snap = await h.snapshot()
        #expect(!snap.isPaused)
        #expect(snap.talkerFailure == nil)
        #expect(snap.transcript.map(\.text).suffix(2) == ["Can k be zero?", "Yes, k can be zero."])
        // The retried request carried the candidate's words, once.
        let retried = try #require(h.talker.requests.last)
        #expect(retried.messages.map(\.text).joined().components(separatedBy: "Can k be zero?").count == 2)
    }

    /// A failed intro pauses before anything is said; Retry has the interviewer open as usual.
    @Test func introFailurePausesAndRetryPresentsTheProblem() async throws {
        let h = try Harness(mode: .text)
        h.talker.enqueue(.failure(.transport("offline")))
        await h.engine.start()
        try await eventually { await h.snapshot().talkerFailure != nil }
        #expect(await h.snapshot().talkerFailure?.kind == .temporary)
        #expect(await h.snapshot().transcript.isEmpty)
        h.talker.enqueue(Harness.intro)
        await h.engine.retryTalker()
        try await eventually { await h.phase() == .clarify }
        #expect(await h.snapshot().problemRevealed)
    }

    /// Seen in a recorded interview: the candidate spoke a second in, before the intro
    /// came back. Their turn cancelled the intro request, the reply that replaced it greeted
    /// them but wasn't the intro, and the statement stayed hidden all interview.
    @Test func aTurnBeforeTheIntroStillPresentsTheProblem() async throws {
        let h = try Harness()
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { h.talker.requests.count == 1 }
        h.talker.enqueue("Hi, I'm Sam. The problem is on your screen now; ask me anything.")
        try await h.say("What's the question?", score: 0.95)
        try await h.advance(by: 2)
        try await eventually { await h.phase() == .clarify }
        held.open()
        let snap = await h.snapshot()
        #expect(snap.problemRevealed)
        let replaced = try #require(h.talker.requests.last)
        #expect(h.talker.requests.count == 2)
        #expect(stateText(replaced).contains("Open the interview"), "the reply that replaced the intro presents the problem")
        #expect(snap.transcript.map(\.text).contains("What's the question?"))
    }

    /// "O of n" heard as "often" reaches the talker and the transcript as notation; the log
    /// keeps what the recogniser heard.
    @Test func complexityHeardAsOftenReachesTheTalkerAsNotation() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Right, linear time.")
        try await h.say("Time complexity is often and space is of one.", score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.talker.requests.count == 2 }
        let sent = try #require(h.talker.requests.last).messages.map(\.text).joined()
        #expect(sent.contains("Time complexity is O(n) and space is O(1)."))
        #expect(!sent.contains("often"))
        #expect(await h.snapshot().transcript.contains { $0.text == "Time complexity is O(n) and space is O(1)." })
    }

    @Test func leakIsFilteredUnlessTheHintIsDue() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue("Could you keep the values you've seen in a hash set?")
        await h.engine.candidateTyped("I'm stuck.")
        try await eventually { await h.snapshot().transcript.count == 3 }
        #expect(await h.snapshot().transcript.last?.text == "Any other questions before you start?")
        let record = h.sink.events.compactMap { e -> TalkerReplyRecord? in
            if case .talkerReply(let r) = e.kind { r } else { nil }
        }.last
        #expect(record?.dropped == [.leak])
    }

    /// The first recorded interview spoke the talker's planning aloud, label and all.
    ///
    /// It waits for the whole reply. The line's transcript entry appears with its first kept
    /// sentence ("Okay.") while the rest still streams, and the reply's record is logged only when
    /// the stream ends, so waiting for a third transcript entry failed about one run in four.
    @Test func plannedReplyIsSpokenFromItsLabelOn() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("So 1 to 5 is 4, and then 3 to 6 is", replies: OutputFilterTests.plannedReply)
        #expect(await h.snapshot().transcript.last?.text == OutputFilterTests.plannedLine)
        #expect(h.replyRecords.count == 2)
        #expect(h.replyRecords.last?.dropped == [.narration, .narration])
    }

    /// The editor counts as something the candidate said, but the starter's lines don't
    /// (agent note 2a): this starter's comment names the locked phrase.
    @Test func starterLinesDontUnlockAPhrase() async throws {
        let starter = "# Starter note: a hash set of values.\ndef has_pair_with_gap(nums, k):\n    pass\n"
        let typed = starter.replacingOccurrences(of: "    pass\n", with: "    seen = []\n")
        for known in [starter, ""] {
            let h = try Harness(mode: .text, starterCode: known)
            try await h.startThroughIntro()
            await h.engine.codeChanged(typed)
            let context = await h.engine.filterContext(directives: [])
            let filter = await h.engine.outputFilter
            // With an empty starter every line is theirs, its note too: every session passes its real one.
            #expect(filter.leaks("Use a hash set.", context: context) == !known.isEmpty, "starter known: \(!known.isEmpty)")
            // A line of their own counts, a comment as much as code.
            await h.engine.codeChanged(typed + "    # or a hash set\n")
            let own = await h.engine.filterContext(directives: [])
            #expect(!filter.leaks("Use a hash set.", context: own))
            await h.engine.end()
        }
    }

    /// Code with Windows line endings (a paste, an imported file) reaches the models and the report with `\n` only.
    @Test func codeWithCRLFIsReadWithLineFeeds() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        await h.engine.codeChanged("def f(x):\r\n    return x\r\n")
        #expect(await h.engine.code == "def f(x):\n    return x\n")
        #expect(!TalkerTurnState.numberedExcerpt(await h.engine.code, maxLines: 30, maxChars: 1_000).contains("\r"))
        await h.engine.languageChanged(to: .java, code: "class A {\r}", starterCode: "", leaving: "def f(x):\r\n    return 1\r\n")
        #expect(await h.engine.code == "class A {\n}")
        let timeline = await h.engine.reportInput().codeTimeline.map(\.code)
        #expect(timeline.allSatisfy { !$0.contains("\r") })
        #expect(timeline.contains("def f(x):\n    return 1\n"))
        await h.engine.end()
    }
}

@Suite(.serialized) struct EngineThinkerTests {
    @Test func dueHintIsDirectedUnlockedAndCounted() async throws {
        let hint = Notebook.HintAdvice(levelGiven: 1, due: true, nextLevel: 2, wording: "Where could you keep the values you've seen?")
        let h = try Harness(mode: .text, notebook: Fixtures.notebook(hint: hint), thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        await h.engine.candidateTyped("I only have the nested loop.")
        try await h.advance(by: 1.25)
        try await eventually { h.thinker.requestCount == 1 }
        try await eventually { await h.engine.notebook != nil }
        #expect(await h.snapshot().hintLevelGiven == 1)

        // The whole reply: the line shows at its "?", and the level given counts once it is heard.
        try await h.typed("Still stuck.", replies: "Could you keep the values you've seen in a hash set?")
        #expect(await h.snapshot().transcript.last?.text == "Could you keep the values you've seen in a hash set?")
        #expect(stateText(h.talkerRequests.last!).contains("give hint level 2"))
        #expect(await h.snapshot().hintLevelGiven == 2)
    }

    @Test func demandingHoldsBackHighHintsUntilTheLastTenMinutes() async throws {
        let hint = Notebook.HintAdvice(levelGiven: 2, due: true, nextLevel: 3, wording: "Look it up.")
        let h = try Harness(mode: .text, notebook: Fixtures.notebook(hint: hint), strictness: .demanding, thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        await h.engine.candidateTyped("Stuck.")
        try await h.advance(by: 1.25)
        try await eventually { await h.engine.notebook != nil }
        h.talker.enqueue("Okay.")
        await h.engine.candidateTyped("Still stuck.")
        try await eventually { h.talker.requestCount == 3 }
        #expect(!stateText(h.talkerRequests[2]).contains("give hint level 3"))
    }

    /// The thinker's second request resends the first one's log unchanged (so the cache holds),
    /// adds what happened since, and shows the current code and the first notebook. The reply
    /// itself is never replayed.
    @Test func thinkerSeesTheLogTheCodeAndItsLatestNotebook() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        // The whole reply first: a slow "Okay." could otherwise land after the test run's event.
        try await h.typed("I'll use a set.", replies: "Okay.")
        try await h.advance(by: 1.25)
        try await eventually { h.thinker.requestCount == 1 }
        let first = h.thinker.requests[0]
        #expect(first.purpose == .thinker && first.model == "claude-sonnet-5-5" && first.thinking == .adaptive && first.effort == .medium)
        #expect(first.jsonSchema == Notebook.schema)
        #expect(first.messages.map(\.role) == [.user, .system] && first.messages[0].cacheBreakpoint)
        let firstLog = first.messages[0].content
        #expect(first.messages[0].text.contains("Interviewer: " + Harness.intro))
        #expect(first.messages[0].text.contains("Candidate: I'll use a set."))
        #expect(first.messages[1].text.contains("Code: the editor is empty") || first.messages[1].text.contains("Current code"))

        try await eventually { await h.engine.notebook != nil }
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return True")
        await h.engine.runTests()
        try await eventually { h.thinker.requestCount == 2 }
        let second = h.thinker.requests[1]
        #expect(second.messages.map(\.role) == [.user, .system], "no reply is replayed")
        #expect(Array(second.messages[0].content.prefix(firstLog.count)) == firstLog, "the log so far, unchanged")
        let added = second.messages[0].content.dropFirst(firstLog.count).map { if case .text(let t) = $0 { t } else { "" } }.joined()
        #expect(!added.contains("I'll use a set."), "only what's new is added")
        #expect(added.contains("zero-k (hidden)") && added.contains("Event: [ran the tests"))
        let state = second.messages[1].text
        #expect(state.contains("2|     return True"))
        #expect(state.contains("testRun"))
        #expect(state.contains("\"summary\":\"Working through it.\""), "the first notebook")
        #expect(await h.snapshot().transcript.last?.text == "[ran the tests: 1/2 passed]")
    }

    @Test func codingRunsThePeriodicThinker() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("[TO_CODING] Go ahead.")
        await h.engine.candidateTyped(Harness.approach)
        try await eventually { await h.phase() == .coding }
        try await h.advance(by: 2, step: 0.5)
        try await eventually { h.thinker.requestCount >= 1 }
        try await eventually { await h.engine.thinkerTask == nil }
        let after = h.thinker.requestCount
        try await h.advance(by: 61, step: 1)
        try await eventually { h.thinker.requestCount == after + 1 }
        #expect(h.thinker.requests.last!.messages.last!.text.contains("periodic"))
    }

    @Test func needThinkerSaysAHoldingLineAndAsksAgainWithFreshNotes() async throws {
        let h = try Harness(thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("[NEED_THINKER]")
        h.talker.enqueue("Interesting. What happens with duplicates there?")
        try await h.say("What if I bucket the values by k?", score: 0.9)
        try await h.advance(by: 0.25)
        try await h.spokenLine(2)
        #expect(h.output!.lines[1].text == "Let me look at that for a second.", "\"Hm\" is shown, not said")
        try await eventually("forced thinker run") { h.thinker.requestCount >= 1 }
        try await eventually("follow-up") { h.talker.requestCount == 3 }
        #expect(stateText(h.talkerRequests[2]).contains("your background notes are now fresh"))
        #expect(lastUserBlocks(h.talkerRequests[2]) == ["[waits for your answer]"])
        try await eventually { h.output!.lines.count == 3 && h.output!.lines[2].feedFinished }
        #expect(h.output!.lines[2].text == "Interesting. What happens with duplicates there?")
        #expect(placementViolations(h.talkerRequests[2].messages).isEmpty)
    }

    /// A help session said "Hm, let me look at that for a second." four times in eight minutes.
    @Test func theHoldingLineVariesFromOneStallToTheNext() {
        let lines = StockLines()
        let said = (0..<6).map { lines.stallLine(number: $0) }
        #expect(said[0] == lines.stall)
        for (a, b) in zip(said, said.dropFirst()) { #expect(a != b, "two in a row say the same words") }
        #expect(Set(said.prefix(3)).count == 3)
        #expect(Set(lines.all).isSuperset(of: said), "every wording is in the phrase cache's list")
    }

    @Test func theEngineCountsItsHoldingLines() async throws {
        let h = try Harness(thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("[NEED_THINKER]")
        h.talker.enqueue("Interesting. What happens with duplicates there?")
        try await h.say("What if I bucket the values by k?", score: 0.9)
        try await h.advance(by: 0.25)
        try await h.spokenLine(2)
        try await eventually("follow-up") { h.talker.requestCount == 3 }
        #expect(await h.engine.stallsSaid == 1, "the engine counts its holding lines, so the next is worded differently")
    }

    @Test func thinkerMovesClarifyToApproach() async throws {
        let h = try Harness(mode: .text, notebook: Fixtures.notebook(phaseAdvice: .approach), thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        await h.engine.candidateTyped("I think I'd keep a set of seen values.")
        try await h.advance(by: 1.25)
        try await eventually { await h.phase() == .approach }
    }

    @Test func reportInputCollectsTheSession() async throws {
        let evidence = [Notebook.EvidenceNote(minute: 0.1, dimension: .communication, polarity: .positive, observation: "Asked a question")]
        let h = try Harness(mode: .text, notebook: Fixtures.notebook(evidence: evidence), thinkerEnabled: true)
        try await h.startThroughIntro()
        h.talker.enqueue("Okay.")
        await h.engine.candidateTyped("Can k be zero?")
        try await h.advance(by: 1.25)
        try await eventually { await h.engine.notebook != nil }
        await h.engine.codeChanged("def f(): pass")
        await h.engine.runTests()
        await h.engine.end(reason: .userEnded)
        let input = await h.engine.reportInput()
        #expect(input.endReason == .userEnded)
        #expect(input.evidence == evidence)
        #expect(input.testRuns.count == 1)
        #expect(input.codeTimeline.last?.code == "def f(): pass")
        #expect(input.transcript.contains { $0.text == "Can k be zero?" })
        #expect(input.phaseTimeline.last?.phase == .ended)
        let request = try ReportGenerator().request(for: input)
        #expect(request.messages[0].text.contains("Asked a question"))
    }
}

// MARK: - Request invariants over a whole scripted interview

@Suite(.serialized) struct EngineRequestInvariantTests {
    @Test func everyTalkerRequestHasTheRightShape() async throws {
        let h = try Harness(outputMode: .manual, thinkerEnabled: true)
        try await h.startThroughIntro()
        func spoken(_ n: Int) async throws {
            try await eventually("line \(n)") { h.output!.lines.count == n && h.output!.lines[n - 1].feedFinished }
            h.output!.complete(h.output!.lines[n - 1].id)
            try await eventually { await h.engine.utterance == nil }
        }
        // A question, a [WAIT], a barge-in, a nudge, a phase change and a test run.
        h.talker.enqueue("It's never empty.")
        try await h.say("Can it be empty?", score: 0.9)
        try await h.advance(by: 0.25)
        try await spoken(2)

        h.talker.enqueue("[WAIT]")
        try await h.say("hmm so I could", score: 0.2)
        try await h.advance(by: 3)
        try await eventually { h.talker.requestCount == 3 }
        try await eventually { await h.engine.run == nil }

        h.talker.enqueue("Okay, so think about what you already know about the values to the left of you.")
        try await h.say("try every pair maybe?", score: 0.9)
        try await h.advance(by: 0.25)
        try await eventually { h.output!.lines.count == 3 && h.output!.lines[2].feedFinished }
        await h.engine.setOutputRoute(.headphones)
        h.output!.progress(h.output!.lines[2].id, heard: "Okay, so think")
        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "oh a set", at: h.clock.now))
        try await h.advance(by: 0.25)
        try await eventually { await h.engine.utterance == nil }
        h.talker.enqueue("[TO_CODING] Go ahead.")
        h.input!.send(.paused(at: h.clock.now))
        h.input!.send(.turnScore(probability: 0.9, at: h.clock.now))
        h.input!.send(.transcript(text: "Oh, a set of seen values, and for each value I look up its partner in the set.",
                                  start: 0, end: h.clock.now))
        // The statement wait (0.7 s) runs on ticks; a transcript the engine sees after the last
        // tick of the advance never ends the turn (it failed this way under a loaded full run).
        try await eventually { await h.engine.turn?.decoded != nil || h.talker.requestCount > 4 }
        try await h.advance(by: 0.75)
        try await spoken(4)
        #expect(await h.phase() == .coding)

        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    seen = set()")
        await h.engine.runTests()
        h.talker.enqueue("Talk me through where you are.")
        try await h.advance(by: 155, step: 5)
        try await spoken(5)

        let requests = h.talkerRequests
        #expect(requests.count >= 6)
        let system = requests[0].system
        for (i, r) in requests.enumerated() {
            #expect(placementViolations(r.messages).isEmpty, "request \(i): \(placementViolations(r.messages))")
            #expect(r.system == system, "the frozen system prompt never changes")
            #expect(r.system.allSatisfy { $0.cache })
            #expect(r.messages.last?.role == .system && r.messages.last?.turnScoped == true)
            let breakpoints = r.messages.indices.filter { r.messages[$0].cacheBreakpoint }
            let lastUser = r.messages.lastIndex { $0.role == .user }
            #expect(breakpoints == [lastUser!], "request \(i): one cache breakpoint, on the last user message")
            let systems = r.messages.indices.filter { r.messages[$0].role == .system }
            for s in systems.dropLast() {
                #expect(r.messages[s].turnScoped)
                #expect(r.messages[s + 1].role == .assistant)
            }
        }
        // Append-only: everything before a request's last user message is unchanged in every later request.
        func plain(_ m: ChatMessage) -> ChatMessage { var c = m; c.cacheBreakpoint = false; return c }
        for i in requests.indices {
            let base = requests[i].messages.prefix(requests[i].messages.lastIndex { $0.role == .user }!).map(plain)
            for j in requests.indices where j > i {
                #expect(Array(requests[j].messages.prefix(base.count)).map(plain) == base, "request \(j) rewrote history seen by \(i)")
            }
        }
        // And every request is a valid continuation of the final history.
        let history = await h.engine.conversation.messages
        #expect(placementViolations(history).isEmpty)
    }

    @Test func sessionLogRecordsTheInterview() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("It's never empty.")
        try await h.say("Can it be empty?", score: 0.9)
        try await h.advance(by: 0.25)
        try await h.spokenLine(2)
        try await eventually { await h.engine.utterance == nil }
        await h.engine.end()
        let kinds = h.sink.events.map { e -> String in
            String(describing: e.kind).split(separator: "(").first.map(String.init) ?? ""
        }
        for expected in ["started", "phaseChanged", "speechInput", "transcript", "talkerReply", "latency", "modelCall", "ended"] {
            #expect(kinds.contains(expected), "missing \(expected)")
        }
        for e in h.sink.events { _ = try e.jsonLine() }
        let latency = h.sink.events.compactMap { e -> TurnLatency? in if case .latency(let l) = e.kind { l } else { nil } }.last
        #expect(latency?.speechEndedAt != nil && latency?.endOfTurnAt != nil && latency?.firstTokenAt != nil)
        #expect(latency?.firstSentenceAt != nil && latency?.speechRequestedAt != nil && latency?.firstAudioAt != nil)
    }
}
