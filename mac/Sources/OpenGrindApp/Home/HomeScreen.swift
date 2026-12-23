import OpenGrindSession
import SwiftUI

/// Home, for someone with no goal yet: questions to pick from. A tab for each round they are preparing for, ten of its questions, its
/// short lists beside them, and a way to look up a company. With a goal there is no Home: the goal's tile takes its place in the sidebar.
struct HomeScreen: View {
    @Bindable var app: AppModel
    /// Read when Home appears, when another tab is chosen and when the catalog changes, never on a plain redraw: a question finished
    /// elsewhere today keeps its row, so nothing moves under the pointer.
    @State private var data = HomeData()
    @State private var width: CGFloat = 1000

    /// The tab that is open, in the page's memo. Drawn from `drawnMemo`, which sees a click.
    nonisolated static let roundMemo = "round"

    var body: some View {
        let rounds = HomeFile.shared.tabs(for: app.settings.preparing)
        let round = rounds.first { $0.id == app.drawnMemo[Self.roundMemo] } ?? rounds[0]
        let layout = HomeLayout(width: width)
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                ScreenTitle(title: "Pick a question")
                PreparingLine(app: app).padding(.top, 6)
                notices
                RoundTabs(tabs: rounds.map { RoundTab(id: $0.id, title: $0.name) }, selected: round.id, choose: choose) {
                    Button { app.openRandomQuestion(of: round) } label: { RandomLabel(title: "Random question") }
                        .buttonStyle(.opengrind(.secondary, .page))
                        .disabled(data.round != round.id || data.rows.isEmpty)
                        .help("Any question of this round you haven't done")
                }
                .padding(.top, 18)
                Group {
                    if layout.isStacked {
                        VStack(alignment: .leading, spacing: 34) {
                            questions(round, companyWidth: layout.companyWidth)
                            HStack(alignment: .top, spacing: 40) {
                                shortLists(round).frame(maxWidth: .infinity, alignment: .topLeading)
                                InterviewComing(app: app).frame(maxWidth: .infinity, alignment: .topLeading)
                            }
                        }
                    } else {
                        HStack(alignment: .top, spacing: layout.gap) {
                            questions(round, companyWidth: layout.companyWidth).frame(maxWidth: .infinity, alignment: .topLeading)
                            VStack(alignment: .leading, spacing: 34) {
                                shortLists(round)
                                InterviewComing(app: app)
                            }
                            .frame(width: layout.rail)
                        }
                    }
                }
                .padding(.top, 26)
                AlsoHere(rounds: HomeFile.shared.alsoHere(besides: rounds)) { app.explore($0) }
                    .padding(.top, 26)
            }
            .pageMargins()
            .padding(.top, Metrics.pageTop)
            .pageTopAsTitleBar()
            .padding(.bottom, Metrics.pageMargin)
            .onGeometryChange(for: CGFloat.self) { $0.size.width - 2 * Metrics.pageMargin } action: { width = $0 }
        }
        .scrollBounceBehavior(.basedOnSize)
        .keepsScrollPlace(app, key: "scrollY.home")
        .onAppear { read(round) }
        .onChange(of: round.id) { read(round) }
        .onChange(of: app.catalogRevision) { read(round) }
        .onChange(of: app.catalogWait) { read(round) }
        .onChange(of: app.progress.myPosts) { read(round) }
    }

    private func read(_ round: HomeFile.Round) { data = HomeData.read(app, round: round) }

    private func choose(_ id: String) { app.setMemo(Self.roundMemo, id) }

    // MARK: Ten questions

    @ViewBuilder private func questions(_ round: HomeFile.Round, companyWidth: CGFloat) -> some View {
        let ready = data.round == round.id && data.isRead
        VStack(alignment: .leading, spacing: 8) {
            HomeHeading(round.heading, ready ? round.line : "Getting the questions ready") {
                if ready, data.total > data.rows.count {
                    HomeLink("See all \(data.total.formatted())") { app.explore(round) }
                        .accessibilityLabel("See all \(data.total.formatted()) \(HomeFile.inSentence(round.name)) questions")
                }
            }
            if ready, data.rows.isEmpty {
                NoQuestionsYet()
            } else {
                // As long as the ten rows that are coming, so the lists and the line under them never move.
                VStack(spacing: 0) {
                    if ready {
                        ForEach(data.rows) { row in
                            HomeQuestionRow(app: app, row: row, companyWidth: companyWidth, isFirst: row.id == data.rows.first?.id)
                        }
                    } else {
                        ForEach(0..<10, id: \.self) { HomeRowPlaceholder(index: $0, companyWidth: companyWidth) }
                    }
                }
                .padding(.horizontal, -HomeQuestionRow.inset)
            }
        }
    }

    // MARK: Beside them

    private func shortLists(_ round: HomeFile.Round) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            HomeHeading("Short lists") { if data.isRead { HomeLink("All lists") { app.show(.lists) } } }
            VStack(spacing: 0) {
                if data.isRead {
                    ForEach(round.lists.compactMap(app.list)) { ListRingRow(app: app, list: $0) }
                } else {
                    ForEach(round.lists, id: \.self) { _ in ListRingPlaceholder() }
                }
            }
            .padding(.horizontal, -10)
        }
    }

    /// A post of yours that others can't see yet: said at the top of Home.
    @ViewBuilder private var notices: some View {
        if !data.pendingPosts.isEmpty {
            VStack(spacing: 8) {
                ForEach(data.pendingPosts) { post in
                    NoticeBar(tone: .quiet, text: post.text) {
                        Button("Open the feed") { app.show(.feed) }
                            .buttonStyle(.opengrind(.secondary, .small))
                    }
                }
            }
            .padding(.top, 14)
        }
    }
}

/// How Home's columns share the page. Pure, so it is tested without a window.
struct HomeLayout: Equatable {
    /// The lists and the company box go under the questions, side by side: beside them the questions' names would be cut.
    let isStacked: Bool
    let rail: CGFloat
    let gap: CGFloat
    /// The room for the companies on a question's row. The name has the rest.
    let companyWidth: CGFloat

    init(width: CGFloat) {
        isStacked = width < 960
        let isWide = width > 1500
        rail = isWide ? 340 : 328
        gap = isWide ? 84 : 56
        let row = isStacked ? width : width - rail - gap
        companyWidth = isWide ? 330 : min(236, (row * 0.34).rounded())
    }
}

/// A question on Home: whether you've done it, its name, who asks it and how hard it is. The whole row opens it.
struct HomeQuestionRow: View {
    static let inset: CGFloat = 12
    @Bindable var app: AppModel
    let row: CatalogRepository.ExploreRow
    let companyWidth: CGFloat
    let isFirst: Bool
    @State private var hovering = false

    /// As many whole names as there is room for: none is cut in the middle.
    static func companies(_ names: String, room: CGFloat) -> String {
        ExploreLayout.wholeNames(names, room: room) { DropdownMetrics.textWidth($0, size: 13) }
    }

    var body: some View {
        let done = app.isDone(row.id)
        let status: QuestionStatus = app.status(of: row.id).isSolved || !done ? app.status(of: row.id) : .solved
        Button { app.openQuestion(row.id) } label: {
            HStack(spacing: 14) {
                StatusGlyph(status: status, size: 18).frame(width: 20, alignment: .leading)
                Text(row.title)
                    .font(.ui(14.5, done ? .medium : .semibold)).tracking(-0.17)
                    .foregroundStyle(done ? Palette.label3 : Palette.label)
                    .lineLimit(1)
                    .frame(maxWidth: .infinity, alignment: .leading)
                Text(Self.companies(row.companies, room: companyWidth)).font(.ui(13)).foregroundStyle(Palette.label2)
                    .lineLimit(1)
                    .frame(width: companyWidth, alignment: .leading)
                DifficultyPill(level: row.level).frame(width: 70, alignment: .leading)
            }
            .padding(.horizontal, Self.inset)
            .frame(height: 52)
            .background(hovering ? Palette.raised : .clear, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            .overlay(alignment: .top) {
                if !isFirst { Hairline().padding(.leading, 46).padding(.trailing, Self.inset).opacity(hovering ? 0 : 1) }
            }
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel([row.title, status.title, ExploreText.level(row.level), row.companies.isEmpty ? "" : "asked at \(row.companies)"]
            .filter { !$0.isEmpty }.joined(separator: ", "))
        .accessibilityAddTraits(.isButton)
        .contextMenu {
            if let entry = app.entry(row.id) {
                QuestionContextMenu(app: app, id: row.id, entry: entry, open: { app.openQuestion(row.id) }, beforeSession: { app.openQuestion(row.id) })
            }
        }
    }
}

/// A row that is coming, the size of the one it stands for.
private struct HomeRowPlaceholder: View {
    let index: Int
    let companyWidth: CGFloat
    private static let names: [CGFloat] = [140, 86, 72, 132, 150, 118, 296, 104, 156, 146]

    var body: some View {
        HStack(spacing: 14) {
            Circle().strokeBorder(Palette.glyph3, lineWidth: 1.5).frame(width: 18, height: 18).frame(width: 20, alignment: .leading)
            PlaceholderBar(width: Self.names[index % Self.names.count], height: 11).frame(maxWidth: .infinity, alignment: .leading)
            PlaceholderBar(width: min(companyWidth, 150 + CGFloat((index * 23) % 60)), height: 11).frame(width: companyWidth, alignment: .leading)
            PlaceholderBar(width: 56, height: 20).frame(width: 70, alignment: .leading)
        }
        .padding(.horizontal, HomeQuestionRow.inset)
        .frame(height: 52)
        .overlay(alignment: .top) { if index > 0 { Hairline().padding(.leading, 46).padding(.trailing, HomeQuestionRow.inset) } }
        .accessibilityHidden(true)
    }
}

private struct ListRingPlaceholder: View {
    var body: some View {
        HStack(spacing: 13) {
            Circle().inset(by: 2).stroke(ListRing.track, lineWidth: 2.6).frame(width: 34, height: 34)
            VStack(alignment: .leading, spacing: 8) {
                PlaceholderBar(width: 112, height: 11)
                PlaceholderBar(width: 146, height: 9)
            }
            Spacer(minLength: 0)
        }
        .padding(.horizontal, 10)
        .frame(height: 51)
        .accessibilityHidden(true)
    }
}

private struct PlaceholderBar: View {
    let width: CGFloat
    let height: CGFloat
    var body: some View { Capsule().fill(Palette.raised2).frame(width: width, height: height) }
}

/// A part's heading, one line beside it, and at the end of the row where it leads.
struct HomeHeading<Trailing: View>: View {
    let title: String
    let line: String?
    @ViewBuilder var trailing: Trailing

    init(_ title: String, _ line: String? = nil, @ViewBuilder trailing: () -> Trailing = { EmptyView() }) {
        self.title = title
        self.line = line
        self.trailing = trailing()
    }

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 10) {
            Text(title).font(.ui(17, .semibold)).tracking(-0.37).foregroundStyle(Palette.label).fixedSize()
                .accessibilityAddTraits(.isHeader)
            if let line { Text(line).font(.ui(13)).foregroundStyle(Palette.label2).lineLimit(1) }
            Spacer(minLength: 0)
            trailing
        }
        .frame(height: 24)
    }
}

/// A few words that lead somewhere.
struct HomeLink: View {
    let title: String
    let action: () -> Void

    init(_ title: String, action: @escaping () -> Void) {
        self.title = title
        self.action = action
    }

    var body: some View {
        Button(action: action) {
            Text(title).font(.ui(13, .medium)).foregroundStyle(Palette.accentText).monospacedDigit().fixedSize().contentShape(Rectangle())
        }
        .buttonStyle(.plain)
    }
}

/// A Random button's words: the crossed arrows in the accent, then what it picks.
struct RandomLabel: View {
    let title: String

    var body: some View {
        HStack(spacing: 7) {
            Image(systemName: "shuffle").font(.ui(12, .medium)).foregroundStyle(Palette.accentText)
            Text(title)
        }
    }
}

/// A page's last line: the kinds of round it has no place for, in quiet words. `open` is the one shown under the line, on Lists.
struct AlsoHere: View {
    let rounds: [HomeFile.Round]
    var open: String?
    let choose: (HomeFile.Round) -> Void

    var body: some View {
        if !rounds.isEmpty {
            HStack(spacing: 0) {
                Text("Also here").foregroundStyle(Palette.label3).padding(.trailing, 12)
                ForEach(rounds) { round in
                    if round.id != rounds.first?.id { Text("·").foregroundStyle(Palette.glyph3).padding(.horizontal, 9).accessibilityHidden(true) }
                    Word(title: round.name, isOn: round.id == open) { choose(round) }
                }
            }
            .font(.ui(13))
            .lineLimit(1)
        }
    }

    private struct Word: View {
        let title: String
        let isOn: Bool
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            Button(action: action) {
                Text(title).fontWeight(.medium).foregroundStyle(isOn || hovering ? Palette.label : Palette.label2).contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
            .accessibilityAddTraits(isOn ? .isSelected : [])
        }
    }
}

/// What a tab of Home shows, read once.
struct HomeData {
    /// The round the rows are for.
    var round: String?
    var rows: [CatalogRepository.ExploreRow] = []
    /// How many questions the round has.
    var total = 0
    /// Read with the catalog open, so no rows means the catalog has none, not that it isn't here yet.
    var isRead = false
    var pendingPosts: [PendingPost] = []

    /// A post of yours that others can't see yet, and why. Two about one company read the same,
    /// so each is known by its post.
    struct PendingPost: Identifiable, Equatable {
        var id: Int
        var text: String
    }

    @MainActor
    static func read(_ app: AppModel, round: HomeFile.Round) -> HomeData {
        _ = app.catalogRevision
        var data = HomeData()
        data.round = round.id
        data.pendingPosts = app.progress.myPosts.filter { $0.status == "held" || $0.status == "unsent" }.prefix(2).map { post in
            let company = app.companyName(post.experience.company)
            return PendingPost(id: post.experience.id, text: post.status == "held"
                ? "Your post about \(company) is being checked. Only you can see it until then."
                : "Your post about \(company) is saved on this Mac and sends when OpenGrind can be reached.")
        }
        guard app.catalogWait == nil else { return data }
        data.isRead = true
        guard let repo = app.repo else { return data }
        data.rows = repo.homeRows(of: round, done: app.workFacts.done)
        data.total = repo.questionCount(of: round)
        return data
    }
}
