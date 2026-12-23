import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// At the end of a list's top row: the pin, the goal and what else can be done with the list. The goal's list has no pin: the sidebar
/// shows it as its tile.
struct ListHeaderActions: View {
    @Bindable var app: AppModel
    let list: ListView
    @Binding var confirmsDelete: Bool
    @State private var showsMore = false
    @State private var asksGoal = false
    @State private var showsGoal = false

    var body: some View {
        let isGoal = app.progress.goal?.list == list.id
        HStack(spacing: 8) {
            if !isGoal { pin }
            if isGoal {
                Button { showsGoal.toggle() } label: {
                    HStack(spacing: 7) {
                        Image(systemName: "flag.fill").font(.ui(11))
                        Text("Your goal")
                        Image(systemName: "chevron.down").font(.ui(9, .bold))
                    }
                }
                .buttonStyle(.opengrind(.tinted, .page))
                .cardPopover(isPresented: $showsGoal, edge: .trailing) {
                    if let goal = app.progress.goal { YourGoalCard(app: app, goal: goal) { showsGoal = false } }
                }
            } else if app.canBeGoal(list) {
                Button("Make this my goal") { asksGoal.toggle() }
                    .buttonStyle(.opengrind(asksGoal ? .open : .secondary, .page))
                    .disabled(app.progressIsReadOnly)
                    .cardPopover(isPresented: $asksGoal, edge: .trailing) { MakeGoalCard(app: app, list: list) { asksGoal = false } }
            }
            more
        }
    }

    private var pin: some View {
        let isPinned = app.isPinned(list: list.id)
        return Button { app.togglePin(list.id) } label: { ListHeaderIcon(systemImage: isPinned ? "pin.fill" : "pin") }
            .buttonStyle(.opengrind(isPinned ? .tinted : .secondary, .page))
            .disabled(app.progressIsReadOnly)
            .help(isPinned ? "Unpin" : "Pin to the sidebar")
            .accessibilityLabel(isPinned ? "Unpin" : "Pin to the sidebar")
    }

    private var more: some View {
        Button { showsMore.toggle() } label: { ListHeaderIcon(systemImage: "ellipsis") }
            .buttonStyle(.opengrind(showsMore ? .open : .secondary, .page))
            .help("More")
            .accessibilityLabel("More")
            .cardPopover(isPresented: $showsMore, edge: .trailing) {
                CardMenu {
                    if list.isMine {
                        item("Rename…") { app.listSheet = .rename(list.id) }
                        item("Bring in another list…") { app.listSheet = .addTo(list.id) }
                        item("Duplicate…") { app.listSheet = .duplicate(list.id) }
                        CardMenuRule()
                        item("Delete…", isDestructive: true) { confirmsDelete = true }
                    } else {
                        item("Duplicate…") { app.listSheet = .duplicate(list.id) }
                        item("Combine with others…") { app.listSheet = .combine(with: list.id) }
                    }
                }
            }
    }

    private func item(_ title: String, isDestructive: Bool = false, action: @escaping () -> Void) -> some View {
        CardMenuItem(title: title, isDestructive: isDestructive) { showsMore = false; action() }
            .disabled(app.progressIsReadOnly)
    }
}

/// A page button that is an icon alone, drawn narrower than one with words.
struct ListHeaderIcon: View {
    let systemImage: String

    var body: some View {
        Image(systemName: systemImage).font(.ui(12.5, .medium)).foregroundStyle(Palette.accentText).frame(width: 15).padding(.horizontal, -4)
    }
}

/// The line under a list's name: what it is, or for the goal's list how long is left and whose interview it is.
struct ListAbout: View {
    @Bindable var app: AppModel
    let list: ListView
    /// The rounds its questions fall in.
    let rounds: [String]
    /// The goal's role in the company's own words, read when the goal changes.
    @State private var roleName: String?

    /// A curated list says what it is; a list of yours is what you named it. Text saved on older lists of yours stays saved and isn't shown.
    static func description(_ list: ListView) -> String? {
        guard !list.isMine else { return nil }
        let words = HomeFile.shared.lists[list.id]?.about ?? list.list.description
        return words.isEmpty ? nil : words
    }

    /// "Your list · Coding and system design".
    static func words(_ list: ListView, rounds: [String]) -> String? {
        guard list.isMine else { return description(list) }
        return (["Your list"] + [HomeFile.joined(rounds)].filter { !$0.isEmpty }).joined(separator: " · ")
    }

    var body: some View {
        if let goal = app.progress.goal, goal.list == list.id, goal.date != nil || goal.company != nil || namesTheList(goal) {
            ofGoal(goal)
        } else if let words = Self.words(list, rounds: rounds) {
            Text(words).font(.ui(14)).foregroundStyle(Palette.label2).lineLimit(2).frame(maxWidth: 760, alignment: .leading)
        }
    }

    /// The goal has a name of its own, so what it is worked through has to be said.
    private func namesTheList(_ goal: LocalProgress.Goal) -> Bool { app.goalName(goal) != app.shortName(of: list) }

    private func ofGoal(_ goal: LocalProgress.Goal) -> some View {
        let parts = [namesTheList(goal) ? app.shortName(of: list) : nil, goal.date.map { GoalDays.left(until: $0) }].compactMap(\.self)
        return HStack(spacing: 0) {
            ForEach(parts, id: \.self) { part in
                if part != parts.first { dot }
                Text(part).monospacedDigit().foregroundStyle(Palette.label2)
            }
            if let company = goal.company {
                if !parts.isEmpty { dot }
                let words = HomeProgress.companyLink(role: roleName, company: app.companyName(company))
                Button { app.openCompany(company, tab: .expect, family: goal.family, band: goal.band) } label: {
                    Text(words).fontWeight(.medium).foregroundStyle(Palette.accentText).contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .help("Open \(app.companyName(company)) at this role and level")
            }
        }
        .font(.ui(14))
        .lineLimit(1)
        .task(id: goal) {
            roleName = goal.company.flatMap { company in
                goal.family.flatMap { family in app.repo?.ladder(company: company).first { $0.family.id == family }?.family.name }
            }
        }
    }

    private var dot: some View { Text("·").foregroundStyle(Palette.glyph3).padding(.horizontal, 8).accessibilityHidden(true) }
}

/// A goal whose list is gone: a calm way to choose another.
struct GoalWithoutList: View {
    @Bindable var app: AppModel
    let goal: LocalProgress.Goal

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(app.goalName(goal)).display(26, .bold).foregroundStyle(Palette.label).lineLimit(2).accessibilityAddTraits(.isHeader)
            if let date = goal.date { Text(GoalDays.left(until: date)).font(.ui(14)).foregroundStyle(Palette.label2).padding(.top, 6) }
            // While the catalog opens the list simply isn't here yet: nothing says it's gone.
            if app.goalNeedsAList { chooseAList.padding(.top, 24) }
        }
        .pageMargins()
        .padding(.top, 16)
    }

    private var chooseAList: some View {
        VStack(alignment: .leading, spacing: 6) {
            Text("Choose a list for this goal").font(.ui(15, .semibold)).foregroundStyle(Palette.label)
            Text("The list for this goal is gone.").font(.ui(13)).foregroundStyle(Palette.warning)
            Text("A goal is one list: a curated list or one you made. Its questions and your progress show here.")
                .font(.ui(13)).foregroundStyle(Palette.label2)
                .frame(maxWidth: 520, alignment: .leading)
                .fixedSize(horizontal: false, vertical: true)
            HStack(spacing: 8) {
                Button("Choose a list") { app.askForGoalList() }.buttonStyle(.opengrind(.primary, .medium))
                Button("Clear goal") { app.askToClearGoal() }.buttonStyle(.opengrind(.ghost, .medium))
            }
            .disabled(app.progressIsReadOnly)
            .padding(.top, 10)
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .card(padding: 22, radius: 12)
        .frame(maxWidth: 640, alignment: .leading)
    }
}
