import Foundation
import Testing
@testable import OpenGrindCore

/// What the guards wrote to the session log.
func guardNotes(_ h: Harness) -> [String] {
    h.sink.events.compactMap { e -> String? in
        if case .notice(let n) = e.kind, n.message.hasPrefix("Guard: ") { n.message } else { nil }
    }
}

func interviewerLines(_ h: Harness) async -> [String] {
    await h.snapshot().transcript.filter { $0.speaker == .interviewer }.map(\.text)
}

func cutInsLogged(_ h: Harness) -> Int {
    h.sink.events.filter { if case .cutIn = $0.kind { true } else { false } }.count
}

/// Settings for long text-mode runs: no nudges or thinker getting in the way of the clock.
func quietSettings() -> EngineSettings {
    var s = EngineSettings()
    s.thinkerSchedule.enabled = false
    s.silence.discussionNudgeAfter = 100_000
    s.silence.repeatNudgeAfter = 100_000
    s.silence.codingNudgeAfter = 100_000
    s.silence.testingNudgeAfter = 100_000
    s.silence.wrapUpNudgeAfter = 100_000
    return s
}

extension Harness {
    /// A typed turn and the reply (or replies, for a refusal) it gets; waits for the engine to settle.
    func typed(_ text: String, replies: String...) async throws {
        for reply in replies { talker.enqueue(reply) }
        let before = talker.requestCount
        await engine.candidateTyped(text)
        try await eventually("replies to \"\(text)\"") {
            let run = await engine.run
            let line = await engine.utterance
            return talker.requestCount >= before + max(1, replies.count) && run == nil && line == nil
        }
    }

    /// Typed turns that get the interview to coding with a correct, failing-one-test solution.
    func reachCoding() async throws {
        try await typed(Harness.approach, replies: "[TO_CODING] Okay, go ahead.")
        #expect(await phase() == .coding)
    }
}

// MARK: - Phase requests

@Suite(.serialized) struct EnginePhaseGuardTests {
    @Test func aRefusedMoveIsAskedAgainWithTheReasonAndNeverSpoken() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Can the list be empty?", replies: "[TO_CODING] It can't. Go ahead and code it.",
                          "It can't, there's always one value. How would you approach it?")
        #expect(await h.phase() == .clarify)
        #expect(await interviewerLines(h).last == "It can't, there's always one value. How would you approach it?")
        #expect(!(await interviewerLines(h)).contains { $0.contains("code it") }, "the refused reply is never said")
        #expect(h.talker.requestCount == 3)
        #expect(stateText(h.talkerRequests[1]).contains("Not yet: [TO_CODING]."), "the first request knew")
        let retry = stateText(h.talkerRequests[2])
        #expect(retry.contains("You started your reply with [TO_CODING], but the app keeps the interview in the "
                               + "clarifying phase: the approach hasn't been talked through yet."))
        #expect(lastUserBlocks(h.talkerRequests[2]) == ["Can the list be empty?"], "the same turn, asked again")
        #expect(guardNotes(h).contains { $0.contains("refused [TO_CODING] in clarify") })
        let history = await h.engine.conversation.messages
        #expect(placementViolations(history).isEmpty)
        #expect(history.filter { $0.role == .user }.flatMap(\.content).filter { $0 == .text("Can the list be empty?") }.count == 1)
    }

    @Test func aSecondRefusalSaysTheNeutralLineForThePhase() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Can k be zero?", replies: "[TO_CODING] Yes. Go ahead.", "[TO_CODING] Please start coding.")
        #expect(await h.phase() == .clarify)
        #expect(await interviewerLines(h).last == OutputFilter.fallbackLine(for: .clarify))
        #expect(h.talker.requestCount == 3, "asked again once, not twice")
    }

    @Test func aDesignWrapUpRefusedTwiceKeepsTheRetrysWords() async throws {
        let h = try Harness(mode: .text, dossier: Fixtures.designDossier)
        try await h.startThroughIntro()
        try await h.typed("Should it count by user?", replies: "[TO_WRAPUP] Yes. We're nearly done.",
                          "[TO_WRAPUP] Yes, by user. Say a node dies: what happens to its counts?")
        #expect(await h.phase() == .clarify, "still refused: no move")
        #expect(await interviewerLines(h).last == "Yes, by user. Say a node dies: what happens to its counts?",
                "the question stands, not the neutral line")
        #expect(h.talker.requestCount == 3, "asked again once, not twice")
    }

    @Test func codingFollowsACandidateWhoIsAlreadyWriting() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        await h.engine.codeChanged(Fixtures.solution)
        try await h.typed("Is this signature right?", replies: "[TO_CODING] It is. Keep going.")
        #expect(await h.phase() == .coding)
    }

    @Test func followUpsWaitForPassingTests() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.runTests()   // 1 of 2
        try await h.typed("I'm done.", replies: "[TO_TESTING] Walk me through the first example.")
        #expect(await h.phase() == .testing)
        try await h.typed("Five minus three is two, so it's true.",
                          replies: "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "What about k equal to zero?")
        #expect(await h.phase() == .testing, "a failing run with most of the time left")
        #expect(stateText(h.talkerRequests.last!).contains("their last run passed 1 of 2 tests"))

        h.runner.setResult(Fixtures.allPassRun)
        await h.engine.runTests()
        try await h.typed("Fixed it, everything passes.", replies: "[TO_FOLLOWUPS] What if the list didn't fit in memory?")
        #expect(await h.phase() == .followUps)
    }

    @Test func anEarlyFinisherGetsMoreFollowUpsNotWrapUp() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        h.runner.setResult(Fixtures.allPassRun)
        await h.engine.runTests()
        try await h.typed("Done, all the tests pass.", replies: "[TO_FOLLOWUPS] What if the list didn't fit in memory?")
        #expect(await h.phase() == .followUps)

        try await h.typed("I'd sort it externally and scan.", replies: "[TO_WRAPUP] We're about out of time. Any questions?",
                          "What if the values arrived as a stream?")
        #expect(await h.phase() == .followUps)
        #expect(await interviewerLines(h).last == "What if the values arrived as a stream?")
        let retry = stateText(h.talkerRequests.last!)
        #expect(retry.contains("Not yet: [TO_WRAPUP] or [END]."))
        #expect(retry.contains("Accepted from 30:00"))

        // Past the plan's 4 minutes of follow-ups: no "over budget, wrap up" while closing would be refused.
        try await h.advance(by: 6 * 60, step: 5)
        try await h.typed("A sliding window over a sorted stream.", replies: "Okay. What does that cost in memory?")
        #expect(!stateText(h.talkerRequests.last!).contains("Follow-ups are over their time budget"))
        #expect(await h.snapshot().phaseRemaining > 20 * 60)

        try await h.advance(by: 25 * 60, step: 5)
        try await h.typed("Linear in the window.", replies: "[TO_WRAPUP] We're about out of time. Any questions for me?")
        #expect(await h.phase() == .wrapUp, "closing is allowed from two thirds of the interview")
    }

    /// The review's case: "a greeting and 'let me read it'" met the 15-word floor.
    @Test func aGreetingIsNotAnApproach() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Thanks, nice to meet you too. Okay, let me read through the problem statement carefully first.",
                          replies: "[TO_CODING] Sure. Go ahead and start coding when you're ready.", "Sure, take your time.")
        #expect(await h.phase() == .clarify)
        #expect(await interviewerLines(h).last == "Sure, take your time.")
    }

    /// The review's case: an approach asked as a question counted for nothing, so a good
    /// talker's move was refused and asked again with a reason that contradicted the transcript.
    @Test func anApproachAskedAsAQuestionIsAccepted() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Could I keep a set of the values I've seen and, for each new value, check whether x minus k "
                          + "or x plus k is already in it? That would be linear, right?",
                          replies: "[TO_CODING] Yes, that works and it's linear. Go ahead and code it.")
        #expect(await h.phase() == .coding)
        #expect(h.talker.requestCount == 2, "accepted the first time")
    }

    /// The review's case: in voice, the speculative request starts at the pause, before end of
    /// turn adds the turn to the transcript, and it is the request that gets used. Its state told
    /// the talker "Not yet: [TO_CODING]" on the very turn that described the approach.
    @Test func theSpeculativeRequestCountsTheTurnItAnswers() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("[TO_CODING] Okay, go ahead and code it.")
        try await h.say(Harness.approach, score: 0.9)
        try await eventually("speculative request") { h.talker.requestCount == 2 }
        try await h.advance(by: 1.0)
        try await h.spokenLine(2)
        #expect(h.talker.requestCount == 2, "the speculative request was the one used")
        #expect(!stateText(h.talkerRequests[1]).contains("Not yet: [TO_CODING]"))
        #expect(await h.phase() == .coding)
    }

    /// The other half: the speculative request's "Not yet:" line can go stale before end of
    /// turn (here the candidate pastes code in the gap, so coding would now be accepted). Such a
    /// request isn't reused; the turn is asked again with the current line.
    @Test func aSpeculativeRequestWhoseNoteChangedIsNotReused() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        h.talker.enqueue("Okay. Take your time.")
        h.talker.enqueue("Okay. Walk me through what you've written.")
        try await h.say("Let me just write something.", score: 0.9)
        try await eventually("speculative request") { h.talker.requestCount == 2 }
        #expect(stateText(h.talkerRequests[1]).contains("Not yet: [TO_CODING]"))
        await h.engine.codeChanged(Fixtures.solution)
        try await h.advance(by: 1.0)
        #expect(try await h.spokenLine(2) == "Okay. Walk me through what you've written.")
        try #require(h.talker.requestCount == 3, "asked again rather than reused")
        #expect(!stateText(h.talkerRequests[2]).contains("Not yet:"))
    }

    /// The review's case: "stop" phrases matched anywhere, so algorithm talk lifted the guard on
    /// `[END]` and a weak talker ended the interview in coding at minute 0.
    @Test func algorithmTalkDoesNotLetTheInterviewEnd() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        try await h.typed("So I want to stop when the two pointers cross.",
                          replies: "[END] Okay. Thanks for your time today.", "[WAIT]")
        #expect(!(await h.engine.ended))
        #expect(await h.phase() == .coding)
        #expect(guardNotes(h).contains { $0.contains("refused [END] in coding") })
    }

    /// The review's case: "that should work" inside a trace set a "done" that never went away,
    /// and follow-ups opened with a failing hidden test two turns later.
    @Test func aDoneInsideATraceDoesNotOpenFollowUps() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        try await h.typed("Let me trace it.", replies: "[TO_TESTING] Sure, walk me through the first example.")
        #expect(await h.phase() == .testing)
        try await h.typed("For the first example that should work, but the hidden case fails, let me look.", replies: "Okay.")
        try await h.typed("Hmm, still looking at it.",
                          replies: "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "Take your time.")
        #expect(await h.phase() == .testing)
    }

    /// The task's rule (the review found it narrowed to "done" said during testing): done, and
    /// testing visited, opens follow-ups. Said while coding, it counts after a turn of testing.
    @Test func doneSaidWhileCodingOpensFollowUpsAfterATurnOfTesting() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        try await h.typed("Okay, I'm done. I think it works.",
                          replies: "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "[TO_TESTING] Walk me through it.")
        #expect(await h.phase() == .testing, "not straight past testing")
        try await h.typed("With one, five, three and k two: one goes in, five isn't a match, three minus two is one, "
                          + "so it returns true.", replies: "[TO_FOLLOWUPS] Okay. What if the list didn't fit in memory?")
        #expect(await h.phase() == .followUps)
    }

    @Test func anEditAfterDoneWithdrawsIt() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        try await h.typed("I'm done.", replies: "[TO_TESTING] Walk me through the first example.")
        await h.engine.codeChanged(Fixtures.solution.replacingOccurrences(of: "seen = set()", with: "seen = {nums[0]}"))
        try await h.typed("Hmm, let me change the start.",
                          replies: "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "Okay.")
        #expect(await h.phase() == .testing)
    }

    /// The simulation of 30 Oct: a small talker answered fourteen wrap-up turns with only
    /// "[TO_WRAPUP]", and the interviewer said nothing for 85 s, through "I'm done."
    @Test func aMoveWithNoWordsIsAskedAgainForThem() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed(Harness.approach, replies: "[TO_CODING]", "Okay, go ahead and code it.")
        #expect(await h.phase() == .coding)
        #expect(await interviewerLines(h).last == "Okay, go ahead and code it.")
        #expect(h.talker.requestCount == 3)
        #expect(stateText(h.talkerRequests[2]).contains(
            "Your reply was only [TO_CODING], so the interview is now in the coding phase but you said nothing."))
        #expect(lastUserBlocks(h.talkerRequests[2]) == [Harness.approach], "the same turn, asked again")
        #expect(guardNotes(h).contains("Guard: a reply was only [TO_CODING]: asked again for its words"))
    }

    @Test func aMoveWithNoWordsTwiceSaysThePhasesNeutralLine() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed(Harness.approach, replies: "[TO_CODING]", "[TO_CODING]")
        #expect(await h.phase() == .coding)
        #expect(await interviewerLines(h).last == OutputFilter.fallbackLine(for: .coding))
        #expect(h.talker.requestCount == 3, "asked again once, not twice")
    }

    @Test func aTagForThePhaseItIsInCanStillMeanSilence() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        let said = await interviewerLines(h)
        try await h.typed("Let me write the loop first.", replies: "[TO_CODING]", "[WAIT]")
        #expect(await interviewerLines(h) == said)
        #expect(stateText(h.talkerRequests.last!).contains("the interview is already in the coding phase"))
    }

    @Test func aBareEndStillSaysGoodbye() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue("[END]")
        await h.engine.candidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?")
        try await eventually { await h.engine.ended }
        #expect(await interviewerLines(h).last == EngineSettings().lines.closing)
        #expect(h.talker.requestCount == 2, "a stock line, not another request")
    }

    @Test func theNeutralLineIsNotSaidTwiceRunning() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Can k be zero?", replies: "[TO_CODING] Yes. Go ahead.", "[TO_CODING] Please start coding.")
        try await h.typed("Can it be negative?", replies: "[TO_CODING] No. Go ahead.", "[TO_CODING] Start coding.")
        let lines = await interviewerLines(h)
        #expect(Array(lines.suffix(2)) == OutputFilter.fallbackLines(for: .clarify))
    }

    @Test func askingToStopLetsTheInterviewClose() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue("[END] Of course. Thanks for your time today.")
        await h.engine.candidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?")
        try await eventually { await h.engine.ended }
        #expect(await h.snapshot().endReason == .completed)
        #expect(await interviewerLines(h).last == "Of course. Thanks for your time today.")
    }
}

// MARK: - Control tags in the middle of a reply

@Suite(.serialized) struct EngineStrayTagTests {
    @Test func strayTagsAreNeitherSpokenNorObeyedButLogged() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed(Harness.approach, replies: "Okay. What does that cost? [TO_CODING] [WAIT] Go ahead. [WAIT]")
        #expect(await h.phase() == .clarify, "only a tag that opens the reply is a request")
        #expect(await interviewerLines(h).last == "Okay. What does that cost? Go ahead.")
        #expect(guardNotes(h).contains("Guard: removed 3 tags not at the start of the reply: [WAIT]×2, [TO_CODING]"))
        let record = h.sink.events.compactMap { e -> TalkerReplyRecord? in
            if case .talkerReply(let r) = e.kind { r } else { nil }
        }.last
        #expect(record?.tags == [], "the record lists only the tag the reply opened with")
    }
}

// MARK: - An [END] after the reply's first words

@Suite(.serialized) struct EngineLateEndTests {
    func records(_ h: Harness) -> [TalkerReplyRecord] {
        h.sink.events.compactMap { e -> TalkerReplyRecord? in
            if case .talkerReply(let r) = e.kind { r } else { nil }
        }
    }

    /// 18 Nov: the talker wrote `[END]` after its goodbye every time, it was removed, and the
    /// interview ran 11 minutes past wrap-up.
    @Test func anEndAfterTheGoodbyeEndsTheInterviewAfterTheGoodbye() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue("Of course. Thanks for your time today. Good luck. [END]")
        await h.engine.candidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?")
        try await eventually { await h.engine.ended }
        #expect(await h.snapshot().endReason == .completed)
        #expect(await interviewerLines(h).last == "Of course. Thanks for your time today. Good luck.")
        #expect(guardNotes(h).isEmpty, "nothing was removed or refused")
        #expect(records(h).last?.tags == [.end])
        #expect(h.talker.requestCount == 2, "no other request")
    }

    @Test func anEndBetweenSentencesSaysTheWordsOnEitherSide() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue("Of course, thanks for your time. [END] Good luck with the rest.")
        await h.engine.candidateTyped("I'm sorry, something came up and I have to leave. Can we end the interview?")
        try await eventually { await h.engine.ended }
        #expect(await interviewerLines(h).last == "Of course, thanks for your time. Good luck with the rest.")
        #expect(await h.snapshot().endReason == .completed)
    }

    /// The same guards as an opening `[END]`: in coding at minute 0 it is refused. Words were said,
    /// so they stand, nothing is asked again, and the interview goes on.
    @Test func anEndTheGuardsRefuseAfterWordsWereSaidLeavesTheReplyAndTheInterview() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        let before = h.talker.requestCount
        try await h.typed("So I want to stop when the two pointers cross.",
                          replies: "That works. Thanks for your time. [END]")
        #expect(h.talker.requestCount == before + 1, "not asked again")
        #expect(!(await h.engine.ended))
        #expect(await h.phase() == .coding)
        #expect(await interviewerLines(h).last == "That works. Thanks for your time.")
        #expect(guardNotes(h).contains { $0.contains("refused [END] in coding after words were said") })
        #expect(records(h).last?.tags == [])
    }

    /// A reply that moves to wrap-up ends on a question for the candidate, so an `[END]` in it
    /// doesn't close the session on that question.
    @Test func anEndInTheReplyThatMovedToWrapUpWaitsForTheAnswer() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("I'm sorry, I have to wrap up soon. Can we end the interview?",
                          replies: "[TO_WRAPUP] Of course. Any questions for me? [END]")
        #expect(await h.phase() == .wrapUp)
        #expect(!(await h.engine.ended))
        #expect(await interviewerLines(h).last == "Of course. Any questions for me?")
        #expect(guardNotes(h).contains("Guard: removed 1 tag not at the start of the reply: [END]"))
    }
}

// MARK: - Repetition

@Suite(.serialized) struct EngineRepetitionTests {
    @Test func anExactRepeatIsTreatedAsWaitAndTheNextTurnIsTold() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Hmm.", replies: "Take your time. What are you thinking?")
        try await h.typed("I'm still thinking.", replies: "Take your time. What are you thinking?")
        #expect(await interviewerLines(h).count == 2, "the repeat said nothing")
        #expect(guardNotes(h).contains { $0.contains("repeated one of the last 3 lines") })
        let history = await h.engine.conversation.messages
        #expect(history.last?.role == .user, "like [WAIT], the turn joins history without a reply")
        #expect(placementViolations(history).isEmpty)

        try await h.typed("Maybe a set?", replies: "What would you put in it?")
        #expect(stateText(h.talkerRequests.last!).contains("Your previous reply repeated something you had already said"))
        #expect(await interviewerLines(h).last == "What would you put in it?")
        try await h.typed("The values.", replies: "Okay. And then?")
        #expect(!stateText(h.talkerRequests.last!).contains("Your previous reply repeated"), "said once")
    }

    /// The review's case: asked to repeat the question, a good talker repeated it and the guard
    /// dropped it, leaving just "Sure.".
    @Test func askedToRepeatTheInterviewerRepeats() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("I think the set handles it.", replies: "What would your loop do with a single element?")
        try await h.typed("Sorry, could you repeat the question?", replies: "Sure. What would your loop do with a single element?")
        #expect(await interviewerLines(h).last == "Sure. What would your loop do with a single element?")
        try await h.typed("Sorry?", replies: "What would your loop do with a single element?")
        #expect(await interviewerLines(h).last == "What would your loop do with a single element?")
        #expect(guardNotes(h).isEmpty)
        #expect(RepetitionSettings().asksForRepeat("I didn't catch that, sorry"))
        #expect(RepetitionSettings().asksForRepeat("Sorry, I didn't get that."))
        #expect(!RepetitionSettings().asksForRepeat("I'd keep a set of what I've seen."))
    }

    @Test func aNearRepeatKeepsOnlyItsAcknowledgement() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Hmm.", replies: "Take your time. What are you thinking?")
        try await h.typed("Still thinking.", replies: "Okay. Take your time — what are you thinking about?")
        #expect(await interviewerLines(h).last == "Okay.")
    }

    @Test func differentQuestionsShortAnswersAndNewEndingsAreSaid() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Is it sorted?", replies: "No, it isn't.")
        try await h.typed("Is it unique?", replies: "No, it isn't.")
        try await h.typed("Linear time.", replies: "What's the time complexity of your solution?")
        try await h.typed("Linear.", replies: "What's the space complexity of your solution?")
        try await h.typed("Hmm.", replies: "Take your time. What are you thinking?")
        try await h.typed("Not sure.", replies: "Take your time. Want to try the first example?")
        #expect(await interviewerLines(h).suffix(6) == [
            "No, it isn't.", "No, it isn't.", "What's the time complexity of your solution?",
            "What's the space complexity of your solution?", "Take your time. What are you thinking?",
            "Take your time. Want to try the first example?",
        ])
        #expect(guardNotes(h).isEmpty)
    }

    /// A sentence is held back only while the reply is still the start of a recent line.
    @Test func onlyAReplyThatStartsLikeARecentLineWaits() {
        let check = RepetitionGuard(recentLines: ["Take your time. What are you thinking?", "Yes."], minWords: 4)
        #expect(check.recent == [["take", "your", "time", "what", "are", "you", "thinking"]], "short lines don't count")
        #expect(check.mightRepeat(RepetitionGuard.keyWords("Take your time.")))
        #expect(!check.mightRepeat(RepetitionGuard.keyWords("What about duplicates?")))
        #expect(check.repeats(RepetitionGuard.keyWords("Okay, so take your time. What are you thinking about?")))
        #expect(!check.repeats(RepetitionGuard.keyWords("Take your time.")))
        #expect(RepetitionGuard.keyWords("Okay. Got it.").isEmpty)
    }
}

// MARK: - Stale thinker advice

@Suite(.serialized) struct EngineStaleAdviceTests {
    static func cutIn(_ confidence: Double) -> Notebook {
        Fixtures.notebook(cutIn: Notebook.CutInAdvice(
            should: true, reason: .misunderstanding, confidence: confidence, line: "What does it need to return?"))
    }

    /// A slow thinker flagged a misunderstanding after the code had changed
    /// and run, and the engine cut in on it.
    @Test func notesWrittenBeforeTheLatestEditAndRunCannotCutIn() async throws {
        let gate = Gate()
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        h.thinker.enqueue(.text(Fixtures.notebookJSON(Self.cutIn(0.95)), gate: gate))
        try await h.reachCoding()
        try await h.advance(by: 1.25)
        try await eventually("thinker running") { h.thinker.requestCount == 1 }
        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.runTests()   // 1 of 2: not proof either way
        try await h.advance(by: 3)
        gate.open()
        try await eventually("stale notebook") { await h.engine.notebooksReceived >= 1 }
        try await h.advance(by: 5)
        #expect(cutInsLogged(h) == 0)
        #expect(guardNotes(h).contains { $0.contains("dropped a misunderstanding cut-in: the notes were written before") })
    }

    @Test func aPendingCutInIsDroppedWhenTheCodeChanges() async throws {
        let h = try Harness(mode: .text, notebook: Self.cutIn(0.9), thinkerEnabled: true)
        try await h.startThroughIntro()
        try await h.typed("So I return the two positions.", replies: "Okay.")
        try await h.advance(by: 1.25)
        try await eventually { await h.engine.pendingCutIn != nil }
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return [0, 1]")
        #expect(await h.engine.pendingCutIn == nil)
        #expect(guardNotes(h).contains { $0.contains("dropped a misunderstanding cut-in: the code changed") })
    }

    @Test func codeThatPassesEveryTestIsNeverAMisunderstanding() async throws {
        let h = try Harness(mode: .text, notebook: Self.cutIn(0.95), thinkerEnabled: true)
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        h.runner.setResult(Fixtures.allPassRun)
        await h.engine.runTests()
        try await eventually("fresh notes after the run") {
            let current = await h.engine.notebookIsCurrent
            let pending = await h.engine.pendingCutIn
            return current && pending != nil
        }
        try await h.advance(by: 5)
        #expect(cutInsLogged(h) == 0)
    }

    @Test(arguments: [(0.8, 0), (0.9, 1)])
    func whileCodingAMisunderstandingNeedsMoreConfidence(confidence: Double, cutIns: Int) async throws {
        let h = try Harness(mode: .text, notebook: Self.cutIn(confidence), thinkerEnabled: true)
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return [0, 1]")
        try await h.advance(by: 1.25)
        try await eventually { await h.engine.notebookIsCurrent }
        try await h.advance(by: 3)
        await settle()  // quiet: no further cut-in is logged
        #expect(cutInsLogged(h) == cutIns)
    }

    static let level2 = Notebook.HintAdvice(
        levelGiven: 1, due: true, nextLevel: 2, wording: "Where could you keep the values you've seen?")

    /// The review's case: hints were held back by staleness like cut-ins, so one edit while the
    /// thinker ran withheld a due hint, while the notes still said it was due. The talker gave
    /// it anyway, the leak filter (not unlocked without the directive) dropped it, and the
    /// candidate heard the clarify fallback.
    @Test func aDueHintIsGivenThoughTheyTypedWhileTheThinkerRan() async throws {
        let gate = Gate()
        let h = try Harness(mode: .text, notebook: Fixtures.notebook(hint: Self.level2), thinkerEnabled: true)
        try await h.startThroughIntro()
        h.thinker.enqueue(.text(Fixtures.notebookJSON(Fixtures.notebook(hint: Self.level2)), gate: gate))
        try await h.typed("I only have the nested loop.", replies: "Okay.")
        try await h.advance(by: 1.25)
        try await eventually("thinker running") { h.thinker.requestCount == 1 }
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    for i in range(len(nums)):")
        gate.open()
        try await eventually("notebook") { await h.engine.notebook != nil }
        try await h.typed("Still stuck.", replies: "Could you keep the values you've seen in a hash set?")
        #expect(stateText(h.talkerRequests.last!).contains("give hint level 2"))
        #expect(await interviewerLines(h).last == "Could you keep the values you've seen in a hash set?")
        #expect(await h.snapshot().hintLevelGiven == 2)
    }

    /// A run can show they're no longer stuck, so a hint waits for notes that have seen it.
    @Test func aHintWaitsForNotesThatHaveSeenTheLatestRun() async throws {
        let first = Gate(), second = Gate()
        let json = Fixtures.notebookJSON(Fixtures.notebook(hint: Self.level2))
        let h = try Harness(mode: .text, notebook: Fixtures.notebook(hint: Self.level2), thinkerEnabled: true)
        try await h.startThroughIntro()
        h.thinker.enqueue(.text(json, gate: first))
        h.thinker.enqueue(.text(json, gate: second))
        try await h.typed("I only have the nested loop.", replies: "Okay.")
        try await h.advance(by: 1.25)
        try await eventually("thinker running") { h.thinker.requestCount == 1 }
        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.runTests()
        first.open()
        try await eventually("the run's thinker call") { h.thinker.requestCount == 2 }
        try await h.typed("Let me look at it.", replies: "Okay.")
        var state = stateText(h.talkerRequests.last!)
        #expect(!state.contains("give hint level 2"))
        #expect(!state.contains("A hint is due"), "the notes don't invite a hint the engine holds back")
        second.open()
        try await eventually("notes that saw the run") { await h.engine.notebookCoversLatestRun }
        try await h.typed("Still stuck.", replies: "Where could you keep the values you've seen?")
        state = stateText(h.talkerRequests.last!)
        #expect(state.contains("give hint level 2"))
    }

    /// The notes' "A hint is due" line is shown only with the directive: a demanding interviewer
    /// holds level 3 back before the time warning, and the filter would block it.
    @Test func theNotesDontOfferAHintTheEngineHoldsBack() async throws {
        let hint = Notebook.HintAdvice(levelGiven: 2, due: true, nextLevel: 3, wording: "Look up each value's partner.")
        let h = try Harness(mode: .text, notebook: Fixtures.notebook(hint: hint), strictness: .demanding, thinkerEnabled: true)
        try await h.startThroughIntro()
        try await h.typed("Stuck.", replies: "Okay.")
        try await h.advance(by: 1.25)
        try await eventually { await h.engine.notebook != nil }
        try await h.typed("Still stuck.", replies: "What have you tried so far?")
        let state = stateText(h.talkerRequests.last!)
        #expect(!state.contains("give hint level 3"))
        #expect(!state.contains("A hint is due"))
        #expect(state.contains("Summary: Working through it."), "the rest of the notes are there")
    }

    @Test func staleNotesLoseTheirReadyLines() async throws {
        var n = Fixtures.notebook()
        n.playbook = [Notebook.PlaybookLine(condition: "they're stuck", say: "Go ahead and write the code.")]
        let h = try Harness(mode: .text, notebook: n, thinkerEnabled: true)
        try await h.startThroughIntro()
        try await h.typed("Can k be zero?", replies: "Yes.")
        try await h.advance(by: 1.25)
        try await eventually { await h.engine.notebookIsCurrent }
        try await h.typed("Okay.", replies: "Mm-hm.")
        #expect(stateText(h.talkerRequests.last!).contains("Go ahead and write the code."))
        await h.engine.codeChanged(Fixtures.solution)
        try await h.typed("Is this okay?", replies: "Walk me through it.")
        let state = stateText(h.talkerRequests.last!)
        #expect(!state.contains("Go ahead and write the code."))
        #expect(state.contains("from before their latest edit or test run"))
    }
}

// MARK: - Time limits, snapshot, live state, phrases

@Suite(.serialized) struct EngineScalingAndStateTests {
    @Test func timeLimitsScaleWithTheInterviewLength() async throws {
        var settings = quietSettings()
        settings.thinkerSchedule.enabled = false
        let h = try Harness(mode: .text, settings: settings, durationMinutes: 15,
                            talkerFallback: { _ in .text("Okay, noted.") })
        try await h.startThroughIntro()
        // 10 and 5 minutes left at 45 minutes are 3:20 and 1:40 left at 15.
        try await h.advance(by: 11 * 60 + 30, step: 5)
        #expect(!h.talkerRequests.contains { stateText($0).contains("are left and they haven't started coding") })
        #expect(await h.phase() == .approach)
        try await h.advance(by: 20, step: 5)
        try await eventually { h.talkerRequests.contains { stateText($0).contains("About 3 minutes are left and they haven't started coding") } }
        #expect(h.talkerRequests.contains { lastUserBlocks($0).last == "[clock: 3:20 left]" })
        try await h.advance(by: 100, step: 5)
        #expect(await h.phase() == .followUps)
        try await eventually { h.talkerRequests.contains { stateText($0).contains("About 2 minutes are left, so the interview has moved to follow-ups") } }
    }

    @Test func timeLimitSettingsKeepTheirValuesAtFortyFiveMinutes() {
        let base = TimeLimitSettings()
        #expect(base.scaled(toMinutes: 45) == base)
        let short = base.scaled(toMinutes: 15)
        #expect(abs(short.warnAt - 200) < 1e-9 && abs(short.forceFollowUpsAt - 100) < 1e-9)
        #expect(short.timeUpGrace == 30, "one closing exchange takes the same time")
        #expect(Directive.minutesLeft(600) == "10 minutes")
        #expect(Directive.minutesLeft(70) == "a minute")
        #expect(Directive.minutesLeft(20) == "under a minute")
    }

    @Test func theSnapshotHasTheLastTalkerRequestAndTheMicLevel() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        #expect(await h.snapshot().lastTalkerRequestAt == 0, "the intro request")
        try await h.advance(by: 2)
        h.talker.enqueue("It's never empty.")
        try await h.say("Can it be empty?", score: 0.9)
        try await eventually { h.talker.requestCount == 2 }
        let at = try #require(await h.snapshot().lastTalkerRequestAt)
        #expect(abs(at - 3) < 0.01, "sent at the pause, interview time")
        h.input!.send(.level(0.42))
        try await eventually { await h.snapshot().inputLevel == 0.42 }
        h.input!.send(.level(7))
        try await eventually { await h.snapshot().inputLevel == 1 }
        #expect(!h.sink.events.contains { if case .speechInput(.level) = $0.kind { true } else { false } })
    }

    @Test func theTalkerIsToldWhatIsInTheEditorAndHowTheLastRunWent() async throws {
        let h = try Harness(mode: .text, starterCode: Fixtures.pythonStarter)
        try await h.startThroughIntro()
        try await h.typed("Can it be empty?", replies: "No.")
        #expect(stateText(h.talkerRequests.last!).contains("Work so far: the editor is empty; no test run yet."))
        try await h.advance(by: 60, step: 5)
        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.runTests()
        try await h.advance(by: 30, step: 5)
        try await h.typed("Should I go ahead and write the code?", replies: "You have. Walk me through it.")
        #expect(stateText(h.talkerRequests.last!).contains(
            "Work so far: they have written 6 lines of code (last edit 0:30 ago); the last run, at 1:00, passed 1 of 2 tests."))
        await h.engine.codeChanged(Fixtures.solution + "\n# k = 0?")
        try await h.typed("Hmm.", replies: "Okay.")
        #expect(stateText(h.talkerRequests.last!).contains("passed 1 of 2 tests, and they have edited the code since."))
    }

    @Test func theStockPhrasesAreWhatTheEngineAsksTheMouthToPrepare() async throws {
        let h = try Harness()
        try await h.startThroughIntro()
        let config = InterviewConfig(dossier: Fixtures.dossier, mode: .voice)
        let phrases = InterviewEngine.stockPhrases(config: config, settings: EngineSettings())
        try await eventually { h.output!.prepared == phrases }
        #expect(phrases.contains("Thanks for your time today, it was good talking with you."))
        #expect(phrases.contains(OutputFilter.fallbackLine(for: .testing)))
        #expect(Set(phrases).count == phrases.count)
    }
}

// MARK: - The live state's work line

@Suite struct TalkerWorkSoFarTests {
    func state(code: String = "", lines: Int? = nil, run: RunResult? = nil, runAt: TimeInterval? = nil,
               editedAgo: TimeInterval? = nil, runAgo: TimeInterval? = nil) -> String {
        var s = TalkerTurnState(
            elapsed: 600, totalDuration: 2700, phase: .coding, phaseElapsed: 60, phaseBudget: 1080, language: .python,
            code: code, codeEditedAgo: editedAgo, lastRun: run, lastRunAgo: runAgo)
        s.linesWritten = lines
        s.lastRunAt = runAt
        return s.workSoFar
    }

    @Test func eachEditorAndRunStateReadsPlainly() {
        #expect(state() == "Work so far: the editor is empty; no test run yet.")
        #expect(state(code: "def f():\n    pass\n", lines: 0) == "Work so far: nothing written yet beyond the starter code; no test run yet.")
        #expect(state(code: Fixtures.solution, lines: 6, run: Fixtures.allPassRun, runAt: 545, editedAgo: 70, runAgo: 55)
            == "Work so far: they have written 6 lines of code (last edit 1:10 ago); the last run, at 9:05, passed 2 of 2 tests (all of them).")
        let compile = RunResult(status: .compileError, language: .java, cases: [], message: "error: ';' expected", wallTimeMs: 1)
        #expect(state(code: "x = (", lines: 1, run: compile, runAt: 500).hasSuffix("the last run, at 8:20, did not compile."))
        let script = RunResult(status: .compileError, language: .python, cases: [], message: "SyntaxError", wallTimeMs: 1)
        #expect(state(code: "x = (", lines: 1, run: script, runAt: 500).hasSuffix("did not start: an error before any test ran."))
        #expect(state(code: "x = 1", lines: nil).contains("they have written 1 line of code"))
    }

    @Test func aWalkthroughRedrawsARefusedDrawingWithoutSayingSo() {
        var s = TalkerTurnState(elapsed: 600, totalDuration: 2700, phase: .approach, phaseElapsed: 60, phaseBudget: 0,
                                language: .python, code: "")
        s.drawingProblems = ["point at \"cache\": no such part"]
        #expect(s.render().contains("say in a few words that it didn't come"), "an interview or a Socratic lesson owns up")
        s.lessonLine = "Lesson: step 1 of 4."
        let walk = s.render()
        #expect(walk.contains("did NOT reach the board:") && walk.contains("- point at \"cache\": no such part"))
        #expect(walk.contains("Never say a drawing failed") && walk.contains("never repeat what they already heard"))
        #expect(!walk.contains("say in a few words that it didn't come"))
    }

    @Test func aCleanRunIsNotRepeatedBelowTheCode() {
        var s = TalkerTurnState(elapsed: 600, totalDuration: 2700, phase: .testing, phaseElapsed: 60, phaseBudget: 360,
                                language: .python, code: Fixtures.solution, lastRun: Fixtures.allPassRun, lastRunAgo: 5)
        s.moveNote = "Not yet: [TO_FOLLOWUPS]."
        let text = s.render()
        #expect(!text.contains("Last test run"))
        let lines = text.components(separatedBy: "\n")
        #expect(lines[3].hasPrefix("Work so far:"), "right under the clock and the phase")
        #expect(lines[4] == "Not yet: [TO_FOLLOWUPS].")
    }
}
