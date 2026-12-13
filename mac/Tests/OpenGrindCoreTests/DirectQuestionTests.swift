import Foundation
import Testing
@testable import OpenGrindCore

@Suite struct DirectQuestionTests {
    let q = DirectQuestionSettings()

    @Test func theRealInterviewsQuestionsAskTheInterviewer() {
        // Each was said in the first recorded interview; the first was answered with [WAIT].
        for phase in [Phase.approach, .coding, .testing] {
            #expect(q.asksTheInterviewer("What do you think?", phase: phase))
            #expect(q.asksTheInterviewer("Yeah, what do you think?", phase: phase))
            #expect(q.asksTheInterviewer("Hello, are you there?", phase: phase))
            #expect(q.asksTheInterviewer("Does that se cut uh seem right to you?", phase: phase))
            #expect(q.asksTheInterviewer("What do you mean? Can you clarify? What do you mean by return for a single day?",
                                         phase: phase))
        }
        // Its statements don't.
        for text in ["Just one teacher value.", "And teacher value. Yeah.", "Time complexity and space complexity is of one.",
                     "No extra space used.", "I covered max profit X goes to zero. Uh and then first integer will be",
                     "and then uh down max properly yep this should work"] {
            #expect(!q.asksTheInterviewer(text, phase: .approach), "\(text)")
            #expect(!q.asksTheInterviewer(text, phase: .coding), "\(text)")
        }
    }

    @Test func permissionAndRequestsCountWithoutAQuestionMark() {
        for text in ["Can I use a hash map", "Okay, so should I start coding?", "Is it okay if I use extra space",
                     "Could you repeat the constraints", "Do you want me to run the tests?", "Hello?", "Hello.",
                     "I think that's it, what do you think", "Am I on the right track?", "Is that right?"] {
            #expect(q.asksTheInterviewer(text, phase: .coding), "\(text)")
        }
    }

    @Test func questionsTheyAskThemselvesDontCount() {
        // Thinking aloud while coding or tracing: only the forms above count.
        for text in ["What do I need here?", "So what's the minimum so far?", "Is this i or i minus one?",
                     "How do I get the max?", "Okay, so that's O of n, right?", "Why is this failing?"] {
            #expect(!q.asksTheInterviewer(text, phase: .coding), "\(text)")
            #expect(!q.asksTheInterviewer(text, phase: .testing), "\(text)")
        }
        // In discussion a question is for the interviewer, unless it's about their own next step.
        #expect(q.asksTheInterviewer("Can the prices be negative?", phase: .clarify))
        #expect(q.asksTheInterviewer("Okay, so that's O of n, right?", phase: .approach))
        #expect(q.asksTheInterviewer("What am I supposed to return for an empty list?", phase: .clarify))
        #expect(q.asksTheInterviewer("What should I return for an empty list?", phase: .clarify))
        for text in ["What do I do with the minimum?", "Where was I?", "What else?", "Hmm, what's next?",
                     "How can I do better?"] {
            #expect(!q.asksTheInterviewer(text, phase: .approach), "\(text)")
        }
    }

    @Test func onlyTheLastSentenceCounts() {
        // Answered or abandoned: no answer is owed.
        #expect(!q.asksTheInterviewer("Should I use a map? No, a variable is enough.", phase: .coding))
        #expect(!q.asksTheInterviewer("Is that right? Yeah, it is.", phase: .approach))
        // A trailing hesitation isn't an answer.
        #expect(q.asksTheInterviewer("Does that make sense? Um.", phase: .coding))
        #expect(!q.asksTheInterviewer("Okay.", phase: .approach))
        #expect(!q.asksTheInterviewer("", phase: .approach))
        // "Sounds good." and "That makes sense." acknowledge; they don't ask.
        #expect(!q.asksTheInterviewer("Okay, sounds good.", phase: .approach))
        #expect(!q.asksTheInterviewer("That makes sense.", phase: .approach))
    }
}

@Suite(.serialized) struct EngineDirectQuestionTests {
    static let answer = "Before that, what does your loop do as the list gets longer?"

    /// The first recorded interview, engine clock 227–246, replayed through the engine as its
    /// ears heard it, with a talker that answers `[WAIT]` unless directed to answer (as the real one
    /// did three times). The two statements stay unanswered; "What do you think?" gets an answer.
    @Test func aWaitToWhatDoYouThinkIsAskedAgainForAnAnswer() async throws {
        let directive = Directive.answerDirectQuestion.text
        let h = try Harness(talkerFallback: { request in
            stateText(request).contains(directive) ? .text(Self.answer) : .text("[WAIT]")
        })
        try await h.startThroughIntro()
        try await eventually { await h.engine.utterance == nil }
        await h.engine.setPhase(.approach, reason: "replay")
        try await h.replaySpeech(RecordedInterview1.waitedQuestion)
        try await h.advance(by: 1)
        // The whole line, not its transcript entry: the entry shows the sentence the moment its "?"
        // arrives, and the reply's record is logged when the stream ends.
        try await h.spokenLine(2)
        #expect(await interviewerLines(h).last == Self.answer)

        let candidate = await h.snapshot().transcript.filter { $0.speaker == .candidate }.map(\.text)
        #expect(candidate == ["Just one teacher value.", "And teacher value. Yeah.", "What do you think?"])
        let asked = h.talkerRequests.filter { stateText($0).contains(directive) }
        #expect(asked.count == 1)
        #expect(lastUserBlocks(asked[0]).last == "What do you think?")
        #expect(h.replyRecords.dropFirst().map(\.tags) == [[.wait], [.wait], []])
        #expect(guardNotes(h).contains { $0.contains("(\"What do you think?\"): asked again") })
    }

    @Test func aRhetoricalQuestionWhileCodingIsLeftToWait() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        let before = h.talker.requestCount
        try await h.typed("Okay, so what do I need here?", replies: "[WAIT]")
        #expect(h.talker.requestCount == before + 1)
        #expect(h.replyRecords.last?.tags == [.wait])
    }

    @Test func aQuestionIsAskedAgainOnceAndASecondWaitStands() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        let before = h.talker.requestCount
        try await h.typed("Can I use a long for the profit?", replies: "[WAIT]", "[WAIT]")
        #expect(h.talker.requestCount == before + 2)
        #expect(stateText(h.talkerRequests.last!).contains(Directive.answerDirectQuestion.text))
        #expect(await interviewerLines(h).last == "Okay, go ahead.", "nothing new was said")

        // Asking for time to think may be answered with [WAIT].
        let again = h.talker.requestCount
        try await h.typed("Can I take a minute to think?", replies: "[WAIT]")
        #expect(h.talker.requestCount == again + 1)
    }

    @Test func aDesignQuestionWaitedTwiceGetsTheStockAnswer() async throws {
        let h = try Harness(mode: .text, settings: quietSettings(), dossier: Fixtures.designDossier)
        try await h.startThroughIntro()
        try await h.typed("Do you want me to size the budget, or go through how the list is built?", replies: "[WAIT]", "[WAIT]")
        #expect(await interviewerLines(h).last == InterviewEngine.directQuestionFallback, "not left in silence")
    }

    @Test func aTypedQuestionGetsItsAnswer() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.typed("Should I handle an empty list?", replies: "[WAIT]", "Yes, return zero.")
        #expect(await interviewerLines(h).last == "Yes, return zero.")
    }
}
