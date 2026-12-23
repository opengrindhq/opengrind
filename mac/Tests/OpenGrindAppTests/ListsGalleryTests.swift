import Foundation
import OpenGrindDossier
import Testing
@testable import OpenGrindApp
@testable import OpenGrindSession

/// The Lists gallery's order: yours, then each category's lists (DSA, System Design, Build, SQL,
/// Behavioural, Fundamentals, then any other in the catalog's order). Within a category the curated
/// starters lead. And its words: no "learning path", and one of a thing is never plural.
@MainActor
@Suite("Lists gallery")
struct ListsGalleryTests {
    static let categories: [CatalogRepository.Category] = [
        .init(id: "dsa", name: "DSA", answer: "code", count: 9),
        .init(id: "build", name: "Build", answer: "build", count: 9),
        .init(id: "system-design", name: "System Design", answer: "design", count: 9),
        .init(id: "sql", name: "SQL", answer: "query", count: 9),
        .init(id: "behavioural", name: "Behavioural", answer: "story", count: 9),
        .init(id: "fundamentals", name: "Fundamentals", answer: "card", count: 9),
        .init(id: "debug-review", name: "Codebase", answer: "fix", count: 0),
    ]

    static func list(_ id: String, _ name: String, _ kind: CatalogLists.Kind, category: String? = nil, size: Int = 3) -> ListView {
        let items = (0..<size).map { CatalogLists.Item(id: "\(id)-q\($0)") }
        return ListView(list: .init(id: id, name: name, kind: kind == .mine ? .path : kind, description: "", items: items, category: category),
                        members: nil, isMine: kind == .mine)
    }

    @Test func aListOfYoursShowsNoDescriptionAndACuratedOneShowsItsOwn() {
        let saved = "DSA 100 and SQL, combined into one list.\nA copy made when you created it."
        let mine = ListView(list: .init(id: "m", name: "Mine", kind: .mine, description: saved), members: nil, isMine: true)
        #expect(ListAbout.words(mine, rounds: ["Coding", "System design"]) == "Your list · Coding and system design", "text saved on an older list stays saved and isn't shown")
        #expect(ListAbout.words(mine, rounds: []) == "Your list")
        let curated = ListView(list: .init(id: "c", name: "Curated", kind: .path, description: "The core patterns."), members: nil, isMine: false)
        #expect(ListAbout.words(curated, rounds: ["Coding"]) == "The core patterns.")
        let bare = ListView(list: .init(id: "b", name: "Bare", kind: .path, description: ""), members: nil, isMine: false)
        #expect(ListAbout.words(bare, rounds: ["Coding"]) == nil)
    }

    @Test func kindsOfWorkComeInTheGallerysOrder() {
        #expect(ListsGallery.leading.map { WorkKind.of(category: $0, answer: "") } == WorkKind.allCases, "a goal's tiles and the Lists page's headings agree")
    }

    @Test func groupsComeInTheOrderPeopleLookForThem() {
        let lists = [
            Self.list("company-amazon", "Amazon", .company),
            Self.list("sql-all", "SQL all", .classic, category: "sql", size: 140),
            Self.list("system-design-hld", "System design: High-level design", .classic, category: "system-design", size: 252),
            Self.list("system-design-starter", "System design starter", .classic, category: "system-design", size: 25),
            Self.list("system-design-aiinfra", "System design: AI infrastructure", .classic, category: "system-design", size: 34),
            Self.list("sql-core", "SQL core", .classic, category: "sql", size: 59),
            Self.list("build-starter", "Build starter", .classic, category: "build"),
            Self.list("dsa-500", "DSA 500", .path, category: "dsa", size: 500),
            Self.list("dsa-essential-150", "DSA Essential 150", .path, category: "dsa", size: 100),
            Self.list("blind-75", "Blind 75", .path, category: "dsa", size: 75),
            Self.list("plan-amazon--swe--mid", "Amazon SDE II", .plan),
            Self.list("my-list", "Mine", .mine),
            Self.list("fundamentals-core", "Fundamentals core", .classic, category: "fundamentals"),
            Self.list("behavioural-starter", "Behavioural starter", .classic, category: "behavioural"),
        ]
        let groups = ListsGallery.groups(lists, categories: Self.categories, category: { $0.list.category })
        #expect(groups.map(\.group) == [.mine, .category("dsa"), .category("system-design"), .category("build"), .category("sql"),
                                        .category("behavioural"), .category("fundamentals")])
        #expect(groups[1].lists.map(\.id) == ["blind-75", "dsa-essential-150", "dsa-500"], "curated paths first, each taking in the one before")
        #expect(groups[2].lists.map(\.id) == ["system-design-starter", "system-design-aiinfra", "system-design-hld"])
        #expect(groups[4].lists.map(\.id) == ["sql-core", "sql-all"])
        #expect(!groups.flatMap(\.lists).contains { $0.kind == .company || $0.kind == .plan }, "a company's questions are on its page")
        #expect(groups.map { ListsGallery.title(of: $0.group, categories: Self.categories) }
                == ["Your lists", "DSA", "System Design", "Build", "SQL", "Behavioural", "Fundamentals"])
    }

    @Test func aGroupWithNoListsIsLeftOut() {
        let groups = ListsGallery.groups([Self.list("dsa-essential-150", "DSA Essential 150", .path, category: "dsa")], categories: Self.categories,
                                         category: { $0.list.category })
        #expect(groups.map(\.group) == [.category("dsa")], "no Yours, no Companies, no empty category")
        let unknown = ListsGallery.groups([Self.list("x", "Across", .path)], categories: Self.categories, category: { _ in nil })
        #expect(unknown.map(\.group) == [.category("")])
        #expect(ListsGallery.title(of: .category(""), categories: Self.categories) == "Across categories")
    }

    @Test func everyGroupShowsWithYourListsFirst() {
        let lists = [
            Self.list("company-amazon", "Amazon", .company),
            Self.list("dsa-essential-150", "DSA Essential 150", .path, category: "dsa"),
            Self.list("sql-core", "SQL core", .classic, category: "sql"),
            Self.list("my-list", "Mine", .mine),
        ]
        let groups = ListsGallery.groups(lists, categories: Self.categories, category: { $0.list.category })
        #expect(groups.map(\.group) == [.mine, .category("dsa"), .category("sql")], "no row of shelves: the headings do its job")
    }

    @Test func aCategoryIsNotRepeatedUnderItsOwnHeading() {
        #expect(ListsGallery.shortName("System Design: Machine Learning Systems", categoryName: "System Design") == "Machine Learning Systems")
        #expect(ListsGallery.shortName("System design: AI infrastructure", categoryName: "System Design") == "AI infrastructure", "whatever its case")
        #expect(ListsGallery.shortName("System Design:", categoryName: "System Design") == "System Design:", "never leaves nothing")
        #expect(ListsGallery.shortName("SQL: Joins", categoryName: "System Design") == "SQL: Joins", "another category's prefix stays")
        #expect(ListsGallery.shownName("System Design: Caching", in: .mine, title: "System Design") == "System Design: Caching", "your own list's name is yours")
    }

    @Test func thePickerIsGroupedInTheGallerysOrderWithNothingCutOff() {
        var lists = (0..<20).map { Self.list("dsa-\($0)", "DSA list \($0)", .classic, category: "dsa") }
        lists += [
            Self.list("my", "Mine", .mine),
            Self.list("empty", "Nothing in it", .mine, size: 0),
            Self.list("sd-ml", "System Design: Machine Learning", .classic, category: "system-design"),
            Self.list("excluded", "The list being added to", .mine),
            Self.list("company-x", "X", .company),
        ]
        let tracks: [CatalogRepository.Track] = [
            .init(id: "ml", name: "Machine Learning", categoryID: "system-design", count: 9),
            .init(id: "infra", name: "Infrastructure", categoryID: "system-design", count: 4),
            .init(id: "ood", name: "Object design", categoryID: "build", count: 7),
            .init(id: "none", name: "No questions", categoryID: "sql", count: 0),
        ]
        let groups = ListsGallery.pickGroups(lists: lists, tracks: tracks, categories: Self.categories, category: { $0.list.category },
                                             count: { $0.list.allItems.count }, excluding: "excluded")
        #expect(groups.map(\.title) == ["Your lists", "DSA", "System Design", "Build"], "a category with only a track keeps its place")
        #expect(groups[0].rows.map(\.name) == ["Mine"], "no empty list, and not the list being added to")
        #expect(groups[1].rows.count == 20, "nothing is cut off")
        #expect(groups[2].rows.map(\.source) == [.list("sd-ml"), .track("infra")], "lists then tracks, and a track a list stands for is left out")
        #expect(groups[2].rows[0].shownName == "Machine Learning" && groups[2].rows[0].name == "System Design: Machine Learning")

        let sameSize = Self.list("hld-complete", "HLD Complete", .classic, category: "system-design", size: 4)
        var asked: [String] = []
        let withTwin = ListsGallery.pickGroups(lists: lists + [sameSize], tracks: tracks, categories: Self.categories, category: { $0.list.category },
                                               count: { $0.list.allItems.count }, sameQuestions: { track, view in
                                                   asked.append(view.id)
                                                   return track.id == "infra" && view.id == "hld-complete"
                                               })
        #expect(!withTwin.flatMap(\.rows).contains { $0.source == .track("infra") }, "another name for the same questions is still the same list")
        #expect(asked == ["hld-complete"], "only a list of the track's size is read")

        let found = ListsGallery.filtered(groups, query: "system")
        #expect(found.map(\.title) == ["System Design"], "a row is searched with its heading; empty groups go")
        #expect(ListsGallery.filtered(groups, query: "  ").count == groups.count)
        #expect(ListsGallery.pickGroups(lists: [Self.list("empty", "Empty", .mine, size: 0)], tracks: [], categories: Self.categories, category: { _ in nil },
                                        count: { $0.list.allItems.count }, keeping: "empty").map(\.title) == ["Your lists"], "the goal's own stays")
    }

    @Test func searchReadsARowAsItIsSeenWithTheHeadingAboveIt() {
        func row(_ id: String, _ shown: String, full: String? = nil) -> ListPickRow { .init(source: .list(id), name: full ?? shown, shownName: shown, count: 1) }
        let groups = [
            ListPickGroup(group: .category("dsa"), title: "DSA", rows: [row("b", "Blind 75"), row("d", "DSA Starter")]),
            ListPickGroup(group: .category("system-design"), title: "System Design", rows: [row("h", "HLD Core", full: "System Design: HLD Core")]),
            ListPickGroup(group: .category("fundamentals"), title: "Fundamentals", rows: [row("e", "Embedded Systems"), row("o", "Operating Systems Blind Spots")]),
        ]
        func names(_ query: String) -> [String] { ListsGallery.filtered(groups, query: query).flatMap(\.rows).map(\.shownName) }
        #expect(names("fundamentals") == ["Embedded Systems", "Operating Systems Blind Spots"], "a heading finds its lists")
        #expect(names("dsa") == ["DSA Starter", "Blind 75"], "a heading keeps every list under it, the name that says so first")
        #expect(names("hld system") == ["HLD Core"], "words can be split between name and heading")
        #expect(names("design") == ["HLD Core"])
        #expect(names("core design hld") == ["HLD Core"])
        #expect(names("blind").contains("Operating Systems Blind Spots") && names("blind").first == "Blind 75")
        #expect(names("zzz").isEmpty)
    }

    @Test func aHiddenCategoryPrefixIsNotWhatIsSearched() {
        let rows = [ListPickRow(source: .list("h"), name: "System Design: HLD Core", shownName: "HLD Core", count: 1)]
        let other = [ListPickGroup(group: .mine, title: "Your lists", rows: rows)]
        #expect(ListsGallery.filtered(other, query: "system").isEmpty, "only the name and heading on screen count")
    }

    @Test func aSuggestedNameStandsUntilOneIsTyped() {
        #expect(CombineListsSheet.name(typed: "", suggested: "A + B") == "A + B")
        #expect(CombineListsSheet.name(typed: "  ", suggested: "A + B") == "A + B", "spaces aren't a name")
        #expect(CombineListsSheet.name(typed: " Onsite ", suggested: "A + B + 1 more") == "Onsite", "a typed name survives more picks")
        #expect(CombineListsSheet.name(typed: "", suggested: nil) == "", "nothing picked and nothing typed: Create is off")
    }

    @Test func theNewListSheetGroupsListsAsTheListsPageDoes() throws {
        func row(_ source: ListSource) -> ListPickRow { .init(source: source, name: "n", shownName: "n", count: 1) }
        let groups = [
            ListPickGroup(group: .mine, title: "Your lists", rows: [row(.list("my"))]),
            ListPickGroup(group: .category("dsa"), title: "Coding", rows: [row(.list("blind-75"))]),
            ListPickGroup(group: .category("system-design"), title: "System design",
                          rows: [row(.list("system-design-hld-core")), row(.list("system-design-mobile")), row(.track("caching"))]),
            ListPickGroup(group: .category("no-such-category"), title: "New kind", rows: [row(.list("later"))]),
        ]
        let shown = ListsGallery.byRound(groups, tabs: [try #require(HomeFile.shared.round("system-design"))])
        #expect(shown.map(\.title) == ["Your lists", "System design", "Coding", "Frontend and mobile", "New kind"], "yours, then your rounds, and nothing lost")
        #expect(shown[1].rows.map(\.source) == [.list("system-design-hld-core"), .track("caching")], "a track goes where its category does")
        #expect(shown[3].rows.map(\.source) == [.list("system-design-mobile")])
        #expect(Set(shown.map(\.id)).count == shown.count)
    }

    @Test func theLineUnderForYouSaysWhoseListsComeFirst() {
        let pick = HomeFile.Card(id: "a", kind: .pick), mine = HomeFile.Card(id: "b", kind: .mine), goal = HomeFile.Card(id: "c", kind: .goal)
        #expect(ListsView.line([pick]) == "One list for each of your rounds")
        #expect(ListsView.line([mine, pick]) == "Your lists first, then our picks for your rounds")
        #expect(ListsView.line([goal, mine, pick]) == "Your goal first, then your lists and our picks")
        #expect(ListsView.line([goal, pick]) == "Your goal first, then our picks for your rounds")
        #expect(ListsView.line([goal, mine]) == "Your goal first, then pinned lists, then lists you made")
        #expect(ListsView.line([mine]) == "Pinned lists first, then lists you made")
        #expect(ListsView.cardColumns(width: 719) == 2 && ListsView.cardColumns(width: 720) == 3)
    }

    @Test func squaresRunOverSeveralLinesAndNeverPastFive() {
        let grid = ListCard.grid(count: 75)
        #expect(grid.perLine(width: 333) == 28 && grid.lines(count: 75, width: 333) == 3)
        #expect(grid.height(count: 75, width: 333) == CGFloat(33), "three squares and the two gaps between them")
        #expect(ListCard.grid(count: 50).size == 13 && ListCard.grid(count: 51).size == 9)
        for count in [0, 1, 112, 113, 500, 1_000, 5_000] {
            #expect(ListCard.grid(count: count).lines(count: count, width: 333) <= 5, "\(count) questions")
        }
        #expect(grid.height(count: 0, width: 333) == 0)
        #expect(SquareGrid().questionsPerSquare(count: 1_000, width: 100) == 1, "only a card has a limit")
    }

    @Test func inAVeryLongListOneSquareStandsForSeveralQuestions() {
        let grid = SquareGrid(size: 9, gap: 3, maxLines: 1)
        let marks = [SquareMark(strength: .easy, isDone: true), .init(strength: .hard, isDone: false), .init(strength: .hard, isDone: true), .init(strength: .medium, isDone: false)]
        #expect(grid.squares(marks, width: 21) == [ListSquare(strength: .hard, done: 0.5), ListSquare(strength: .hard, done: 0.5)],
                "the harder on a tie, and green over the share that is done")
        #expect(grid.squares(marks, width: 60).map(\.done) == [1, 0, 1, 0], "one each while they fit")
    }

    @Test func deletingAListSaysItIsTheGoalOnlyWhenItIs() {
        #expect(DeleteListWords.message(isGoal: true).contains("This list is your goal."))
        #expect(!DeleteListWords.message(isGoal: false).contains("goal"))
    }

    @Test func oneOfAThingIsNeverPlural() {
        #expect(Format.count(1, "topic") == "1 topic")
        #expect(Format.count(2, "topic") == "2 topics")
        #expect(Format.count(1_204, "question") == "1,204 questions")
        #expect(Format.count(1, "company", "companies") == "1 company")
        #expect(Format.count(3, "company", "companies") == "3 companies")
    }

    @Test func theCompleteListSitsWithTheOnesThatLeadToIt() {
        let lists = [Self.list("z", "AI Systems", .classic), Self.list("sd-complete", "HLD Complete", .classic), Self.list("sd-core", "HLD Core", .path, size: 2),
                     Self.list("sd-essential", "HLD Essential", .path, size: 3)]
        #expect(lists.sorted(by: ListsGallery.starterFirst).map(\.id) == ["sd-core", "sd-essential", "sd-complete", "z"])
    }

    @Test func oneListIsNeverCalledAFewAndAddingCountsOnlyWhatIsNew() {
        let one = CombineListsSheet.tallyWords(questions: 75, repeats: 0, picks: 1, adding: false)
        #expect(one.lead == "75 questions." && one.rest == nil, "one list has nothing to appear twice in")
        #expect(CombineListsSheet.tallyWords(questions: 75, repeats: 0, picks: 1, adding: true).lead == "75 to add.")
        #expect(CombineListsSheet.tallyWords(questions: 95, repeats: 0, picks: 2, adding: false).rest == "None appear twice.")
        #expect(CombineListsSheet.tallyWords(questions: 80, repeats: 3, picks: 2, adding: false).rest == "3 appear twice and are kept once.")
        #expect(CombineListsSheet.tallyWords(questions: 80, repeats: 1, picks: 2, adding: false).rest == "1 appears twice and is kept once.")
        #expect(CombineListsSheet.tallyWords(questions: 80, repeats: 3, picks: 3, adding: false).rest == "3 repeats, each kept once.", "some may be there three times")
        #expect(CombineListsSheet.tallyWords(questions: 0, repeats: 75, picks: 1, adding: true).lead == "Nothing new to add.")
        #expect(CombineListsSheet.tallyWords(questions: 0, repeats: 0, picks: 0, adding: false).lead == "Nothing picked. It starts empty.")
        #expect(CombineListsSheet.tallyWords(questions: 0, repeats: 0, picks: 0, adding: true).lead == "Pick at least one list.")
    }

    @Test func addingNeverCallsWhatTheListAlreadyHasARepeat() {
        let overlap = CombineListsSheet.tallyWords(questions: 40, repeats: 35, picks: 1, adding: true, held: 35)
        #expect(overlap.lead == "40 to add." && overlap.rest == "35 are there already.")
        let two = CombineListsSheet.tallyWords(questions: 12, repeats: 3, picks: 2, adding: true)
        #expect(two.lead == "12 to add." && two.rest == nil)
    }

    @Test func onlyATakenNameGetsANote() {
        #expect(ListNameWords.note(isTaken: true) == "Another list has this name.")
        #expect(ListNameWords.note(isTaken: false) == " ", "not on an empty name, or the sheet opens with a complaint; a space keeps the line's height")
    }

    @Test func returnInASheetsSearchBoxConfirmsNothing() {
        #expect(SheetKeys.confirm(searchHasFocus: true, query: "amazon", rowPicked: false) == nil, "Return with words typed is part of searching")
        #expect(SheetKeys.confirm(searchHasFocus: true, query: "amazon", rowPicked: true) == .defaultAction, "a row was picked, which ended the search and left the box ready")
        #expect(SheetKeys.confirm(searchHasFocus: false, query: "amazon", rowPicked: false) == .defaultAction, "the focus is elsewhere in the sheet")
        #expect(SheetKeys.confirm(searchHasFocus: true, query: " ", rowPicked: false) == .defaultAction, "nothing to search for: Make this my goal opens here")
    }

    @Test func noScreenSaysLearningPath() throws {
        let sources = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../Sources/OpenGrindApp").standardized
        let files = FileManager.default.enumerator(at: sources, includingPropertiesForKeys: nil)?.compactMap { $0 as? URL }.filter { $0.pathExtension == "swift" } ?? []
        #expect(files.count > 100)
        for file in files {
            let text = try String(contentsOf: file, encoding: .utf8)
            #expect(!text.localizedCaseInsensitiveContains("learning path"), "\(file.lastPathComponent) says learning path")
            for word in ["One list for each track", "Add from other lists"] { #expect(!text.contains(word), "\(file.lastPathComponent) says \(word)") }
        }
    }
}
