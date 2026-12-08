import Testing
@testable import OpenGrindCore

/// 44% of the interviewer's lines opened with "Okay" in eight recorded sessions.
@Suite struct OpenersTests {
    @Test func aRepeatedOpenerIsSwappedForAnUnusedOne() {
        let recent = ["Okay. What's your first idea?", "Okay, and the space?"]
        let varied = Openers.vary("Okay. What about an empty list?", recentLines: recent)
        #expect(!varied.lowercased().hasPrefix("okay"))
        #expect(varied.hasSuffix(". What about an empty list?"))
        #expect(!varied.hasPrefix("Right"), "Right says they're right")
    }

    @Test func aFreshOpenerIsKept() {
        #expect(Openers.vary("Hmm. What does the sort cost?", recentLines: ["Okay. Go on.", "Got it. And then?"]) == "Hmm. What does the sort cost?")
        #expect(Openers.vary("What does the sort cost?", recentLines: ["What does it cost?"]) == "What does the sort cost?")
    }

    @Test func onlyTheLastTwoLinesCount() {
        let recent = ["Okay. One.", "Hmm. Two.", "I see. Three."]
        #expect(Openers.vary("Okay. Four.", recentLines: recent) == "Okay. Four.")
    }

    @Test func spellingsOfTheSameReactionCountAsTheSame() {
        #expect(!Openers.vary("OK, and the edge cases?", recentLines: ["Okay. Go on."]).hasPrefix("OK"))
        #expect(!Openers.vary("Mm-hmm. Keep going.", recentLines: ["Mm-hm. And then?"]).lowercased().hasPrefix("mm"))
    }

    @Test func mmHmCountsAsOkayBecauseThatIsHowItIsSaid() {
        let varied = Openers.vary("Mm-hm. Keep going.", recentLines: ["Okay. And then?"])
        #expect(!varied.lowercased().hasPrefix("mm") && !varied.lowercased().hasPrefix("okay"))
        #expect(!Openers.vary("Okay. Go on.", recentLines: ["Mhm. And then?"]).lowercased().hasPrefix("okay"))
    }

    @Test func aWordThatOnlyStartsLikeAnOpenerIsLeftAlone() {
        #expect(Openers.vary("Surely there's a faster way?", recentLines: ["Sure. Go ahead."]) == "Surely there's a faster way?")
        #expect(Openers.vary("Rightmost index first?", recentLines: ["Right. And then?"]) == "Rightmost index first?")
    }

    @Test func theCommaFormKeepsItsComma() {
        let varied = Openers.vary("Okay, so what's the loop doing?", recentLines: ["Okay. Go on."])
        #expect(varied.hasSuffix(", so what's the loop doing?"))
    }
}
