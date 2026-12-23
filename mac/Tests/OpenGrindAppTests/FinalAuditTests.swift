import AppKit
import OpenGrindCore
import OpenGrindDossier
@testable import OpenGrindApp
@testable import OpenGrindSession
import SwiftUI
import Testing

@MainActor
@Suite("What a post is called, and what a press of Share does")
struct PostWordsTests {
    private func post(_ stages: [(String, String?)], level: String? = "SDE I") -> Experience {
        let rounds = stages.enumerated().map { index, stage in
            Experience.Round(position: index + 1, kind: "other", stage: stage.0, category: stage.1)
        }
        return Experience(id: 1, company: "acme", level: level, date: Date(), precision: "month", postedAt: Date(), rounds: rounds)
    }

    @Test func roundsAtDifferentStagesAreNotGivenOneWord() {
        let mixed = post([("loop", "dsa"), ("oa", "dsa"), ("phone", "dsa"), ("loop", "behavioural")])
        #expect(mixed.shape == nil)
        #expect(mixed.metaParts.contains("4 rounds"))
        #expect(!mixed.metaParts.joined().lowercased().contains("onsite"))
    }

    @Test func oneStageThroughoutIsThatStage() {
        let loop = post([("loop", "dsa"), ("loop", "sql"), ("loop", "system-design")])
        #expect(loop.metaParts.contains("The loop, 3 rounds"))
    }

    @Test func aLoneRoundSaysWhatItWasInFull() {
        #expect(post([("oa", "dsa")], level: nil).metaParts.contains("Online assessment, 1 round"))
    }

    @Test func aFeedRowTriesEveryNameThenFewer() {
        #expect(FeedRowContent.namesShown(3) == [3, 2, 1])
        #expect(FeedRowContent.namesShown(0) == [1], "a post with no names still has its one line")
    }

    @Test func aFeedRowCountsItsQuestionsWhenNoWholeNameFits() {
        #expect(FeedRowContent.countInsteadOfNames(titles: ["A", "B", "C"], questionIDs: ["a", "b", "c"]) == "3 questions")
        #expect(FeedRowContent.countInsteadOfNames(titles: ["A"], questionIDs: ["a"]) == "1 question")
        #expect(FeedRowContent.countInsteadOfNames(titles: ["Phone screen"], questionIDs: []) == nil, "a round's name isn't a question")
        #expect(FeedRowContent.countInsteadOfNames(titles: [], questionIDs: []) == nil)
    }

    @Test func eachStepChecksOnlyItsOwnFields() {
        var draft = ShareDraft()
        #expect(ShareFlow.problem(at: .interview, in: draft) == "Choose the company first.")
        draft.company = "acme"
        #expect(ShareFlow.problem(at: .interview, in: draft) == nil, "step 1 doesn't ask for questions yet")
        #expect(ShareFlow.problem(at: .asked, in: draft) == "Add a question they asked.")
        #expect(ShareFlow.problem(at: .review, in: draft) == "Add a question they asked.", "Share checks it all again")
    }

    @Test func aChildWiderThanTheRowIsHeldToTheRow() {
        final class Seen { var width: CGFloat = 0 }
        let seen = Seen()
        let hosted = Hosted(
            WrappingRow(spacing: 8) {
                Text(String(repeating: "A long question name ", count: 20)).lineLimit(1)
                    .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { seen.width = $0 }
            }, width: 240, height: 100)
        hosted.settle()
        #expect(seen.width > 0 && seen.width <= 240)
    }
}

@MainActor
@Suite("Menu keys, the catalog still opening, and long lists")
struct FinalAuditAppTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func questions(_ app: AppModel, limit: Int) throws -> [String] {
        var query = CatalogRepository.ExploreQuery()
        query.category = "dsa"
        query.limit = limit
        let repo = try #require(app.repo)
        let found = repo.questionIDs(rids: repo.exploreIDs(query))
        try #require(found.count == limit)
        return found
    }

    private final class WindowWithSheet: NSWindow {
        override var attachedSheet: NSWindow? { NSWindow() }
    }

    @Test("No menu key moves the page, or starts anything, under a sheet", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func menusWaitForEverySheet() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.lists)
        func nothingMoved(_ note: String) {
            #expect(app.section == .lists && app.path.isEmpty, "\(note)")
            #expect(!app.isOnboardingPresented && !app.searchFocusPending, "\(note)")
            #expect(app.setup == nil, "\(note)")
        }
        func pressEverything() {
            app.focusSearch()
            app.whenNoSheetIsUp { app.show(.share) }
            app.startRandomInterview()
            app.startRandom(.practice)
            app.startRandom(.learn)
            app.presentWelcome()
        }

        app.listSheet = .setGoal()
        #expect(!app.canStartRandom(.practice))
        pressEverything()
        nothingMoved("the app's own sheet")
        app.listSheet = nil

        let window = WindowWithSheet()
        window.isReleasedWhenClosed = false
        app.libraryWindow = window
        pressEverything()
        nothingMoved("a sheet a page holds itself")
        app.libraryWindow = nil
        #expect(app.canStartRandom(.practice))
    }

    @Test("A goal on a curated list isn't called lost while the catalog is opening")
    func openingIsNotGone() {
        let temp = TemporaryDirectory()
        defer { _ = temp }
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        #expect(app.repo == nil)
        #expect(app.isCatalogOpening)
        let coding = HomeFile.shared.rounds[0]
        #expect(!HomeData.read(app, round: coding).isRead, "Home doesn't say there are no questions")
        app.setGoal(title: "Onsite", list: "a-curated-list")
        #expect(app.goalList == nil && !app.goalNeedsAList, "nothing says the list is gone, or asks for another")
        app.catalogOpenFinished = true
        #expect(!app.isCatalogOpening)
        #expect(HomeData.read(app, round: coding).isRead)
        #expect(app.goalNeedsAList, "the catalog came back without it")
    }

    @Test("A long list reads what its rows need once per catalog", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func listReadsOncePerCatalog() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try questions(app, limit: 60)
        let id = app.createList(named: "Long", sections: [(name: "All", questions: ids)])
        let view = try #require(app.list(id))
        let reads = app.questionTraitsReads
        let page = ListDetailView(app: app, id: id)
        let first = page.shape(of: view).interviews
        #expect(page.shape(of: view).interviews == first)
        #expect(app.questionTraitsReads - reads <= 1)
        let oneByOne = ids.filter { !app.status(of: $0).isSolved && app.entry($0)?.supports(.interview) == true }.count
        #expect(first == oneByOne, "the same answer as reading each row")
        for question in ids.prefix(10) {
            #expect(app.rowDifficulty(question) == app.entry(question)?.difficulty)
        }
    }

    @Test("A list that mixes questions with and without lessons can show only those with Learn and Interview, numbers kept", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func listLearnAndInterviewChip() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = try #require(app.repo)
        var query = CatalogRepository.ExploreQuery()
        query.category = "dsa"
        query.modes = [.learn, .interview]
        query.limit = 5
        let taught = repo.questionIDs(rids: repo.exploreIDs(query))
        let untaught = try questions(app, limit: 200).filter { !app.opensLessons($0) }.prefix(5)
        try #require(taught.count == 5 && untaught.count == 5)
        let mixed = Array(zip(untaught, taught).flatMap { [$0, $1] })
        let id = app.createList(named: "Mixed", sections: [(name: "All", questions: mixed)])
        let view = try #require(app.list(id))
        let before = ListDetailView(app: app, id: id).shape(of: view)
        #expect(before.mixesLessons && !before.lessons && before.shown.count == 10)
        app.setMemo("lessonsOnly", "1")
        let after = ListDetailView(app: app, id: id).shape(of: view)
        #expect(after.lessons && Set(after.shown) == Set(taught), "only the questions that open both")
        #expect(after.numbers == before.numbers, "a question keeps its number")
        let all = app.createList(named: "Taught", sections: [(name: "All", questions: Array(taught))])
        let whole = ListDetailView(app: app, id: all).shape(of: try #require(app.list(all)))
        #expect(!whole.mixesLessons && !whole.lessons && whole.shown.count == 5, "no chip, and nothing hidden, where every question has both")
        app.setMemo("lessonsOnly", nil)
    }

    @Test("A list of only cards keeps no column for companies", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func cardsHaveNoCompanyColumn() async throws {
        let (app, temp) = try await app()
        _ = temp
        var query = CatalogRepository.ExploreQuery()
        query.category = "fundamentals"
        query.limit = 4
        let repo = try #require(app.repo)
        let cards = repo.questionIDs(rids: repo.exploreIDs(query))
        try #require(cards.count == 4)
        let list = app.createList(named: "Cards", sections: [(name: "All", questions: cards)])
        #expect(!ListDetailView(app: app, id: list).shape(of: try #require(app.list(list))).showsCompanies)
        let mixed = app.createList(named: "Mixed", sections: [(name: "All", questions: cards + (try questions(app, limit: 1)))])
        #expect(ListDetailView(app: app, id: mixed).shape(of: try #require(app.list(mixed))).showsCompanies, "rows with a company to name line up")
    }

    @Test func theTopLineIsTheFirstInThePagesOrder() {
        #expect(ListDetailView.topLine(visible: ["c", "b"], lines: ["a", "b", "c"]) == "b")
        #expect(ListDetailView.topLine(visible: [ListDetailView.pageTop, "a"], lines: ["a"]) == ListDetailView.pageTop, "still at the top of the page")
        #expect(ListDetailView.topLine(visible: [], lines: ["a"]) == nil)
    }

    @Test("Back finds a long list where it was left", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func listKeepsItsPlace() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try questions(app, limit: 200)
        let id = app.createList(named: "Long", sections: [(name: "All", questions: ids)])
        ListFoldMemory.list(id).forget()
        func topRow() throws -> Int {
            let line = try #require(app.memo("topLine"), "the page notes the line at its top")
            return try #require(ids.firstIndex { line.hasSuffix(":" + $0) }, "\(line)")
        }
        let first = Hosted(ListDetailView(app: app, id: id))
        let scroll = try #require(first.mainScroll)
        scroll.contentView.scroll(to: NSPoint(x: 0, y: 2400))
        scroll.reflectScrolledClipView(scroll.contentView)
        first.settle()
        try await first.settle(until: "the page moved past its first rows") { try topRow() > 30 }
        let left = try topRow()

        // A lazy stack's offsets depend on what it has made so far, so what is compared is the row at the top.
        let back = Hosted(ListDetailView(app: app, id: id))
        try await back.settle(until: "the page came back far down") { (back.mainScroll?.contentView.bounds.origin.y ?? 0) > 1000 }
        let again = try topRow()
        #expect(abs(again - left) <= 1, "left at row \(left), came back at row \(again)")
    }

    @Test("Back finds a company's Questions tab where it was left", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func companyKeepsItsPlace() async throws {
        let (app, temp) = try await app()
        _ = temp
        let company = try #require(app.companiesWithQuestions.max { $0.questions < $1.questions })
        app.setMemo("tab", CompanyScreen.Tab.questions.rawValue)
        let first = Hosted(CompanyScreen(app: app, id: company.id), height: 500)
        try await first.settle(until: "a page long enough to scroll") { (first.mainScroll?.documentView?.frame.height ?? 0) > 900 }
        let scroll = try #require(first.mainScroll)
        scroll.contentView.scroll(to: NSPoint(x: 0, y: 300))
        scroll.reflectScrolledClipView(scroll.contentView)
        first.settle()
        // Kept for the kind on screen at the page's role and level.
        #expect(app.pageMemo.keys.contains { $0.hasPrefix("scrollY.Questions.") }, "\(app.pageMemo.keys.sorted())")

        let back = Hosted(CompanyScreen(app: app, id: company.id), height: 500)
        try await back.settle(until: "came back at 300") { abs((back.mainScroll?.contentView.bounds.origin.y ?? 0) - 300) < 40 }
    }
}
