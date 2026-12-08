import OpenGrindSession
import SwiftUI

/// "12 days left" for a goal's date. Pure, so it is tested without a window.
enum GoalDays {
    static func left(until date: Date, from now: Date = Date(), calendar: Calendar = .current) -> String {
        let days = calendar.dateComponents([.day], from: calendar.startOfDay(for: now), to: calendar.startOfDay(for: date)).day ?? 0
        switch days {
        case ..<0: return "Date passed"
        case 0: return "Today"
        case 1: return "1 day left"
        default: return "\(days.formatted()) days left"
        }
    }
}

/// The goal at the top of the sidebar's lists: its name, the days left, how far along its list is. It opens the Goal page, or
/// Choose a list while the goal has no list at all.
struct SidebarGoal: View {
    @Bindable var app: AppModel
    let goal: LocalProgress.Goal
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        let tally = app.goalTally
        Button(action: open) {
            VStack(alignment: .leading, spacing: 0) {
                SectionLabel("Goal", color: Palette.accentText)
                Text(app.goalName(goal)).font(.ui(13, .semibold)).foregroundStyle(Palette.label).lineLimit(1).padding(.top, 4)
                // A line only when it says something; the percent goes with the bar it measures, so no line is ever empty.
                if let detail {
                    Text(detail).font(.ui(12)).foregroundStyle(Palette.label2).lineLimit(1).padding(.top, 1)
                }
                if let tally {
                    HStack(spacing: 8) {
                        FillBar(value: tally.fraction, height: 3)
                        Text("\(Int((tally.fraction * 100).rounded()))%").font(.mono(11)).foregroundStyle(Palette.label3).fixedSize()
                    }
                    .padding(.top, 6)
                }
            }
            .padding(.horizontal, 12)
            .padding(.vertical, 10)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(selected ? Palette.panel : hovering ? Palette.raised2 : Palette.raised, in: shape)
            .overlay(shape.strokeBorder(selected ? Palette.accentRing : Palette.line, lineWidth: 1))
            .shadow(color: selected ? Palette.panelShadow : .clear, radius: 2, y: 1)
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .contextMenu { GoalActions(app: app, goal: goal) }
        .help(app.goalNeedsAList ? "Your goal needs a list: choose one" : app.goalName(goal))
        .accessibilityElement(children: .combine)
        .accessibilityLabel("Goal: \(app.goalName(goal))\(detail.map { ". \($0)" } ?? "")")
        .accessibilityAddTraits(selected ? .isSelected : [])
    }

    private var selected: Bool { app.sidebarLit == .goal }

    /// The days left, or what the goal still needs. A goal with a list and no date needs nothing, so it says nothing.
    private var detail: String? {
        if let date = goal.date { return GoalDays.left(until: date) }
        return app.goalNeedsAList ? "Choose a list" : nil
    }

    private func open() {
        app.goToGoal()
    }
}

/// What the goal tile's menu offers. Open goal only when there is a page to open: a goal that needs a list asks for one from Change goal.
struct GoalActions: View {
    @Bindable var app: AppModel
    let goal: LocalProgress.Goal

    var body: some View {
        if goal.list != nil, !app.goalNeedsAList {
            Button("Open goal") { app.goToGoal() }
            Divider()
        }
        Button("Change goal") { app.listSheet = .setGoal(list: goal.list) }
            .disabled(app.progressIsReadOnly)
        Button("Clear goal") { app.askToClearGoal() }
            .disabled(app.progressIsReadOnly)
    }
}

/// What the sidebar keeps on one line, measured from the real rows: each reports the width it needs, and the sidebar won't be
/// dragged narrower than the widest.
struct SidebarFitKey: PreferenceKey {
    static let defaultValue: CGFloat = 0
    static func reduce(value: inout CGFloat, nextValue: () -> CGFloat) { value = max(value, nextValue()) }
}

extension View {
    /// Reports this view's natural width as the sidebar's fit, drawing nothing.
    func reportsSidebarFit() -> some View {
        fixedSize(horizontal: true, vertical: false)
            .background(GeometryReader { Color.clear.preference(key: SidebarFitKey.self, value: $0.size.width) })
            .opacity(0)
            .allowsHitTesting(false)
            // One element with nothing under it, then hidden: hiding alone left the copy's buttons in the window's
            // accessibility tree, a second sidebar at the wrong place for assistive apps.
            .accessibilityElement(children: .ignore)
            .accessibilityHidden(true)
    }
}
