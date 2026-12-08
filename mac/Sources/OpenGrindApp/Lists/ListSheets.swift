import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// The sheets of the list and goal flows: make a list, name one, add more lists to one of yours, and set the goal.
/// `AppModel.listSheet` opens one from any page.
enum ListSheet: Identifiable, Hashable {
    /// The New list sheet: lists to bring in, or none for an empty one. `makeGoal` starts with "Make this my goal" ticked, `with` with one list picked.
    case combine(makeGoal: Bool = false, with: String? = nil)
    /// A new list with one question in it: only its name is asked.
    case newList(adding: String)
    /// A copy of one list: only its name is asked.
    case duplicate(String)
    /// A new name for a list of yours.
    case rename(String)
    /// More lists copied into a list of yours.
    case addTo(String)
    /// The goal; `list` is the list to start with chosen, and `search` what the search box starts with.
    case setGoal(list: String? = nil, search: String = "")
    /// A company's questions at a role and level, as a list of yours and perhaps the goal.
    case company(CompanyListDraft)

    var id: String {
        switch self {
        case .combine: "combine"
        case .newList(let question): "new-" + question
        case .duplicate(let id): "duplicate-" + id
        case .rename(let id): "rename-" + id
        case .addTo(let id): "add-" + id
        case .setGoal: "goal"
        case .company: "company"
        }
    }
}

/// Holds whichever sheet is open, so "Combine several lists…" inside Set a goal turns the sheet into the combining one in place.
struct ListSheetHost: View {
    @Bindable var app: AppModel
    @State private var page: ListSheet

    init(app: AppModel, start: ListSheet) {
        self.app = app
        _page = State(initialValue: start)
    }

    var body: some View {
        switch page {
        case .setGoal(let list, let search):
            SetGoalSheet(app: app, preselected: list, search: search) { page = .combine(makeGoal: true) }
        case .combine(let makeGoal, let with):
            CombineListsSheet(app: app, mode: .combine, makeGoal: makeGoal, start: with)
        case .newList(let question):
            ListNameSheet(app: app, purpose: .newList(adding: question))
        case .duplicate(let id):
            ListNameSheet(app: app, purpose: .duplicate(id))
        case .rename(let id):
            ListNameSheet(app: app, purpose: .rename(id))
        case .addTo(let id):
            CombineListsSheet(app: app, mode: .addTo(id))
        case .company(let draft):
            CompanyListSheet(app: app, draft: draft)
        }
    }
}

// MARK: - New list

/// The name New list is filling in. It follows the picks until the person types their own. A value, so that is tested without a window.
struct ListNameDraft: Equatable {
    var name = ""
    /// The name last suggested. A name that still reads this is not the person's own.
    private var autoName = ""
    private var nameIsOwn = false

    mutating func nameChanged() { nameIsOwn = !name.isEmpty && name != autoName }

    mutating func suggest(_ text: String) {
        autoName = text
        if !nameIsOwn { name = text }
    }
}

/// One way to make a list: browse every list by category, pick any number or none, name it. It is also how more lists are added to one of yours (no name).
struct CombineListsSheet: View {
    enum Mode: Hashable {
        case combine
        case addTo(String)
    }

    @Bindable var app: AppModel
    let mode: Mode
    @State private var query = ""
    @State private var picks: [Pick] = []
    @State private var draft = ListNameDraft()
    @State private var makeGoal: Bool
    @State private var date: Date?
    /// Everything on offer, worked out when the sheet opens and when the catalog changes: typing only narrows it.
    @State private var available: [ListPickGroup] = []
    /// A row was picked since the last thing typed, so Return is the main button again.
    @State private var rowPicked = false
    /// What the picks come to, worked out when they change, not on every redraw.
    @State private var tally: (questions: Int, repeats: Int, note: String?) = (0, 0, nil)
    @FocusState private var searchHasFocus: Bool

    /// A list that is part of the new list, as it is shown.
    struct Pick: Identifiable, Hashable {
        var source: ListSource
        var name: String
        var count: Int
        var id: ListSource { source }
    }

    init(app: AppModel, mode: Mode, makeGoal: Bool = false, start: String? = nil) {
        self.app = app
        self.mode = mode
        _makeGoal = State(initialValue: makeGoal)
        if let start, let view = app.list(start) {
            _picks = State(initialValue: [Pick(source: .list(start), name: app.shortName(of: view), count: app.questionCount(of: view))])
        }
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(isAdding ? "Add more lists" : "New list").font(.ui(18, .bold)).tracking(-0.3).foregroundStyle(Palette.label)
            Text(subtitle).font(.ui(13)).foregroundStyle(Palette.label2).padding(.top, 3)

            HStack(alignment: .top, spacing: 14) {
                VStack(spacing: 8) {
                    SheetSearch(prompt: "Find a list", query: $query, hasFocus: $searchHasFocus)
                    browser
                }
                .frame(maxWidth: .infinity)
                pickedColumn.frame(width: 272)
            }
            .frame(height: SheetSearch.height + 8 + SheetLine.listHeight)
            .padding(.top, 14)

            if !isAdding {
                HStack {
                    SectionLabel("Name")
                    Spacer(minLength: 8)
                    Text(ListNameWords.note(isTaken: nameIsTaken)).font(.ui(12)).foregroundStyle(Palette.label2)
                }
                .padding(.top, 16).padding(.bottom, 6)
                PromptedField("Name your list", text: $draft.name, prompt: "Name your list")
                    .accessibilityLabel("Name")
                    .onChange(of: draft.name) { draft.nameChanged() }
                MakeGoalRow(isOn: Binding(get: { becomesGoal }, set: { makeGoal = $0 }), date: $date)
                    .disabled(tally.questions == 0)
                    .opacity(tally.questions == 0 ? 0.5 : 1)
                    .padding(.top, 14)
            }
            footer.padding(.top, 18)
        }
        .padding(.top, 22).padding(.horizontal, 24).padding(.bottom, 20)
        .frame(width: 720)
        .background(Palette.raised)
        .onAppear { searchHasFocus = true }
        .task { await loadChoices() }
        // Opened while the catalog was still opening, or as an update lands: the lists it offers come with it.
        .onChange(of: app.catalogRevision) { readChoices() }
        .onChange(of: picks) { updateTally() }
        .onChange(of: query) { rowPicked = false }
    }

    /// Reading every list is the slow part of this sheet, so the sheet comes up first and its rows follow a frame later.
    private func loadChoices() async {
        try? await Task.sleep(for: .milliseconds(16))
        guard !Task.isCancelled else { return }
        readChoices()
    }

    private func readChoices() {
        available = app.listPickGroups(excluding: addTarget)
        updateTally()
    }

    private func updateTally() {
        tally = app.combineTally(picks.map(\.source), addingTo: addTarget)
        if !isAdding { draft.suggest(app.uniqueListName(ListMaking.suggestedName(for: picks.map(\.name)))) }
    }

    private var isAdding: Bool { if case .addTo = mode { true } else { false } }
    private var addTarget: String? { if case .addTo(let id) = mode { id } else { nil } }

    private var subtitle: String {
        switch mode {
        case .combine: "Pick lists to bring in, or create it empty and add questions later."
        case .addTo(let id):
            Self.addSubtitle(into: app.list(id)?.name ?? "your list", hasQuestions: app.list(id).map { app.questionCount(of: $0) > 0 } ?? false)
        }
    }

    static func addSubtitle(into name: String, hasQuestions: Bool) -> String {
        "Questions from these are copied into \(name)." + (hasQuestions ? " Ones already there stay as they are." : "")
    }

    // MARK: Browsing

    private var browser: some View {
        let shown = ListsGallery.filtered(available, query: query)
        let taken = Set(picks.map(\.source))
        return SheetLines {
            LazyVStack(alignment: .leading, spacing: 0) {
                ForEach(shown) { group in
                    SheetHeading(title: group.title, highlight: query)
                    ForEach(group.rows) { row in
                        SheetRow(title: row.shownName, count: row.count, selected: taken.contains(row.source), highlight: query) { toggle(row) }
                    }
                }
                // An open catalog with nothing yet is the frame before the rows arrive.
                if shown.isEmpty && (!available.isEmpty || app.repo == nil) {
                    SheetNoRows(waiting: available.isEmpty, query: query)
                }
            }
        }
        .frame(maxWidth: .infinity)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    /// A row picks and unpicks, and what was typed stays, so several can be picked from one search.
    private func toggle(_ row: ListPickRow) {
        rowPicked = true
        if picks.contains(where: { $0.source == row.source }) {
            picks.removeAll { $0.source == row.source }
        } else {
            picks.append(Pick(source: row.source, name: row.shownName, count: row.count))
        }
    }

    // MARK: Picked

    private var pickedColumn: some View {
        VStack(alignment: .leading, spacing: 0) {
            ScrollView {
                VStack(spacing: 0) {
                    ForEach(Array(picks.enumerated()), id: \.element.id) { index, pick in
                        HStack(spacing: 8) {
                            Text(pick.name).font(.ui(13, .semibold)).foregroundStyle(Palette.label).lineLimit(1).truncationMode(.middle).help(pick.name)
                            Spacer(minLength: 6)
                            Text(pick.count.formatted()).font(.mono(12)).foregroundStyle(Palette.label2)
                            Button { picks.removeAll { $0.id == pick.id } } label: {
                                Image(systemName: "xmark").font(.ui(9.5, .bold)).foregroundStyle(Palette.label3).frame(width: 22, height: 22)
                                    .contentShape(Rectangle())
                            }
                            .buttonStyle(.plain)
                            .accessibilityLabel("Remove \(pick.name)")
                        }
                        .padding(.leading, 12).padding(.trailing, 6)
                        .frame(height: 36)
                        if index < picks.count - 1 { Hairline() }
                    }
                }
            }
            .frame(maxWidth: .infinity, maxHeight: .infinity)
            .overlay {
                if picks.isEmpty {
                    Text(isAdding ? "Pick at least one list." : "Nothing picked. The list starts empty.")
                        .font(.ui(12.5)).foregroundStyle(Palette.label3)
                        .multilineTextAlignment(.center)
                        .padding(14)
                }
            }
            // Inside the pane, so the pane keeps its size and stays level with the browser beside it. `available` is filled in with the
            // tally: until then there is no count to say.
            if !picks.isEmpty, !available.isEmpty {
                let words = Self.tallyWords(questions: tally.questions, repeats: tally.repeats, picks: picks.count, adding: isAdding)
                if words != nil || tally.note != nil {
                    Hairline()
                    VStack(alignment: .leading, spacing: 4) {
                        if let words { tallyLine(words) }
                        if let note = tally.note {
                            Text(note).font(.ui(12)).foregroundStyle(Palette.label3)
                                .fixedSize(horizontal: false, vertical: true)
                        }
                    }
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .padding(.horizontal, 12).padding(.vertical, 9)
                }
            }
        }
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    /// "812 questions. None appear twice." The count is of questions once each, however many of the lists hold them.
    private func tallyLine(_ words: (lead: String, rest: String?)) -> some View {
        Text("\(Text(words.lead + " ").font(.ui(12.5, .semibold)).foregroundStyle(Palette.label))\(Text(words.rest ?? "").font(.ui(12.5)).foregroundStyle(Palette.label2))")
            .fixedSize(horizontal: false, vertical: true)
    }

    /// What the picks come to, or nil when one list's count is already on its row. Adding counts only what the list doesn't have, so a
    /// question it already holds is not a repeat.
    static func tallyWords(questions: Int, repeats: Int, picks: Int, adding: Bool) -> (lead: String, rest: String?)? {
        if adding && questions == 0 { return ("Nothing new to add.", "Your list already has these.") }
        if picks <= 1 && repeats == 0 { return nil }
        let lead = Format.count(questions, "question") + (adding ? " to add." : ".")
        if adding { return (lead, nil) }
        return (lead, repeats > 0 ? "\(Format.count(repeats, "repeat")), each kept once." : "None appear twice.")
    }

    /// What is said of the new list. A list being added to is no copy, and the sheet already says its questions are copied.
    static func copyNote(picks: [String], adding: Bool) -> String? {
        guard !adding, let first = picks.first else { return nil }
        return ListMaking.copyNote(of: picks.count == 1 ? first : "these lists")
    }

    // MARK: Confirming

    private var footer: some View {
        VStack(alignment: .leading, spacing: 12) {
            if !isAdding { SheetNote(text: footnote ?? " ", replacesGoal: replacedGoal != nil) }
            HStack(spacing: 10) {
                Spacer()
                Button("Cancel") { app.listSheet = nil }
                    .buttonStyle(.opengrind(.secondary, .regular))
                    .keyboardShortcut(.cancelAction)
                Button(isAdding ? "Add" : "Create", action: confirm)
                    .buttonStyle(.opengrind(.primary, .regular))
                    .keyboardShortcut(SheetKeys.confirm(searchHasFocus: searchHasFocus, query: query, rowPicked: rowPicked))
                    .disabled(!canConfirm)
            }
        }
    }

    /// Ticked, and with something in it: a list of no questions can't be the goal.
    private var becomesGoal: Bool { makeGoal && tally.questions > 0 }

    /// The goal that goes if this is made and ticked as the goal: the new list is never the one the goal has.
    private var replacedGoal: LocalProgress.Goal? { mode == .combine && becomesGoal ? app.progress.goal : nil }

    private var footnote: String? {
        if let replacedGoal { return GoalWords.replacing(app.goalName(replacedGoal), with: draft.name) }
        return Self.copyNote(picks: picks.map(\.name), adding: isAdding)
    }

    private var nameIsTaken: Bool { app.isListNameTaken(draft.name) }

    private var canConfirm: Bool {
        isAdding ? !picks.isEmpty && tally.questions > 0 && !app.progressIsReadOnly : app.canUseListName(draft.name)
    }

    private func confirm() {
        guard canConfirm else { return }
        let chosen = picks.map(\.source)
        let goalWas = app.progress.goal?.list
        switch mode {
        case .addTo(let id):
            app.addLists(chosen, to: id)
            app.listSheet = nil
        case .combine:
            let made = chosen.isEmpty ? app.createList(named: draft.name) : app.combineLists(chosen, named: draft.name, makeGoal: makeGoal, date: date)
            guard let made else { return }
            app.listSheet = nil
            app.showMade(list: made, goalWas: goalWas)
        }
    }
}

// MARK: - Set a goal

/// "Set a goal", or "Change goal" when there is one: pick what you are preparing for, name it, give it a date if you have one. One goal at a time.
struct SetGoalSheet: View {
    @Bindable var app: AppModel
    let combine: () -> Void
    /// The list the sheet opened with, which stays on offer wherever it would sort.
    let preselected: String?
    @State private var query = ""
    @State private var draft: GoalDraft
    /// Every list on offer, worked out once when the sheet opens: typing only narrows it.
    @State private var available: [ListPickGroup] = []
    /// A row was chosen since the last thing typed, so Return is the main button again.
    @State private var rowPicked = false
    /// Clear goal is being confirmed, from here since nothing at the window's root can show over this sheet.
    @State private var asksToClear = false
    /// The rows have been read, a frame after the sheet came up.
    @State private var isLoaded = false
    @FocusState private var searchHasFocus: Bool

    init(app: AppModel, preselected: String?, search: String = "", combine: @escaping () -> Void) {
        self.app = app
        self.combine = combine
        self.preselected = preselected
        _query = State(initialValue: search)
        _draft = State(initialValue: GoalDraft(app: app, openedOn: preselected))
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(GoalWords.sheetTitle(hasGoal: app.progress.goal != nil)).font(.ui(18, .bold)).tracking(-0.3).foregroundStyle(Palette.label)
            Text(GoalWords.sheetQuestion(changing: app.isChangingGoal(openedOn: preselected), needsList: app.givesGoalItsFirstList(openedOn: preselected))).font(.ui(13, .semibold)).foregroundStyle(Palette.label).padding(.top, 16)

            SheetSearch(prompt: "Find a list or a company", query: $query, hasFocus: $searchHasFocus).padding(.top, 9)
            chooser.padding(.top, 8)

            // With nothing chosen there is nothing to name or date yet.
            HStack(alignment: .top, spacing: 14) {
                VStack(alignment: .leading, spacing: 6) {
                    SectionLabel("Name")
                    PromptedField(draft.chosen == nil ? "Pick a list first" : "Name", text: $draft.name, prompt: draft.chosen == nil ? "Pick a list first" : "Name")
                        .accessibilityLabel("Name")
                        .onChange(of: draft.name) { draft.nameChanged() }
                }
                VStack(alignment: .leading, spacing: 6) {
                    SectionLabel("Interview date")
                    OptionalDateField(date: $draft.date)
                }
                .frame(width: 190, alignment: .leading)
            }
            .opacity(draft.chosen == nil ? 0.5 : 1)
            .disabled(draft.chosen == nil)
            .padding(.top, 16)

            VStack(alignment: .leading, spacing: 12) {
                if app.goalNoteCanAppear(openedOn: preselected) {
                    ReservedSheetNote(text: app.goalNote(openedOn: preselected, chosen: draft.chosen, name: draft.name))
                }
                HStack(spacing: 10) {
                    if app.goalCanBeCleared {
                        Button("Clear goal") { asksToClear = true }
                            .buttonStyle(.opengrind(.ghost, .regular))
                            .disabled(app.progressIsReadOnly)
                            .padding(.leading, -12)     // the style's own padding: the words start on the sheet's left edge
                    }
                    Spacer()
                    Button("Cancel") { app.listSheet = nil }
                        .buttonStyle(.opengrind(.secondary, .regular))
                        .keyboardShortcut(.cancelAction)
                    Button(GoalWords.sheetConfirm(editing: draft.chosen != nil && draft.chosen == app.progress.goal?.list), action: confirm)
                        .buttonStyle(.opengrind(.primary, .regular))
                        .keyboardShortcut(SheetKeys.confirm(searchHasFocus: searchHasFocus, query: query, rowPicked: rowPicked))
                        .disabled(draft.chosen == nil || draft.name.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty || app.progressIsReadOnly)
                }
            }
            .padding(.top, app.goalNoteCanAppear(openedOn: preselected) ? 14 : 20)
        }
        .padding(.top, 22).padding(.horizontal, 24).padding(.bottom, 20)
        .frame(width: 560)
        .background(Palette.raised)
        .onAppear { searchHasFocus = true }
        // Reading every list, and the companies a search matches, is this sheet's slow part (about 40 ms), and the system's sheet
        // opening already holds the window for over a quarter second. So the sheet comes up first and its rows follow a frame later.
        .task {
            try? await Task.sleep(for: .milliseconds(16))
            guard !Task.isCancelled else { return }
            loadChoices()
        }
        // Opened while the catalog was still opening, or as an update lands: the lists it offers come with it.
        .onChange(of: app.catalogRevision) { loadChoices() }
        .onChange(of: query) { rowPicked = false }
        .clearGoalDialog(app: app, isPresented: $asksToClear) { app.listSheet = nil }
    }

    // MARK: Choosing

    /// The lists offered, grouped as the Lists page groups them, with nothing cut off. A list with nothing in it has nothing to work
    /// through; the goal's own stays, so its name and date can still be changed.
    private func loadChoices() {
        var groups = ListsGallery.pickGroups(lists: app.allLists, tracks: [], categories: app.repo?.categories() ?? [], category: app.category(of:),
                                             count: app.questionCount(of:), keeping: app.progress.goal?.list)
        // The gallery leaves out a company's list. Opened on one, it is still what is being chosen.
        if let start = preselected, let view = app.list(start), app.canBeGoal(view), !groups.contains(where: { $0.rows.contains { $0.listID == start } }) {
            let row = ListPickRow(source: .list(start), name: view.name, shownName: view.name, count: app.questionCount(of: view))
            groups.insert(ListPickGroup(group: .category("opened"), title: app.listLabel(view), rows: [row]), at: 0)
        }
        available = groups
        isLoaded = true
    }

    /// While something is typed: every company with questions that matches, once the lists have come. Choosing one leaves the sheet for that company.
    private var companies: [CompanyBrowse.Entry] { isLoaded ? CompanyBrowse.search(app.companiesWithQuestions, matching: query) : [] }

    private var chooser: some View {
        let groups = ListsGallery.filtered(available, query: query)
        let companies = companies
        let typed = !query.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty
        return VStack(spacing: 0) {
            ScrollViewReader { reader in
            SheetLines {
                VStack(alignment: .leading, spacing: 0) {
                    ForEach(groups) { group in
                        SheetHeading(title: group.title, highlight: query)
                        ForEach(group.rows) { row in
                            SheetRow(title: row.shownName, tag: app.progress.goal?.list == row.listID ? "Your goal" : nil, count: row.count,
                                     selected: draft.chosen == row.listID, highlight: query) { choose(row) }
                                .id(row.id)
                        }
                    }
                    if !companies.isEmpty {
                        SheetHeading(title: "Companies")
                        // Lazy: one letter can match hundreds of companies.
                        LazyVStack(alignment: .leading, spacing: 0) {
                            ForEach(companies) { company in
                                CompanyChoiceRow(name: company.name, highlight: query) { openCompany(company) }
                            }
                        }
                    }
                    // Nothing at all in the frame before the rows come, so no note flashes up and goes.
                    if isLoaded && groups.isEmpty && companies.isEmpty {
                        SheetNoRows(waiting: available.isEmpty, query: query)
                    }
                }
            }
            // The chosen list is in view, so the person sees what they are about to make the goal: when the sheet fills, and when a search ends.
            .onChange(of: available.isEmpty) { scrollToChosen(reader) }
            .onChange(of: typed) { _, typing in if !typing { scrollToChosen(reader) } }
            }
            Hairline().padding(.horizontal, 13)
            Button(action: combine) {
                HStack(spacing: 10) {
                    Image(systemName: "plus.square.on.square").font(.ui(12))
                    Text("Combine several lists…")
                    Spacer()
                }
                .font(.ui(13)).foregroundStyle(Palette.accentText)
                .padding(.horizontal, 9).frame(height: SheetLine.height)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .padding(.horizontal, 4).padding(.vertical, 4)
        }
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    /// After the frame that has just changed the rows has been laid out.
    private func scrollToChosen(_ reader: ScrollViewProxy) {
        guard let chosen = draft.chosen else { return }
        DispatchQueue.main.async { reader.scrollTo(ListSource.list(chosen), anchor: .center) }
    }

    /// Leaves the sheet for the company's questions. Nothing here is chosen or changed.
    private func openCompany(_ company: CompanyBrowse.Entry) {
        app.listSheet = nil
        app.openCompany(company.id, tab: .questions)
    }

    private func choose(_ row: ListPickRow) {
        guard let id = row.listID else { return }
        rowPicked = true
        draft.choose(id: id, listName: row.shownName, current: app.progress.goal.map { (goal: $0, name: app.goalName($0)) })
    }

    private func confirm() {
        guard let chosen = draft.chosen else { return }
        let old = app.progress.goal?.list
        app.setGoal(on: chosen, title: draft.name, date: draft.date, isFirstList: app.givesGoalItsFirstList(openedOn: preselected))
        app.listSheet = nil
        // Setting a goal anywhere ends on its page.
        app.showGoalPage(movedFrom: old)
    }
}

/// What Set a goal holds so far. A value, so what choosing a list does to the name and date is tested without a window.
struct GoalDraft: Equatable {
    typealias Current = (goal: LocalProgress.Goal, name: String)

    private(set) var chosen: String?
    var name = ""
    var date: Date? { didSet { dateTouched = true } }
    /// The date has been set or removed since the sheet opened, so a removed date isn't one that was never there.
    private var dateTouched = false
    /// The name the sheet last filled in by itself. A name that still reads this is not the person's own.
    private var autoName = ""
    /// Whether the name is the person's own, so choosing another list leaves it alone.
    private var nameIsOwn = false

    /// `editing` is the goal when the sheet opened on it: changing a goal starts from it.
    init(start: (id: String, name: String)?, editing: Current?) {
        chosen = start?.id
        autoName = start?.name ?? ""
        name = editing?.name ?? start?.name ?? ""
        date = editing?.goal.date
        if let editing { nameIsOwn = !editing.goal.title.isEmpty && editing.name != start?.name }
    }

    /// The sheet opened on `preselected`. Opened on the goal's own list, even one that is gone, it starts from the goal, so choosing a
    /// list keeps the goal's name and date.
    @MainActor init(app: AppModel, openedOn preselected: String?) {
        // A list the catalog no longer has can't be chosen again, and an empty one can't be a goal.
        let start = preselected.flatMap { app.list($0) }.flatMap { app.canBeGoal($0) ? $0 : nil }
        let editing = app.progress.goal.flatMap { $0.list == preselected ? (goal: $0, name: app.goalName($0)) : nil }
        self.init(start: start.map { (id: $0.id, name: app.shortName(of: $0)) }, editing: editing)
    }

    mutating func nameChanged() { nameIsOwn = !name.isEmpty && name != autoName }

    mutating func choose(id: String, listName: String, current: Current?) {
        chosen = id
        if let current, current.goal.list == id {
            // The goal's own list: confirming edits the goal, so what it has comes back rather than being overwritten.
            if !nameIsOwn {
                autoName = listName
                name = current.name
                nameIsOwn = !current.goal.title.isEmpty && current.name != listName
            }
            if date == nil, !dateTouched { date = current.goal.date }
        } else if !nameIsOwn {
            autoName = listName
            name = listName
        }
    }
}

// MARK: - Pieces

/// The words every sheet uses when something would take the goal's place.
enum GoalWords {
    /// `new` is the name it would be replaced with. Saying one name twice would read as nothing changing.
    static func replacing(_ name: String, with new: String? = nil) -> String {
        let same = new.map { ListMaking.sameName($0, name) } ?? false
        return same ? "This replaces your current goal. Your progress stays." : "This replaces \(name) as your goal. Your progress stays."
    }

    /// The goal keeps its name and goes to another list. `company` is the one it stops being tied to, if any.
    static func moving(_ name: String, to list: String, leaving company: String?) -> String {
        "\(name) moves to \(list)" + (company.map { " and is no longer tied to \($0)" } ?? "") + ". Your progress stays."
    }

    static func sheetTitle(hasGoal: Bool) -> String { hasGoal ? "Change goal" : "Set a goal" }
    /// `needsList`: the goal has no list to keep, so name and date wait for one and "another list" would offer what can't be done.
    static func sheetQuestion(changing: Bool, needsList: Bool) -> String {
        if needsList { return "Choose a list for this goal." }
        return changing ? "Choose another list, or change the name or date." : "What are you preparing for?"
    }
    static func sheetConfirm(editing: Bool) -> String { editing ? "Save" : "Make this my goal" }
}

/// What Clear goal says before it goes, wherever it is asked.
enum ClearGoalWords {
    static func title(_ goal: String?) -> String { goal.map { "Clear \($0) as your goal?" } ?? "Clear your goal?" }

    static func message(hasDate: Bool) -> String {
        "You can't undo this. " + (hasDate ? "Its interview date goes too. " : "") + "Your lists and progress stay."
    }
}

/// The line above a sheet's buttons. One that says the goal goes is written to be read, not as fine print.
struct SheetNote: View {
    let text: String
    var replacesGoal = false

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 6) {
            if replacesGoal { Image(systemName: "flag.fill").font(.ui(10.5)).foregroundStyle(Palette.accentText) }
            Text(text)
                .font(Self.font(replacesGoal: replacesGoal))
                .foregroundStyle(replacesGoal ? Palette.label : Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    static func font(replacesGoal: Bool) -> Font { .ui(12, replacesGoal ? .medium : .regular) }
}

/// A note that says the goal goes, in a place held open for one line, so the buttons under it stay put as it comes and goes. A longer
/// note still shows whole.
struct ReservedSheetNote: View {
    let text: String?

    var body: some View {
        ZStack(alignment: .topLeading) {
            Text(" ").font(SheetNote.font(replacesGoal: true)).hidden()
            if let text { SheetNote(text: text, replacesGoal: true) }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }
}

extension View {
    /// The one question before the goal is cleared. `cleared` runs after it goes.
    func clearGoalDialog(app: AppModel, isPresented: Binding<Bool>, cleared: @escaping () -> Void = {}) -> some View {
        confirmationDialog(ClearGoalWords.title(app.progress.goal.map(app.goalName)), isPresented: isPresented, titleVisibility: .visible) {
            Button("Clear goal", role: .destructive) {
                app.clearGoal()
                cleared()
            }
            Button("Cancel", role: .cancel) {}
        } message: {
            Text(ClearGoalWords.message(hasDate: app.progress.goal?.date != nil))
        }
    }

    /// The one question before a list of yours is deleted. It says so when the list is your goal.
    func deleteListDialog(app: AppModel, listID: String, name: String, isPresented: Binding<Bool>) -> some View {
        confirmationDialog("Delete \(name)?", isPresented: isPresented, titleVisibility: .visible) {
            Button("Delete", role: .destructive) { app.deleteMyList(listID) }
            Button("Cancel", role: .cancel) {}
        } message: {
            Text(DeleteListWords.message(isGoal: app.progress.goal?.list == listID))
        }
    }
}

enum ListNameWords {
    static let taken = "Another list has this name."

    /// The line above a sheet's name field. A space when the name is free, which keeps the line's height so the field doesn't move. An empty name needs no
    /// note: the field's prompt says it.
    static func note(isTaken: Bool) -> String { isTaken ? taken : " " }
}

enum DeleteListWords {
    static func message(isGoal: Bool) -> String {
        let stays = "The questions stay in Explore and your progress on them stays."
        return isGoal ? "This list is your goal. Deleting it clears your goal. " + stays : stays
    }
}

/// Return with words in a sheet's search box is part of searching: it can't make the list or the goal. Anywhere else in the sheet, an empty search box
/// included, it confirms. Picking a row ends that search, so Return is then the main button, with the box still ready for the next search.
enum SheetKeys {
    static func confirm(searchHasFocus: Bool, query: String, rowPicked: Bool) -> KeyboardShortcut? {
        searchHasFocus && !rowPicked && !query.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty ? nil : .defaultAction
    }
}

/// One line of a sheet's list of lists: a heading and a row are the same height.
enum SheetLine {
    static let height: CGFloat = 32
    /// Odd, so the row a sheet centres sits on the grid of lines too.
    static let shown = 7
    static let moreBelowHeight: CGFloat = 20
    /// The rows in view and the line under them that says there are more.
    static var listHeight: CGFloat { height * CGFloat(shown) + moreBelowHeight }

    /// Whether the list goes on past what is in view. A point's slack, so the end of the list counts as the end.
    static func hasMoreBelow(content: CGFloat, visibleBottom: CGFloat) -> Bool { content - visibleBottom > 1 }
}

/// A sheet's scrolling list of lists. Every line is one height and the frame holds a whole number of them, so nothing is cut above the
/// frame's edge, and since a whole row ends the list, a line under it says when there is more.
private struct SheetLines<Content: View>: View {
    @ViewBuilder let content: Content
    @State private var moreBelow = false

    var body: some View {
        VStack(spacing: 0) {
            ScrollView {
                content.padding(.horizontal, 4)
            }
            .frame(height: SheetLine.height * CGFloat(SheetLine.shown))
            .onScrollGeometryChange(for: Bool.self) { SheetLine.hasMoreBelow(content: $0.contentSize.height, visibleBottom: $0.visibleRect.maxY) } action: { moreBelow = $1 }
            HStack(spacing: 5) {
                Image(systemName: "chevron.down").font(.ui(9, .bold))
                Text("More below")
            }
            .font(.ui(11.5))
            .foregroundStyle(Palette.label3)
            .frame(maxWidth: .infinity)
            .frame(height: SheetLine.moreBelowHeight)
            .opacity(moreBelow ? 1 : 0)
            .accessibilityHidden(!moreBelow)
        }
    }
}

/// In place of a sheet's rows: no list at all until the catalog has opened, or nothing like what was typed.
private struct SheetNoRows: View {
    let waiting: Bool
    let query: String

    var body: some View {
        Text(waiting ? "The lists appear here once the questions are ready." : "Nothing matches “\(query)”.")
            .font(.ui(12.5)).foregroundStyle(Palette.label3).padding(12)
    }
}

/// A heading in a sheet's list of lists.
private struct SheetHeading: View {
    let title: String
    var highlight = ""

    var body: some View {
        SectionLabel(title, highlight: highlight)
            .padding(.horizontal, 9).padding(.bottom, 4)
            .frame(maxWidth: .infinity, minHeight: SheetLine.height, maxHeight: SheetLine.height, alignment: .bottomLeading)
    }
}

/// The search box of a sheet.
private struct SheetSearch: View {
    static let height: CGFloat = 32

    let prompt: String
    @Binding var query: String
    var hasFocus: FocusState<Bool>.Binding

    var body: some View {
        FieldChrome(height: Self.height) {
            HStack(spacing: 8) {
                Image(systemName: "magnifyingglass").font(.ui(12.5)).foregroundStyle(Palette.label3)
                PromptedField(prompt, text: $query, prompt: prompt, well: false).accessibilityLabel(prompt).focused(hasFocus)
            }
        }
    }
}

/// A row in a sheet's list: a name, a quiet tag, how many questions; tinted when chosen.
private struct SheetRow: View {
    let title: String
    var tag: String?
    let count: Int
    var selected = false
    /// What was typed: where the title has it, it is in the accent colour.
    var highlight = ""
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button { RowClick.onFirst(action) } label: {
            HStack(spacing: 10) {
                Image(systemName: "checkmark").font(.ui(10.5, .bold)).foregroundStyle(Palette.accentText)
                    .frame(width: 14).opacity(selected ? 1 : 0)
                SheetMatch.text(title, highlighting: highlight).font(.ui(13, selected ? .semibold : .regular)).foregroundStyle(Palette.label).lineLimit(1).help(title)
                Spacer(minLength: 8)
                if let tag { Tag(tag) }
                Text(count.formatted()).font(.mono(11.5)).foregroundStyle(selected ? Palette.label2 : Palette.label3)
                    .frame(width: 40, alignment: .trailing)
            }
            .padding(.horizontal, 9).frame(height: SheetLine.height)
            .background(selected ? Palette.accentTint : hovering ? Palette.fill : .clear, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }
}

/// A company in Set a goal's results: its tile, its name, and that choosing it opens its questions. It is a way out of the sheet,
/// so it has no tick.
private struct CompanyChoiceRow: View {
    let name: String
    let highlight: String
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            HStack(spacing: 10) {
                CompanyTile(name: name, size: 18).padding(.leading, 0)
                SheetMatch.text(name, highlighting: highlight).font(.ui(13)).foregroundStyle(Palette.label).lineLimit(1).help(name)
                Spacer(minLength: 8)
                Text("Open its questions").font(.ui(12)).foregroundStyle(Palette.label3)
                Image(systemName: "chevron.right").font(.ui(10, .bold)).foregroundStyle(Palette.label3)
            }
            .padding(.horizontal, 9).frame(height: SheetLine.height)
            .background(hovering ? Palette.fill : .clear, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityLabel("\(name), open its questions")
    }
}

enum SheetMatch {
    /// The title with what matched `query` in the accent colour: the same places the search box marks.
    static func text(_ title: String, highlighting query: String) -> Text {
        var marked = AttributedString(title)
        for range in SearchBoxModel.marks(in: title, query: query) {
            if let found = Range(range, in: marked) { marked[found].foregroundColor = Palette.accentText }
        }
        return Text(marked)
    }
}

/// "Make this my goal" and, once ticked, the interview date on the right. There is nothing to date until then. Its height is the date
/// field's, so ticking moves nothing.
struct MakeGoalRow: View {
    @Binding var isOn: Bool
    @Binding var date: Date?

    var body: some View {
        HStack(spacing: 10) {
            Button { isOn.toggle() } label: {
                HStack(spacing: 10) {
                    ZStack {
                        RoundedRectangle(cornerRadius: 4, style: .continuous)
                            .fill(isOn ? AnyShapeStyle(Palette.accent) : AnyShapeStyle(Palette.sunken))
                        RoundedRectangle(cornerRadius: 4, style: .continuous).strokeBorder(isOn ? .clear : Palette.line2, lineWidth: 1)
                        if isOn { Image(systemName: "checkmark").font(.ui(9, .heavy)).foregroundStyle(Palette.onAccent) }
                    }
                    .frame(width: 16, height: 16)
                    Text("Make this my goal").font(.ui(13)).foregroundStyle(Palette.label)
                }
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .accessibilityAddTraits(.isToggle)
            .accessibilityValue(isOn ? "On" : "Off")
            Spacer(minLength: 8)
            if isOn {
                SectionLabel("Interview date")
                OptionalDateField(date: $date).frame(width: 150)
            }
        }
        .frame(height: 30)
    }
}

/// A date that may be left out: "Optional" until one is asked for.
struct OptionalDateField: View {
    @Binding var date: Date?
    /// The first day on offer. Set when the field opens and lowered only for an earlier date from outside (Set a goal bringing back the
    /// goal's passed date), so a date that has passed stays and can still be changed, and stepping can't walk further back.
    @State private var earliest: Date

    init(date: Binding<Date?>) {
        _date = date
        _earliest = State(initialValue: Self.earliest(current: date.wrappedValue, today: Date()))
    }

    /// Today, or the date already set if that is earlier.
    static func earliest(current: Date?, today: Date, calendar: Calendar = .current) -> Date {
        let start = calendar.startOfDay(for: today)
        return current.map { min($0, start) } ?? start
    }

    /// The floor that still holds `date`: a picker can't show or keep a date before its own range.
    static func floor(_ earliest: Date, holding date: Date?) -> Date {
        date.map { min($0, earliest) } ?? earliest
    }

    var body: some View {
        Group {
            if let current = date {
                HStack(spacing: 6) {
                    DatePicker("Interview date", selection: Binding(get: { current }, set: { date = $0 }), in: Self.floor(earliest, holding: current)..., displayedComponents: .date)
                        .labelsHidden()
                        .datePickerStyle(.field)
                    Button { date = nil } label: {
                        Image(systemName: "xmark.circle.fill").font(.ui(13)).foregroundStyle(Palette.label3)
                    }
                    .buttonStyle(.plain)
                    .accessibilityLabel("No interview date")
                }
                .frame(minHeight: Metrics.fieldHeight)
            } else {
                Button { date = Calendar.current.date(byAdding: .day, value: 21, to: Date()) } label: {
                    FieldChrome {
                        Text("Optional").foregroundStyle(Palette.label3).frame(maxWidth: .infinity, alignment: .leading)
                    }
                }
                .buttonStyle(.plain)
                .accessibilityLabel("Interview date, optional")
                .frame(minWidth: 110)
            }
        }
        .onChange(of: date) { _, date in earliest = Self.floor(earliest, holding: date) }
    }
}
