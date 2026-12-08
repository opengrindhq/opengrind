import Foundation
import Testing
@testable import OpenGrindCore

/// The lost switch's words: what says they don't follow, and the requests that stand.
@Suite struct LostSignalsTests {
    let l = LostSettings()

    @Test func theRealLessonsLostTurnsAreSigns() {
        for text in ["I don't know.", "Wait, what? I didn't get you.", "I don't understand anything.", "No idea.",
                     "What do you mean by small class?", "I'm not able to follow.", "Sorry, can you repeat that?",
                     "What was the question?", "Hmm, I’m lost.", "what are we trying to solve here", "What does that mean?",
                     "Okay, what does it mean?"] {
            #expect(l.soundsLost(text), "\(text)")
        }
        for text in ["I'd keep a set of what I've seen.", "Seven.", "I know, it's the hash.", "Yes, a lock.",
                     "Can the prices be negative?", "I understand now.", "What does hashing mean?",
                     "So a set of what I've seen, and what does that mean for the cost?"] {
            #expect(!l.soundsLost(text), "\(text)")
        }
    }

    @Test func teachMeAndDoTheMathAreRequests() {
        for text in ["Just teach me.", "I want you to teach me everything.", "Tell me.", "Okay, just tell me.", "Can you just tell me?",
                     "Please stop asking me questions.", "Just explain it instead.", "Teach me instead."] {
            #expect(l.asksToBeTaught(text), "\(text)")
        }
        for text in ["Can you tell me what a hash is?", "Let me explain my idea.", "I'll tell you what I think.", "Teaching is hard.",
                     "Can you explain it to me?", "Please explain the second part.", "Explain it."] {
            #expect(!l.asksToBeTaught(text), "\(text)")
        }
        for text in ["Do the math.", "Can you do the math?", "You do the maths, please.", "Can you calculate it?"] {
            #expect(l.asksForTheMath(text), "\(text)")
        }
        #expect(!l.asksForTheMath("I'll calculate it: five times three is fifteen."))
    }
}

/// The lost switch in a lesson, with a scripted teacher.
@Suite(.serialized) struct LostSwitchTests {
    /// A lesson by stages: a question with no outline, so it isn't stepped (`StepsCarryOnTests` has the stepped one).
    func lesson(purpose: SessionPurpose = .learn, settings: EngineSettings? = nil, lost: Bool = true) async throws -> Harness {
        let h = try Harness(mode: .text, settings: settings, talkerFallback: { _ in .text("[WAIT]") }, purpose: purpose,
                            dossier: Fixtures.socraticDossier, lost: lost)
        try await h.startThroughIntro("Hi, I'm Sam. We'll learn this one together. Tell me what it's asking.")
        return h
    }

    /// One typed turn and the teacher's reply to it, finished.
    func typed(_ h: Harness, _ text: String, replies: String) async throws {
        h.talker.enqueue(replies)
        let before = h.talker.requestCount
        await h.engine.candidateTyped(text)
        try await eventually("a request for \(text)") { h.talker.requestCount > before }
        try await eventually("the reply to \(text)") { await h.engine.run == nil && h.talker.requestCount > before }
    }

    func state(_ h: Harness) -> String { h.talkerRequests.last.map(stateText) ?? "" }

    func switches(_ h: Harness) -> [Bool] {
        h.sink.events.compactMap { if case .lostSwitch(let on, _) = $0.kind { on } else { nil } }
    }

    func said(_ h: Harness) async -> [String] {
        await h.snapshot().transcript.filter { $0.speaker == .interviewer }.map(\.text)
    }

    static let explains = "They are lost"

    @Test func twoSignsTurnItOnAndAQuestionEndingTheReplyIsntSaid() async throws {
        let h = try await lesson()
        try await typed(h, "I don't know.", replies: "That's fine. We keep each number we've passed.")
        #expect(!state(h).contains(Self.explains), "one sign is not enough")
        try await typed(h, "Wait, what? I didn't get you.",
                        replies: "We keep every number we've passed in a set. Then each new one is one look. Does that make sense?")
        #expect(state(h).contains(Self.explains))
        #expect(switches(h) == [true])
        let last = await said(h).last ?? ""
        #expect(last.contains("one look"))
        #expect(!last.contains("Does that make sense?"))
        #expect(h.sink.events.contains { e in
            if case .notice(let n) = e.kind { n.message.contains("while they were lost") } else { false }
        })
    }

    @Test func aQuestionOfTheirOwnTurnsItOff() async throws {
        let h = try await lesson()
        try await typed(h, "No idea.", replies: "We keep the numbers we've passed.")
        try await typed(h, "I'm confused.", replies: "We keep the numbers in a set.")
        #expect(switches(h) == [true])
        try await typed(h, "Why a set and not a list?", replies: "A set answers whether a number is in it at once. Which would you use?")
        #expect(switches(h) == [true, false])
        #expect(!state(h).contains(Self.explains))
        #expect(await said(h).last?.hasSuffix("Which would you use?") == true, "off again, its question is said")
    }

    @Test func aRightAnswerTheMentorRecordsTurnsItOff() async throws {
        let h = try await lesson()
        try await typed(h, "I don't know.", replies: "We keep the numbers we've passed.")
        try await typed(h, "I don't get it.", replies: "We keep the numbers in a set.")
        await h.engine.handleNotebook(Fixtures.notebook(evidence: [
            .init(minute: 0, dimension: .problemSolving, polarity: .positive, observation: "an earlier right answer"),
        ]))
        #expect(switches(h) == [true], "nothing right said since it came on")
        try await typed(h, "Oh, so a set.", replies: "Yes.")
        let minute = await h.engine.elapsed / 60
        await h.engine.handleNotebook(Fixtures.notebook(evidence: [
            .init(minute: minute, dimension: .problemSolving, polarity: .positive, observation: "named the set"),
        ]))
        #expect(switches(h) == [true, false])
    }

    @Test func theNextStageTurnsItOffAndItsSignsStartAgain() async throws {
        let h = try await lesson()
        try await typed(h, "I don't know.", replies: "We keep the numbers we've passed.")
        try await typed(h, "No idea.", replies: "We keep them in a set.")
        await h.engine.setPhase(.approach, reason: "test")
        #expect(switches(h) == [true, false])
        try await typed(h, "I don't know.", replies: "Okay.")
        #expect(!state(h).contains(Self.explains), "one sign in the new stage")
    }

    @Test func theStuckFlagCountsOnceATurn() async throws {
        let h = try await lesson()
        var stuck = Fixtures.notebook()
        stuck.flags.stuck = 0.9
        try await typed(h, "Hmm, maybe sort it.", replies: "Sorting is one way.")
        await h.engine.handleNotebook(stuck)
        await h.engine.handleNotebook(stuck)
        #expect(switches(h).isEmpty, "two notebooks on one turn are one sign")
        try await typed(h, "Maybe a loop?", replies: "A loop over what?")
        await h.engine.handleNotebook(stuck)
        #expect(switches(h) == [true])
        var low = stuck
        low.flags.stuck = 0.5
        await h.engine.handleNotebook(low)
        #expect(switches(h) == [true])
    }

    @Test func onlyARightAnswerAfterTheSwitchCameOnTurnsItOff() async throws {
        let h = try await lesson()
        try await typed(h, "I don't know.", replies: "We keep the numbers we've passed.")
        try await h.advance(by: 30, step: 1)
        try await typed(h, "I don't get it.", replies: "We keep the numbers in a set.")
        #expect(switches(h) == [true])
        let onAt = await h.engine.lost.onAt
        try await typed(h, "Oh, so a set.", replies: "Yes.")
        await h.engine.handleNotebook(Fixtures.notebook(evidence: [
            .init(minute: (onAt - 20) / 60, dimension: .problemSolving, polarity: .positive, observation: "right, just before"),
        ]))
        #expect(switches(h) == [true], "evidence from before it came on doesn't count")
    }

    @Test func theStuckFlagIsNoSignInHelp() async throws {
        let h = try await lesson(purpose: .help)
        var stuck = Fixtures.notebook()
        stuck.flags.stuck = 0.9
        try await typed(h, "Hmm, maybe sort it.", replies: "Sorting is one way.")
        await h.engine.handleNotebook(stuck)
        try await typed(h, "Maybe a loop?", replies: "A loop over what?")
        await h.engine.handleNotebook(stuck)
        #expect(switches(h).isEmpty, "being stuck at their own code is normal in help")
    }

    @Test func aSilenceAfterAQuestionIsASignThenTheAnswerThenAHold() async throws {
        let h = try await lesson()
        try await typed(h, "I don't know.", replies: "That's fine. We keep each number we've passed.")
        try await typed(h, "Okay.", replies: "So here's three, one, two. Which pair adds to three?")
        let before = h.talker.requestCount
        try await h.advance(by: 64, step: 1)
        #expect(switches(h) == [true], "a minute of silence after the question is the second sign")
        #expect(h.talker.requestCount == before)
        h.talker.enqueue("One and two add to three, so that's the pair.")
        try await h.advance(by: 30, step: 1)
        try await eventually("the nudge") { h.talker.requestCount == before + 1 }
        let nudge = stateText(h.talkerRequests[before])
        #expect(nudge.contains("answer it yourself"))
        #expect(!nudge.contains("Nudge gently"))
        try await eventually("the answer said") { await h.engine.run == nil }
        try await h.advance(by: 400, step: 2)
        #expect(h.talker.requestCount == before + 1, "a second long silence holds the lesson")
        #expect(h.sink.events.contains { e in
            if case .notice(let n) = e.kind { n.message.contains("the lesson holds") } else { false }
        })
        try await typed(h, "Sorry, I was away.", replies: "No problem.")
        #expect(await h.engine.lost.wait == nil)
    }

    @Test func teachMeAndDoTheMathStandForTheRestOfTheLesson() async throws {
        let h = try await lesson()
        try await typed(h, "Just teach me.", replies: "Sure.")
        #expect(state(h).contains("ask at most one question a stage"))
        try await typed(h, "Can you do the math?", replies: "Sure.")
        #expect(state(h).contains("they asked you to do the sums"))
        await h.engine.setPhase(.approach, reason: "test")
        try await typed(h, "I want you to teach me everything.", replies: "Sure.")
        let s = state(h)
        #expect(s.contains("Ask them no more questions"))
        #expect(!s.contains("ask at most one question"))
        #expect(s.contains("they asked you to do the sums"), "a new stage keeps the requests")
        #expect(switches(h).isEmpty, "a request is not a sign")
    }

    @Test func twoRepliesInARowThatAskGetAnExplainingOne() async throws {
        let h = try await lesson()
        try await typed(h, "It wants two numbers that differ by k.", replies: "Right. What would you try first?")
        try await typed(h, "Every pair.", replies: "Okay. How many pairs is that for four numbers?")
        try await typed(h, "Six.", replies: "Yes, six pairs. Every pair grows fast.")
        #expect(h.talkerRequests.dropLast().last.map(stateText)?.contains("explain the next point yourself") == false)
        #expect(state(h).contains("explain the next point yourself"))
        try await typed(h, "Okay.", replies: "Go on.")
        #expect(!state(h).contains("explain the next point yourself"), "an explaining reply resets the count")
    }

    @Test func interviewsAndOffSettingsHaveNone() async throws {
        let interview = try await lesson(purpose: .interview)
        try await typed(interview, "I don't know.", replies: "Okay.")
        try await typed(interview, "No idea.", replies: "What would you try? Which one?")
        #expect(!state(interview).contains(Self.explains))
        #expect(switches(interview).isEmpty)
        let off = try await lesson(lost: false)
        try await typed(off, "I don't know.", replies: "Okay.")
        try await typed(off, "No idea.", replies: "Okay.")
        #expect(switches(off).isEmpty)
    }

    @Test func helpHasItToo() async throws {
        let h = try await lesson(purpose: .help)
        try await typed(h, "I don't know.", replies: "That's fine.")
        try await typed(h, "I don't understand.", replies: "Let's look at your loop.")
        #expect(state(h).contains(Self.explains))
    }
}
