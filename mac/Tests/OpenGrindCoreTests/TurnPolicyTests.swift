import Testing
@testable import OpenGrindCore

@Suite struct TurnPolicyTests {
    let policy = TurnPolicy()

    /// The turn-taking table for a question (the fast path).
    @Test(arguments: [
        (0.95, Phase.approach, 0.2), (0.85, .approach, 0.2), (0.84, .approach, 0.7), (0.5, .approach, 0.7),
        (0.49, .approach, 1.6), (0.1, .clarify, 1.6), (0.1, .coding, 2.5), (0.1, .testing, 2.5), (0.9, .coding, 0.2),
    ])
    func requiredSilenceByScoreAndPhase(score: Double, phase: Phase, expected: Double) {
        #expect(policy.requiredSilence(score: score, text: "Is that my plan?", phase: phase) == expected)
    }

    /// A full stop at a high score waits the mid-score silence: Smart Turn scores sentence ends
    /// high mid-explanation. Below the high band, statements and questions are treated alike.
    @Test(arguments: [
        ("That's my plan.", 0.95, 0.7), ("That's my plan!", 0.9, 0.7), ("Is that my plan?", 0.95, 0.2),
        ("that's my plan", 0.95, 0.2), ("That's my plan.", 0.6, 0.7), ("That's my plan.", 0.3, 1.6),
    ])
    func statementsAtAHighScoreWaitTheMidScoreSilence(text: String, score: Double, expected: Double) {
        #expect(policy.requiredSilence(score: score, text: text, phase: .approach) == expected)
    }

    @Test func theStatementRuleFollowsTheSensitivityAndCanBeTurnedOff() {
        var snappy = TurnPolicy()
        snappy.midScoreSilence = 0.45
        #expect(snappy.requiredSilence(score: 0.95, text: "Okay.", phase: .approach) == 0.45)
        var off = TurnPolicy()
        off.statementsWaitForMidScoreSilence = false
        #expect(off.requiredSilence(score: 0.95, text: "Okay.", phase: .approach) == 0.2)
        #expect(!policy.endsStatement("Wait..."))
        #expect(policy.endsStatement("Done."))
    }

    @Test func unknownScoreCountsAsLow() {
        #expect(policy.requiredSilence(score: nil, text: "Okay.", phase: .approach) == 1.6)
    }

    @Test func continuationAddsPenalty() {
        #expect(abs(policy.requiredSilence(score: 0.9, text: "so we sort it in", phase: .approach) - 1.0) < 1e-9)
        #expect(abs(policy.requiredSilence(score: 0.2, text: "I think what it is", phase: .coding) - 3.3) < 1e-9)
    }

    /// A recorded interview: "Then we" got a new question 4 s later, "We" a repeated one.
    @Test(arguments: [
        "Then we", "We", "So", "because", "and", "I'd keep…", "I’d", "so it goes to the", "Then we.",
        "I would, um", "We don't do anything, but if it's bigger, then", "so the idea is,", "Okay, so.",
    ])
    func midThoughtWaitsLong(text: String) {
        #expect(policy.endsMidThought(text))
        #expect(policy.requiredSilence(score: 0.97, text: text, phase: .approach) == 12)
        #expect(policy.requiredSilence(score: 0.1, text: text, phase: .coding) == 12)
    }

    /// Words that can end a finished sentence keep the short penalty.
    @Test(arguments: [
        "I know what it is.", "That's the one I was thinking of.", "It depends on when.", "Then we're done.",
        "So that's it?", "Is it sorted or?", "I'd use a heap.", "let me think",
    ])
    func finishedSentencesAreNotMidThought(text: String) {
        #expect(!policy.endsMidThought(text))
        #expect(policy.requiredSilence(score: 0.2, text: text, phase: .approach) < 3)
    }

    @Test(arguments: [
        "so I loop and", "then we, um", "because", "and then I take the", "it's kind of", "let me think",
        "I would compare it with", "so the idea is,", "wait —", "maybe...",
    ])
    func continuations(text: String) {
        #expect(policy.endsWithContinuation(text))
    }

    @Test(arguments: [
        "That's my approach.", "Can the list be empty?", "I think that's it", "Done", "Is it sorted or?", "",
    ])
    func notContinuations(text: String) {
        #expect(!policy.endsWithContinuation(text))
    }

    @Test func endOfTurnDecision() {
        #expect(!policy.isEndOfTurn(silence: 0.6, score: 0.6, text: "Yes.", phase: .approach))
        #expect(policy.isEndOfTurn(silence: 0.7, score: 0.6, text: "Yes.", phase: .approach))
        #expect(!policy.isEndOfTurn(silence: 2.4, score: 0.3, text: "Yes.", phase: .coding))
        #expect(policy.isEndOfTurn(silence: 2.5, score: 0.3, text: "Yes.", phase: .coding))
    }

    @Test func speculativeStart() {
        #expect(policy.shouldStartSpeculatively(score: 0.6, text: "Can it be empty?", phase: .clarify))
        #expect(!policy.shouldStartSpeculatively(score: 0.59, text: "Can it be empty?", phase: .clarify))
        #expect(!policy.shouldStartSpeculatively(score: 0.9, text: "so I take the", phase: .clarify))
        #expect(!policy.shouldStartSpeculatively(score: nil, text: "Done.", phase: .clarify))
        #expect(!policy.shouldStartSpeculatively(score: 0.9, text: "  ", phase: .clarify))
    }

    @Test func thinkingTimeRequests() {
        #expect(policy.asksForThinkingTime("Okay, let me think about this."))
        #expect(policy.asksForThinkingTime("Give me a minute."))
        #expect(policy.asksForThinkingTime("Hold on, one sec."))
        #expect(!policy.asksForThinkingTime("I think it's linear."))
        #expect(!policy.asksForThinkingTime("Let me see the example again: what is k?"))
        #expect(!policy.asksForThinkingTime("Um, so over what span. Let me think. The window is six buckets, so it's really fifty to sixty seconds, and I don't think that's a real per-minute guarantee."), "a whole answer after it asks for no time")
    }
}

@Suite struct BargeInPolicyTests {
    let policy = BargeInPolicy()
    let line = "So the first thing to notice is that the numbers can repeat."

    @Test func backchannelsNeverTakeOver() {
        for text in ["mm-hm", "yeah", "okay", "right", "sure", "got it", "uh-huh", "okay yeah right", "I see", "makes sense"] {
            #expect(policy.decide(route: .speakers, speechDuration: 2, partial: text, interviewerLine: line) == .backchannel)
            #expect(policy.decide(route: .headphones, speechDuration: 2, partial: text, interviewerLine: line) == .backchannel)
            #expect(policy.isBackchannel(text))
        }
    }

    @Test func speakersNeedTwoNovelWordsAndTime() {
        #expect(policy.decide(route: .speakers, speechDuration: 1, partial: "wait", interviewerLine: line) == .keepListening)
        #expect(policy.decide(route: .speakers, speechDuration: 0.3, partial: "wait negative", interviewerLine: line) == .keepListening)
        #expect(policy.decide(route: .speakers, speechDuration: 0.4, partial: "wait negative", interviewerLine: line) == .takeOver)
    }

    @Test func echoOfTheInterviewersLineIsIgnoredOnSpeakers() {
        #expect(policy.decide(route: .speakers, speechDuration: 1, partial: "the numbers can repeat", interviewerLine: line) == .echo)
        #expect(policy.decide(route: .unknown, speechDuration: 1, partial: "numbers repeat", interviewerLine: line) == .echo)
        // One novel word among echoes is not enough on speakers.
        #expect(policy.decide(route: .speakers, speechDuration: 1, partial: "the numbers sorted", interviewerLine: line) == .keepListening)
    }

    /// A recorded Learn session: "all the days up to and including" came back as
    /// "all the ways out" and stopped the line.
    @Test func aMisheardEchoIsStillTheLines() {
        let line = "\"So far\" just means all the days up to and including today."
        #expect(policy.decide(route: .speakers, speechDuration: 1.6, partial: "all the ways out", interviewerLine: line) == .keepListening)
        #expect(policy.decide(route: .speakers, speechDuration: 1, partial: "all the ways", interviewerLine: line) == .echo)
    }

    @Test func headphonesAreQuicker() {
        #expect(policy.decide(route: .headphones, speechDuration: 0.2, partial: "wait", interviewerLine: line) == .keepListening)
        #expect(policy.decide(route: .headphones, speechDuration: 0.25, partial: "wait", interviewerLine: line) == .takeOver)
        // No echo guard on headphones: repeating a word of the line is real speech.
        #expect(policy.decide(route: .headphones, speechDuration: 0.3, partial: "repeat", interviewerLine: line) == .takeOver)
    }

    @Test func noWordsYetMeansKeepListening() {
        #expect(policy.decide(route: .headphones, speechDuration: 2, partial: "", interviewerLine: line) == .keepListening)
        #expect(!policy.isBackchannel(""))
    }
}
