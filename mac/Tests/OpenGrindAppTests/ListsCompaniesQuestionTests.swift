import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// What the Lists, Companies and question pages decide on their own: which lists a question shows first, what the month chart
/// names, how stored words read, and that pinning a company reads no list it doesn't have to.
@MainActor
@Suite("Lists, companies and the question page")
struct ListsCompaniesQuestionTests {
    private func view(_ id: String, kind: CatalogLists.Kind = .path, count: Int = 3, mine: Bool = false, company: String? = nil) -> ListView {
        let items = (0..<count).map { CatalogLists.Item(id: "q\($0)") }
        let rule = company.map { CatalogLists.Rule(company: $0, window: "12mo", size: 100) }
        return ListView(list: CatalogLists.List(id: id, name: id, kind: kind, description: "", items: items, rule: rule), members: nil, isMine: mine)
    }

    @Test func aQuestionsListsLeadWithYoursThenTheMostSpecific() {
        let lists: [QuestionListOrder.Item] = [
            (view("big", count: 500), nil), (view("small", count: 40), nil), (view("pinned", count: 900), nil),
            (view("mine", kind: .mine, count: 300, mine: true), nil), (view("tiny-co", kind: .company, count: 5, company: "tiny"), nil),
            (view("google", kind: .company, count: 400, company: "google"), nil), (view("amazon", kind: .company, count: 300, company: "amazon"), nil),
            (view("wide", count: 700), nil),
        ]
        let asked = ["google": 19, "tiny": 1, "amazon": 2]
        let ranked = QuestionListOrder.ranked(lists, first: ["pinned"], companies: ["amazon"]) { asked[$0] ?? 0 }
        #expect(ranked.map(\.list.id) == ["mine", "pinned", "amazon", "small", "big", "wide", "google", "tiny-co"],
                "yours, then a company you follow, then curated lists, then the company that asks it most")
        #expect(QuestionListOrder.shortList(ranked).map(\.list.id).contains("amazon"))
        let seven = Array(ranked.prefix(7))
        #expect(QuestionListOrder.shortList(seven).count == 7, "hiding one or two saves nothing")
    }

    @Test func aCompanyListIsOneChangeWithSectionsAndADescription() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let coding = (0..<500).map { "c\($0)" }
        let design = ["d1", "d2", "c3"]    // c3 is asked in both: it stays in the first section only
        let before = app.progressChanges
        let id = app.createList(
            named: "Amazon SDE II",
            sections: [(name: "Coding", questions: coding), (name: "System design", questions: design)])
        #expect(app.progressChanges == before + 1, "500 questions are one change to your lists, so one save")
        let list = app.progress.myLists.first { $0.id == id }
        #expect(list?.groups?.map(\.name) == ["Coding", "System design"])
        #expect(list?.groups?.first?.allItems.count == 500 && list?.groups?.last?.allItems.map(\.id) == ["d1", "d2"])
        #expect(list?.description == "", "a list of yours has no housekeeping text")
    }

    private func draft(atLevel: Bool = true, level: String = "SDE II") -> CompanyListDraft {
        CompanyListDraft(company: "amazon", companyName: "Amazon", family: "swe", band: "mid", level: level, atLevel: atLevel,
                         sections: [WorkKindSection(kind: .coding, categories: ["dsa"], count: 141), WorkKindSection(kind: .systemDesign, categories: ["system-design"], count: 15)],
                         makeGoal: false)
    }

    @Test func theCompanySheetSaysWhatItMakes() {
        #expect(draft().suggestedName == "Amazon SDE II")
        #expect(draft().subtitle == "Every question Amazon asks at SDE II, likeliest first.")
        #expect(draft().total == 156)
        #expect(draft().name(typed: "  ") == "Amazon SDE II", "an empty name is the suggested one")
        #expect(draft().name(typed: " Mine ") == "Mine")
        let whole = draft(atLevel: false, level: "Principal SDE")
        #expect(whole.suggestedName == "Amazon")
        #expect(whole.subtitle == "No report names Principal SDE yet, so this is every Amazon question, at every level.")
        #expect(draft(atLevel: false, level: "").subtitle == "Every question Amazon asks, likeliest first.")
        #expect(draft().copyNote == "Later changes to Amazon's questions won't change your copy.", "the goal sentence is its own line")
        #expect(GoalWords.replacing("Blind 75", with: "Amazon") == "This replaces Blind 75 as your goal. Your progress stays.")
        #expect(GoalWords.replacing("Amazon", with: "amazon") == "This replaces your current goal. Your progress stays.", "never Amazon with Amazon")
        #expect(CompanyListDraft.confirmTitle(makeGoal: false) == "Create list" && CompanyListDraft.confirmTitle(makeGoal: true) == "Make this my goal")
    }

    @Test func theQuestionsCaptionNamesTheLevelOrSaysThereIsNone() {
        #expect(CompanyPageWords.questionsCaption(company: "Amazon", level: "SDE II", atLevel: true) == "The ones likeliest to come up at SDE II first.")
        #expect(CompanyPageWords.questionsCaption(company: "Amazon", level: "Principal SDE", atLevel: false) == "No report names Principal SDE at Amazon yet, so these are all its questions.")
        #expect(CompanyPageWords.questionsCaption(company: "Stripe", level: "", atLevel: false) == "These are all of Stripe's questions, the likeliest to come up first.")
    }

    @Test func aCompanyListCannotTakeANameAnotherListHas() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.createList(named: "Amazon")
        #expect(!app.canCreateList(named: "Amazon"), "not saved as Amazon 2, a name nobody typed")
        #expect(!app.canCreateList(named: "  amazon "), "the same name whatever its case or spaces")
        #expect(app.canCreateList(named: "Amazon prep"))
        #expect(app.canCreateList(named: " "), "an empty field takes the suggested name")
    }

    @Test func aGoalFromACompanyRemembersItsCompanyRoleAndLevel() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let date = Date(timeIntervalSince1970: 2_000_000_000)
        let plain = app.createList(from: draft(), named: "", makeGoal: false, date: nil)
        #expect(app.progress.goal == nil && app.list(plain)?.name == "Amazon SDE II")
        #expect(!app.isGoal(company: "amazon", family: "swe", band: "mid"))

        let id = app.createList(from: draft(), named: "My Amazon", makeGoal: true, date: date)
        let goal = app.progress.goal
        #expect(goal?.list == id && goal?.title == "My Amazon" && goal?.date == date)
        #expect(goal?.company == "amazon" && goal?.family == "swe" && goal?.band == "mid")
        #expect(app.isGoal(company: "amazon", family: "swe", band: "mid"))
        #expect(!app.isGoal(company: "amazon", family: "swe", band: "senior"), "another level isn't the goal")
        #expect(!app.isGoal(company: "stripe", family: "swe", band: "mid"), "nor is another company")
        app.deleteMyList(id)
        #expect(!app.isGoal(company: "amazon", family: "swe", band: "mid"), "a goal whose list has gone has nothing to open")
    }

    @Test func openingACompanyLandsOnTheTabRoleAndLevelAsked() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.go(.companies)
        app.open(.company("amazon"))
        app.setMemo("tab", CompanyScreen.Tab.posts.rawValue)
        app.setMemo("kind", "system-design")
        let before = app.companyLandings
        app.openCompany("amazon", tab: .questions, family: "swe", band: "senior")
        #expect(app.memo("tab") == CompanyScreen.Tab.questions.rawValue && app.memo("family") == "swe" && app.memo("band") == "senior" && app.memo("kind") == nil, "a fresh open starts on the first kind")
        #expect(app.companyLandings == before + 1, "the page already on screen is told to read them")
        app.openCompany("stripe")
        #expect(app.path.last == .company("stripe") && app.memo("tab") == CompanyScreen.Tab.expect.rawValue && app.memo("family") == nil)
        #expect(app.companyLandings == before + 1)
    }

    @Test func theCacheLeavesOutPlansAndCompanyLists() {
        let heads: [CatalogLists.List] = [
            view("dsa-essential-150").list, view("company-amazon", kind: .company, company: "amazon").list,
            view("plan-amazon--swe--mid", kind: .plan).list, view("blind-75", kind: .classic).list,
        ]
        var cache = CatalogListCache()
        var reads: [String] = []
        func read(_ head: CatalogLists.List) -> ListView? {
            reads.append(head.id)
            return ListView(list: head, members: nil, isMine: false)
        }
        var headReads = 0
        func views(_ revision: Int) -> [String] {
            cache.views(revision: revision, heads: { headReads += 1; return heads }, read: read).map(\.id)
        }

        #expect(views(1) == ["dsa-essential-150", "blind-75"], "no plan and no company list, in the catalog's order")
        #expect(reads == ["dsa-essential-150", "blind-75"], "a hidden list is never read")
        #expect(views(1).count == 2 && headReads == 1, "the same catalog reads once")
        #expect(cache.view("dsa-essential-150", revision: 1)?.id == "dsa-essential-150")
        #expect(cache.view("plan-amazon--swe--mid", revision: 1) == nil)

        #expect(cache.view("dsa-essential-150", revision: 2) == nil, "a new catalog answers nothing from the old one")
        _ = views(2)
        #expect(headReads == 2 && reads.count == 4, "a new catalog reads again")
    }

    @Test("The month axis names months by the calendar and dates them by year")
    func monthAxis() {
        func months(from year: Int, month: Int, count: Int) -> [String] {
            (0..<count).map { i in
                let total = year * 12 + month - 1 + i
                return String(format: "%04d-%02d", total / 12, total % 12 + 1)
            }
        }
        // A year to November: every month named, the first month dated and January dated again.
        let year = months(from: 2025, month: 12, count: 12)
        let marks = MonthName.axis(months: year, cell: 24, gap: 4)
        #expect(marks.map(\.name) == ["Dec", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov"])
        #expect(marks[0].year == "2025" && marks[1].year == "2026", "December and January are 28 points apart: both years fit")
        #expect(marks.compactMap(\.year).count == 2)

        // Too narrow to name every month: the calendar's months, the same ones however the chart starts.
        let narrow = MonthName.axis(months: year, cell: 12, gap: 3)
        #expect(narrow.filter { !$0.name.isEmpty }.map(\.name) == ["Jan", "Mar", "May", "Jul", "Sep", "Nov"])
        #expect(narrow[0].year == nil, "a January one month on leaves no room to date the first month too")

        // No January on the axis: the first month carries the year.
        let summer = MonthName.axis(months: ["2026-06", "2026-07", "2026-08"], cell: 24, gap: 4)
        #expect(summer.map(\.year) == ["2026", nil, nil])

        // Years of months: one year label per January.
        let long = MonthName.axis(months: months(from: 2020, month: 3, count: 80), cell: 5, gap: 1)
        #expect(long.compactMap(\.year) == ["2020", "2021", "2022", "2023", "2024", "2025", "2026"])
    }

    @Test("The Asked at chart takes its heights and shades from the counts")
    func askedAtHeightsAndShades() {
        #expect(AskedAtMonths.shade(count: 0, peak: 12) == 0)
        #expect(AskedAtMonths.shade(count: 12, peak: 12) == 1)
        #expect(AskedAtMonths.shade(count: 1, peak: 12) > 0 && AskedAtMonths.shade(count: 1, peak: 12) < AskedAtMonths.shade(count: 5, peak: 12))
        #expect(AskedAtMonths.shade(count: 1, peak: 1) == 1)
        #expect(AskedAtMonths.barHeight(count: 28, peak: 28, tallest: 52) == 52)
        #expect(AskedAtMonths.barHeight(count: 14, peak: 28, tallest: 52) == 26)
        #expect(AskedAtMonths.barHeight(count: 1, peak: 500, tallest: 52) == 2, "a month with a report always shows")
        #expect(AskedAtMonths.barHeight(count: 0, peak: 28, tallest: 52) == 0)
        #expect(AskedAtMonths.gridWidth(months: 12, available: 1200) == 332)
        #expect(AskedAtMonths.gridWidth(months: 6, available: 1200) == 164)
        #expect(AskedAtMonths.gridWidth(months: 60, available: 3000) == 520 && AskedAtMonths.gridWidth(months: 60, available: 700) == 332)
        // Ten years of months never draw wider than their column.
        let decade = AskedAtMonths.gridWidth(months: 119, available: 900)
        let tight = AskedAtMonths.cells(months: 119, width: decade)
        #expect(AskedAtMonths.stripWidth(months: 119, cell: tight.cell, gap: tight.gap) <= decade)
        let narrow = AskedAtMonths.cells(months: 119, width: 200)
        #expect(AskedAtMonths.stripWidth(months: 119, cell: narrow.cell, gap: narrow.gap) <= 200)
        let long = AskedAtMonths.cells(months: 60, width: 520)
        #expect(long.cell * 60 + long.gap * 59 <= 520 && long.cell >= 2)
    }

    @Test("A company's month marks are drawn only from a split that matches its count")
    func monthSplitMatchesTheCount() {
        let now = EvidenceDate.parse("2026-11-09")!
        let split = ["2026-09": 2, "2026-10": 1, "2025-01": 4]
        let same = QuestionEvidence.CompanyCount(n: 7, last: nil, months: split, windowCounts: ["6mo": 3, "12mo": 3, "all": 7])
        #expect(same.monthSplit(in: .months12, now: now) == ["2026-09": 2, "2026-10": 1])
        #expect(same.monthSplit(in: .ever, now: now)?.count == 3)
        let off = QuestionEvidence.CompanyCount(n: 7, last: nil, months: split, windowCounts: ["6mo": 4, "12mo": 4, "all": 7])
        #expect(off.monthSplit(in: .months12, now: now) == nil, "months that disagree with the count are not drawn")
        let none = QuestionEvidence.CompanyCount(n: 3, last: nil, months: [:], windowCounts: ["6mo": 3, "12mo": 3, "all": 3])
        #expect(none.monthSplit(in: .months12, now: now) == nil, "no split by month: a dash")
    }

    @Test func storedStagesAndLevelsReadAsWords() {
        #expect(RoundWords.title(ofStage: "oa") == "Online assessment")
        #expect(RoundWords.title(ofStage: "phone") == "Phone screen")
        #expect(RoundWords.title(ofStage: "loop") == "The loop")
        #expect(RoundWords.title(ofStage: "coding") == "Coding", "an older word reads as the category")
        #expect(RoundWords.title(ofStage: "onsite") == "Onsite", "an unknown word is capitalised")
        let bands = ["mid": "Mid level", "entry": "Entry level"]
        #expect(RoundWords.title(ofLevel: "mid", names: bands) == "Mid level")
        #expect(RoundWords.title(ofLevel: "SDE II", names: bands) == "SDE II", "what someone typed stays")
    }

    @Test("Cancel on the Connecting card stops a practice from opening")
    func cancelledPracticeStaysShut() async throws {
        let temp = TemporaryDirectory()
        // A built catalog folder that holds the question (`--catalog-dir`), so its dossier is there to wait for.
        let folder = temp.url.appending(path: "built", directoryHint: .isDirectory)
        try AppFixtures.writeQuestion(id: "add-up", title: "Add Up", to: folder)
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false, catalogDirectory: folder)
        let entry = CatalogEntry(id: "add-up", title: "Add Up", difficulty: .easy, topics: [], modes: [.practice])
        let model = SetupModel(app: app, entry: entry, isRandom: false)
        model.kind = .practice
        let start = Task { await model.start() }
        while model.stage == .choosing { await Task.yield() }  // until it has reached the wait for the dossier
        #expect(model.stage == .loading)
        await model.cancel()
        #expect(model.stage == .choosing)
        await start.value
        #expect(app.practice == nil, "the room stays shut")
        #expect(model.stage == .choosing)
    }
}

@Suite("How a company's page says how often")
struct LoopWordsTests {
    @Test func bandsAreWords() {
        #expect(LoopWords.band(0.91) == .most && LoopWords.band(0.6) == .most)
        #expect(LoopWords.band(0.47) == .aboutHalf)
        #expect(LoopWords.band(0.17) == .sometimes && LoopWords.band(0.1) == .sometimes)
        #expect(LoopWords.band(0.09) == .rarely)
    }

    @Test func roundsAreSaidInPlainWords() {
        #expect(LoopWords.count(0.91) == "one" && LoopWords.count(1.1) == "one")
        #expect(LoopWords.count(1.5) == "one or two" && LoopWords.count(1.3) == "one or two")
        #expect(LoopWords.count(2) == "two" && LoopWords.count(2.6) == "two or three")
        #expect(LoopWords.count(0.6) == nil, "under three quarters of one the band says it")
        let kinds: [(name: String, perLoop: Double)] = [("Coding", 1.5), ("System design", 0.91), ("Low-level design", 0.62), ("Behavioural", 0.3), ("Machine learning", 0.4), ("Other", 0.05)]
        #expect(LoopWords.headline(kinds: kinds) == "Usually one or two coding rounds, then system design")
        #expect(LoopWords.detail(rounds: 4, kinds: kinds) == "Usually 4 rounds in all. Low-level design comes up in most loops, behavioural sometimes, machine learning in about half.")
        #expect(LoopWords.detail(rounds: nil, kinds: [("Other", 0.05)]) == nil, "a kind that comes up rarely is in the legend only")
        #expect(LoopWords.headline(kinds: [("Behavioural", 0.3)]) == nil)
        #expect(LoopWords.legend(1.5) == "one or two" && LoopWords.legend(0.91) == "most loops" && LoopWords.legend(0.3) == "sometimes")
        #expect(LoopWords.headline(kinds: [("Coding", 1), ("SQL", 0.9)]) == "Usually one coding round and one SQL round", "no kind counted, so none leads")
    }

    /// Amazon SDE II as the catalog describes it: each coding, design and low-level design round carries behavioural questions (`also`), and
    /// a round of only behavioural questions is in about three loops in ten. Figures are a fixture; `also` is set the way the
    /// catalog sets it.
    private static let amazonRounds: [(name: String, perLoop: Double, also: [String])] = [
        ("Coding", 1.65, ["Behavioural"]), ("System design", 0.89, ["Behavioural"]), ("Low-level design", 0.58, ["Behavioural"]), ("Behavioural", 0.31, []),
    ]

    @Test func amazonsBehaviouralQuestionsAreCountedInsideTheOtherRounds() {
        let inside = LoopWords.inside(kinds: Self.amazonRounds)
        #expect(inside.count == 1 && inside[0].name == "Behavioural")
        #expect(inside[0].hosts == ["Coding", "System design", "Low-level design"])
        #expect(abs(inside[0].perLoop - 0.934) < 0.001, "its own rounds plus a fifth of each round that carries it")
        #expect(LoopWords.band(inside[0].perLoop) == .most)
        #expect(LoopWords.band(0.31) == .sometimes, "the own-round figure alone was the old reading")
        let mix = Self.amazonRounds.map { (name: $0.name, perLoop: $0.perLoop) }
        #expect(LoopWords.headline(kinds: mix) == "Usually one or two coding rounds, then system design")
        #expect(LoopWords.detail(rounds: 4, kinds: mix, inside: inside)
            == "Usually 4 rounds in all. Low-level design comes up in about half. Behavioural questions come up in most loops, inside the coding, system design and low-level design rounds.")
        #expect(LoopWords.legend(0.31, inside: inside[0].perLoop) == "most loops")
        #expect(LoopWords.legend(1.65, inside: nil) == "one or two")
    }

    @Test func roundsSayWhatElseTheyAsk() {
        #expect(LoopWords.alsoAsks(["Behavioural"]) == "Also asks behavioural questions")
        #expect(LoopWords.alsoAsks(["Behavioural", "SQL"]) == "Also asks behavioural and SQL questions")
        #expect(LoopWords.alsoAsks([]) == nil)
        #expect(LoopWords.alsoAsks(["Other"]) == nil, "other says nothing to prepare for")
    }

    @Test func otherCompaniesReadAsBefore() {
        // Google L4, Meta E5 and Microsoft SWE II: rounds with no `also` change nothing.
        let google: [(name: String, perLoop: Double, also: [String])] = [("Coding", 2.12, []), ("Behavioural", 0.93, []), ("System design", 0.1, [])]
        #expect(LoopWords.inside(kinds: google).isEmpty)
        let googleMix = google.map { (name: $0.name, perLoop: $0.perLoop) }
        #expect(LoopWords.headline(kinds: googleMix) == "Usually two coding rounds, then behavioural")
        #expect(LoopWords.detail(rounds: 4, kinds: googleMix, inside: []) == LoopWords.detail(rounds: 4, kinds: googleMix))
        let meta: [(name: String, perLoop: Double)] = [("Coding", 1.5), ("System design", 1.0), ("Behavioural", 1.0)]
        #expect(LoopWords.headline(kinds: meta) == "Usually one or two coding rounds, then system design and behavioural")
        let microsoft: [(name: String, perLoop: Double)] = [("Coding", 1.55), ("System design", 1.28), ("Low-level design", 0.38), ("Behavioural", 0.28)]
        #expect(LoopWords.detail(rounds: 4, kinds: microsoft)?.contains("behavioural sometimes") == true)
        // The same Microsoft figures where system design carries behavioural questions: said once, inside that round.
        let carrying: [(name: String, perLoop: Double, also: [String])] = [("Coding", 1.55, []), ("System design", 1.28, ["Behavioural"]), ("Low-level design", 0.38, []), ("Behavioural", 0.28, [])]
        let inside = LoopWords.inside(kinds: carrying)
        let detail = LoopWords.detail(rounds: 4, kinds: microsoft, inside: inside)
        #expect(detail?.hasSuffix("Behavioural questions come up in about half, inside the system design round.") == true)
        #expect(detail?.contains("behavioural sometimes") == false)
    }
}
