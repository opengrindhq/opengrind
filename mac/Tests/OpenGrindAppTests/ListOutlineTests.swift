import Foundation
import OpenGrindDossier
import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// How a list becomes a page: its sections, one line each for a heading and a question.
@Suite("A list's sections")
struct ListOutlineTests {
    static func placed(_ id: String, _ groups: String...) -> ListPlacement { .init(item: .init(id: id), groups: groups) }

    private static func described(_ lines: [ListOutline.Line]) -> [String] {
        lines.map { line in
            switch line.content {
            case .section(let node): "# " + node.name
            case .question(let placement, let section, let isFirst):
                (isFirst ? "first " : "") + placement.item.id + (ListOutline.topic(of: placement, under: section).map { " in " + $0 } ?? "")
            }
        }
    }

    @Test func aListIsFlatLinesSoOnlyTheOnesInViewAreMade() {
        let tree = ListOutline.tree([Self.placed("t"), Self.placed("a", "A"), Self.placed("b", "A"), Self.placed("c", "A", "B"), Self.placed("d", "C"), Self.placed("e", "E")])
        let lines = ListOutline.lines(tree) { $0.item.id != "e" }
        #expect(Self.described(lines) == ["# A", "first a", "b", "c in B", "# C", "first d", "# Other questions", "first t"], "a section in a section is what its rows are about, and one with nothing to show has no heading")
        #expect(Set(lines.map(\.id)).count == lines.count)
    }

    @Test func oneQuestionInTwoSectionsIsTwoLines() {
        let lines = ListOutline.lines(ListOutline.tree([Self.placed("a", "A"), Self.placed("a", "B")])) { _ in true }
        #expect(Set(lines.map(\.id)).count == 4)
    }

    @Test func sectionsOfOneNameAreOneAndQuestionsWithNoneComeLast() {
        func shown(_ placements: [ListPlacement], under names: [String] = []) -> [String] {
            Self.described(ListOutline.lines(ListOutline.tree(placements, under: names)) { _ in true })
        }
        #expect(shown([Self.placed("a", "Graphs"), Self.placed("b", "Heaps"), Self.placed("c", "graphs", "Grids"), Self.placed("a", "graphs")])
            == ["# Graphs", "first a", "c in Grids", "# Heaps", "first b"], "and a question is in it once")
        #expect(shown([Self.placed("t"), Self.placed("a", "Other questions"), Self.placed("b", "Heaps")])
            == ["# Other questions", "first a", "t", "# Heaps", "first b"], "a list's own section of that name takes them")
        #expect(shown([Self.placed("t", "Coding"), Self.placed("a", "Coding", "Arrays")], under: ["Coding"])
            == ["# Arrays", "first a", "# Other questions", "first t"], "under a tab too")
        #expect(shown([Self.placed("t"), Self.placed("s")]) == ["first t", "s"], "a list with no sections has no heading")
    }

    @Test func aSoleSectionNamedLikeTheTabIsNotRepeated() {
        let tree = ListOutline.tree([Self.placed("a", "Coding", "Arrays"), Self.placed("b", "Coding", "Heaps")], under: ["Coding"])
        #expect(tree.children.map(\.name) == ["Arrays", "Heaps"])
        #expect(tree.children.map(\.depth) == [1, 1], "its topics are the top level now")
        #expect(Self.described(ListOutline.lines(tree) { _ in true }) == ["# Arrays", "first a", "# Heaps", "first b"], "and no row repeats its heading")
        let flat = ListOutline.tree([Self.placed("a", "System design")], under: ["Frontend", "system design"])
        #expect(flat.children.isEmpty && flat.items.map(\.item.id) == ["a"], "a tab's category counts as its name too")
    }

    @Test func otherSectionsStayUnderATab() {
        #expect(ListOutline.tree([Self.placed("a", "Arrays")], under: ["Coding"]).children.map(\.name) == ["Arrays"], "another name")
        #expect(ListOutline.tree([Self.placed("a", "Coding"), Self.placed("b", "SQL")], under: ["Coding"]).children.count == 2, "not the only one")
        #expect(ListOutline.tree([Self.placed("t"), Self.placed("a", "Coding")], under: ["Coding"]).children.map(\.name) == ["Coding", "Other questions"], "rows outside it")
        #expect(ListOutline.tree([Self.placed("a", "Coding")]).children.count == 1, "nothing above it says so")
    }

    @Test func theSectionInViewIsTheOneAtTheTop() {
        let tree = ListOutline.tree([Self.placed("a", "A"), Self.placed("b", "A"), Self.placed("c", "C")])
        let lines = ListOutline.lines(tree) { _ in true }
        #expect(ListOutline.section(inSight: ["question:A:b", "section:/C", "question:C:c"], of: lines) == "/A", "its rows are still passing")
        #expect(ListOutline.section(inSight: ["section:/C", "question:C:c"], of: lines) == "/C")
        #expect(ListOutline.section(inSight: [], of: lines) == nil)
    }

    @Test @MainActor func aSectionClickedOnTheMapStaysLitWhileItIsInSight() {
        let lines = ListOutline.lines(ListOutline.tree([Self.placed("a", "A"), Self.placed("b", "B")])) { _ in true }
        let both = ["section:/A", "question:A:a", "section:/B", "question:B:b"]
        let place = ListPlace(), now = Date()
        place.saw(both, of: lines, now: now)
        #expect(place.section == "/A")
        place.go(to: "/B", now: now)
        place.saw(both, of: lines, now: now.addingTimeInterval(5))
        #expect(place.section == "/B", "the last section can't reach the top of the page")
        place.scrolled()
        place.saw(both, of: lines, now: now.addingTimeInterval(6))
        #expect(place.section == "/A", "scrolling by hand goes by what is at the top again")
    }

    @Test func aTabOfStoriesAndCardsHidesTheControl() {
        #expect(!ListDetailView.showsDifficulty([.behavioural, .fundamentals]), "so a stored Hard is not applied there")
        #expect(!ListDetailView.showsDifficulty([]))
        #expect(ListDetailView.showsDifficulty([.behavioural, .coding]))
        #expect(ListDetailView.showsDifficulty([.systemDesign]))
    }

    @Test func theGoalSheetSaysWhenTheListGoesOn() {
        #expect(SheetLine.hasMoreBelow(content: 1000, visibleBottom: 224))
        #expect(!SheetLine.hasMoreBelow(content: 1000, visibleBottom: 999.5), "the end of the list is the end")
        #expect(!SheetLine.hasMoreBelow(content: 100, visibleBottom: 224), "a short list has nothing below")
    }

    @Test func theTreeKeepsOrderAndTheIdsAreTheTrail() {
        let tree = ListOutline.tree([Self.placed("t"), Self.placed("a", "A"), Self.placed("b", "A", "B"), Self.placed("c", "C")])
        #expect(tree.items.isEmpty && tree.children.last?.items.map(\.item.id) == ["t"])
        #expect(tree.children.map(\.id) == ["/A", "/C", "/Other questions"])
        #expect(tree.children[0].children.map(\.id) == ["/A/B"])
        #expect(tree.children[0].allItems.map(\.item.id) == ["a", "b"])
    }

    @Test func aChosenDifficultyKeepsOnlyRowsThatHaveIt() {
        #expect(!ListDetailView.meets(.hard, kind: .behavioural, difficulty: .easy), "a story shows none")
        #expect(!ListDetailView.meets(.hard, kind: .fundamentals, difficulty: nil), "a card shows none")
        #expect(ListDetailView.meets(nil, kind: .behavioural, difficulty: nil), "Any keeps them")
        #expect(ListDetailView.meets(.hard, kind: .coding, difficulty: .hard))
        #expect(!ListDetailView.meets(.hard, kind: .coding, difficulty: .easy))
        #expect(ListDetailView.meets(nil, kind: .coding, difficulty: .easy), "Any")
    }

    @Test func anEmptyCatalogListSaysNothingAboutWhereQuestionsComeFrom() {
        #expect(!ListDetailView.emptyCatalogListNote.localizedCaseInsensitiveContains("catalog"))
        #expect(!ListDetailView.emptyCatalogListNote.localizedCaseInsensitiveContains("added"))
    }

    @Test func theSideColumnGivesWayBeforeTheRowsDo() {
        let usual = ListPageLayout(page: 1204, room: 1204)
        #expect(usual.side == 300 && usual.gap == 40 && usual.list == 812 && !usual.isShort && !usual.showsTotals)
        #expect(usual.columns(isMine: false, showsCompanies: true) == (156, 180) && usual.columns(isMine: true, showsCompanies: true) == (150, 176))
        let smallest = ListPageLayout(page: 864, room: 864)
        #expect(smallest.side == 248 && smallest.gap == 32 && smallest.isShort && smallest.columns(isMine: false, showsCompanies: true) == (0, 150))
        let narrow = ListPageLayout(page: 800, room: 800)
        #expect(narrow.side == 0 && narrow.showsTotals, "the count goes under the name")
        let besideCard = ListPageLayout(page: 1204, room: 700)
        #expect(besideCard.side == 0 && !besideCard.showsTotals, "a card opening puts no new line over the rows")
        #expect(besideCard.columns(isMine: false, showsCompanies: false).companies == 0, "a list of cards has no companies to name")
    }
}

/// A list with no sections: one run of questions.
@Suite("A list with no sections")
struct FlatListTests {
    private static func placed(_ id: String, _ groups: String...) -> ListPlacement { .init(item: .init(id: id), groups: groups) }
    private static let flat = ["a", "b", "c", "d"].map { placed($0) }

    @Test("It is a run of questions with no heading, each with its place in the list whatever a filter hides")
    func aRunOfQuestions() {
        let lines = ListOutline.lines(ListOutline.tree(Self.flat)) { $0.item.id != "b" }
        #expect(lines.map(\.id) == ["question::a", "question::c", "question::d"])
        #expect(ListOutline.numbers(of: Self.flat) == ["a": 1, "b": 2, "c": 3, "d": 4])
    }

    @Test("A list with any section has no places")
    func sectionsMeanNoNumbers() {
        #expect(ListOutline.numbers(of: [Self.placed("t"), Self.placed("a", "A")]) == [:])
        #expect(ListOutline.numbers(of: [Self.placed("a", "Arrays", "Two pointers"), Self.placed("b", "Heaps", "Top k")]) == [:])
        #expect(!ListOutline.hasSections(Self.flat) && ListOutline.hasSections(Self.flat + [Self.placed("e", "A")]))
    }
}

/// Lists on the real catalog: the tabs of a mixed one, and what a card opened from one steps through.
@MainActor
@Suite("An open list on screen", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct OpenListScreenTests {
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
        let ids = repo.questionIDs(rids: repo.exploreIDs(query))
        try #require(ids.count == limit)
        return ids
    }

    private func shape(_ app: AppModel, _ id: String) throws -> ListDetailView.Shape {
        ListDetailView(app: app, id: id).shape(of: try #require(app.list(id)))
    }

    /// A list of yours with no sections and several kinds of work in its one run, as adding one question at a time made it before
    /// such an add followed Bring in another list's rules. Lists like it are still on people's Macs.
    private func olderFlatList(_ app: AppModel, named name: String, _ ids: [String]) throws -> String {
        let list = app.createList(named: name)
        let index = try #require(app.progress.myLists.firstIndex { $0.id == list })
        app.progress.myLists[index].items = ids.map { .init(id: $0) }
        return list
    }

    @Test("A list of two rounds has a tab for each with its own count, shows the first, and remembers the one chosen")
    func tabsOfAMixedList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let code = try questions(app, in: "dsa", limit: 3), sql = try questions(app, in: "sql", limit: 2)
        let list = app.createList(named: "Mixed", sections: [("SQL", sql), ("Coding", code)])
        app.setMark(.solved, on: code[0])
        app.open(.list(list), in: .lists)
        let first = try shape(app, list)
        #expect(first.rounds.map(\.round) == ["coding", "sql"], "in the rounds' own order")
        #expect(first.rounds.map { ListDetailView.tab($0).detail } == ["1 of 3", "0 of 2"])
        #expect(first.round == "coding" && first.shown == code)
        #expect(first.tree.children.isEmpty, "the tab says Coding, so no heading repeats it")

        app.setMemo(ListDetailView.roundMemo, "sql")
        #expect(try shape(app, list).shown == sql)
        app.setMemo(ListDetailView.roundMemo, "a-round-it-has-not")
        #expect(try shape(app, list).round == "coding", "a tab the list no longer has is the first")

        let one = app.createList(named: "One", sections: [("Coding", code)])
        #expect(try shape(app, one).round == nil, "one kind of question has no tabs")
        #expect(try shape(app, one).tree.children.isEmpty, "and no heading that says only what the line under its name does")
    }

    @Test("Every question of a curated list is under one of its tabs")
    func noQuestionIsLost() async throws {
        let (app, temp) = try await app()
        _ = temp
        for list in app.allLists where !list.isMine {
            let all = Set(app.placements(in: list).map(\.item.id))
            let shown = try shape(app, list.id).rounds.flatMap(\.questions)
            #expect(Set(shown) == all, "\(list.id)")
        }
    }

    @Test("A card opened from a list with no sections counts by its place in it, whatever the filters and the tab hide")
    func theCounterSaysThePlaceInTheList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let sql = try questions(app, in: "sql", limit: 2), cards = try questions(app, in: "fundamentals", limit: 3)
        let list = try olderFlatList(app, named: "Mixed", [sql[0], cards[0], sql[1], cards[1], cards[2]])
        app.open(.list(list), in: .lists)
        app.setMemo(ListDetailView.roundMemo, try #require(app.round(of: cards[0])))
        let shape = try shape(app, list)
        #expect(shape.shown == cards)
        app.openListRow(cards[1], listID: list, among: shape.shown, title: "Mixed", places: shape.numbers)
        #expect(app.openCardDeck?.ids == cards, "the panel steps through the cards on screen")
        #expect(app.openCardDeck?.counter(of: cards[1])?.place == 4)
        app.stepCard(by: 1)
        #expect(app.openCardDeck?.counter(of: cards[2])?.place == 5)
    }

    @Test("Hide done takes finished questions away, and a copy is in the same order")
    func hideDone() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try questions(app, in: "sql", limit: 6)
        let list = app.createList(named: "Flat SQL")
        for id in ids { app.addToMyList(list, question: id) }
        app.setMark(.solved, on: ids[1])
        app.open(.list(list), in: .lists)
        app.setMemo("hideDone", "1")
        #expect(try shape(app, list).shown == ids[2...].reversed() + [ids[0]], "the last one added is first")
        let copy = try #require(app.duplicateList(list, named: "Flat SQL copy"))
        #expect(try shape(app, copy).numbers == shape(app, list).numbers)
    }

    @Test("A question of another kind added on its own to a run puts each kind under its heading, as bringing in a list does")
    func oneQuestionAddedFollowsTheListRules() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try questions(app, in: "sql", limit: 6), code = try questions(app, in: "dsa", limit: 1)
        let list = app.createList(named: "Flat SQL")
        for id in ids { app.addToMyList(list, question: id) }
        let mine = try #require(app.progress.myLists.first { $0.id == list })
        #expect(mine.groups == nil && mine.items?.map(\.id) == ids.reversed(), "questions of one kind make a run, the last one added first")
        let viaSheet = try olderFlatList(app, named: "Same run", ids.reversed())
        app.addToMyList(list, question: code[0])
        let coding = app.createList(named: "One question")
        app.addToMyList(coding, question: code[0])
        app.addLists([.list(coding)], to: viaSheet)
        let added = try #require(app.progress.myLists.first { $0.id == list })
        #expect(added.items == nil && added.groups?.map(\.name) == [WorkKind.coding.title, WorkKind.sql.title])
        #expect(added.groups == app.progress.myLists.first { $0.id == viaSheet }?.groups, "the same shape either way")
    }

    @Test("The finder's Add puts a question in the list, and its row stays; asked lately leaves out what the list has")
    func finderAdds() async throws {
        let (app, temp) = try await app()
        _ = temp
        let list = app.createList(named: "January interviews")
        let finder = QuestionFinder()
        finder.read(app, list: list, round: nil, count: 5)
        #expect(finder.heading == "Asked lately" && finder.rows.count == 5)
        let first = try #require(finder.rows.first).id
        app.addToMyList(list, question: first)
        app.addToMyList(list, question: first)
        #expect(app.list(list)?.items.map(\.id) == [first], "once, however often it is pressed")
        #expect(finder.rows.first?.id == first, "adding reads nothing again, so its row is there to say Added")

        let later = QuestionFinder()
        later.read(app, list: list, round: nil, count: 5)
        #expect(later.rows.count == 5 && !later.rows.contains { $0.id == first })
        let round = try #require(app.round(of: first))
        #expect(later.rows.allSatisfy { app.round(of: $0.id) == round }, "more of what the list is about")

        // On a tab, the tab's own, whether or not anyone has said when they were asked.
        for tab in ["low-level-design", "ml-design", "behavioural"] {
            later.read(app, list: list, round: tab, count: 5)
            #expect(later.rows.count == 5 && later.rows.allSatisfy { app.round(of: $0.id) == tab }, "\(tab)")
        }
        #expect(later.heading == "More in behavioural")

        finder.text = "  two sum "
        finder.read(app, list: list, round: nil, count: 5)
        #expect(finder.heading == nil && finder.rows.count <= 5)
        #expect(finder.rows.first?.title.localizedCaseInsensitiveContains("two sum") == true)
        finder.text = "zzzz no such words"
        finder.read(app, list: list, round: nil, count: 5)
        #expect(finder.rows.isEmpty && finder.heading == nil)
    }

    @Test("A question added to a goal made from a company's role is the first row of its tab, with the count saying so")
    func addedToACompanyGoalIsSeen() async throws {
        let (app, temp) = try await app()
        _ = temp
        let draft = try #require(app.companyListDraft(company: "google", family: "swe", band: "senior", makeGoal: true))
        let list = app.createList(from: draft, named: "", makeGoal: true, date: nil)
        app.open(.list(list), in: .lists)
        for round in ["coding", "system-design", "low-level-design", "behavioural"] {
            let finder = QuestionFinder()
            finder.read(app, list: list, round: round, count: 5)
            let pick = try #require(finder.rows.first, "\(round)").id
            app.setMemo(ListDetailView.roundMemo, round)
            let before = try shape(app, list)
            app.addToMyList(list, question: pick)
            let after = try shape(app, list)
            #expect(after.round == round && after.shown == [pick] + before.shown.filter { $0 != pick }, "\(round)")
            #expect(after.rounds.first { $0.round == round }?.total == before.shown.count + 1, "\(round)")
        }
    }

    @Test("Each round gives a question in turn, none twice")
    func roundsInTurn() {
        #expect(QuestionFinder.taking(4, inTurnFrom: [["a", "b", "c"], ["x"], ["a", "y"]]) == ["a", "x", "b", "y"])
        #expect(QuestionFinder.taking(4, inTurnFrom: []) == [])
    }

    @Test("A long list makes only the rows in view, and a card far down it is still scrolled to")
    func longListIsLazy() async throws {
        let (app, temp) = try await app()
        _ = temp
        let code = try questions(app, in: "dsa", limit: 300), cards = try questions(app, in: "fundamentals", limit: 300)
        let long = app.createList(named: "Long", sections: [("Coding", code)])
        app.open(.list(long), in: .lists)
        _ = Hosted(ListDetailView(app: app, id: long), width: 1400)
        #expect(app.topCompaniesReads < 80, "\(app.topCompaniesReads) of 300 rows were made on arrival")

        let list = app.createList(named: "Cards", sections: [("All", cards)])
        app.open(.list(list), in: .lists)
        let hosted = Hosted(ListDetailView(app: app, id: list), width: 1400)
        app.openListRow(cards[280], listID: list, among: cards, title: "Cards")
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
}

/// The one set of right-click items, on the real catalog.
@MainActor
@Suite("A question's right-click menu", .serialized)
struct QuestionMenuTests {
    private func titles(_ items: [QuestionMenuItem]) -> [String] { items.compactMap(\.title) }

    @Test("Code offers a mark and a list, a card or a story only a list, and Remove only on a list of yours", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func offered() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        let categories = try #require(app.repo?.questionCategories())
        func first(_ category: String) throws -> CatalogEntry {
            try #require(categories.keys.sorted().lazy.filter { categories[$0] == category }.compactMap { app.entry($0) }.first { $0.isPlayable })
        }
        func menu(_ entry: CatalogEntry, remove: (() -> Void)? = nil) -> [String] { titles(app.questionMenu(id: entry.id, entry: entry, open: {}, onRemove: remove)) }

        let code = try first("dsa")
        #expect(menu(code).contains("Mark as") && menu(code).contains("Add to list"))
        #expect(menu(code).contains("Practice"))
        for category in ["fundamentals", "behavioural"] {
            let other = try first(category)
            #expect(!menu(other).contains("Mark as") && menu(other).contains("Add to list"), "\(category)")
        }
        #expect(!menu(code).contains("Remove from list"))
        #expect(menu(code, remove: {}).contains("Remove from list"))
    }
}
