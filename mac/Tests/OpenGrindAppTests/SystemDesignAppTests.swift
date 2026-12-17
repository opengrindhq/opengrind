import Foundation
import OpenGrindCore
import OpenGrindDossier
import Testing
@testable import OpenGrindApp

/// System Design in the app: its listing, its question page, and Practice,
/// which has no score and no model. Runs on the built catalog (`scripts/bundle-catalog.sh`), with
/// the app offline as in every App test.
@MainActor
@Suite("System design in the app")
struct SystemDesignAppTests {
    nonisolated static var built: Bool { FileManager.default.fileExists(atPath: BuiltCatalog.directory.appending(path: "system-design.json").path) }

    @Test("A row opens the question's page, Learn comes back to it, and a DSA page goes on top", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func questionPage() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil && app.systemDesign.total > 0 }
        let id = "hld-distributed-lock-service"   // one with a lesson: a story opens Practice only
        app.go(.explore)
        app.openQuestion(id)
        #expect(app.section == .explore && app.path == [.systemDesignQuestion(id)])
        #expect(app.systemDesignPractice == nil, "the board opens only on Practice")

        app.startSystemDesignSession(id, kind: .learn)
        try await eventually { app.setup?.entry.id == id }
        #expect(app.path == [.systemDesignQuestion(id)], "the start sheet goes over the page and moves nothing")
        #expect(app.setup?.isDesign == true && app.setup?.kind == .learn && app.setup?.kinds == [.learn, .interview])
        app.closeStartSheet()
        #expect(app.setup == nil && app.path == [.systemDesignQuestion(id)])

        let dsa = try #require(app.allEntries(limit: 1).first?.id)
        app.open(.question(dsa))
        #expect(app.path == [.systemDesignQuestion(id), .question(dsa)], "one library: a page opens on top of the last")
    }

    @Test("A page shows one step or all of them, and the question's page has no solution in it", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"))
    func pages() throws {
        let q = try BuiltCatalog.library().systemDesignQuestion(id: "hld-distributed-lock-service")
        let chapter = try #require(q.chapter)
        let third = SystemDesignChapter.solutionPage(chapter, step: 3)
        #expect(third.contains("High-Level Design") && !third.contains("Deep Dive and Bottlenecks"))
        let all = SystemDesignChapter.solutionPage(chapter, step: nil)
        for step in chapter.steps { #expect(all.contains(step.title)) }
        let question = SystemDesignChapter.questionPage(q)
        #expect(question.contains("never be granted to two holders at the same time"))
        #expect(!question.contains("High-Level Design") && !question.contains("<svg"))
        for page in [third, all, question] {
            #expect(page.contains(StatementHTML.contentSecurityPolicy), "the page stays inert")
            #expect(!page.contains("<script"))
        }
    }

    @Test("A solution read across the window goes back to its page, by Back or by leaving the page", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func fullWindowSolution() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil && app.systemDesign.total > 0 }
        let id = "hld-url-shortener"
        app.go(.explore)
        app.openQuestion(id)
        let q = try BuiltCatalog.library().systemDesignQuestion(id: id)
        let chapter = try #require(q.chapter)
        let place = SolutionPlace(app: app)
        #expect(place.step == nil && !place.showsAll)
        place.step = 3
        let steps = [ChapterStep(number: 0, title: "The question", help: "The question")] + chapter.readerSteps
        place.keep(in: app, steps: steps)
        app.fullSolution = PageSolution(title: q.title, category: "System design", kind: .systemDesign(chapter, question: q), place: place)
        #expect(app.canGoBackCommand)
        app.goBackCommand()
        #expect(app.fullSolution == nil)
        #expect(app.path == [.systemDesignQuestion(id)], "Back closes the reader, not the page")
        #expect(SolutionPlace(app: app).step == 3, "the page keeps the step it was read on")
        #expect(SolutionPlace(app: app).resumesAt == "3", "and its Solution tile offers to continue there")
    }

    @Test("A question with fewer ways in says so under its title, and one with all of them says nothing")
    func fewerWaysInSaysSo() {
        #expect(SystemDesignPageWords.note(hasRooms: true, hasSolution: true) == nil)
        #expect(SystemDesignPageWords.note(hasRooms: false, hasSolution: true)?.contains("compare it with the solution") == true)
        #expect(SystemDesignPageWords.note(hasRooms: false, hasSolution: false)?.contains("no solution") == true)
        #expect(SystemDesignPageWords.note(hasRooms: true, hasSolution: false) == "It has no written solution.")
    }

    @Test("An expanded diagram is an inert page that fills the window")
    func expandedPage() {
        let page = SystemDesignChapter.figurePage("<svg class=\"sd\"></svg>")
        #expect(page.contains("<body class=\"stage\"><svg") && page.contains(StatementHTML.contentSecurityPolicy))
        #expect(SystemDesignPageView.expandScript.contains("svg.sd"), "only diagrams get the button")
    }

    @Test("The lock service carries the figures a chapter is for", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"))
    func richChapter() throws {
        let q = try BuiltCatalog.library().systemDesignQuestion(id: "hld-distributed-lock-service")
        let html = try #require(q.chapter).steps.map(\.html).joined()
        for piece in ["class=\"actor\"", "class=\"bar-on\"", "class=\"frame\"", "schema-table", "class=\"strips\"", "class=\"bars\"", "class=\"box decision", "numbers worked"] {
            #expect(html.contains(piece), "missing \(piece)")
        }
        #expect(!html.contains("{{"))
        #expect(html.contains("410K commands/s"), "a computed number")
    }

    @Test("Nothing starts over a System Design practice", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func nothingStartsOverPractice() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil && app.systemDesign.total > 0 }
        app.go(.lists)
        app.openSystemDesign("hld-url-shortener")
        #expect(app.systemDesignPractice != nil)
        #expect(!app.canStartSomethingNew)
        await app.closeSystemDesign()
        #expect(app.canStartSomethingNew)
    }

    @Test("The listing has every System Design question and names its tracks", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func listing() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.systemDesign.total > 0 }
        let model = app.systemDesign
        #expect(model.total > 300 && model.total == app.repo?.systemDesignListings().count, "low-level design is under Build now")
        #expect(model.listing("hld-ride-sharing") != nil)
        #expect(model.trackName("hld") == "High-Level Design")
    }

    @Test("Practice on a question with a solution: the solution stays closed until it is opened", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func practiceWithSolution() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.systemDesign.total > 0 }
        app.openSystemDesign("hld-load-shedding-and-circuit-breaking")
        let practice = try #require(app.systemDesignPractice)
        try await eventually { practice.question != nil }
        #expect(practice.question?.statement.isEmpty == false)
        #expect(practice.chapter != nil)
        #expect(!practice.solutionOpen)
        #expect(practice.chapter?.steps.count == 5)
        #expect(app.practice == nil && app.interview == nil, "no DSA room, no interview, no model")
        await app.closeSystemDesign()
        #expect(app.systemDesignPractice == nil)
    }

    @Test("Finish practice keeps this visit's time and whether the solution was opened; reading it after doesn't count", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func finishPractice() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.systemDesign.total > 0 }
        app.openSystemDesign("hld-load-shedding-and-circuit-breaking")
        let practice = try #require(app.systemDesignPractice)
        try await eventually { practice.question != nil }
        let opened = practice.openedAt
        practice.now = { opened.addingTimeInterval(24 * 60) }
        #expect(app.designCard(for: practice) == nil, "no card before Finish")
        await app.finishSystemDesign()
        #expect(practice.finished == DesignFinish(seconds: 24 * 60, solutionOpened: false) && practice.showsFinish)
        let card = try #require(app.designCard(for: practice))
        #expect(card.headline == "Practice finished" && card.facts.title == "24 min on the board" && card.compares)
        #expect(card.next == nil && card.progress == nil && card.quiet == "Finish", "opened on its own: no list, and the quiet way out")
        practice.compare()
        #expect(practice.solutionOpen && !practice.showsFinish)
        practice.now = { opened.addingTimeInterval(31 * 60) }
        await app.finishSystemDesign()
        #expect(practice.finished == DesignFinish(seconds: 31 * 60, solutionOpened: false),
                "shown again, the time is this visit's so far; the solution read after Finish doesn't count against it")
        #expect(practice.finishCardUp, "Finished brings the card back")
        practice.expanded = ExpandedFigure(svg: "<svg/>", caption: "A figure")
        #expect(!practice.finishCardUp, "a diagram over the room hides the card, and with it the card's Next")
        practice.expanded = nil
        await app.closeSystemDesign()
    }

    @Test("A question with no solution opens with its statement alone", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func practiceWithoutSolution() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.systemDesign.total > 0 }
        let id = try #require(app.systemDesign.index?.questions.first { !$0.hasSolution }?.id)
        app.openSystemDesign(id)
        let practice = try #require(app.systemDesignPractice)
        try await eventually { practice.question != nil }
        #expect(practice.chapter == nil)
        await app.closeSystemDesign()
    }

    @Test("A drawing kept on this Mac comes back when the question is opened again", .enabled(if: SystemDesignAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func drawingIsKept() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.systemDesign.total > 0 }
        let folder = temp.url.appending(path: "system-design", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
        let scene = #"{"type":"excalidraw","version":2,"elements":[],"appState":{}}"#
        try scene.write(to: folder.appending(path: "hld-url-shortener.excalidraw"), atomically: true, encoding: .utf8)
        app.openSystemDesign("hld-url-shortener")
        let practice = try #require(app.systemDesignPractice)
        practice.board.silencePageForTest()
        #expect(practice.board.latestScene == scene)
        // The board goes still: the page sends its scene and then a picture.
        let drawn = #"{"type":"excalidraw","version":2,"elements":[{"id":"x"}],"appState":{}}"#
        practice.board.handle(.change(scene: drawn, elementCount: 1))
        practice.board.handle(.snapshot(BoardSnapshot(png: Data([1]), width: 10, height: 10, elementCount: 1)))
        let file = folder.appending(path: "hld-url-shortener.excalidraw")
        try await eventually { (try? String(contentsOf: file, encoding: .utf8)) == drawn }
        // Back leaves at once: nothing here is marked, and the drawing is kept as the board holds it. The events above were the
        // test's, so once the board's page has loaded (sooner or later, with the Mac's load) it holds its own scene, and that is
        // what Back saves; before then it is the scene the events gave.
        let held = await practice.board.currentScene()
        #expect(app.canGoBackCommand)
        app.goBackCommand()
        try await eventually { app.systemDesignPractice == nil }
        #expect(app.roomLeave == nil)
        #expect((try? String(contentsOf: file, encoding: .utf8)) == held)
        app.openSystemDesign("hld-news-feed")
        #expect(app.systemDesignPractice?.board.latestScene == nil, "another question starts with an empty board")
        await app.closeSystemDesign()
    }

    @Test("A drawing that can't be kept says so on the board, and the warning goes when a save works")
    func aDrawingThatCannotBeKeptSaysSo() async throws {
        let temp = TemporaryDirectory()
        // A file where the drawings' folder should be: nothing can be written under it.
        let blocked = temp.url.appending(path: "blocked", directoryHint: .notDirectory)
        try Data().write(to: blocked)
        let page = HelpDesignRoomTests.page(root: blocked)
        #expect(page.saveProblem == nil)
        await page.keepDrawing(HelpDesignRoomTests.drawing)
        let problem = try #require(page.saveProblem)
        #expect(problem.contains("couldn't be saved"))

        let good = HelpDesignRoomTests.page(root: temp.url)
        await good.keepDrawing(HelpDesignRoomTests.drawing)
        #expect(good.saveProblem == nil)
        let file = temp.url.appending(path: "system-design/hld-sketch.excalidraw")
        #expect(try String(contentsOf: file, encoding: .utf8) == HelpDesignRoomTests.drawing)
        await good.keepDrawing(HelpDesignRoomTests.moreDrawing)
        #expect(good.saveProblem == nil)
        await page.close()
        await good.close()
    }
}
