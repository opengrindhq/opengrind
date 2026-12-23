import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Makes a list: its name, and any lists to start it from. It is also how another list is brought into one of yours, which has no name to ask.
struct CombineListsSheet: View {
    enum Mode: Hashable {
        case combine
        case addTo(String)
    }

    @Bindable var app: AppModel
    let mode: Mode
    @State private var query = ""
    @State private var picks: [Pick] = []
    @State private var name = ""
    @State private var makeGoal: Bool
    @State private var date: Date?
    /// Everything on offer, worked out when the sheet opens and when the catalog changes: typing only narrows it.
    @State private var available: [ListPickGroup] = []
    /// A row was picked since the last thing typed, so Return is the main button again.
    @State private var rowPicked = false
    /// What the picks come to, worked out when they change, not on every redraw.
    @State private var tally: (questions: Int, repeats: Int, note: String?) = (0, 0, nil)
    /// How many of the picked questions the list being added to already has.
    @State private var held = 0
    @FocusState private var nameHasFocus: Bool
    @FocusState private var searchHasFocus: Bool

    /// A list that is part of the new list, as it is shown.
    struct Pick: Identifiable, Hashable {
        var source: ListSource
        var name: String
        var id: ListSource { source }
    }

    init(app: AppModel, mode: Mode, makeGoal: Bool = false, start: String? = nil) {
        self.app = app
        self.mode = mode
        _makeGoal = State(initialValue: makeGoal)
        if let start, let view = app.list(start) { _picks = State(initialValue: [Pick(source: .list(start), name: app.shortName(of: view))]) }
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(isAdding ? "Bring in another list" : "New list").font(.ui(19, .semibold)).tracking(-0.4).foregroundStyle(Palette.label)
                .accessibilityAddTraits(.isHeader)
            if !isAdding {
                FieldChrome(height: 40, onPage: true) {
                    PromptedField("Name", text: $name, prompt: suggestedName ?? "Name your list", well: false)
                        .font(.ui(14))
                        .accessibilityLabel("Name")
                        .focused($nameHasFocus)
                }
                .padding(.top, 14)
            }
            HStack(alignment: .firstTextBaseline) {
                let into = addTarget.map { app.list($0)?.name ?? "your list" }
                Text(Self.picksHeading(into: into)).font(.ui(13.5, .semibold)).foregroundStyle(Palette.label).lineLimit(1).help(into ?? "")
                Spacer(minLength: 8)
                if !isAdding { Text("Optional").font(.ui(12.5)).foregroundStyle(Palette.label2) }
            }
            .padding(.top, isAdding ? 14 : 20)
            FieldChrome(height: 34, onPage: true) {
                HStack(spacing: 8) {
                    Image(systemName: "magnifyingglass").font(.ui(12)).foregroundStyle(Palette.label3)
                    PromptedField("Find a list", text: $query, prompt: "Find a list", well: false)
                        .accessibilityLabel("Find a list")
                        .focused($searchHasFocus)
                }
            }
            .padding(.top, 8)
            choices.padding(.top, 8)
            sums.padding(.top, 11)
            if !isAdding { goal.padding(.top, 8) }
            footer.padding(.top, 16)
        }
        .padding(.top, 22).padding(.horizontal, 24).padding(.bottom, 20)
        .frame(width: 520)
        .background(Palette.panel)
        .onAppear { if isAdding { searchHasFocus = true } else { nameHasFocus = true } }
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
        available = app.listPickRounds(excluding: addTarget)
        // One the picker doesn't offer, such as a company's, is still what the sheet was opened with: it needs a row to be unticked.
        for pick in picks where !available.contains(where: { $0.rows.contains { $0.source == pick.source } }) {
            guard case .list(let id) = pick.source, let view = app.list(id) else { continue }
            let row = ListPickRow(source: pick.source, name: view.name, shownName: pick.name, count: app.questionCount(of: view))
            available.insert(ListPickGroup(group: .category("opened"), title: app.listLabel(view), rows: [row]), at: 0)
        }
        updateTally()
    }

    private func updateTally() {
        let chosen = picks.map(\.source)
        tally = app.combineTally(chosen, addingTo: addTarget)
        held = isAdding && !chosen.isEmpty ? app.combineTally(chosen).questions - tally.questions : 0
    }

    private var isAdding: Bool { if case .addTo = mode { true } else { false } }
    private var addTarget: String? { if case .addTo(let id) = mode { id } else { nil } }

    /// Over the lists to pick from.
    static func picksHeading(into list: String?) -> String { list.map { "Their questions are copied into \($0)" } ?? "Start from other lists" }

    // MARK: Lists to start from

    private var choices: some View {
        let shown = ListsGallery.filtered(available, query: query)
        let taken = Set(picks.map(\.source))
        let shape = RoundedRectangle(cornerRadius: 11, style: .continuous)
        return ScrollView {
            LazyVStack(alignment: .leading, spacing: 0) {
                ForEach(shown) { group in
                    SectionLabel(group.title).padding(.horizontal, 8).padding(.top, group.id == shown.first?.id ? 14 : 12).padding(.bottom, 5)
                    ForEach(group.rows) { row in
                        CheckLine(title: row.shownName, isOn: taken.contains(row.source)) { RowClick.onFirst { toggle(row) } } trailing: {
                            Text(row.count.formatted()).font(.mono(11.5)).foregroundStyle(Palette.label3)
                        }
                    }
                }
                // An open catalog with nothing yet is the frame before the rows arrive.
                if shown.isEmpty && (!available.isEmpty || app.repo == nil) {
                    Text(available.isEmpty ? "The lists appear here once the questions are ready." : "No list matches.")
                        .font(.ui(13)).foregroundStyle(Palette.label2).padding(.horizontal, 8).padding(.top, 14)
                }
            }
            .padding(.horizontal, 8).padding(.bottom, 8)
        }
        .frame(height: 252)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
        .clipShape(shape)
    }

    /// A row picks and unpicks, and what was typed stays, so several can be picked from one search.
    private func toggle(_ row: ListPickRow) {
        rowPicked = true
        if picks.contains(where: { $0.source == row.source }) {
            picks.removeAll { $0.source == row.source }
        } else {
            picks.append(Pick(source: row.source, name: row.shownName))
        }
    }

    /// What the picks come to, or what stops the list from being made. Always there, so nothing under it moves. What happens to their
    /// sections matters to few, so it is the line's tooltip.
    private var sums: some View {
        Group {
            if nameIsTaken {
                Text(ListNameWords.taken).foregroundStyle(Palette.warning)
            } else {
                let words = Self.tallyWords(questions: tally.questions, repeats: tally.repeats, picks: picks.count, adding: isAdding, held: held)
                Text("\(Text(words.lead).fontWeight(words.isCount ? .semibold : .regular).foregroundStyle(words.isCount ? Palette.label : Palette.label2))\(Text(words.rest.map { " " + $0 } ?? ""))")
                    .foregroundStyle(Palette.label2)
            }
        }
        .font(.ui(13))
        .help(picks.isEmpty ? "" : tally.note ?? "")
        .fixedSize(horizontal: false, vertical: true)
    }

    /// Adding counts only what the list doesn't have: `held` is how many of the picks' questions it does.
    static func tallyWords(questions: Int, repeats: Int, picks: Int, adding: Bool, held: Int = 0) -> (lead: String, rest: String?, isCount: Bool) {
        guard picks > 0 else { return (adding ? "Pick at least one list." : "Nothing picked. It starts empty.", nil, false) }
        if adding {
            if questions == 0 { return ("Nothing new to add.", "Your list already has these.", true) }
            return ("\(questions.formatted()) to add.", held == 0 ? nil : held == 1 ? "1 is there already." : "\(held.formatted()) are there already.", true)
        }
        let lead = Format.count(questions, "question") + "."
        if repeats == 0 { return (lead, picks > 1 ? "None appear twice." : nil, true) }
        // In three lists or more a question can be there three times, so "twice" would be wrong.
        if picks > 2 { return (lead, "\(Format.count(repeats, "repeat")), each kept once.", true) }
        return (lead, repeats == 1 ? "1 appears twice and is kept once." : "\(repeats.formatted()) appear twice and are kept once.", true)
    }

    // MARK: The goal

    private var goal: some View {
        VStack(alignment: .leading, spacing: 4) {
            HStack(spacing: 10) {
                CheckLine(title: "Make this my goal", isOn: becomesGoal) { makeGoal.toggle() }
                    .fixedSize()
                    .padding(.leading, -8)
                Spacer(minLength: 8)
                if becomesGoal {
                    Text("Interview date").font(.ui(12.5)).foregroundStyle(Palette.label2)
                    OptionalDateField(date: $date, onPage: true).frame(width: 150)
                }
            }
            .frame(height: 34)
            .disabled(tally.questions == 0)
            .opacity(tally.questions == 0 ? 0.5 : 1)
            if becomesGoal, let old = app.progress.goal {
                SheetNote(text: GoalWords.replacing(app.goalName(old), with: finalName), replacesGoal: true)
            }
        }
    }

    /// Ticked, and with something in it: a list of no questions can't be the goal.
    private var becomesGoal: Bool { makeGoal && tally.questions > 0 }

    // MARK: Making it

    private var footer: some View {
        HStack(spacing: 8) {
            Spacer()
            Button("Cancel") { app.listSheet = nil }
                .buttonStyle(.opengrind(.ghost, .large))
                .keyboardShortcut(.cancelAction)
            Button(isAdding ? "Add" : "Create", action: confirm)
                .buttonStyle(.opengrind(.primary, .large))
                .keyboardShortcut(SheetKeys.confirm(searchHasFocus: searchHasFocus, query: query, rowPicked: rowPicked))
                .disabled(!canConfirm)
        }
    }

    /// The name of what was picked, shown in the empty field and taken when nothing is typed. Nil with nothing picked: then only the
    /// person can say what the list is.
    private var suggestedName: String? {
        picks.isEmpty ? nil : app.uniqueListName(ListMaking.suggestedName(for: picks.map(\.name)))
    }

    private var finalName: String { Self.name(typed: name, suggested: suggestedName) }

    static func name(typed: String, suggested: String?) -> String {
        let typed = typed.trimmingCharacters(in: .whitespacesAndNewlines)
        return typed.isEmpty ? suggested ?? "" : typed
    }

    private var nameIsTaken: Bool { !isAdding && app.isListNameTaken(name.trimmingCharacters(in: .whitespacesAndNewlines)) }

    private var canConfirm: Bool {
        isAdding ? !picks.isEmpty && tally.questions > 0 && !app.progressIsReadOnly : app.canUseListName(finalName)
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
            let made = chosen.isEmpty ? app.createList(named: finalName) : app.combineLists(chosen, named: finalName, makeGoal: becomesGoal, date: date)
            guard let made else { return }
            app.listSheet = nil
            app.showMade(list: made, goalWas: goalWas)
        }
    }
}

extension AppModel {
    /// Everything New list and Bring in another list offer, under the groups of the Lists page and in its order for this person.
    func listPickRounds(excluding: String? = nil) -> [ListPickGroup] {
        ListsGallery.byRound(listPickGroups(excluding: excluding), tabs: HomeFile.shared.tabs(for: settings.preparing))
    }
}

extension ListsGallery {
    /// Rows grouped by category, put under the groups `HomeFile` gives lists: your own first, and last whatever no group has a place for.
    static func byRound(_ groups: [ListPickGroup], tabs: [HomeFile.Round], file: HomeFile = .shared) -> [ListPickGroup] {
        var rows: [String: ListPickRow] = [:]
        var ids: [(id: String, category: String?)] = []
        for group in groups {
            guard case .category(let category) = group.group else { continue }
            for row in group.rows {
                // A track isn't a list the file can name, so it goes where its category does.
                let id = switch row.source { case .list(let id): id; case .track(let id): "track/" + id }
                rows[id] = row
                ids.append((id, category.isEmpty ? nil : category))
            }
        }
        let placed = file.groups(of: ids, for: tabs) { _, _ in false }
        var out = groups.filter { $0.group == .mine }
        for group in placed.open + placed.folded {
            out.append(ListPickGroup(group: .category(group.name), title: group.name, rows: group.lists.compactMap { rows.removeValue(forKey: $0) }))
        }
        let left = groups.compactMap { group -> ListPickGroup? in
            guard group.group != .mine else { return nil }
            let kept = group.rows.filter { row in rows.values.contains(row) }
            return kept.isEmpty ? nil : ListPickGroup(group: group.group, title: group.title, rows: kept)
        }
        return out + left
    }
}
