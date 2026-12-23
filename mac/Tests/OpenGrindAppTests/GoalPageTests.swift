import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The Goal page is the goal's list route: every way to the goal lands on it, Back and Forward know it, and nothing shows a goal
/// that has gone. Lists of your own, so no catalog is needed.
@MainActor
@Suite("The Goal page's moves", .serialized)
struct GoalPageMovesTests {
    private func app() -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        return (RoomFixtures.app(root: temp.url, questionsOnDisk: false), temp)
    }

    @Test("Only the goal's list draws the Goal page, and it still does once the list is gone")
    func routeChoice() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim"), other = app.createList(named: "Other")
        #expect(!app.showsGoalPage(forList: goal), "no goal yet")
        app.setGoal(title: "Onsite", list: goal)
        #expect(app.showsGoalPage(forList: goal) && !app.showsGoalPage(forList: other))
        app.progress.myLists.removeAll { $0.id == goal }
        #expect(app.showsGoalPage(forList: goal), "it says the list is gone and offers another")
    }

    @Test("With a goal there is no Home: the sidebar loses its row, Home's place is the Goal page, and clearing the goal brings Home back")
    func goalTakesHomesPlace() {
        let (app, temp) = app()
        _ = temp
        #expect(app.showsHome && app.sidebarSections.first == .home)
        let goal = app.createList(named: "Aim")
        app.go(.home)
        app.open(.company("amazon"))
        app.setGoal(title: "Onsite", list: goal)
        app.settleHome()
        #expect(!app.showsHome && !app.sidebarSections.contains(.home))
        #expect(app.section == .companies && app.path == [.company("amazon")], "a page opened on Home moves to its own section")
        #expect(app.backTitle == "Onsite", "and Back finds the Goal page where Home was")
        app.back()
        #expect(app.section == .lists && app.path == [.list(goal)] && app.sidebarLit == .goal)
        app.go(.home)
        #expect(app.section == .lists && app.path == [.list(goal)], "Home's own place is the Goal page")

        app.clearGoal()
        #expect(app.showsHome && app.sidebarSections.first == .home)
        #expect(app.section == .lists && app.path == [.list(goal)], "cleared on its page, the list stays open")
    }

    @Test("A goal found at launch, with Home on screen, moves straight to the Goal page with nothing behind it")
    func goalAtLaunch() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Onsite", list: goal)
        #expect(app.section == .home, "the app starts on Home's place")
        app.settleHome()
        #expect(app.section == .lists && app.path == [.list(goal)] && app.sidebarLit == .goal)
        #expect(app.trail.previous == nil)

        app.setGoal(title: "Onsite", list: nil)
        app.go(.home)
        #expect(app.section == .lists && app.path.isEmpty, "a goal with no page has Lists in Home's place")
    }

    @Test("The sidebar's tile opens the Goal page under Lists, and a goal with no list at all asks for one")
    func sidebarTile() {
        let (app, temp) = app()
        _ = temp
        app.setGoal(title: "Onsite", list: nil)
        app.go(.home)
        app.goToGoal()
        #expect(app.listSheet == .setGoal() && app.path.isEmpty, "no page to open: Choose a list")

        app.listSheet = nil
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Onsite", list: goal)
        app.goToGoal()
        #expect(app.section == .lists && app.path == [.list(goal)] && app.sidebarLit == .goal)
        #expect(app.backTitle == "Lists")
    }

    @Test("A page opened from the Goal page names the goal on its Back")
    func backSaysTheGoal() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Amazon onsite", list: goal)
        app.goToGoal()
        app.open(.company("amazon"))
        #expect(app.backTitle == "Amazon onsite")
    }

    @Test("Make this my goal says the old goal's list stays, and it does; the page stays where it is",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func makeGoalFromAList() async throws {
        let (app, temp) = app()
        _ = temp
        try await eventually { app.repo != nil }
        let old = app.createList(named: "Old aim"), next = app.createList(named: "Next aim")
        for id in [old, next] {
            let index = app.progress.myLists.firstIndex { $0.id == id }!
            app.progress.myLists[index].items = [.init(id: "two-sum")]
        }
        let plain = "It takes Home's place in the sidebar and comes first on Lists."
        #expect(app.makeGoalWords(app.list(old)!) == plain)
        app.go(.lists)
        app.open(.list(old))
        let date = Date(timeIntervalSince1970: 1_800_000_000)
        app.makeGoal(app.list(old)!, date: date)
        #expect(app.progress.goal?.list == old && app.progress.goal?.date == date && app.goalName(app.progress.goal!) == "Old aim")
        #expect(app.path == [.list(old)], "it was on screen already")

        app.go(.lists)
        app.open(.list(next))
        #expect(app.makeGoalWords(app.list(next)!) == plain + " Old aim stays in your lists.")
        let lists = app.progress.myLists
        app.makeGoal(app.list(next)!, date: nil)
        #expect(app.progress.goal?.list == next && app.progress.goal?.date == nil)
        #expect(app.progress.myLists == lists, "no list goes or changes")
        #expect(app.path.last == .list(next))
    }

    @Test("Your goal's card changes the date alone")
    func goalDate() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Amazon onsite", list: goal, company: "amazon", family: "swe", band: "mid")
        let before = app.progress.goal!
        let date = Date(timeIntervalSince1970: 1_800_000_000)
        app.setGoalDate(date)
        #expect(app.progress.goal?.date == date)
        app.setGoalDate(nil)
        #expect(app.progress.goal == before, "name, list, company, role and level as they were")
    }

    @Test("Clear goal leaves you where you are, on the goal's list too")
    func clearGoal() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Onsite", list: goal)
        app.goToGoal()
        app.clearGoal()
        #expect(app.progress.goal == nil)
        #expect(app.path == [.list(goal)] && app.sidebarLit != .goal)

        app.setGoal(title: "Onsite", list: goal)
        app.go(.lists)
        app.clearGoal()
        #expect(app.section == .lists && app.path.isEmpty)
    }

    @Test("Deleting your goal's list from its page goes to Home, and Back never finds the page again")
    func deleteFromGoalPage() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Onsite", list: goal)
        app.go(.home)
        app.open(.list(goal))
        app.deleteMyList(goal)
        #expect(app.progress.goal == nil)
        #expect(app.section == .home && app.path.isEmpty)
        while app.canGoBack { app.back(); #expect(app.path.last != .list(goal)) }
        while app.canGoForward { app.forward(); #expect(app.path.last != .list(goal)) }
    }

    @Test("Changing the goal to another list on the Goal page takes its place: Back goes where it went")
    func changeGoalInPlace() {
        let (app, temp) = app()
        _ = temp
        let first = app.createList(named: "First"), second = app.createList(named: "Second")
        app.setGoal(title: "Onsite", list: first)
        app.go(.home)
        app.open(.list(first))
        let depth = app.path.count, back = app.backTitle
        app.setGoal(on: second, title: "Onsite")
        app.showGoalPage(movedFrom: first)
        #expect(app.path.last == .list(second) && app.path.count == depth)
        #expect(app.backTitle == back && app.sidebarLit == .goal)
    }

    @Test("A new list made the goal on the Goal page takes the page's place, as Change goal does")
    func madeGoalInPlace() {
        let (app, temp) = app()
        _ = temp
        let first = app.createList(named: "First")
        app.setGoal(title: "Onsite", list: first)
        app.go(.home)
        app.open(.list(first))
        let depth = app.path.count, back = app.backTitle
        let made = app.createList(named: "Combined")
        app.setGoal(on: made, title: "Onsite")
        app.showMade(list: made, goalWas: first)
        #expect(app.path.last == .list(made) && app.path.count == depth && app.backTitle == back)
        while app.canGoBack { app.back(); #expect(app.path.last != .list(first), "Back never finds a list that stopped being the goal") }

        let plain = app.createList(named: "Plain")
        app.go(.lists)
        app.showMade(list: plain, goalWas: made)
        #expect(app.path == [.list(plain)], "a list that isn't the goal opens on top")
    }

    @Test("Clearing a goal whose list is gone leaves no dead page behind Back, on its page or anywhere else")
    func clearGoneGoal() {
        let (app, temp) = app()
        _ = temp
        app.catalogOpenFinished = true // a list that isn't found is gone, not still opening
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Onsite", list: goal)
        app.go(.home)
        app.open(.list(goal))
        app.progress.myLists.removeAll { $0.id == goal }
        app.clearGoal()
        #expect(app.section == .home && app.path.isEmpty)
        while app.canGoBack { app.back(); #expect(app.path.last != .list(goal)) }

        let second = app.createList(named: "Second")
        app.setGoal(title: "Onsite", list: second)
        app.go(.home)
        app.open(.list(second))
        app.go(.lists)
        app.progress.myLists.removeAll { $0.id == second }
        app.clearGoal()
        #expect(app.section == .lists)
        while app.canGoBack { app.back(); #expect(app.path.last != .list(second)) }
    }

    @Test("The goal's tile asks for a list when the goal has none or its list is gone")
    func tileAsksForAList() {
        let (app, temp) = app()
        _ = temp
        app.catalogOpenFinished = true // a list that isn't found is gone, not still opening
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Onsite", list: goal)
        app.progress.myLists.removeAll { $0.id == goal }
        app.go(.lists)
        app.goToGoal()
        #expect(app.listSheet == .setGoal(list: goal) && app.path.isEmpty, "the tile asks for a list, on the goal")
    }

    @Test("Choosing a list for a goal whose list is gone keeps the goal's name and date, from the banner, the tile and the Goal page")
    func goneListKeepsTheGoal() {
        let (app, temp) = app()
        _ = temp
        app.catalogOpenFinished = true
        let date = Date().addingTimeInterval(12 * 86_400)
        let gone = app.createList(named: "Old list"), next = app.createList(named: "Next list")
        app.setGoal(title: "Amazon onsite", list: gone, date: date)
        app.progress.myLists.removeAll { $0.id == gone }
        app.goToGoal()
        let opened = app.listSheet
        app.listSheet = nil
        app.askForGoalList()
        #expect(app.listSheet == opened && opened == .setGoal(list: gone), "the banner's and the Goal page's Choose a list open the same sheet")
        var draft = GoalDraft(app: app, openedOn: gone)
        #expect(draft.chosen == nil && draft.name == "Amazon onsite" && draft.date == date)
        draft.choose(id: next, listName: "Next list", current: app.progress.goal.map { (goal: $0, name: app.goalName($0)) })
        #expect(draft.chosen == next && draft.name == "Amazon onsite" && draft.date == date, "a list chosen doesn't take the goal's name or date")
        #expect(app.givesGoalItsFirstList(openedOn: gone))
    }

    @Test("Clicking the lit goal tile keeps the Goal page as it is, wherever it was opened from")
    func litTileKeepsThePlace() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim")
        app.setGoal(title: "Onsite", list: goal)
        app.go(.home)
        app.open(.list(goal))
        app.setMemo("kind", "dsa")
        let before = app.place
        #expect(app.sidebarLit == .goal)
        app.goToGoal()
        #expect(app.place == before && app.pageMemo["kind"] == "dsa", "nothing reloads")
        #expect(app.section == .lists && app.backTitle == "Lists", "Back still says where it came from")

        app.go(.lists)
        app.goToGoal()
        let fresh = app.place
        app.goToGoal()
        #expect(app.place == fresh && app.backTitle == "Lists")
    }

    @Test("Setting a goal from elsewhere opens its page, and Make this my goal on a list stays where it is")
    func settingEndsOnTheGoal() {
        let (app, temp) = app()
        _ = temp
        let goal = app.createList(named: "Aim")
        app.go(.home)
        app.setGoal(on: goal, title: "Onsite")
        app.showGoalPage(movedFrom: nil)
        #expect(app.section == .lists && app.path == [.list(goal)], "set on Home, the goal takes Home's place")
        #expect(app.trail.previous == nil, "and Back never finds Home")

        let other = app.createList(named: "Other")
        app.go(.lists)
        app.open(.list(other))
        let path = app.path
        app.setGoal(on: other, title: "Other")
        app.showGoalPage(movedFrom: goal)
        #expect(app.path == path && app.sidebarLit == .goal, "the page on screen becomes the Goal page")
    }
}
