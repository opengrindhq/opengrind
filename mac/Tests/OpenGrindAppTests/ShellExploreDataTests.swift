import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The window's shell (⌘F, Random, the menus' rules, banners, the catalog's status), Explore's
/// list and filters, and how the app reads evidence and posts: the rules on their own first, then
/// on the real catalog.
@MainActor
@Suite("Shell, Explore and data")
struct ShellExploreDataTests {
    typealias Route = AppModel.Route

    private static func utc(_ y: Int, _ m: Int, _ d: Int) -> Date {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        return calendar.date(from: DateComponents(year: y, month: m, day: d, hour: 12))!
    }

    // MARK: - Rules

    @Test("A sync's outcome becomes what the footer says, and whether the server answered")
    func syncOutcomes() {
        let now = Self.utc(2026, 11, 8)
        let offline = CatalogSyncState.after(.offline, at: now)
        #expect(offline.state == .offline && !offline.reached)
        let refused = CatalogSyncState.after(.unusable("signature didn't verify"), at: now)
        #expect(refused.state == .failed("The update couldn't be verified") && refused.reached, "a refused pointer is never Up to date")
        let missing = CatalogSyncState.after(.retryLater("tags wasn't there"), at: now)
        #expect(missing.state == .failed("tags wasn't there") && missing.reached)
        #expect(CatalogSyncState.after(.applyFailed(count: 2, reason: "disk full"), at: now).state == .failed("disk full"))
        for outcome in [SyncOutcome.upToDate(seq: 3), .updated(seq: 4, shards: ["a"]), .rebuilt(seq: 5)] {
            let after = CatalogSyncState.after(outcome, at: now)
            #expect(after.state == .upToDate(now) && after.reached)
        }

        #expect(CatalogSyncState.offline.footerText(checks: true) == "Offline copy")
        #expect(CatalogSyncState.failed("x").footerText(checks: true) == "Couldn't update")
        #expect(CatalogSyncState.idle.footerText(checks: true) == "Checking…", "before the first check, not Offline copy")
        #expect(CatalogSyncState.idle.footerText(checks: false) == "This Mac's copy", "a launch that never checks")
        #expect(CatalogSyncState.upToDate(now).footerText(checks: true) == "Up to date")
        #expect(CatalogSyncState.syncing.footerHelp(checks: true) == "Checking for new questions and counts.")
        #expect(CatalogSyncState.upToDate(now).footerHelp(checks: true) == "Checked \(Format.dateTime(now)). Click to check again.", "nothing about how the data arrives")
        #expect(CatalogSyncState.offline.footerHelp(checks: true) == "Using the copy on this Mac. You're offline. Click to try again.")
        #expect(CatalogSyncState.failed("tags wasn't there").footerHelp(checks: true)
                == "Using the copy on this Mac. Tags wasn't there. Click to try again.")
        #expect(CatalogSyncState.sentence("already a sentence.") == "Already a sentence.")
        #expect(CatalogSyncState.sentence("") == "")
    }

    @Test("Coming back to the app checks an hour after a good check and ten minutes after a failed one")
    func syncDue() {
        let now = Self.utc(2026, 11, 8)
        #expect(!CatalogSyncState.isDue(.upToDate(now.addingTimeInterval(-3_000)), lastAttempt: nil, now: now))
        #expect(CatalogSyncState.isDue(.upToDate(now.addingTimeInterval(-3_600)), lastAttempt: nil, now: now))
        #expect(!CatalogSyncState.isDue(.failed("x"), lastAttempt: now.addingTimeInterval(-300), now: now))
        #expect(CatalogSyncState.isDue(.failed("x"), lastAttempt: now.addingTimeInterval(-600), now: now))
        #expect(CatalogSyncState.isDue(.offline, lastAttempt: now.addingTimeInterval(-900), now: now))
        #expect(!CatalogSyncState.isDue(.syncing, lastAttempt: nil, now: now))
        #expect(!CatalogSyncState.isDue(.idle, lastAttempt: nil, now: now), "the launch's own check comes first")
    }

    @Test("The Difficulty chip says what its choice lets in")
    func levelWords() {
        #expect(ExploreText.levelFilter(3) == "Hard and expert")
        #expect(ExploreText.levelFilter(1) == "Easy" && ExploreText.levelFilter(2) == "Medium")
    }

    // MARK: - On the real catalog

    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    @Test("A random pick's sheet goes over the page being browsed and names nothing; a question's own sheet keeps Random out",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func randomSheet() async throws {
        let (app, temp) = try await app()
        _ = temp
        let question = try #require(app.allEntries().first { $0.supports(.interview) }?.id)
        app.go(.explore)
        app.open(.question(question))
        app.startSession(on: question, kind: .interview)
        #expect(app.path == [.question(question)] && app.setup?.entry.id == question)
        app.startRandomInterview()
        #expect(app.setup?.isRandom == false, "nothing starts under a sheet that is up")
        app.closeStartSheet()
        app.go(.explore)
        app.startRandomInterview()
        #expect(app.path.isEmpty, "the page stays as it was (path \(app.path))")
        #expect(app.setup?.isRandom == true && app.setup?.kind == .interview && app.selectedProblemID == nil)
        #expect(app.setup?.title == ProblemPresentation.hiddenTitle)
    }

    @Test("Random on Explore draws from the list on screen", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func randomFromTheList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "sql")
        #expect(explore.count > 0)
        #expect(app.randomCandidates().allSatisfy { $0.category == "sql" })
        #expect(app.randomCandidates().count == explore.count)
        let only = try #require(explore.listedEntries().first)
        explore.search = only.title
        let listed = Set(explore.listedIDs())
        app.startRandom(.interview)
        #expect(listed.contains(app.setup?.entry.id ?? ""), "the pick is one of the \(listed.count) listed")
        app.go(.home)
        #expect(app.randomCandidates().count > explore.count, "off Explore, every question")
    }

    @Test("⌘F from another page opens Explore and asks its search for the focus until it has it",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func searchFromElsewhere() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.home)
        app.focusSearch()
        #expect(app.section == .explore && app.path.isEmpty)
        #expect(app.searchFocusPending, "waiting for the field that comes up with Explore")
        app.open(.question(try #require(app.allEntries(limit: 1).first?.id)))
        #expect(!app.searchFocusPending, "another page drops the request")
    }

    @Test("A search begun after a column was picked starts at the best match; a blank one filters nothing",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func searchOrder() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        explore.show(category: "dsa")
        explore.sort(by: .title)
        #expect(!explore.sortsByBestMatch)
        explore.search = "two"
        #expect(explore.sortsByBestMatch, "a new search starts at the best match")
        explore.sort(by: .level)
        explore.search = "two s"
        #expect(!explore.sortsByBestMatch, "a column picked during the search keeps sorting it")
        explore.search = ""
        explore.search = "   "
        #expect(!explore.sortsByBestMatch, "spaces aren't a search")
    }

    @Test("A title's third click puts the list back in its own order, and the list says what order that is",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func thirdClickGoesBack() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        explore.show(category: "dsa")
        #expect(explore.orderNote == "most asked first" && explore.query.sort == .timesAsked)

        explore.sort(by: .title)
        #expect(explore.arrow(for: .title) == "↑" && explore.orderNote == nil)
        explore.sort(by: .title)
        #expect(explore.arrow(for: .title) == "↓" && explore.query.reversed)
        explore.sort(by: .title)
        #expect(explore.query.sort == .timesAsked && !explore.query.reversed)
        #expect(explore.arrow(for: .title) == nil && explore.orderNote == "most asked first")

        explore.search = "two"
        #expect(explore.orderNote == "best match first")
        explore.sort(by: .level)
        explore.sort(by: .level)
        #expect(!explore.sortsByBestMatch && explore.query.sort == .difficulty && explore.orderNote == nil)
        explore.sort(by: .level)
        #expect(explore.sortsByBestMatch && explore.query.sort == .relevance && explore.orderNote == "best match first")

        explore.search = ""
        explore.show(category: "behavioural")
        #expect(explore.query.sort == .timesAsked && explore.orderNote == nil, "stories have no reports, so most asked would say nothing true")
    }

    @Test("A category opened from Home has nothing left over narrowing it", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func categoryFromHome() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        explore.show(category: "dsa")
        let whole = explore.count
        explore.search = "zzzz no such words"
        explore.level = 1
        explore.status = .solved
        #expect(explore.count == 0)
        explore.show(category: "dsa")
        #expect(explore.track == nil && explore.level == nil && explore.status == .any && explore.company == nil && explore.search.isEmpty)
        #expect(explore.count == whole && explore.category == "dsa")
    }

    @Test("Codebase opens on its With AI questions, and the Format filter lets the others in", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func codebaseOpensOnWithAI() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = app.exploreScreenModel()
        explore.show(category: "dsa")
        #expect(!explore.hasFormatFilter && !explore.query.withAI, "no other category has the filter")
        explore.show(category: "debug-review")
        #expect(explore.hasFormatFilter && explore.withAIOnly && explore.query.withAI)
        let withAI = try #require(app.repo).exploreIDs(explore.query)
        let offering = Set(try #require(app.repo).questionIDs(rids: withAI))
        #expect(!offering.isEmpty && offering.allSatisfy { app.entry($0)?.offersAI == true }, "every row offers a With AI format")
        explore.withAIOnly = false
        #expect(explore.count >= withAI.count && !explore.query.withAI, "Any lists the whole category")
        explore.category = "dsa"
        explore.category = "debug-review"
        #expect(explore.withAIOnly, "coming back to the category from another turns it on again")
        explore.clearFilters()
        #expect(!explore.withAIOnly, "Clear filters takes it off with the rest")
    }

    @Test("Includes narrows to Learn and Interview, offered only where a category mixes them", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func includesLearnAndInterview() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = try #require(app.repo)
        let explore = app.exploreScreenModel()
        explore.show(category: "dsa")
        #expect(explore.offersLessonFilter, "some DSA questions have lessons and some don't")
        let whole = explore.count
        explore.withLessonsOnly = true
        #expect(explore.query.modes == [.learn, .interview])
        #expect(explore.count > 0 && explore.count < whole)
        let listed = repo.questionIDs(rids: repo.exploreIDs(explore.query))
        #expect(listed.allSatisfy { app.entry($0).map { $0.supports(.learn) && $0.supports(.interview) } == true }, "every row opens both")
        #expect(explore.listedModes.contains(.learn) && explore.listedModes.contains(.interview), "Random offers what the rows have")
        explore.category = "sql"
        #expect(!explore.offersLessonFilter && explore.query.modes.isEmpty, "every SQL question has both, so the menu would filter nothing")
        explore.category = "debug-review"
        #expect(!explore.offersLessonFilter, "Codebase has no Learn")
        explore.category = "dsa"
        #expect(explore.withLessonsOnly && explore.count < whole, "the choice holds when coming back")
        explore.clearFilters()
        #expect(!explore.withLessonsOnly && explore.count == whole, "Clear filters takes it off with the rest")
    }

    @Test("A category with no questions is shown nowhere", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func emptyCategoriesHidden() async throws {
        let (app, temp) = try await app()
        _ = temp
        let all = try #require(app.repo?.categories())
        #expect(app.shownCategories == all.filter { $0.count > 0 })
        let explore = app.exploreScreenModel()
        explore.refreshIfNeeded()
        #expect(explore.categories.allSatisfy { $0.count > 0 })
        if let empty = all.first(where: { $0.count == 0 }) {
            explore.category = empty.id
            app.statusRevision += 1
            explore.refreshIfNeeded()
            #expect(explore.category == app.shownCategories.first?.id, "an empty category gives way to the first with questions")
        }
    }

    @Test("A question merged into another brings its solve and its mark, and Explore shows them at once",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func mergedQuestionInExplore() async throws {
        let (app, temp) = try await app()
        try await eventually { app.historyRead }
        let at = Self.utc(2026, 11, 8)
        var record = SessionRecord.practice(
            startedAt: at, problem: AppFixtures.dossier(), isRandom: false, language: .python, targetMinutes: 25, candidateName: nil, settings: app.settings)
        record.problem.id = "merged-away"
        let run = RunResult(status: .passed, language: .python, cases: [CaseResult(testID: "t", passed: true, visible: true, args: [], expected: 1, actual: 1)], wallTimeMs: 1)
        _ = try app.store.savePractice(record, outcome: PracticeOutcome(
            endedAt: at, timeTaken: 60, timerUsed: false, targetMinutes: 25, lastRun: PracticeRunTally(run, at: 60), lastSubmit: nil, runs: 1, submits: 0,
            finalCode: "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil))
        app.progress.marks["merged-away"] = .init(status: .attempted, at: at.addingTimeInterval(-900))
        await app.reloadHistory()
        let explore = app.exploreScreenModel()
        explore.category = "dsa"
        explore.refreshIfNeeded()
        // The filter's list is read when Explore is told, so it says what a list on screen shows.
        explore.status = .solved
        #expect(explore.count == 0)
        let catalog = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        try catalog.execute("INSERT INTO question_former VALUES ('merged-away', 'two-sum')")
        catalog.close()
        await app.afterCatalogChanged()
        #expect(app.status(of: "two-sum") == .solved)
        #expect(app.progressStore?.statuses()["two-sum"] == .solved && app.progressStore?.statuses()["merged-away"] == nil)
        #expect(app.repo?.questionIDs(rids: explore.table.ids) == ["two-sum"])
    }

    @Test("A tap, a vote or a report the outbox couldn't keep doesn't show as done, and says so",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func outboxFailures() async throws {
        let (app, temp) = try await app()
        _ = temp
        try await eventually { app.outbox != nil }
        try app.userStore?.database?.execute("ALTER TABLE outbox RENAME TO outbox_gone")
        await #expect(throws: (any Error).self) {
            try await app.tap(question: "two-sum", company: "acme", month: "2026-10", round: "coding", level: nil, location: nil, variant: nil)
        }
        #expect(app.progress.taps.isEmpty)
        await app.report(41, reason: "Not an interview")
        #expect(!app.progress.reportedExperiences.contains(41))
        #expect(app.appProblem?.hasPrefix("Your report couldn't be saved") == true)
        app.appProblem = nil
        await app.setHelpful(41, true)
        #expect(!app.progress.helpfulExperiences.contains(41))
        #expect(app.appProblem?.hasPrefix("Your vote couldn't be saved") == true)
        // A settings save that works clears its own problem, never this one.
        app.settings.appearance = app.settings.appearance == .dark ? .light : .dark
        #expect(app.appProblem != nil)
    }
}

@MainActor
@Suite("A catalog with no questions at all")
struct EmptyCatalogTests {
    @Test func exploreAndHomeSayThereIsNothingYetInsteadOfShowingBlankTables() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        // The built catalog this test runs on has questions: take them out of the category counts, as an unfilled catalog has.
        let file = try #require(app.catalogFile?.config.file)
        let database = try SQLiteDatabase(path: file.path)
        try database.execute("UPDATE category SET n = 0")
        app.catalogRevision += 1
        #expect(app.shownCategories.isEmpty)
        let explore = app.exploreScreenModel()
        #expect(!explore.hasNoQuestions, "not before the categories have been read: a first frame must not claim it")
        explore.refreshIfNeeded()
        #expect(explore.hasNoQuestions)
        let home = HomeData.read(app)
        #expect(home.isRead && home.categories.isEmpty)
        #expect(!HomeData().isRead)
    }
}
