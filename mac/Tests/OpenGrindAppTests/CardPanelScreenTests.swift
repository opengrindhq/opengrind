import AppKit
import Foundation
import Observation
import OpenGrindDossier
import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// A view on screen in a window of its own, kept until the test is done with it.
@MainActor
final class Hosted {
    let view: NSView
    private let window: NSWindow

    init(_ root: some View, width: CGFloat = 900, height: CGFloat = 700) {
        let host = NSHostingView(rootView: root.frame(width: width, height: height))
        host.frame = NSRect(x: 0, y: 0, width: width, height: height)
        window = NSWindow(contentRect: host.frame, styleMask: [.titled], backing: .buffered, defer: false)
        // Its own appearance: the app-wide one is the system's, or what an appearance test running beside this one set.
        window.appearance = NSAppearance(named: .aqua)
        window.contentView = host
        view = host
        settle()
    }

    /// Long enough for SwiftUI to draw what changed, and far shorter than any animation these tests run.
    func settle() {
        for _ in 0..<4 {  // waits: pumps the run loop so SwiftUI draws; a check that waits uses settle(until:)
            view.layoutSubtreeIfNeeded()
            RunLoop.current.run(until: Date().addingTimeInterval(0.06))
        }
    }

    /// For what a page does on the next turn of the main queue, such as scrolling once a section is laid out. A test holds that queue
    /// while it runs, so `settle` alone never reaches it; this lets go of it for a moment.
    func settleAfterAsyncWork() async throws {
        try await Task.sleep(for: .milliseconds(120))
        settle()
    }

    /// Lets the page draw and do its next-turn work until `condition` holds: for a check that something async happened (a scroll,
    /// rows arriving). A duration slept out is too short on a busy Mac; this fails only when the wait looks hung.
    func settle(until message: @autoclosure () -> String = "the page settled", sourceLocation: SourceLocation = #_sourceLocation,
                _ condition: () throws -> Bool) async throws {
        try await eventually(message(), sourceLocation: sourceLocation) {
            settle()
            return (try? condition()) == true
        }
    }

    /// Every AppKit view of a type under the hosted view.
    func views<Kind: NSView>(of type: Kind.Type) -> [Kind] {
        func walk(_ view: NSView) -> [Kind] { (view as? Kind).map { [$0] } ?? [] + view.subviews.flatMap(walk) }
        return walk(view)
    }

    /// How many pixels are clearly red: what a destructive button draws and nothing else on a page does.
    var redPixels: Int {
        guard let rep = view.bitmapImageRepForCachingDisplay(in: view.bounds) else { return 0 }
        view.cacheDisplay(in: view.bounds, to: rep)
        var count = 0
        for x in 0..<rep.pixelsWide {
            for y in 0..<rep.pixelsHigh {
                guard let seen = rep.colorAt(x: x, y: y)?.usingColorSpace(.sRGB) else { continue }
                if seen.redComponent - max(seen.greenComponent, seen.blueComponent) > 0.15 { count += 1 }
            }
        }
        return count
    }

    /// The scroll view with the most in it: a page's list, not the empty panel beside it.
    var mainScroll: NSScrollView? {
        views(of: NSScrollView.self).max { ($0.documentView?.frame.height ?? 0) < ($1.documentView?.frame.height ?? 0) }
    }
}

private final class Flag: @unchecked Sendable { var isSet = false }

/// A sideways row that fades and has its buttons, told by the page to go to a chip, as Explore's are.
private struct ChipRowProbe: View {
    var body: some View {
        ScrollViewReader { proxy in
            ScrollView(.horizontal) {
                HStack(spacing: 0) {
                    ForEach(0..<40, id: \.self) { Text("Chip \($0)").frame(width: 80).id($0) }
                }
            }
            .fadingEdges()
            .onAppear { DispatchQueue.main.async { proxy.scrollTo(30, anchor: .center) } }
        }
    }
}

private final class Seen<Value>: @unchecked Sendable { var values: [Value] = [] }

@MainActor
private func changes(_ read: () -> Void, when act: () -> Void) -> Bool {
    let flag = Flag()
    withObservationTracking(read) { flag.isSet = true }
    act()
    return flag.isSet
}

@MainActor
@Suite("A panel's layout", .serialized)
struct CardPanelLayoutTests {
    @Test("At the smallest window the panel starts narrower and the list keeps its room; in a large one it is its usual width")
    func smallWindow() {
        let panel = SidePanelWidth.cardPanel
        let smallest: CGFloat = 863
        let shown = panel.resolve(panel.ideal, available: smallest)
        #expect(shown < panel.ideal)
        #expect(smallest - shown >= panel.othersMin)
        let title = ExploreLayout(width: smallest - shown - 13, kind: .cards).title
        #expect(title.upperBound - title.lowerBound > 160, "a question's name can be read beside the panel")
        #expect(panel.resolve(panel.ideal, available: 1500) == panel.ideal)
    }

    @Test("The panel's main button keeps its whole width, however little room the row is given")
    func revealNeverCut() {
        let squeezed = NSHostingController(rootView: RevealRow {}).sizeThatFits(in: CGSize(width: 60, height: 80)).width
        let whole = NSHostingController(rootView: RevealRow {}.fixedSize()).sizeThatFits(in: CGSize(width: 2000, height: 80)).width
        #expect(whole > 150)
        #expect(squeezed >= whole, "the row is not squeezed below its button and key hint")
    }

    @Test("A page swap takes the old page away at once, even inside an animation")
    func pageSwap() {
        let state = SwapState()
        let gone = Seen<String>()
        let hosted = Hosted(SwapHost(state: state, gone: gone))
        withAnimation(.linear(duration: 30)) { state.key = "new" }
        hosted.settle()
        #expect(gone.values == ["old"], "a page still leaving is drawn with the new one")
    }
}

@Observable @MainActor
private final class SwapState {
    var key = "old"
}

private struct KeyboardHolders: View {
    let app: AppModel
    let state: SwapState
    let told: Seen<String>

    var body: some View {
        if state.key == "old" {
            VStack {
                SearchWell(text: .constant(""), focusPending: .constant(false), focusChanged: { told.values.append("search \($0)") })
                CompanyFilter(app: app, selection: .constant(nil), openChanged: { told.values.append("company \($0)") })
            }
        }
    }
}

private struct SwapHost: View {
    let state: SwapState
    let gone: Seen<String>

    var body: some View {
        PageSwap(key: state.key) { SwapPage(name: state.key, gone: gone) }
            .animation(.linear(duration: 30), value: state.key)
    }
}

private struct SwapPage: View {
    let name: String
    let gone: Seen<String>
    var body: some View { Text(name).onDisappear { gone.values.append(name) } }
}

@MainActor
@Suite("Folds and the open card")
struct CardFoldTests {
    @Test("A section holding the open card is open, whatever was folded, and that stores nothing")
    func holdsCard() {
        var folding = ListFolding(remembered: ListFolds(), all: nil)
        folding.set("/B", open: false, rule: false)
        folding.set("/B", open: false, rule: true)
        #expect(!folding.isOpen("/B", rule: false))
        let stored = folding
        #expect(folding.isOpen("/B", rule: false, holdsCard: true))
        #expect(folding == stored)

        folding.foldAll(open: false)
        #expect(!folding.isOpen("/B", rule: true))
        #expect(folding.isOpen("/B", rule: true, holdsCard: true), "Collapse all doesn't hide the card you stepped to")
        #expect(folding.allOpen(["/B"], rule: { _ in false }, holdsCard: { _ in true }))
        #expect(!folding.allOpen(["/B", "/C"], rule: { _ in false }, holdsCard: { $0 == "/B" }))
    }
}

@MainActor
@Suite("Explore's rows and the open card", .serialized)
struct CardTableTests {
    @Test("When something else chooses a track the row goes to its chip; with none it goes back to All")
    func chipTarget() {
        #expect(TrackChips.reveal(track: "c-cpp").id == "c-cpp")
        #expect(TrackChips.reveal(track: "c-cpp").anchor == .center)
        #expect(TrackChips.reveal(track: nil).id == "all")
        #expect(TrackChips.reveal(track: nil).anchor == .leading)
    }

    @Test("A double-click acts once, so a row can't undo itself and the page it opened doesn't take the second click")
    func doubleClickActsOnce() throws {
        func mouse(clicks: Int) -> NSEvent? {
            NSEvent.mouseEvent(with: .leftMouseUp, location: .zero, modifierFlags: [], timestamp: 0, windowNumber: 0, context: nil,
                               eventNumber: 0, clickCount: clicks, pressure: 1)
        }
        var picked = false
        for clicks in 1...2 { RowClick.onFirst(of: mouse(clicks: clicks)) { picked.toggle() } }
        #expect(picked, "picked by the first click and not unpicked by the second")
        var pressed = 0
        RowClick.onFirst(of: nil) { pressed += 1 }
        #expect(pressed == 1, "a press from the keyboard has no click count and always acts")
    }

    @Test("A row acts on the first click of a double-click and not on the second; a key press is never asked its click count")
    func secondClick() throws {
        func mouse(clicks: Int) -> NSEvent? {
            NSEvent.mouseEvent(with: .leftMouseUp, location: .zero, modifierFlags: [], timestamp: 0, windowNumber: 0, context: nil,
                               eventNumber: 0, clickCount: clicks, pressure: 1)
        }
        let key = NSEvent.keyEvent(with: .keyDown, location: .zero, modifierFlags: [], timestamp: 0, windowNumber: 0, context: nil,
                                   characters: "\r", charactersIgnoringModifiers: "\r", isARepeat: false, keyCode: 36)
        #expect(!RowClick.isSecond(of: nil))
        #expect(!RowClick.isSecond(of: key), "asking a key press for its click count would crash")
        #expect(!RowClick.isSecond(of: mouse(clicks: 1)))
        #expect(RowClick.isSecond(of: mouse(clicks: 2)))
        #expect(RowClick.isSecond(of: mouse(clicks: 3)))

        let controller = ExploreTableController()
        controller.load = { $0.map(ExploreTableTests.row) }
        let opened = Seen<Int>()
        controller.open = { opened.values.append($0.rid) }
        controller.show(ids: [1, 2, 3], resetScroll: true)
        controller.rowClicked(1, event: mouse(clicks: 1))
        controller.rowClicked(1, event: mouse(clicks: 2))
        #expect(opened.values == [2], "the second click would shut the row the first one opened")
        controller.rowClicked(2, event: key)
        #expect(opened.values == [2, 3])
    }

    @Test("With a card open, a right-click offers the row's menu and lights only the open row")
    func oneRowLit() {
        let controller = ExploreTableController()
        controller.load = { $0.map(ExploreTableTests.row) }
        let offered = Seen<Int>()
        controller.menuForRow = { offered.values.append($0.rid); return NSMenu() }
        controller.show(ids: [1, 2, 3], resetScroll: true)
        controller.setCurrent(1)
        #expect(controller.table.selectedRow == 0)
        #expect(controller.table.menuForRow(1) != nil)
        #expect(offered.values == [2])
        #expect(controller.table.selectedRow == 0, "the row under the menu must not light up beside the open one")

        controller.setCurrent(nil)
        _ = controller.table.menuForRow(2)
        #expect(controller.table.selectedRow == 2, "with no card open the row under the menu is the selected one")
    }
}

@MainActor
@Suite("Cards on screen", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct CardPanelScreenTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    /// The first `limit` questions of `category`, or every one of them when `limit` is nil.
    private func questions(_ app: AppModel, in category: String, limit: Int?) throws -> [String] {
        var query = CatalogRepository.ExploreQuery()
        query.category = category
        query.limit = limit
        let repo = try #require(app.repo)
        let found = repo.questionIDs(rids: repo.exploreIDs(query))
        try #require(limit.map { found.count == $0 } ?? !found.isEmpty)
        return found
    }

    @Test("Every move of the open card is seen by what draws it, and a page saving a choice is not")
    func observed() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 3)
        app.go(.explore)
        let read = { _ = app.openCardID }
        #expect(changes(read) { app.showCard(cards[0], among: cards, title: nil) })
        #expect(changes(read) { app.stepCard(by: 1) })
        #expect(changes(read) { app.closeCard() })
        app.showCard(cards[0], among: cards, title: nil)
        #expect(!changes(read) { app.setMemo("tab", "questions") }, "a tab saved in the memo must not redraw the page")
        #expect(changes({ _ = app.openCardDeck }) { app.settleOpenCard(among: [cards[2], cards[0]], title: nil) }, "a new order moves the position beside the arrows")

        app.open(.company("amazon"), in: .companies)
        #expect(changes(read) { app.back() }, "Back to a page with a card open")
        #expect(app.openCardID == cards[0])
    }

    @Test("A card opened on the model reaches the panel on screen, and so does closing it")
    func reachesTheScreen() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        app.go(.explore)
        let moved = Seen<String?>()
        let hosted = Hosted(CardPanelSplit(app: app, changed: { moved.values.append($0) }) { Color.clear })
        #expect(moved.values == [nil])
        app.showCard(cards[0], among: cards, title: nil)
        hosted.settle()
        #expect(moved.values == [nil, cards[0]])
        app.stepCard(by: 1)
        hosted.settle()
        #expect(moved.values.last == cards[1])
        app.closeCard()
        hosted.settle()
        #expect(moved.values.last == .some(nil))
    }

    @Test("A card from search on another list is a move, and Back and Forward find both lists")
    func backFindsTheList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let card = try questions(app, in: "fundamentals", limit: 1)[0]
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "dsa")
        explore.level = 2
        explore.search = "array"
        let left = explore.choices

        app.openQuestion(card)
        #expect(explore.category == "fundamentals" && app.openCardID == card && explore.search.isEmpty)
        #expect(app.canGoBack, "the list you left is a place to go back to")
        app.back()
        #expect(explore.choices.isSameList(as: left) && app.openCardID == nil)
        app.forward()
        #expect(explore.category == "fundamentals" && app.openCardID == card)
        #expect(explore.listedIDs().contains(card), "the card has its row: the table is on the card's own list")
        app.back()
        #expect(explore.choices.isSameList(as: left))
    }

    @Test("From a question over Explore's list, Back twice lands on the list you left")
    func backThroughAQuestion() async throws {
        let (app, temp) = try await app()
        _ = temp
        let card = try questions(app, in: "fundamentals", limit: 1)[0]
        let code = try questions(app, in: "dsa", limit: 1)[0]
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "dsa")
        explore.level = 2
        let left = explore.choices
        app.openQuestion(code)
        app.openQuestion(card)
        app.back()
        #expect(app.path.last == .question(code))
        app.back()
        #expect(app.path.isEmpty && app.section == .explore)
        #expect(explore.choices.isSameList(as: left))
    }

    @Test("A card opened from outside Explore leaves Explore's list as it was, for Back and for a second Back")
    func outsideExplore() async throws {
        let (app, temp) = try await app()
        _ = temp
        let card = try questions(app, in: "fundamentals", limit: 1)[0]
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "dsa")
        explore.level = 3
        let left = explore.choices
        app.go(.companies)
        app.open(.company("amazon"))
        app.openQuestion(card)
        #expect(explore.category == "fundamentals")
        app.back()
        #expect(app.path == [.company("amazon")] && explore.choices.isSameList(as: left))
        app.forward()
        #expect(explore.category == "fundamentals" && app.openCardID == card)
        app.back()
        #expect(explore.choices.isSameList(as: left))
    }

    @Test("Going back past a page outside Explore doesn't undo what you chose in Explore since")
    func keepsLaterChoices() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.lists)
        app.open(.list(app.createList(named: "Mine")))
        app.show(.explore)
        explore.show(category: "dsa")
        explore.level = 3
        app.back()
        #expect(explore.level == 3)
    }

    @Test("A card already listed just opens: no move, and the filters stay")
    func listedIsNoMove() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "fundamentals")
        explore.track = try #require(explore.tracks.first?.id)
        let card = try #require(explore.listedIDs().first)
        let (trail, choices) = (app.trail, explore.choices)
        app.openQuestion(card)
        #expect(app.openCardID == card && app.trail == trail && explore.choices.isSameList(as: choices))
    }

    @Test("A menu's Open on the open row leaves it open; a click closes it")
    func menuOpens() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        app.go(.explore)
        app.openRow(cards[0], among: cards, title: nil)
        app.openRow(cards[0], among: cards, title: nil, toggles: false)
        #expect(app.openCardID == cards[0])
        let mine = app.createList(named: "Mine")
        app.open(.list(mine), in: .lists)
        app.openListRow(cards[1], listID: mine, among: cards, title: "Mine")
        app.openListRow(cards[1], listID: mine, among: cards, title: "Mine", toggles: false)
        #expect(app.openCardID == cards[1])
        app.openListRow(cards[1], listID: mine, among: cards, title: "Mine")
        #expect(app.openCardID == nil)
    }

    @Test("A row that has gone closes its card; one still listed steps through the new order")
    func settling() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 3)
        app.open(.list(app.createList(named: "Mine")), in: .lists)
        app.showCard(cards[1], among: cards, title: "Mine")
        app.settleOpenCard(among: [cards[2], cards[1]], title: "Mine")
        #expect(app.openCardID == cards[1] && app.deck(for: cards[1]).ids == [cards[2], cards[1]])
        app.settleOpenCard(among: [cards[2]], title: "Mine")
        #expect(app.openCardID == nil && app.memo(QuestionDeck.memoKey) == nil)
    }

    @Test("Taking the open card's row off your list closes the panel on screen")
    func removedRow() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        let mine = app.createList(named: "Mine")
        for card in cards { app.addToMyList(mine, question: card) }
        app.open(.list(mine), in: .lists)
        let hosted = Hosted(ListDetailView(app: app, id: mine))
        app.openListRow(cards[0], listID: mine, among: cards, title: "Mine")
        hosted.settle()
        #expect(app.openCardID == cards[0], "a row still there keeps its card")
        app.removeFromMyList(mine, question: cards[0])
        hosted.settle()
        #expect(app.openCardID == nil)
    }

    @Test("Flag and Add to list keep their whole width, and the row fits the narrowest panel with the longest position")
    func topRowFits() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "fundamentals")
        // Every card in Fundamentals, not just the subject Explore shows, so the last card's position is the longest one.
        // However many the catalog holds, it is three digits each side.
        let cards = try questions(app, in: "fundamentals", limit: nil)
        try #require(cards.count >= 100)
        let last = try #require(cards.last)
        app.showCard(last, among: cards, title: nil)
        let subject = try #require(app.flagSubject(last))
        func width(_ view: some View, offered: CGFloat) -> CGFloat {
            NSHostingController(rootView: view).sizeThatFits(in: CGSize(width: offered, height: 60)).width
        }
        let flag = width(QuestionFlagButton(app: app, subject: subject).fixedSize(), offered: 2000)
        let add = width(AddToListMenu(app: app, id: last).fixedSize(), offered: 2000)
        let row = CardPanelTopRow(app: app, id: last, subject: subject)
        #expect(flag > 40 && add > 40)
        #expect(width(row, offered: 40) >= flag + add, "Flag and Add to list don't give way, however little room there is")
        let narrowest = SidePanelWidth.cardPanel.min
        #expect(width(row.fixedSize(), offered: 2000) <= narrowest, "the whole of \"\(cards.count) of \(cards.count)\" fits beside them")
        app.showCard(last, among: cards + cards + cards, title: nil)
        #expect(width(row, offered: narrowest) <= narrowest, "a longer position gives way to them")
    }

    @Test("A card and a story have no room to offer: Open is the way in, and only a question with rooms has Practice")
    func menuHasNoRooms() async throws {
        let (app, temp) = try await app()
        _ = temp
        let card = try questions(app, in: "fundamentals", limit: 1)[0]
        let story = try questions(app, in: "behavioural", limit: 1)[0]
        let code = try #require(try questions(app, in: "dsa", limit: 30).first { app.entry($0)?.supports(.practice) == true })
        func titles(_ id: String) throws -> [String?] {
            try app.questionMenu(id: id, entry: #require(app.entry(id)), open: {}).map(\.title)
        }
        for id in [card, story] {
            let offered = try titles(id)
            #expect(offered.contains("Open") && offered.contains("Add to list"))
            #expect(!offered.contains("Practice") && !offered.contains("Learn") && !offered.contains("Interview"))
        }
        #expect(try titles(code).contains("Practice"))
    }

    @Test("A mark that takes a row off a filtered list takes it out of the panel's order; Review holds still")
    func markedRowLeavesTheOrder() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "fundamentals")
        explore.status = .unmarked
        let listed = explore.listedIDs()
        try #require(listed.count > 3)
        func mark(_ grade: CardMark, _ id: String) {
            let panel = CardPanelModel()
            panel.show(id, rooms: app.rooms)
            panel.toggleReveal()
            app.markCard(grade, in: panel)
            explore.refreshIfNeeded()
        }

        app.showCard(listed[0], among: listed, title: explore.categoryName)
        mark(.not, listed[0])
        let now = explore.listedIDs()
        #expect(!now.contains(listed[0]) && app.openCardID == listed[1])
        #expect(app.deck(for: listed[1]).ids == now, "the position counts the rows on screen")
        app.stepCard(by: -1)
        #expect(app.openCardID == listed[1], "there is no row above the first one to step to")

        app.closeCard()
        app.rooms.mark(.partly, card: listed[1])
        app.rooms.mark(.not, card: listed[2])
        explore.refreshIfNeeded()
        explore.status = .any
        explore.track = ExploreModel.reviewTrack
        let review = explore.listedIDs()
        try #require(review.count == 3)
        app.showCard(review[0], among: review, title: explore.categoryName)
        mark(.knew, review[0])
        #expect(app.openCardID == review[1])
        #expect(app.deck(for: review[1]).ids == review, "Review doesn't reorder while you mark")
    }

    @Test("On the Goal page's rows the open card's row stays in sight as the panel steps")
    func goalRowInSight() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 60)
        let list = app.createList(named: "Goal")
        for card in cards { app.addToMyList(list, question: card) }
        app.setGoal(title: "Onsite", list: list)
        app.go(.lists)
        app.open(.list(list))
        let goal = try #require(app.progress.goal)
        let hosted = Hosted(GoalPage(app: app, goal: goal))
        app.openRow(cards[0], among: cards, title: "Onsite")
        hosted.settle()
        let scroll = try #require(hosted.mainScroll)
        #expect(scroll.contentView.bounds.origin.y == 0, "a row just clicked is in sight already")
        // A step per key press, each drawn before the next, as a person steps: 55 steps in one go left one scroll for the page to
        // make, and in a whole run it was sometimes lost before the far row was laid out.
        for _ in 0..<55 {
            app.stepCard(by: 1)
            hosted.settle()
        }
        #expect(app.openCardID == cards[55])
        // The page's scroll view is looked up each time: while the lazy rows are still being made, the card panel's can be the
        // taller one for a moment.
        try await hosted.settle(until: "the lit row is far down the list") { (hosted.mainScroll?.contentView.bounds.origin.y ?? 0) > 1000 }
    }

    @Test("Closing the panel leaves open the sections the card stepped into")
    func closingKeepsSections() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 4)
        let mine = app.createList(named: "Mine", sections: [("First", Array(cards[0..<2])), ("Second", Array(cards[2..<4]))])
        app.open(.list(mine), in: .lists)
        let hosted = Hosted(ListDetailView(app: app, id: mine))
        func height() throws -> CGFloat { try #require(hosted.mainScroll?.documentView?.frame.height) }
        let folded = try height()
        app.openListRow(cards[2], listID: mine, among: cards, title: "Mine")
        hosted.settle()
        let stepped = try height()
        #expect(stepped > folded, "stepping into a folded section opens it")
        app.closeCard()
        hosted.settle()
        #expect(try height() == stepped, "the row you were on stays where it is")
    }

    /// `flat`: a list with no sections, whose rows are numbered. The number's column must not move a row either.
    @Test("Opening a card moves no row, at any width, with and without a goal's tiles, with and without sections",
          arguments: [863, 1100, 1500] as [CGFloat], [false, true])
    func openingMovesNoRow(width: CGFloat, flat: Bool) async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 40)
        var others: [String] = []
        for category in ["dsa", "system-design", "sql", "behavioural"] { others += try questions(app, in: category, limit: 1) }
        let name = "A combined list with a fairly long name"
        let mine = flat ? app.createList(named: name) : app.createList(named: name, sections: [("First", others + cards)])
        // One run of several kinds, as a list of yours could hold before a question added on its own went under its category's heading.
        if flat, let index = app.progress.myLists.firstIndex(where: { $0.id == mine }) { app.progress.myLists[index].items = (others + cards).map { .init(id: $0) } }
        app.open(.list(mine), in: .lists)

        for isGoal in [false, true] {
            // The Goal page draws the goal's heading and a tile for each of its five kinds where the list has its header.
            if isGoal { app.setGoal(title: "Onsite", list: mine) }
            let goal = app.progress.goal
            let hosted = isGoal ? Hosted(GoalPage(app: app, goal: try #require(goal)), width: width) : Hosted(ListDetailView(app: app, id: mine), width: width)
            func height() throws -> CGFloat { try #require(hosted.mainScroll?.documentView?.frame.height) }
            // The rows are in a lazy stack, whose height is an estimate until they have been made: make the ones on screen before measuring.
            app.openListRow(cards[0], listID: mine, among: cards, title: "Mine")
            hosted.settle()
            app.closeCard()
            hosted.settle()
            let shut = try height()
            #expect(shut > 700, "taller than the window, so its height is the page's own")
            app.openListRow(cards[0], listID: mine, among: cards, title: "Mine")
            hosted.settle()
            #expect(app.openCardID == cards[0])
            #expect(try height() == shut, "every row stays under the pointer")
            app.closeCard()
            hosted.settle()
            #expect(try height() == shut)
        }
    }

    @Test("Random on cards opens one in the panel, on stories one on its page, and leans to what isn't done")
    func randomFromTheList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 3)
        app.go(.explore)
        let opened = app.openRandomListed(ids: cards, title: "Fundamentals") { $0.first }
        #expect(opened == cards[0] && app.openCardID == cards[0] && app.path.isEmpty)
        #expect(app.openRandomListed(ids: cards, title: "Fundamentals") { _ in nil } == nil, "nothing listed, nothing opens")
        app.closeCard()

        let stories = try questions(app, in: "behavioural", limit: 2)
        #expect(app.openRandomListed(ids: stories, title: "Behavioural") { $0.last } == stories[1])
        #expect(app.path.last == .story(stories[1]))
    }

    @Test("A row with a button for more can still be sent to a chip by the page")
    func arrowsLeaveScrollingToAChipAlone() async throws {
        let hosted = Hosted(ChipRowProbe(), width: 400, height: 80)
        try await hosted.settle(until: "the chip asked for is in view") {
            (hosted.views(of: NSScrollView.self).first?.contentView.bounds.minX ?? 0) > 400
        }
    }

    @Test("Explore has its search box at every width, once", arguments: [860, 1000, 1100, 1300] as [CGFloat], ["dsa", "system-design", "fundamentals"])
    func searchAtEveryWidth(width: CGFloat, category: String) async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        explore.show(category: category)
        let hosted = Hosted(ExploreScreen(app: app, model: explore), width: width)
        hosted.settle()
        #expect(hosted.views(of: NSTextField.self).filter(\.isEditable).count == 1, "the prompt is the app's own text, so the page's one field is the search")
    }

    @Test("At the smallest window a card open beside Fundamentals takes the column's place, and closing it brings the column back")
    func columnGivesWayToACard() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "fundamentals")
        let hosted = Hosted(ExploreScreen(app: app, model: explore), width: 864, height: 732)
        let column = ExploreLayout.subjectColumnWidth(content: 864 - 2 * Metrics.pageMargin, kind: .cards)
        // The column scrolls on its own, as wide as it is drawn.
        func hasColumn() -> Bool { hosted.views(of: NSScrollView.self).contains { abs($0.frame.width - column) < 1 } }
        hosted.settle()
        #expect(hasColumn(), "the column is there with no card")
        let card = try #require(explore.listedIDs().first)
        app.showCard(card, among: explore.listedIDs(), title: explore.categoryName)
        hosted.settle()
        #expect(!hasColumn(), "beside a card the table keeps the room")
        #expect(hosted.views(of: NSTextField.self).filter(\.isEditable).count == 2, "the search, and the card's own \"Your answer\" box: the column's field is gone")
        app.closeCard()
        hosted.settle()
        #expect(hasColumn())
    }

    @Test("A search field or a company picker taken off the page says it no longer has the keyboard")
    func takenOffThePage() async throws {
        let (app, temp) = try await app()
        _ = temp
        let state = SwapState()
        let told = Seen<String>()
        let hosted = Hosted(KeyboardHolders(app: app, state: state, told: told))
        #expect(told.values.isEmpty)
        state.key = "gone"
        hosted.settle()
        #expect(told.values.sorted() == ["company false", "search false"], "the panel's keys would stay off for good")
    }

    @Test("Delete on a saved story stands out from the quiet button beside it")
    func storyDeleteStandsOut() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let story = try questions(app, in: "behavioural", limit: 1)[0]
        app.go(.explore)
        app.openQuestion(story)
        let hosted = Hosted(StoryPage(app: app, id: story), height: 1000)
        try await eventually { app.rooms.story?.id == story }
        hosted.settle()
        #expect(hosted.redPixels == 0, "no story yet, so no Delete")
        #expect(app.rooms.saveNewStory(title: "The migration", situation: "A move", action: "I led it", result: "It worked"))
        hosted.settle()
        #expect(hosted.redPixels > 40, "a grey button would draw none")
    }

    @Test("A story's form stops at the reading width of a question's text, however wide the window")
    func storyReadingWidth() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let story = try questions(app, in: "behavioural", limit: 1)[0]
        app.go(.explore)
        app.openQuestion(story)
        let hosted = Hosted(StoryPage(app: app, id: story), width: 2000, height: 900)
        try await eventually { app.rooms.story?.id == story }
        hosted.settle()
        let boxes = hosted.views(of: NSTextField.self).filter { $0.isEditable && $0.frame.height > 30 }
        try #require(boxes.count == 3, "the three parts of a story, not its one-line title")
        #expect(boxes.allSatisfy { $0.frame.width <= 780 })
        #expect(boxes.allSatisfy { $0.frame.width > 500 }, "they still use the column")
    }

    @Test("A room covers the library under a key of its own, so the window changes over at once, and leaving gives the library back")
    func windowScreens() async throws {
        let (app, temp) = try await app()
        _ = temp
        #expect(app.windowScreen.key == "library")
        let design = try questions(app, in: "system-design", limit: 1)[0]
        try await eventually { app.systemDesign.listing(design) != nil }
        app.openSystemDesign(design)
        #expect(app.windowScreen.key == "system-design")
        app.systemDesignPractice = nil
        #expect(app.windowScreen.key == "library")
    }

    @Test("Clearing the goal on the Goal page closes its card, so the next goal doesn't bring it back")
    func clearingTheGoal() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        let list = app.createList(named: "Goal")
        for card in cards { app.addToMyList(list, question: card) }
        app.setGoal(title: "Onsite", list: list)
        app.goToGoal()
        app.openRow(cards[0], among: cards, title: "Onsite")
        #expect(app.openCardID == cards[0])
        app.clearGoal()
        #expect(app.openCardID == nil && app.section == .home)
        app.setGoal(title: "Again", list: list)
        app.goToGoal()
        #expect(app.openCardID == nil)
    }

    @Test("Cmd-K shows no difficulty on a card or a story, in results or in recents, as lists don't", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func noDifficultyOnCards() async throws {
        let (app, temp) = try await app()
        _ = temp
        let card = try #require(try questions(app, in: "fundamentals", limit: 1).first)
        let story = try #require(try questions(app, in: "behavioural", limit: 1).first)
        let code = try #require(app.allEntries(limit: 8_000).first { $0.domain != "behavioural" && $0.domain != "fundamentals" })
        app.recentPlaces = RecentPlaces(targets: [.question(card), .question(story), .question(code.id)])
        let recents = Dictionary(app.recentHits().map { ($0.target, $0) }, uniquingKeysWith: { first, _ in first })
        #expect(recents[.question(card)]?.difficulty == nil)
        #expect(recents[.question(story)]?.difficulty == nil)
        #expect(recents[.question(code.id)]?.difficulty == code.difficulty, "a row with a difficulty keeps it")

        app.openSearch()
        let box = try #require(app.searchBox)
        box.text = try #require(app.entry(card)?.title)
        try await eventually { box.hits.contains { $0.target == .question(card) } }
        #expect(box.hits.first { $0.target == .question(card) }?.difficulty == nil)
    }

    @Test("Cmd-K's field takes the keyboard from a page's search behind it, so what is typed goes to Cmd-K")
    func searchTakesTheKeyboard() async throws {
        let (app, temp) = try await app()
        _ = temp
        @MainActor final class Behind { var text = "" }
        struct Page: View {
            let app: AppModel
            let behind: Behind
            @State private var pending = true
            var body: some View {
                ZStack {
                    SearchWell(text: Binding(get: { behind.text }, set: { behind.text = $0 }), focusPending: $pending).frame(width: 300)
                    if let box = app.searchBox { SearchBox(app: app, model: box) }
                }
            }
        }
        let behind = Behind()
        let hosted = Hosted(Page(app: app, behind: behind))
        let window = try #require(hosted.view.window)
        try await eventually { window.firstResponder is NSTextView }
        // The window's field editor is one text view for every field; whose it is shows in its delegate.
        let page = (window.firstResponder as? NSTextView)?.delegate as AnyObject?
        app.openSearch()
        let box = try #require(app.searchBox)
        try await hosted.settle(until: "Cmd-K's field has the keyboard") {
            guard let field = window.firstResponder as? NSTextView else { return false }
            return (field.delegate as AnyObject?) !== page
        }
        let editor = try #require(window.firstResponder as? NSTextView, "a field has the keyboard")
        editor.insertText("two sum", replacementRange: NSRange(location: NSNotFound, length: 0))
        hosted.settle()
        #expect(box.text == "two sum")
        #expect(behind.text.isEmpty, "nothing typed reaches the page behind")
    }

    @Test("Cmd-K's recents leave out both the page on screen and the card open beside it")
    func recents() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        let mine = app.createList(named: "Mine")
        let other = app.createList(named: "Other")
        app.recentPlaces = RecentPlaces(targets: [.question(cards[0]), .list(mine), .list(other)])
        app.open(.list(mine), in: .lists)
        app.setMemo(AppModel.openCardKey, cards[0])
        let offered = app.recentHits().map(\.target)
        #expect(!offered.contains(.question(cards[0])) && !offered.contains(.list(mine)))
        #expect(offered.contains(.list(other)))
    }
}
