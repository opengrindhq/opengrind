import Foundation
import Testing
@testable import OpenGrindCore

/// Talk and read: the person speaks, the replies are text. The engine has ears and no mouth, which the
/// session of any other mode never has, so each rule that assumed "ears mean a mouth" is checked here.
@Suite(.serialized) struct TalkAndReadEngineTests {
    static let reply = "Notice that values can repeat. That matters for how you store them, so think about it first."

    @Test func theModeHasEarsAndNoMouth() {
        #expect(IOMode.voiceInTextOut.hearsSpeech && !IOMode.voiceInTextOut.speaksAloud)
        #expect(IOMode.voice.hearsSpeech && IOMode.voice.speaksAloud)
        #expect(!IOMode.textInVoiceOut.hearsSpeech && IOMode.textInVoiceOut.speaksAloud)
        #expect(!IOMode.text.hearsSpeech && !IOMode.text.speaksAloud)
        #expect(!IOMode.offered.contains(.voiceInTextOut), "Learn's and Interview's pickers don't offer it")
        #expect(IOMode.allCases.contains(.voiceInTextOut))
        #expect(IOMode.voiceInTextOut.offeredOrNearest == .voice)
        #expect(IOMode.offered.allSatisfy { $0.offeredOrNearest == $0 })
    }

    /// The talker is told its words are read, not spoken, and still that the ears mishear; the thinker reads a transcript from speech.
    @Test func thePromptsSayTheRepliesAreReadAndTheEarsMishear() throws {
        let note = try TalkerPrompt.modeNote(.voiceInTextOut, dossier: Fixtures.dossier, dictionary: ["memoise"], person: "learner")
        #expect(note.contains("Nothing you write is spoken") && !note.contains("spoken aloud"))
        #expect(note.contains("mishears technical words") && note.contains("\"memoise\""))
        #expect(PromptLibrary.placeholders(in: note).isEmpty)
        let thinker = try ThinkerSession(config: InterviewConfig(dossier: Fixtures.dossier, mode: .voiceInTextOut)).systemPrompt
        #expect(thinker.contains("speech recognition"))
        #expect(!(try ThinkerSession(config: InterviewConfig(dossier: Fixtures.dossier, mode: .text)).systemPrompt.contains("speech recognition")))
    }

    @Test func aSpokenTurnGetsATextReplyAndNothingIsSpoken() async throws {
        let h = try Harness(mode: .voiceInTextOut)
        #expect(h.output == nil)
        try await h.startThroughIntro()
        let input = try #require(h.input)
        #expect(input.started)
        h.talker.enqueue(Self.reply)
        try await h.say("Where should I start?", score: 0.9)
        try await h.advance(by: 0.25)
        try await eventually { await h.snapshot().transcript.count == 3 }
        try await eventually("the reply is whole") { await h.engine.utterance == nil }
        let snap = await h.snapshot()
        #expect(snap.transcript.map(\.speaker) == [.interviewer, .candidate, .interviewer])
        #expect(snap.transcript[1].text == "Where should I start?")
        #expect(snap.transcript[2].text == Self.reply && !snap.transcript[2].interrupted)
        #expect(await h.engine.settings.outputRoute == .headphones, "no sound out, no echo to guard against")
        // The ears are never told the interviewer is speaking: there is no voice to turn their thresholds up for.
        #expect(!input.speakingCalls.contains(true))
    }

    @Test func theRouteIsIgnoredWithoutAMouth() async throws {
        let h = try Harness(mode: .voiceInTextOut)
        await h.engine.setOutputRoute(.speakers)
        #expect(await h.engine.settings.outputRoute == .headphones)
        let spoken = try Harness(mode: .voice)
        await spoken.engine.setOutputRoute(.speakers)
        #expect(await spoken.engine.settings.outputRoute == .speakers, "with a mouth, the route still counts")
    }

    /// Spoken over a reply that is still streaming in, the reply isn't cut: nobody is interrupted, and half a reply is worth nothing.
    /// What they said is their turn once the reply is done.
    @Test func speechOverAStreamingReplyDoesNotCutIt() async throws {
        let h = try Harness(mode: .voiceInTextOut)
        try await h.startThroughIntro()
        let gate = Gate()
        var streaming = ScriptedChatModel.Reply.text(Self.reply)
        streaming.pauseAfter = 6
        streaming.midGate = gate
        h.talker.enqueue(streaming)
        h.talker.enqueue("Yes, they can be negative.")
        try await h.say("Where should I start?", score: 0.9)
        try await h.advance(by: 0.25)
        try await eventually("the reply is on its way") { await h.engine.utterance != nil }

        let input = try #require(h.input)
        input.send(.speechStarted(at: h.clock.now))
        input.send(.partial(text: "wait", at: h.clock.now))
        try await h.advance(by: 0.75)
        input.send(.partial(text: "wait can the values be negative", at: h.clock.now))
        try await h.advance(by: 0.5)
        await settle()  // quiet: the typed reply isn't stopped
        #expect(await h.engine.utterance?.stopRequested == false, "a spoken reply would have been stopped by now")
        #expect(await h.engine.turn?.overlap == true)

        gate.open()
        try await eventually("the reply finished") { await h.engine.utterance == nil }
        let reply = try #require(await h.snapshot().transcript.last { $0.speaker == .interviewer })
        #expect(reply.text == Self.reply && !reply.interrupted)

        // Their words are now simply their turn.
        let pause = h.clock.now
        input.send(.paused(at: pause))
        input.send(.turnScore(probability: 0.9, at: pause))
        input.send(.transcript(text: "Wait, can the values be negative?", start: pause - 1, end: pause))
        try await h.advance(by: 1)
        try await eventually("their words became a turn") {
            await h.snapshot().transcript.contains { $0.speaker == .candidate && $0.text == "Wait, can the values be negative?" }
        }
    }

    /// With a mouth the same speech does cut the line, so the rule above is the mode's and not the engine's.
    @Test func aSpokenReplyIsStillCutByRealSpeech() async throws {
        let h = try Harness(mode: .voice, outputMode: .manual)
        try await h.startThroughIntro()
        h.talker.enqueue(Self.reply)
        try await h.say("Where should I start?", score: 0.9)
        try await h.advance(by: 0.25)
        try await eventually { h.output!.lines.count == 2 && h.output!.lines[1].feedFinished }
        try await eventually { await h.engine.utterance?.audibleAt != nil }
        let line = h.output!.lines[1]
        h.input!.send(.speechStarted(at: h.clock.now))
        h.input!.send(.partial(text: "wait", at: h.clock.now))
        try await h.advance(by: 0.75)
        h.input!.send(.partial(text: "wait can the values be negative", at: h.clock.now))
        try await eventually("stopped") { h.output!.stops == [line.id] }
    }

    /// A reply that is read is still being read when its last word is on screen: the silence timers start after that.
    @Test func theSilenceTimersWaitForTheReading() async throws {
        let words = Self.reply.split(separator: " ").count
        let reading = try Harness(mode: .voiceInTextOut)
        let expected = Double(words) / EngineSettings().silence.readingWordsPerSecond
        #expect(await reading.engine.readingTime(of: Self.reply) == expected)
        #expect(expected > 3 && expected <= EngineSettings().silence.readingCap)
        let long = String(repeating: "word ", count: 200)
        #expect(await reading.engine.readingTime(of: long) == EngineSettings().silence.readingCap, "capped")
        #expect(await reading.engine.readingTime(of: "") == 0)

        // Heard replies, and typed ones, need none: the line ends when it is heard, and typing says when they are ready.
        for mode in [IOMode.voice, .textInVoiceOut, .text] {
            let h = try Harness(mode: mode)
            #expect(await h.engine.readingTime(of: Self.reply) == 0, "\(mode)")
        }
    }

    @Test func theLineEndMovesOnByTheReadingTime() async throws {
        let h = try Harness(mode: .voiceInTextOut)
        try await h.startThroughIntro()
        let end = await h.engine.lastInterviewerLineEnd
        let elapsed = await h.engine.elapsed
        let words = Double(Harness.intro.split(separator: " ").count)
        #expect(end > elapsed, "the intro is still being read")
        #expect(abs(end - elapsed - min(EngineSettings().silence.readingCap, words / EngineSettings().silence.readingWordsPerSecond)) < 1)
    }
}
