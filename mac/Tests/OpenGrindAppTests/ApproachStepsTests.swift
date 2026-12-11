import Testing
@testable import OpenGrindApp

@Suite("A DSA or SQL solution read a step at a time")
struct ApproachStepsTests {
    /// Two Sum as the catalog publishes it: two approaches, the second the best and in four languages, three ideas that fail.
    private static let twoSum = ApproachSolution(
        approaches: [
            ShownApproach(id: "every-pair", name: "Check every pair", idea: "Try each pair.", time: "O(n^2)", space: "O(1)", optimal: false,
                          keyInsight: nil, code: ["python": "pass"], commonBugs: ["Pairing a position with itself."]),
            ShownApproach(id: "one-pass-lookup", name: "One pass with a lookup table", idea: "Walk once.", time: "O(n)", space: "O(n)", optimal: true,
                          keyInsight: "One lookup per value.", code: ["python": "pass", "cpp": "", "java": "", "javascript": ""],
                          commonBugs: ["Recording the value before looking up its partner."]),
        ],
        editorial: "## Check every pair\n\nEvery pair.\n\n## One pass with a lookup table\n\nOne pass.",
        wrongIdeas: [.init(idea: "Sort the values.", whyWrong: "The positions move.")])

    @Test("Two Sum reads as the question, the hints, each approach, the code and the mistakes")
    func twoSumSteps() {
        let steps = ApproachSteps.steps(Self.twoSum, hints: 3)
        #expect(steps.map(\.title) == ["The question", "Hints", "Check every pair", "One pass with a lookup table", "The code", "Mistakes to avoid"])
        #expect(steps.map(\.number) == [0, 1, 2, 3, 4, 5], "the question is step 0")
        #expect(steps.map(\.detail) == [nil, "3 hints", "O(n²) time", "O(n) time · best", "4 languages", nil])
    }

    @Test("The page of them all has a section per step but the question's, for the reader to follow its scroll")
    func sectionPerStep() {
        let steps = ApproachSteps.steps(Self.twoSum, hints: 3)
        let all = ApproachPage.page(Self.twoSum, steps: steps, step: nil, question: nil, hints: ["a", "b", "c"], language: "python")
        #expect(all.components(separatedBy: "<section class=\"step\"").count - 1 == steps.count - 1)
    }

    @Test("The card keeps the approaches' names back")
    func cardHidesNames() {
        let steps = ApproachSteps.steps(Self.twoSum, hints: 3)
        #expect(steps.map(\.cardTitle) == ["The question", "Hints", "First approach", "Better approach", "The code", "Mistakes to avoid"])
        #expect(ApproachSteps.cardName(1, best: 2, count: 3) == "Approach 2")
        #expect(ApproachSteps.cardName(0, best: 0, count: 1) == "The approach")
    }

    @Test("No hints, no question, no mistakes: no steps for them; with no optimal flag the last approach is the best")
    func stepsLeftOut() {
        var solution = Self.twoSum
        solution.wrongIdeas = []
        solution.approaches = solution.approaches.map { var approach = $0; approach.optimal = false; approach.commonBugs = []; return approach }
        let steps = ApproachSteps.steps(solution, hints: 0, hasQuestion: false)
        #expect(steps.map(\.title) == ["Check every pair", "One pass with a lookup table", "The code"])
        #expect(steps.first?.number == 1)
        #expect(ApproachSteps.best(solution) == 1)
        #expect(steps[1].detail == "O(n) time · best")
    }

    @Test("The hints are closed, one at a time; the question's step is its statement; the best approach's code waits for its own step")
    func stepPages() {
        let steps = ApproachSteps.steps(Self.twoSum, hints: 2)
        func page(_ step: Int) -> String {
            ApproachPage.page(Self.twoSum, steps: steps, step: step, question: StatementContent(title: "Two Sum", markdown: "Find two numbers."),
                              hints: ["Start with every pair.", "Use a table."], language: "python")
        }
        #expect(page(0).contains("Find two numbers.") && page(0).contains("class=\"pane reading centred\""))
        #expect(page(1).contains("<details class=\"hint\"><summary>Show hint 1</summary>"))
        #expect(!page(1).contains("<details class=\"hint\" open"), "nothing is shown first")
        #expect(ApproachPage.css.contains(".hints details:not([open]) ~ details { display: none; }"), "one at a time")
        #expect(page(2).contains("Every pair.") && page(2).contains("<div class=\"codeblock\""), "an approach that isn't the best shows its code")
        #expect(!page(3).contains("<div class=\"codeblock\""), "the best one's code is the next step")
        #expect(page(4).contains("data-lang=\"javascript\""))
        #expect(page(5).contains("Sort the values.") && page(5).contains("Recording the value before"))
    }

    @Test("The editorial's opening leads the first approach; one that can't be cut per approach is read whole there")
    func editorialLead() {
        var solution = Self.twoSum
        solution.editorial = "Opening.\n\n## Check every pair\n\nEvery pair.\n\n## One pass with a lookup table\n\nOne pass."
        let steps = ApproachSteps.steps(solution, hints: 0, hasQuestion: false)
        let first = ApproachPage.page(solution, steps: steps, step: 1, question: nil, hints: [], language: "python")
        #expect(first.contains("Opening.") && first.contains("Every pair."))
        solution.editorial = "All of it, in one piece."
        let whole = ApproachPage.page(solution, steps: steps, step: 1, question: nil, hints: [], language: "python")
        let second = ApproachPage.page(solution, steps: steps, step: 2, question: nil, hints: [], language: "python")
        #expect(whole.contains("All of it, in one piece.") && !whole.contains("Try each pair."))
        #expect(second.contains("Walk once.") && !second.contains("All of it"))
    }
}
