import Testing
@testable import OpenGrindCore

@Suite struct DossierRendererAbbreviationTests {
    @Test func shortValuesAreUnchanged() {
        #expect(DossierRenderer.abbreviated([1, 2, 3]) == "[1,2,3]")
    }

    @Test func longArraysAreSummarised() {
        let big = JSONValue.array((0..<20_000).map { .int(Int64($0)) })
        let text = DossierRenderer.abbreviated(big)
        #expect(text.hasPrefix("[20000 items: 0, 1, 2, 3, 4"))
        #expect(text.count < 60)
    }

    /// A design test's arguments: the first operation's arguments hold the whole starting array.
    @Test func nestedLargeValuesAreSummarisedToo() {
        let start = JSONValue.array([.int(10_000), .array((0..<10_000).map { .int(Int64($0)) })])
        let opArgs = JSONValue.array([start] + (0..<4_800).map { .array([.int(Int64($0))]) })
        let text = DossierRenderer.abbreviated(opArgs)
        #expect(text.hasPrefix("[4801 items: [2 items: 10000, [10000 items: 0, 1, 2, 3, 4, …], …], [0], [1]"))
        #expect(text.count < 200)
    }

    @Test func longStringsAreSummarised() {
        let text = DossierRenderer.abbreviated(.string(String(repeating: "a", count: 500)))
        #expect(text.hasSuffix("(500 chars)"))
    }
}

/// A dossier's fields: a deep dive's second push and figures, a lesson's steps, and safe words.
@Suite struct DossierRendererFigureFieldsTests {
    static var dossier: ProblemDossier {
        var d = Fixtures.designDossier
        d.design?.deepDives = [FollowUp(question: "What happens when the cache dies?", goodAnswer: "It falls back.",
                                        figures: ["decide", "merge"], push: "It restarted at the peak. What does the first second look like?")]
        d.clarifications = [Clarification(question: "How long is a code?", answer: "Seven characters.", figures: ["hash:addresses"])]
        d.safeWords = [SafeWord(phrase: "blocks of numbers", say: "the numbers a server holds")]
        d.teaching = TeachingNotes(intuition: "", lesson: [.init(ask: "What hurts first?", goal: "Splits reads from writes.", figures: ["diagram:start"])])
        return d
    }

    @Test func aTeacherSeesThePushTheFiguresTheLessonAndTheSafeWords() {
        let text = DossierRenderer.render(Self.dossier, for: .teacher)
        #expect(text.contains("- What happens when the cache dies?\n  Good answer: It falls back.\n  If the answer stays at the surface, push: It restarted at the peak. What does the first second look like?\n  Figures: decide, merge"))
        #expect(text.contains("  A: Seven characters.\n  Figures: hash:addresses"))
        #expect(text.contains("1. Ask: What hurts first?\n   Goal: Splits reads from writes.\n   Figures: diagram:start"))
        #expect(text.contains("- for \"blocks of numbers\": the numbers a server holds"))
    }

    @Test func anInterviewerGetsThePushAndTheSafeWordsButNoFigureOrLesson() {
        let text = DossierRenderer.render(Self.dossier, for: .talker)
        #expect(text.contains("If the answer stays at the surface, push:"))
        #expect(text.contains("the numbers a server holds"))
        #expect(!text.contains("Figures:") && !text.contains("Ask: What hurts first?"))
    }
}
