import AppKit
import Foundation
@testable import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// The rules of the column of subjects that need no catalog.
@Suite("Explore's column of subjects, by rule")
@MainActor
struct ExploreSubjectRuleTests {
    private func track(_ id: String, count: Int = 3) -> CatalogRepository.Track { .init(id: id, name: id, categoryID: "fundamentals", count: count) }

    @Test("Fundamentals' subjects go under their four headings in the column's order, and one the app doesn't know joins the last")
    func groups() {
        let ids = ["data-tools", "stats", "engineering", "ml-theory", "web", "csharp", "kotlin", "go", "c-cpp", "javascript", "java", "python",
                   "concepts", "oop", "databases", "networks", "os"]
        let groups = ExploreModel.subjectGroups(category: "fundamentals", tracks: ids.map { track($0) })
        #expect(groups.map(\.name) == ["CS BASICS", "LANGUAGES", "WEB AND PRACTICE", "DATA AND ML"])
        #expect(groups.map { $0.subjects.map(\.id) } == [
            ["os", "networks", "databases", "oop", "concepts"],
            ["python", "java", "javascript", "c-cpp", "go", "kotlin", "csharp"],
            ["web", "engineering"],
            ["ml-theory", "stats", "data-tools"],
        ])
        #expect(groups.flatMap(\.subjects).count == 17)

        let withNew = ExploreModel.subjectGroups(category: "fundamentals", tracks: [track("os"), track("rust")])
        #expect(withNew.map(\.name) == ["CS BASICS", "DATA AND ML"], "a heading with nothing under it isn't shown")
        #expect(withNew.last?.subjects.map(\.id) == ["rust"], "a subject the app doesn't name is never out of reach")

        let design = ExploreModel.subjectGroups(category: "system-design", tracks: [track("hld"), track("ml")])
        #expect(design.count == 1 && design[0].name == nil && design[0].subjects.map(\.id) == ["hld", "ml"])
        #expect(ExploreModel.subjectGroups(category: "system-design", tracks: []).isEmpty)
    }

    @Test("Only System Design and Fundamentals have the column")
    func whichCategories() {
        #expect(ExploreModel.usesSubjectColumn("system-design") && ExploreModel.usesSubjectColumn("fundamentals"))
        for chips in ["dsa", "lld", "sql", "behavioural"] { #expect(!ExploreModel.usesSubjectColumn(chips)) }
    }

    @Test("The column is as wide at any width as the drawing says, and doesn't change when a card opens")
    func columnWidth() {
        #expect(ExploreLayout.subjectColumnWidth(content: 800, kind: .questions) == 200)
        #expect(ExploreLayout.subjectColumnWidth(content: 1500, kind: .questions) == 240)
        #expect(ExploreLayout.subjectColumnWidth(content: 3000, kind: .questions) == 280)
        #expect(ExploreLayout.subjectColumnWidth(content: 800, kind: .cards) == 210)
        #expect(ExploreLayout.subjectColumnWidth(content: 1200, kind: .cards) == 240)
        #expect(ExploreLayout.subjectColumnWidth(content: 3000, kind: .cards) == 280)
    }

    @Test("With a card open at the smallest window the column gives way, and it stays at the usual size")
    func columnFits() {
        let column = ExploreLayout.subjectColumnWidth(content: 836, kind: .cards)
        #expect(!ExploreLayout.subjectColumnFits(main: 500, column: column, cardOpen: true), "the table would be too narrow to read")
        #expect(ExploreLayout.subjectColumnFits(main: 836, column: column, cardOpen: true))
        #expect(ExploreLayout.subjectColumnFits(main: 500, column: column, cardOpen: false), "with no card, it is always there")
    }

    @Test("A narrow table keeps who asks a question longer than when it was last asked")
    func companiesOutlastLastAsked() {
        let narrow = ExploreLayout(width: 608)
        #expect(narrow.showsCompanies && !narrow.showsLastAsked)
    }

    @Test("Only a launch on the Mac's own data folder keeps the subject in the Mac's preferences")
    func memoryStore() {
        #expect(ExploreSubjectMemory.forData(at: OpenGrindPaths.standard.root).defaults === UserDefaults.standard)
        let elsewhere = FileManager.default.temporaryDirectory.appending(path: "opengrind-\(UUID().uuidString)", directoryHint: .isDirectory)
        #expect(ExploreSubjectMemory.forData(at: elsewhere).defaults == nil)
    }

    @Test("A column that runs past its window says so: the edge with more beyond it fades, and the end of it doesn't")
    func columnSaysMoreIsBelow() {
        let top = ScrollOverflow.reaches(offset: 0, shown: 560, whole: 722)
        #expect(!top.before && top.after, "the smallest window cuts Fundamentals' column above its last group")
        let end = ScrollOverflow.reaches(offset: 162, shown: 560, whole: 722)
        #expect(end.before && !end.after)
        let fits = ScrollOverflow.reaches(offset: 0, shown: 800, whole: 722)
        #expect(!fits.before && !fits.after)
    }

    @Test("A long subject's name wraps in the column instead of being cut")
    func longNameWraps() {
        func height(_ name: String) -> CGFloat {
            NSHostingController(rootView: SubjectRow(name: name, count: 52, selected: false, padding: 8) {}.frame(width: 200))
                .sizeThatFits(in: CGSize(width: 200, height: 400)).height
        }
        #expect(height("Machine Learning System Design") > height("Storage") + 10, "at the column's narrowest the name takes a second line")
    }

    @Test("A card's row gives the name the room its short columns don't use, and they still hold their widest words")
    func cardColumnsAreSnug() {
        let layout = ExploreLayout(width: 480, kind: .cards)
        #expect(layout.level.upperBound - layout.level.lowerBound <= 76 && layout.progress.upperBound - layout.progress.lowerBound <= 90)
        #expect(layout.title.upperBound - layout.title.lowerBound >= 195, "beside a card at the smallest window a name keeps about 40 points more than the old fixed columns left it, inside the row's insets")
        let pill = (1...4).map { ExploreDrawing.width(ExploreText.level($0), font: ExploreDrawing.pillFont) + 16 }.max() ?? 0
        #expect(pill <= layout.level.upperBound - layout.level.lowerBound)
        let marks = [nil, CardMark.not, .partly, .knew].map { ExploreDrawing.width(RoomState.card($0).title, font: ExploreDrawing.bodyFont) }
        #expect((marks.max() ?? 0) <= layout.progress.upperBound - layout.progress.lowerBound)
        let header = ExploreDrawing.width("Difficulty ↑", font: .systemFont(ofSize: 12.5))
        #expect(header <= layout.level.upperBound - layout.level.lowerBound)
        #expect(ExploreLayout(width: 480).level.upperBound - ExploreLayout(width: 480).level.lowerBound == 96, "questions keep theirs")
    }

    @Test("A list of cards from several subjects names each card's subject; one subject's list doesn't repeat it")
    func mixedListsNameTheSubject() {
        for width: CGFloat in [560, 700, 1100, 1600] {
            let mixed = ExploreLayout(width: width, kind: .cards, mixesSubjects: true)
            #expect(mixed.showsSubject)
            #expect(mixed.title.upperBound <= mixed.subject.lowerBound && mixed.subject.upperBound <= mixed.level.lowerBound)
            #expect(mixed.progress.upperBound == width - ExploreLayout.trailing - ExploreLayout.contentInset, "the mark ends where every row's content does")
            #expect(!ExploreLayout(width: width, kind: .cards).showsSubject)
            #expect(!ExploreLayout(width: width, mixesSubjects: true).showsSubject, "only cards")
        }
        #expect(!ExploreLayout(width: 480, kind: .cards, mixesSubjects: true).showsSubject, "too narrow: the name keeps the room")
        #expect(ExploreGrid(width: 900, kind: .cards, mixesSubjects: true).cell.showsSubject)
    }

    @Test("Opening a card moves no tab: the gaps are worked out for the room beside a card either way")
    func tabsStayPut() {
        let panel = SidePanelWidth.cardPanel
        let items: CGFloat = 353
        for page: CGFloat in [863, 1000, 1290, 2000] {
            for stored in [panel.min, panel.ideal, panel.max] {
                let card = panel.resolve(stored, available: page)
                let closed = page - 2 * Metrics.pageMargin
                let open = closed - card - 1
                let gapClosed = SpreadRow.gap(widest: 28, tightest: 10, items: items, count: 6,
                                              room: closed - ExploreTabs.reserve(cardOpen: false, pageWidth: page, cardWidth: stored))
                let gapOpen = SpreadRow.gap(widest: 28, tightest: 10, items: items, count: 6,
                                            room: open - ExploreTabs.reserve(cardOpen: true, pageWidth: page, cardWidth: stored))
                #expect(gapClosed == gapOpen, "at \(page) with the card at \(stored)")
            }
        }
        #expect(ExploreTabs.reserve(cardOpen: false, pageWidth: 0, cardWidth: panel.ideal) == 0, "nothing is taken before the page is measured")
    }

    @Test("The tab row takes the width it is offered, so a reserve for a card that isn't open is taken from the page, not from the tabs")
    func tabRowFillsItsWidth() {
        let items = 6, item: CGFloat = 50
        for (width, reserve) in [(CGFloat(1000), CGFloat(441)), (1000, 0), (620, 441)] {
            let seen = Placed()
            let row = SpreadRow(widest: 28, tightest: 10, reserve: reserve) {
                ForEach(0..<items, id: \.self) { index in
                    Color.clear.frame(width: item, height: 20)
                        .onGeometryChange(for: CGFloat.self) { $0.frame(in: .global).minX } action: { seen.minX[index] = $0 }
                }
            }
            let hosted = Hosted(row.frame(maxWidth: .infinity, alignment: .leading), width: width, height: 40)
            hosted.settle()
            let gap = SpreadRow.gap(widest: 28, tightest: 10, items: CGFloat(items) * item, count: items, room: width - reserve)
            let first = seen.minX[0] ?? -1, second = seen.minX[1] ?? -1
            #expect(abs(second - first - item - gap) < 0.5, "at \(width) with \(reserve) kept for a card: gap \(second - first - item), not \(gap)")
        }
    }

    @Test("Without its own store the memory keeps nothing; with one, a new model finds it")
    func memory() throws {
        let suite = "explore.subjects.test.\(UUID().uuidString)"
        let defaults = try #require(UserDefaults(suiteName: suite))
        defer { defaults.removePersistentDomain(forName: suite) }
        ExploreSubjectMemory(defaults: nil).save(["fundamentals": "go"])
        #expect(ExploreSubjectMemory(defaults: nil).load().isEmpty)
        ExploreSubjectMemory(defaults: defaults).save(["fundamentals": "go"])
        #expect(ExploreSubjectMemory(defaults: defaults).load() == ["fundamentals": "go"])
    }
}

/// The column of subjects on the bundled catalog.
@Suite("Explore's column of subjects", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
@MainActor
struct ExploreSubjectsTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func explore(_ app: AppModel, _ category: String) -> ExploreModel {
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: category)
        return explore
    }

    @Test("A first visit starts on the column's top subject, and there is never a whole category to be on")
    func firstVisit() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "system-design")
        #expect(explore.showsSubjectColumn && !explore.showsTrackChips)
        let first = try #require(explore.subjects.first?.id)
        #expect(explore.track == first && explore.selectedSubject == first)
        #expect(explore.heading == explore.subjects.first?.name)
        explore.track = nil
        #expect(explore.track == first, "no All: the page comes back to a subject")

        explore.show(category: "fundamentals")
        #expect(explore.track == "os", "the top of the column, not Review, which is empty until a card is marked")
        #expect(explore.kind == .cards && explore.query.sort == .difficulty, "cards start easiest first")
        #expect(explore.arrow(for: .level) == "↑", "and Difficulty's arrow says so")
        explore.show(category: "dsa")
        #expect(explore.track == nil && explore.showsTrackChips && !explore.showsSubjectColumn, "DSA keeps its chips and All")
    }

    @Test("Each category keeps its subject through a trip elsewhere, however it is come back to")
    func remembered() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "system-design")
        let second = try #require(explore.subjects.dropFirst().first?.id)
        explore.chooseSubject(second)
        explore.category = "fundamentals"
        explore.chooseSubject("go")
        explore.category = "dsa"
        explore.category = "system-design"
        #expect(explore.track == second)
        explore.show(category: "fundamentals")
        #expect(explore.track == "go", "Home's card lands on it too")
        explore.chooseSubject(ExploreModel.reviewTrack)
        explore.show(category: "dsa")
        explore.show(category: "fundamentals")
        #expect(explore.track == ExploreModel.reviewTrack)
    }

    @Test("The subject is kept across launches where the memory has a store, and one gone from the catalog gives way to the first")
    func acrossLaunches() async throws {
        let (app, temp) = try await app()
        _ = temp
        let suite = "explore.subjects.test.\(UUID().uuidString)"
        let defaults = try #require(UserDefaults(suiteName: suite))
        defer { defaults.removePersistentDomain(forName: suite) }
        let memory = ExploreSubjectMemory(defaults: defaults)

        let before = ExploreModel(app: app, subjectMemory: memory)
        before.refreshIfNeeded()
        before.show(category: "fundamentals")
        before.chooseSubject("java")
        let after = ExploreModel(app: app, subjectMemory: memory)
        after.refreshIfNeeded()
        after.show(category: "fundamentals")
        #expect(after.track == "java")

        memory.save(["fundamentals": "no-such-subject"])
        let stale = ExploreModel(app: app, subjectMemory: memory)
        stale.refreshIfNeeded()
        stale.show(category: "fundamentals")
        #expect(stale.track == "os")

        // The app's own model, on a data folder of its own, has no store at all, so it can't reach the Mac's preferences.
        let own = explore(app, "fundamentals")
        #expect(own.subjectMemory.defaults == nil)
        own.chooseSubject("kotlin")
        #expect(own.track == "kotlin")
    }

    @Test("On cards the first click on Difficulty turns the list around, and the next puts it back")
    func cardsDifficultyClicks() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "fundamentals")
        let start = explore.listedIDs()
        explore.sort(by: .level)
        #expect(explore.query.sort == .difficulty && explore.query.reversed && explore.arrow(for: .level) == "↓")
        #expect(explore.listedIDs() != start, "the click changes the order")
        explore.sort(by: .level)
        #expect(!explore.query.reversed && explore.arrow(for: .level) == "↑" && explore.listedIDs() == start)
        explore.sort(by: .title)
        explore.sort(by: .title)
        explore.sort(by: .title)
        #expect(explore.query.sort == .difficulty && !explore.query.reversed, "a title's third click is the list's own order, easiest first")
        explore.show(category: "dsa")
        #expect(explore.query.sort == .timesAsked && explore.orderNote == "most asked first", "the questions' own order is theirs again")
    }

    @Test("An order by a column the table is too narrow to show is named, and the note puts the list's own order back")
    func hiddenColumnOrder() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "dsa")
        explore.tableWidth = 1100
        explore.sort(by: .lastAsked)
        #expect(explore.orderNote == nil && explore.arrow(for: .lastAsked) == "↓", "the title shows it")
        explore.category = "system-design"
        explore.tableWidth = 575
        #expect(explore.query.sort == .lastAsked && explore.sortsByHiddenColumn)
        #expect(explore.orderNote == "asked most recently first")
        explore.sort(by: .lastAsked)
        #expect(explore.orderNote == "asked longest ago first")
        explore.useDefaultOrder()
        #expect(!explore.sortsByHiddenColumn && explore.orderNote == "most asked first" && explore.query.sort == .timesAsked)
    }

    @Test("Review mixes subjects and its rows carry each card's subject; a search in one subject doesn't")
    func mixedLists() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "fundamentals")
        #expect(!explore.mixesSubjects, "one subject's list")
        explore.chooseSubject(ExploreModel.reviewTrack)
        #expect(explore.mixesSubjects)
        explore.chooseSubject("networks")
        explore.search = "memory"
        #expect(!explore.mixesSubjects, "a search stays in the subject lit")
        let repo = try #require(app.repo)
        var marked = CatalogRepository.ExploreQuery()
        marked.category = "fundamentals"
        let rids = Array(repo.exploreIDs(marked).prefix(30))
        let rows = repo.exploreRows(rids: rids, for: marked)
        let names = Dictionary(repo.tracks().map { ($0.id, $0.name) }, uniquingKeysWith: { a, _ in a })
        #expect(!rows.isEmpty && rows.allSatisfy { !$0.trackName.isEmpty })
        for row in rows {
            let track = try #require(app.entry(row.id)?.topics.first.flatMap { app.repo?.topicGroupName($0) })
            #expect(row.trackName == track)
            #expect(names.values.contains(row.trackName))
        }
        explore.show(category: "system-design")
        explore.search = "cache"
        #expect(!explore.mixesSubjects, "questions show no subject, as DSA's All never did")
    }

    @Test("A card opened in Explore is headed with its subject, the name lit in the column; on a list, whose title is the subject, with its sub-topic")
    func cardEyebrowIsTheSubject() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "fundamentals")
        explore.chooseSubject("java")
        let card = try #require(explore.listedIDs().first)
        let java = try #require(explore.subjects.first { $0.id == "java" }?.name)
        var entry = try #require(app.entry(card))
        #expect(app.cardEyebrow(entry, .subject) == java)
        let topic = try #require(entry.topics.first)
        let topicName = try #require(app.repo?.topicName(topic))
        #expect(app.cardEyebrow(entry, .topic) == topicName)
        #expect(topicName != java, "a list headed with the subject would only repeat its own title")
        entry.topics = ["no-such-subject/no-such-topic"]
        #expect(app.cardEyebrow(entry, .subject) == nil && app.cardEyebrow(entry, .topic) == nil, "a raw id is never shown")
    }

    @Test("A search looks only in the subject lit, the filters narrow it further, and clearing it gives the whole subject back")
    func searchStaysInTheSubject() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "system-design")
        let subject = try #require(explore.track)
        let inSubject = explore.count

        explore.search = "system"
        #expect(explore.selectedSubject == subject && explore.query.track == subject && explore.heading != explore.categoryName)
        let found = explore.count
        var held = CatalogRepository.ExploreQuery()
        held.category = "system-design"
        held.track = subject
        held.search = "system"
        #expect(found == (try #require(app.repo)).exploreIDs(held).count, "the search is held to the subject")
        held.track = nil
        #expect(found < (try #require(app.repo)).exploreIDs(held).count, "the whole category has more")
        explore.level = 1
        #expect(explore.count <= found && explore.query.track == subject)
        explore.level = nil
        explore.search = ""
        #expect(explore.track == subject && explore.count == inSubject)
    }

    @Test("Choosing a subject during a search keeps the search, now in that subject")
    func chooseKeepsSearch() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "fundamentals")
        explore.search = "memory"
        explore.chooseSubject("networks")
        #expect(explore.search == "memory" && explore.track == "networks" && explore.selectedSubject == "networks")
        #expect(explore.query.track == "networks" && explore.query.search == "memory")
    }

    @Test("Every subject's number and All's count the search with the filters, and are what clicking them lists")
    func countsFollowTheSearch() async throws {
        let (app, temp) = try await app()
        _ = temp
        for (category, words) in [("system-design", "cache"), ("fundamentals", "memory")] {
            let explore = explore(app, category)
            let before = explore.subjects.reduce(0) { $0 + explore.shownCount($1) }
            explore.search = words
            let after = explore.subjects.reduce(0) { $0 + explore.shownCount($1) }
            #expect(after > 0 && after < before, "a search lowers the numbers")
            for subject in explore.subjects.prefix(5) {
                explore.chooseSubject(subject.id)
                #expect(explore.shownCount(subject) == explore.count)
            }
            explore.level = 2
            for subject in explore.subjects.prefix(3) {
                explore.chooseSubject(subject.id)
                #expect(explore.shownCount(subject) == explore.count, "the search and a filter together")
            }
        }
        let dsa = explore(app, "dsa")
        let all = dsa.allCount
        dsa.search = "array"
        #expect(dsa.allCount == dsa.count && dsa.allCount < all)
        for track in dsa.tracks.filter({ $0.count > 0 }).prefix(4) {
            dsa.track = track.id
            #expect(dsa.shownCount(track) == dsa.count)
        }
    }

    @Test("A search that finds nothing in this subject but something in another says so")
    func searchMatchesElsewhere() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "fundamentals")
        explore.chooseSubject("python")
        explore.search = "tcp handshake"
        #expect(explore.count == 0 && explore.searchMatchesElsewhere)
        explore.search = "zzzz no such words"
        #expect(explore.count == 0 && !explore.searchMatchesElsewhere)
    }

    @Test("A search on Review looks only through the marked cards, and clearing it is Review again")
    func searchFromReview() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "fundamentals")
        explore.chooseSubject(ExploreModel.reviewTrack)
        #expect(explore.isReview && explore.isReviewUnused && explore.heading == "Review")
        explore.search = "process"
        #expect(explore.isReview && explore.count == 0, "nothing is marked")
        explore.search = ""
        #expect(explore.isReview && explore.count == 0)
    }

    @Test("Clear filters keeps the subject in a column and takes the chip off in a category of chips")
    func clearFilters() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "system-design")
        let subject = try #require(explore.track)
        explore.level = 3
        explore.search = "zzzz no such words"
        explore.clearFilters()
        #expect(explore.track == subject && explore.level == nil && explore.search.isEmpty)

        explore.show(category: "dsa")
        explore.track = try #require(explore.tracks.first?.id)
        explore.clearFilters()
        #expect(explore.track == nil)
    }

    @Test("A company filter carries over to the cards, which have company evidence too")
    func companyKeptForCards() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "system-design")
        let company = try #require(app.repo?.closestCompanies(search: "a", limit: 1).first)
        explore.company = company
        explore.category = "fundamentals"
        #expect(explore.company?.id == company.id)
        explore.company = nil
        #expect(explore.count > 0)
    }

    @Test("With a company chosen, each subject's number is what that subject lists for the company")
    func subjectCountsFollowTheCompany() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "system-design")
        let company = try #require(app.repo?.closestCompanies(search: "a", limit: 1).first)
        explore.company = company
        for subject in explore.subjects.prefix(4) {
            explore.chooseSubject(subject.id)
            #expect(explore.shownCount(subject) == explore.count)
        }
        explore.company = nil
        for subject in explore.subjects.prefix(4) {
            explore.chooseSubject(subject.id)
            #expect(explore.shownCount(subject) == explore.count)
        }
    }

    @Test("All's number is the whole category under the filters: a company's own count")
    func allChipCountsTheCompany() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "dsa")
        // The biggest company: "a" now finds a company whose name has "A" as a word, with no DSA questions.
        explore.company = try #require(app.repo?.companies(limit: 1, mostQuestionsFirst: true).first)
        explore.track = nil
        #expect(explore.allCount == explore.count && explore.allCount > 0)
    }

    @Test("With no filter, a chip's number is the list it opens, second topics included")
    func chipCountsMatchTheirLists() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "dsa")
        for track in explore.tracks.filter({ $0.count > 0 }).prefix(6) {
            explore.track = track.id
            #expect(explore.shownCount(track) == explore.count)
        }
    }

    @Test("Back from a question finds the subject and the filters as they were")
    func backFromAQuestion() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "system-design")
        let second = try #require(explore.subjects.dropFirst().first?.id)
        explore.chooseSubject(second)
        explore.level = 2
        let question = try #require(explore.listedIDs().first)
        app.openQuestion(question)
        #expect(!app.path.isEmpty)
        explore.show(category: "dsa")
        app.back()
        #expect(app.path.isEmpty && explore.category == "system-design" && explore.track == second && explore.level == 2)
    }

    @Test("Back from a card opened from outside Explore finds the subject it was on")
    func backFromACardOpenedElsewhere() async throws {
        let (app, temp) = try await app()
        _ = temp
        let explore = explore(app, "fundamentals")
        explore.chooseSubject("go")
        var query = CatalogRepository.ExploreQuery()
        query.category = "fundamentals"
        query.track = "networks"
        query.limit = 1
        let repo = try #require(app.repo)
        let card = try #require(repo.questionIDs(rids: repo.exploreIDs(query)).first)
        app.openCardInExplore(card)
        #expect(explore.track == "networks" && app.openCardID == card)
        app.back()
        #expect(explore.track == "go" && app.openCardID == nil)
    }
}

/// Where each item of a row was put.
@MainActor
private final class Placed {
    var minX: [Int: CGFloat] = [:]
}
