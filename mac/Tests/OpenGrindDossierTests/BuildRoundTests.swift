import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// A Build question with a dossier opens Interview and Learn.
@Suite("Build round")
struct BuildRoundTests {
    static let dossierJSON = #"""
    "dossier": {"schema": 1,
      "clarifications": [{"question": "Do we take payment?", "answer": "No.", "volunteer": false}],
      "entities": [{"class": "Shelf", "responsibility": "Holds the books and hands them out."}],
      "approaches": [{"id": "one", "name": "One class", "idea": "i", "keyInsight": "k"}, {"id": "split", "name": "Split", "idea": "i", "keyInsight": "k", "strong": true}],
      "wrongApproaches": [{"id": "w", "idea": "i", "whyWrong": "y", "counterexample": "c", "probe": "p"}],
      "hints": [{"level": 1, "text": "h", "when": "w"}],
      "deepDives": [{"question": "dq", "goodAnswer": "da", "stage": "fill"}],
      "followUps": [{"question": "fq", "goodAnswer": "fa", "twist": "tw"}],
      "rubric": [{"dimension": "modelling", "strong": "s", "weak": "w"}, {"dimension": "codeQuality", "strong": "s", "weak": "w"}],
      "neverReveal": ["shelving"], "interviewerNotes": "notes about the round",
      "teaching": {"intuition": "i", "prerequisites": [], "analogies": [], "visualScripts": [], "practiceVariants": []},
      "referenceDesign": {"classic": "the classic chapter", "implementation": "the implementation chapter"}},
    "tests":
    """#

    static var page: String { BuildCatalogQuestionTests.page.replacingOccurrences(of: #""tests":"#, with: dossierJSON) }

    @Test func aPageWithADossierBecomesARound() throws {
        let practice = try CatalogQuestion.decode(Data(Self.page.utf8)).dossier()
        #expect(practice.format == .coding, "Practice stays as it was")
        #expect(practice.build?.dossier?.entities.map(\.className) == ["Shelf"])
        let round = try #require(practice.buildRound(format: .implementation))
        #expect(round.format == .build)
        #expect(round.buildRound?.format == .implementation)
        #expect(round.buildRound?.referenceDesign == "the implementation chapter")
        #expect(round.clarifications.map(\.question) == ["Do we take payment?"])
        #expect(round.solutionLadder.map(\.optimal) == [false, true])
        #expect(round.rubric.map(\.dimension) == [.modelling, .codeQuality])
        #expect(round.timePlan.total == BuildFormat.implementation.minutes)
        #expect(practice.buildRound(format: .machineCoding)?.buildRound?.format == .implementation, "machine coding is a round alone")
        #expect(round.buildRound(format: .classic)?.buildRound?.referenceDesign == "the classic chapter")
    }

    @Test func aPageWithoutADossierHasNoRound() throws {
        let practice = try CatalogQuestion.decode(Data(BuildCatalogQuestionTests.page.utf8)).dossier()
        #expect(practice.buildRound(format: .implementation) == nil)
    }

    @Test func theVoicesSeeTheStagesButNotTheChapter() throws {
        let round = try #require(try CatalogQuestion.decode(Data(Self.page.utf8)).dossier().buildRound(format: .classic))
        let talker = DossierRenderer.render(round, for: .talker)
        #expect(talker.contains("hidden until asked"))
        #expect(talker.contains("If asked \"a\": b"))
        #expect(talker.contains("Shelf: Holds the books"))
        #expect(talker.contains("(once stage fill is built)"))
        #expect(!talker.contains("the classic chapter"), "a design in a voice's context gets read out")
        #expect(DossierRenderer.render(round, for: .thinker).contains("the classic chapter"))
    }

    @Test func theSpecShowsOnlyTheStagesReached() throws {
        let round = try #require(try CatalogQuestion.decode(Data(Self.page.utf8)).dossier().buildRound(format: .implementation))
        let first = BuildSpec.markdown(problem: round, format: .implementation, stage: "fill", language: .java)
        #expect(first.contains("## Fill") && !first.contains("Empty"))
        #expect(first.contains("`put()` Adds a book."))
        let second = BuildSpec.markdown(problem: round, format: .implementation, stage: "empty", language: .python)
        #expect(second.contains("## Empty") && second.contains("## Earlier: Fill") && second.contains("> s"))
        #expect(BuildSpec.markdown(problem: round, format: .classic, stage: "fill", language: .python).hasPrefix("# Design a shelf."))
    }

    @Test func aProjectIsOneTextAndBack() {
        let project = BuildProject(language: .python, files: ["solution.py": "import books\n", "books.py": "x = 1", "a/b.py": ""], entry: "solution.py")
        let text = BuildProjectText.text(project)
        #expect(text.hasPrefix("=== solution.py ===\nimport books\n"))
        #expect(BuildProjectText.files(in: text, entry: "solution.py") == ["solution.py": "import books\n", "books.py": "x = 1\n", "a/b.py": ""])
        #expect(BuildProjectText.files(in: "class A: pass\n", entry: "solution.py") == ["solution.py": "class A: pass\n"], "a bare text is the entry file")
        let numbered = BuildProjectText.numbered(text, maxLines: 50, maxChars: 5000)
        #expect(numbered.contains("=== books.py ===\n  1| x = 1"), "each file numbered from 1")
    }

    @Test func aBuildRoundsVoiceMaySayItIsAnAIAndDropsItsNameLabel() {
        var settings = OutputFilter.Settings()
        let context = OutputFilter.Context(phase: .coding, hintLevelReached: 0, candidateText: "", recentLines: [])
        #expect(OutputFilter(neverReveal: [], hints: [], settings: settings).clean("Yes, I'm an AI interviewer.", context: context) == .drop(.aiIdentity),
                "the older prompts never say it")
        settings.honestAboutAI = true
        settings.ownName = "Sam"
        let filter = OutputFilter(neverReveal: [], hints: [], settings: settings)
        #expect(filter.clean("Yes, I'm an AI interviewer.", context: context) == .keep("Yes, I'm an AI interviewer."))
        #expect(filter.clean("Sam: Hmm. Which class owns that?", context: context) == .keep("Hmm. Which class owns that?"))
        settings.holdsDesignVerdict = true
        let interviewer = OutputFilter(neverReveal: [], hints: [], settings: settings)
        for graded in ["Yes, that's the direction.", "That's the shape I'd want.", "Your opt-in choice is sound.", "Right, that's the idea."] {
            #expect(interviewer.clean(graded, context: context) == .drop(.praise), "\(graded)")
        }
        for graded in ["You're heading in the right direction.", "That split looks solid.", "I think you're on the right track.", "Confirming the rates is the right instinct.", "That's the right split."] {
            #expect(interviewer.clean(graded, context: context) == .drop(.praise), "\(graded)")
        }
        // Neutral lines that only share a word with a verdict are kept: the filter mustn't shorten an ordinary turn.
        for neutral in ["Which direction does the arrow go?", "The test looks solid, run it again.", "Is that the right way to count?",
                        "That's the idea of a ticket, then?", "What's the right rate for a medium spot?", "It's the direction of the call I'm asking about."] {
            #expect(interviewer.clean(neutral, context: context) == .keep(neutral), "\(neutral)")
        }
        #expect(interviewer.clean("They asked how free_spots should count, so that's theirs to define.", context: context) == .drop(.narration))
        #expect(interviewer.clean("They can share one small spot.", context: context) == .keep("They can share one small spot."))
    }

    @Test func aLaterStagesWordIsHeldBackUntilItOpens() throws {
        let round = try #require(try CatalogQuestion.decode(Data(Self.page.utf8)).dossier().buildRound(format: .implementation))
        let filter = OutputFilter(neverReveal: ["shelving"], hints: [], settings: OutputFilter.Settings())
        let before = OutputFilter.Context(phase: .coding, hintLevelReached: 0, candidateText: "", recentLines: [])
        #expect(filter.clean("What about shelving?", context: before) == .drop(.leak))
        let read = BuildSpec.markdown(problem: round, format: .implementation, stage: "fill", language: .python) + " shelving"
        let after = OutputFilter.Context(phase: .coding, hintLevelReached: 0, candidateText: read, recentLines: [])
        #expect(filter.clean("What about shelving?", context: after) == .keep("What about shelving?"))
    }
}
