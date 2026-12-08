import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Help on a system design page: Ask Sam only where Learn is offered, nothing reaches a model before
/// the sheet's Start, and the drawing goes into the help room and comes back as it was left.
@MainActor
@Suite("Help on a system design page")
struct HelpDesignRoomTests {
    static let drawing = #"{"type":"excalidraw","version":2,"elements":[{"id":"a","type":"rectangle"}],"appState":{},"files":{}}"#
    /// The ids of what a scene has drawn (deleted ones left out), however the page wrote it.
    static func drawn(_ scene: String?) -> [String] {
        guard let data = scene?.data(using: .utf8), let object = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
              let elements = object["elements"] as? [[String: Any]] else { return [] }
        return elements.filter { ($0["isDeleted"] as? Bool) != true }.compactMap { $0["id"] as? String }
    }

    static let moreDrawing = #"{"type":"excalidraw","version":2,"elements":[{"id":"a","type":"rectangle"},{"id":"b","type":"arrow"}],"appState":{},"files":{}}"#

    /// A question as the build publishes it, with or without the dossier Learn reads.
    static func question(dossier: Bool = true) -> SystemDesignQuestion {
        let notes = #"{"scale":[],"clarifications":[],"approaches":[],"wrongApproaches":[],"hints":[],"deepDives":[],"followUps":[],"rubric":[],"neverReveal":[],"interviewerNotes":"notes"}"#
        let head = #"{"id":"hld-sketch","title":"Sketch service","track":"hld","category":"core","difficulty":"easy","statement":"Design a sketch service.""#
        let json = head + (dossier ? #","dossier":"# + notes : "") + "}"
        return try! JSONDecoder().decode(SystemDesignQuestion.self, from: Data(json.utf8))
    }

    static func page(root: URL, rooms: Bool = true, dossier: Bool = true, loaded: Bool = true) -> SystemDesignPractice {
        let listing = SystemDesignListing(
            id: "hld-sketch", title: "Sketch service", track: "hld", category: "core", difficulty: .easy, hasSolution: rooms,
            modes: rooms ? ["learn", "interview"] : nil)
        let page = SystemDesignPractice(listing: listing, root: root, trackName: "High-level design", appIsDark: false)
        page.board.silencePageForTest()
        if loaded { page.show(question(dossier: dossier)) }
        return page
    }

    /// The help room the sheet's Start would make, on the demo's scripted teacher.
    static func helpRoom(over page: SystemDesignPractice, app: AppModel, store: SessionStore) async throws -> InterviewModel {
        let round = try #require(page.helpDossier)
        var setup = InterviewSetup(problem: round, language: page.helpLanguage, mode: .text, kind: .help)
        setup.help = await app.helpSeed(for: page)
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(DemoInterview.models(for: setup.problem, language: .python, learn: true)),
                                      runner: RecordingRunner(), store: store))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true,
                                  store: store, joining: (page, page.helpHandover))
        room.codeReadTimeout = hangLimit
        app.enterHelp(room, over: page)
        room.board.silencePageForTest()
        return room
    }

    /// The button is the test Learn uses (a written solution and a dossier), and the page offers nothing more by itself.
    @Test func theButtonIsOnlyWhereLearnIsOffered() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let learnable = Self.page(root: temp.url)
        #expect(learnable.listing.hasRooms && app.offersHelp(on: learnable))
        #expect(!app.offersHelp(on: Self.page(root: temp.url, rooms: false)), "a question with no Learn has no button")
        #expect(!app.offersHelp(on: Self.page(root: temp.url, dossier: false)), "no dossier, nothing for a teacher to work from")
        #expect(!app.offersHelp(on: Self.page(root: temp.url, loaded: false)), "not loaded yet")
        learnable.helpJoined(HelpLink(hintShown: { _ in }, solutionShown: {}))
        #expect(!app.offersHelp(on: learnable), "not again while help is on")
    }

    /// Ask Sam and its sheet reach no model; only the sheet's Start does (the sheet is Learn's own, so its checks are Learn's).
    @Test func onlyTheSheetsStartReachesAModel() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let tripwire = Tripwire(fails: false)
        app.factories = tripwire.factories
        let page = Self.page(root: temp.url)
        app.systemDesignPractice = page
        app.askForHelp(page)
        let sheet = try #require(app.helpStart)
        #expect(sheet.kind == .help && sheet.isHelp && sheet.isDesign && sheet.entry.id == "hld-sketch")
        sheet.mode = .text
        _ = app.sessionReadiness(kind: .help, mode: sheet.mode, speaksWithTeacher: true)
        #expect(tripwire.calls.isEmpty, "the button, the sheet and its checks call nothing")
        await app.closeHelpStart()
        #expect(app.helpStart == nil && app.interview == nil)

        let none = Self.page(root: temp.url, rooms: false)
        app.askForHelp(none)
        #expect(app.helpStart == nil, "no sheet where there is no button")
    }

    /// The drawing goes across, comes back unchanged when nothing was drawn, and comes back with what was drawn when something was.
    @Test(.timeLimit(.minutes(10)))
    func theDrawingGoesAcrossAndComesBack() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let page = Self.page(root: temp.url)
        app.systemDesignPractice = page
        // Drawn as a person draws: into the board's page, which tells the controller. The page is real, and once it has loaded it
        // writes the scene in its own words, so what is compared below is what was drawn, not the text.
        page.board.load(scene: Self.drawing)
        page.board.handle(.change(scene: Self.drawing, elementCount: 1))

        let seed = await app.helpSeed(for: page)
        #expect(seed.drawn == true && seed.joinStage(starter: "") == .coding && seed.code.isEmpty)
        #expect(Self.drawn(page.helpHandover.boardScene) == ["a"] && page.helpHandover.editor == nil)

        let room = try await Self.helpRoom(over: page, app: app, store: store)
        #expect(app.interview === room && app.attemptUnderHelp === page && app.systemDesignPractice === page)
        #expect(room.setup.isHelp && room.setup.problem.isDesign && room.panel.boardOnly)
        #expect(Self.drawn(room.board.latestScene) == ["a"], "the help room's board opens on the drawing")
        #expect(!app.offersHelp(on: page))

        // Nothing drawn in the room: the page's drawing is exactly as it was.
        let back = await app.turnOffHelp()
        #expect(back === page && app.interview == nil && app.systemDesignPractice === page && !page.isHelpOn)
        #expect(Self.drawn(page.board.latestScene) == ["a"])
        #expect(page.helpSessions.count == 1, "the session is kept, for the teacher to read next time")
        #expect(app.offersHelp(on: page), "Ask Sam is offered again")

        // Drawn in the room (the teacher's marks too): it comes back, and is kept on this Mac as the page keeps its drawing.
        let again = try await Self.helpRoom(over: page, app: app, store: store)
        again.board.load(scene: Self.moreDrawing)
        again.board.handle(.change(scene: Self.moreDrawing, elementCount: 2))
        await app.turnOffHelp()
        #expect(Self.drawn(page.board.latestScene) == ["a", "b"] && page.board.hasDrawn)
        #expect(page.helpSessions.count == 2)
        let file = temp.url.appending(path: "system-design/hld-sketch.excalidraw")
        try await eventually { Self.drawn(try? String(contentsOf: file, encoding: .utf8)) == ["a", "b"] }
    }

    /// Finish is only Turn off help here: the page has no attempt to finish.
    @Test(.timeLimit(.minutes(10)))
    func finishIsOnlyTurningOffHelp() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let page = Self.page(root: temp.url)
        app.systemDesignPractice = page
        _ = try await Self.helpRoom(over: page, app: app, store: store)
        await app.finishPracticeWithHelp()
        #expect(app.interview == nil && app.practice == nil && app.systemDesignPractice === page && !page.isHelpOn)
        #expect(app.windowScreen.key == "system-design", "the page is on screen again")
    }

    /// A page with nothing drawn starts the teacher from the requirements and hands nothing across; a solution opened in this
    /// visit is told as shown.
    @Test func anEmptyBoardAndAnOpenedSolution() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let page = Self.page(root: temp.url)
        var seed = await app.helpSeed(for: page)
        #expect(seed.drawn == false && seed.joinStage(starter: "") == .clarify && !seed.solutionShown)
        #expect(page.helpHandover.boardScene == nil && page.helpHandover.boardPicture == nil)

        // 90 s after the page opened, on the page's own clock: exact, however long the lines above took.
        let opened = page.openedAt
        page.now = { opened.addingTimeInterval(90) }
        page.solutionOpen = true
        seed = await app.helpSeed(for: page)
        #expect(seed.solutionShown && seed.solutionShownAt == 90 && seed.openSeconds == 90)
        page.solutionOpen = false
        #expect((await app.helpSeed(for: page)).solutionShown, "hiding it again doesn't unsee it")

        // A drawing erased in the page doesn't count as drawn.
        page.board.handle(.change(scene: #"{"elements":[{"id":"a","isDeleted":true}]}"#, elementCount: 0))
        #expect(!page.hasDrawing)
    }
}
