import AppKit
import Foundation
import OpenGrindDossier
import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// What the Goal page counts and says: a tile's last line, and the goal's questions in its list's order.
@Suite("Home numbers and words")
struct HomeNumbersTests {
    @Test func aCardSaysNothingAboutDoneUntilSomethingIs() {
        #expect(HomeProgress.doneWords(0) == nil)
        #expect(HomeProgress.doneWords(1_200) == "1,200 done")
    }

    @Test func theFilterBarGivesUpTheTrackBeforeAnyWordsAndEndsAsSmallAsItCan() {
        let steps = ListDetailView.BarStep.all
        #expect(steps.first { $0.difficulty != .track } == .init(assessment: "Assessment", difficulty: .titledMenu), "both still say what they are")
        #expect(steps.first { $0.assessment == nil }?.difficulty == .titledMenu, "the menu keeps its title longer than the button keeps its word")
        #expect(steps.first { $0.foldIcon }?.difficulty == .titledMenu, "Fold all can be its icon; a bare Any can't say it is about difficulty")
        #expect(steps.filter { $0.difficulty == .bareMenu } == [.init(assessment: nil, difficulty: .bareMenu, foldIcon: true)], "the last thing given up")
        #expect(steps.last == .init(assessment: nil, difficulty: .bareMenu, foldIcon: true))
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

    @Test func homesShortListsSitBesideTheTallFirstTileInTwoRows() {
        #expect(HomeLayout.featuredRows(6)! == (2, 3), "as the design has six")
        #expect(HomeLayout.featuredRows(7)! == (3, 3), "Codebase's makes seven")
        #expect(HomeLayout.featuredRows(5) == nil && HomeLayout.featuredRows(8) == nil, "any other number is an even grid")
        #expect(HomeLayout.gridColumns(tiles: 6, width: 800) == 3 && HomeLayout.gridColumns(tiles: 7, width: 800) == 4, "two rows, never a third")
        #expect(HomeLayout.gridColumns(tiles: 7, width: 600) == 2)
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
    @Test("Home shows its short lists and areas from the catalog, and the categories it has a drawing for, never a paused one",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func categories() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }

        let plain = HomeData.read(app)
        #expect(plain.isRead)
        #expect(plain.categories.allSatisfy { $0.category.count > 0 }, "only categories that have questions")
        #expect(plain.categories.map(\.category.id) == app.shownCategories.map(\.id).filter { HomeArtKind(rawValue: $0) != nil })
        #expect(plain.categories.map(\.category.id) == app.shownCategories.map(\.id), "every shown category has a drawing, Codebase's too")
        #expect(plain.categories.allSatisfy { $0.art.rawValue == $0.category.id })

        #expect(plain.starters.map(\.id) == HomeData.starterLists.map(\.id), "every short list Home names is in the catalog")
        let codebase = try #require(plain.starters.first { $0.id == "codebase-core" }, "the AI-assisted rounds card")
        #expect(codebase.name == "AI-assisted rounds" && codebase.art == .debugReview && codebase.meta.hasPrefix("AI-ASSISTED ROUNDS · "))
        #expect(plain.starters.allSatisfy { $0.meta.hasSuffix("questions") }, "each says its real size")
        #expect(!plain.areas.isEmpty && plain.areas.allSatisfy { app.list($0.id) != nil })
    }
}

/// The Goal page draws the goal through the list's own page, so everything a list does it does there too.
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

    /// A goal on a list of two sections, with folds from an earlier run of these tests forgotten.
    private func goal(_ app: AppModel, sections: [(name: String, questions: [String])]) throws -> (id: String, goal: LocalProgress.Goal) {
        let id = app.createList(named: "Home sections", sections: sections)
        ListFoldMemory.list(id).forget()
        app.setGoal(title: "Onsite", list: id)
        app.go(.lists)
        app.open(.list(id))
        return (id, try #require(app.progress.goal))
    }

    private func height(_ hosted: Hosted) throws -> CGFloat { try #require(hosted.mainScroll?.documentView?.frame.height) }

    private func sections(_ app: AppModel, _ id: String) throws -> [ListOutline.Node] {
        ListOutline.tree(app.placements(in: try #require(app.list(id)))).children
    }

    @Test("A goal with sections opens folded around the next question, and follows it when a section is finished")
    func opensFolded() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 12)
        let (_, goal) = try goal(app, sections: [("Short", Array(cards[0..<2])), ("Long", Array(cards[2...]))])
        let short = Hosted(GoalPage(app: app, goal: goal))
        let aroundShort = try height(short)

        for card in cards[0..<2] { #expect(app.rooms.mark(.knew, card: card)) }
        let long = Hosted(GoalPage(app: app, goal: goal))
        let aroundLong = try height(long)
        #expect(aroundLong > aroundShort + 200, "ten rows open in place of two: the rest stay folded")
    }

    @Test("Hide done on the Goal page takes finished questions away, as on the list's page")
    func hideDone() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 8)
        let (_, goal) = try goal(app, sections: [("All", cards)])
        for card in cards[0..<4] { #expect(app.rooms.mark(.knew, card: card)) }
        let all = try height(Hosted(GoalPage(app: app, goal: goal)))
        app.setMemo("hideDone", "1")
        let some = try height(Hosted(GoalPage(app: app, goal: goal)))
        #expect(some < all - 100, "four of eight rows gone")
    }

    @Test("A fold kept for the list shows on the Goal page")
    func foldsAreTheLists() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 12)
        let (id, goal) = try goal(app, sections: [("Open", Array(cards[0..<6])), ("Shut", Array(cards[6...]))])
        let rule = try height(Hosted(GoalPage(app: app, goal: goal)))
        let parts = try sections(app, id)
        ListFoldMemory.list(id).save(ListFolds(opened: [parts[1].id], closed: []))
        let opened = try height(Hosted(GoalPage(app: app, goal: goal)))
        #expect(opened > rule + 100, "the section opened on the list's page is open on the Goal page")
        ListFoldMemory.list(id).forget()
    }

    /// A goal of a section of two kinds and one of DSA alone, every section open.
    private func mixedGoal(_ app: AppModel) throws -> (id: String, cards: [String], code: [String]) {
        let cards = try questions(app, in: "fundamentals", limit: 2)
        let code = try questions(app, in: "dsa", limit: 3)
        let (id, _) = try goal(app, sections: [("Code only", Array(code[0..<2])), ("Mixed", cards + [code[2]])])
        app.setMemo("foldAll", "open")
        return (id, cards, code)
    }

    private func asGoal(_ app: AppModel, _ only: WorkKind?) throws -> ListDetailView.AsGoal {
        .init(goal: try #require(app.progress.goal), only: only, title: "Onsite")
    }

    private func page(_ app: AppModel, _ id: String, only: WorkKind?) throws -> Hosted {
        Hosted(ListDetailView(app: app, id: id, asGoal: try asGoal(app, only)), width: 1200)
    }

    private func shape(_ app: AppModel, _ id: String, only: WorkKind?) throws -> ListDetailView.Shape {
        ListDetailView(app: app, id: id, asGoal: try asGoal(app, only)).shape(of: try #require(app.list(id)))
    }

    @Test("A tile takes the other kind's rows and its share of a section's count off the page")
    func tileNarrowsTheRows() async throws {
        let (app, temp) = try await app()
        _ = temp
        let (id, cards, code) = try mixedGoal(app)

        let all = try shape(app, id, only: nil)
        #expect(all.tree.children.map(\.name) == ["Code only", "Mixed"])
        #expect(all.tree.children[1].allItems.count == 3)
        #expect(all.shown == Array(code[0..<2]) + cards + [code[2]])

        let narrowed = try shape(app, id, only: .fundamentals)
        #expect(narrowed.tree.children.map(\.name) == ["Mixed"], "a section with nothing left goes")
        #expect(narrowed.tree.children[0].allItems.map(\.item.id) == cards, "the section counts only what is on show")
        #expect(narrowed.shown == cards)

        let before = try height(try page(app, id, only: nil))
        let after = try height(try page(app, id, only: .fundamentals))
        #expect(after < before - 80, "the page itself is shorter: a section and three rows have gone")
    }

    @Test("A card open under a tile steps through that tile's rows under the goal's name, and closes when another tile hides it")
    func tileNarrowsTheCards() async throws {
        let (app, temp) = try await app()
        _ = temp
        let (id, cards, code) = try mixedGoal(app)

        app.openListRow(cards[0], listID: id, among: cards + code, title: "Somewhere else")
        let kept = try page(app, id, only: .fundamentals)
        kept.settle()
        #expect(app.openCardID == cards[0])
        #expect(app.deck(for: cards[0]).ids == cards)
        #expect(app.deck(for: cards[0]).title == "Onsite", "the page says what it is stepping through")

        let gone = try page(app, id, only: .coding)
        gone.settle()
        #expect(app.openCardID == nil, "its row isn't on the page")
    }

    @Test("The filter bar is about the tile's rows: no Core only and no assessment from rows that aren't on show")
    func filterBarFollowsTheTile() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        let code = try questions(app, in: "dsa", limit: 40)
        let interview = try #require(code.first { app.entry($0)?.supports(.interview) == true })
        let (id, _) = try goal(app, sections: [("Code", [interview]), ("Cards", cards)])
        let index = try #require(app.progress.myLists.firstIndex { $0.id == id })
        app.progress.myLists[index].groups?[0].items = [.init(id: interview, tier: .stretch)]

        let all = try shape(app, id, only: nil)
        #expect(all.hasTiers && all.interviews == 1)

        let narrowed = try shape(app, id, only: .fundamentals)
        #expect(!narrowed.hasTiers, "no row here is Stretch, so Core only would do nothing")
        #expect(narrowed.interviews == 0, "it would start a question that isn't on the page")
        #expect(app.assessmentPool(narrowed.shown).isEmpty)
    }

    @Test("At any width a list's sections reach the page's right margin")
    func columnReachesTheRightMargin() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 8)
        let (_, goal) = try goal(app, sections: [("One", Array(cards[0..<4])), ("Two", Array(cards[4...]))])
        let width: CGFloat = 1760
        let hosted = Hosted(GoalPage(app: app, goal: goal).background(Palette.panel), width: width)
        // Past where the old cap stopped a page, and short of the margin.
        #expect(hosted.linesDrawn(rightOf: Metrics.pageMargin + 1240 + 2, stoppingShortBy: Metrics.pageMargin + 10) > 8, "the sections' bars are out here")
    }

    @Test("A row with no companies ends in its state on the page's right edge, with its topic before it, as Explore's table does")
    func aRowWithNoCompaniesEndsOnTheMargin() async throws {
        let (app, temp) = try await app()
        _ = temp
        let card = try #require(try questions(app, in: "fundamentals", limit: 1).first)
        let width: CGFloat = 1224
        let row = ListItemRow(app: app, id: card, showsCompanies: false).environment(\.listPageWidth, width + 2 * Metrics.pageMargin).onPanel()
        let hosted = Hosted(row, width: width, height: 60)
        #expect(hosted.linesDrawn(rightOf: width - 80, stoppingShortBy: 0) > 0, "the state, at the end of the row")
        let topic = TableColumns.listCompanies(rowWidth: width)
        #expect(hosted.linesDrawn(rightOf: width - 86 - topic - 40, stoppingShortBy: 90 + topic - 20) > 0, "the topic, in the column before it")
    }

    @Test("A section of hundreds makes only the rows in view, and a card far down it is still scrolled to")
    func longSectionIsLazy() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 300)
        let (id, goal) = try goal(app, sections: [("All", cards)])
        let hosted = Hosted(GoalPage(app: app, goal: goal), width: 1400)
        #expect(app.topCompaniesReads < 80, "\(app.topCompaniesReads) of 300 rows were made on arrival")
        app.openListRow(cards[280], listID: id, among: cards, title: "Onsite")
        try await hosted.settle(until: "the page went to the row") { (hosted.mainScroll?.documentVisibleRect.minY ?? 0) > 2000 }
    }

    @Test("A row's companies are read once, however often it draws, and come from the catalog's own short list")
    func companiesReadOnce() async throws {
        let (app, temp) = try await app()
        _ = temp
        let code = try questions(app, in: "dsa", limit: 2)
        let repo = try #require(app.repo)
        let first = app.topCompanies(code[0])
        let reads = app.topCompaniesReads
        #expect(app.topCompanies(code[0]) == first)
        #expect(app.topCompaniesReads == reads, "a second drawing asks nothing of the catalog")
        _ = app.topCompanies(code[1])
        #expect(app.topCompaniesReads == reads + 1)
        #expect(first == (repo.topCompanies(of: code[0]).isEmpty ? nil : repo.topCompanies(of: code[0]).joined(separator: ", ")), "named as Explore names them")
        #expect(app.topCompanies("no-such-question") == nil)
    }

    @Test("A card opened on the Goal page has a panel as tall as on any list: the goal's heading and tiles are in the column beside it",
          arguments: [(863, 616), (1500, 900)] as [(CGFloat, CGFloat)])
    func panelReachesTheTopRow(width: CGFloat, height: CGFloat) async throws {
        let (app, temp) = try await app()
        _ = temp
        let (cards, code) = (try questions(app, in: "fundamentals", limit: 20), try questions(app, in: "dsa", limit: 2))
        let (id, goal) = try goal(app, sections: [("All", code + cards)])
        /// The rows' column with a card open, in the window: the panel beside it starts where it does.
        func column(_ hosted: Hosted) throws -> NSRect {
            let rows = try #require(hosted.mainScroll)
            return rows.convert(rows.bounds, to: nil)
        }
        let onGoal = Hosted(GoalPage(app: app, goal: goal), width: width, height: height)
        app.openListRow(cards[0], listID: id, among: cards, title: "Onsite")
        onGoal.settle()
        let goalColumn = try column(onGoal)
        app.closeCard()

        let onList = Hosted(ListDetailView(app: app, id: id), width: width, height: height)
        app.openListRow(cards[0], listID: id, among: cards, title: "Onsite")
        onList.settle()
        let listColumn = try column(onList)
        #expect(goalColumn.width < width - 300, "the panel has taken the side")
        #expect(goalColumn.maxY == listColumn.maxY, "the column and the panel start where a list's do: \(height - goalColumn.maxY) and \(height - listColumn.maxY) from the top")
        #expect(height - goalColumn.maxY < Metrics.toolbarHeight, "right under the top row, with the goal's heading inside")
    }

    @Test("Opening a card on the Goal page runs its panel beside the rows and moves none of them")
    func panelMovesNoRow() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 20)
        let (_, goal) = try goal(app, sections: [("All", cards)])
        let hosted = Hosted(GoalPage(app: app, goal: goal), width: 1400)
        let before = try #require(hosted.mainScroll)
        let frame: NSRect = before.convert(before.bounds, to: nil)
        app.openRow(cards[0], among: cards, title: "Onsite")
        hosted.settle()
        let after = try #require(hosted.mainScroll)
        let open: NSRect = after.convert(after.bounds, to: nil)
        #expect(open.origin == frame.origin, "the rows keep their place")
        #expect(open.width < frame.width - 300, "the panel has taken the side")
    }
}
