import Foundation
import Testing
@testable import OpenGrindCore

/// A pause (the room's flag sheet) stops the interviewer, and `resume()` goes on from what it
/// stopped. Otherwise the candidate waits on a silent room until the silence nudge, and the
/// interviewer hears only "[silent for 75 s]".
@Suite(.serialized) struct EnginePauseTests {
    private let question = "Can the list be empty?"
    private let answer = "No, there's always at least one value."

    private func harness(mode: IOMode = .voice, outputMode: FakeSpeechOutput.Mode = .autoComplete) throws -> Harness {
        var settings = EngineSettings()
        settings.thinkerSchedule.enabled = false
        return try Harness(mode: mode, outputMode: outputMode, settings: settings)
    }

    /// Their voice starts, the ears give words so far, and a second goes by.
    private func startSpeaking(_ h: Harness, partial: String) async throws -> TimeInterval {
        let start = h.clock.now
        h.input!.send(.speechStarted(at: start))
        h.input!.send(.partial(text: partial, at: start))
        try await eventually("the turn began") { await h.engine.turn?.partial == partial }
        try await h.advance(by: 1)
        return start
    }

    /// Their voice stops, and the ears give the score and the re-decode.
    private func stopSpeaking(_ h: Harness, saying text: String, startedAt start: TimeInterval) {
        let end = h.clock.now
        h.input!.send(.paused(at: end))
        h.input!.send(.turnScore(probability: 0.95, at: end))
        h.input!.send(.transcript(text: text, start: start, end: end))
    }

    private func candidateLines(_ h: Harness) async -> [TranscriptEntry] {
        await h.snapshot().transcript.filter { $0.speaker == .candidate }
    }

    // MARK: - A reply on its way

    @Test func aTypedQuestionWhoseAnswerWasOnItsWayIsAnsweredOnResume() async throws {
        let h = try harness(mode: .text)
        try await h.startThroughIntro()
        let held = Gate()
        h.talker.enqueue(.text("Never shown.", gate: held))
        await h.engine.candidateTyped(question)
        try await eventually { h.talker.requestCount == 2 }

        await h.engine.pause()
        try await h.advance(by: 30, step: 5)
        #expect(h.talker.requestCount == 2, "nothing is asked while the interview is paused")

        h.talker.enqueue(answer)
        await h.engine.resume()
        try await eventually("asked again at once, with no time passing") { h.talker.requestCount == 3 }
        held.open()
        #expect(lastUserBlocks(h.talkerRequests[2]) == [question], "their words, once, and no silence event")
        try await eventually { await h.snapshot().transcript.last?.text == answer }
        #expect(await candidateLines(h).map(\.text) == [question])
    }

    @Test func theOpeningOnItsWayIsAskedForAgain() async throws {
        let h = try harness(mode: .text)
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { h.talker.requestCount == 1 }

        await h.engine.pause()
        h.talker.enqueue(Harness.intro)
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 2 }
        held.open()
        #expect(stateText(h.talkerRequests[1]).contains("Open the interview"))
        try await eventually { await h.phase() == .clarify }
        #expect(await h.snapshot().problemRevealed)
    }

    @Test("A nudge on its way isn't owed to anyone: the engine asks again when one is due")
    func aNudgeOnItsWayIsNotAskedForAgain() async throws {
        let h = try harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue(.text("Never shown.", gate: Gate()))
        try await h.advance(by: 80, step: 1)
        try await eventually { h.talker.requestCount == 2 }
        await h.engine.pause()
        await h.engine.resume()
        await settle()  // quiet: a pause and resume ask nothing again
        #expect(h.talker.requestCount == 2)
    }

    // MARK: - A turn being spoken

    @Test func wordsBeingSaidWhenItPausedAreAnsweredOnResumeWithTheirLastWords() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        let start = try await startSpeaking(h, partial: "can the list")

        await h.engine.pause()
        let frozen = await h.snapshot().elapsed
        stopSpeaking(h, saying: question, startedAt: start)
        try await eventually("their last words came in") { await h.engine.turn?.decoded == question }
        try await h.advance(by: 10, step: 1)
        #expect(h.talker.requestCount == 1)

        h.talker.enqueue(answer)
        await h.engine.resume()
        try await eventually("answered at once") { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == [question])

        let line = try #require(await candidateLines(h).first)
        #expect(line.text == question)
        #expect(abs((line.end ?? 0) - frozen) < 0.01, "the interview's own clock, with the pause left out")
        #expect(abs(line.start - (frozen - 1)) < 0.01)
        #expect(abs(await h.engine.lastCandidateSpokeAt - frozen) < 0.01, "so no nudge comes on the heels of it")
    }

    @Test func aTurnThatHadStoppedGoesOutWithWhatWasHeard() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        _ = try await startSpeaking(h, partial: "can the list be empty")
        h.input!.send(.paused(at: h.clock.now))
        try await eventually { await h.engine.turn?.speaking == false }

        await h.engine.pause()
        try await h.advance(by: 10, step: 1)
        h.talker.enqueue(answer)
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["can the list be empty"], "no re-decode came, so the words so far")
    }

    @Test("What's said after the turn's last words, with the sheet up, wasn't said to the interviewer")
    func wordsAfterItsLastWordsDontCount() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        let start = try await startSpeaking(h, partial: "can the list")
        await h.engine.pause()
        stopSpeaking(h, saying: question, startedAt: start)
        try await eventually { await h.engine.turn?.decoded == question }

        // Reading their note aloud as they type it.
        h.input!.send(.resumed(at: h.clock.now))
        h.input!.send(.partial(text: "can the list be empty test three looks wrong", at: h.clock.now))
        h.input!.send(.paused(at: h.clock.now))
        h.input!.send(.transcript(text: "Can the list be empty? Test three looks wrong.", start: start, end: h.clock.now))
        try await eventually { await h.engine.pausedWork.turnSealed }
        await settle()
        try await h.advance(by: 5, step: 1)

        h.talker.enqueue(answer)
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == [question])
    }

    @Test func aTurnThatStartsAgainBeforeItsLastWordsCameKeepsWhatWasHeard() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        _ = try await startSpeaking(h, partial: "can the list be empty")
        await h.engine.pause()
        h.input!.send(.paused(at: h.clock.now))
        h.input!.send(.resumed(at: h.clock.now))
        h.input!.send(.partial(text: "can the list be empty test three looks wrong", at: h.clock.now))
        try await eventually { await h.engine.pausedWork.turnSealed }
        await settle()  // quiet: nothing is asked while paused
        h.talker.enqueue(answer)
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["can the list be empty"])
    }

    @Test func wordsThatStartWithTheSheetUpArentATurn() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        let commits = h.input!.commitCount
        await h.engine.pause()
        let start = h.clock.now
        h.input!.send(.speechStarted(at: start))
        h.input!.send(.partial(text: "test three looks wrong", at: start))
        try await h.advance(by: 1)
        stopSpeaking(h, saying: "Test three looks wrong.", startedAt: start)
        try await eventually("the turn ends with their stop") { await h.engine.turn == nil }
        #expect(await h.engine.turn == nil)

        await h.engine.resume()
        try await eventually("the ears are told to forget it") { h.input!.commitCount == commits + 1 }
        await settle()  // quiet: nothing is asked and no line is kept
        #expect(h.talker.requestCount == 1)
        #expect(await candidateLines(h).isEmpty)
    }

    @Test func aTurnStillGoingWhenTheSheetClosesJustGoesOn() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        let start = try await startSpeaking(h, partial: "can the list")
        await h.engine.pause()
        let frozen = await h.snapshot().elapsed
        try await h.advance(by: 20, step: 1)
        await h.engine.resume()
        await settle()  // quiet: no reply while they're still talking
        #expect(h.talker.requestCount == 1, "they're still talking")
        #expect(await h.engine.turn?.speaking == true)

        h.talker.enqueue(answer)
        try await h.advance(by: 1)
        stopSpeaking(h, saying: question, startedAt: start)
        try await h.advance(by: 5)
        try await eventually { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == [question])
        let line = try #require(await candidateLines(h).first)
        #expect(abs(line.start - (frozen - 1)) < 0.01, "a turn's times leave the pause out")
    }

    @Test func aReplyOwedFromAFalseEndOfTurnIsStillOwed() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        h.talker.enqueue(.text("Never heard.", gate: Gate()))
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.talker.requestCount == 2 }

        // A cough, which cancels the reply as a false end of turn, and then the pause.
        h.input!.send(.speechStarted(at: h.clock.now))
        try await eventually { await h.engine.replyOwed != nil }
        await h.engine.pause()
        h.input!.send(.paused(at: h.clock.now))
        await settle()  // quiet: nothing is asked while paused

        h.talker.enqueue(answer)
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests[2]) == [question])
    }

    // MARK: - A line being said

    @Test func aLineCutPartwayIsFinishedOnResume() async throws {
        let h = try harness(outputMode: .manual)
        try await h.startThroughIntro()
        h.talker.enqueue("No, there's always at least one value. So you needn't check that.")
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        h.output!.progress(h.output!.lines[1].id, heard: "No, there's")
        try await eventually { await h.engine.utterance?.heardSpoken == "No, there's" }

        await h.engine.pause()
        let cut = try #require(await h.snapshot().transcript.last { $0.speaker == .interviewer })
        #expect(cut.text == "No, there's" && cut.interrupted)

        h.talker.enqueue("There's always at least one value, so you needn't check that.")
        await h.engine.resume()
        try await eventually("the interviewer goes on at once") { h.talker.requestCount == 3 }
        let request = h.talkerRequests[2]
        #expect(lastUserBlocks(request) == ["[back after a pause]"])
        #expect(stateText(request).contains("missed the end of your last line"))
        #expect(request.messages.contains { $0.text == "No, there's —" }, "history has what was heard")
        try await eventually { h.output!.lines.count == 3 && h.output!.lines[2].feedFinished }
        #expect(h.output!.lines[2].text == "There's always at least one value, so you needn't check that.")
    }

    @Test("A cut line may be said again in full: the repetition guard would drop what they're owed")
    func aCutLineMayBeSaidAgain() async throws {
        let h = try harness(outputMode: .manual)
        try await h.startThroughIntro()
        let line = "The list always has at least one value, and values can repeat, so check the pairs carefully."
        h.talker.enqueue(line)
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        h.output!.progress(h.output!.lines[1].id, heard: "The list always has at least one value, and values can repeat, so check")
        try await eventually { await h.engine.utterance?.heardSpoken.isEmpty == false }

        await h.engine.pause()
        h.talker.enqueue(line)
        await h.engine.resume()
        try await eventually { h.output!.lines.count == 3 && h.output!.lines[2].feedFinished }
        #expect(h.output!.lines[2].text == line)
    }

    @Test func aLineNobodyHeardAWordOfIsAskedForAgainWithoutSayingSo() async throws {
        let h = try harness(outputMode: .manual)
        try await h.startThroughIntro()
        h.talker.enqueue("No, there's always at least one value.")
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }

        await h.engine.pause()
        #expect(!(await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.text.contains("always") }))
        h.talker.enqueue(answer)
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 3 }
        let request = h.talkerRequests[2]
        #expect(!request.messages.contains { $0.text.contains("back after a pause") }, "nothing was cut that they know of")
        #expect(request.messages.last { $0.role == .user }?.text.contains(question) == true)
    }

    @Test func aLineHeardToTheEndIsDone() async throws {
        let h = try harness(outputMode: .manual)
        try await h.startThroughIntro()
        h.talker.enqueue(answer)
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        h.output!.progress(h.output!.lines[1].id, heard: h.output!.lines[1].text)
        try await eventually { await h.engine.utterance?.heardSpoken == h.output!.lines[1].text }
        try await eventually { await h.engine.utterance?.feedDone == true }

        await h.engine.pause()
        await h.engine.resume()
        await settle()  // quiet: a pause and resume ask nothing again
        #expect(h.talker.requestCount == 2, "nothing was missed")
    }

    @Test func theirTurnOverACutLineComesFirst() async throws {
        let h = try harness(outputMode: .manual)
        try await h.startThroughIntro()
        h.talker.enqueue("No, there's always at least one value. So you needn't check that.")
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        h.output!.progress(h.output!.lines[1].id, heard: "No, there's")
        try await eventually { await h.engine.utterance?.heardSpoken == "No, there's" }

        let start = h.clock.now
        h.input!.send(.speechStarted(at: start))
        h.input!.send(.partial(text: "wait", at: start))
        try await eventually { await h.engine.turn != nil }
        await h.engine.pause()
        h.input!.send(.paused(at: h.clock.now))
        h.input!.send(.transcript(text: "Wait, what about duplicates?", start: start, end: h.clock.now))
        try await eventually { await h.engine.turn?.decoded != nil }

        h.talker.enqueue("They can repeat.")
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests[2]).contains("Wait, what about duplicates?"))
        #expect(!lastUserBlocks(h.talkerRequests[2]).contains("[back after a pause]"))
    }

    @Test("A holding line cut by the pause: the stall still follows up once, when the thinker has answered")
    func aStallFollowsUpByItself() async throws {
        var settings = EngineSettings()
        settings.thinkerSchedule.enabled = true
        let thinkerHeld = Gate()
        let h = try Harness(outputMode: .manual, settings: settings, thinkerGate: thinkerHeld)
        try await h.startThroughIntro()
        h.talker.enqueue("[NEED_THINKER]")
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { await h.engine.stall != nil }
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        let asked = h.talker.requestCount

        await h.engine.pause()
        h.talker.enqueue(answer)
        await h.engine.resume()
        await settle()  // quiet: the talker isn't asked while the stall answers
        #expect(h.talker.requestCount == asked, "the stall is what answers")

        thinkerHeld.open()
        try await eventually { await h.engine.notebooksReceived > 0 }
        try await h.advance(by: 1)
        try await eventually { h.talker.requestCount == asked + 1 }
        await settle()  // quiet: the talker is asked only once
        #expect(h.talker.requestCount == asked + 1, "once")
    }

    // MARK: - Nothing to go on from

    @Test func nothingStoppedNothingAsked() async throws {
        let h = try harness()
        try await h.startThroughIntro()
        await h.engine.pause()
        try await h.advance(by: 30, step: 5)
        await h.engine.resume()
        await settle()  // quiet: nothing is asked with nothing to go on
        #expect(h.talker.requestCount == 1)
        #expect(await h.snapshot().interviewer == .listening)
    }

    @Test("A pause for a failed model: Retry asks what it always asked, and a part-heard line stays as it was")
    func aFailedModelsPauseStaysAsItWas() async throws {
        let h = try harness(outputMode: .manual)
        try await h.startThroughIntro()
        let mid = Gate()
        var reply = ScriptedChatModel.Reply.text("Okay. Here's a second sentence you never hear.")
        reply.pauseAfter = 2
        reply.midGate = mid
        reply.error = .transport("offline")
        h.talker.enqueue(reply)
        try await h.say(question, score: 0.95)
        try await h.advance(by: 2)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].text == "Okay." }
        h.output!.progress(h.output!.lines[1].id, heard: "Okay.")
        mid.open()
        try await eventually { await h.snapshot().talkerFailure != nil }

        await h.engine.retryTalker()
        try await eventually("the room runs again") { !(await h.snapshot().isPaused) }
        #expect(h.talker.requestCount == 2, "the line was part heard: nothing is asked again")
        #expect(!(await h.snapshot().isPaused))
    }

    @Test func pausingTwiceAndResumingTwiceIsOnePause() async throws {
        let h = try harness(mode: .text)
        try await h.startThroughIntro()
        let held = Gate()
        h.talker.enqueue(.text("Never shown.", gate: held))
        await h.engine.candidateTyped(question)
        try await eventually { h.talker.requestCount == 2 }
        await h.engine.pause()
        await h.engine.pause()
        h.talker.enqueue(answer)
        await h.engine.resume()
        await h.engine.resume()
        try await eventually { h.talker.requestCount == 3 }
        held.open()
        try await eventually { await h.snapshot().transcript.last?.text == answer }
        #expect(h.talker.requestCount == 3)
    }
}
