import Testing
@testable import OpenGrindApp

@Suite("A DSA or SQL solution's page")
struct ApproachPageTests {
    /// Every step's page but the question's, on one page.
    private func all(_ solution: ApproachSolution, language: String) -> String {
        ApproachPage.page(solution, steps: ApproachSteps.steps(solution, hints: 0, hasQuestion: false), step: nil, question: nil, hints: [],
                          language: language)
    }

    private func approach(_ id: String, optimal: Bool = false, code: [String: String] = ["python": "def f():\n    return 1"],
                          bugs: [String] = []) -> ShownApproach {
        ShownApproach(id: id, name: "Name \(id)", idea: "Idea \(id).", time: "O(n)", space: "O(1)", optimal: optimal,
                      keyInsight: "Insight \(id).", code: code, commonBugs: bugs)
    }

    @Test("An editorial with one part per approach is read with them, its opening first")
    func editorialSplitsByApproach() {
        let editorial = "Opening words.\n\n## First\n\nAbout the first.\n\n```python\n## not a heading\n```\n\n## Second\n\nAbout the second."
        let (lead, parts) = ApproachSolution.split(editorial, count: 2)
        #expect(lead == "Opening words.")
        #expect(parts?.count == 2)
        #expect(parts?[0].contains("## not a heading") == true, "a fenced line is not a heading")
        #expect(parts?[1] == "About the second.")
    }

    @Test("An editorial that doesn't line up with the approaches is read whole, before them")
    func editorialThatDoesNotLineUp() {
        let editorial = "## Only one\n\nText."
        let (lead, parts) = ApproachSolution.split(editorial, count: 2)
        #expect(lead == editorial)
        #expect(parts == nil)
        #expect(ApproachSolution.split(nil, count: 2).lead == nil)
    }

    @Test("Each approach shows once, with its own part of the editorial in place of its idea")
    func eachApproachOnce() {
        let solution = ApproachSolution(approaches: [approach("a"), approach("b", optimal: true)],
                                        editorial: "## A\n\nWalk A.\n\n## B\n\nWalk B.")
        let html = all(solution, language: "python")
        #expect(html.components(separatedBy: "<section class=\"step\">").count == 4, "two approaches and the code")
        #expect(html.contains("Walk A.") && html.contains("Walk B."))
        #expect(!html.contains("Idea a."), "the editorial's part replaces the short idea")
        #expect(html.contains("Step 2 of 3"))
        #expect(html.contains("<span class=\"best\">Best</span>"))
        #expect(html.contains("<span class=\"chip\">O(n) time</span><span class=\"chip\">O(1) space</span>"))
        #expect(html.contains("Insight b."))
    }

    @Test("The picked language shows where an approach has it; otherwise its first language does")
    func languageFallsBack() {
        let both = approach("b", code: ["python": "x = 1", "java": "int x = 1;"])
        let solution = ApproachSolution(approaches: [approach("a"), both])
        let html = all(solution, language: "java")
        #expect(html.contains("<pre class=\"sol on\" data-lang=\"java\">"))
        #expect(html.contains("<span class=\"one\">Python</span>"), "an approach with Python alone says so")
        #expect(html.contains("<button data-lang=\"java\" class=\"on\">Java</button>"))
        #expect(html.components(separatedBy: "<span class=\"lacks\">No Java version; shown in Python</span>").count == 2,
                "only the approach without Java says it is shown in Python")
        #expect(html.contains("<span class=\"lacks\" hidden></span>"), "the one with Java keeps the note hidden for the page's script")
        #expect(!all(solution, language: "python").contains("<span class=\"lacks\">"), "nothing to say when the reader's language is there")
        let sql = ApproachSolution(approaches: [approach("q", code: ["sql": "SELECT 1;"])])
        #expect(!all(sql, language: "python").contains("<span class=\"lacks\">"), "a query isn't another language's stand-in")
    }

    @Test("A Build chapter in Python for a C++ or JavaScript reader says so")
    func buildChapterLacksNote() {
        #expect(BuildSolution.lacksNote(reader: "cpp", shown: "python") == "No C++ version; shown in Python")
        #expect(BuildSolution.lacksNote(reader: "javascript", shown: "python") == "No JavaScript version; shown in Python")
        #expect(BuildSolution.lacksNote(reader: "java", shown: "java") == nil)
        #expect(BuildSolution.lacksNote(reader: "sql", shown: "python") == nil)
    }

    @Test("Code is set a line to a span, so a long line wraps instead of running off the block")
    func codeWraps() {
        let html = all(ApproachSolution(approaches: [approach("a")]), language: "python")
        #expect(html.contains("<span class=\"ln\" style=\"--i:4\">"), "the second line keeps its indent for the hanging wrap")
        #expect(ApproachPage.css.contains(".codeblock pre.sol { white-space: pre-wrap;"))
    }

    @Test("The ideas that fail and the best approach's bugs end the page")
    func mistakesAtTheEnd() {
        let solution = ApproachSolution(approaches: [approach("a", bugs: ["Slow bug."]), approach("b", optimal: true, bugs: ["Off by one."])],
                                        wrongIdeas: [.init(idea: "Take the biggest first.", whyWrong: "It can leave room unused.")])
        let html = all(solution, language: "python")
        #expect(html.contains("Mistakes to avoid"))
        #expect(html.contains("Take the biggest first.") && html.contains("It can leave room unused."))
        #expect(html.contains("Off by one."))
        #expect(!html.contains("Slow bug."), "only the best approach's bugs are listed")
        #expect(!all(ApproachSolution(approaches: [approach("a")]), language: "python").contains("Mistakes to avoid"))
    }
}
