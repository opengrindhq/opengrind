import AppKit
import Foundation
import Testing

import OpenGrindSession
import SwiftUI
@testable import OpenGrindApp

@Suite struct SidebarCompaniesTests {
    private func entry(_ name: String, _ questions: Int = 10, weight: Int = 0) -> CompanyBrowse.Entry {
        .init(id: name.lowercased(), name: name, questions: questions, weight: weight)
    }

    @Test func theCompaniesSearchPutsTheClosestNameFirstAndKeepsOtherNames() {
        let all = [entry("Metaverse Labs", 900), entry("Meta", 40), entry("Facebook", 2_000)]
        #expect(CompanyBrowse.searchResults(all, query: "meta").map(\.name) == ["Meta", "Metaverse Labs", "Facebook"],
                "the exact name above a larger one that only begins with it; a company found by another name still shows, last")
    }

    @Test func mostAskedFollowsTheNumberOnTheRow() {
        let all = [entry("Amazon", 2_372, weight: 900), entry("Google", 2_412, weight: 100), entry("Accenture", 296, weight: 800), entry("TCS", 497, weight: 10)]
        #expect(CompanyBrowse.ordered(all, by: .mostAsked).map(\.name) == ["Google", "Amazon", "TCS", "Accenture"])
        #expect(CompanyBrowse.byQuestions(all).map(\.questions) == [2_412, 2_372, 497, 296])
        let tied = [entry("Zeta", 5, weight: 1), entry("Alpha", 5, weight: 1), entry("Mid", 5, weight: 9)]
        #expect(CompanyBrowse.ordered(tied, by: .mostAsked).map(\.name) == ["Mid", "Alpha", "Zeta"], "a tie goes to the weight, then the name")
    }

    // MARK: The Companies page

    private var sample: [CompanyBrowse.Entry] {
        [entry("Google", 2_412, weight: 100), entry("amazon", 2_372, weight: 900), entry("Meta", 1_556), entry("Bravo", 12), entry("Ghost Co", 0)]
    }
    private var withQuestions: [CompanyBrowse.Entry] { sample.filter { $0.questions > 0 } }

    /// The page with `order` picked before `search` was typed, or, with `pickedDuringSearch`, after.
    private func page(pinned: Set<String> = [], show: CompanyBrowse.Show = .all, order: CompanyBrowse.Order = .mostAsked,
                      search: String? = nil, pickedDuringSearch: Bool = false) -> CompanyBrowse.Page {
        var choices = CompanyBrowse.Choices()
        choices.show = show
        choices.pick(order)
        if let search { choices.type(search) }
        if pickedDuringSearch { choices.pick(order) }
        return CompanyBrowse.page(all: CompanyBrowse.ordered(withQuestions, by: order), everyone: sample, pinned: pinned, choices: choices,
                           matches: search.map { query in
                               CompanyBrowse.searchResults(sample.filter { CatalogRepository.searchWords(query).allSatisfy($0.name.lowercased().contains) }, query: query)
                           })
    }

    @Test func theOrderIsMostAskedOrAToZAndTheSameInBothCards() {
        #expect(page().all.map(\.name) == ["Google", "amazon", "Meta", "Bravo"], "most questions first, by default")
        #expect(page(order: .name).all.map(\.name) == ["amazon", "Bravo", "Google", "Meta"], "A to Z in any case")
        let pins: Set<String> = ["meta", "amazon"]
        #expect(page(pinned: pins).pinned.map(\.name) == ["amazon", "Meta"])
        #expect(page(pinned: pins, order: .name).pinned.map(\.name) == ["amazon", "Meta"])
        #expect(page(pinned: ["meta", "bravo", "google"], order: .name).pinned.map(\.name) == ["Bravo", "Google", "Meta"])
        #expect(page(pinned: ["meta", "bravo", "google"]).pinned.map(\.name) == ["Google", "Meta", "Bravo"])
        let twins = [CompanyBrowse.Entry(id: "b", name: "Same", questions: 1), CompanyBrowse.Entry(id: "a", name: "same", questions: 1)]
        #expect(CompanyBrowse.ordered(twins, by: .name).map(\.id) == ["a", "b"], "one name keeps a fixed place")
    }

    @Test func pinnedShowsOnlyThePinnedAndAllStillHasThem() {
        let all = page(pinned: ["meta", "ghost co"])
        #expect(all.pinned.map(\.name) == ["Meta", "Ghost Co"], "a pinned company with no questions is still in Pinned")
        #expect(all.all.contains { $0.id == "meta" }, "All is every company with questions, the pinned ones too")
        #expect(!all.all.contains { $0.id == "ghost co" }, "All lists only companies with questions")
        let pinned = page(pinned: ["meta", "ghost co"], show: .pinned)
        #expect(pinned.all.isEmpty && pinned.pinned.map(\.id) == ["meta", "ghost co"])
    }

    @Test func theSearchFiltersBothCardsClosestNameFirst() {
        let found = page(pinned: ["google"], order: .name, search: "g")
        #expect(found.all.map(\.name) == ["Google", "Ghost Co"], "closest name first, the order waiting; a company with no questions is found")
        #expect(found.pinned.map(\.name) == ["Google"])
        #expect(page(pinned: ["meta"], search: "g").pinned.isEmpty, "no pinned match leaves Pinned empty")
        #expect(page(pinned: ["google"], show: .pinned, search: "g").all.isEmpty)
        #expect(page(search: "zzz") == CompanyBrowse.Page(pinned: [], all: []))
    }

    @Test func anOrderPickedDuringASearchSortsItsMatchesAndTheMenuSaysSo() {
        #expect(page(pinned: ["google"], order: .name, search: "g", pickedDuringSearch: true).all.map(\.name) == ["Ghost Co", "Google"],
                "A to Z picked while searching sorts what was found, as Explore's sort does")
        #expect(page(pinned: ["google", "ghost co"], order: .name, search: "g", pickedDuringSearch: true).pinned.map(\.name) == ["Ghost Co", "Google"])
        var choices = CompanyBrowse.Choices()
        choices.pick(.name)
        #expect(choices.orderTitle == "A to Z")
        choices.type("g")
        #expect(choices.sortsByBestMatch && choices.orderTitle == "Best match", "a search begun leads with the closest name, and the menu says so")
        choices.pick(.name)
        #expect(!choices.sortsByBestMatch && choices.orderTitle == "A to Z")
        choices.type("go")
        #expect(!choices.sortsByBestMatch, "typing more keeps the order picked for this search")
        choices.pickBestMatch()
        #expect(choices.sortsByBestMatch)
        choices.pick(.mostAsked)
        choices.type("")
        #expect(!choices.sortsByBestMatch && choices.orderTitle == "Most asked first", "a cleared search shows the order")
        choices.type("a")
        #expect(choices.sortsByBestMatch, "a new search starts at the closest name again")
        let back = CompanyBrowse.Choices(memo: choices.memo.compactMapValues { $0 })
        #expect(back == choices, "the memo holds every choice")
    }

    @Test func eachCardHeadingCountsInWords() {
        #expect(CompaniesView.countLabel(1) == "1 company")
        #expect(CompaniesView.countLabel(1_900) == "1,900 companies")
    }

    @Test func nothingPinnedHasNoPinnedCard() {
        #expect(page().pinned.isEmpty && !page().all.isEmpty, "All has no Pinned card above it")
        #expect(page(show: .pinned) == CompanyBrowse.Page(pinned: [], all: []), "Pinned has nothing, and says so")
    }

    @Test func setAGoalFindsEveryMatchingCompanyWithQuestionsAndNoneForNothingTyped() {
        let all = [entry("Bear Bank", weight: 1), entry("Amazon", weight: 9), entry("Cabana", weight: 50), entry("Amazing Co", weight: 3),
                   entry("Ambar", 0, weight: 99), entry("Adama", weight: 2), entry("Mama Mia", weight: 4), entry("Alabama", weight: 5), entry("Zed")]
        #expect(CompanyBrowse.search(all, matching: "").isEmpty)
        #expect(CompanyBrowse.search(all, matching: "   ").isEmpty)
        #expect(CompanyBrowse.search(all, matching: "ama").map(\.name) == ["Amazon", "Amazing Co"],
                "the starts of words, heaviest first; a match inside a word is no match; none without questions")
        let many = (1...7).map { entry("Bank \($0)", weight: $0) } + [entry("Bank", weight: 0), entry("Banker Co", weight: 99), entry("Citibank", weight: 99)]
        #expect(CompanyBrowse.search(many, matching: "bank").map(\.name) == ["Bank", "Bank 7", "Bank 6", "Bank 5", "Bank 4", "Bank 3", "Bank 2", "Bank 1", "Banker Co"], "the name typed, then whole words, then the starts of words; nothing is cut off")
        #expect(CompanyBrowse.search(all, matching: "AMAZ").map(\.name) == ["Amazon", "Amazing Co"], "any case")
        #expect(CompanyBrowse.search(all, matching: "ambar").isEmpty, "a company with no questions isn't offered")
        #expect(CompanyBrowse.search(all, matching: "nothing").isEmpty)
    }

    @Test func daysLeftReadsAsAPersonWouldSayIt() {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        let now = Date(timeIntervalSince1970: 1_800_000_000)
        func later(_ days: Int) -> Date { calendar.date(byAdding: .day, value: days, to: now)! }
        #expect(GoalDays.left(until: later(12), from: now, calendar: calendar) == "12 days left")
        #expect(GoalDays.left(until: later(1), from: now, calendar: calendar) == "1 day left")
        #expect(GoalDays.left(until: now, from: now, calendar: calendar) == "Today")
        #expect(GoalDays.left(until: later(-3), from: now, calendar: calendar) == "Date passed")
    }

    @Test func theSidebarStopsAtTheNarrowestWidthThatFits() {
        let fitted = SidePanelWidth.sidebar.fitting(content: 201.2)
        #expect(fitted.min == 202, "rounded up, so nothing is cut by a fraction")
        #expect(fitted.resolve(150, available: 1400) == 202, "a drag can't take it narrower")
        #expect(fitted.resolve(300, available: 1400) == 300, "wider is free")
        #expect(SidePanelWidth.sidebar.fitting(content: 20).min == 160, "never absurdly narrow")
        #expect(SidePanelWidth.sidebar.fitting(content: 900).min == SidePanelWidth.sidebar.max, "never past its maximum")
        #expect(SidePanelWidth.sidebar.fitting(content: 250).ideal == 250, "it starts at least as wide as it needs")
        #expect(fitted.key == SidePanelWidth.sidebar.key, "the width is still kept in one place")
    }
}

/// The right-click menu on an Explore row offers only what can be done for that question.
@MainActor
@Suite("Explore row menu", .serialized)
struct ExploreMenuTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func titles(_ menu: NSMenu?) -> [String] { menu?.items.filter { !$0.isSeparatorItem }.map(\.title) ?? [] }

    @Test("A question gets Open, its sessions, Mark as and Add to list; a card only Open and Add to list",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func offersWhatCanBeDone() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "dsa")
        let coding = try #require((0..<explore.count).lazy.compactMap { explore.table.row(at: $0) }.first { $0.modes.contains(.practice) && $0.catalogStatus != "reported" })
        let codingMenu = titles(explore.menu(for: coding))
        #expect(codingMenu.first == "Open")
        #expect(codingMenu.contains("Practice") && codingMenu.contains("Mark as") && codingMenu.contains("Add to list"))
        #expect(!codingMenu.contains("Rename…") && !codingMenu.contains("Follow"))

        explore.show(category: "fundamentals")
        let card = try #require(explore.table.row(at: 0))
        let cardMenu = titles(explore.menu(for: card))
        #expect(!cardMenu.contains("Mark as"), "a card has its own marks")
        #expect(cardMenu.contains("Open") && cardMenu.contains("Add to list"))
    }

    @Test("Mark as sets the mark and Add to list adds to a list of yours",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func actsOnTheQuestion() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "dsa")
        let row = try #require((0..<explore.count).lazy.compactMap { explore.table.row(at: $0) }.first { $0.catalogStatus != "reported" })
        let list = app.createList(named: "Mine")
        let menu = try #require(explore.menu(for: row))
        let mark = try #require(menu.items.first { $0.title == "Mark as" }?.submenu)
        let solved = try #require(mark.items.first { $0.title == "Solved" })
        _ = solved.target?.perform(solved.action)
        #expect(app.progress.marks[row.id]?.status == .solved)
        let add = try #require(explore.menu(for: row)?.items.first { $0.title == "Add to list" }?.submenu)
        let mine = try #require(add.items.first { $0.title == "Mine" })
        _ = mine.target?.perform(mine.action)
        #expect(app.progress.myLists.first { $0.id == list }?.allItems.contains { $0.id == row.id } == true)
    }
}

/// The sidebar measures its own rows for its narrowest width.
@MainActor
@Suite("Sidebar fit", .serialized)
struct SidebarFitTests {
    private final class Box { var fit: CGFloat = 0 }

    private func measure(_ app: AppModel, proposed: CGFloat) -> CGFloat {
        let box = Box()
        let root = AppSidebar(app: app).onPreferenceChange(SidebarFitKey.self) { box.fit = $0 }.frame(width: proposed, height: 800)
        let host = NSHostingView(rootView: root)
        host.frame = NSRect(x: 0, y: 0, width: proposed, height: 800)
        let window = NSWindow(contentRect: host.frame, styleMask: [.titled], backing: .buffered, defer: false)
        window.contentView = host
        host.layoutSubtreeIfNeeded()
        RunLoop.current.run(until: Date().addingTimeInterval(0.3))
        return box.fit
    }

    @Test("The fit is what the rows need, whatever width they are offered")
    func fitDoesNotFollowTheOffer() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        let list = app.createList(named: "Mine")
        app.togglePin(list)
        let bare = measure(app, proposed: 230)
        app.setGoal(title: "Sample goal", list: list, date: Date().addingTimeInterval(12 * 86_400))
        #expect(bare == measure(app, proposed: 230), "bare \(bare), with a goal \(measure(app, proposed: 230))")
        let narrow = measure(app, proposed: 230), wide = measure(app, proposed: 400)
        #expect(narrow > 100 && narrow == wide, "narrow \(narrow), wide \(wide)")
        #expect(narrow + 24 <= 210, "about the width of Share your interview: \(narrow + 24)")
        #expect(narrow + 24 < 228, "less than the usual width: \(narrow + 24)")
    }
}
