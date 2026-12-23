import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import Testing
@testable import OpenGrindSession

/// One goal pointing at one list, what an older app's rows become, and copies of lists.
@Suite("Goal, pins and lists of your own")
struct GoalAndListsTests {
    static let when = Date(timeIntervalSince1970: 1_800_000_000)

    /// A user.db at the old rows: this file, not anyone's real one.
    static func oldFile(_ directory: URL, _ rows: String...) throws -> UserStore {
        let store = try UserProgressTests.store(directory)
        for row in rows { try store.database?.execute(row) }
        return store
    }

    // MARK: What an older app left

    @Test("A goal with an active list keeps that list; pins and follows carry over")
    func goalKeepsItsList() throws {
        let temp = TemporaryDirectory()
        let user = try Self.oldFile(temp.url,
            "INSERT INTO goal (id, company_id, target_on, active_list, title) VALUES (1, 'amazon', '2026-12-01', 'dsa-essential-150', 'Amazon onsite')",
            "INSERT INTO pinned_list VALUES ('blind-75', 0), ('sql-core', 1)",
            "INSERT INTO follow VALUES ('amazon'), ('stripe')")
        let progress = UserProgressStore(user: user).load()
        #expect(progress.goal?.title == "Amazon onsite" && progress.goal?.company == "amazon" && progress.goal?.list == "dsa-essential-150")
        #expect(progress.goal?.date != nil)
        #expect(progress.lastList == nil)
        #expect(progress.pinnedLists == ["blind-75", "sql-core"])
        #expect(Set(progress.pinnedCompanies) == ["amazon", "stripe"])
    }

    @Test("An active list with no goal is the list you last worked in, and no goal appears")
    func activeListAlone() throws {
        let temp = TemporaryDirectory()
        let user = try Self.oldFile(temp.url, "INSERT INTO goal (id, active_list) VALUES (1, 'blind-75')")
        let progress = UserProgressStore(user: user).load()
        #expect(progress.goal == nil)
        #expect(progress.lastList == "blind-75")
    }

    @Test("progress.json's active list and follows come in under the new words")
    func legacyFile() throws {
        let json = """
        {"marks":{},"myLists":[],"pinnedLists":[],"followedCompanies":["acme"],"savedExperiences":[],"helpfulExperiences":[],"reportedExperiences":[],"myPosts":[],"taps":[],
         "goal":{"title":"Onsite","company":"acme"},"activeList":"dsa-essential-150"}
        """
        var progress = try JSONDecoder().decode(LocalProgress.self, from: Data(json.utf8))
        #expect(progress.pinnedCompanies == ["acme"] && progress.lastList == "dsa-essential-150")
        progress.adoptActiveList()
        #expect(progress.goal?.list == "dsa-essential-150" && progress.lastList == nil)
    }

    @Test("The goal's list, role and level, and the last list, survive user.db")
    func roundTrip() throws {
        let temp = TemporaryDirectory()
        var user = try UserProgressTests.store(temp.url)
        var progress = LocalProgress()
        progress.goal = .init(title: "Goal", date: nil, company: "amazon", family: "swe", band: "mid", list: "plan-amazon--swe--mid")
        try UserProgressStore(user: user).save(progress, replacing: LocalProgress())
        user.close()
        user = try UserProgressTests.store(temp.url)
        #expect(UserProgressStore(user: user).load().goal == progress.goal)

        var noGoal = progress
        noGoal.goal = nil
        noGoal.lastList = "dsa-essential-150"
        try UserProgressStore(user: user).save(noGoal, replacing: progress)
        let read = UserProgressStore(user: user).load()
        #expect(read.goal == nil && read.lastList == "dsa-essential-150")

        var nothing = noGoal
        nothing.lastList = nil
        try UserProgressStore(user: user).save(nothing, replacing: noGoal)
        #expect(try user.database?.scalarInt("SELECT count(*) FROM goal") == 0)
    }

    // MARK: One count

    @Test("Each kind is counted, with its own meaning of done and its last time")
    func tally() {
        let kinds: [String: WorkKind] = ["a": .coding, "b": .coding, "s": .sql, "d": .systemDesign, "l": .lowLevelDesign, "st": .behavioural, "c": .fundamentals, "c2": .fundamentals]
        let later = Self.when.addingTimeInterval(3_600)
        let facts = WorkFacts(
            history: [],
            marks: ["a": .init(status: .solved, at: Self.when), "b": .init(status: .attempted, at: Self.when), "s": .init(status: .solvedWithHelp, at: later)],
            stories: ["st": later],
            cards: ["c": CardMarkRecord(questionID: "c", mark: .knew, seen: 1, at: Self.when), "c2": CardMarkRecord(questionID: "c2", mark: .partly, seen: 1, at: later)])
        let ids = ["a", "b", "a", "s", "d", "l", "st", "c", "c2", "missing"]
        let tally = WorkTally(ids: ids, kind: { kinds[$0] }, facts: facts)
        #expect(tally.total == 8, "a question listed twice counts once; one not in the catalog doesn't count")
        #expect(tally.done == 4)
        #expect(tally[.coding].done == 1 && tally[.coding].total == 2)
        #expect(tally[.sql].done == 1)
        #expect(tally[.behavioural].done == 1, "a written story counts")
        #expect(tally[.fundamentals].done == 1 && tally[.fundamentals].total == 2, "a card counts only when you knew it")
        #expect(tally[.lowLevelDesign].total == 1)
        #expect(tally.kinds.map(\.kind.title) == ["Coding", "System design", "Low-level design", "SQL", "Behavioural", "CS basics"], "the categories' order, on every page")
        #expect(WorkTally(ids: ["a"], kind: { kinds[$0] }, facts: facts).kinds.count == 1, "kinds it doesn't have are left out")
    }

    @Test("A question's kind comes from its category first")
    func kinds() {
        #expect(WorkKind.of(category: "build", answer: "design") == .lowLevelDesign)
        #expect(WorkKind.of(category: "system-design", answer: "design") == .systemDesign)
        #expect(WorkKind.of(category: "sql", answer: "query") == .sql)
        #expect(WorkKind.of(category: "behavioural", answer: "story") == .behavioural)
        #expect(WorkKind.of(category: "fundamentals", answer: "card") == .fundamentals)
        #expect(WorkKind.of(category: "dsa", answer: "code") == .coding)
        #expect(WorkKind.of(category: "debug-review", answer: "fix") == .coding)
    }

    // MARK: Copies

    static func item(_ id: String) -> CatalogLists.Item { .init(id: id) }
    static let empty = CatalogLists.List(id: "my-new", name: "New", kind: .mine, description: "")

    @Test("A duplicate keeps its sections and drops core and stretch")
    func duplicate() {
        let source = ListMaking.Source(
            name: "DSA 100", items: [Self.item("top")],
            groups: [.init(name: "Arrays", items: [.init(id: "two-sum", tier: .stretch)], groups: [.init(name: "Hash", items: [Self.item("anagrams")])])])
        let made = ListMaking.adding([source], to: Self.empty)
        #expect(made.items?.map(\.id) == ["top"])
        #expect(made.groups?.map(\.name) == ["Arrays"] && made.groups?[0].groups?[0].name == "Hash")
        #expect(made.allItems.allSatisfy { $0.tier == nil })
    }

    static let categories = ["x": "Coding", "y": "Coding", "z": "Coding", "w": "Coding", "d1": "System design", "d2": "System design", "s": "SQL"]
    static func category(_ id: String) -> String? { categories[id] }

    @Test("Category headings go in the categories' order whichever list was picked first, and adding one moves nothing already there")
    func headingOrder() {
        let dsa = ListMaking.Source(name: "A", items: [Self.item("x")])
        let design = ListMaking.Source(name: "D", items: [Self.item("d1")])
        let sql = ListMaking.Source(name: "S", items: [Self.item("s")])
        let made = ListMaking.adding([sql, design, dsa], to: Self.empty, categoryOf: Self.category)
        #expect(made.groups?.map(\.name) == ["Coding", "System design", "SQL"])
        #expect(made.groups?.map { $0.allItems.map(\.id) } == [["x"], ["d1"], ["s"]], "no heading is left empty or gets another's question")

        let two = ListMaking.adding([dsa, sql], to: Self.empty, categoryOf: Self.category)
        #expect(ListMaking.adding([design], to: two, categoryOf: Self.category).groups?.map(\.name) == ["Coding", "System design", "SQL"], "a new one takes its place")

        var older = Self.empty
        older.groups = [.init(name: "SQL", items: [Self.item("s")]), .init(name: "Coding", items: [Self.item("x")])]
        let kept = ListMaking.adding([ListMaking.Source(name: "More", items: [Self.item("y")])], to: older, categoryOf: Self.category)
        #expect(kept.groups?.map(\.name) == ["SQL", "Coding"], "a list already combined stays as it is")
    }

    @Test("Combining across categories: the category, then each list's sections; a question in two is in once; sub-topics go")
    func combineAcross() {
        let dsa = ListMaking.Source(name: "DSA 100", groups: [.init(name: "A", items: nil, groups: [.init(name: "A1", items: [Self.item("x"), Self.item("y")]), .init(name: "A2", items: [Self.item("z")])])])
        let design = ListMaking.Source(name: "Design", items: [Self.item("x"), Self.item("d1")], groups: [.init(name: "Caching", items: [Self.item("d2")])])
        let made = ListMaking.adding([dsa, design], to: Self.empty, categoryOf: Self.category)
        #expect(made.groups?.map(\.name) == ["Coding", "System design"])
        #expect(made.groups?[0].groups?.map(\.name) == ["A"], "a sub-topic folds into its section")
        #expect(made.groups?[0].groups?[0].items?.map(\.id) == ["x", "y", "z"])
        #expect(made.groups?[1].items?.map(\.id) == ["d1"], "a question outside any section sits under its category")
        #expect(made.groups?[1].groups?.map(\.name) == ["Caching"])
        #expect(made.allItems.map(\.id) == ["x", "y", "z", "d1", "d2"])
    }

    @Test("Combining within one category adds no level, keeps two, and joins sections of one name")
    func combineWithin() {
        let one = ListMaking.Source(name: "One", groups: [.init(name: "A", items: [Self.item("x")], groups: [.init(name: "A1", items: [Self.item("y")])])])
        let two = ListMaking.Source(name: "Two", groups: [.init(name: "A", items: [Self.item("z"), Self.item("x")])])
        let made = ListMaking.adding([one, two], to: Self.empty, categoryOf: Self.category)
        #expect(made.groups?.map(\.name) == ["A"])
        #expect(made.groups?[0].items?.map(\.id) == ["x", "z"])
        #expect(made.groups?[0].groups?.map(\.name) == ["A1"])
    }

    @Test("A combined list used as a source does not nest a category inside itself")
    func recombine() {
        let combined = ListMaking.adding([ListMaking.Source(name: "D", groups: [.init(name: "A", items: [Self.item("x")])]),
                                          ListMaking.Source(name: "S", groups: [.init(name: "B", items: [Self.item("d1")])])], to: Self.empty, categoryOf: Self.category)
        let source = ListMaking.Source(name: "Again", placed: combined.groups!.flatMap { top in (top.groups ?? []).flatMap { inner in (inner.items ?? []).map { ($0, [top.name, inner.name]) } } })
        let more = ListMaking.Source(name: "SQL", groups: [.init(name: "Joins", items: [Self.item("s")])])
        let made = ListMaking.adding([source, more], to: Self.empty, categoryOf: Self.category)
        #expect(made.groups?.map(\.name) == ["Coding", "System design", "SQL"])
        #expect(made.groups?[0].groups?.map(\.name) == ["A"])
    }

    @Test("Adding more to a list of yours skips what it has, leaves no empty section, and moves nothing already there")
    func addMore() {
        var mine = ListMaking.adding([ListMaking.Source(name: "One", groups: [.init(name: "A", items: [Self.item("x")])])], to: Self.empty, categoryOf: Self.category)
        #expect(mine.groups?.map(\.name) == ["A"], "the list's only category needs no heading")
        mine = ListMaking.adding([ListMaking.Source(name: "One", groups: [.init(name: "A", items: [Self.item("x"), Self.item("y")])]),
                                  ListMaking.Source(name: "Two", items: [Self.item("x")])], to: mine, categoryOf: Self.category)
        #expect(mine.groups?.map(\.name) == ["A"], "the same category joins its sections")
        #expect(mine.groups?[0].items?.map(\.id) == ["x", "y"])

        mine = ListMaking.adding([ListMaking.Source(name: "Design", groups: [.init(name: "Caching", items: [Self.item("d1")])])], to: mine, categoryOf: Self.category)
        #expect(mine.groups?.map(\.name) == ["A", "System design"], "another category goes under its heading; A stays where it was")
        #expect(mine.groups?[1].groups?.map(\.name) == ["Caching"])

        mine = ListMaking.adding([ListMaking.Source(name: "More", groups: [.init(name: "B", items: [Self.item("z")])])], to: mine, categoryOf: Self.category)
        #expect(mine.groups?.map(\.name) == ["A", "Coding", "System design"], "a list of several categories has no only one, so everything new is headed, in the categories' order")
    }

    @Test("Another category added to a list of yours with no sections puts the list's own run under its category's heading too")
    func addToAFlatList() {
        // A Duplicate of a flat System Design list, then a flat SQL list added to it.
        let copy = ListMaking.adding([ListMaking.Source(name: "HLD Core", items: [Self.item("d2"), Self.item("d1")])], to: Self.empty)
        let sql = ListMaking.Source(name: "SQL Essential 50", items: [Self.item("s")])
        #expect(ListMaking.combineNote([sql], to: copy, categoryOf: Self.category) == "Grouped by category.", "true of the questions already there too")
        let made = ListMaking.adding([sql], to: copy, categoryOf: Self.category)
        #expect(made.items == nil, "nothing is left with no heading above the new one")
        #expect(made.groups?.map(\.name) == ["System design", "SQL"])
        #expect(made.groups?.map { $0.allItems.map(\.id) } == [["d2", "d1"], ["s"]], "the run keeps its order")
        #expect(made.groups?.allSatisfy { $0.groups == nil } == true)

        let more = ListMaking.Source(name: "HLD Essential", items: [Self.item("d1"), Self.item("d3")])
        let same = ListMaking.adding([more], to: copy)
        #expect(same.groups == nil && same.items?.map(\.id) == ["d2", "d1", "d3"], "the same category, or no way to tell categories, keeps the run")
        #expect(ListMaking.combineNote([ListMaking.Source(name: "Design", items: [Self.item("d1")])], to: copy, categoryOf: Self.category) == nil)
        #expect(ListMaking.adding([ListMaking.Source(name: "Design", items: [Self.item("d1")])], to: copy, categoryOf: Self.category).groups == nil,
                "nothing new, nothing headed")
    }

    @Test("Within one category, a list with no sections beside lists with sections becomes a section with its name, never loose rows above them")
    func flatBesideSections() {
        let blind = ListMaking.Source(name: "Blind 75", groups: [.init(name: "Arrays", items: [Self.item("x")]), .init(name: "Trees", items: [Self.item("y")])])
        let flat = ListMaking.Source(name: "My DSA", items: [Self.item("z"), Self.item("x")])

        // A new list from both, whichever comes first.
        let made = ListMaking.adding([blind, flat], to: Self.empty, categoryOf: Self.category)
        #expect(made.items == nil, "no row sits above the sections")
        #expect(made.groups?.map(\.name) == ["Arrays", "Trees", "My DSA"])
        #expect(made.groups?.last?.items?.map(\.id) == ["z"], "a question already in is in once")
        #expect(ListMaking.combineNote([blind, flat], categoryOf: Self.category) == "A list with no sections becomes a section with its name.")

        // A list with sections added to a list of yours with none: the list's own run becomes a section, first, in its order.
        var mine = Self.empty
        mine.name = "My DSA"
        mine.items = [Self.item("z"), Self.item("w")]
        let grown = ListMaking.adding([blind], to: mine, categoryOf: Self.category)
        #expect(grown.items == nil)
        #expect(grown.groups?.map(\.name) == ["My DSA", "Arrays", "Trees"])
        #expect(grown.groups?.first?.items?.map(\.id) == ["z", "w"])
        #expect(ListMaking.combineNote([blind], to: mine, categoryOf: Self.category) == "A list with no sections becomes a section with its name.")
        #expect(ListMaking.adding([ListMaking.Source(name: "Again", groups: [.init(name: "A", items: [Self.item("z")])])], to: mine, categoryOf: Self.category) == mine,
                "nothing new moves nothing")

        // A list with no sections added to an older copy that still has its sections.
        let older = ListMaking.adding([blind], to: Self.empty)
        let added = ListMaking.adding([ListMaking.Source(name: "HLD Complete", items: [Self.item("w"), Self.item("x")])], to: older, categoryOf: Self.category)
        #expect(added.items == nil && added.groups?.map(\.name) == ["Arrays", "Trees", "HLD Complete"])
        #expect(added.groups?.last?.items?.map(\.id) == ["w"])

        // Two lists with no sections still make one run.
        let run = ListMaking.adding([flat, ListMaking.Source(name: "More", items: [Self.item("w")])], to: Self.empty, categoryOf: Self.category)
        #expect(run.groups == nil && run.items?.map(\.id) == ["z", "x", "w"])
    }

    @Test("One question added on its own lands under the section Bring in another list would give it, and first there")
    func oneQuestion() {
        // A run of System Design, then an SQL question: both under their category's heading, as adding a list of SQL does.
        let copy = ListMaking.adding([ListMaking.Source(name: "HLD Core copy", items: [Self.item("d1"), Self.item("d2")])], to: Self.empty)
        let sql = ListMaking.adding(question: "s", to: copy, categoryOf: Self.category)
        #expect(sql == ListMaking.adding([ListMaking.Source(name: "SQL", items: [Self.item("s")])], to: copy, categoryOf: Self.category))
        #expect(sql.items == nil && sql.groups?.map(\.name) == ["System design", "SQL"])
        // Its own category: the start of the run, and once however often it is asked for.
        let more = ListMaking.adding(question: "d3", to: copy, categoryOf: { $0 == "d3" ? "System design" : Self.category($0) })
        #expect(more.groups == nil && more.items?.map(\.id) == ["d3", "d1", "d2"])
        #expect(ListMaking.adding(question: "d3", to: more, categoryOf: Self.category) == more)
        // A list of its category with sections: a section of its own, never a loose row above them.
        let sectioned = ListMaking.adding([ListMaking.Source(name: "Blind 75", groups: [.init(name: "Arrays", items: [Self.item("x")])])], to: Self.empty)
        let one = ListMaking.adding(question: "y", to: sectioned, categoryOf: Self.category)
        #expect(one.items == nil && one.groups?.map(\.name) == ["Added", "Arrays"])
        #expect(ListMaking.adding(question: "z", to: one, categoryOf: Self.category).groups?.first?.items?.map(\.id) == ["z", "y"])
        // Added at the end by an earlier version: the section comes up with what is in it.
        var older = one
        older.groups?.reverse()
        #expect(ListMaking.adding(question: "z", to: older, categoryOf: Self.category).groups?.map { $0.allItems.map(\.id) } == [["z", "y"], ["x"]])
        // A company's list: the section named for its category.
        var company = Self.empty
        company.groups = [.init(name: "Coding", items: [Self.item("x")])]
        #expect(ListMaking.adding(question: "y", to: company, categoryOf: Self.category).groups?.map { $0.allItems.map(\.id) } == [["y", "x"]])
        // Topics under a category's heading, as combined lists have: beside them, never loose after them.
        var combined = Self.empty
        combined.groups = [.init(name: "Coding", groups: [.init(name: "Arrays", items: [Self.item("x")])]), .init(name: "SQL", items: [Self.item("s")])]
        let beside = ListMaking.adding(question: "y", to: combined, categoryOf: Self.category)
        #expect(beside.groups?.map(\.name) == ["Coding", "SQL"] && beside.groups?.first?.items == nil)
        #expect(beside.groups?.first?.groups?.map(\.name) == ["Added", "Arrays"])
        // Topics of several categories with no headings: before the first of its category.
        var topics = Self.empty
        topics.groups = [.init(name: "Joins", items: [Self.item("s")]), .init(name: "Arrays", items: [Self.item("x")])]
        #expect(ListMaking.adding(question: "y", to: topics, categoryOf: Self.category).groups?.map { $0.allItems.map(\.id) } == [["s"], ["y"], ["x"]])
        // An empty list starts a run.
        #expect(ListMaking.adding(question: "s", to: Self.empty, categoryOf: Self.category).items?.map(\.id) == ["s"])
    }

    @Test("A combined name is built from its picks")
    func suggestedName() {
        #expect(ListMaking.suggestedName(for: []) == "")
        #expect(ListMaking.suggestedName(for: ["DSA 100"]) == "DSA 100 copy")
        #expect(ListMaking.suggestedName(for: ["A", "B"]) == "A + B")
        #expect(ListMaking.suggestedName(for: ["A", "B", "C", "D"]) == "A + B + 2 more")
    }

    @Test("The note says what combining really does")
    func combineNote() {
        let oneSection = ListMaking.Source(name: "One", groups: [.init(name: "A", items: [Self.item("x")])])
        let same = ListMaking.Source(name: "Two", groups: [.init(name: "A", items: [Self.item("y")])])
        let deep = ListMaking.Source(name: "Deep", groups: [.init(name: "A", items: nil, groups: [.init(name: "A1", items: [Self.item("z")])])])
        let design = ListMaking.Source(name: "D", groups: [.init(name: "C", items: [Self.item("d1")])])
        #expect(ListMaking.combineNote([oneSection], categoryOf: Self.category) == nil, "nothing happens to one list's sections")
        #expect(ListMaking.combineNote([oneSection, same], categoryOf: Self.category) == "Sections with the same name become one.")
        #expect(ListMaking.combineNote([oneSection, design], categoryOf: Self.category) == "Grouped by category, then by each list's sections.")
        #expect(ListMaking.combineNote([deep, design], categoryOf: Self.category) == "Grouped by category, then by each list's sections. Sub-topics aren't kept, because a list has two levels.")
    }

    @Test("Combining lists with no sections says nothing about sections")
    func combineNoteWithoutSections() {
        let designCore = ListMaking.Source(name: "HLD Core", items: [Self.item("d1")])
        let designMore = ListMaking.Source(name: "HLD Essential", items: [Self.item("d1"), Self.item("d2")])
        let sql = ListMaking.Source(name: "SQL Essential 50", items: [Self.item("s")])
        #expect(ListMaking.combineNote([designCore, designMore], categoryOf: Self.category) == nil, "two flat lists of one category make one flat list")
        #expect(ListMaking.combineNote([designCore, sql], categoryOf: Self.category) == "Grouped by category.", "there are no sections to keep under the headings")

        let mine = ListMaking.adding([ListMaking.Source(name: "Mine", groups: [.init(name: "A", items: [Self.item("x")])])], to: Self.empty)
        #expect(ListMaking.combineNote([ListMaking.Source(name: "More", items: [Self.item("y")])], to: mine, categoryOf: Self.category)
                == "A list with no sections becomes a section with its name.", "only the list of yours has sections, so none join")
        let same = ListMaking.Source(name: "Two", groups: [.init(name: "A", items: [Self.item("y")])])
        #expect(ListMaking.combineNote([same], to: mine, categoryOf: Self.category) == "Sections with the same name become one.",
                "a list with sections added to one of yours with sections")
    }

    @Test("The total of a combination counts a question once and says how many repeats there are")
    func combineTally() {
        let one = ListMaking.Source(name: "One", groups: [.init(name: "A", items: [Self.item("x"), Self.item("y")])])
        let two = ListMaking.Source(name: "Two", items: [Self.item("x"), Self.item("w")])
        let three = ListMaking.Source(name: "Three", items: [Self.item("w")])
        #expect(ListMaking.tally([one, two]) == (questions: 3, repeats: 1))
        #expect(ListMaking.tally([one, two, three]) == (questions: 3, repeats: 2))
        #expect(ListMaking.tally([]) == (questions: 0, repeats: 0))
        let made = ListMaking.adding([one, two, three], to: Self.empty)
        #expect(made.allItems.count == ListMaking.tally([one, two, three]).questions, "the total shown is the list made")

        let holding = ListMaking.adding([one], to: Self.empty)
        #expect(ListMaking.tally([one], addingTo: holding) == (questions: 0, repeats: 2), "what the list has isn't added again")
        #expect(ListMaking.tally([one, two], addingTo: holding) == (questions: 1, repeats: 3), "only what would really be added counts")
    }

    @Test("Names stay unique, whatever their case")
    func names() {
        #expect(ListMaking.uniqueName(" Work ", among: []) == "Work")
        #expect(ListMaking.uniqueName("work", among: ["Work", "WORK 2"]) == "work 3")
        #expect(ListMaking.sameName("  Café ", "cafe"))
    }

    @Test("Removing a question reaches into sections and takes an emptied one away")
    func remove() {
        let list = CatalogLists.List(id: "m", name: "M", kind: .mine, description: "", groups: [.init(name: "A", items: [Self.item("a")], groups: [.init(name: "B", items: [Self.item("b")])])])
        let out = ListMaking.removing("b", from: list)
        #expect(out.groups?.map(\.name) == ["A"] && out.groups?[0].groups == nil)
        #expect(ListMaking.removing("a", from: out).groups == nil)
    }

    @Test("A placed list becomes a tree; a third level folds into the second")
    func placed() {
        let source = ListMaking.Source(name: "S", placed: [(Self.item("t"), []), (Self.item("a"), ["A"]), (Self.item("b"), ["A", "B"]), (Self.item("c"), ["A", "B", "C"])])
        #expect(source.items.map(\.id) == ["t"])
        #expect(source.groups.count == 1 && source.groups[0].items?.map(\.id) == ["a"] && source.groups[0].groups?[0].items?.map(\.id) == ["b", "c"])
    }

    @Test("An 812-question list with sections survives user.db in order and is quick to save and read")
    func bigListRoundTrip() throws {
        let temp = TemporaryDirectory()
        let user = try UserProgressTests.store(temp.url)
        let store = UserProgressStore(user: user)
        let groups = (0..<20).map { g in
            CatalogLists.Group(
                name: "Section \(g)", items: (0..<21).map { Self.item("q-\(g)-\($0)") },
                groups: (0..<2).map { s in .init(name: "Sub \(s)", items: (0..<10).map { Self.item("q-\(g)-\(s)-\($0)") }) })
        }
        var progress = LocalProgress()
        progress.myLists = [ListMaking.adding([ListMaking.Source(name: "Big", items: (0..<12).map { Self.item("t\($0)") }, groups: groups)], to: Self.empty)]
        #expect(progress.myLists[0].allItems.count == 12 + 20 * 41)
        let clock = ContinuousClock()
        let saving = try clock.measure { try store.save(progress, replacing: LocalProgress()) }
        var read: [CatalogLists.List] = []
        let reading = clock.measure { read = store.load().myLists }
        #expect(read[0].allItems.map(\.id) == progress.myLists[0].allItems.map(\.id))
        #expect(read[0].groups?.map(\.name) == progress.myLists[0].groups?.map(\.name))
        #expect(read[0].groups?[3].groups?.map(\.name) == ["Sub 0", "Sub 1"])
        print("812 questions: saved in \(saving), read in \(reading)")
        withinBudget(saving < .milliseconds(300), "\(saving)")
        withinBudget(reading < .milliseconds(100), "\(reading)")
    }
}

@Suite("A company's sections")
struct CompanySectionsTests {
    @Test func aCompanysSectionsUseTheKindsWordsInTheCategoriesOrder() {
        func category(_ id: String, _ answer: String) -> CatalogRepository.Category { .init(id: id, name: id, answer: answer, count: 1) }
        let categories = [category("dsa", "code"), category("build", "build"), category("system-design", "design"), category("sql", "query"),
                          category("behavioural", "story"), category("fundamentals", "card"), category("debug-review", "fix")]
        let sections = WorkKind.sections(of: categories, counts: ["dsa": 10, "debug-review": 2, "build": 3, "system-design": 4, "sql": 5, "behavioural": 1, "fundamentals": 0])
        #expect(sections.map(\.name) == ["Coding", "System design", "Low-level design", "SQL", "Behavioural"])
        #expect(sections.first?.categories == ["dsa", "debug-review"] && sections.first?.count == 12, "two categories that are one kind are one section")
    }
}
