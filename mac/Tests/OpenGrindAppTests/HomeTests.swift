import AppKit
import Foundation
import OpenGrindDossier
import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// What a goal's page and a company's tiles count and say.
@Suite("Home numbers and words")
struct HomeNumbersTests {
    @Test func aCardSaysNothingAboutDoneUntilSomethingIs() {
        #expect(HomeProgress.doneWords(0) == nil)
        #expect(HomeProgress.doneWords(1_200) == "1,200 done")
    }

    @Test func theGoalsCompanyLinkSaysTheRoleAtTheCompany() {
        #expect(HomeProgress.companyLink(role: "Software engineer", company: "Amazon") == "Software engineer at Amazon")
        #expect(HomeProgress.companyLink(role: nil, company: "Amazon") == "Amazon", "no role, just the company")
        #expect(HomeProgress.companyLink(role: "  ", company: "Amazon") == "Amazon")
    }

    @Test func tilesShareARowWhenTheyFitAndWrapWhenTheyDoNot() {
        #expect(HomeProgress.tileColumns(tiles: 4, width: 1700) == 4, "never more columns than tiles")
        #expect(HomeProgress.tileColumns(tiles: 7, width: 1700) == 7)
        #expect(HomeProgress.tileColumns(tiles: 7, width: 760) == 4, "two even rows, not six and one")
        #expect(HomeProgress.tileColumns(tiles: 7, width: 100) == 1, "at least one")
    }

    @Test func homesListsGoUnderTheQuestionsOnlyInASmallWindow() {
        let smallest = HomeLayout(width: 1100 - 236 - 2 * Metrics.pageMargin)
        #expect(smallest.isStacked && smallest.companyWidth == 236)
        let usual = HomeLayout(width: 1440 - 236 - 2 * Metrics.pageMargin)
        #expect(!usual.isStacked && usual.rail == 328 && usual.gap == 56 && usual.companyWidth == 236)
        let wide = HomeLayout(width: 1920 - 236 - 2 * Metrics.pageMargin)
        #expect(wide.rail == 340 && wide.gap == 84 && wide.companyWidth == 330)
        #expect(HomeLayout(width: 960).companyWidth < 236, "a tighter row keeps its name's room")
    }

    @Test func aCardStaysWholeInsideThePanel() {
        let room = CGSize(width: 800, height: 600), card = CGSize(width: 300, height: 200)
        func origin(_ control: CGRect, _ edge: HorizontalEdge = .leading) -> CGPoint { CardPopoverPlace.origin(card: card, control: control, edge: edge, gap: 8, in: room) }
        #expect(origin(CGRect(x: 40, y: 50, width: 80, height: 20)) == CGPoint(x: 40, y: 78), "under its control")
        #expect(origin(CGRect(x: 640, y: 50, width: 100, height: 20), .trailing) == CGPoint(x: 440, y: 78), "ending where it ends")
        #expect(origin(CGRect(x: 40, y: 560, width: 80, height: 20)) == CGPoint(x: 40, y: 352), "over it, with no room under it")
        #expect(origin(CGRect(x: 700, y: 50, width: 80, height: 20)).x == 490, "never past the panel's edge")
    }

    @Test func everyKindOfWorkFitsOneRowAtTheSmallestWindow() {
        let smallest: CGFloat = 864 - 2 * Metrics.pageMargin
        for tiles in 2...7 { #expect(HomeProgress.tileColumns(tiles: tiles, width: smallest) == tiles, "\(tiles) tiles") }
        #expect(HomeProgress.tilesAreCompact(tiles: 5, width: smallest), "five tiles take the short shape, so the header stays short")
        #expect(!HomeProgress.tilesAreCompact(tiles: 4, width: smallest), "four have room for a name and a count on one line")
        #expect(!HomeProgress.tilesAreCompact(tiles: 5, width: 1700))
        #expect(HomeProgress.tilesAreCompact(columns: 4, width: 448), "beside an open card a row keeps its four tiles, in their short shape")
        #expect(!HomeProgress.tilesAreCompact(columns: 4, width: 811))
        #expect(HomeProgress.tilesAreCompact(columns: 0, width: 811) == HomeProgress.tilesAreCompact(columns: 1, width: 811), "never divides by nothing")
    }

    @Test func oneKindOfWorkHasNoTilesAndTwoHave() {
        let facts = WorkFacts(history: [], marks: [:], stories: [:], cards: [:])
        let one = WorkTally(ids: ["a", "b"], kind: { _ in .coding }, facts: facts)
        let two = WorkTally(ids: ["a", "b"], kind: { $0 == "a" ? .coding : .sql }, facts: facts)
        #expect(!HomeProgress.showsKindTiles(one) && !HomeProgress.showsKindTiles(WorkTally()))
        #expect(HomeProgress.showsKindTiles(two))
    }

    @Test func aFractionNeverPassesAWholeOrDividesByNothing() {
        #expect(HomeProgress.fraction(0, of: 0) == 0)
        #expect(HomeProgress.fraction(5, of: 4) == 1)
        #expect(HomeProgress.fraction(1, of: 4) == 0.25)
    }
}

@MainActor
@Suite("What Home reads", .serialized)
struct HomeDataAppTests {
    @Test("A tab shows ten of its round's questions and the round's whole count, and its short lists are in the catalog",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func rounds() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        for round in HomeFile.shared.rounds where round.shows != .none {
            let data = HomeData.read(app, round: round)
            #expect(data.isRead && data.round == round.id)
            #expect(data.rows.count == min(10, data.total) && Set(data.rows.map(\.id)).count == data.rows.count, "\(round.name): \(data.rows.count) of \(data.total)")
            #expect(round.lists.allSatisfy { app.list($0) != nil }, "\(round.name)")
        }
    }

    @Test("Random question opens one of the round, Another takes its place, and Back is still Home's tab",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func random() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        let design = try #require(HomeFile.shared.round("system-design"))
        app.go(.home)
        app.setMemo("round", design.id)
        app.openRandomQuestion(of: design)
        let first = try #require(app.path.last?.answeredQuestion)
        #expect(app.randomRound?.id == design.id)
        app.openAnotherRandomQuestion()
        let second = try #require(app.path.last?.answeredQuestion)
        #expect(second != first && app.path.count == 1 && app.randomRound?.id == design.id)
        app.back()
        #expect(app.section == .home && app.path.isEmpty && app.memo("round") == design.id)
        app.openQuestion(first)
        #expect(app.randomRound == nil, "one you picked yourself offers no other")
    }

    @Test("A choice Home or Lists draws from is seen when it changes, though no view observes the page's memo")
    func aChosenTabIsSeen() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.go(.home)
        final class Seen { var changed = false }
        let seen = Seen()
        withObservationTracking { #expect(app.drawnMemo.isEmpty) } onChange: { seen.changed = true }
        app.setMemo("scrollY.home", "10")
        #expect(!seen.changed, "where the page is scrolled to redraws nothing")
        app.setMemo(HomeScreen.roundMemo, "system-design")
        #expect(seen.changed && app.drawnMemo[HomeScreen.roundMemo] == "system-design")
        app.show(.explore)
        #expect(app.drawnMemo.isEmpty, "another page's memo has none")
        app.back()
        #expect(app.drawnMemo[HomeScreen.roundMemo] == "system-design")
    }

    @Test("The first screen keeps what was chosen, and Just looking around changes nothing")
    func firstScreen() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.isOnboardingPresented = true
        #expect(app.windowScreen.key == "first-launch" && !app.isWindowFree)
        var chosen = Preparing()
        chosen.toggle("ml")
        chosen.toggle("swe")
        #expect(chosen.choices == ["swe", "ml"] && !chosen.isComplete, "in the order offered, whichever was first")
        chosen.years = "3-5"
        app.completeOnboarding(chosen)
        #expect(app.windowScreen.key == "library" && app.settings.preparing == chosen)
        app.isOnboardingPresented = true
        app.completeOnboarding()
        #expect(app.settings.preparing == chosen)
    }
}

/// The goal's list opens as any list does, with the goal's words under its name.
@MainActor
@Suite("The Goal page is its list", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct GoalPageScreenTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func questions(_ app: AppModel, in category: String, limit: Int) throws -> [String] {
        var query = CatalogRepository.ExploreQuery()
        query.category = category
        query.limit = limit
        let repo = try #require(app.repo)
        let found = repo.questionIDs(rids: repo.exploreIDs(query))
        try #require(found.count == limit)
        return found
    }

    private func goal(_ app: AppModel, sections: [(name: String, questions: [String])]) -> String {
        let id = app.createList(named: "Home sections", sections: sections)
        app.setGoal(title: "Onsite", list: id)
        app.go(.lists)
        app.open(.list(id))
        return id
    }

    private func height(_ hosted: Hosted) throws -> CGFloat { try #require(hosted.mainScroll?.documentView?.frame.height) }

    @Test("Opening the goal's page changes nothing that was saved of it, an old goal's shape included")
    func openingRewritesNothing() async throws {
        let (app, temp) = try await app()
        _ = temp
        let id = goal(app, sections: [("Coding", try questions(app, in: "dsa", limit: 3))])
        app.setGoal(title: "", list: id, date: Date().addingTimeInterval(-86_400), company: "amazon", family: "swe", band: "senior")
        let before = app.progress
        let hosted = Hosted(ListDetailView(app: app, id: id), width: 1204)
        hosted.settle()
        #expect(app.progress.goal == before.goal)
        #expect(app.progress.myLists == before.myLists)
    }

    @Test("Hide done on the goal's page takes finished questions away")
    func hideDone() async throws {
        let (app, temp) = try await app()
        _ = temp
        // Of one round, so they are all under one tab.
        let cards = Array(try questions(app, in: "fundamentals", limit: 200).filter { app.round(of: $0) == "cs-basics" }.prefix(20))
        try #require(cards.count == 20)
        let id = goal(app, sections: [("All", cards)])
        for card in cards[0..<10] { #expect(app.rooms.mark(.knew, card: card)) }
        let all = try height(Hosted(ListDetailView(app: app, id: id)))
        app.setMemo("hideDone", "1")
        let some = try height(Hosted(ListDetailView(app: app, id: id)))
        #expect(some < all - 300, "ten of twenty rows gone")
    }

    @Test("A card open under a tab steps through that tab's rows under the goal's name, and closes when another tab hides it")
    func tabNarrowsTheCards() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2), code = try questions(app, in: "dsa", limit: 3)
        let id = goal(app, sections: [("Code only", Array(code[0..<2])), ("Mixed", cards + [code[2]])])
        let round = try #require(app.round(of: cards[0]))
        app.setMemo(ListDetailView.roundMemo, round)
        app.openListRow(cards[0], listID: id, among: cards + code, title: "Somewhere else")
        let kept = Hosted(ListDetailView(app: app, id: id), width: 1200)
        kept.settle()
        #expect(app.openCardID == cards[0])
        #expect(app.deck(for: cards[0]).ids == cards)
        #expect(app.deck(for: cards[0]).title == "Onsite", "the page says what it is stepping through")

        app.setMemo(ListDetailView.roundMemo, "coding")
        let gone = Hosted(ListDetailView(app: app, id: id), width: 1200)
        gone.settle()
        #expect(app.openCardID == nil, "its row isn't on the page")
    }

    @Test("The filters are about the tab's rows: no Core only and no assessment from rows that aren't on show")
    func filtersFollowTheTab() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2), code = try questions(app, in: "dsa", limit: 40)
        let interview = try #require(code.first { app.entry($0)?.supports(.interview) == true })
        let id = goal(app, sections: [("Code", [interview]), ("Cards", cards)])
        let index = try #require(app.progress.myLists.firstIndex { $0.id == id })
        app.progress.myLists[index].groups?[0].items = [.init(id: interview, tier: .stretch)]
        let list = try #require(app.list(id))
        let coding = ListDetailView(app: app, id: id).shape(of: list)
        #expect(coding.hasTiers && coding.interviews == 1)

        app.setMemo(ListDetailView.roundMemo, try #require(app.round(of: cards[0])))
        app.setMemo("coreOnly", "1")
        app.setMemo("difficulty", "hard")
        let narrowed = ListDetailView(app: app, id: id).shape(of: list)
        #expect(!narrowed.hasTiers && narrowed.interviews == 0)
        #expect(narrowed.shown == cards, "a filter whose chip isn't there hides nothing")
    }

    @Test("Opening a card on the goal's page runs its panel beside the rows and moves none of them, and the panel starts where any list's does",
          arguments: [(863, 616), (1500, 900)] as [(CGFloat, CGFloat)])
    func panelMovesNoRow(width: CGFloat, height: CGFloat) async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 20)
        let id = goal(app, sections: [("All", cards)])
        func column(_ hosted: Hosted) throws -> NSRect {
            let rows = try #require(hosted.mainScroll)
            return rows.convert(rows.bounds, to: nil)
        }
        let hosted = Hosted(ListDetailView(app: app, id: id), width: width, height: height)
        let shut = try column(hosted)
        app.openRow(cards[0], among: cards, title: "Onsite")
        hosted.settle()
        let open = try column(hosted)
        #expect(open.minX == shut.minX && open.maxY == shut.maxY, "the rows keep their place")
        #expect(open.maxX < width - 300, "the panel has taken the side")
        #expect(height - open.maxY < Metrics.toolbarHeight, "right under the top row")
    }
}

/// Home and Lists drawn in a window and clicked: what a click chose is what the page then shows.
@Suite("Home and Lists clicked", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
@MainActor
struct HomeClickTests {
    /// A page tall enough that nothing on it is scrolled away, in a window of its own that nobody sees.
    @MainActor
    private final class Page {
        /// Takes clicks as the key window would, and stays where it is put: far off every screen.
        private final class FarWindow: NSWindow {
            override func constrainFrameRect(_ frame: NSRect, to screen: NSScreen?) -> NSRect { frame }
            override var canBecomeKey: Bool { true }
            override var isKeyWindow: Bool { true }
        }

        let window: NSWindow
        let view: NSView
        static let size = CGSize(width: 1200, height: 1500)

        init(_ page: some View) {
            view = NSHostingView(rootView: page.frame(width: Self.size.width, height: Self.size.height))
            window = FarWindow(contentRect: CGRect(origin: CGPoint(x: -20_000, y: -20_000), size: Self.size), styleMask: .borderless, backing: .buffered, defer: false)
            window.isReleasedWhenClosed = false
            window.contentView = view
            window.orderBack(nil)
        }

        func close() { window.close() }

        /// The page once two looks in a row are the same: everything it had to load or move is in place.
        func still() async throws -> Data {
            var last: Data?
            try await eventually("the page is still") {
                view.layoutSubtreeIfNeeded()
                let now = try? drawn()
                defer { last = now }
                return now != nil && now == last
            }
            return try #require(last)
        }

        func drawn() throws -> Data {
            let picture = try #require(view.bitmapImageRepForCachingDisplay(in: view.bounds))
            view.cacheDisplay(in: view.bounds, to: picture)
            return try #require(picture.representation(using: .png, properties: [:]))
        }

        /// Clicks down (or up) the page at `x` until something was chosen: a control is found where it is, not where a test says.
        func click(x: CGFloat, y ys: StrideTo<CGFloat>, until chosen: () -> Bool) async throws {
            let presses = ys.flatMap { y in [NSEvent.EventType.leftMouseDown, .leftMouseUp].map { (y, $0) } }
            var next = 0
            try await eventually("a click reached it") {
                if chosen() { return true }
                let (y, kind) = presses[next % presses.count]
                next += 1
                if let event = NSEvent.mouseEvent(
                    with: kind, location: CGPoint(x: x, y: Self.size.height - y), modifierFlags: [], timestamp: ProcessInfo.processInfo.systemUptime,
                    windowNumber: window.windowNumber, context: nil, eventNumber: 1, clickCount: 1, pressure: 1) {
                    window.sendEvent(event)
                }
                return false
            }
        }

        /// Waits until the page is drawn differently from `before`: what was chosen shows.
        func redrawn(from before: Data) async throws {
            try await eventually("the page shows what was chosen") {
                view.layoutSubtreeIfNeeded()
                return (try? drawn()).map { $0 != before } ?? false
            }
        }
    }

    private func app(_ temp: TemporaryDirectory) async throws -> AppModel {
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.launchWorkDone && app.repo != nil }
        app.settings.preparing = Preparing(choices: ["swe", "genai"], years: "6-9")
        return app
    }

    @Test("A tab of Home clicked is the tab Home shows, before a goal and after one is cleared", arguments: [false, true])
    func homesTabs(afterAGoal: Bool) async throws {
        let temp = TemporaryDirectory()
        let app = try await app(temp)
        app.go(.home)
        if afterAGoal {
            app.setGoal(on: "blind-75", title: "Blind 75", date: nil)
            app.clearGoal()
            app.go(.home)
        }
        let page = Page(HomeScreen(app: app))
        defer { page.close() }
        let first = try await page.still()
        try await page.click(x: 130, y: stride(from: 60, to: 160, by: 8)) { app.memo(HomeScreen.roundMemo) != nil }
        try await page.redrawn(from: first)
        #expect(app.path.isEmpty && app.section == .home)
    }

    @Test("See all on Lists shows the rest of the cards, and a word of Also here opens its lists")
    func listsLinks() async throws {
        let temp = TemporaryDirectory()
        let app = try await app(temp)
        for n in 1...7 { app.addToMyList(app.createList(named: "List \(n)"), question: "two-sum") }
        app.go(.lists)
        let page = Page(ListsView(app: app))
        defer { page.close() }
        var before = try await page.still()
        try await page.click(x: Page.size.width - Metrics.pageMargin - 20, y: stride(from: 90, to: 170, by: 8)) { app.memo(ListsView.allCardsMemo) != nil }
        try await page.redrawn(from: before)
        before = try await page.still()
        try await page.click(x: Metrics.pageMargin + 90, y: stride(from: Page.size.height - 8, to: 400, by: -8)) { app.memo(ListsView.foldedMemo) != nil }
        try await page.redrawn(from: before)
        #expect(app.path.isEmpty && app.listSheet == nil)
    }
}
