import Foundation
import OpenGrindCore
import OpenGrindSession

/// Moving through the library. The sidebar starts a new trail when it changes
/// section or opens something pinned there; every other move (a link, a card, a row, a pushed
/// page, a search result) records where the person was in `trail`, so Back returns exactly
/// there, with the tab or level that page had, and the back button names it.
extension AppModel {
    /// What fills the window: the library, or something that covers it like a call would.
    enum WindowScreen {
        case recovery, importing, requiredUpdate, firstLaunch, library
        case interview(InterviewModel)
        case practice(PracticeModel)
        case systemDesign(SystemDesignPractice)

        /// The window changes over at once when this does.
        var key: String {
            switch self {
            case .recovery: "recovery"
            case .importing: "importing"
            case .requiredUpdate: "required-update"
            case .firstLaunch: "first-launch"
            case .library: "library"
            case .interview: "interview"
            case .practice: "practice"
            case .systemDesign: "system-design"
            }
        }
    }

    /// The one row the sidebar lights: what's pinned there when that is the page on screen, else the section.
    enum SidebarLit: Equatable {
        case section(Section), goal, list(String), company(String)
    }

    var sidebarLit: SidebarLit {
        switch path.last {
        case .list(let id)? where showsGoalPage(forList: id): .goal
        case .list(let id)? where sidebarPinnedLists.contains { $0.id == id }: .list(id)
        case .company(let id)? where progress.pinnedCompanies.contains(id): .company(id)
        default: .section(section)
        }
    }

    var windowScreen: WindowScreen {
        if isRecovery { return .recovery }
        if isImportingProgress { return .importing }
        if showsRequiredUpdate { return .requiredUpdate }
        if isOnboardingPresented { return .firstLaunch }
        if let interview { return .interview(interview) }
        if let practice { return .practice(practice) }
        if let systemDesignPractice { return .systemDesign(systemDesignPractice) }
        return .library
    }

    // MARK: - Where the library is

    /// The place on screen, with what its page has chosen so far.
    var place: LibraryPlace {
        LibraryPlace(section: section, path: path, reports: historyPath, settingsPane: settingsPane, memo: pageMemo,
                     explore: section == .explore ? exploreModel?.choices : exploreAsLeft)
    }

    var canGoBack: Bool { trail.previous != nil || !path.isEmpty || (section == .history && !historyPath.isEmpty) }
    var canGoForward: Bool { trail.next != nil }
    /// On a section's first page reached from another page. A page on top has a Back row of its own, and so has a report. A move that
    /// keeps this page on screen (a card opened into Explore's list from search, another Settings pane) changes what is on it, not the
    /// page, so it adds no row: the row comes with the page and never pushes it down in place. Back still takes that step.
    var showsFirstPageBack: Bool {
        path.isEmpty && (section != .history || historyPath.isEmpty) && trail.back.contains { !$0.isSameFirstPage(as: place) }
    }

    /// A room or a System Design board covers the library, or the start sheet is connecting: Back and Forward wait.
    var isNavigationHeld: Bool { !canStartSomethingNew || setup?.isBusy == true }

    /// The name of the place Back goes to, for the back button.
    var backTitle: String {
        if let previous = trail.previous { return title(of: previous) }
        var under = place
        if !under.path.isEmpty { under.path.removeLast() } else { under.reports.removeAll() }
        return title(of: under)
    }

    var forwardTitle: String? { trail.next.map(title(of:)) }

    /// What a place is called: its page on top, the report open in History, or the section.
    func title(of place: LibraryPlace) -> String {
        if let route = place.path.last { return title(of: route, under: place.path.dropLast().last) }
        if place.section == .history, let id = place.reports.last {
            if let page = HistoryPage(token: id) { return page.title }
            // A Learn session's write-up is a summary and a practice's an attempt, as History's own buttons call them.
            return history.first { $0.id == id }.map { "\($0.problem.title) \($0.isPractice ? "attempt" : $0.isLearn ? "summary" : "report")" } ?? "Report"
        }
        // Already in Settings, "Settings" names nothing: say the pane.
        if place.section == .settings, section == .settings, let pane = place.settingsPane { return pane.title }
        // On Explore's first page, Back to another of its lists would read "Explore" while Explore is on screen: say the list.
        if place.section == .explore, section == .explore, path.isEmpty, let choices = place.explore { return exploreListTitle(choices) }
        return place.section.title
    }

    /// What one of Explore's lists is called on its Back: the search typed, else the subject or category it showed.
    func exploreListTitle(_ choices: ExploreChoices) -> String {
        let search = choices.search.trimmingCharacters(in: .whitespaces)
        if !search.isEmpty { return "“\(search)”" }
        if let explore = exploreModel {
            if choices.track == ExploreModel.reviewTrack { return "Review" }
            if choices.category == explore.category, let track = explore.tracks.first(where: { $0.id == choices.track }) { return track.name }
            if let category = explore.categories.first(where: { $0.id == choices.category }) { return category.name }
        }
        return Section.explore.title
    }

    private func title(of route: Route, under: Route?) -> String {
        switch route {
        case .question(let id): return entry(id)?.title ?? "Question"
        case .list(let id):
            if let goal = progress.goal, goal.list == id { return goalName(goal) }
            return list(id).map(shortName(of:)) ?? "List"
        case .company(let id): return companyName(id)
        case .experience(let id): return experience(id).map { "\(companyName($0.company)) interview" } ?? "Interview post"
        case .systemDesignQuestion(let id): return systemDesign.listing(id)?.title ?? "Question"
        case .story(let id): return entry(id)?.title ?? "Question"
        }
    }

    // MARK: - Moves

    /// The sidebar. Another section is a fresh start: its first page, and a new trail. The section on screen goes back to its
    /// first page like any other move, so Back still returns to the page you just left.
    func go(_ section: Section) {
        let there = withoutHome(LibraryPlace(section: section, settingsPane: settingsPane))
        if there.section == self.section {
            navigate(to: there)
        } else {
            trail.clear()
            arrive(at: there)
        }
    }

    /// A row of the sidebar that opens something pinned there. It starts a new trail, as the sidebar's other rows do, whose one step is
    /// the section the page lives in: Back says that section, wherever you clicked it from, and Forward undoes the Back. The row is lit
    /// whenever its page is on screen, in whatever section, and clicking a lit row keeps the page, its choices and its trail as they are.
    func goPinned(_ route: Route, in section: Section) {
        let route = answeredPage(route)
        guard path.last != route else { return }
        let there = LibraryPlace(section: section, path: [route])
        trail.clear()
        trail.move(from: LibraryPlace(section: section), to: there)
        arrive(at: there)
    }

    /// Home is for someone with no goal yet. With one, the goal's tile takes Home's place at the top of the sidebar and the Goal page is where
    /// the app starts.
    var showsHome: Bool { progress.goal == nil }

    /// The sidebar's place rows: Home only while there is no goal.
    var sidebarSections: [Section] { showsHome ? Section.navigation : Section.navigation.filter { $0 != .home } }

    /// Where a place on Home goes while there is a goal: Home's first page is the Goal page, or Lists for a goal that has no page, and a page
    /// pushed on Home moves to the section it belongs to. Any other place is itself.
    func withoutHome(_ place: LibraryPlace) -> LibraryPlace {
        guard place.section == .home, !showsHome else { return place }
        if let first = place.path.first {
            var moved = place
            moved.section = first.home
            return moved
        }
        if let id = progress.goal?.list, !goalNeedsAList { return LibraryPlace(section: .lists, path: [.list(id)]) }
        return LibraryPlace(section: .lists)
    }

    /// After a goal appears, however it came (set here, at launch, from another Mac): nothing on screen or on the trail is Home any more.
    /// Back from where Home was finds the Goal page in its place.
    func settleHome() {
        guard !showsHome else { return }
        let here = withoutHome(place)
        trail.rewrite(current: here) { $0 = withoutHome($0) }
        if section == .home { arrive(at: here) }
    }

    /// Whether a list's route draws the Goal page: whenever the list is the goal's, even once the list itself is gone.
    func showsGoalPage(forList id: String) -> Bool { progress.goal?.list == id }

    /// The sidebar's goal tile: the Goal page, a fresh trail as the sidebar's rows start. A goal with no list, or whose list is gone, asks for one,
    /// as Home's banner does: its page would only ask the same.
    func goToGoal() {
        guard progress.goal != nil else { return }
        if let id = progress.goal?.list, !goalNeedsAList { goPinned(.list(id), in: .lists) } else { askForGoalList() }
    }

    /// The goal sheet for a goal with no list, or whose list is gone. It opens on the goal, so its name and date are kept when a list is chosen.
    func askForGoalList() {
        listSheet = .setGoal(list: progress.goal?.list)
    }

    /// After a goal is set: its page. A goal moved off the list on screen takes that page's place, so Back still goes where it went and never
    /// back to a list that has stopped being the goal. A goal with no list has no page.
    func showGoalPage(movedFrom old: String?) {
        guard let id = progress.goal?.list else { return }
        if let old, old != id, path.last == .list(old) {
            var there = place
            there.path[there.path.count - 1] = .list(id)
            there.memo = [:]
            arrive(at: there)
        } else if path.last != .list(id) {
            open(.list(id))
        }
        settleHome()
    }

    /// A link to a section's first page (Share your interview, Open the feed, a category on
    /// Home), recording where the person was.
    func show(_ section: Section) {
        navigate(to: LibraryPlace(section: section, settingsPane: settingsPane))
    }

    /// A page on top of the one on screen. In Settings, History and Share, which hold no pages
    /// of their own, the page opens in the section it belongs to. A question asked for as a
    /// question opens on its category's own page.
    func open(_ route: Route) {
        if case .question(let id) = route, isCard(id) { return openCardInExplore(id) }
        let route = answeredPage(route)
        guard path.last != route else { return }
        if [.settings, .history, .share].contains(section) {
            navigate(to: LibraryPlace(section: route.home, path: [route]))
        } else {
            var there = LibraryPlace(section: section, path: path)
            there.path.append(route)
            navigate(to: there)
        }
    }

    /// A page opened on its own in another section: a company from Home, a search result.
    func open(_ route: Route, in section: Section) {
        if case .question(let id) = route, isCard(id) { return openCardInExplore(id) }
        navigate(to: LibraryPlace(section: section, path: [answeredPage(route)]))
    }

    /// A company's page at a tab, role and level, whatever it was last left on. A place's memo belongs to the place, so the new
    /// place's is written once it is on screen. `section` is for a page opened on its own in another section.
    func openCompany(_ id: String, tab: CompanyScreen.Tab = .expect, family: String? = nil, band: String? = nil, in section: Section? = nil) {
        let isShowing = path.last == .company(id)
        if let section { open(.company(id), in: section) } else { open(.company(id)) }
        setMemo("tab", tab.rawValue)
        setMemo("family", family)
        setMemo("band", band)
        setMemo("kind", nil)
        if isShowing { companyLandings += 1 }
    }

    // MARK: - Questions

    /// The one way to open a question, wherever it is listed: it lands on its category's own page (`pageRoute`), and a card, which
    /// has none, in Explore's panel. `deck` is what the page then steps through: a round's questions, with `deckTitle` naming the
    /// round. A card can't be stepped to from a page, so it isn't in one. With `showsBar` false the page itself looks as usual, and
    /// only a finished practice steps on through the deck. `places` are the numbers a list with no sections shows on its rows.
    func openQuestion(_ id: String, deck: [String] = [], deckTitle: String? = nil, showsBar: Bool = true, places: [String: Int] = [:]) {
        guard let route = pageRoute(forQuestion: id) else { return openCardInExplore(id) }
        open(route)
        if deck.contains(id), path.last == route {
            setMemo(QuestionDeck.memoKey, keepDeck(QuestionDeck(deck.filter { !isCard($0) }, current: id, title: deckTitle, showsBar: showsBar, places: places)))
        }
    }

    /// A question opened from a list's row. A goal's list has no order, so nothing steps on from it.
    func openQuestion(_ id: String, fromList listID: String) {
        guard progress.goal?.list != listID, let view = list(listID) else { return openQuestion(id) }
        openQuestion(id, deck: deckIDs(of: view), deckTitle: shortName(of: view), showsBar: false)
    }

    /// A list's questions in the order its page shows them: those outside any section, then section by section.
    func deckIDs(of view: ListView) -> [String] {
        var sections: [[String]] = []
        var inSection: [[String]: [String]] = [:]
        for placement in placements(in: view) {
            if inSection[placement.groups] == nil { sections.append(placement.groups) }
            inSection[placement.groups, default: []].append(placement.item.id)
        }
        return sections.sorted { $0.isEmpty && !$1.isEmpty }.flatMap { inSection[$0] ?? [] }
    }

    /// The page a question is answered on: a story's, a System Design question's, or a question's. Nil for a card, which has no
    /// page and opens in a panel. The catalog decides, so every list that shows a question agrees.
    func pageRoute(forQuestion id: String) -> Route? {
        switch entry(id)?.domain {
        case "behavioural": .story(id)
        case "fundamentals": nil
        case "system-design": .systemDesignQuestion(id)
        // A converted Build question is a question you solve: its page offers the formats.
        case "build": .question(id)
        default: .question(id)
        }
    }

    /// A question page asked for by id: its category's own page.
    private func answeredPage(_ route: Route) -> Route {
        guard case .question(let id) = route else { return route }
        return pageRoute(forQuestion: id) ?? route
    }

    /// The questions the page on screen steps through; the question alone when none was given or
    /// its list is gone.
    func deck(for id: String) -> QuestionDeck { deck(id, token: memo(QuestionDeck.memoKey)) }

    func deck(_ id: String, token: String?) -> QuestionDeck {
        guard let kept = decks.first(where: { $0.token == token })?.deck else { return QuestionDeck([], current: id) }
        return QuestionDeck(kept.ids, current: id, title: kept.title, showsBar: kept.showsBar, places: kept.places, placeCount: kept.placeCount)
    }

    /// Previous and Next: the question on top changes in place, so Back still returns to where
    /// the deck was opened. The new question starts on its first tab, solutions hidden.
    func stepDeck(to id: String) {
        guard let route = pageRoute(forQuestion: id), let top = path.last, top.isAnsweredPage, top != route else { return }
        var there = place
        there.path[there.path.count - 1] = route
        there.memo = there.memo.filter { $0.key == QuestionDeck.memoKey }
        arrive(at: there)
    }

    // MARK: - A question picked at random

    /// Home's Random question: any of the round's you haven't done. Its page offers another beside Back.
    func openRandomQuestion(of round: HomeFile.Round) {
        guard let id = randomQuestion(of: round) else { return }
        openQuestion(id)
        // A card opens in Explore's panel, which has no row for another.
        if path.last?.answeredQuestion == id { setMemo(Self.randomMemoKey, round.id) }
    }

    static let randomMemoKey = "random"

    /// The round the question on screen was picked from at random; nil for one opened any other way.
    var randomRound: HomeFile.Round? { path.last?.isAnsweredPage == true ? memo(Self.randomMemoKey).flatMap(HomeFile.shared.round) : nil }

    /// Another random question: it takes this one's place, so Back still goes to the tab the first was picked on.
    func openAnotherRandomQuestion() {
        guard let round = randomRound, let id = randomQuestion(of: round), let route = pageRoute(forQuestion: id), route != path.last else { return }
        var there = place
        there.path[there.path.count - 1] = route
        there.memo = [Self.randomMemoKey: round.id]
        arrive(at: there)
    }

    private func randomQuestion(of round: HomeFile.Round) -> String? {
        guard let repo else { return nil }
        return HomeFile.random(from: repo.randomPool(of: round), done: isDone, current: path.last?.answeredQuestion)
    }

    /// Everything of a round, in Explore: Home's See all and its last line.
    func explore(_ round: HomeFile.Round) {
        exploreScreenModel().show(round: round)
        show(.explore)
    }

    // MARK: - Decks

    /// Keeps a deck and returns its token. The last few dozen are kept: enough for every page on
    /// the trail; an older one shows its question alone.
    func keepDeck(_ deck: QuestionDeck) -> String {
        if let same = decks.first(where: { $0.deck == deck }) { return same.token }
        let token = String((decks.last.flatMap { Int($0.token) } ?? 0) + 1)
        decks.append((token, deck))
        if decks.count > 32 { decks.removeFirst(decks.count - 32) }
        return token
    }

    /// What a page on top of a question keeps of it: the deck, so a setup, a room and its report
    /// come back to the question with Previous and Next still there.
    var deckMemo: [String: String] { pageMemo.filter { $0.key == QuestionDeck.memoKey } }

    /// A report in History, from History's list, a question's attempts or a finished session.
    func openReport(_ sessionID: String) {
        // A practice kept unfinished has no attempt page yet: it opens as its room, where it was left.
        if let entry = history.first(where: { $0.id == sessionID }), entry.kept != nil { return resumeCodebase(entry: entry) }
        var reports = section == .history ? historyPath : []
        if reports.last != sessionID { reports.append(sessionID) }
        navigate(to: LibraryPlace(section: .history, reports: reports))
    }

    /// A History page that isn't one session's (Your progress, an online assessment's), on top of where History stands.
    func openHistoryPage(_ page: HistoryPage) {
        var reports = section == .history ? historyPath : []
        if reports.last != page.token { reports.append(page.token) }
        navigate(to: LibraryPlace(section: .history, reports: reports))
    }

    /// A Settings pane from elsewhere (the setup's "Open Settings").
    func showSettings(_ pane: SettingsPane) {
        navigate(to: LibraryPlace(section: .settings, settingsPane: pane))
    }

    /// Back (⌘[): to the place recorded last, or, with no trail (a tour that set the path),
    /// to the page under the one on screen.
    func back() {
        let here = place
        if let target = trail.stepBack(from: here) {
            arrive(at: target)
            settleTrail()
        } else if !path.isEmpty {
            var under = here
            under.path.removeLast()
            under.memo = [:]
            arrive(at: under)
        } else if section == .history, !historyPath.isEmpty {
            historyPath.removeLast()
        }
    }

    /// Forward (⌘]): undoes a Back.
    func forward() {
        guard let target = trail.stepForward(from: place) else { return }
        arrive(at: target)
        settleTrail()
    }

    /// A place can arrive as less than it was; then a step either way could land on the page now on screen, and is dropped.
    func settleTrail() {
        trail.rewrite(current: place) { _ in }
    }

    /// Records where the person is and goes to `there` with nothing chosen on it yet (or what
    /// `there` carries). `here` is for a move that has already changed what `place` would say.
    func navigate(to there: LibraryPlace, from here: LibraryPlace? = nil) {
        let there = withoutHome(there)
        var here = here ?? place
        guard !here.isSame(as: there) else { return }
        // A link that opens the app with a goal set comes before Home has given way to the goal's page: Back goes there, and says so.
        let left = withoutHome(here)
        if !left.isSame(as: there) { here = left }
        // A move of the person's own: a room started from now on was started from where they are.
        roomStartedFrom = nil
        trail.move(from: here, to: there)
        arrive(at: there)
    }

    // MARK: - Arriving

    /// Puts a place on screen. The section first: changing it clears the path.
    private func arrive(at there: LibraryPlace) {
        let there = withoutHome(there)
        // The start sheet is for the page under it: any move away gives it up, so its room can't open over the page you chose.
        if setup != nil { replaceSetup(with: nil) }
        searchBox = nil
        // A link's note is about the page it opened; a link that opens another sets its own after this.
        linkNote = nil
        section = there.section
        path = there.path
        noteRecentPlace(there.top)
        // ⌘F's request is for Explore's list; any other page drops it.
        if there.section != .explore || !there.path.isEmpty { searchFocusPending = false }
        if there.section == .history { historyPath = there.reports }
        if let pane = there.settingsPane { settingsPane = pane }
        pageMemo = there.memo
        if there.section == .companies, there.path.isEmpty { companiesArrivals += 1 }
        exploreAsLeft = there.section == .explore ? nil : there.explore
        // After the memo: putting the list back settles the card this place has open.
        if let saved = there.explore { exploreModel?.restore(saved) }
        // With a goal the goal's list is the one worked in, and clearing the goal keeps it (`clearGoal`): nothing to save here.
        if progress.goal == nil, let worked = there.listWorkedIn, progress.lastList != worked { progress.lastList = worked }
        // The question on top is read now, so its start sheet's Start doesn't wait for it.
        if case .question(let question)? = there.top {
            Task { try? await ensureQuestion(question) }
        }
        // A voice session started from this page finds the speech models loaded, as a start sheet would.
        switch there.top {
        case .question?, .systemDesignQuestion?:
            preloadSpeech(kind: settings.interview.kind, mode: settings.interview.mode.offeredOrNearest, voice: settings.voice)
        default:
            break
        }
    }

    // MARK: - What a page keeps

    /// A choice the page on screen made (its tab, its level), kept with its place so Back and
    /// Forward find it as it was.
    func memo(_ key: String) -> String? { pageMemo[key] }

    func setMemo(_ key: String, _ value: String?) { pageMemo[key] = value }

    /// A choice on Companies, the way its controls make it: straight into the memo, which `companiesChoices` and the page follow.
    func chooseCompanies(_ change: (inout CompanyBrowse.Choices) -> Void) {
        var choices = companiesChoices
        change(&choices)
        var memo = pageMemo
        for (key, value) in choices.memo { memo[key] = value }
        pageMemo = memo
    }

    // MARK: - Pages that went away

    /// A list or post that was deleted: no recorded place shows it any more.
    func forget(_ route: Route) {
        trail.remove(route, current: place)
    }

    /// A report that was deleted.
    func forgetReport(_ id: String) {
        trail.removeReport(id, current: place)
    }
}

extension AppModel.Route {
    /// A page a question is answered on: what a deck steps between.
    var isAnsweredPage: Bool {
        switch self {
        case .question, .systemDesignQuestion, .story: true
        default: false
        }
    }

    /// The question an answered page is for.
    var answeredQuestion: String? {
        switch self {
        case .question(let id), .systemDesignQuestion(let id), .story(let id): id
        default: nil
        }
    }

    /// The section a page belongs to when it opens from one that holds no pages.
    var home: AppModel.Section {
        switch self {
        case .question, .systemDesignQuestion, .story: .explore
        case .list: .lists
        case .company: .companies
        case .experience: .feed
        }
    }
}
