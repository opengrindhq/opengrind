import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession

extension LibraryPlace {
    /// The list a question on this page was opened from, when one was: that list is the one you are working in.
    var listWorkedIn: String? {
        guard let top = path.last, top.isWorkPage else { return nil }
        return path.reversed().lazy.compactMap { route -> String? in
            if case .list(let id) = route { return id }
            return nil
        }.first
    }
}

extension AppModel.Route {
    fileprivate var isWorkPage: Bool {
        switch self {
        case .question, .systemDesignQuestion, .story: true
        case .list, .company, .experience: false
        }
    }
}

/// The goal, what counts as done, and making lists of your own. No sheets here: the screens call these.
extension AppModel {
    // MARK: - What counts as done

    /// One read of History, marks, stories and cards for each state of them, so a long list never scans History per row.
    var workFacts: WorkFacts {
        // Reading these is what makes a page that counts draw again when they change.
        let history = history, marks = progress.marks, cards = rooms?.marks ?? [:], stories = rooms?.questionsWithStory ?? []
        let key = [historyRevision, marksRevision, rooms?.revision ?? 0]
        if let memo = workFactsMemo, memo.key == key { return memo.facts }
        let facts = WorkFacts(
            history: history, marks: marks,
            stories: Dictionary(uniqueKeysWithValues: stories.map { ($0, rooms?.storyDates[$0] ?? .distantPast) }), cards: cards)
        workFactsMemo = (key, facts)
        return facts
    }

    /// Every catalog question's kind, read once per catalog.
    private var workKinds: [String: WorkKind] {
        _ = catalogRevision
        if let memo = workKindsMemo, memo.revision == catalogRevision { return memo.kinds }
        guard let repo else { return [:] }
        let kinds = repo.workKinds()
        workKindsMemo = (catalogRevision, kinds)
        return kinds
    }

    /// The round of `HomeFile` a question belongs to, read once per catalog as `workKinds` is; nil for one the catalog doesn't have.
    func round(of id: String) -> String? {
        _ = catalogRevision
        if let memo = questionRoundsMemo, memo.revision == catalogRevision { return memo.rounds[id] }
        guard let repo else { return nil }
        let rounds = repo.questionRounds()
        questionRoundsMemo = (catalogRevision, rounds)
        return rounds[id]
    }

    /// Every catalog question's difficulty and whether it can be the interview, read once per catalog as `workKinds` is.
    private var questionTraits: [String: CatalogRepository.QuestionTraits] {
        _ = catalogRevision
        if let memo = questionTraitsMemo, memo.revision == catalogRevision { return memo.traits }
        guard let repo else { return [:] }
        let traits = repo.questionTraits()
        questionTraitsMemo = (catalogRevision, traits)
        questionTraitsReads += 1
        return traits
    }

    /// A question's difficulty, for a filter over a whole list; nil for one the catalog doesn't have.
    func rowDifficulty(_ id: String) -> Difficulty? { questionTraits[id]?.difficulty }

    /// Whether a question opens Learn and Interview.
    func opensLessons(_ id: String) -> Bool { questionTraits[id]?.opensLessons ?? false }

    /// Whether a question can be the timed interview.
    func canBeInterview(_ id: String) -> Bool { questionTraits[id]?.canBeInterview ?? false }

    /// A question's kind; nil for one not in the catalog.
    func workKind(_ id: String) -> WorkKind? { workKinds[id] }

    /// The one count of a list: done, total and when last done, as a whole and by kind. Every page that counts reads this.
    func tally(of view: ListView, tier: CatalogLists.Tier? = nil) -> WorkTally {
        let kinds = workKinds
        return WorkTally(
            ids: view.items.lazy.filter { tier == nil || $0.resolvedTier == tier }.map(\.id),
            kind: { id in kinds[id] },
            facts: workFacts)
    }

    // MARK: - The goal

    /// The goal's list, once it has one that still exists.
    var goalList: ListView? { progress.goal?.list.flatMap(list) }

    /// The goal has no list to show. Never while the catalog is still opening: a curated list can't be found until it is.
    var goalNeedsAList: Bool { progress.goal != nil && goalList == nil && !isCatalogOpening }

    /// What the goal is called: its title, else its list's name as the list's page shows it, else its company's, so an old goal saved without
    /// a title still has a name. A title that is only the list's full name is the list's name too.
    func goalName(_ goal: LocalProgress.Goal) -> String {
        let view = goal.list.flatMap(list)
        if !goal.title.isEmpty, goal.title != view?.name, goal.title != goal.list.flatMap({ HomeFile.shared.lists[$0]?.formerly }) { return goal.title }
        if let view { return shortName(of: view) }
        if !goal.title.isEmpty { return goal.title }
        if let company = goal.company { return companyName(company) }
        return "Your goal"
    }

    /// How many questions a list has, once each, among those the catalog has: the one number every "N questions" shows.
    func questionCount(of view: ListView) -> Int { tally(of: view).total }

    /// How far along the goal is; nil with no goal or no list yet.
    var goalTally: WorkTally? { goalList.map { tally(of: $0) } }

    /// The list something works through when it needs one: the goal's, else the last one you worked in, else the first pinned.
    var workingList: ListView? {
        if let goalList { return goalList }
        if let id = progress.lastList, let last = list(id) { return last }
        return progress.pinnedLists.lazy.compactMap { self.list($0) }.first
    }

    /// The pinned lists the sidebar shows as rows: the goal's own list is the goal tile, so it isn't drawn twice.
    var sidebarPinnedLists: [ListView] {
        progress.pinnedLists.filter { $0 != progress.goal?.list }.compactMap(list)
    }

    /// Sets the one goal, replacing any other.
    func setGoal(title: String, list: String?, date: Date? = nil, company: String? = nil, family: String? = nil, band: String? = nil) {
        progress.goal = .init(
            title: title.trimmingCharacters(in: .whitespacesAndNewlines), date: date, company: company, family: family, band: band, list: list)
    }

    /// Makes a list of any kind the goal. A goal that keeps its list keeps its company, role and level, and so does one getting its first list.
    func setGoal(on listID: String, title: String, date: Date? = nil, isFirstList: Bool = false) {
        let plan = Self.planParts(listID)
        let kept = progress.goal?.list == listID || isFirstList ? progress.goal : nil
        setGoal(title: title, list: listID, date: date, company: plan?.company ?? kept?.company, family: plan?.family ?? kept?.family,
                band: plan?.band ?? kept?.band)
    }

    /// Whether the company, role and level on screen are the goal's own, and it still has its list.
    func isGoal(company: String, family: String?, band: String?) -> Bool {
        guard let goal = progress.goal, goalList != nil else { return false }
        return goal.company == company && goal.family == family && goal.band == band
    }

    /// The goal, when it is for this company at any role or level and still has its list.
    func goal(forCompany id: String) -> LocalProgress.Goal? {
        guard let goal = progress.goal, goal.company == id, goalList != nil else { return nil }
        return goal
    }

    /// Whether a list can be offered as the goal: it has questions to work through. The goal's own list stays on offer, emptied or not, so its
    /// name and date can still be changed.
    func canBeGoal(_ view: ListView) -> Bool { progress.goal?.list == view.id || questionCount(of: view) > 0 }

    /// The goal that would go if `listID` became the goal. Nil when nothing is chosen, when there is no goal, and when `listID` is
    /// the goal's own list, which is only an edit.
    func goalReplaced(by listID: String?) -> LocalProgress.Goal? {
        guard let listID, let goal = progress.goal, goal.list != listID else { return nil }
        return goal
    }

    /// Whether the goal sheet, opened on `preselected`, is changing the goal rather than offering another list in its place.
    func isChangingGoal(openedOn preselected: String?) -> Bool {
        guard let goal = progress.goal else { return false }
        return goal.list == preselected
    }

    /// Whether the goal sheet offers Clear goal: whenever it is titled Change goal, from wherever it was opened.
    var goalCanBeCleared: Bool { progress.goal != nil }

    /// Whether the goal sheet is giving a goal without a list a new one (Choose a list), which keeps the goal. The goal may never
    /// have had one, or the catalog may have retired it.
    func givesGoalItsFirstList(openedOn preselected: String?) -> Bool {
        guard let goal = progress.goal, goalList == nil else { return false }
        return preselected == nil || preselected == goal.list
    }

    /// What the goal sheet says before you confirm: nil when the goal stays on its list or there is none to lose. A name that stays
    /// means the goal is moving to another list, not going, so the words say that and what it stops being tied to.
    func goalNote(openedOn preselected: String?, chosen: String?, name: String) -> String? {
        guard !givesGoalItsFirstList(openedOn: preselected), let chosen, let goal = goalReplaced(by: chosen) else { return nil }
        let old = goalName(goal), new = name.trimmingCharacters(in: .whitespacesAndNewlines)
        let listName = list(chosen)?.name ?? new
        guard new == old, old != listName else { return GoalWords.replacing(old, with: new) }
        let lostCompany = goal.company.flatMap { Self.planParts(chosen)?.company == $0 ? nil : companyName($0) }
        return GoalWords.moving(old, to: listName, leaving: lostCompany)
    }

    /// Whether some choice in the goal sheet could bring `goalNote`, so the sheet keeps room for it.
    func goalNoteCanAppear(openedOn preselected: String?) -> Bool {
        progress.goal != nil && !givesGoalItsFirstList(openedOn: preselected)
    }

    /// Clear goal, wherever it is offered, asks first: the goal's name and date can't be got back.
    func askToClearGoal() {
        guard progress.goal != nil, !progressIsReadOnly else { return }
        asksToClearGoal = true
    }

    /// No goal: the list it pointed at is the one you were working in, and its page stays as it is. With its list gone there is nothing to
    /// show there, so it goes to Home.
    /// A list that is gone was only ever shown as the goal's, so once the goal goes no recorded place keeps it: Back would find a dead page.
    func clearGoal() {
        let onGoalPage = goalList == nil && (progress.goal?.list.map { path.last == .list($0) } ?? false)
        let goneList = progress.goal?.list.flatMap { list($0) == nil && !isCatalogOpening ? $0 : nil }
        if let id = progress.goal?.list, list(id) != nil { progress.lastList = id }
        progress.goal = nil
        if onGoalPage { show(.home) }
        if let goneList { forget(.list(goneList)) }
    }

    // MARK: - Pins

    func isPinned(list id: String) -> Bool { progress.pinnedLists.contains(id) }
    /// The pinned companies by name, wherever they are shown: pins are kept without an order, so none is made up that
    /// would change after a restart.
    var pinnedCompaniesByName: [String] {
        progress.pinnedCompanies.sorted { companyName($0).localizedStandardCompare(companyName($1)) == .orderedAscending }
    }

    func isPinned(company id: String) -> Bool { progress.pinnedCompanies.contains(id) }

    // MARK: - Lists of your own

    private func listNames(except id: String?) -> [String] { allLists.filter { $0.id != id }.map(\.name) }

    /// Whether another list already has this name, whatever its case.
    func isListNameTaken(_ name: String, except id: String? = nil) -> Bool {
        listNames(except: id).contains { ListMaking.sameName($0, name) }
    }

    /// Whether a list can be given this name now: something is typed, no other list has it, and lists can be changed.
    func canUseListName(_ name: String, except id: String? = nil) -> Bool {
        let trimmed = name.trimmingCharacters(in: .whitespacesAndNewlines)
        return !trimmed.isEmpty && !isListNameTaken(trimmed, except: id) && !progressIsReadOnly
    }

    /// Whether a company's list can be made with what is in its name field. An empty field takes the suggested name, numbered if it is taken,
    /// so only a name that was typed can clash.
    func canCreateList(named typed: String) -> Bool {
        !isListNameTaken(typed) && !progressIsReadOnly
    }

    /// `wanted`, numbered if another list has it.
    func uniqueListName(_ wanted: String, except id: String? = nil) -> String {
        ListMaking.uniqueName(wanted, among: listNames(except: id))
    }

    func newListID(for name: String) -> String {
        let slug = ProblemLibrary.slug(name)
        let base = slug.isEmpty ? "my-list" : "my-" + slug
        var id = base
        var n = 2
        while progress.myLists.contains(where: { $0.id == id }) { id = "\(base)-\(n)"; n += 1 }
        return id
    }

    /// The tracks a list can be made from, each with its question count.
    var listSourceTracks: [CatalogRepository.Track] { repo?.tracks().filter { $0.count > 0 } ?? [] }

    /// A source as it stands now, in the order its page shows it.
    func listSource(_ source: ListSource) -> ListMaking.Source? {
        switch source {
        case .track(let id):
            return repo?.trackSource(id)
        case .list(let id):
            guard let view = list(id) else { return nil }
            return ListMaking.Source(name: view.name, placed: placements(in: view).map { ($0.item, $0.groups) })
        }
    }

    /// Reads every question's category once and answers by name, as Explore shows it. One lookup for one action, never one per row.
    func questionCategoryName() -> (String) -> String? {
        let names = Dictionary((repo?.categories() ?? []).map { ($0.id, $0.name) }, uniquingKeysWith: { first, _ in first })
        let categories = repo?.questionCategories() ?? [:]
        return { id in categories[id].flatMap { names[$0] } }
    }

    /// A list of any kind as a new list of yours, with its sections. The id of the copy, or nil if the list couldn't be read.
    @discardableResult
    func duplicateList(_ id: String, named name: String) -> String? {
        guard let source = listSource(.list(id)) else { return nil }
        return makeList(named: uniqueListName(name), from: [source])
    }

    /// One new list of yours from several sources. A question in two of them is in it once.
    @discardableResult
    func combineLists(_ picks: [ListSource], named name: String) -> String? {
        guard !name.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty else { return nil }
        let sources = picks.compactMap(listSource)
        guard !sources.isEmpty else { return nil }
        return makeList(named: uniqueListName(name), from: sources, categoryOf: questionCategoryName())
    }

    /// The same, and the goal too when that was asked and the new list has questions to work through.
    @discardableResult
    func combineLists(_ picks: [ListSource], named name: String, makeGoal: Bool, date: Date?) -> String? {
        guard let id = combineLists(picks, named: name) else { return nil }
        if makeGoal, let view = list(id), canBeGoal(view) { setGoal(on: id, title: view.name, date: date) }
        return id
    }

    /// Where making a list ends up: on its page, which is the Goal page when the list became the goal. `goalWas` is the goal's list before
    /// it was made: a goal moved off the page on screen takes that page's place, as Set a goal's does.
    func showMade(list id: String, goalWas old: String?) {
        if progress.goal?.list == id { showGoalPage(movedFrom: old) } else { open(.list(id)) }
    }

    /// How many questions these picks make together, how many are repeats that appear once, and what combining them does to their sections.
    /// `addingTo` is the list of yours they would go into.
    func combineTally(_ picks: [ListSource], addingTo id: String? = nil) -> (questions: Int, repeats: Int, note: String?) {
        let sources = picks.compactMap(listSource)
        let target = id.flatMap { id in progress.myLists.first { $0.id == id } }
        let tally = ListMaking.tally(sources, addingTo: target)
        return (tally.questions, tally.repeats, ListMaking.combineNote(sources, to: target, categoryOf: sources.isEmpty ? nil : questionCategoryName()))
    }

    private func makeList(named name: String, from sources: [ListMaking.Source], categoryOf: ((String) -> String?)? = nil) -> String {
        let id = newListID(for: name)
        progress.myLists.append(ListMaking.adding(sources, to: .init(id: id, name: name, kind: .mine, description: ""), categoryOf: categoryOf))
        return id
    }

    // MARK: - A company's questions as a list

    /// What "Create a list" and "Make this my goal" on a company's page start from. Nil with no catalog.
    func companyListDraft(company id: String, family: String?, band: String?, makeGoal: Bool = false) -> CompanyListDraft? {
        guard let repo else { return nil }
        let sections = WorkKind.sections(of: repo.categories(), counts: repo.companyQuestionCounts(company: id, family: family, band: band))
        let ladder = repo.ladder(company: id).first { $0.family.id == family }
        let level = ladder.map { entry in entry.rungs.first { $0.band == band }?.label ?? entry.family.name } ?? ""
        let atLevel = sections.first?.categories.first.map { repo.companyQuestions(company: id, category: $0, family: family, band: band, limit: 1).atLevel } ?? false
        return CompanyListDraft(company: id, companyName: companyName(id), family: family, band: band, level: level, atLevel: atLevel,
                                sections: sections, makeGoal: makeGoal)
    }

    /// The list a company's page makes: its questions as they stand now, a section for each kind of work, in one change to your lists.
    /// With `makeGoal` it is also the goal, which remembers the company, role and level it came from.
    @discardableResult
    func createList(from draft: CompanyListDraft, named typed: String, makeGoal: Bool, date: Date?) -> String {
        let sections = draft.sections.map { section in
            (name: section.name, questions: section.categories.flatMap { category in
                repo?.companyQuestions(company: draft.company, category: category, family: draft.family, band: draft.band, limit: nil).rows.map(\.id) ?? []
            })
        }
        let name = draft.name(typed: typed)
        let id = createList(named: name, sections: sections)
        if makeGoal {
            setGoal(title: list(id)?.name ?? name, list: id, date: date, company: draft.company, family: draft.family, band: draft.band)
        }
        return id
    }

    /// Copies more sources into a list of yours, on the same rules. False when it isn't yours.
    @discardableResult
    func addLists(_ picks: [ListSource], to id: String) -> Bool {
        guard let index = progress.myLists.firstIndex(where: { $0.id == id }) else { return false }
        progress.myLists[index] = ListMaking.adding(picks.compactMap(listSource), to: progress.myLists[index], categoryOf: questionCategoryName())
        return true
    }
}
