import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// A converted question's page, as jobs/build writes it, in our own words.
@Suite("Build page")
struct BuildCatalogQuestionTests {
    static let page = #"""
    {"id": "lld-shelf", "title": "Shelf", "summary": "Hold books.", "difficulty": "easy", "domain": "build", "status": "verified",
     "topics": {"primary": "lld/apps"}, "statement": "A shelf holds books.", "formats": ["classic", "implementation", "a-later-format"],
     "signature": {"kind": "class", "name": "Shelf", "constructor": [],
       "methods": [{"name": "put", "params": [], "returns": "int", "stage": "fill", "about": "Adds a book."},
                   {"name": "take", "params": [], "returns": "int", "stage": "empty", "about": "Takes one."}]},
     "compare": {"mode": "exact"}, "hints": [],
     "build": {"scenario": {"opener": "Design a shelf.", "brief": "A shelf."},
       "requirements": [{"id": "r", "stage": "fill", "text": "t", "ask": "a", "answer": "b", "volunteer": true}],
       "stages": [{"id": "fill", "title": "Fill", "goal": "g", "minutes": {"implementation": 20}}, {"id": "empty", "title": "Empty", "goal": "g"}],
       "twists": [{"id": "tw", "say": "s", "listenFor": ["x"], "stage": "empty"}],
       "design": {"overview": "o", "classes": [{"name": "Shelf", "role": "r"}], "flows": [{"name": "f", "steps": ["s"]}], "choices": [{"choice": "c", "why": "w", "instead": "i"}]}},
     "tests": {"examples": [{"id": "fill-a", "stage": "fill", "args": {"calls": ["Shelf", "put"], "inputs": [[], []]}, "expected": [null, 1], "explain": "One book goes on."}],
               "hidden": [{"id": "empty-a", "stage": "empty", "args": {"calls": ["Shelf", "take"], "inputs": [[], []]}, "expected": [null, 0], "covers": ["typical"]}]},
     "solutions": {"approaches": [{"id": "reference", "name": "Reference design", "idea": "o", "optimal": true,
        "code": {"python": "class Shelf: pass\n"},
        "files": {"python": {"solution.py": "class Shelf: pass\n", "books.py": "x = 1\n"}}}], "wrongApproaches": []}, "editorial": null}
    """#

    @Test func aPageBecomesARoomsDossierWithItsBlueprint() throws {
        let dossier = try CatalogQuestion.decode(Data(Self.page.utf8)).dossier()
        let build = try #require(dossier.build)
        #expect(build.formats == [.classic, .implementation], "a format this version doesn't know is dropped, never fatal")
        #expect(build.methodStages == ["put": "fill", "take": "empty"])
        #expect(build.methodNotes["put"] == "Adds a book.")
        #expect(build.reference["python"]?["books.py"] == "x = 1\n")
        #expect(dossier.tests.map(\.stage) == ["fill", "empty"])
        #expect(dossier.examples.map(\.stage) == ["fill"])
        #expect(dossier.statementFigures.isEmpty, "no drawing is made of a class's first example here")
        #expect(dossier.solutionLadder.first?.referencePython == "class Shelf: pass\n", "the entry file's text")
        #expect(dossier.format == .coding)
    }

    /// A coding page keeps its solution's pictures and the text that places them apart from figures and editorial, which an
    /// app released before them reads; this app reads them back together.
    @Test func placedFiguresAndTextAreReadBackTogether() throws {
        let page = #"""
        {"id": "q", "title": "Q", "summary": "S.", "difficulty": "easy", "topics": {"primary": "dsa/arrays"}, "statement": "S.",
         "figures": [],
         "placedFigures": [{"id": "s", "kind": "drawn", "caption": "", "alt": "", "svg": "<svg/>", "at": "statement"},
                           {"id": "walk", "kind": "drawn", "caption": "", "alt": "", "svg": "<svg/>", "at": "solution", "steps": 3}],
         "editorial": "Idea.", "editorialPlaced": "Idea.\n\n<figure data-figure=\"walk\"></figure>"}
        """#
        let q = try CatalogQuestion.decode(Data(page.utf8))
        #expect(q.solutionText == "Idea.\n\n<figure data-figure=\"walk\"></figure>")
        #expect(q.solutionFigures.map(\.id) == ["walk"])
        #expect(q.statementFigures.map(\.id) == ["s"])
        #expect(q.editorial == "Idea.", "the text without figure tags, which Sam reads")
    }

    @Test func narrowingKeepsOnlyTheStagesReached() throws {
        let dossier = try CatalogQuestion.decode(Data(Self.page.utf8)).dossier()
        let fill = dossier.forBuildStage(through: "fill")
        guard case .design(let design) = fill.signature else { Issue.record("not a class"); return }
        #expect(design.methods.map(\.name) == ["put"])
        #expect(fill.tests.map(\.id) == ["fill-a"])
    }

    /// The same page in the current format: the design keeps only its overview, and the chapter has parts for each format.
    static let chapterPage: String = {
        var page = BuildCatalogQuestionTests.page
        page = page.replacingOccurrences(
            of: #""design": {"overview": "o", "classes": [{"name": "Shelf", "role": "r"}], "flows": [{"name": "f", "steps": ["s"]}], "choices": [{"choice": "c", "why": "w", "instead": "i"}]}"#,
            with: #""design": {"overview": "o"}"#)
        let chapter = #""chapter": {"classic": {"parts": [{"part": "checks", "title": "What a classic round checks", "html": "<ul><li>a</li></ul>"}, {"part": "clarify", "title": "Ask before you design", "html": "<p>q</p>"}]}, "implementation": {"parts": [{"part": "checks", "title": "What an implementation round checks", "html": "<ul><li>b</li></ul>"}]}, "a-later-format": {"parts": [{"part": "checks", "title": "x", "html": "y"}]}}, "tests":"#
        return page.replacingOccurrences(of: #""tests":"#, with: chapter)
    }()

    @Test func aPageWithAChapterCarriesItIntoTheBlueprint() throws {
        let dossier = try CatalogQuestion.decode(Data(Self.chapterPage.utf8)).dossier()
        let build = try #require(dossier.build)
        #expect(build.design.overview == "o")
        let chapter = try #require(build.chapter)
        #expect(chapter.offered == [.classic, .implementation], "a format this version doesn't know is never offered")
        #expect(build.chapterParts(for: .classic).map(\.part) == ["checks", "clarify"], "checks first, as the build wrote them")
        #expect(build.chapterParts(for: .machineCoding).isEmpty)
        // The blueprint is stored with the draft's dossier: the chapter survives a round trip.
        let again = try JSONDecoder().decode(BuildBlueprint.self, from: JSONEncoder().encode(build))
        #expect(again == build)
    }

    /// A page in the older format still decodes; its old text design is dropped, and it reads as having no solution yet.
    @Test func aPageWrittenAsAStoryCarriesItBesideTheChapter() throws {
        let story = #""story": {"format": 1, "wayIn": "grow-by-requirement", "checkYourself": [], "map": {"figure": "classes-map", "stages": ["fill"]}, "sections": [{"id": "fill", "kind": "step", "title": "Step 1: Fill", "number": 1, "html": "", "figures": []}, {"id": "plan", "kind": "deeper", "title": "A two-hour round", "html": "", "figures": [], "formats": ["machine-coding"]}]}, "chapter":"#
        let page = Self.chapterPage.replacingOccurrences(of: #""chapter":"#, with: story)
        let question = try CatalogQuestion.decode(Data(page.utf8))
        #expect(question.chapter != nil && question.buildStory?.map?.figure == "classes-map")
        #expect(question.buildStory?.shown(in: "classic").sections.map(\.id) == ["fill"])
        #expect(question.buildStory?.shown(in: "machine-coding").sections.map(\.id) == ["fill", "plan"])
        let unreadable = Self.chapterPage.replacingOccurrences(of: #""chapter":"#, with: #""story": {"format": "two"}, "chapter":"#)
        let chapterOnly = try CatalogQuestion.decode(Data(unreadable.utf8))
        #expect(chapterOnly.buildStory == nil && chapterOnly.chapter != nil, "a story it can't read leaves the chapter")
    }

    @Test func aPageWithoutAChapterHasNoSolutionYet() throws {
        let dossier = try CatalogQuestion.decode(Data(Self.page.utf8)).dossier()
        let build = try #require(dossier.build)
        #expect(build.chapter == nil)
        #expect(build.chapterParts(for: .classic).isEmpty)
        #expect(build.design == BuildDesign(overview: "o"))
    }

    @Test func theChapterShowsTheFormatAskedForWhenItHasIt() {
        let part = BuildChapter.Part(part: "checks", title: "t", html: "h")
        let chapter = BuildChapter([.classic: [part], .implementation: [part]])
        #expect(chapter.format(preferring: .implementation) == .implementation)
        #expect(chapter.format(preferring: .machineCoding) == .classic, "a format it lacks falls to the first it has")
        #expect(chapter.format(preferring: nil) == .classic)
        #expect(BuildChapter([:]).format(preferring: .classic) == nil)
    }

    @Test func codeIsShownInTheReadersLanguageOrPython() {
        #expect(BuildChapter.codeLanguage(for: "java") == "java")
        #expect(BuildChapter.codeLanguage(for: "python") == "python")
        #expect(BuildChapter.codeLanguage(for: "cpp") == "python", "the reference has no C++")
        #expect(BuildChapter.codeLanguage(for: "javascript") == "python")
    }
}
