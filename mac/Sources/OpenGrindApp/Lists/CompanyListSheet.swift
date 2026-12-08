import OpenGrindSession
import SwiftUI

/// What a company's page is about to make a list of, and every sentence the sheet says about it.
struct CompanyListDraft: Hashable {
    var company: String
    var companyName: String
    var family: String?
    var band: String?
    /// The level in the company's own words; empty when it has no ladder.
    var level: String
    /// Whether reports name this level; if not, the questions are all the company's.
    var atLevel: Bool
    var sections: [WorkKindSection]
    /// Whether the sheet starts with its tick on.
    var makeGoal: Bool

    var total: Int { sections.reduce(0) { $0 + $1.count } }

    /// "Amazon SDE II", or the company alone when the list isn't one level's.
    var suggestedName: String { atLevel && !level.isEmpty ? "\(companyName) \(level)" : companyName }

    var subtitle: String {
        if level.isEmpty { return "Every question \(companyName) asks, likeliest first." }
        return atLevel ? "Every question \(companyName) asks at \(level), likeliest first."
            : "No report names \(level) yet, so this is every \(companyName) question, at every level."
    }

    /// The name typed, or the suggested one when nothing was.
    func name(typed: String) -> String {
        let name = typed.trimmingCharacters(in: .whitespacesAndNewlines)
        return name.isEmpty ? suggestedName : name
    }

    var copyNote: String { ListMaking.copyNote(of: "\(companyName)'s questions") }

    static func confirmTitle(makeGoal: Bool) -> String { makeGoal ? "Make this my goal" : "Create list" }
}

/// "Create a list": a company's questions at this role and level, what goes in by kind of work, and whether it is the goal.
struct CompanyListSheet: View {
    @Bindable var app: AppModel
    let draft: CompanyListDraft
    @State private var name: String
    @State private var makeGoal: Bool
    @State private var date: Date?

    init(app: AppModel, draft: CompanyListDraft) {
        self.app = app
        self.draft = draft
        _name = State(initialValue: app.uniqueListName(draft.suggestedName))
        _makeGoal = State(initialValue: draft.makeGoal)
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text("Create a list").font(.ui(18, .bold)).tracking(-0.3).foregroundStyle(Palette.label)
            Text(draft.subtitle)
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 3)

            HStack {
                SectionLabel("Name")
                Spacer(minLength: 8)
                Text(ListNameWords.note(isTaken: app.isListNameTaken(name))).font(.ui(12)).foregroundStyle(Palette.label2)
            }
            .padding(.top, 16).padding(.bottom, 6)
            PromptedField("Name", text: $name, prompt: "Name")
                .accessibilityLabel("Name")

            SectionLabel("What goes in").padding(.top, 16).padding(.bottom, 6)
            panel

            MakeGoalRow(isOn: $makeGoal, date: $date).padding(.top, 16)

            footer.padding(.top, 20)
        }
        .padding(.top, 22).padding(.horizontal, 24).padding(.bottom, 20)
        .frame(width: 560)
        .background(Palette.raised)
    }

    private var panel: some View {
        VStack(alignment: .leading, spacing: 0) {
            ForEach(draft.sections) { section in
                HStack {
                    Text(section.name).font(.ui(13)).foregroundStyle(Palette.label)
                    Spacer(minLength: 8)
                    Text(section.count.formatted()).font(.mono(12)).foregroundStyle(Palette.label)
                }
                .frame(height: 28)
            }
            Hairline().padding(.vertical, 8)
            Text(Format.count(draft.total, "question")).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
        }
        .padding(.horizontal, 14).padding(.top, 6).padding(.bottom, 12)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    private var footer: some View {
        let replaced = makeGoal ? app.progress.goal.map(app.goalName) : nil
        let listName = name.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty ? app.uniqueListName(draft.suggestedName) : draft.name(typed: name)
        return VStack(alignment: .leading, spacing: 12) {
            VStack(alignment: .leading, spacing: 4) {
                // Only with a goal to lose; the tick then brings the sentence without moving the buttons.
                if app.progress.goal != nil { ReservedSheetNote(text: replaced.map { GoalWords.replacing($0, with: listName) }) }
                SheetNote(text: draft.copyNote)
            }
            HStack(spacing: 10) {
                Spacer()
                Button("Cancel") { app.listSheet = nil }
                    .buttonStyle(.opengrind(.secondary, .regular))
                    .keyboardShortcut(.cancelAction)
                Button(CompanyListDraft.confirmTitle(makeGoal: makeGoal), action: confirm)
                    .buttonStyle(.opengrind(.primary, .regular))
                    .keyboardShortcut(.defaultAction)
                    .disabled(!app.canCreateList(named: name))
            }
        }
    }

    private func confirm() {
        guard app.canCreateList(named: name) else { return }
        let goalWas = app.progress.goal?.list
        let id = app.createList(from: draft, named: name, makeGoal: makeGoal, date: makeGoal ? date : nil)
        app.listSheet = nil
        app.showMade(list: id, goalWas: goalWas)
    }
}
