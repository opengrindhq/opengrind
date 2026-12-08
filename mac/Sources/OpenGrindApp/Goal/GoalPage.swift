import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The goal's own page: what the goal's list route draws. The goal's list, drawn by the list's own page so it folds, filters and
/// opens as it does anywhere, with the goal's heading where a list has its header. Nothing is ranked or marked as next.
struct GoalPage: View {
    @Bindable var app: AppModel
    let goal: LocalProgress.Goal
    /// The kind chosen; nil is All. Kept for the visit, like a list's filters.
    @State private var kind: WorkKind?
    @State private var confirmsDelete = false

    static let kindMemo = "goalKind"

    init(app: AppModel, goal: LocalProgress.Goal) {
        self.app = app
        self.goal = goal
        _kind = State(initialValue: app.memo(Self.kindMemo).flatMap(WorkKind.init(rawValue:)))
    }

    var body: some View {
        // A kind the list no longer has is All, and with no tiles there is nothing on screen to undo one left from an older goal.
        let chosen = GoalHeading.tiled(app.goalTally).flatMap { t in kind.flatMap { k in t.kinds.contains { $0.kind == k } ? k : nil } }
        VStack(alignment: .leading, spacing: 0) {
            PageHeader(app: app) { actions }
            if let list = app.goalList {
                ListDetailView(app: app, id: list.id, asGoal: .init(goal: goal, only: chosen, title: app.goalName(goal)) { kind = $0 })
            } else {
                GoalHeading(app: app, goal: goal, chosen: nil)
                    .pageMargins()
                    .padding(.top, GoalHeading.top)
                    .padding(.bottom, GoalHeading.bottom)
                // While the catalog opens the list simply isn't here yet: nothing says it's gone.
                if app.goalNeedsAList {
                    chooseAList
                        .pageMargins()
                        .padding(.top, 12)
                }
                Spacer(minLength: 0)
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .onChange(of: kind) { app.setMemo(Self.kindMemo, kind?.rawValue) }
        .deleteListDialog(app: app, listID: goal.list ?? "", name: deleteName, isPresented: $confirmsDelete)
    }

    /// Only a list of your own can be deleted, so the name comes from your lists.
    private var deleteName: String {
        confirmsDelete ? app.progress.myLists.first { $0.id == goal.list }?.name ?? "this list" : ""
    }

    // MARK: Top row

    /// Beside Back, right to left as on other pages: the list's own More menu, Change goal, Clear goal. No Pin: the sidebar shows the goal as its tile.
    @ViewBuilder private var actions: some View {
        Button("Clear goal") { app.askToClearGoal() }
            .buttonStyle(.opengrind(.ghost, .small))
            .disabled(app.progressIsReadOnly)
        Button("Change goal") { app.listSheet = .setGoal(list: goal.list) }
            .buttonStyle(.opengrind(.secondary, .small))
            .disabled(app.progressIsReadOnly)
        if let list = app.goalList { ListMoreMenu(app: app, list: list, confirmsDelete: $confirmsDelete) }
    }

    // MARK: Without a list

    /// A goal whose list is gone: a calm way to choose another.
    private var chooseAList: some View {
        VStack(alignment: .leading, spacing: 6) {
            Text("Choose a list for this goal").font(.ui(15, .semibold)).foregroundStyle(Palette.label)
            if let id = goal.list, app.list(id) == nil {
                Text("The list for this goal is gone.")
                    .font(.ui(13)).foregroundStyle(Palette.warning)
            }
            Text("A goal is one list: a curated list or one you made. Its questions and your progress show here.")
                .font(.ui(13)).foregroundStyle(Palette.label2)
                .frame(maxWidth: 520, alignment: .leading)
                .fixedSize(horizontal: false, vertical: true)
            Button("Choose a list") { app.askForGoalList() }
                .buttonStyle(.opengrind(.primary, .medium))
                .disabled(app.progressIsReadOnly)
                .padding(.top, 10)
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .card(padding: 22, radius: 12)
        .frame(maxWidth: 640, alignment: .leading)
    }
}

/// The top of the Goal page: the goal's name, company and days left, how far along it is, and a tile for each kind of work when there is more
/// than one. The goal's list draws it where a list's own page has its header, above the filter bar and beside an open card, so a card's panel
/// starts at the top row as it does beside every list. Its own view, so a hover or a tile redraws it and not the rows.
struct GoalHeading: View {
    @Bindable var app: AppModel
    let goal: LocalProgress.Goal
    /// The tile chosen; nil is All.
    let chosen: WorkKind?
    var choose: (WorkKind?) -> Void = { _ in }
    /// The whole page's width, which an open card doesn't change: the tiles keep their rows when it opens. 0 where there is no list.
    @Environment(\.listPageWidth) private var pageWidth
    /// The goal's role in the company's own words, read when the goal changes.
    @State private var roleName: String?
    @State private var linkHovered = false
    /// The width the tiles have now, narrower beside an open card.
    @State private var width: CGFloat = 0

    /// Its room above and below, the same with a list and without one.
    static let top: CGFloat = 6
    static let bottom: CGFloat = 12

    /// The tally to draw tiles for: none for one kind of work, whose tile would be the header's number again.
    static func tiled(_ tally: WorkTally?) -> WorkTally? { tally.flatMap { HomeProgress.showsKindTiles($0) ? $0 : nil } }

    var body: some View {
        let tally = app.goalTally
        VStack(alignment: .leading, spacing: 0) {
            header(tally)
            if let tiled = Self.tiled(tally) { tiles(tiled) }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
    }

    // MARK: Header

    /// The name has a line to itself, so a long one gives up its end and nothing else moves. How far along has its own place.
    private func header(_ tally: WorkTally?) -> some View {
        let name = app.goalName(goal)
        let listName = app.goalList.map(app.shortName(of:))
        return HStack(alignment: .center, spacing: 20) {
            VStack(alignment: .leading, spacing: 6) {
                HStack(spacing: 10) {
                    SectionLabel("Your goal", color: Palette.accentText)
                    // What the goal is worked through, when its own name doesn't say.
                    if let listName, listName != name {
                        Text(listName).font(.ui(12)).foregroundStyle(Palette.label3).lineLimit(1).help(listName)
                    }
                }
                Text(name).display(26, .bold).foregroundStyle(Palette.label).lineLimit(1).truncationMode(.tail).help(name)
                if goal.company != nil || goal.date != nil {
                    HStack(spacing: 14) {
                        if let company = goal.company { companyLink(company) }
                        if let date = goal.date {
                            Text(GoalDays.left(until: date)).font(.ui(13)).foregroundStyle(Palette.label2).fixedSize()
                        }
                    }
                }
            }
            .layoutPriority(1)
            Spacer(minLength: 16)
            if let tally, tally.total > 0 {
                ProgressSummary(done: tally.done, total: tally.total)
            }
        }
    }

    /// Opens the goal's company at its role and level, on What to expect. A goal with no company has none.
    private func companyLink(_ company: String) -> some View {
        let words = HomeProgress.companyLink(role: roleName, company: app.companyName(company))
        return Button { app.openCompany(company, tab: .expect, family: goal.family, band: goal.band) } label: {
            HStack(spacing: 4) {
                Text(words).lineLimit(1).truncationMode(.tail)
                Image(systemName: "chevron.right").font(.ui(9, .bold))
            }
            .font(.ui(12.5))
            .foregroundStyle(linkHovered ? Palette.accentText : Palette.label2)
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { linkHovered = $0 }
        .help("Open \(app.companyName(company)) at this role and level")
        .accessibilityLabel(words)
        .task(id: goal) {
            roleName = goal.family.flatMap { family in app.repo?.ladder(company: company).first { $0.family.id == family }?.family.name }
        }
    }

    // MARK: Tiles

    /// As many to a row as the page has room for with no card open, so opening one moves no row of tiles and no question under them. Beside a card
    /// the same rows are narrower, and the tiles take their short shape, which is as tall as the long one.
    private func tiles(_ tally: WorkTally) -> some View {
        let count = tally.kinds.count + 1
        let page = pageWidth > 0 ? pageWidth - 2 * Metrics.pageMargin : width
        let columns = HomeProgress.tileColumns(tiles: count, width: page)
        let compact = HomeProgress.tilesAreCompact(columns: columns, width: width)
        // Not a lazy grid: this heading is a view of the list page's lazy stack, where a lazy grid can draw nothing.
        return ColumnGrid(columns: .fixed(columns), spacing: 10, rowSpacing: 10, alignment: .top) {
            KindTile(title: "All", count: nil, selected: chosen == nil, compact: compact) { choose(nil) }
            ForEach(tally.kinds) { part in
                KindTile(title: part.kind.title, count: (part.done, part.total), selected: chosen == part.kind, compact: compact) { choose(part.kind) }
            }
        }
        .padding(.top, 16)
    }
}

/// A list's More menu, the same on its own page and on the Goal page, so the two can't drift.
struct ListMoreMenu: View {
    @Bindable var app: AppModel
    let list: ListView
    @Binding var confirmsDelete: Bool

    var body: some View {
        Menu {
            Button("Duplicate…") { app.listSheet = .duplicate(list.id) }
                .disabled(app.progressIsReadOnly)
            Button("Combine with other lists…") { app.listSheet = .combine(with: list.id) }
                .disabled(app.progressIsReadOnly)
            if list.isMine {
                Button("Add more lists…") { app.listSheet = .addTo(list.id) }
                    .disabled(app.progressIsReadOnly)
                Divider()
                Button("Rename…") { app.listSheet = .rename(list.id) }
                    .disabled(app.progressIsReadOnly)
                Button("Delete…", role: .destructive) { confirmsDelete = true }
                    .disabled(app.progressIsReadOnly)
            }
        } label: {
            Image(systemName: "ellipsis").font(.ui(12, .bold)).foregroundStyle(Palette.label2)
                .frame(width: 26, height: 26).contentShape(Rectangle())
        }
        .menuStyle(.button)
        .buttonStyle(.plain)
        .menuIndicator(.hidden)
        .fixedSize()
        .help("More")
        .accessibilityLabel("More")
    }
}

/// One kind of work in the goal: how many are done and a thin bar. Compact, the count goes under the name. All has no count, because the header
/// just above it has that number: it is only the way back from a filter, the same size as the others. A company's Questions tab has the same tiles.
struct KindTile: View {
    let title: String
    let count: (done: Int, total: Int)?
    let selected: Bool
    let compact: Bool
    let choose: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        Button(action: choose) {
            face(done: count?.done ?? 0, total: count?.total ?? 0)
                .opacity(count == nil ? 0 : 1)
                .overlay(alignment: .leading) {
                    if count == nil { Text(title).font(.ui(compact ? 13 : 14, .semibold)).foregroundStyle(Palette.label) }
                }
                .padding(.horizontal, compact ? 12 : 14)
                .padding(.top, 11).padding(.bottom, 12)
                .background(selected ? Palette.accentTint : hovering ? Palette.raised2 : Palette.raised, in: shape)
                .overlay(shape.strokeBorder(selected ? Palette.accentRing : Palette.line, lineWidth: 1))
                .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(count.map { "\(title), \($0.done) of \($0.total) done" } ?? title)
        .accessibilityAddTraits(selected ? [.isButton, .isSelected] : .isButton)
    }

    private func face(done: Int, total: Int) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            ZStack(alignment: .leading) {
                // Both shapes take the taller one's height, so a tile changing shape beside an open card moves nothing under it.
                Group {
                    short(done: done, total: total)
                    long(done: done, total: total)
                }
                .fixedSize()
                .frame(width: 0)
                .hidden()
                .accessibilityHidden(true)
                if compact { short(done: done, total: total) } else { long(done: done, total: total) }
            }
            ZStack(alignment: .leading) {
                GeometryReader { proxy in
                    Capsule().fill(Palette.fillStrong)
                    Capsule().fill(Palette.accent).frame(width: proxy.size.width * HomeProgress.fraction(done, of: total))
                }
            }
            .frame(height: 3)
            .padding(.top, 8)
        }
    }

    /// The name over the count, for a narrow tile.
    private func short(done: Int, total: Int) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(title).font(.ui(13, .semibold)).foregroundStyle(Palette.label).lineLimit(1).minimumScaleFactor(0.85).help(title)
            Text("\(Text(done.formatted()).fontWeight(.semibold).foregroundStyle(Palette.label)) of \(total.formatted())")
                .font(.ui(12.5)).monospacedDigit().foregroundStyle(Palette.label2).lineLimit(1).padding(.top, 2)
        }
    }

    /// The name and the count on one line.
    private func long(done: Int, total: Int) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            Text(title).font(.ui(14, .semibold)).foregroundStyle(Palette.label).lineLimit(1).minimumScaleFactor(0.85).help(title)
            Spacer(minLength: 2)
            HStack(alignment: .firstTextBaseline, spacing: 0) {
                Text(done.formatted()).font(.ui(20, .bold)).tracking(-0.4).foregroundStyle(Palette.label)
                Text(" of \(total.formatted())").font(.ui(13)).foregroundStyle(Palette.label2)
            }
            .monospacedDigit().fixedSize()
        }
    }
}
