import Foundation
import Testing
@testable import OpenGrindCore

/// The opening is owed until some of it is heard (26 Nov). A person who speaks in the first seconds, while the opening is
/// still being written or is written and not yet audible, must never leave the statement hidden or the problem unpresented.
@Suite(.serialized) struct EngineIntroOwedTests {
    static let room = RoomMeasurement(outcome: .measured, seconds: 2, floorDB: -64, noiseDB: -58, peakVoice: 0.2, marginDB: 10, thresholdDB: -54)
    static let spokeFirst = "They spoke before you opened"

    static func opens(_ purpose: SessionPurpose) -> String { purpose == .learn ? "Open the session" : "Open the interview" }

    func talkerRequests(_ h: Harness) -> [ChatRequest] { h.talker.requests.filter { $0.purpose == .talker } }

    /// A sound that comes to nothing: an onset, a pause, and a re-decode that is empty or judged noise.
    func sound(_ h: Harness, noise: Bool) async throws {
        let input = try #require(h.input)
        let start = h.clock.now
        input.send(.speechStarted(at: start))
        try await eventually("onset") { await h.engine.turn != nil }
        try await h.advance(by: 0.25)
        let pause = h.clock.now
        input.send(.paused(at: pause))
        input.send(.turnScore(probability: 0.95, at: pause))
        if noise { input.send(.evidence(Heard.chair)) }
        input.send(.transcript(text: noise ? "Chair." : "", start: start, end: pause))
        try await h.advance(by: 2)
        try await eventually("the sound is over") { await h.engine.turn == nil }
    }

    /// Root cause 1: the sound cancelled the opening request and came to nothing, and nothing asked for the opening again.
    @Test(arguments: [SessionPurpose.interview, .learn], [false, true])
    func aSoundWhileTheOpeningIsWrittenAsksForItAgain(purpose: SessionPurpose, noise: Bool) async throws {
        let h = try Harness(purpose: purpose)
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { talkerRequests(h).count == 1 }
        h.talker.enqueue(Harness.intro)
        try await sound(h, noise: noise)
        try await eventually("the opening asked again") { talkerRequests(h).count == 2 }
        try await eventually("heard") { await h.phase() == .clarify }
        held.open()
        let snap = await h.snapshot()
        #expect(snap.problemRevealed)
        #expect(snap.transcript.filter { $0.speaker == .interviewer }.map(\.text) == [Harness.intro])
        #expect(!snap.transcript.contains { $0.speaker == .candidate })
        if noise { #expect(snap.droppedFragments.map(\.text) == ["Chair."]) }
        let again = stateText(talkerRequests(h)[1])
        #expect(again.contains(Self.opens(purpose)))
        #expect(!again.contains(Self.spokeFirst), "nothing of theirs to answer")
        #expect(talkerRequests(h).count == 2)
    }

    /// Root cause 2: words over an opening that was written but not yet audible dropped it and still marked it done, so the
    /// reply to "Hello, can you hear me?" never presented the problem. Held for the room (released by the measurement the real
    /// ears send just before the onset), or with the voice still being made.
    @Test(arguments: [SessionPurpose.interview, .learn], [false, true])
    func wordsBeforeTheOpeningIsHeardGetAnAnswerThatOpens(purpose: SessionPurpose, measuresRoom: Bool) async throws {
        let h = try Harness(outputMode: .manual, measuresRoom: measuresRoom, purpose: purpose)
        let output = try #require(h.output)
        output.holdStarts()
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually("opening written") { await h.engine.utterance?.feedDone == true }
        if measuresRoom {
            #expect(output.lines.isEmpty, "held for the room")
            h.input!.send(.roomMeasured(Self.room))
        }
        try await eventually("opening with the mouth") { output.lines.count == 1 && output.lines[0].feedFinished }

        let answer = "Yes, I can hear you fine. " + Harness.intro
        h.talker.enqueue(answer)
        try await h.say("Hello, can you hear me?", score: 0.95)
        try await h.advance(by: 2)
        try await eventually("the reply") { talkerRequests(h).count == 2 }
        try await eventually("the reply with the mouth") { output.lines.count == 2 && output.lines[1].feedFinished }
        var snap = await h.snapshot()
        #expect(output.lines[0].stopped, "the unheard opening was dropped")
        #expect(!snap.problemRevealed, "nothing of the opening has been heard yet")
        #expect(snap.phase == .intro)
        let reply = stateText(talkerRequests(h)[1])
        #expect(reply.contains(Self.opens(purpose)), "the reply carries the opening")
        #expect(reply.contains(Self.spokeFirst), "and answers them first")

        output.start(output.lines[1].id)
        try await eventually("shown as it's heard") { await h.snapshot().problemRevealed }
        output.complete(output.lines[1].id)
        try await eventually { await h.phase() == .clarify }
        snap = await h.snapshot()
        #expect(snap.transcript.filter { $0.speaker != .event }.map(\.text) == ["Hello, can you hear me?", answer])
    }

    /// A talker that answers the owed opening with [WAIT] gets the stock opening said for it, once: no request loop.
    @Test(arguments: [SessionPurpose.interview, .learn])
    func aWaitForTheOwedOpeningSaysTheStockOne(purpose: SessionPurpose) async throws {
        let h = try Harness(purpose: purpose)
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { talkerRequests(h).count == 1 }
        // The queue is empty: the re-ask gets the fallback, [WAIT].
        try await sound(h, noise: false)
        try await eventually("heard") { await h.phase() == .clarify }
        held.open()
        try await h.advance(by: 30)
        let stock = await h.engine.settings.lines.introFallback
        let snap = await h.snapshot()
        #expect(snap.problemRevealed)
        #expect(snap.transcript.filter { $0.speaker == .interviewer }.first?.text == stock)
        #expect(talkerRequests(h).count == 2)
    }

    /// They talk over three tries in a row, each before a word of it was audible; the one they let play presents it.
    @Test(arguments: [SessionPurpose.interview, .learn])
    func talkingOverEveryTryStillPresentsItWhenTheyStop(purpose: SessionPurpose) async throws {
        let h = try Harness(outputMode: .manual, purpose: purpose)
        let output = try #require(h.output)
        output.holdStarts()
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually { output.lines.count == 1 && output.lines[0].feedFinished }
        let words = ["Hello?", "Can you hear me?", "Is this working?"]
        for (i, text) in words.enumerated() {
            h.talker.enqueue("Yes, I can hear you. " + Harness.intro)
            try await h.say(text, score: 0.95)
            try await h.advance(by: 2)
            try await eventually("try \(i + 2)") { output.lines.count == i + 2 && output.lines[i + 1].feedFinished }
            #expect(!(await h.snapshot().problemRevealed))
            #expect(await h.phase() == .intro)
        }
        let last = try #require(output.lines.last)
        output.start(last.id)
        output.complete(last.id)
        try await eventually { await h.phase() == .clarify }
        #expect(await h.snapshot().problemRevealed)
        #expect(output.lines.dropLast().allSatisfy { $0.stopped })
        let requests = talkerRequests(h)
        #expect(requests.count == 4)
        #expect(requests.allSatisfy { stateText($0).contains(Self.opens(purpose)) }, "every try carried the opening")
        #expect(await h.snapshot().transcript.filter { $0.speaker == .interviewer }.count == 1)
    }

    /// Cut partway through an audible opening: the statement is up, and the next reply finishes the opening, once.
    @Test func anOpeningCutMidwayIsFinishedByTheNextReply() async throws {
        let h = try Harness(outputMode: .manual)
        let output = try #require(h.output)
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually { output.lines.count == 1 && output.lines[0].feedFinished }
        output.progress(output.lines[0].id, heard: "Hi, I'm Sam, thanks for joining.")
        try await eventually { await h.snapshot().problemRevealed }
        h.talker.enqueue("Sure. It's on your screen: find two values that differ by k.")
        try await h.say("Sorry, could you say that again? I didn't catch the problem.", score: 0.95, speakingFor: 2)
        try await eventually("cut") { await h.phase() == .clarify }
        try await h.advance(by: 2)
        try await eventually { talkerRequests(h).count == 2 && output.lines.count == 2 && output.lines[1].feedFinished }
        let reply = stateText(talkerRequests(h)[1])
        #expect(reply.contains("finish the opening"))
        #expect(!reply.contains("Open the interview"), "the opening was heard: not asked for again")
        output.complete(output.lines[1].id)
        try await eventually { await h.engine.utterance == nil }

        h.talker.enqueue("Good question.")
        try await h.say("Can the list be empty?", score: 0.95)
        try await h.advance(by: 2)
        try await eventually { talkerRequests(h).count == 3 }
        #expect(!stateText(talkerRequests(h)[2]).contains("finish the opening"), "said once")
    }

    /// Cut by "Sorry, one second": that reply is only the okay, and the opening is finished when they're back (seen on the
    /// real speech stack, 26 Nov: both notes rode one reply, and an okay alone would have cleared the finish note).
    @Test func anOpeningCutByAskingForAMomentIsFinishedWhenTheyAreBack() async throws {
        let h = try Harness(outputMode: .manual)
        let output = try #require(h.output)
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually { output.lines.count == 1 && output.lines[0].feedFinished }
        output.progress(output.lines[0].id, heard: "Hi, I'm Sam, thanks for joining.")
        try await eventually { await h.snapshot().problemRevealed }
        h.talker.enqueue("Sure, take your time.")
        try await h.say("Sorry, one second.", score: 0.95, speakingFor: 1)
        try await eventually("cut") { await h.phase() == .clarify }
        try await h.advance(by: 2)
        try await eventually { talkerRequests(h).count == 2 && output.lines.count == 2 && output.lines[1].feedFinished }
        let okay = stateText(talkerRequests(h)[1])
        #expect(okay.contains("take your time"))
        #expect(!okay.contains("finish the opening"), "the okay is all that reply says")
        output.complete(output.lines[1].id)
        try await eventually { await h.engine.utterance == nil }

        h.talker.enqueue("Okay. As I was saying: find two values that differ by k.")
        try await h.say("Okay, I'm back.", score: 0.95)
        try await h.advance(by: 2)
        try await eventually { talkerRequests(h).count == 3 }
        #expect(stateText(talkerRequests(h)[2]).contains("finish the opening"), "finished when they're back")
    }

    /// Every way an unheard opening ends leaves it owed. Here a pause: the line written but not yet audible is stopped, and
    /// Resume asks for the opening again (it used to count as done, and the statement came up unpresented).
    @Test(arguments: [SessionPurpose.interview, .learn])
    func aPauseOverAnUnheardOpeningAsksForItOnResume(purpose: SessionPurpose) async throws {
        let h = try Harness(outputMode: .manual, purpose: purpose)
        let output = try #require(h.output)
        output.holdStarts()
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually { output.lines.count == 1 && output.lines[0].feedFinished }
        await h.engine.pause()
        #expect(!(await h.snapshot().problemRevealed))
        #expect(await h.phase() == .intro)
        h.talker.enqueue(Harness.intro)
        await h.engine.resume()
        try await eventually("asked again") { talkerRequests(h).count == 2 && output.lines.count == 2 && output.lines[1].feedFinished }
        #expect(stateText(talkerRequests(h)[1]).contains(Self.opens(purpose)))
        output.start(output.lines[1].id)
        output.complete(output.lines[1].id)
        try await eventually { await h.phase() == .clarify }
        #expect(await h.snapshot().problemRevealed)
    }

    /// A lone filler before the opening held the floor 12 s as a thought in progress, so the opening came that late. Before
    /// the opening there is nothing to think about: the wait is the ordinary one.
    @Test func aFillerBeforeTheOpeningDoesntHoldTheFloor() {
        let policy = TurnPolicy()
        #expect(policy.requiredSilence(score: 0.1, text: "Hmm.", phase: .intro) < 3)
        #expect(policy.requiredSilence(score: 0.1, text: "Hmm.", phase: .approach) == policy.midThoughtSilence, "later it still waits")
    }

    @Test(arguments: [SessionPurpose.interview, .learn])
    func aFillerWhileTheOpeningIsWrittenGetsTheOpeningSoon(purpose: SessionPurpose) async throws {
        let h = try Harness(purpose: purpose)
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { talkerRequests(h).count == 1 }
        h.talker.enqueue(Harness.intro)
        try await h.say("Hmm.", score: 0.1, speakingFor: 0.5)
        try await h.advance(by: 3)
        try await eventually("the opening within 3 s of the filler") { talkerRequests(h).count == 2 }
        try await eventually { await h.phase() == .clarify }
        held.open()
        let again = stateText(talkerRequests(h)[1])
        #expect(again.contains(Self.opens(purpose)))
        #expect(!again.contains("stopped mid-sentence"))
        #expect(await h.snapshot().problemRevealed)
    }

    // MARK: Review findings

    /// A failed opening, then Retry: the retry's line isn't heard yet, so nothing is revealed early, and a talk-over of it
    /// still gets a reply that opens.
    @Test func retryAfterAFailedOpeningKeepsItOwed() async throws {
        let h = try Harness(outputMode: .manual)
        let output = try #require(h.output)
        output.holdStarts()
        h.talker.enqueue(.failure(.transport("offline")))
        await h.engine.start()
        try await eventually { await h.snapshot().talkerFailure != nil }
        h.talker.enqueue(Harness.intro)
        await h.engine.retryTalker()
        try await eventually("retry line") { output.lines.count == 1 && output.lines[0].feedFinished }
        #expect(talkerRequests(h).count == 2)
        #expect(!(await h.snapshot().problemRevealed))
        #expect(await h.phase() == .intro)
        h.talker.enqueue("Yes. " + Harness.intro)
        try await h.say("Hello, can you hear me?", score: 0.95)
        try await h.advance(by: 2)
        try await eventually { talkerRequests(h).count == 3 }
        #expect(stateText(talkerRequests(h)[2]).contains("Open the interview"))
    }

    /// A model switch drops the opening request: the new model is asked for it, and it is spoken.
    @Test func aModelSwitchDuringTheOpeningAsksTheNewModel() async throws {
        let h = try Harness()
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { talkerRequests(h).count == 1 }
        let other = ScriptedChatModel()
        other.enqueue(Harness.intro)
        await h.engine.replaceTalker(other, modelID: "other", effort: nil, thinking: .disabled, maxTokens: 250)
        try await h.advance(by: 1)
        try await eventually("heard") { await h.phase() == .clarify }
        held.open()
        #expect(other.requests.count == 1)
        #expect(stateText(other.requests[0]).contains("Open the interview"))
        #expect(await h.snapshot().transcript.first { $0.speaker == .interviewer }?.text == Harness.intro)
    }

    /// The voice ends the opening's line with nothing heard, nobody talking and the engine not stopping it: the voice isn't
    /// playing, so the problem is shown without it, and nothing is asked again.
    @Test func anOpeningTheVoiceNeverPlayedShowsTheProblem() async throws {
        let h = try Harness(outputMode: .manual)
        let output = try #require(h.output)
        output.holdStarts()
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually { output.lines.count == 1 && output.lines[0].feedFinished }
        await output.stop(id: output.lines[0].id)
        try await eventually { await h.phase() == .clarify }
        #expect(await h.snapshot().problemRevealed)
        try await h.advance(by: 5)
        #expect(talkerRequests(h).count == 1)
    }

    /// An echo stopped the partly heard opening, and the line was said on from where it was cut: the "finish the opening"
    /// note is done with, and no later reply carries it.
    @Test func aFalseCutOfTheOpeningLeavesNoFinishNote() async throws {
        let h = try Harness(outputMode: .manual)
        let output = try #require(h.output)
        let input = try #require(h.input)
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually { output.lines.count == 1 && output.lines[0].feedFinished }
        output.progress(output.lines[0].id, heard: "Hi, I'm Sam, thanks for joining.")
        // A long sound over the line: it takes the floor, and its re-decode is noise.
        let start = h.clock.now
        input.send(.speechStarted(at: start))
        input.send(.partial(text: "so what i was going to say is", at: start))
        try await h.advance(by: 1.5)
        try await eventually("taken over") { output.lines[0].stopped }
        h.talker.enqueue("We have about 45 minutes. It's on your screen now: find two values that differ by k.")
        let pause = h.clock.now
        input.send(.paused(at: pause))
        input.send(.turnScore(probability: 0.95, at: pause))
        input.send(.evidence(Heard.chair))
        input.send(.transcript(text: "Chair.", start: start, end: pause))
        try await h.advance(by: 2)
        try await eventually("said on") { output.lines.count == 2 && output.lines[1].feedFinished }
        #expect(stateText(talkerRequests(h)[1]).contains("A sound on their side stopped your last line"))
        output.start(output.lines[1].id)
        output.complete(output.lines[1].id)
        try await eventually { await h.engine.utterance == nil }
        h.talker.enqueue("Good question.")
        try await h.say("Can the list be empty?", score: 0.95)
        try await h.advance(by: 2)
        try await eventually { talkerRequests(h).count == 3 }
        #expect(!stateText(talkerRequests(h)[2]).contains("finish the opening"))
    }

    /// Cut after the voice started but before a word of it was heard: the statement stays on screen, the opening is still
    /// owed, and the reply opens rather than "finishing" an opening that isn't in its history.
    @Test func anOpeningCutBeforeItsFirstWordIsStillOwed() async throws {
        let h = try Harness(outputMode: .manual)
        let output = try #require(h.output)
        output.holdStarts()
        h.talker.enqueue(Harness.intro)
        await h.engine.start()
        try await eventually { output.lines.count == 1 && output.lines[0].feedFinished }
        output.start(output.lines[0].id)
        try await eventually { await h.snapshot().problemRevealed }
        h.talker.enqueue("Yes, I can hear you. " + Harness.intro)
        try await h.say("Hello, can you hear me? Is this thing on?", score: 0.95, speakingFor: 2)
        try await h.advance(by: 2)
        try await eventually { talkerRequests(h).count == 2 && output.lines.count == 2 && output.lines[1].feedFinished }
        #expect(output.lines[0].stopped)
        #expect(await h.snapshot().problemRevealed, "the statement isn't hidden again")
        #expect(await h.phase() == .intro)
        let reply = stateText(talkerRequests(h)[1])
        #expect(reply.contains("Open the interview"))
        #expect(!reply.contains("finish the opening"))
        output.start(output.lines[1].id)
        output.complete(output.lines[1].id)
        try await eventually { await h.phase() == .clarify }
    }

    /// [NEED_THINKER] on the reply that owes the opening: no holding line passes for it; the stock opening is said.
    @Test func aStallOnTheOwedOpeningSaysTheStockOne() async throws {
        let h = try Harness(thinkerEnabled: true)
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { talkerRequests(h).count == 1 }
        h.talker.enqueue("[NEED_THINKER]")
        try await h.say("Hello?", score: 0.95)
        try await h.advance(by: 2)
        try await eventually("heard") { await h.phase() == .clarify }
        held.open()
        let stock = await h.engine.settings.lines.introFallback
        #expect(await h.snapshot().transcript.first { $0.speaker == .interviewer }?.text == stock)
        #expect(await h.engine.stall == nil)
    }

    /// A model switch while the opening's line was being written: the line ends on what was written, plays out and is heard,
    /// instead of waiting for words that never come.
    @Test func aModelSwitchMidLineFinishesTheLine() async throws {
        let h = try Harness(outputMode: .manual)
        let output = try #require(h.output)
        let mid = Gate()
        var intro = ScriptedChatModel.Reply.text(Harness.intro)
        intro.pauseAfter = 8
        intro.midGate = mid
        h.talker.enqueue(intro)
        await h.engine.start()
        try await eventually("first sentence with the mouth") { output.lines.first?.chunks.isEmpty == false }
        let other = ScriptedChatModel()
        await h.engine.replaceTalker(other, modelID: "other", effort: nil, thinking: .disabled, maxTokens: 250)
        try await eventually("the line's feed is done") { output.lines[0].feedFinished }
        #expect(await h.engine.utterance?.feedDone == true)
        output.complete(output.lines[0].id)
        try await eventually { await h.phase() == .clarify }
        mid.open()
        #expect(await h.snapshot().transcript.first?.text == "Hi, I'm Sam, thanks for joining.")
        #expect(other.requests.isEmpty, "what was said is the opening")
    }

    /// "The voice isn't playing" describes the latest line of the opening only: a new request for the opening clears it, so a
    /// sound that cancels that request gets the model asked again, not the problem shown without the opening.
    @Test func aNewOpeningRequestClearsAnOldUnplayedLine() async throws {
        let h = try Harness()
        await h.engine.markOpeningUnplayed()
        let held = Gate()
        h.talker.enqueue(.text(Harness.intro, gate: held))
        await h.engine.start()
        try await eventually { talkerRequests(h).count == 1 }
        h.talker.enqueue(Harness.intro)
        try await sound(h, noise: false)
        try await eventually("asked again") { talkerRequests(h).count == 2 }
        try await eventually { await h.phase() == .clarify }
        held.open()
        #expect(await h.snapshot().transcript.first { $0.speaker == .interviewer }?.text == Harness.intro)
    }

    /// Help opens on their work with the problem already shown: a sound over its first request asks nothing again, and a
    /// [WAIT] there says no stock opening.
    @Test func helpIsUnchanged() async throws {
        let h = try Harness(talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, help: HelpTests.seed())
        let held = Gate()
        h.talker.enqueue(.text("I see your code.", gate: held))
        await h.engine.start()
        try await eventually { talkerRequests(h).count == 1 }
        #expect(await h.snapshot().problemRevealed)
        try await sound(h, noise: false)
        try await h.advance(by: 5)
        held.open()
        #expect(talkerRequests(h).count == 1)
        #expect(!(await h.snapshot().transcript.contains { $0.speaker == .interviewer }))
    }
}

extension InterviewEngine {
    /// Test only: as if an earlier line of the opening had ended unplayed.
    func markOpeningUnplayed() { openingUnplayed = true }
}
