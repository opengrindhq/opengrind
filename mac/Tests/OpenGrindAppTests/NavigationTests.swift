import AppKit
import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The library's way back and forward: the trail's rules on their own, then the
/// app's moves on top of them.
@Suite("Navigation trail")
struct NavigationTrailTests {
    typealias Route = AppModel.Route

    let home = LibraryPlace(section: .home)
    let companies = LibraryPlace(section: .companies)
    let amazon = LibraryPlace(section: .companies, path: [.company("amazon")])
    let question = LibraryPlace(section: .companies, path: [.company("amazon"), .question("two-sum")])

    @Test("A move records where it came from, and Back and Forward walk it")
    func backAndForward() {
        var trail = NavigationTrail()
        trail.move(from: home, to: amazon)
        trail.move(from: amazon, to: question)
        #expect(trail.previous == amazon)
        #expect(trail.next == nil)

        let back = trail.stepBack(from: question)
        #expect(back == amazon)
        #expect(trail.previous == home)
        #expect(trail.next == question)

        let forward = trail.stepForward(from: amazon)
        #expect(forward == question)
        #expect(trail.previous == amazon)
        #expect(trail.next == nil)
    }

    @Test("A new move after Back drops the way forward, as in a browser")
    func newMoveDropsForward() {
        var trail = NavigationTrail()
        trail.move(from: home, to: amazon)
        _ = trail.stepBack(from: amazon)
        #expect(trail.next == amazon)
        trail.move(from: home, to: companies)
        #expect(trail.next == nil)
        #expect(trail.previous == home)
    }

    @Test("Staying on the same page records nothing, whatever was chosen on it")
    func samePlace() {
        var trail = NavigationTrail()
        var chosen = amazon
        chosen.memo["tab"] = "Questions"
        trail.move(from: amazon, to: chosen)
        #expect(trail.previous == nil)
        #expect(amazon.isSame(as: chosen))
        #expect(amazon != chosen, "the memo is kept, it just doesn't make another place")
    }

    @Test("Back with nothing recorded goes nowhere")
    func emptyTrail() {
        var trail = NavigationTrail()
        #expect(trail.stepBack(from: home) == nil)
        #expect(trail.stepForward(from: home) == nil)
        #expect(trail == NavigationTrail())
    }

    @Test("The oldest steps go first past the limit")
    func limit() {
        var trail = NavigationTrail()
        var here = home
        for index in 0..<(NavigationTrail.limit + 10) {
            let there = LibraryPlace(section: .explore, path: [.question("q\(index)")])
            trail.move(from: here, to: there)
            here = there
        }
        #expect(trail.back.count == NavigationTrail.limit)
        #expect(trail.back.first == LibraryPlace(section: .explore, path: [.question("q9")]))
    }

    @Test("A page that went away leaves every recorded place, and duplicates it left behind merge")
    func removeRoute() {
        var trail = NavigationTrail()
        let list = LibraryPlace(section: .lists, path: [.list("mine")])
        let inList = LibraryPlace(section: .lists, path: [.list("mine"), .question("two-sum")])
        let lists = LibraryPlace(section: .lists)
        trail.move(from: lists, to: list)
        trail.move(from: list, to: inList)
        trail.move(from: inList, to: home)
        trail.remove(.list("mine"), current: home)
        // Lists, Lists, Lists became one.
        #expect(trail.back == [lists])
    }

    @Test("A place that became the page on screen is dropped, so Back always moves")
    func rewriteDropsCurrent() {
        var trail = NavigationTrail()
        let post = LibraryPlace(section: .feed, path: [.experience(-1)])
        let feed = LibraryPlace(section: .feed)
        trail.move(from: feed, to: post)
        trail.move(from: post, to: question)
        trail.remove(.experience(-1), current: feed)
        #expect(trail.back == [], "the feed is on screen; Back from it shouldn't land on it")
    }

    @Test("A post's new id follows it through the trail")
    func rewriteIDs() {
        var trail = NavigationTrail()
        let post = LibraryPlace(section: .feed, path: [.experience(-1)])
        trail.move(from: post, to: home)
        trail.rewrite(current: home) { place in place.path = place.path.map { $0 == .experience(-1) ? .experience(42) : $0 } }
        #expect(trail.previous == LibraryPlace(section: .feed, path: [.experience(42)]))
    }

    @Test("A report that was deleted leaves the trail")
    func removeReport() {
        var trail = NavigationTrail()
        let list = LibraryPlace(section: .history)
        let report = LibraryPlace(section: .history, reports: ["s1"])
        trail.move(from: list, to: report)
        trail.move(from: report, to: question)
        trail.removeReport("s1", current: question)
        #expect(trail.back == [list])
    }

    @Test("Only History has reports and only Settings has a pane")
    func placeNormalises() {
        let explore = LibraryPlace(section: .explore, reports: ["s1"], settingsPane: .keys)
        #expect(explore.reports.isEmpty)
        #expect(explore.settingsPane == nil)
        #expect(LibraryPlace(section: .settings, settingsPane: .keys).settingsPane == .keys)
        #expect(LibraryPlace(section: .history, reports: ["s1"]).reports == ["s1"])
    }
}

@Suite("Side panel widths")
struct SidePanelWidthTests {
    let width = SidePanelWidth(key: "test.width", ideal: 280, min: 220, max: 460, othersMin: 480)

    @Test("A question's rail keeps its own width however wide the window, so its tables and text have the page")
    func aQuestionsRailKeepsItsWidth() {
        let rail = SidePanelWidth.questionSide
        #expect(rail.resolve(280, available: 2300) == 280)
        #expect(rail.resolve(460, available: 2300) == 460, "a rail dragged wide stays wide")
        #expect(!rail.isFilling(available: 2300), "so the edge can still be dragged")
        #expect(rail.key == SidePanelWidth.questionSideOfReading.key, "one width kept, whichever page it is beside")
    }

    @Test("A page that is only reading text stops at its width and gives the rest to the rail, and the handle goes only when the rail is at its widest")
    func railFillsPastTheMainColumn() {
        let rail = SidePanelWidth.questionSideOfReading
        #expect(rail.mainStopsAt == 996)
        // At the default window the main column is exactly there, and the rail is its own width.
        #expect(rail.resolve(280, available: 1276) == 280)
        #expect(!rail.isFilling(available: 1276))
        #expect(rail.resolve(280, available: 2300) == 1304)
        #expect(rail.isFilling(available: 2300))
        // A panel dragged wide stays wide.
        #expect(rail.resolve(460, available: 1276) == 460)
        // A little past the default window the rail is wider than it was left, and a drag can still take it to its maximum.
        #expect(rail.resolve(280, available: 1364) == 368)
        #expect(!rail.isFilling(available: 1364))
        #expect(rail.dragged(from: 368, by: -60, edge: .trailing, available: 1364) == 428)
        #expect(rail.isFilling(available: 1456), "from here a drag has nothing left to change")
    }

    @Test("A width stays within the panel's bounds")
    func bounds() {
        #expect(width.resolve(100, available: 2000) == 220)
        #expect(width.resolve(900, available: 2000) == 460)
        #expect(width.resolve(300, available: 2000) == 300)
    }

    @Test("The other column keeps its minimum, and the panel its own when both can't fit")
    func othersMin() {
        #expect(width.resolve(400, available: 800) == 320)
        #expect(width.resolve(400, available: 600) == 220)
    }

    @Test("Before the split is measured only the panel's bounds apply, so nothing jumps")
    func unmeasured() {
        #expect(width.resolve(400, available: nil) == 400)
        #expect(width.resolve(900, available: nil) == 460)
    }

    @Test("A drag grows a leading panel to the right and a trailing one to the left")
    func dragDirection() {
        #expect(width.dragged(from: 300, by: 40, edge: .leading, available: 2000) == 340)
        #expect(width.dragged(from: 300, by: 40, edge: .trailing, available: 2000) == 260)
        #expect(width.dragged(from: 300, by: -500, edge: .leading, available: 2000) == 220)
    }

    @Test("A month chart names fewer months the narrower it is, so names never overlap or widen the page")
    func monthLabels() {
        #expect(MonthName.labelStride(months: 12, width: 900) == 1)
        #expect(MonthName.labelStride(months: 108, width: 1500) == 3)
        #expect(MonthName.labelStride(months: 108, width: 900) == 6)
        #expect(MonthName.labelStride(months: 108, width: 300) == 12)
        #expect(MonthName.labelStride(months: 108, width: 0) == 3, "before it is measured")
    }

    @Test("Every side panel's width is sane and kept under its own key")
    func panels() {
        let all: [SidePanelWidth] = [.sidebar, .settingsList, .questionSide, .feedList, .shareSide]
        #expect(Set(all.map(\.key)).count == all.count)
        for panel in all {
            #expect(panel.min <= panel.ideal && panel.ideal <= panel.max, "\(panel.key)")
            #expect(panel.key.hasPrefix("layout."))
        }
        #expect(SidePanelWidth.sidebar.ideal == Metrics.sidebarWidth)
    }
}

/// The app's moves, on the catalog that ships with the app (`scripts/bundle-shards.sh`).
@MainActor
@Suite("Navigation in the app")
struct AppNavigationTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    @Test("Back from one Settings pane names that pane, and from outside says Settings", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func backNamesTheSettingsPane() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.showSettings(.keys)
        app.showSettings(.models)
        #expect(app.backTitle == "Keys", "already in Settings, Settings would name nothing")
        app.show(.explore)
        #expect(app.backTitle == "Settings")
    }

    @Test("A section's first page reached by a link draws the same Back row as a pushed page, and only one", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func firstPagesDrawThePushedPagesBackRow() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.explore)
        #expect(!app.showsFirstPageBack, "a fresh start has nowhere to go back to")
        app.open(.company("amazon"))
        #expect(!app.showsFirstPageBack, "a page on top draws its own Back row, so the section adds none")
        app.go(.explore)
        #expect(app.path.isEmpty && app.canGoBack && app.showsFirstPageBack, "back to the section's first page: the section draws the Back row")
        app.back()
        #expect(app.path == [.company("amazon")])
    }

    @Test("A move that keeps a first page on screen never adds its Back row in place, nor takes one away", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func aFirstPageKeptOnScreenKeepsItsRow() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.settings)
        app.showSettings(.models)
        #expect(app.canGoBack, "Back still returns to the pane left")
        #expect(!app.showsFirstPageBack, "the same page stayed on screen: no row pushes it down")
        app.go(.explore)
        app.show(.settings)
        #expect(app.showsFirstPageBack && app.backTitle == "Explore")
        app.showSettings(app.settingsPane == .models ? .voice : .models)
        #expect(app.showsFirstPageBack, "the row it came with stays")
        app.back()
        #expect(app.showsFirstPageBack && app.backTitle == "Explore")
        app.back()
        #expect(app.section == .explore && !app.showsFirstPageBack)
    }

    @Test("On Explore, Back to another of its lists names that list, never Explore itself", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func exploresBackNamesTheListNotThePageOnScreen() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.home)
        let explore = app.exploreScreenModel()
        explore.show(category: "dsa")
        app.show(.explore)
        #expect(app.showsFirstPageBack && app.backTitle == "Home")
        var query = CatalogRepository.ExploreQuery()
        query.category = "fundamentals"
        query.limit = 1
        let repo = try #require(app.repo)
        let card = try #require(repo.questionIDs(rids: repo.exploreIDs(query)).first)
        app.openCardInExplore(card)
        #expect(app.section == .explore && app.path.isEmpty && app.showsFirstPageBack)
        #expect(app.backTitle == "Coding", "the list Back returns to, not the page already on screen")
        app.back()
        #expect(explore.category == "dsa" && app.backTitle == "Home")

        explore.search = "graph"
        app.openCardInExplore(card)
        #expect(app.backTitle == "“graph”", "a search is named by what was typed")
    }

    /// A window with a sheet on it, as a page's own `.sheet` leaves it.
    private final class WindowWithSheet: NSWindow {
        override var attachedSheet: NSWindow? { NSWindow() }
    }

    @Test("⌘, and Back wait while a page's own sheet is up, so what's typed in it isn't lost", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func menusWaitForAPagesSheet() async throws {
        let (app, temp) = try await app()
        _ = temp
        let window = WindowWithSheet()
        window.isReleasedWhenClosed = false
        app.go(.explore)
        app.libraryWindow = window
        app.whenNoSheetIsUp { app.showSettings(.keys) }
        #expect(app.section == .explore, "the page and its sheet stay")
        app.libraryWindow = nil
        app.whenNoSheetIsUp { app.showSettings(.keys) }
        #expect(app.section == .settings && app.settingsPane == .keys)
    }

    @Test("A company opened from Home goes back to Home, named so", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func companyFromHome() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.home)
        app.open(.company("amazon"), in: .companies)
        #expect(app.section == .companies && app.path == [.company("amazon")])
        #expect(app.backTitle == "Home")
        app.back()
        #expect(app.section == .home && app.path.isEmpty)
        #expect(!app.canGoBack)
        #expect(app.canGoForward)
        app.forward()
        #expect(app.section == .companies && app.path == [.company("amazon")])
    }

    @Test("A pinned row says the section its page lives in, wherever it was clicked from; a link within pages still names the page", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func pinnedRowStartsATrail() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.lists)
        app.goPinned(.company("amazon"), in: .companies)
        #expect(app.backTitle == "Companies")
        app.back()
        #expect(app.section == .companies && app.path.isEmpty)
        #expect(!app.canGoBack)
        #expect(app.canGoForward, "Forward undoes the Back")
        app.forward()
        #expect(app.section == .companies && app.path == [.company("amazon")])
        #expect(app.backTitle == "Companies")

        app.go(.lists)
        app.open(.list("dsa-essential-150"))
        let list = try #require(app.list("dsa-essential-150"))
        let first = try #require(app.placements(in: list).first?.item.id)
        app.open(.question(first))
        #expect(app.backTitle == app.shortName(of: list), "a link records where you came from")
    }

    @Test("Only one sidebar row is lit: a pinned page or the goal's list when it is on screen, else the section", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func oneLitRow() async throws {
        let (app, temp) = try await app()
        _ = temp
        #expect(app.sidebarLit == .section(app.section))
        app.go(.companies)
        app.open(.company("google"))
        #expect(app.sidebarLit == .section(.companies), "not pinned: its section")
        app.togglePin(company: "amazon")
        app.goPinned(.company("amazon"), in: .companies)
        #expect(app.sidebarLit == .company("amazon"))

        let id = "dsa-essential-150"
        app.togglePin(id)
        app.goPinned(.list(id), in: .lists)
        #expect(app.sidebarLit == .list(id))
        let list = try #require(app.list(id))
        let first = try #require(app.placements(in: list).first?.item.id)
        app.open(.question(first))
        #expect(app.sidebarLit == .section(.lists), "a question on top lights only the section")

        app.setGoal(title: "Practice", list: id)
        app.goPinned(.list(id), in: .lists)
        #expect(app.sidebarLit == .goal, "the goal's list lights the goal alone")
    }

    @Test("Settings from the menu is a page of the window, and Back returns from it", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func settingsFromTheMenu() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.lists)
        app.showSettings(app.settingsPane)
        #expect(app.section == .settings)
        #expect(app.backTitle == "Lists")
        app.back()
        #expect(app.section == .lists)
    }

    @Test("Back returns to the page and its tab exactly, through a chain of pages", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func chain() async throws {
        let (app, temp) = try await app()
        _ = temp
        let question = try #require(app.allEntries(limit: 1).first?.id)
        app.go(.companies)
        app.open(.company("amazon"))
        app.setMemo("tab", "Questions")
        app.open(.question(question))
        #expect(app.memo("tab") == nil, "a new page starts with nothing chosen")
        #expect(app.backTitle == app.companyName("amazon"))
        app.open(.list("dsa-essential-150"))
        #expect(app.backTitle == app.entry(question)?.title)
        app.back()
        #expect(app.path == [.company("amazon"), .question(question)])
        app.back()
        #expect(app.path == [.company("amazon")])
        #expect(app.memo("tab") == "Questions")
        #expect(app.backTitle == "Companies")
    }

    @Test("A list made from a company's questions holds them, in order, under the suggested name", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards"))
    func listFromCompany() async throws {
        let (app, temp) = try await app()
        _ = temp
        let id = app.createList(named: "Amazon SDE III", sections: [(name: "Coding", questions: ["two-sum", "lru-cache", "two-sum"])])
        let list = try #require(app.list(id))
        #expect(list.name == "Amazon SDE III" && list.isMine)
        #expect(list.items.map(\.id) == ["two-sum", "lru-cache"])
    }

    @Test("Another section starts afresh; the section on screen goes to its first page and keeps a way back", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func sidebar() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.lists)
        app.open(.list("dsa-essential-150"))
        #expect(app.canGoBack)
        app.go(.lists)
        #expect(app.path.isEmpty && app.canGoBack && !app.canGoForward)
        #expect(app.backTitle == app.list("dsa-essential-150")?.name, "Back names the list you left")
        app.go(.lists)
        #expect(app.canGoBack && app.path.isEmpty, "already on the first page, nothing changes")
        app.back()
        #expect(app.path == [.list("dsa-essential-150")])
        app.go(.home)
        #expect(!app.canGoBack && !app.canGoForward, "another section is a fresh start")
        app.go(.companies)
        app.open(.company("amazon"))
        app.go(.explore)
        #expect(app.section == .explore && app.path.isEmpty && !app.canGoBack)
    }

    @Test("A link to another section's first page has a way back", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func linkToSection() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.companies)
        app.open(.company("amazon"))
        app.show(.share)
        #expect(app.section == .share && app.canGoBack)
        #expect(app.backTitle == app.companyName("amazon"))
        app.back()
        #expect(app.section == .companies && app.path == [.company("amazon")])
    }

    @Test("A page opened from Share, History or Settings opens in its own section", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func pagesFromSectionsWithoutPages() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.share)
        app.open(.company("amazon"))
        #expect(app.section == .companies && app.path == [.company("amazon")])
        #expect(app.backTitle == "Share your interview")
    }

    @Test("The start sheet from a list goes over the list; its room puts the question under it, with Back to the list",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func sheetPlacement() async throws {
        let (app, temp) = try await app()
        _ = temp
        let question = try #require(app.allEntries().first { $0.isPlayable && $0.supports(.learn) }?.id)
        app.go(.lists)
        app.open(.list("dsa-essential-150"))
        app.startSession(on: question, kind: .learn)
        #expect(app.path == [.list("dsa-essential-150")], "nothing moves until Start")
        #expect(app.setup?.entry.id == question && app.setup?.kind == .learn)
        // What Start does just before the room opens.
        app.standOnQuestion(question)
        #expect(app.path == [.list("dsa-essential-150"), .question(question)])
        #expect(app.setup == nil, "moving to the question gives the sheet up")
        #expect(app.backTitle == app.list("dsa-essential-150")?.name)

        // Any move away gives a sheet up, so its room can't open over a page that was chosen since.
        app.startSession(on: question, kind: .interview)
        app.showSettings(.keys)
        #expect(app.setup == nil && app.section == .settings)
    }

    @Test("A report opened from a question goes back to the question; from History's list, to the list",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func reports() async throws {
        let (app, temp) = try await app()
        _ = temp
        let question = try #require(app.allEntries(limit: 1).first?.id)
        app.go(.explore)
        app.open(.question(question))
        app.openReport("session-1")
        #expect(app.section == .history && app.historyPath == ["session-1"])
        #expect(app.backTitle == app.entry(question)?.title)
        app.back()
        #expect(app.section == .explore && app.path == [.question(question)])

        app.go(.history)
        app.openReport("session-1")
        #expect(app.backTitle == "History")
        app.openReport("session-2")
        #expect(app.historyPath == ["session-1", "session-2"], "a report opened from a report goes on top of it")
        app.back()
        #expect(app.historyPath == ["session-1"])
        app.forgetReport("session-1")
        app.back()
        #expect(app.section == .history && app.historyPath.isEmpty)
        app.go(.history)
        #expect(app.historyPath.isEmpty && !app.canGoBack)
    }

    @Test("Your progress and a run's page open on top of History, and Back leaves them", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func historyPages() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.history)
        app.openHistoryPage(.progress)
        #expect(app.section == .history && app.historyPath == [HistoryPage.progressToken])
        #expect(app.backTitle == "History")
        app.setMemo(ProgressPage.trackMemo, ProgressTrack.sql.rawValue)
        let run = HistoryPage.run(UUID())
        app.openHistoryPage(run)
        #expect(app.historyPath == [HistoryPage.progressToken, run.token], "a page opened from a page goes on top of it")
        #expect(app.backTitle == "Your progress")
        #expect(app.memo(ProgressPage.trackMemo) == nil, "the memo is the place's own")
        app.back()
        #expect(app.historyPath == [HistoryPage.progressToken])
        #expect(app.memo(ProgressPage.trackMemo) == ProgressTrack.sql.rawValue, "Back finds Your progress on the tab it was left on")
        app.back()
        #expect(app.section == .history && app.historyPath.isEmpty)
    }

    @Test("A deleted list of yours leaves the way back", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func deletedList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let id = app.createList(named: "Mine")
        app.go(.lists)
        app.open(.list(id))
        app.go(.companies)
        app.show(.lists)
        app.open(.list(id))
        app.back()
        app.deleteMyList(id)
        #expect(app.trail.back.allSatisfy { !$0.path.contains(.list(id)) })
        #expect(app.trail.forward.allSatisfy { !$0.path.contains(.list(id)) })
    }

    /// The first questions listed in a category, in Explore's order.
    private func questions(_ app: AppModel, in category: String, limit: Int) throws -> [String] {
        var query = CatalogRepository.ExploreQuery()
        query.category = category
        query.limit = limit
        let repo = try #require(app.repo)
        return repo.questionIDs(rids: repo.exploreIDs(query))
    }

    @Test("A Behavioural question opens its story page where it was opened, and Back returns there",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func storyPage() async throws {
        let (app, temp) = try await app()
        _ = temp
        let story = try #require(try questions(app, in: "behavioural", limit: 1).first)
        app.go(.companies)
        app.open(.company("amazon"))
        app.openQuestion(story)
        #expect(app.section == .companies && app.path == [.company("amazon"), .story(story)])
        #expect(app.backTitle == app.companyName("amazon"))
        #expect(app.title(of: app.place) == app.entry(story)?.title)
        app.back()
        #expect(app.path == [.company("amazon")])

        // Asked for as a question (a list, a post, a related link), it still opens as a story.
        app.go(.lists)
        app.open(.question(story))
        #expect(app.path == [.story(story)])
        app.go(.share)
        app.openQuestion(story)
        #expect(app.section == .explore && app.path == [.story(story)], "from a section without pages it opens in Explore")
        #expect(app.backTitle == "Share your interview")
    }

    @Test("A Fundamentals card opens beside the list it is on; from anywhere else it opens in Explore, and Back and Forward find it",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func cardPanel() async throws {
        let (app, temp) = try await app()
        _ = temp
        let deck = try questions(app, in: "fundamentals", limit: 3)
        try #require(deck.count == 3)

        // From Explore's own list nothing moves but the panel.
        app.go(.explore)
        let trail = app.trail
        app.showCard(deck[0], among: deck, title: "Fundamentals")
        #expect(app.path.isEmpty && app.openCardID == deck[0] && app.trail == trail, "a card is not a move")
        app.stepCard(by: 1)
        #expect(app.path.isEmpty && app.openCardID == deck[1])

        // Asked for as a question from a company, it lands in Explore, on its track, and Back returns to the company.
        app.go(.companies)
        app.open(.company("amazon"))
        app.open(.question(deck[2]))
        #expect(app.section == .explore && app.path.isEmpty && app.openCardID == deck[2])
        #expect(app.exploreScreenModel().category == "fundamentals")
        #expect(app.exploreScreenModel().listedIDs().contains(deck[2]))
        #expect(app.backTitle == app.companyName("amazon"))

        // Back and Forward find the panel as it was; stepping never made a move of its own.
        app.stepCard(by: 1)
        let kept = try #require(app.openCardID)
        app.back()
        #expect(app.section == .companies && app.path == [.company("amazon")] && app.openCardID == nil)
        app.forward()
        #expect(app.section == .explore && app.path.isEmpty && app.openCardID == kept)
    }

    @Test("A question opens on its category's page from anywhere, by id alone",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func oneOpener() async throws {
        let (app, temp) = try await app()
        _ = temp
        let design = try #require(try questions(app, in: "system-design", limit: 1).first)
        let story = try #require(try questions(app, in: "behavioural", limit: 1).first)
        let card = try #require(try questions(app, in: "fundamentals", limit: 1).first)
        let code = try #require(try questions(app, in: "dsa", limit: 1).first)
        // A Build question is a question you solve: its page is the question's, which offers the formats.
        let built = app.repo?.explore({ var q = CatalogRepository.ExploreQuery(); q.category = "build"; return q }()).first?.id
        for start: () -> Void in [{ app.go(.lists); app.open(.list("dsa-essential-150")) }, { app.go(.companies); app.open(.company("amazon")) }, { app.go(.feed) }, { app.go(.history) }] {
            for (id, route) in [(design, AppModel.Route.systemDesignQuestion(design)), (story, .story(story)), (code, .question(code))] {
                start()
                app.openQuestion(id)
                #expect(app.path.last == route)
                start()
                app.open(.question(id))
                #expect(app.path.last == route, "asked for as a plain question it lands on the same page")
            }
            // A card has no page: by id alone, it opens in Explore's panel.
            start()
            app.openQuestion(card)
            #expect(app.section == .explore && app.path.isEmpty && app.openCardID == card)
            start()
            app.open(.question(card))
            #expect(app.section == .explore && app.path.isEmpty && app.openCardID == card, "asked for as a plain question it lands in the same place")
        }
        if let built {
            #expect(app.pageRoute(forQuestion: built) == .question(built))
        }

        // The way in to a question's room follows its category too.
        app.go(.lists)
        app.startSession(on: story, kind: .practice)
        #expect(app.path == [.story(story)], "a story has no setup: it opens on its page")
    }

    @Test("Practising a round steps through its questions in place; a setup keeps the deck, and Back returns to the company page",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func roundDeck() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try questions(app, in: "dsa", limit: 3)
        try #require(ids.count == 3)
        app.go(.companies)
        app.open(.company("amazon"))
        app.setMemo("tab", "What to expect")
        app.setMemo("band", "senior")
        app.openQuestion(ids[0], deck: ids, deckTitle: "Coding")
        #expect(app.path == [.company("amazon"), .question(ids[0])])
        #expect(app.deck(for: ids[0]).ids == ids && app.deck(for: ids[0]).title == "Coding")

        app.setMemo("tab", "Attempts")
        app.setMemo(SolutionPlace.stepKey, "3")
        app.stepDeck(to: ids[1])
        #expect(app.path == [.company("amazon"), .question(ids[1])], "the step replaces the page")
        #expect(app.memo("tab") == nil && app.memo(SolutionPlace.stepKey) == nil, "the next question starts on its first tab, its solution at the start")
        #expect(app.setup == nil, "a page opens no start sheet by itself")
        #expect(app.deck(for: ids[1]).title == "Coding", "the deck goes with it")
        #expect(app.backTitle == app.companyName("amazon"))

        // The start sheet over the question moves nothing: Previous and Next are still there under it, and after it.
        app.startSession(on: ids[1], kind: .learn)
        #expect(app.path == [.company("amazon"), .question(ids[1])] && app.setup?.entry.id == ids[1])
        #expect(app.memo(QuestionDeck.memoKey) != nil, "a room opened from the sheet comes back to the deck")
        app.standOnQuestion(ids[1])
        #expect(app.path == [.company("amazon"), .question(ids[1])], "already on its page, a room's start moves nothing")
        app.closeStartSheet()
        #expect(app.path == [.company("amazon"), .question(ids[1])] && app.deck(for: ids[1]).ids == ids)

        app.back()
        #expect(app.path == [.company("amazon")])
        #expect(app.memo("band") == "senior", "the company page as it was left")
        app.forward()
        #expect(app.path == [.company("amazon"), .question(ids[1])] && app.deck(for: ids[1]).ids == ids)

        // A deck of questions is only ever a named one: a plain opener leaves no bar.
        app.go(.explore)
        app.openQuestion(ids[2])
        #expect(app.deck(for: ids[2]).ids == [ids[2]])
    }

    @Test("A story or a card says its own state, and counts as done when written or known",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func roomStates() async throws {
        let (app, temp) = try await app()
        _ = temp
        let card = try #require(try questions(app, in: "fundamentals", limit: 1).first)
        let code = try #require(try questions(app, in: "dsa", limit: 1).first)
        #expect(app.roomState(of: code, domain: app.entry(code)?.domain) == nil, "a question you solve has no such state")
        #expect(app.roomState(of: card, domain: "fundamentals") == .card(nil))
        #expect(!app.isDone(card))
        app.rooms.mark(.partly, card: card)
        #expect(app.roomState(of: card, domain: "fundamentals") == .card(.partly) && !app.isDone(card))
        app.rooms.mark(.knew, card: card)
        #expect(app.roomState(of: card, domain: "fundamentals")?.title == "Knew it" && app.isDone(card))
        #expect(app.roomState(of: "any-story", domain: "behavioural") == .story(written: false))
        #expect(RoomState.story(written: true).title == "Written" && RoomState.card(nil).title == "Not seen")
    }

    @Test("Deleting your own list on its page goes back; a new list isn't pinned unasked",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func myListPage() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.lists)
        let id = app.createList(named: "Tonight")
        #expect(!app.progress.pinnedLists.contains(id))
        #expect(app.list(id)?.list.description == "")
        app.open(.list(id))
        app.renameMyList(id, to: "  Tomorrow ")
        #expect(app.list(id)?.name == "Tomorrow")
        app.renameMyList(id, to: "   ")
        #expect(app.list(id)?.name == "Tomorrow", "no name isn't a name")
        app.deleteMyList(id)
        #expect(app.list(id) == nil && app.path.isEmpty && app.section == .lists)
        #expect(app.trail.previous == nil || app.trail.previous?.path.contains(.list(id)) == false)
    }

    @Test("Explore's columns and filters follow the category: stories have no difficulty, and nothing carries over from code",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func exploreKinds() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        explore.refreshIfNeeded()
        explore.level = 3
        explore.status = .solved
        explore.category = "fundamentals"
        #expect(explore.kind == .cards && explore.table.kind == .cards)
        #expect(explore.level == nil && explore.status == .any, "a filter from code doesn't carry over to cards, whose difficulty is another kind's")
        #expect(explore.count > 0 && explore.listedIDs().count == explore.count)
        explore.status = .unmarked
        #expect(explore.count > 0, "nothing is marked in a fresh data folder")
        explore.category = "behavioural"
        #expect(explore.kind == .stories && explore.status == .any)
        explore.track = "past-work"
        explore.category = "dsa"
        #expect(explore.kind == .questions && explore.track == nil)
    }
}
