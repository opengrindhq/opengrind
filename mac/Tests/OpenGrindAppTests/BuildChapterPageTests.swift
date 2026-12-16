import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A Build solution read as a chapter: which parts, which code language, and where the room shows it.
@MainActor
@Suite("Build chapter page")
struct BuildChapterPageTests {
    static let code = #"<pre class="code" data-lang="java"><code>int pick()</code></pre><pre class="code" data-lang="python"><code>def pick()</code></pre>"#

    static let chapter = BuildChapter([
        .classic: [
            BuildChapter.Part(part: "checks", title: "What a classic round checks", html: "<ul><li>You ask first.</li></ul>"),
            BuildChapter.Part(part: "clarify", title: "Ask before you design", html: "<p>The prompt is short.</p>" + code),
        ],
        .implementation: [BuildChapter.Part(part: "checks", title: "What an implementation round checks", html: "<ul><li>Stages pass.</li></ul>")],
    ])

    static func model(chapter: BuildChapter?, format: BuildFormat = .classic, language: CodeLanguage = .python, drafts: BuildDraftStore? = nil) -> PracticeModel {
        var dossier = AppFixtures.dossier(id: "shelf-of-books", title: "Shelf")
        dossier.signature = .design(DesignSignature(className: "Shelf", constructor: [], methods: [.init(name: "put", params: [], returns: .int)]))
        dossier.tests = [TestCase(id: "fill-a", args: [], expected: 1, visible: true, stage: "fill")]
        dossier.build = BuildBlueprint(
            formats: [.classic, .implementation], scenario: BuildScenario(opener: "Design a shelf.", brief: "A shelf."), requirements: [],
            stages: [BuildStage(id: "fill", title: "Fill", goal: "Put books on.")], twists: [],
            design: BuildDesign(overview: "A shelf."), methodStages: ["put": "fill"],
            reference: ["python": ["solution.py": "class Shelf:\n    pass\n", "models.py": "x = 1\n"]], chapter: chapter)
        let model = PracticeModel(
            problem: dossier, language: language, isRandom: false, settings: OpenGrindSettings(), runner: RecordingRunner(), store: nil,
            clock: ManualClock(), appIsDark: false, buildFormat: format, buildDrafts: drafts, testsMissing: false)
        model.codeSource = { nil }
        model.projectSource = { nil }
        return model
    }

    @Test func aPartGetsItsTitleUnlessTheBuildWroteOne() {
        let plain = BuildChapter.Part(part: "clarify", title: "Ask <first>", html: "<p>x</p>")
        #expect(BuildChapterPage.html(of: plain) == "<h3>Ask &lt;first&gt;</h3><p>x</p>")
        let headed = BuildChapter.Part(part: "clarify", title: "Ask", html: "<h3>Ask</h3><p>x</p>")
        #expect(BuildChapterPage.html(of: headed) == headed.html)
        let checks = BuildChapter.Part(part: "checks", title: "What a classic round checks", html: "<ul><li>a</li></ul>")
        #expect(BuildChapterPage.html(of: checks) == #"<div class="checks"><h4>What a classic round checks</h4><ul><li>a</li></ul></div>"#)
    }

    @Test func thePageNamesTheLanguageItShows() {
        let parts = Self.chapter.parts(for: .classic)
        let java = BuildChapterPage.page(parts, language: "java")
        #expect(java.contains(#"<body data-lang="java">"#))
        #expect(java.contains(#"<article class="build">"#))
        #expect(java.contains(#"pre[data-lang="java"]"#), "the stylesheet shows only that language's code")
        // Parts in the build's order, checks first.
        let checks = java.range(of: #"data-part="checks""#), clarify = java.range(of: #"data-part="clarify""#)
        #expect(checks != nil && clarify != nil && checks!.lowerBound < clarify!.lowerBound)
        #expect(BuildChapterPage.page(parts, language: "cpp").contains(#"<body data-lang="python">"#), "the reference has no C++")
    }

    /// A sketch is centred by moving it back half its width, so a Build page must keep the half-way margin it starts from.
    @Test func aSketchStaysCentredOnABuildPage() throws {
        let css = BuildChapterPage.css
        let figures = try #require(css.range(of: "article.build figure, article.build figure.table {"))
        let sketch = try #require(css.range(of: "article.build figure.sketch { margin-left: 50%; margin-right: 0; }"))
        #expect(figures.lowerBound < sketch.lowerBound)
    }

    @Test func eachTableGetsABoxThatScrollsOnItsOwn() {
        let part = BuildChapter.Part(part: "choices", title: "Choices", html: "<table class=\"compare\"><tr><td>a</td></tr></table><p>b</p>")
        let page = BuildChapterPage.page([part], language: "python")
        #expect(page.contains(#"<div class="tablewrap"><table class="compare"><tr><td>a</td></tr></table></div><p>b</p>"#))
    }

    @Test func aTableWithAHeaderNamesEachCellsColumn() {
        let table = "<table class=\"compare\"><thead><tr><th>Class</th><th>Owns</th><th>Doesn't</th></tr></thead><tbody><tr><td><b>Spot</b></td><td>A name</td><td>Know <code>x</code></td></tr></tbody></table>"
        let html = BuildChapterPage.boxTables(table)
        #expect(html.hasPrefix(#"<div class="tablewrap stack"><table"#))
        #expect(html.contains(#"<td><b>Spot</b></td><td data-label="Owns">A name</td><td data-label="Doesn't">Know"#), "the first cell is the row's name")
        #expect(BuildChapterPage.boxTables("<table><tr><td>a</td></tr></table>") == "<div class=\"tablewrap\"><table><tr><td>a</td></tr></table></div>")
    }

    @Test func codeWrapsUnderItsOwnIndent() {
        let html = BuildChapterPage.wrapCode(#"<pre class="code" data-lang="python"><code>def a():\#n\#n    return 1</code></pre><pre><code>tree/</code></pre>"#)
        #expect(html == #"<pre class="code" data-lang="python"><code><span class="ln" style="--i:0">def a():</span><span class="ln" style="--i:0"> </span><span class="ln" style="--i:4"><span class="ind">    </span>return 1</span></code></pre><pre><code>tree/</code></pre>"#)
    }

    @Test func wrappedCodeBreaksWhereAReaderWouldExpect() {
        // A short last piece stays with the word before it, and an operator with the word after it.
        #expect(BuildChapterPage.keepTailTogether("if cents &lt;= 0:") == #"if cents <span class="tail">&lt;= 0:</span>"#)
        #expect(BuildChapterPage.keepTailTogether("while t and t &lt;= at - self.window:")
            == #"while t <span class="tail">and t</span> <span class="tail">&lt;= at</span> <span class="tail">- self.window:</span>"#)
        // A long run with no space may break after a bracket rather than mid-name.
        #expect(BuildChapterPage.keepTailTogether("self._drop(self.policy.victim(self.by_use, self.by_age))")
            == "self._drop(<wbr>self.policy.victim(<wbr>self.by_use, self.by_age))")
        #expect(BuildChapterPage.keepTailTogether("return 1") == "return 1")
    }

    @Test func theReferenceOpensOnTheEntryFile() {
        let paths = BuildChapterPage.ordered(["kinds.py", "solution.py", "models/a.py", "ledger.py"], entry: "solution.py")
        #expect(paths == ["solution.py", "kinds.py", "ledger.py", "models/a.py"])
    }

    @Test func spotNamesStayOnOneLineOutsideCode() {
        let html = BuildChapterPage.keepNamesTogether(#"<p data-x="S-1">going to M-2, not S-10x</p><pre><code>M-2</code></pre>"#)
        #expect(html == #"<p data-x="S-1">going to <span class="nb">M-2</span>, not S-10x</p><pre><code>M-2</code></pre>"#)
    }

    @Test func theReferenceIsSetAtTheFootWithTheEntryFileFirst() {
        let page = BuildChapterPage.page([], language: "python", reference: ["models/spot.py": "a < b\n", "solution.py": "x\n"])
        let entry = page.range(of: "<code>solution.py</code>"), other = page.range(of: "<code>models/spot.py</code>")
        #expect(entry != nil && other != nil && entry!.lowerBound < other!.lowerBound)
        #expect(page.contains("a <span class=\"tail\">&lt; b</span>"))
        let java = BuildChapterPage.page([], language: "java", reference: ["Account.java": "a\n", "Bank.java": "b\n"], entry: "Bank.java")
        #expect(java.range(of: "<code>Bank.java</code>")!.lowerBound < java.range(of: "<code>Account.java</code>")!.lowerBound)
    }

    @Test func showSolutionOpensTheChapterAcrossTheRoomAtOnce() {
        let model = Self.model(chapter: Self.chapter, language: .cpp)
        let build = model.build!
        #expect(!build.solutionOpen)
        model.openSolution()
        #expect(model.solutionStage == .shown, "no confirmation, as in a system design room")
        #expect(build.solutionOpen && !model.solutionOpen, "the room's own reader, not a DSA one")
        #expect(build.solutionPlace.step == nil && !build.solutionPlace.showsAll, "on the first step")
        #expect(build.solutionPage(language: model.language, step: 1).contains(#"data-lang="python""#))
    }

    @Test func theStepsAreThePartsWithTheChecksFoldedInAndTheCodeLast() {
        let build = Self.model(chapter: Self.chapter).build!
        let steps = build.solutionSteps(language: .python)
        #expect(steps.map(\.title) == ["Ask before you design", "Reference code"])
        #expect(steps[0].parts.map(\.part) == ["checks", "clarify"])
        let first = build.solutionPage(language: .python, step: 1)
        #expect(first.contains(#"data-part="clarify""#) && !first.contains(#"data-part="reference""#))
        let code = build.solutionPage(language: .python, step: 2)
        #expect(code.contains(#"data-part="reference""#) && !code.contains(#"data-part="clarify""#))
        #expect(code.range(of: "<code>solution.py</code>")!.lowerBound < code.range(of: "<code>models.py</code>")!.lowerBound, "the entry file first")
    }

    @Test func showAllIsTheSamePageAsTheSolutionsTab() {
        let build = Self.model(chapter: Self.chapter).build!
        let reference = build.blueprint.reference["python"]!
        let tab = BuildChapterPage.page(Self.chapter.parts(for: .classic), language: "python", reference: reference, entry: "solution.py")
        #expect(build.solutionPage(language: .python, step: nil) == tab)
    }

    @Test func theQuestionPageReadsTheSameStepsAsTheRoom() {
        let build = Self.model(chapter: Self.chapter).build!
        let reference = build.blueprint.reference
        // The page's own choice is C++, which the reference lacks: Python, as in the room.
        let page = PageSolution.solution(parts: Self.chapter.parts(for: .classic), reference: reference,
                                               code: ["python": reference["python"]!["solution.py"]!], language: "cpp")
        #expect(page.language == "python")
        #expect(page.steps == build.solutionSteps(language: .python))
        for step in [1, 2, nil] as [Int?] {
            #expect(page.page(step: step) == build.solutionPage(language: .python, step: step))
        }
        #expect(PageSolution.languages(reference) == ["python"])
        #expect(PageSolution.languages([:]) == BuildChapter.codeLanguages, "a question that says nothing offers both")
    }

    @Test func hidingGoesBackToTheBriefAndShowingAgainKeepsTheStep() {
        let model = Self.model(chapter: Self.chapter)
        let build = model.build!
        model.openSolution()
        build.solutionPlace.step = 2
        model.hideSolution()
        #expect(!build.solutionOpen)
        #expect(model.solutionStage == .shown, "the attempt stays marked")
        model.openSolution()
        #expect(build.solutionOpen && build.solutionPlace.step == 2)
    }

    @Test func aRoomReopenedWithTheSolutionShownOpensOnTheCode() {
        let temp = TemporaryDirectory("opengrind-chapter")
        let drafts = BuildDraftStore(root: temp.url)
        let first = Self.model(chapter: Self.chapter, drafts: drafts)
        first.openSolution()
        #expect(first.saveDraftNow())
        first.close()
        let again = Self.model(chapter: Self.chapter, drafts: drafts)
        #expect(again.solutionStage == .shown)
        #expect(again.build?.solutionOpen == false, "the code, with the solution a press away")
        again.close()
    }

    @Test func aQuestionWithoutAChapterHasNoSolutionYet() {
        let model = Self.model(chapter: nil)
        model.openSolution()
        #expect(model.build?.hasSolution == false)
        #expect(model.build?.solutionOpen == true, "the reader says there is no solution yet")
        #expect(model.solutionStage == .hidden, "nothing was shown, so the attempt isn't marked")
        #expect(model.build?.solutionSteps(language: .python).isEmpty == true, "no reference code on its own either")
    }

    @Test func aFormatTheChapterLacksHasNoSolutionYet() {
        let model = Self.model(chapter: BuildChapter([.implementation: Self.chapter.parts(for: .implementation)]), format: .classic)
        model.openSolution()
        #expect(model.build?.hasSolution == false)
        #expect(model.solutionStage == .hidden)
    }
}
