import Foundation
import OpenGrindDossier
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// How a list folds: the section with the next question is open, every other closed, a click is remembered.
@Suite("A list's sections")
struct ListOutlineTests {
    static func placed(_ id: String, _ groups: String...) -> ListPlacement { .init(item: .init(id: id), groups: groups) }

    private static func described(_ lines: [ListOutline.Line]) -> [String] {
        lines.map { line in
            switch line.content {
            case .section(let node, let open): (open ? "open " : "shut ") + node.name
            case .question(let placement, _, let ends): placement.item.id + (ends ? " end" : "")
            }
        }
    }

    @Test("A row holds as many of one section's questions as the page has columns for, and never another section's")
    func rowsShareOnlyWithinASection() {
        let tree = ListOutline.tree([Self.placed("t"), Self.placed("a", "A"), Self.placed("b", "A"), Self.placed("c", "A"), Self.placed("d", "B")])
        let lines = ListOutline.lines(tree, isVisible: { _ in true }, isOpen: { _ in true })
        #expect(ListOutline.rows(lines, columns: 1).count == lines.count, "one column is the lines as they were")
        let rows = ListOutline.rows(lines, columns: 2)
        #expect(rows.map(\.lines.count) == [1, 1, 2, 1, 1, 1], "t, section A, a and b, c, section B, d")
        #expect(rows[2].holds(lines[3].id) && rows[2].id == lines[2].id, "a line is found on its row, which goes by its first")
        #expect(!rows[2].endsRun && rows[3].endsRun, "only the section's last row leaves room under it")
    }

    @Test func aListIsFlatLinesSoOnlyTheOnesInViewAreMade() {
        let tree = ListOutline.tree([Self.placed("t"), Self.placed("a", "A"), Self.placed("b", "A"), Self.placed("c", "A", "B"), Self.placed("d", "C"), Self.placed("e", "E")])
        let lines = ListOutline.lines(tree, isVisible: { $0.item.id != "e" }, isOpen: { $0.name != "C" })
        #expect(Self.described(lines) == ["t end", "open A", "a", "b end", "open B", "c end", "shut C"], "a shut section has only its row, and one with nothing to show has none")
        #expect(Set(lines.map(\.id)).count == lines.count)
    }

    @Test func oneQuestionInTwoSectionsIsTwoLines() {
        let tree = ListOutline.tree([Self.placed("a", "A"), Self.placed("a", "B")])
        let lines = ListOutline.lines(tree, isVisible: { _ in true }, isOpen: { _ in true })
        #expect(Set(lines.map(\.id)).count == 4)
    }

    @Test func aSoleSectionNamedLikeTheTileIsNotRepeated() {
        let tree = ListOutline.tree([Self.placed("a", "DSA", "Arrays"), Self.placed("b", "DSA", "Heaps")], under: "DSA")
        #expect(tree.children.map(\.name) == ["Arrays", "Heaps"])
        #expect(tree.children.map(\.depth) == [1, 1], "its topics are the top level now")
        #expect(tree.children.map(\.id) == ["/DSA/Arrays", "/DSA/Heaps"], "ids stay, so a fold made under All still holds")
        #expect(tree.skipped == "/DSA")
        let flat = ListOutline.tree([Self.placed("a", "DSA")], under: "dsa")
        #expect(flat.children.isEmpty && flat.items.map(\.item.id) == ["a"])
    }

    @Test func otherSectionsStayUnderATile() {
        #expect(ListOutline.tree([Self.placed("a", "Arrays")], under: "DSA").children.map(\.name) == ["Arrays"], "another name")
        #expect(ListOutline.tree([Self.placed("a", "DSA"), Self.placed("b", "SQL")], under: "DSA").children.count == 2, "not the only one")
        #expect(ListOutline.tree([Self.placed("t"), Self.placed("a", "DSA")], under: "DSA").children.count == 1, "rows outside it")
        #expect(ListOutline.tree([Self.placed("a", "DSA")]).children.count == 1, "no tile chosen")
    }

    @Test func aTileOfStoriesAndCardsHidesTheControl() {
        #expect(!ListDetailView.showsDifficulty([.behavioural, .fundamentals]), "so a stored Hard is not applied there")
        #expect(ListDetailView.showsDifficulty([.behavioural, .coding]))
    }

    @Test func theGoalSheetSaysWhenTheListGoesOn() {
        #expect(SheetLine.hasMoreBelow(content: 1000, visibleBottom: 224))
        #expect(!SheetLine.hasMoreBelow(content: 1000, visibleBottom: 999.5), "the end of the list is the end")
        #expect(!SheetLine.hasMoreBelow(content: 100, visibleBottom: 224), "a short list has nothing below")
    }

    @Test func theTreeKeepsOrderAndTheIdsAreTheTrail() {
        let tree = ListOutline.tree([Self.placed("t"), Self.placed("a", "A"), Self.placed("b", "A", "B"), Self.placed("c", "C")])
        #expect(tree.items.map(\.item.id) == ["t"])
        #expect(tree.children.map(\.id) == ["/A", "/C"])
        #expect(tree.children[0].children.map(\.id) == ["/A/B"])
        #expect(tree.children[0].allItems.map(\.item.id) == ["a", "b"])
        #expect(ListOutline.path(of: ["A", "B"]) == ["/A", "/A/B"])
        #expect(ListOutline.path(of: []).isEmpty)
    }

    @Test func onlyTheSectionsAroundTheNextQuestionStartOpen() {
        let holding = ListOutline.path(of: ["A", "B"])
        let folds = ListFolds()
        #expect(folds.isOpen("/A", default: holding.contains("/A")))
        #expect(folds.isOpen("/A/B", default: holding.contains("/A/B")))
        #expect(!folds.isOpen("/A/C", default: holding.contains("/A/C")))
        #expect(!folds.isOpen("/D", default: holding.contains("/D")))
        let nothingLeft = ListOutline.path(of: [])
        #expect(!folds.isOpen("/A", default: nothingLeft.contains("/A")), "no next question: all closed")
    }

    @Test func aTouchedSectionIsNotMovedByALaterDefault() {
        var folds = ListFolds()
        folds.set("/A", open: true, default: false)
        #expect(folds.isOpen("/A", default: false) && folds.isOpen("/A", default: true))
        folds.set("/B", open: false, default: true)
        #expect(!folds.isOpen("/B", default: true) && !folds.isOpen("/B", default: false))
    }

    @Test func aClickBackToTheDefaultStoresNothing() {
        var folds = ListFolds()
        folds.set("/A", open: true, default: false)
        folds.set("/A", open: false, default: false)
        #expect(folds == ListFolds(), "the section follows the rule again")
    }

    @Test func collapseAllAndExpandAllStoreNothingSoTheNextVisitFollowsTheRule() throws {
        let name = "lists-fold-all-" + UUID().uuidString
        let defaults = try #require(UserDefaults(suiteName: name))
        defer { defaults.removePersistentDomain(forName: name) }
        let memory = ListFoldMemory.list("one", defaults: defaults)
        let ids = ["/A", "/A/B", "/C"]
        let rule: (String) -> Bool = { $0 == "/A" }
        var folding = ListFolding(remembered: ListFolds(), all: nil)
        #expect(!folding.allOpen(ids, rule: rule))
        folding.foldAll(open: true)
        #expect(folding.allOpen(ids, rule: rule))
        #expect(folding.remembered == ListFolds())
        folding.foldAll(open: false)
        #expect(ids.allSatisfy { !folding.isOpen($0, rule: rule($0)) })
        #expect(!folding.allOpen(ids, rule: rule))
        memory.save(folding.remembered)
        #expect(defaults.data(forKey: memory.key) == nil, "nothing for this list is kept")

        let nextVisit = ListFolding(remembered: memory.load(), all: nil)
        #expect(nextVisit.isOpen("/A", rule: true), "the section with the next question opens by itself again")
        #expect(!nextVisit.isOpen("/C", rule: false))
    }

    @Test func foldingAllForgetsClicksAndAClickAfterItIsAClickLikeAnyOther() {
        var folding = ListFolding(remembered: ListFolds(), all: nil)
        folding.set("/C", open: true, rule: false)
        #expect(folding.remembered.opened == ["/C"])
        folding.foldAll(open: false)
        #expect(folding.remembered == ListFolds(), "one press gets back to the rule")
        #expect(!folding.isOpen("/C", rule: false))
        folding.set("/A", open: true, rule: true)
        #expect(folding.isOpen("/A", rule: true), "opened after Collapse all, though the rule would open it anyway")
        #expect(folding.remembered.opened == ["/A"])
    }

    @Test func aHeldSectionThatLeftThePageHoldsNothing() {
        #expect(ListDetailView.holdIsStale(held: ["/A"], showing: ["/B", "/C"]), "Hide done took its last row away")
        #expect(ListDetailView.holdIsStale(held: ["/A", "/A/B"], showing: ["/A", "/A/C"]), "the sub-section went, its parent stayed")
        #expect(!ListDetailView.holdIsStale(held: ["/A"], showing: ["/A", "/B"]), "the section under the pointer stays")
        #expect(!ListDetailView.holdIsStale(held: [], showing: []), "nothing was held, so nothing went")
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

    @Test func foldsAreKeptPerListAndForgotten() throws {
        let name = "lists-folds-" + UUID().uuidString
        let defaults = try #require(UserDefaults(suiteName: name))
        defer { defaults.removePersistentDomain(forName: name) }
        let one = ListFoldMemory.list("one", defaults: defaults), two = ListFoldMemory.list("two", defaults: defaults)
        var folds = ListFolds()
        folds.set("/A", open: true, default: false)
        one.save(folds)
        #expect(one.load() == folds)
        #expect(two.load() == ListFolds(), "each list has its own")
        one.forget()
        #expect(one.load() == ListFolds())
    }

    @Test func difficultyIsOfferedOnlyWhereRowsShowOne() {
        #expect(!ListDetailView.showsDifficulty([.behavioural, .fundamentals]))
        #expect(!ListDetailView.showsDifficulty([]))
        #expect(ListDetailView.showsDifficulty([.behavioural, .coding]))
        #expect(ListDetailView.showsDifficulty([.systemDesign]))
    }
}

/// A list with no sections, such as the easiest-first lists of System Design, Build, SQL and Fundamentals: one numbered run.
@Suite("A list with no sections")
struct FlatListTests {
    private static func placed(_ id: String, _ groups: String...) -> ListPlacement { .init(item: .init(id: id), groups: groups) }
    private static let flat = ["a", "b", "c", "d"].map { placed($0) }

    @Test("It is a run of questions, two to a row at two columns, each with its place in the list")
    func aRunOfNumberedQuestions() {
        let tree = ListOutline.tree(Self.flat)
        #expect(tree.children.isEmpty)
        let lines = ListOutline.lines(tree, isVisible: { _ in true }, isOpen: { _ in true })
        #expect(lines.allSatisfy { if case .question(_, nil, _) = $0.content { true } else { false } }, "no section line, and no section to draw a rule beside")
        #expect(ListOutline.rows(lines, columns: 2).map { $0.lines.map(\.id) } == [["question::a", "question::b"], ["question::c", "question::d"]], "across, row by row")
        #expect(ListOutline.numbers(of: Self.flat) == ["a": 1, "b": 2, "c": 3, "d": 4])
    }

    @Test("A number stays with its question when a filter hides the rows above it")
    func numbersStayWithTheirQuestion() {
        let tree = ListOutline.tree(Self.flat)
        let lines = ListOutline.lines(tree, isVisible: { $0.item.id != "b" }, isOpen: { _ in true })
        #expect(lines.map(\.id) == ["question::a", "question::c", "question::d"])
        let numbers = ListOutline.numbers(of: Self.flat)
        #expect(numbers["c"] == 3 && numbers["d"] == 4)
    }

    @Test("A list with any section has no numbers")
    func sectionsMeanNoNumbers() {
        let mixed = [Self.placed("t"), Self.placed("a", "A")]
        #expect(ListOutline.numbers(of: mixed) == [:])
        let deep = [Self.placed("a", "Arrays", "Two pointers"), Self.placed("b", "Heaps", "Top k")]
        #expect(ListOutline.numbers(of: deep) == [:])
    }

    @Test("A Goal page tile that hides its only heading is still a section of a list with sections, and has no numbers")
    func aTilesOnlySectionIsNotNumbered() {
        // A goal made from a company: a flat section for each kind, likeliest first. Combined across categories it is a heading for each.
        let list = [Self.placed("a", "DSA"), Self.placed("b", "DSA"), Self.placed("s", "Behavioural"), Self.placed("t", "Behavioural")]
        for kind in ["DSA", "Behavioural"] {
            let tile = list.filter { $0.groups == [kind] }
            let tree = ListOutline.tree(tile, under: kind)
            #expect(tree.children.isEmpty, "the tile draws no heading")
            #expect(ListOutline.numbers(of: list) == [:], "\(kind) looks as it does on All and on the list's own page")
        }
        #expect(ListOutline.numbers(of: list) == [:], "All")
    }

    @Test("Folds kept from when a list had sections are forgotten; a list with sections, or none read yet, keeps them")
    func foldsOfAFlatListAreForgotten() throws {
        #expect(!ListOutline.hasSections(Self.flat))
        #expect(ListOutline.hasSections(Self.flat + [Self.placed("e", "A")]))
        var folding = ListFolding(remembered: ListFolds(), all: nil)
        #expect(!ListOutline.forgetsFolds(folding, placements: Self.flat), "nothing to forget")
        folding.set("/Easy", open: true, rule: false)
        #expect(ListOutline.forgetsFolds(folding, placements: Self.flat))
        #expect(!ListOutline.forgetsFolds(folding, placements: Self.flat + [Self.placed("e", "A")]))
        #expect(!ListOutline.forgetsFolds(folding, placements: []), "an empty list may only be one whose catalog isn't read yet")
        #expect(ListOutline.forgetsFolds(ListFolding(remembered: ListFolds(), all: false), placements: Self.flat), "Collapse all is forgotten too")

        let name = "lists-folds-" + UUID().uuidString
        let defaults = try #require(UserDefaults(suiteName: name))
        defer { defaults.removePersistentDomain(forName: name) }
        let memory = ListFoldMemory.list("flat", defaults: defaults)
        memory.save(folding.remembered)
        #expect(defaults.data(forKey: memory.key) != nil)
        memory.save(ListFolds())
        #expect(defaults.data(forKey: memory.key) == nil, "nothing is left under the list's key")
    }
}

/// A flat list of SQL questions on the real catalog: its page, its copy and the Goal page number it the same way.
@MainActor
@Suite("A list with no sections on screen", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct FlatListScreenTests {
    private func app() async throws -> (AppModel, TemporaryDirectory, [String], String) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        let ids = try questions(app, in: "sql", limit: 6)
        let list = app.createList(named: "Flat SQL")
        for id in ids { app.addToMyList(list, question: id) }
        return (app, temp, ids, list)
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

    private func flatList(_ app: AppModel, named name: String, _ ids: [String]) -> String {
        let list = app.createList(named: name)
        for id in ids { app.addToMyList(list, question: id) }
        return list
    }

    /// A list of yours with no sections and several kinds of work in its one run, as adding one question at a time made it before
    /// such an add followed Add more lists' rules. Lists like it are still on people's Macs.
    private func olderFlatList(_ app: AppModel, named name: String, _ ids: [String]) throws -> String {
        let list = app.createList(named: name)
        let index = try #require(app.progress.myLists.firstIndex { $0.id == list })
        app.progress.myLists[index].items = ids.map { .init(id: $0) }
        return list
    }

    /// The Goal page's shape on each tile it offers, and on All.
    private func goalShapes(_ app: AppModel, list: String) throws -> [WorkKind?: ListDetailView.Shape] {
        app.setGoal(title: "Onsite", list: list)
        let goal = try #require(app.progress.goal)
        _ = Hosted(GoalPage(app: app, goal: goal))
        let view = try #require(app.list(list))
        let kinds = Set(app.placements(in: view).compactMap { app.workKind($0.item.id) })
        try #require(kinds.count >= 2, "the Goal page shows tiles")
        var out: [WorkKind?: ListDetailView.Shape] = [:]
        let tiles: [WorkKind?] = [nil] + kinds.map { Optional($0) }
        for only in tiles {
            out[only] = ListDetailView(app: app, id: list, asGoal: .init(goal: goal, only: only, title: "Onsite")).shape(of: view)
        }
        return out
    }

    @Test("A goal made from a company has a section for each kind, likeliest first: no tile numbers its rows")
    func aCompanyGoalsTilesHaveNoNumbers() async throws {
        let (app, temp, _, _) = try await app()
        _ = temp
        let code = try questions(app, in: "dsa", limit: 3)
        let stories = try questions(app, in: "behavioural", limit: 3)
        // How a company's Make this my goal builds it (`createList(from:)`): a flat section for each kind, named for the kind.
        let list = app.createList(named: "Acme", sections: [(WorkKind.coding.title, code), (WorkKind.behavioural.title, stories)])
        let shapes = try goalShapes(app, list: list)
        #expect(shapes.keys.contains(.coding) && shapes.keys.contains(.behavioural))
        for (kind, shape) in shapes {
            #expect(shape.numbers.isEmpty && shape.numberDigits == 0, "\(kind?.title ?? "All") looks as the list's own page does")
            #expect(shape.tree.children.isEmpty == (kind != nil), "a tile hides its one heading, All draws them")
        }
    }

    @Test("A list combined across categories has a heading for each: no tile numbers its rows")
    func aCombinedGoalsTilesHaveNoNumbers() async throws {
        let (app, temp, _, sql) = try await app()
        _ = temp
        let design = flatList(app, named: "Flat design", try questions(app, in: "system-design", limit: 3))
        let combined = try #require(app.combineLists([.list(sql), .list(design)], named: "Both"))
        #expect(app.progress.myLists.first { $0.id == combined }?.groups?.map(\.name) == [WorkKind.systemDesign.title, WorkKind.sql.title])
        for (kind, shape) in try goalShapes(app, list: combined) {
            #expect(shape.numbers.isEmpty, "\(kind?.title ?? "All") has no numbers")
        }
    }

    @Test("A card or story opened from a numbered list counts by the number its row shows, whatever the filters hide")
    func theCounterSaysTheRowsNumber() async throws {
        let (app, temp, sqlIDs, _) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 3)
        let stories = try questions(app, in: "behavioural", limit: 2)
        let ids = [sqlIDs[0], cards[0], sqlIDs[1], stories[0], cards[1], stories[1], cards[2]]
        let list = try olderFlatList(app, named: "Mixed", ids)
        app.setMark(.solved, on: sqlIDs[0])
        app.setMark(.solved, on: sqlIDs[1])
        app.open(.list(list), in: .lists)
        app.setMemo("hideDone", "1")
        let shape = ListDetailView(app: app, id: list).shape(of: try #require(app.list(list)))
        #expect(shape.shown == [cards[0], stories[0], cards[1], stories[1], cards[2]], "the two done are hidden")
        #expect(shape.numbers[cards[1]] == 5)

        app.openListRow(cards[1], listID: list, among: shape.shown, title: "Mixed", places: shape.numbers)
        var deck = try #require(app.openCardDeck)
        #expect(deck.ids == cards, "the panel still steps through the cards on screen")
        #expect(deck.counter(of: cards[1])?.place == 5 && deck.counter(of: cards[1])?.count == 7, "5, as the row says, not 2 of 3")
        app.settleOpenCard(among: shape.shown, title: "Mixed", places: shape.numbers)
        deck = try #require(app.openCardDeck)
        #expect(deck.counter(of: cards[1])?.place == 5, "a settled panel keeps counting by the rows' numbers")
        app.stepCard(by: 1)
        #expect(app.openCardDeck?.counter(of: cards[2])?.place == 7)
        app.closeCard()

        app.openListRow(stories[1], listID: list, among: shape.shown, title: "Mixed", places: shape.numbers)
        let storyDeck = app.deck(for: stories[1])
        #expect(storyDeck.ids == stories && storyDeck.showsBar)
        let counter = try #require(storyDeck.counter(of: stories[1]))
        #expect(DeckBar.line(position: counter.place, of: counter.count, title: "Mixed", backTitle: "Mixed") == "Question 6 of 7")

        let plain = QuestionDeck(cards, current: cards[1])
        #expect(plain.counter(of: cards[1])?.place == 2 && plain.counter(of: cards[1])?.count == 3, "a deck with no numbers counts its own")
    }

    @Test("Hide done keeps each number with its question, Next is the first not done, and a copy is numbered the same")
    func numbersFollowTheList() async throws {
        let (app, temp, ids, list) = try await app()
        _ = temp
        app.setMark(.solved, on: ids[1])
        app.setMark(.solved, on: ids[3])
        app.open(.list(list), in: .lists)
        app.setMemo("hideDone", "1")
        let shape = ListDetailView(app: app, id: list).shape(of: try #require(app.list(list)))
        #expect(shape.shown == [ids[0], ids[2], ids[4], ids[5]])
        #expect(shape.shown.map { shape.numbers[$0] } == [1, 3, 5, 6])
        #expect(shape.numberDigits == 1)
        #expect(shape.next?.item.id == ids[0])

        let copy = try #require(app.duplicateList(list, named: "Flat SQL copy"))
        let copied = ListDetailView(app: app, id: copy).shape(of: try #require(app.list(copy)))
        #expect(copied.numbers == shape.numbers, "a copy of a list with no sections has none either")
    }

    @Test("The Goal page numbers a list with no sections on All, and a tile keeps each row's number from the list")
    func theGoalPageNumbersItToo() async throws {
        let (app, temp, ids, _) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        let list = try olderFlatList(app, named: "Older", [ids[0], cards[0]] + ids[1...] + [cards[1]])
        let shapes = try goalShapes(app, list: list)
        #expect(Set(shapes.keys) == [nil, .sql, .fundamentals], "two kinds, so the page shows tiles")
        for (kind, shape) in shapes {
            #expect(shape.numbers[cards[0]] == 2 && shape.numbers[cards[1]] == 8, "\(kind?.title ?? "All"): a row is numbered as on All, not again from 1")
            #expect(shape.numberDigits == 1)
        }
        let tile = try #require(shapes[.fundamentals])
        #expect(tile.shown == cards)
        app.openListRow(cards[1], listID: list, among: tile.shown, title: "Onsite", places: tile.numbers)
        let counter = app.openCardDeck?.counter(of: cards[1])
        #expect(counter?.place == 8 && counter?.count == 8, "the panel says 8 of 8, as on All, not 2 of 2")
    }

    @Test("A question of another kind added on its own to a run puts each kind under its heading, as Add more lists does")
    func oneQuestionAddedFollowsTheListRules() async throws {
        let (app, temp, ids, list) = try await app()
        _ = temp
        let mine = try #require(app.progress.myLists.first { $0.id == list })
        #expect(mine.groups == nil && mine.items?.map(\.id) == ids, "questions of one kind make a run")
        let code = try questions(app, in: "dsa", limit: 1)
        let viaSheet = try olderFlatList(app, named: "Same run", ids)
        app.addToMyList(list, question: code[0])
        let dsa = app.createList(named: "One DSA")
        app.addToMyList(dsa, question: code[0])
        app.addLists([.list(dsa)], to: viaSheet)
        let added = try #require(app.progress.myLists.first { $0.id == list })
        #expect(added.items == nil && added.groups?.map(\.name) == [WorkKind.coding.title, WorkKind.sql.title])
        #expect(added.groups == app.progress.myLists.first { $0.id == viaSheet }?.groups, "the same shape either way")
    }

    @Test("Opening a list with no sections forgets the folds kept for it")
    func openingForgetsFolds() async throws {
        let (app, temp, _, list) = try await app()
        _ = temp
        let memory = ListFoldMemory.list(list)
        defer { memory.forget() }
        memory.save(ListFolds(opened: ["/Easy"], closed: ["/Hard"]))
        app.open(.list(list), in: .lists)
        app.setMemo("foldAll", "closed")
        _ = Hosted(ListDetailView(app: app, id: list))
        #expect(memory.load() == ListFolds() && UserDefaults.standard.data(forKey: memory.key) == nil)
        #expect(app.memo("foldAll") == nil)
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
