import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Board messages")
struct BoardMessageTests {
    private let png = Data([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3])

    @Test func parsesEveryMessageTheBoardSends() {
        #expect(BoardMessage(body: ["type": "ready"]) == .ready)
        #expect(BoardMessage(body: ["type": "activity"]) == .activity)
        #expect(BoardMessage(body: ["type": "change", "scene": "{\"type\":\"excalidraw\"}", "elementCount": NSNumber(value: 3)])
            == .change(scene: "{\"type\":\"excalidraw\"}", elementCount: 3))
        let snapshot: [String: Any] = ["type": "snapshot", "png": png.base64EncodedString(), "width": NSNumber(value: 496),
                                       "height": NSNumber(value: 336), "elementCount": NSNumber(value: 1)]
        #expect(BoardMessage(body: snapshot) == .snapshot(BoardSnapshot(png: png, width: 496, height: 336, elementCount: 1)))
        #expect(BoardMessage(body: ["type": "error", "message": "boom", "source": "snapshot", "line": NSNumber(value: 0)])
            == .error(message: "boom", source: "snapshot", line: 0))
    }

    /// The page says whose change a picture shows; a page that doesn't say means the candidate's.
    @Test func aPictureSaysWhetherTheCandidateDrewIt() {
        var body: [String: Any] = ["type": "snapshot", "png": png.base64EncodedString(), "width": 100, "height": 50, "elementCount": 3]
        guard case .snapshot(let unsaid)? = BoardMessage(body: body) else { Issue.record("not a snapshot"); return }
        #expect(unsaid.byCandidate)
        body["byCandidate"] = false
        guard case .snapshot(let interviewers)? = BoardMessage(body: body) else { Issue.record("not a snapshot"); return }
        #expect(!interviewers.byCandidate)
    }

    /// The page counts the marks that aren't the interviewer's; a page from before it did leaves it unsaid.
    @Test func aPictureSaysHowManyMarksAreTheCandidates() {
        var body: [String: Any] = ["type": "snapshot", "png": png.base64EncodedString(), "width": 100, "height": 50, "elementCount": 3]
        func candidateElements() -> Int?? {
            guard case .snapshot(let s)? = BoardMessage(body: body) else { return .none }
            return .some(s.candidateElements)
        }
        #expect(candidateElements() == .some(nil), "unsaid is not none")
        body["candidateElements"] = NSNumber(value: 0)
        #expect(candidateElements() == .some(0))
        body["candidateElements"] = NSNumber(value: 2)
        #expect(candidateElements() == .some(2))
        body["candidateElements"] = NSNumber(value: 4)
        #expect(candidateElements() == .some(nil), "more of theirs than there are marks is no count")
        body["candidateElements"] = NSNumber(value: -1)
        #expect(candidateElements() == .some(nil))
    }

    @Test func aClearedBoardsPictureHasNoElements() {
        let message = BoardMessage(body: ["type": "snapshot", "png": png.base64EncodedString(), "width": 320, "height": 180, "elementCount": 0])
        guard case .snapshot(let snapshot)? = message else {
            Issue.record("not a snapshot")
            return
        }
        #expect(snapshot.isEmpty)
    }

    @Test func rejectsMalformedMessagesRatherThanGuessing() {
        let good: [String: Any] = ["type": "snapshot", "png": png.base64EncodedString(), "width": 100, "height": 50, "elementCount": 1]
        func with(_ key: String, _ value: Any?) -> [String: Any] {
            var body = good
            body[key] = value
            return body
        }
        #expect(BoardMessage(body: good) != nil)
        #expect(BoardMessage(body: with("png", "not base64!")) == nil)
        #expect(BoardMessage(body: with("png", "")) == nil)
        #expect(BoardMessage(body: with("width", 1201)) == nil, "the models are promised at most 1200 on the long edge")
        #expect(BoardMessage(body: with("height", 0)) == nil)
        #expect(BoardMessage(body: with("elementCount", nil)) == nil)
        #expect(BoardMessage(body: ["type": "change", "scene": "{}"]) == nil)
        #expect(BoardMessage(body: ["type": "draw"]) == nil)
        #expect(BoardMessage(body: "ready") == nil)
    }

    @Test func theStartingStateIsInjectedAsJSON() throws {
        let configuration = BoardConfiguration(
            scene: "{\"elements\":[]}", appIsDark: true, bottomInset: 84, hint: .interview(interviewer: "Sam"))
        let source = configuration.userScriptSource
        #expect(source.hasPrefix("window.opengrindConfig = "))
        let json = String(source.dropFirst("window.opengrindConfig = ".count).dropLast())
        let object = try #require(try JSONSerialization.jsonObject(with: Data(json.utf8)) as? [String: Any])
        #expect(object["theme"] as? String == "dark")
        #expect(object["scene"] as? String == "{\"elements\":[]}")
        #expect((object["bottomInset"] as? NSNumber)?.doubleValue == 84)
        #expect((object["hint"] as? [String: String])?["detail"]?.contains("Sam sees the board") == true)
        #expect(!BoardConfiguration().userScriptSource.contains("\"scene\""), "an empty board has no scene")
        var still = configuration
        still.reduceMotion = true
        let stillObject = try #require(try JSONSerialization.jsonObject(with: Data(String(still.userScriptSource.dropFirst("window.opengrindConfig = ".count).dropLast()).utf8)) as? [String: Any])
        #expect(stillObject["reduceMotion"] as? Bool == true, "the app's Reduce animations reaches the board")
    }

    @Test func theDemoSceneIsAValidScene() throws {
        let object = try #require(try JSONSerialization.jsonObject(with: Data(DemoBoard.scene.utf8)) as? [String: Any])
        #expect(object["type"] as? String == "excalidraw")
        let elements = try #require(object["elements"] as? [[String: Any]])
        #expect(elements.count > 20)
        #expect(Set(elements.compactMap { $0["id"] as? String }).count == elements.count, "ids are unique")
    }
}

@MainActor
@Suite("Board controller")
struct BoardControllerTests {
    @Test func aPictureGoesOutWithTheSceneItDraws() {
        let board = BoardController(configuration: BoardConfiguration())
        var events: [BoardController.Event] = []
        board.onEvent = { events.append($0) }
        #expect(!board.hasDrawn)
        board.handle(.activity)
        board.handle(.change(scene: "scene-1", elementCount: 2))
        let snapshot = BoardSnapshot(png: Data([1]), width: 10, height: 10, elementCount: 2)
        board.handle(.snapshot(snapshot))
        #expect(events == [.activity, .snapshot(snapshot, scene: "scene-1")])
        #expect(board.hasDrawn && board.lastSnapshot == snapshot && board.elementCount == 2)
        // A change alone is Swift's copy of the scene, not an event for the session.
        board.handle(.change(scene: "scene-2", elementCount: 3))
        #expect(events.count == 2 && board.latestScene == "scene-2")
        board.tearDown()
    }

    @Test func aStartingSceneIsKnownButIsntDrawing() {
        let board = BoardController(configuration: BoardConfiguration(scene: DemoBoard.scene))
        #expect(board.latestScene == DemoBoard.scene)
        #expect(!board.hasDrawn)
        board.tearDown()
    }

    @Test func theBoardTakesTheKeyboardOnceThePageIsReady() async {
        let board = BoardController(configuration: BoardConfiguration())
        board.silencePageForTest()
        var done = false
        let focusing = Task { await board.focusWhenReady(); done = true }
        try? await Task.sleep(for: .milliseconds(100)) // quiet: nothing is asked of a page that isn't ready
        #expect(!done, "nothing is asked of a page that isn't ready")
        board.handle(.ready)
        await focusing.value
        #expect(done, "and a board in no window is left alone, not waited on for ever")
        board.tearDown()
    }

    @Test func aBoardNobodyShowsMakesNoWebViewAndLetsItsWaitingCallsGo() async {
        let board = BoardController(configuration: BoardConfiguration(scene: DemoBoard.scene))
        // Writes to a board that isn't shown wait for its page; none starts it.
        board.apply(appIsDark: true)
        board.setAccent(.current)
        board.setBottomInset(40)
        board.load(scene: DemoBoard.scene)
        let waiting = Task { await board.engineCall(.report, startsPage: false) }
        try? await Task.sleep(for: .milliseconds(100)) // quiet: no web view is made for a board nobody shows
        #expect(!board.isStarted && board.webView == nil && board.host.subviews.isEmpty, "no web view, so no renderer and no page load")
        #expect(board.latestScene == DemoBoard.scene)
        board.tearDown()
        #expect(await waiting.value == nil, "the room closed with the board never shown: the call is let go, not left suspended")
    }

    @Test func aCallThatNeedsThePageStartsItInTheHostTheRoomPlaced() async throws {
        let board = BoardController(configuration: BoardConfiguration())
        let call = Task { await board.engineCall(.report) }
        try await eventually { board.isStarted }
        let webView = try #require(board.webView)
        #expect(board.host.subviews.contains(webView) && board.host.isFlipped)
        board.start()
        #expect(board.host.subviews.count == 1, "starting twice makes one web view")
        board.tearDown()
        _ = await call.value
    }

    @Test func boardZoomSendsThePagesOwnKeys() {
        #expect(BoardZoom.allCases.map(\.key.key) == ["=", "-", "0"])
        #expect(BoardZoom.allCases.map(\.key.code) == ["Equal", "Minus", "Digit0"])
        for zoom in BoardZoom.allCases {
            let mac = zoom.script(commandKey: true)
            #expect(mac.contains("'keydown'") && mac.contains("metaKey: true") && !mac.contains("ctrlKey"))
            #expect(mac.contains("key: '\(zoom.key.key)'") && mac.contains("code: '\(zoom.key.code)'"))
            let windows = zoom.script(commandKey: false)
            #expect(windows.contains("ctrlKey: true") && !windows.contains("metaKey"))
        }
    }

    @Test func theBundledPageIsThere() {
        let page = BoardController.pageURL
        #expect(page != nil)
        if let page {
            let folder = page.deletingLastPathComponent()
            for file in ["board.js", "board.css", "fonts/Excalifont"] {
                #expect(FileManager.default.fileExists(atPath: folder.appending(path: file).path), "\(file) ships next to the page")
            }
        }
    }
}

@Suite("Editor panel layout")
struct EditorPanelLayoutTests {
    private let panel = CGSize(width: 1000, height: 800)

    @Test func sideBySideFallsBackToStackedWhenNarrowWithoutLosingTheSetting() {
        #expect(PanelArrangement.next(after: .code) == .board && PanelArrangement.next(after: .board) == .code)
        #expect(PanelArrangement.previous(before: .code) == .board && PanelArrangement.previous(before: .board) == .code)
        #expect(PanelArrangement.effective(.sideBySide, width: 1000) == .sideBySide)
        #expect(PanelArrangement.effective(.sideBySide, width: 900) == .sideBySide)
        #expect(PanelArrangement.effective(.sideBySide, width: 899) == .stacked)
        // The 1512 pt window with both side panels: the editor column is 744.
        #expect(PanelArrangement.effective(.sideBySide, width: 744) == .stacked)
        #expect(PanelArrangement.effective(.stacked, width: 300) == .stacked)
        #expect(PanelArrangement.effective(.tabs, width: 300) == .tabs)
    }

    @Test func theRememberedLayoutSurvivesANarrowPanel() throws {
        let defaults = try #require(UserDefaults(suiteName: "board-tests-\(UUID().uuidString)"))
        defaults.set(PanelLayout.sideBySide.rawValue, forKey: EditorPanelDefaults.layoutKey)
        let stored = PanelLayout(rawValue: defaults.string(forKey: EditorPanelDefaults.layoutKey) ?? "")
        #expect(stored == .sideBySide)
        #expect(PanelArrangement.effective(stored!, width: 700) == .stacked)
        #expect(PanelLayout(rawValue: defaults.string(forKey: EditorPanelDefaults.layoutKey) ?? "") == .sideBySide,
                "drawing it stacked doesn't change what was chosen")
        #expect(PanelArrangement.effective(stored!, width: 1100) == .sideBySide, "and it comes back once there's room")
    }

    @Test func aLessonsCodeStepIsSideBySideUnlessALayoutWasChosen() {
        #expect(PanelArrangement.inForce(chosen: nil, codeStep: false, width: 1000) == .tabs, "never chosen: tabs")
        #expect(PanelArrangement.inForce(chosen: nil, codeStep: true, width: 1000) == .sideBySide, "the code step, wide enough")
        #expect(PanelArrangement.inForce(chosen: nil, codeStep: true, width: 900) == .sideBySide)
        #expect(PanelArrangement.inForce(chosen: nil, codeStep: true, width: 899) == .tabs, "too narrow: the code alone, not stacked")
        for chosen in PanelLayout.allCases {
            #expect(PanelArrangement.inForce(chosen: chosen, codeStep: true, width: 1000) == chosen, "a choice is kept")
        }
    }

    @Test func layoutsCycleInOrder() {
        #expect(PanelLayout.tabs.next == .stacked)
        #expect(PanelLayout.stacked.next == .sideBySide)
        #expect(PanelLayout.sideBySide.next == .tabs)
    }

    @Test func tabsShowOnePaneAndKeepTheOtherInPlace() {
        let code = PanelArrangement.place(.tabs, shown: .code, boardFirst: false, split: 0.5, in: panel)
        #expect(PanelArrangement.corners(of: code.code, in: panel, reachesBottom: true) == [.bottomLeading, .bottomTrailing], "alone in the panel, a pane meets both corners")
        #expect(PanelArrangement.corners(of: code.code, in: panel, reachesBottom: false) == [], "a strip under it has the corners")
        #expect(code.codeVisible && !code.boardVisible)
        #expect(code.code == code.board, "the hidden page keeps the panel's size, so showing it relayouts nothing")
        #expect(code.divider == nil)
        let board = PanelArrangement.place(.tabs, shown: .board, boardFirst: false, split: 0.5, in: panel)
        #expect(!board.codeVisible && board.boardVisible && board.boardAtBottom)
    }

    @Test func stackedPutsTheBoardAboveByDefault() {
        let placement = PanelArrangement.place(.stacked, shown: .code, boardFirst: EditorPanelDefaults.stackedBoardFirstDefault, split: 0.5, in: panel)
        let upper = placement.code.minY < placement.board.minY ? placement.code : placement.board
        let lower = placement.code.minY < placement.board.minY ? placement.board : placement.code
        #expect(PanelArrangement.corners(of: upper, in: panel, reachesBottom: true) == [], "the pane on top meets no bottom corner")
        #expect(PanelArrangement.corners(of: lower, in: panel, reachesBottom: true) == [.bottomLeading, .bottomTrailing])
        let wide = CGSize(width: 1200, height: 700)
        let side = PanelArrangement.place(.sideBySide, shown: .code, boardFirst: false, split: 0.5, in: wide)
        let left = side.code.minX < side.board.minX ? side.code : side.board
        let right = side.code.minX < side.board.minX ? side.board : side.code
        #expect(PanelArrangement.corners(of: left, in: wide, reachesBottom: true) == .bottomLeading)
        #expect(PanelArrangement.corners(of: right, in: wide, reachesBottom: true) == .bottomTrailing)
        #expect(placement.codeVisible && placement.boardVisible)
        #expect(placement.board.minY == 0 && placement.board.height == 396)
        #expect(placement.divider == CGRect(x: 0, y: 396, width: 1000, height: 8))
        #expect(placement.code.minY == 404 && placement.code.maxY == 800)
        #expect(!placement.boardAtBottom, "the dock floats over the code, not the board")
        let swapped = PanelArrangement.place(.stacked, shown: .code, boardFirst: false, split: 0.5, in: panel)
        #expect(swapped.code.minY == 0 && swapped.boardAtBottom)
    }

    @Test func sideBySidePutsTheCodeOnTheLeftByDefault() {
        let placement = PanelArrangement.place(.sideBySide, shown: .board, boardFirst: EditorPanelDefaults.sideBoardFirstDefault, split: 0.5, in: panel)
        #expect(placement.code.minX == 0 && placement.code.width == 496)
        #expect(placement.board.minX == 504 && placement.board.maxX == 1000)
        #expect(placement.boardAtBottom)
    }

    @Test func dividerDragsStopAtEachPanesMinimum() {
        // Side by side, code on the left: the code keeps 440, the board 420.
        let (codeMin, boardMin) = PanelArrangement.minimums(.sideBySide, boardFirst: false)
        #expect(codeMin == PanelArrangement.codeMinWidth && boardMin == PanelArrangement.boardMinWidth)
        #expect(PanelArrangement.firstLength(split: 0.1, length: 1000, firstMin: codeMin, secondMin: boardMin) == 440)
        #expect(PanelArrangement.firstLength(split: 0.9, length: 1000, firstMin: codeMin, secondMin: boardMin) == CGFloat(1000 - 8 - 420))
        let split = PanelArrangement.split(forFirstLength: 300, length: 1000, firstMin: codeMin, secondMin: boardMin)
        #expect(PanelArrangement.firstLength(split: split, length: 1000, firstMin: codeMin, secondMin: boardMin) == 440)
        // Stacked, both panes keep 180.
        #expect(PanelArrangement.firstLength(split: 0.05, length: 800, firstMin: 180, secondMin: 180) == 180)
        // Too short for both: shared in proportion, never negative.
        let squeezed = PanelArrangement.firstLength(split: 0.5, length: 208, firstMin: 180, secondMin: 180)
        #expect(squeezed == 100)
    }

    @Test func aTabDraggedIntoTheOtherHalfSwaps() {
        let size = CGSize(width: 1200, height: 800)
        // Side by side, code left (board second): the board's tab dragged to the left half swaps.
        #expect(EditorPanelSpace.crossesToOtherHalf(pane: .board, at: CGPoint(x: 200, y: 300), layout: .sideBySide, boardFirst: false, size: size))
        #expect(!EditorPanelSpace.crossesToOtherHalf(pane: .board, at: CGPoint(x: 900, y: 300), layout: .sideBySide, boardFirst: false, size: size))
        #expect(EditorPanelSpace.crossesToOtherHalf(pane: .code, at: CGPoint(x: 900, y: 30), layout: .sideBySide, boardFirst: false, size: size))
        // Stacked, board on top: the code's tab dragged up stays; the board's dragged down swaps.
        #expect(!EditorPanelSpace.crossesToOtherHalf(pane: .code, at: CGPoint(x: 100, y: 600), layout: .stacked, boardFirst: true, size: size))
        #expect(EditorPanelSpace.crossesToOtherHalf(pane: .board, at: CGPoint(x: 100, y: 600), layout: .stacked, boardFirst: true, size: size))
    }
}

@MainActor
@Suite("Board in practice and the room")
struct BoardRoomTests {
    @Test func tabKeysSwitchAndFocus() {
        let model = PracticeFixtures.model()
        #expect(model.panel.shown == .code)
        model.showPane(.board)
        #expect(model.panel.shown == .board)
        model.showNextPane()
        #expect(model.panel.shown == .code)
        model.showNextPane()
        #expect(model.panel.shown == .board)
        model.close()
    }

    @Test func practiceSavesTheBoardWithTheAttempt() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let model = PracticeFixtures.model(store: store)
        let picture = Data([0x89, 0x50, 0x4E, 0x47, 9, 9])
        model.board.handle(.change(scene: "{\"type\":\"excalidraw\",\"elements\":[{}]}", elementCount: 1))
        model.boardSource = { "{\"type\":\"excalidraw\",\"elements\":[{\"id\":\"final\"}]}" }
        model.boardPictureSource = { BoardSnapshot(png: picture, width: 10, height: 10, elementCount: 1) }
        #expect(model.hasWork, "drawing on the board is work worth saving")

        let id = try #require(await model.finish())
        let directory = try store.load(id: id).directory
        #expect(try String(contentsOf: directory.boardSceneURL, encoding: .utf8).contains("\"final\""), "the scene at Finish, not the last change")
        #expect(try Data(contentsOf: directory.boardImageURL) == picture)
    }

    @Test func anUntouchedOrEmptiedBoardSavesNoFiles() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let model = PracticeFixtures.model(store: store)
        model.codeSource = { "def changed(): pass\n" }
        model.boardPictureSource = { BoardSnapshot(png: Data([1]), width: 1, height: 1, elementCount: 0) }
        let id = try #require(await model.finish())
        let directory = try store.load(id: id).directory
        #expect(!FileManager.default.fileExists(atPath: directory.boardSceneURL.path))

        let emptied = PracticeFixtures.model(store: store)
        emptied.board.handle(.activity)
        emptied.boardSource = { "{}" }
        emptied.boardPictureSource = { BoardSnapshot(png: Data([1]), width: 1, height: 1, elementCount: 0) }
        let emptiedID = try #require(await emptied.finish())
        #expect(!FileManager.default.fileExists(atPath: try store.load(id: emptiedID).directory.boardImageURL.path),
                "a board drawn on and cleared saves nothing")
    }

    @Test func theReportShowsTheSavedBoard() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let model = PracticeFixtures.model(store: store)
        let picture = Data([0x89, 0x50, 0x4E, 0x47, 7])
        model.board.handle(.activity)
        model.boardSource = { "{}" }
        model.boardPictureSource = { BoardSnapshot(png: picture, width: 1, height: 1, elementCount: 3) }
        let id = try #require(await model.finish())
        #expect(ReportDocument(saved: try store.load(id: id)).boardImage == picture)
    }
}


/// The interviewer's drawings reaching the room: each once; a board not on
/// screen is news, shown at once when the candidate isn't typing, at their pause when they are.
@MainActor @Suite("The interviewer draws", .serialized)
struct InterviewerDrawingRoomTests {
    static func room(store: SessionStore) async throws -> InterviewModel {
        let dossier = AppFixtures.dossier()
        let setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text)
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(DemoInterview.models(for: dossier, language: .python)), store: store,
                baseEngineSettings: DemoInterview.engineSettings))
        await session.prepare()
        try await session.start()
        let built = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true, store: store)
        built.codeReadTimeout = hangLimit
        return built
    }

    /// A tag of one cue, as the engine publishes it.
    static func cue(_ id: Int, _ text: String) -> InterviewerDrawing {
        let verb = String(text.prefix { $0 != " " })
        return InterviewerDrawing(id: id, at: 50 + 10 * Double(id), drawing: .cues(CueTag(text: "[BOARD \(text)]", cues: [Cue(verb: verb, text: text)])))
    }
    static let array = cue(1, "see nums")

    /// The candidate typed their own code `secondsAgo` before the room's clock.
    static func typed(_ room: InterviewModel, secondsAgo: TimeInterval) {
        let typedAt = Date(timeIntervalSinceReferenceDate: 1_000)
        room.now = { typedAt }
        room.handleEditorEvent(.change("def solve(nums):\n    return max(nums)\n"))
        room.now = { typedAt.addingTimeInterval(secondsAgo) }
    }

    @Test func aDrawingWhileTypingIsNewsUntilTheirPause() async throws {
        let temp = TemporaryDirectory()
        let room = try await Self.room(store: SessionStore(root: temp.url))
        defer { room.close() }
        room.panel.setBoardVisible(false)
        #expect(room.drawingMention == nil)

        Self.typed(room, secondsAgo: 1)
        room.applyDrawings([Self.array])
        #expect(room.panel.boardNews && room.panel.boardNewsWaits, "a stronger mention while they type")
        #expect(room.panel.shown == .code, "mid-thought, the code stays")
        #expect(room.drawingMention == "\(room.setup.interviewerName) drew on the board")

        room.now = { Date(timeIntervalSinceReferenceDate: 1_000 + BoardSwitchPolicy.pause) }
        room.considerShowingBoard()
        #expect(room.panel.shown == .board && room.panel.backToCode, "shown at the pause, with the way back")
        #expect(!room.panel.boardNews && !room.panel.boardNewsWaits && room.drawingMention == nil)
        room.panel.setBoardVisible(true)
        room.panel.setBoardVisible(false)
        #expect(!room.panel.backToCode, "the hint goes once the code is shown")
    }

    /// The wait is a real timer: it wakes when the pause would end and looks again.
    @Test func theWaitWakesAtThePause() async throws {
        let temp = TemporaryDirectory()
        let room = try await Self.room(store: SessionStore(root: temp.url))
        defer { room.close() }
        room.panel.setBoardVisible(false)
        Self.typed(room, secondsAgo: BoardSwitchPolicy.pause - 0.2)
        room.applyDrawings([Self.array])
        #expect(room.panel.shown == .code && room.panel.boardNewsWaits)
        room.now = { Date(timeIntervalSinceReferenceDate: 1_000 + BoardSwitchPolicy.pause) }
        // The room's own timer must fire: waited for, not slept out.
        try await eventually("the board shown at the pause") { room.panel.shown == .board }
        #expect(room.panel.backToCode)
    }

    @Test func aDrawingWhileIdleShowsTheBoardAtOnce() async throws {
        let temp = TemporaryDirectory()
        let room = try await Self.room(store: SessionStore(root: temp.url))
        defer { room.close() }
        room.panel.setBoardVisible(false)
        room.applyDrawings([Self.array])
        #expect(room.panel.shown == .board && room.panel.backToCode && !room.panel.boardNews, "nothing typed yet")

        room.panel.shown = .code
        room.panel.setBoardVisible(false)
        room.applyDrawings([Self.array])
        #expect(room.panel.shown == .code && !room.panel.boardNews, "a drawing already on the board isn't news again")
        room.applyDrawings([Self.array, Self.cue(2, "clear")])
        #expect(room.panel.shown == .code && !room.panel.boardNews, "clearing isn't news")

        Self.typed(room, secondsAgo: BoardSwitchPolicy.pause + 1)
        room.applyDrawings([Self.array, Self.cue(3, "pointer nums:1 \"i\"")])
        #expect(room.panel.shown == .board, "typed, then stopped: shown at once")

        room.panel.setBoardVisible(true)
        room.applyDrawings([Self.array, Self.cue(4, "pointer nums:0 \"j\"")])
        #expect(!room.panel.boardNews, "on a board on screen there's nothing to point at")
    }

    /// Learn opens at the board; after that a drawing waits for a typing pause, as in an
    /// interview (amended: "always at once" pulled a learner off their code).
    @Test func learnOpensAtTheBoardThenADrawingWaitsForATypingPause() async throws {
        let (room, _) = try await RoomFixtures.startedRoom(kind: .learn)
        defer { room.close() }
        #expect(room.panel.shown == .board, "the teacher explains at the board")
        room.panel.shown = .code
        room.panel.setBoardVisible(false)
        Self.typed(room, secondsAgo: 0.5)
        room.applyDrawings([Self.array])
        #expect(room.panel.shown == .code && room.panel.boardNewsWaits, "typing: it waits for the pause")
        Self.typed(room, secondsAgo: BoardSwitchPolicy.pause + 1)
        room.considerShowingBoard()
        #expect(room.panel.shown == .board && room.panel.backToCode)
    }

    /// With board data the scripts carry the sheet's own worked lines, and only those; with none they are the plain lines.
    @Test func theDemoScriptsWriteCuesFromTheSheetOnly() {
        let cues = DemoCues(
            lines: ["put": "put nums = 1 2", "point": "point nums:0", "show": "show b", "note": "note \"x\""], figures: ["a", "b", "c"])
        let interviewer = DemoInterview.interviewerScript(cues)
        #expect(interviewer.contains { $0.contains("[BOARD put nums = 1 2] ") && $0.contains("[BOARD point nums:0] ") })
        let teacher = DemoInterview.designTeacherScript(cues).joined(separator: " ")
        #expect(teacher.contains("[BOARD show b]") && teacher.contains("[BOARD show a]") && teacher.contains("[BOARD show c]"))
        #expect(cues.show(1) == "show a" && cues.show(2) == "show c" && cues.show(3) == nil)
        #expect(cues.tag(nil, nil) == "" && cues.line("run", "see") == nil)
        #expect(DemoInterview.interviewerScript(.none) == DemoInterview.talkerLines)
        #expect(DemoInterview.designTeacherScript(.none) == DemoInterview.designTeacherLines)
    }

    /// The demo has no board data, so its scripts write no tags.
    @Test func theDemoScriptsWriteNoTags() throws {
        let lines = DemoInterview.talkerLines + DemoInterview.teacherLines + DemoInterview.designInterviewerLines + DemoInterview.designTeacherLines
        #expect(!lines.contains { $0.contains("[BOARD") })
        #expect(DemoInterview.engineSettings.phaseGuards.enabled == false)
    }
}

/// When the board is shown for the interviewer's drawing.
@Suite("Showing the board for a drawing")
struct BoardSwitchPolicyTests {
    private let now = Date(timeIntervalSinceReferenceDate: 5_000)

    private func decide(onScreen: Bool = false, codeStep: Bool = false, editedAgo: TimeInterval?, starter: Bool = false) -> BoardSwitchPolicy.Decision {
        BoardSwitchPolicy.decide(boardOnScreen: onScreen, codeStep: codeStep, lastEdit: editedAgo.map { now.addingTimeInterval(-$0) },
                                 onlyStarter: starter, now: now)
    }

    @Test func theCodeStepOnlyMentionsIt() {
        #expect(decide(codeStep: true, editedAgo: nil, starter: true) == .mention, "the learner reads the code: no switch")
        #expect(decide(codeStep: true, editedAgo: 60) == .mention)
        #expect(decide(codeStep: true, editedAgo: 1) == .mention, "and no wait for a pause either")
        #expect(decide(onScreen: true, codeStep: true, editedAgo: nil) == .stay, "side by side, the board is in view")
    }

    @Test func aBoardOnScreenNeedsNothing() {
        #expect(decide(onScreen: true, editedAgo: 1) == .stay)
        #expect(decide(onScreen: true, editedAgo: nil) == .stay)
    }

    @Test func anInterviewShowsItWhenTheCandidateIsntTyping() {
        #expect(decide(editedAgo: nil) == .showBoard, "nothing typed yet")
        #expect(decide(editedAgo: 1, starter: true) == .showBoard, "only the starter code")
        #expect(decide(editedAgo: BoardSwitchPolicy.pause) == .showBoard, "a pause")
        #expect(decide(editedAgo: 60) == .showBoard)
    }

    @Test func whileTypingItWaitsForThePause() {
        #expect(decide(editedAgo: 1) == .waitUntil(now.addingTimeInterval(BoardSwitchPolicy.pause - 1)))
        #expect(decide(editedAgo: 0) == .waitUntil(now.addingTimeInterval(BoardSwitchPolicy.pause)))
    }

    @Test func theNumbers() {
        #expect(BoardSwitchPolicy.pause == 4 && BoardSwitchPolicy.backToCodeFor == 10)
    }

    @MainActor @Test func theStateAroundIt() {
        let panel = EditorPanelState()
        panel.interviewerDrew()
        panel.boardNewsWaits = true
        panel.showBoardForDrawing()
        #expect(panel.shown == .board && panel.backToCode && !panel.boardNews && !panel.boardNewsWaits)
        panel.setBoardVisible(true)
        #expect(panel.backToCode, "the hint stays while the board is shown")
        panel.setBoardVisible(false)
        #expect(!panel.backToCode)
    }
}
