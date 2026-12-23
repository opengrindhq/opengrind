import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Under "Make this my goal" on a list: what that does, and when the interview is.
struct MakeGoalCard: View {
    @Bindable var app: AppModel
    let list: ListView
    let close: () -> Void
    @State private var date: Date?

    var body: some View {
        GoalCard(title: "Make \(app.shortName(of: list)) your goal?", line: app.makeGoalWords(list)) {
            OptionalDateField(date: $date, onPage: true)
        } buttons: {
            Button("Cancel", action: close).buttonStyle(.opengrind(.ghost, .page))
            Button("Make it my goal") {
                close()
                app.makeGoal(list, date: date)
            }
            .buttonStyle(.opengrind(.primary, .page))
            .keyboardShortcut(.defaultAction)
            .disabled(app.progressIsReadOnly)
        }
    }
}

/// Under "Your goal" on the goal's list: its date, and the way to have no goal.
struct YourGoalCard: View {
    @Bindable var app: AppModel
    let goal: LocalProgress.Goal
    let close: () -> Void

    var body: some View {
        GoalCard(title: "\(app.goalName(goal)) is your goal", line: "To change it, open another list and make that your goal.") {
            // Written only when the person sets or removes it: showing the card saves nothing.
            OptionalDateField(date: Binding(get: { app.progress.goal?.date }, set: { app.setGoalDate($0) }), onPage: true)
                .disabled(app.progressIsReadOnly)
        } buttons: {
            Button("Clear goal") {
                close()
                app.askToClearGoal()
            }
            .buttonStyle(.opengrind(.ghost, .page))
            .disabled(app.progressIsReadOnly)
            Button("Done", action: close).buttonStyle(.opengrind(.secondary, .page)).keyboardShortcut(.defaultAction)
        }
    }
}

private struct GoalCard<Field: View, Buttons: View>: View {
    let title: String
    let line: String
    @ViewBuilder let field: Field
    @ViewBuilder let buttons: Buttons

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(title).font(.ui(15, .semibold)).tracking(-0.2).foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .accessibilityAddTraits(.isHeader)
            Text(line).font(.ui(13)).foregroundStyle(Palette.label2).lineSpacing(3)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 5)
            Text("Interview date").font(.ui(12.5, .semibold)).foregroundStyle(Palette.label2).padding(.top, 15)
            field.padding(.top, 7)
            HStack(spacing: 8) {
                Spacer(minLength: 0)
                buttons
            }
            .padding(.top, 18)
        }
        .padding(.top, 18).padding(.horizontal, 18).padding(.bottom, 16)
        .frame(width: 326, alignment: .leading)
    }
}

extension AppModel {
    /// What making this list the goal does, and what becomes of the list that is the goal now.
    func makeGoalWords(_ view: ListView) -> String {
        let words = "It takes Home's place in the sidebar and comes first on Lists."
        guard let old = goalReplaced(by: view.id) else { return words }
        // A goal with no list has none that stays: it is the goal itself that goes.
        guard let oldList = goalList else { return words + " It replaces \(goalName(old))." }
        return words + " \(shortName(of: oldList)) stays in your lists."
    }

    /// Makes the list on screen the goal, under its own name.
    func makeGoal(_ view: ListView, date: Date?) {
        guard !progressIsReadOnly, canBeGoal(view), progress.goal?.list != view.id else { return }
        let old = progress.goal?.list
        setGoal(on: view.id, title: shortName(of: view), date: date)
        showGoalPage(movedFrom: old)
    }

    /// The goal's date alone: its name, list, company, role and level stay.
    func setGoalDate(_ date: Date?) {
        guard !progressIsReadOnly, progress.goal != nil, progress.goal?.date != date else { return }
        progress.goal?.date = date
    }
}
