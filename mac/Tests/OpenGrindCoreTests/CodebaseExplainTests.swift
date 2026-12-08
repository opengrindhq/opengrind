import Foundation
import Testing
@testable import OpenGrindCore

/// The explain step's words and rules: answers as drafts until Submit, the tabs, the banner and Submit's words from the progress,
/// and citations as text in an answer.
@Suite("Codebase explain step")
struct CodebaseExplainTests {
    static let explain = CodebasePhase(id: "explain", title: "Explain the code", kind: .explain,
                                       brief: "Answer the three questions about zone.py and registry.py.", minutes: ["code-reading": 10])
    static let fix = CodebasePhase(id: "fix", title: "Fix the answers", kind: .fix, brief: "Customers have reported two wrong answers.")
    static let speed = CodebasePhase(id: "speed-up", title: "Speed it up", kind: .speedUp, brief: "Make it fast.")
    static let files = ["zones/service.py", "zones/registry.py", "zones/zone.py"]

    static func question(_ phases: [CodebasePhase], questions: Int = 3) -> CodebaseQuestion {
        CodebaseQuestion(
            id: "q", title: "Q", summary: "", difficulty: .easy, track: "projects", topic: "reading", statement: "Brief.",
            formats: [.codeReading, .onYourOwn], phases: phases,
            start: [.python: BuildProject(language: .python, files: Dictionary(uniqueKeysWithValues: files.map { ($0, "") }), entry: "zones/service.py")],
            explain: (1...questions).map { CodebaseExplainQuestion(id: "e\($0)", phase: phases[0].id, question: "Question \($0)?") },
            methodPhases: [:], dossier: Fixtures.dossier, testsMissing: false)
    }

    @Test func citationsAreTheProjectsFilesWithALineOrARange() {
        let text = "find keeps every zone (registry.py 29–32), see zone.py 21. Also zones/zone.py 40-43, nothing.py 3, myzone.py 4, "
            + "registry.py 29–32 again, zone.py 0."
        #expect(CodebaseExplain.citations(in: text, files: Self.files) == [
            CodebaseLines(path: "zones/registry.py", first: 29, last: 32),
            CodebaseLines(path: "zones/zone.py", first: 21, last: 21),
            CodebaseLines(path: "zones/zone.py", first: 40, last: 43),
        ])
        // A name two files share is the first of them by path.
        #expect(CodebaseExplain.citations(in: "zone.py 7", files: ["b/zone.py", "a/zone.py"]) == [CodebaseLines(path: "a/zone.py", first: 7, last: 7)])
    }

    @Test func aCitationIsAddedAtTheAnswersEnd() {
        let lines = CodebaseLines(path: "zones/zone.py", first: 43, last: 40)
        #expect(lines.reference == "zone.py 40–43")
        #expect(CodebaseLines(path: "zones/zone.py", first: 21, last: 21).reference == "zone.py 21")
        #expect(CodebaseExplain.cite(lines, in: "") == "zone.py 40–43")
        #expect(CodebaseExplain.cite(lines, in: "It counts") == "It counts zone.py 40–43")
        #expect(CodebaseExplain.cite(lines, in: "It counts\n") == "It counts\nzone.py 40–43")
        // What is added is what the chips read back.
        #expect(CodebaseExplain.citations(in: CodebaseExplain.cite(lines, in: "It counts"), files: Self.files) == [lines])
    }

    @Test func aDraftCountsOverTheSavedAnswer() {
        let texts = CodebaseExplain.texts(saved: ["e1": "saved", "e3": "kept"], drafts: ["e1": "  ", "e2": "typed"])
        #expect(CodebaseExplain.answered(["e1", "e2", "e3"], texts: texts) == ["e2", "e3"])
    }

    @Test func oneCardIsOpenAndNextGoesToTheNextUnanswered() {
        let ids = ["e1", "e2", "e3"]
        #expect(CodebaseExplain.openQuestion(chosen: nil, ids: ids, answered: ["e1"], due: true) == "e2")
        #expect(CodebaseExplain.openQuestion(chosen: nil, ids: ids, answered: Set(ids), due: true) == "e1")
        #expect(CodebaseExplain.openQuestion(chosen: "e3", ids: ids, answered: [], due: false) == "e3")
        #expect(CodebaseExplain.openQuestion(chosen: "gone", ids: ids, answered: [], due: false) == nil)
        #expect(CodebaseExplain.nextUnanswered(after: "e2", ids: ids, answered: ["e1"]) == "e3")
        #expect(CodebaseExplain.nextUnanswered(after: "e3", ids: ids, answered: ["e1"]) == "e2")
        #expect(CodebaseExplain.nextUnanswered(after: "e3", ids: ids, answered: ["e1", "e2"]) == nil)
        #expect(CodebaseExplain.next(after: "e1", ids: ids, answered: Set(ids)) == "e2")
        #expect(CodebaseExplain.next(after: "e3", ids: ids, answered: Set(ids)) == nil)
    }

    @Test func theTabGoesBackToTheBriefWhenAPhaseOpens() {
        #expect(CodebaseExplain.tab(chosen: .questions, chosenAt: 1, openNow: 1) == .questions)
        #expect(CodebaseExplain.tab(chosen: .questions, chosenAt: 1, openNow: 2) == .brief)
        #expect(CodebaseExplain.tabTitle(.brief, answered: 1, total: 3, due: true) == "The brief")
        #expect(CodebaseExplain.tabTitle(.questions, answered: 1, total: 3, due: true) == "Questions 1/3")
        #expect(CodebaseExplain.tabTitle(.questions, answered: 3, total: 3, due: false) == "Your answers 3/3")
    }

    @Test func theBannerAndSubmitAreWordedFromTheProgress() throws {
        var progress = CodebaseProgress(question: Self.question([Self.explain, Self.fix, Self.speed]), format: .codeReading)
        #expect(CodebaseExplain.isDue(progress))
        let step = try #require(CodebaseExplain.step(progress))
        #expect(step.number == 1 && step.count == 3 && step.next?.id == "fix" && step.opensRun)
        #expect(step.minutes == "about 10 min")
        let banner = CodebaseExplain.banner(step, questions: 3)
        #expect(banner.lead == "Step 1 of 3: answer these to go on.")
        #expect(banner.body == "Say what the code does now, in your own words. Submitting all three opens step 2 and Run.")
        #expect(CodebaseExplain.submitTitle(step, questions: 3) == "Submit answers and open step 2")
        #expect(CodebaseExplain.progressLine(answered: 1, total: 3) == "1 of 3 answered")
        #expect(CodebaseExplain.footnote(left: 2, due: true) == "Two more to go. You can still change an answer after this.")
        #expect(CodebaseExplain.footnote(left: 0, due: true) == "You can still change an answer after this.")
        // On your own has no pace for it here.
        #expect(CodebaseExplain.step(CodebaseProgress(question: Self.question([Self.explain, Self.fix]), format: .onYourOwn))?.minutes == nil)
        for id in ["e1", "e2", "e3"] { progress.answer(id, "An answer.") }
        #expect(!CodebaseExplain.isDue(progress))
        #expect(CodebaseExplain.step(progress) == nil)
        #expect(CodebaseExplain.footnote(left: 0, due: false) == "Your answers are in. You can still change one and save it.")
        #expect(CodebaseExplain.minutes(7.5) == "7.5")
    }

    @Test func runIsNamedOnlyWhenTheNextStepHasTestsAndTheLastStepEndsItself() throws {
        let second = CodebasePhase(id: "explain-2", title: "Explain more", kind: .explain, brief: "More.")
        let step = try #require(CodebaseExplain.step(CodebaseProgress(question: Self.question([Self.explain, second], questions: 2), format: .codeReading)))
        #expect(!step.opensRun)
        #expect(CodebaseExplain.banner(step, questions: 2).body == "Say what the code does now, in your own words. Submitting both opens step 2.")
        let last = try #require(CodebaseExplain.step(CodebaseProgress(question: Self.question([Self.explain], questions: 1), format: .codeReading)))
        let banner = CodebaseExplain.banner(last, questions: 1)
        #expect(banner.lead == "Step 1 of 1: answer this to go on.")
        #expect(banner.body == "Say what the code does now, in your own words. Submitting your answer ends this step.")
        #expect(CodebaseExplain.submitTitle(last, questions: 1) == "Submit answer")
        let card = CodebaseExplain.nextCard(last, questions: 1, files: [])
        #expect(card.title == "Next: 1 question")
        #expect(card.line == "Answer it to finish this step. The brief stays one click away.")
    }

    @Test func theBriefsCardNamesTheFilesTheBriefNames() throws {
        let named = CodebaseExplain.filesNamed(in: "Answer the questions about zone.py and registry.py. Not myzone.py.", files: Self.files)
        #expect(named == ["zone.py", "registry.py"])
        let step = try #require(CodebaseExplain.step(CodebaseProgress(question: Self.question([Self.explain, Self.fix]), format: .codeReading)))
        let card = CodebaseExplain.nextCard(step, questions: 3, files: named)
        #expect(card.title == "Next: 3 questions about zone.py and registry.py")
        #expect(card.line == "Answer them to open step 2 and Run. The brief stays one click away.")
        #expect(CodebaseExplain.listed(["a", "b", "c"]) == "a, b and c")
    }

    @Test func selectedLinesAreSaidAndPointedAt() {
        let lines = CodebaseLines(path: "zones/zone.py", first: 40, last: 43)
        #expect(CodebaseExplain.selectionLine(lines) == "Lines 40–43 of zone.py selected")
        #expect(CodebaseExplain.selectionLine(CodebaseLines(path: "zones/zone.py", first: 21, last: 21)) == "Line 21 of zone.py selected")
        #expect(CodebaseExplain.prompt("Which comparisons count?", about: lines) == "About zones/zone.py lines 40–43: Which comparisons count?")
        #expect(CodebaseExplain.prompt("Hi", about: nil) == "Hi")
    }
}
