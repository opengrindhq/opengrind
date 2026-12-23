import AppKit
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// The goal and lists of your own on the real catalog.
@MainActor
@Suite("Goal, pins and copies in the app", .serialized)
struct GoalAndPinsAppTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    @Test("The goal: one list, a working list, and deleting its own list clears it", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func goal() async throws {
        let (app, temp) = try await app()
        _ = temp
        let list = app.createList(named: "Mine")
        app.setGoal(title: "Onsite", list: list)
        #expect(app.goalList?.id == list && app.workingList?.id == list)
        app.deleteMyList(list)
        #expect(app.progress.goal == nil && app.goalList == nil, "no goal left to ask about")
        #expect(app.progress.lastList != list, "a deleted list isn't the last one worked in")

        app.progress.lastList = list
        let later = app.createList(named: "Later")
        app.setGoal(title: "Later", list: later)
        app.clearGoal()
        #expect(app.progress.lastList == later, "clearing a goal leaves its list as the last one worked in")
    }

    @Test("Renaming the goal's list renames a goal titled after it, and leaves a title of its own")
    func renameFollows() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let list = app.createList(named: "Mine")
        app.setGoal(title: "Mine", list: list)
        #expect(app.renameMyList(list, to: "Renamed"))
        #expect(app.progress.goal?.title == "Renamed")
        app.setGoal(title: "Onsite in May", list: list)
        #expect(app.renameMyList(list, to: "Again"))
        #expect(app.progress.goal?.title == "Onsite in May")
    }

    @Test("What would replace the goal, and whether a company page is the goal's at any level")
    func replacing() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let mine = app.createList(named: "Mine"), other = app.createList(named: "Other")
        #expect(app.goalReplaced(by: other) == nil, "no goal, nothing to replace")
        app.setGoal(title: "Onsite", list: mine, company: "amazon", family: "swe", band: "mid")
        #expect(app.goalReplaced(by: mine) == nil, "the same list is an edit")
        #expect(app.goalReplaced(by: other)?.title == "Onsite")
        #expect(app.goalReplaced(by: nil) == nil)
        #expect(app.goal(forCompany: "amazon") != nil && !app.isGoal(company: "amazon", family: "swe", band: "senior"), "another level still knows the goal")
        #expect(app.goal(forCompany: "stripe") == nil)
        #expect(GoalWords.replacing("Blind 75") == "This replaces Blind 75 as your goal. Your progress stays.")
    }

    @Test("Clear goal asks first, and only when there is a goal to clear")
    func clearGoalAsks() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.askToClearGoal()
        #expect(!app.asksToClearGoal, "no goal, nothing to ask")
        app.setGoal(title: "Onsite", list: app.createList(named: "Mine"))
        app.askToClearGoal()
        #expect(app.asksToClearGoal && app.progress.goal?.title == "Onsite", "asking clears nothing")
        #expect(ClearGoalWords.title("Onsite") == "Clear Onsite as your goal?")
        #expect(ClearGoalWords.message(hasDate: true) == "You can't undo this. Its interview date goes too. Your lists and progress stay.")
        #expect(ClearGoalWords.message(hasDate: false) == "You can't undo this. Your lists and progress stay.")
    }

    @Test("The goal sheet's words follow whether there is a goal and what the button does")
    func goalSheetWords() {
        #expect(GoalWords.sheetTitle(hasGoal: false) == "Set a goal" && GoalWords.sheetTitle(hasGoal: true) == "Change goal")
        #expect(GoalWords.sheetQuestion(changing: false, needsList: false) == "What are you preparing for?")
        #expect(GoalWords.sheetQuestion(changing: true, needsList: false) == "Choose another list, or change the name or date.")
        #expect(GoalWords.sheetQuestion(changing: true, needsList: true) == "Choose a list for this goal.", "name and date can't be changed until there is a list")
        #expect(GoalWords.sheetConfirm(editing: true) == "Save" && GoalWords.sheetConfirm(editing: false) == "Make this my goal")
    }

    @Test("The goal sheet's note says what will happen, and nothing when nothing goes")
    func goalNote() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let a = app.createList(named: "List A"), b = app.createList(named: "List B")
        #expect(app.goalNote(openedOn: nil, chosen: b, name: "List B") == nil, "no goal: the row isn't there at all")
        app.setGoal(title: "Onsite in May", list: a)
        #expect(app.goalNote(openedOn: a, chosen: a, name: "Onsite in May") == nil, "only the date moved")
        #expect(app.goalNote(openedOn: a, chosen: b, name: "Onsite in May") == "Onsite in May moves to List B. Your progress stays.", "it keeps its name, so it isn't going")
        #expect(app.goalNote(openedOn: b, chosen: b, name: "List B") == "This replaces Onsite in May as your goal. Your progress stays.")
        app.setGoal(title: "Onsite in May", list: a, company: "amazon", family: "swe", band: "mid")
        let moved = app.goalNote(openedOn: a, chosen: b, name: "Onsite in May")
        #expect(moved?.contains(" and is no longer tied to ") == true, "what it loses is said: \(moved ?? "")")
        app.setGoal(title: "List B", list: a)
        #expect(app.goalNote(openedOn: a, chosen: b, name: "List B") == "This replaces your current goal. Your progress stays.", "never List B with List B")
    }

    @Test("A goal whose list was retired is only getting a list: nothing says it goes, and it keeps its company")
    func retiredListKeepsTheGoal() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let next = app.createList(named: "Next")
        app.setGoal(title: "Amazon", list: "retired-list", company: "amazon", family: "swe", band: "mid")
        #expect(app.goalList == nil)
        #expect(app.givesGoalItsFirstList(openedOn: "retired-list"))
        #expect(app.goalNote(openedOn: "retired-list", chosen: next, name: "Amazon") == nil)
        app.setGoal(on: next, title: "Amazon", isFirstList: app.givesGoalItsFirstList(openedOn: "retired-list"))
        #expect(app.progress.goal?.list == next && app.progress.goal?.company == "amazon" && app.progress.goal?.band == "mid")
    }

    @Test("Choosing the goal's own list in the sheet brings back its name and date")
    func draftLoadsTheGoal() {
        let when = Date(timeIntervalSince1970: 1_800_000_000)
        let goal = LocalProgress.Goal(title: "Onsite in May", date: when, company: nil, family: nil, band: nil, list: "a")
        let current: GoalDraft.Current = (goal, "Onsite in May")
        var draft = GoalDraft(start: (id: "b", name: "List B"), editing: nil)
        #expect(draft.name == "List B" && draft.date == nil)
        draft.choose(id: "a", listName: "List A", current: current)
        #expect(draft.name == "Onsite in May" && draft.date == when && draft.chosen == "a", "confirming must not overwrite them")
        draft.nameChanged()
        draft.choose(id: "c", listName: "List C", current: current)
        #expect(draft.name == "Onsite in May", "a name of the goal's own stays when another list is tried")

        var typed = GoalDraft(start: (id: "b", name: "List B"), editing: nil)
        typed.name = "My own"
        typed.nameChanged()
        typed.date = when.addingTimeInterval(86_400)
        typed.choose(id: "a", listName: "List A", current: current)
        #expect(typed.name == "My own" && typed.date == when.addingTimeInterval(86_400), "what was typed in this sheet wins")

        var auto = GoalDraft(start: (id: "a", name: "List A"), editing: (LocalProgress.Goal(title: "List A", date: nil, company: nil, family: nil, band: nil, list: "a"), "List A"))
        auto.choose(id: "b", listName: "List B", current: (LocalProgress.Goal(title: "List A", date: nil, company: nil, family: nil, band: nil, list: "a"), "List A"))
        #expect(auto.name == "List B", "a name that was only the list's follows the list")
    }

    @Test("A goal titled only with its list's full name is the list's name, and follows the list")
    func draftTreatsTheFullNameAsTheLists() {
        let goal = LocalProgress.Goal(title: "System Design: HLD Essential", date: nil, company: nil, family: nil, band: nil, list: "a")
        var draft = GoalDraft(start: (id: "a", name: "HLD Essential"), editing: (goal, "HLD Essential"))
        #expect(draft.name == "HLD Essential")
        draft.choose(id: "b", listName: "HLD Core", current: (goal, "HLD Essential"))
        #expect(draft.name == "HLD Core", "the old long title was never the person's own")
    }

    @Test("A curated list goes by its short name in the goal, on Back and in Set a goal", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func shortNameEverywhere() async throws {
        let (app, temp) = try await app()
        _ = temp
        let list = try #require(app.list("system-design-hld-core"))
        let short = app.shortName(of: list)
        #expect(short == "HLD Core")
        #expect(app.goalName(LocalProgress.Goal(title: "System Design: HLD Core", date: nil, company: nil, family: nil, band: nil, list: list.id)) == short, "an old goal")
        #expect(app.goalName(LocalProgress.Goal(title: "", date: nil, company: nil, family: nil, band: nil, list: list.id)) == short)
        #expect(app.goalName(LocalProgress.Goal(title: "Onsite", date: nil, company: nil, family: nil, band: nil, list: list.id)) == "Onsite")
        let question = try #require(app.placements(in: list).first?.item.id)
        app.open(.list(list.id))
        app.openQuestion(question, fromList: list.id)
        #expect(app.backTitle == short)
    }

    @Test("A date that has passed stays selectable; otherwise the earliest is today")
    func earliestDate() {
        let today = Date(timeIntervalSince1970: 1_800_000_000)
        let start = Calendar.current.startOfDay(for: today)
        let past = today.addingTimeInterval(-30 * 86_400), later = today.addingTimeInterval(30 * 86_400)
        #expect(OptionalDateField.earliest(current: past, today: today) == past)
        #expect(OptionalDateField.earliest(current: later, today: today) == start)
        #expect(OptionalDateField.earliest(current: nil, today: today) == start)
    }

    @Test("The first day on offer follows a passed date brought back after the field opened, and only that")
    func dateFloorFollowsTheDraft() {
        let today = Calendar.current.startOfDay(for: Date(timeIntervalSince1970: 1_800_000_000))
        let past = today.addingTimeInterval(-30 * 86_400), later = today.addingTimeInterval(30 * 86_400)
        // Opened on list B with no date, then the goal's own list is clicked and its passed date comes back.
        var draft = GoalDraft(start: (id: "b", name: "B"), editing: nil)
        var floor = OptionalDateField.earliest(current: draft.date, today: today)
        #expect(floor == today)
        let goal = LocalProgress.Goal(title: "Onsite", date: past, company: nil, list: "a")
        draft.choose(id: "a", listName: "A", current: (goal: goal, name: "Onsite"))
        #expect(draft.date == past)
        floor = OptionalDateField.floor(floor, holding: draft.date)
        #expect(floor == past, "the picker can show and keep the real date")
        #expect(OptionalDateField.floor(floor, holding: past.addingTimeInterval(86_400)) == past, "stepping forward doesn't take the passed date away")
        #expect(OptionalDateField.floor(today, holding: later) == today)
        #expect(OptionalDateField.floor(today, holding: nil) == today)
    }

    @Test("A date removed in the sheet stays removed when the goal's own list is clicked; one never touched comes back")
    func removedDateStaysRemoved() {
        let date = Date(timeIntervalSince1970: 1_800_000_000)
        let goal = LocalProgress.Goal(title: "Onsite", date: date, company: nil, list: "a")
        var editing = GoalDraft(start: (id: "a", name: "A"), editing: (goal: goal, name: "Onsite"))
        #expect(editing.date == date)
        editing.date = nil
        editing.choose(id: "b", listName: "B", current: (goal: goal, name: "Onsite"))
        editing.choose(id: "a", listName: "A", current: (goal: goal, name: "Onsite"))
        #expect(editing.date == nil, "Save must not keep a date the person just removed")

        var untouched = GoalDraft(start: (id: "b", name: "B"), editing: nil)
        untouched.choose(id: "a", listName: "A", current: (goal: goal, name: "Onsite"))
        #expect(untouched.date == date)
    }

    @Test("The goal sheet offers Clear goal whenever it is titled Change goal, from whichever list it was opened", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func clearGoalFollowsTheTitle() async throws {
        let (app, temp) = try await app()
        _ = temp
        #expect(!app.goalCanBeCleared, "Set a goal has nothing to clear")
        app.setGoal(on: "blind-75", title: "Blind")
        #expect(!app.isChangingGoal(openedOn: "dsa-essential-150"), "opened on another list")
        #expect(app.goalCanBeCleared)
    }

    @Test("The goal sheet's list is a whole number of lines, and the list it opened with is scrolled into view", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func goalSheetLines() async throws {
        let (app, temp) = try await app()
        _ = temp
        func scroll(_ hosted: Hosted) throws -> NSScrollView { try #require(hosted.mainScroll) }
        let plain = Hosted(SetGoalSheet(app: app, preselected: nil, combine: {}))
        // The rows follow the sheet by a frame.
        try await plain.settle(until: "the rows are laid out") { try scroll(plain).contentView.frame.height == SheetLine.height * CGFloat(SheetLine.shown) }
        let viewport = try scroll(plain).contentView.frame.height
        let document = try #require(try scroll(plain).documentView?.frame.height)
        #expect(viewport == SheetLine.height * CGFloat(SheetLine.shown))
        #expect(document > viewport && document.truncatingRemainder(dividingBy: SheetLine.height) == 0, "headings and rows are one height")
        #expect(try scroll(plain).contentView.bounds.origin.y == 0, "nothing chosen, nothing scrolled")

        let groups = ListsGallery.pickGroups(lists: app.allLists, tracks: [], categories: app.repo?.categories() ?? [], category: app.category(of:),
                                             count: app.questionCount(of:), keeping: nil)
        let last = try #require(groups.last?.rows.last?.listID)
        let chosen = Hosted(SetGoalSheet(app: app, preselected: last, combine: {}))
        try await chosen.settle(until: "the chosen list is scrolled to") { try scroll(chosen).contentView.bounds.origin.y > 0 }
    }

    @Test("Make this my goal ends on the Goal page however the list was made, and any other new list ends on its own page", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func makingAListLandsOneWay() async throws {
        let (app, temp) = try await app()
        _ = temp
        let plain = try #require(app.combineLists([.list("blind-75")], named: "Plain", makeGoal: false, date: nil))
        app.go(.lists)
        app.showMade(list: plain, goalWas: nil)
        #expect(app.section == .lists && app.path == [.list(plain)])

        let goal = try #require(app.combineLists([.list("blind-75")], named: "Aim", makeGoal: true, date: nil))
        app.showMade(list: goal, goalWas: nil)
        #expect(app.path.last == .list(goal) && app.sidebarLit == .goal)
    }

    @Test("New list offers the catalog's lists when the catalog opens under it", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func newListFillsWhenTheCatalogOpens() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = app.repo
        app.repo = nil
        let sheet = Hosted(CombineListsSheet(app: app, mode: .combine))
        try await sheet.settle(until: "the sheet's rows are laid out") { sheet.mainScroll?.documentView != nil }
        let before = try #require(sheet.mainScroll?.documentView?.frame.height)
        app.repo = repo
        app.catalogRevision += 1
        try await sheet.settle(until: "the curated lists arrive without closing the sheet") {
            let after = sheet.mainScroll?.documentView?.frame.height ?? 0
            return after > before && after > SheetLine.height * CGFloat(SheetLine.shown)
        }
    }

    @Test("A tick on Add to list puts the question in that list at once, and takes it out again")
    func addToListTicks() async throws {
        let (app, temp) = try await app()
        _ = temp
        let one = app.createList(named: "One"), two = app.createList(named: "Two")
        func holds(_ list: String) -> Bool { app.progress.myLists.first { $0.id == list }?.allItems.contains { $0.id == "two-sum" } ?? false }
        app.setInMyList(one, question: "two-sum", true)
        #expect(holds(one) && !holds(two))
        app.setInMyList(one, question: "two-sum", true)
        #expect(app.progress.myLists.first { $0.id == one }?.allItems.count == 1, "never twice")
        #expect(AddToListRow.of(app.progress.myLists, question: "two-sum") == [.init(id: two, name: "Two", has: false), .init(id: one, name: "One", has: true)],
                "newest first, as on Lists")
        app.setInMyList(one, question: "two-sum", false)
        #expect(!holds(one))
    }

    @Test("New list offers every list and track the picker has, each once", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func newListOffersEverything() async throws {
        let (app, temp) = try await app()
        _ = temp
        let mine = app.createList(named: "Mine")
        app.addToMyList(mine, question: "two-sum")
        let all = app.listPickGroups().flatMap(\.rows).map(\.source), shown = app.listPickRounds().flatMap(\.rows).map(\.source)
        #expect(Set(shown) == Set(all) && shown.count == Set(shown).count)
        #expect(app.listPickRounds().first?.rows.map(\.source) == [.list(mine)], "yours first")
        #expect(!app.listPickRounds(excluding: mine).flatMap(\.rows).contains { $0.source == .list(mine) }, "a list isn't brought into itself")
    }

    @Test("A note coming or going doesn't move a sheet's buttons")
    func noteKeepsItsPlace() {
        func height(_ text: String?) -> CGFloat {
            let view = NSHostingView(rootView: ReservedSheetNote(text: text).frame(width: 512))
            view.layoutSubtreeIfNeeded()
            return view.fittingSize.height
        }
        let empty = height(nil)
        #expect(empty > 10)
        #expect(height("This replaces Onsite as your goal. Your progress stays.") == empty, "the usual note fits the line that's kept for it")
        #expect(height(String(repeating: "A long name that wraps. ", count: 5)) > empty, "a longer note still shows whole")
    }

    @Test("Going to the goal from Posts lands where the level shows")
    func goalFromPosts() {
        #expect(CompanyScreen.tabShowingGoal(from: .posts) == .questions)
        #expect(CompanyScreen.tabShowingGoal(from: .expect) == .expect)
        #expect(CompanyScreen.tabShowingGoal(from: .questions) == .questions)
    }

    @Test("A pinned goal list is the tile, not a row as well", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func pinnedGoalShowsOnce() async throws {
        let (app, temp) = try await app()
        _ = temp
        let goal = app.createList(named: "Goal"), other = app.createList(named: "Other")
        app.togglePin(goal)
        app.togglePin(other)
        #expect(app.sidebarPinnedLists.map(\.id) == [goal, other])
        app.setGoal(title: "Goal", list: goal)
        #expect(app.sidebarPinnedLists.map(\.id) == [other])
        app.clearGoal()
        #expect(app.sidebarPinnedLists.map(\.id) == [goal, other], "the row comes back with the goal gone")
    }

    @Test("An empty list isn't offered as a goal, unless it already is the goal", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func emptyListsAreNotGoals() async throws {
        let (app, temp) = try await app()
        _ = temp
        let id = app.createList(named: "Empty")
        let view = try #require(app.list(id))
        #expect(!app.canBeGoal(view))
        app.setGoal(title: "Empty", list: id)
        #expect(app.canBeGoal(try #require(app.list(id))), "its name and date can still be changed")
    }

    @Test("A list offers an assessment only while an unsolved question on it can be one", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func assessmentOffer() async throws {
        let (app, temp) = try await app()
        _ = temp
        let all = app.allEntries(limit: 8_000)
        let interview = try #require(all.first { $0.supports(.interview) && $0.isPlayable }?.id)
        let noInterview = try #require(all.first { !$0.supports(.interview) }?.id)
        let without = app.createList(named: "None")
        app.addToMyList(without, question: noInterview)
        #expect(app.assessmentPool(app.placements(in: try #require(app.list(without))).map(\.item.id)).isEmpty)
        let with = app.createList(named: "One")
        app.addToMyList(with, question: interview)
        #expect(app.assessmentPool(app.placements(in: try #require(app.list(with))).map(\.item.id)) == [interview])
        app.setMark(.solved, on: interview)
        #expect(app.assessmentPool(app.placements(in: try #require(app.list(with))).map(\.item.id)).isEmpty, "solved: the button goes, it doesn't stay grey")
    }

    @Test("Assessment draws only from the rows the filters leave", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func assessmentFollowsFilters() async throws {
        let (app, temp) = try await app()
        _ = temp
        let able = app.allEntries(limit: 8_000).filter { $0.supports(.interview) && $0.isPlayable && ListDetailView.rowShowsDifficulty(app.workKind($0.id)) }
        let easy = try #require(able.first { $0.difficulty == .easy }?.id)
        let hard = try #require(able.first { $0.difficulty == .hard }?.id)
        let id = app.createList(named: "Mixed", sections: [(name: "All", questions: [easy, hard])])
        let view = try #require(app.list(id))
        #expect(ListDetailView(app: app, id: id).shape(of: view).interviews == 2)

        app.setMemo("difficulty", "hard")
        let filtered = ListDetailView(app: app, id: id).shape(of: view)
        #expect(filtered.interviews == 1, "the tooltip counts the rows on the page")
        #expect(app.assessmentPool(filtered.shown) == [hard], "the easy one is not on the page, so it can't be picked")
    }

    @Test("The assessment's words count right")
    func assessmentWords() {
        #expect(ListDetailView.assessmentHelp(interviews: 1).contains("the one unsolved question here"))
        #expect(ListDetailView.assessmentHelp(interviews: 12).contains("one of the 12 unsolved questions here"))
    }

    @Test("A combined list with no questions is made, but can't become the goal", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func combiningNothingIntoAGoal() async throws {
        let (app, temp) = try await app()
        _ = temp
        let blank = app.createList(named: "Blank")
        let empty = try #require(app.combineLists([.list(blank)], named: "Nothing", makeGoal: true, date: nil))
        #expect(app.list(empty) != nil)
        #expect(app.progress.goal == nil)
        let full = try #require(app.combineLists([.list("blind-75")], named: "Something", makeGoal: true, date: nil))
        #expect(app.progress.goal?.list == full)
    }

    @Test("Clear goal is offered when changing the goal, not when another list would take its place", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func clearGoalOnlyOnTheGoal() async throws {
        let (app, temp) = try await app()
        _ = temp
        #expect(!app.isChangingGoal(openedOn: nil), "no goal")
        app.setGoal(title: "Onsite", list: "blind-75")
        #expect(app.isChangingGoal(openedOn: "blind-75"))
        #expect(!app.isChangingGoal(openedOn: "dsa-essential-150"))
        #expect(!app.isChangingGoal(openedOn: nil))
        app.setGoal(title: "No list yet", list: nil, company: "amazon")
        #expect(app.isChangingGoal(openedOn: nil), "Home's Choose a list on a goal with no list")
        #expect(app.givesGoalItsFirstList(openedOn: nil), "so the sheet asks for a list, and Clear goal stays")
        #expect(!app.goalNoteCanAppear(openedOn: nil), "giving it a list replaces nothing, so no room is kept")
        #expect(app.goalNoteCanAppear(openedOn: "blind-75"))
    }

    @Test("A goal with no list keeps its company when it gets its first list, and loses it when replaced", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func firstListKeepsTheGoal() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.setGoal(title: "Amazon", list: nil, company: "amazon", family: "swe", band: "mid")
        #expect(app.givesGoalItsFirstList(openedOn: nil))
        #expect(!app.givesGoalItsFirstList(openedOn: "blind-75"), "opened from another list, it replaces and says so")
        app.setGoal(on: "blind-75", title: "Amazon", isFirstList: true)
        #expect(app.progress.goal?.list == "blind-75" && app.progress.goal?.company == "amazon" && app.progress.goal?.family == "swe" && app.progress.goal?.band == "mid")
        #expect(!app.givesGoalItsFirstList(openedOn: nil), "it has one now")

        app.setGoal(title: "Amazon", list: nil, company: "amazon", family: "swe", band: "mid")
        app.setGoal(on: "dsa-essential-150", title: "Essentials")
        #expect(app.progress.goal?.company == nil, "the replace note was shown: nothing of the old goal stays")
    }

    @Test("A company page's goal button names the goal's level")
    func companyGoalWords() {
        #expect(CompanyPageWords.goalElsewhere(level: "SDE II") == "Open goal: SDE II")
        #expect(CompanyPageWords.goalElsewhere(level: nil) == "Open goal")
        #expect(CompanyPageWords.goalElsewhereHelp(company: "Amazon", level: "SDE II") == "Your goal is for SDE II at Amazon. This page shows a different level.")
        #expect(CompanyPageWords.goalElsewhereHelp(company: "Amazon", level: nil) == "Your goal is for Amazon at another level. This opens its list.")
    }

    @Test("Saved follows what you save and unsave", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func savedFollowsSaving() async throws {
        let (app, temp) = try await app()
        _ = temp
        func post(_ id: Int, _ time: TimeInterval) -> Experience {
            Experience(id: id, company: "amazon", date: Date(timeIntervalSince1970: time), precision: "month", postedAt: Date(timeIntervalSince1970: time), rounds: [])
        }
        app.feedCache = (app.catalogRevision, [post(1, 2_000), post(2, 1_000)])
        app.mergedFeedCache = nil
        #expect(app.savedFeed.isEmpty)
        app.toggleSaved(2)
        #expect(app.savedFeed.map(\.id) == [2])
        app.toggleSaved(1)
        #expect(app.savedFeed.map(\.id) == [1, 2])
        app.toggleSaved(2)
        #expect(app.savedFeed.map(\.id) == [1])
    }

    @Test("A post that was never sent can be deleted with no account; one the server has can't")
    func deletingAPostAndAccounts() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        #expect(app.account == nil)
        #expect(!app.deleteNeedsAccount(-2))
        #expect(app.deleteNeedsAccount(17))
    }

    @Test("A plan's id says its company, role and level")
    func planParts() {
        let level = AppModel.planParts("plan-amazon--swe--mid")
        #expect(level?.company == "amazon" && level?.family == "swe" && level?.band == "mid")
        let whole = AppModel.planParts("plan-amazon")
        #expect(whole?.company == "amazon" && whole?.family == nil && whole?.band == nil)
        #expect(AppModel.planParts("dsa-essential-150") == nil && AppModel.planParts("plan-") == nil)
    }

    @Test("Making a list the goal replaces the old one; a plan brings its company, and a made list counts each repeat once", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func goalFromAList() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.setGoal(on: "dsa-essential-150", title: "Interview", date: nil)
        #expect(app.progress.goal?.list == "dsa-essential-150" && app.progress.goal?.company == nil)
        app.setGoal(on: "plan-amazon--swe--mid", title: "Amazon SDE II", date: Date(timeIntervalSince1970: 1_800_000_000))
        #expect(app.progress.goal?.title == "Amazon SDE II" && app.progress.goal?.company == "amazon" && app.progress.goal?.band == "mid")
        #expect(app.progress.goal?.date != nil, "one goal at a time: the second replaced the first")

        let picks: [ListSource] = [.list("dsa-essential-150"), .list("blind-75")]
        let tally = app.combineTally(picks)
        let id = try #require(app.combineLists(picks, named: "Both"))
        let made = try #require(app.list(id))
        #expect(made.items.count == tally.questions && tally.repeats > 0, "Blind 75 is inside DSA Essential 150 in part: the repeats are counted, once each in the list")
        #expect(made.list.description.isEmpty, "the page doesn't say how the list was made")
    }

    @Test("The picker has no row for a track that a list already is, and curated names drop their category", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func pickerRows() async throws {
        let (app, temp) = try await app()
        _ = temp
        let sources = app.listPickGroups().flatMap(\.rows).map(\.source)
        // A track has no row exactly when a list holds its very questions. Whether that is so of a given pair is the catalog's to say:
        // lists are carried over between their rebuilds, so a question added since (the 70th Build one) leaves its track one longer
        // than its list for a while, and the track then rightly has its row. The rule is read from the data, not from today's ids.
        var hidden = 0
        for (listID, trackID) in [("system-design-hld-complete", "hld"), ("build-complete", "lld")] {
            let listed = Set(try #require(app.list(listID)).list.allItems.map(\.id))
            let tracked = Set(try #require(app.repo?.trackSource(trackID)).questionIDs)
            #expect(sources.contains(.list(listID)), "\(listID) is offered")
            #expect(sources.contains(.track(trackID)) == (listed != tracked), "\(trackID) has a row only when \(listID) isn't the same questions")
            #expect(app.listSourceTracks.contains { $0.id == trackID }, "the track is there to be left out")
            if listed == tracked { hidden += 1 }
        }
        #expect(hidden > 0, "at least one track is a list's twin, so the rule is exercised")

        let essential = try #require(app.list("system-design-hld-essential"))
        #expect(app.shortName(of: essential) == "HLD Essential")
        let mine = try #require(app.list(app.createList(named: "System Design: mine")))
        #expect(app.shortName(of: mine) == "System Design: mine", "a list of yours keeps the name you gave it")
    }

    @Test("A name another list has can't be used, and nothing new means nothing to add", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func namesAndAdding() async throws {
        let (app, temp) = try await app()
        _ = temp
        #expect(!app.canUseListName("blind 75 "), "taken, whatever its case")
        #expect(!app.canUseListName("   "))
        #expect(app.canUseListName("Something new"))
        let id = app.createList(named: "Mine")
        #expect(app.canUseListName("Mine", except: id), "renaming a list to its own name")

        let blind = app.combineTally([.list("blind-75")], addingTo: id)
        #expect(blind.questions > 0 && blind.repeats == 0)
        app.addLists([.list("blind-75")], to: id)
        let again = app.combineTally([.list("blind-75")], addingTo: id)
        #expect(again.questions == 0 && again.repeats == blind.questions, "the list has all of them already")
    }

    @Test("A question opened from a list makes it the last list worked in", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func lastList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let view = try #require(app.list("dsa-essential-150"))
        app.open(.list(view.id), in: .lists)
        #expect(app.progress.lastList == nil, "looking at a list isn't working in it")
        app.openQuestion(try #require(view.items.first?.id))
        #expect(app.progress.lastList == view.id)
        #expect(app.workingList?.id == view.id)
    }

    @Test("Pinning a company puts it after the lists; a goal, a duplicate, a combination", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func copies() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.togglePin(company: "amazon")
        #expect(app.isPinned(company: "amazon"))
        let source = try #require(app.list("dsa-essential-150"))
        let copyID = try #require(app.duplicateList("dsa-essential-150", named: "\(source.name) copy"))
        let copy = try #require(app.list(copyID))
        #expect(copy.isMine && copy.name == "\(source.name) copy")
        #expect(copy.list.groups?.map(\.name) == source.list.groups?.map(\.name), "its sections are kept")
        #expect(app.tally(of: copy).total == app.tally(of: source).total)
        #expect(app.duplicateList("dsa-essential-150", named: "\(source.name) copy").flatMap(app.list)?.name == "\(source.name) copy 2")

        let track = try #require(app.listSourceTracks.first { $0.categoryID == "build" })
        let combined = try #require(app.combineLists([.list("dsa-essential-150"), .list("blind-75"), .track(track.id)], named: "Everything"))
        let made = try #require(app.list(combined))
        #expect(made.list.groups?.map(\.name).contains("Low-level design") == true, "two categories: the category is the top level")
        #expect(made.list.groups?.map(\.name).contains("Blind 75") == false, "a source's own name is never a level")
        let essential = try #require(app.list("blind-75"))
        #expect(Set(made.items.map(\.id)).count == made.items.count, "a question in two sources is in once")
        #expect(Set(essential.items.map(\.id)).isSubset(of: Set(made.items.map(\.id))))
        #expect(app.tally(of: made)[.lowLevelDesign].total == track.count)
        #expect(app.isListNameTaken("everything") && !app.renameMyList(copyID, to: "Everything"))

        let count = made.items.count
        #expect(app.addLists([.list("dsa-essential-150")], to: combined))
        #expect(try #require(app.list(combined)).items.count == count, "nothing new to add")
    }

    @Test("Done means the same on every path: a mark, a story, a card", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func oneCount() async throws {
        let (app, temp) = try await app()
        _ = temp
        let view = try #require(app.list("dsa-essential-150"))
        let id = try #require(view.items.first?.id)
        let before = app.tally(of: view).done
        app.setMark(.solved, on: id)
        #expect(app.status(of: id) == .solved && app.isDone(id))
        #expect(app.tally(of: view).done == before + 1)
        #expect(app.progress(of: view).solved == before + 1 && app.catalogProgress(of: view).solved == before + 1)
        #expect(app.lastSolved(id) != nil)
        app.setMark(nil, on: id)
        #expect(app.tally(of: view).done == before)
    }
}
