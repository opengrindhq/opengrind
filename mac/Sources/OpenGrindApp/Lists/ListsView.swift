import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// The Lists page: a card for each list that is yours or that we pick for your rounds, then every curated list by round, one line each.
struct ListsView: View {
    @Bindable var app: AppModel
    /// Read when the page appears and when what it is made from changes, never on a plain redraw.
    @State private var data = ListsPageData()
    @State private var width: CGFloat = 1000

    nonisolated static let allCardsMemo = "allCards"
    nonisolated static let foldedMemo = "alsoOpen"

    var body: some View { ScrollViewReader { page($0) } }

    @ViewBuilder private func page(_ proxy: ScrollViewProxy) -> some View {
        let cards = shelf
        let showsAll = app.drawnMemo[Self.allCardsMemo] == "1"
        let shown = showsAll ? cards : Array(cards.prefix(HomeFile.cardsShown))
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                HStack(alignment: .center) {
                    ScreenTitle(title: "Lists")
                    Spacer()
                    newListButton
                }
                PreparingLine(app: app).padding(.top, 5)
                if !cards.isEmpty {
                    HomeHeading("For you", Self.line(cards)) {
                        if cards.count > HomeFile.cardsShown {
                            HomeLink(showsAll ? "Show fewer" : "See all \(cards.count.formatted())") { app.setMemo(Self.allCardsMemo, showsAll ? nil : "1") }
                        }
                    }
                    .padding(.top, 25)
                    self.cards(shown).padding(.top, 12)
                }
                VStack(alignment: .leading, spacing: 0) {
                    ForEach(data.open) { group($0) }
                    also(proxy)
                }
                .padding(.top, 26)
            }
            .pageMargins()
            .padding(.top, Metrics.pageTop)
            .pageTopAsTitleBar()
            .padding(.bottom, Metrics.pageMargin)
            .onGeometryChange(for: CGFloat.self) { $0.size.width - 2 * Metrics.pageMargin } action: { width = $0 }
        }
        .scrollBounceBehavior(.basedOnSize)
        .keepsScrollPlace(app, key: "scrollY.lists")
        .onAppear { read() }
        .onChange(of: app.catalogRevision) { read() }
        .onChange(of: app.settings.preparing) { read() }
    }

    private func read() { data = ListsPageData.read(app) }

    private var newListButton: some View {
        Button { app.listSheet = .combine() } label: { PlusLabel(title: "New list") }
            .buttonStyle(.opengrind(.secondary, .page))
            .disabled(app.progressIsReadOnly)
    }

    // MARK: Cards

    /// The cards, from lists that are there: a goal, a pin or a pick can name one that has gone.
    private var shelf: [HomeFile.Card] {
        HomeFile.shelf(goal: app.goalList?.id, pinned: app.progress.pinnedLists.filter { app.list($0) != nil },
                       mine: app.progress.myLists.map(\.id), picks: data.picks)
    }

    static func line(_ cards: [HomeFile.Card]) -> String {
        let hasPicks = cards.contains { $0.kind == .pick }, hasOwn = cards.contains { $0.kind != .pick && $0.kind != .goal }
        guard cards.contains(where: { $0.kind == .goal }) else {
            return !hasOwn ? "One list for each of your rounds" : hasPicks ? "Your lists first, then our picks for your rounds" : "Pinned lists first, then lists you made"
        }
        guard hasPicks else { return "Your goal first, then pinned lists, then lists you made" }
        return hasOwn ? "Your goal first, then your lists and our picks" : "Your goal first, then our picks for your rounds"
    }

    /// How many cards stand side by side.
    static func cardColumns(width: CGFloat) -> Int { width < 720 ? 2 : 3 }

    /// Rows of equal cards, not a grid: every card in a row is as tall as its tallest.
    private func cards(_ cards: [HomeFile.Card]) -> some View {
        let columns = Self.cardColumns(width: width)
        return VStack(spacing: 14) {
            ForEach(Array(stride(from: 0, to: cards.count, by: columns)), id: \.self) { start in
                EqualColumns(count: columns, spacing: 14) {
                    ForEach(cards[start..<min(start + columns, cards.count)]) { card in
                        if let list = app.list(card.id) { ListCard(app: app, list: list, kind: card.kind, rounds: data.rounds) }
                    }
                }
            }
        }
    }

    // MARK: Every list

    private func group(_ group: HomeFile.Group) -> some View {
        HStack(alignment: .top, spacing: 0) {
            Text(group.name).font(.ui(13, .semibold)).tracking(-0.17).foregroundStyle(Palette.label).lineLimit(2)
                .padding(.top, 16)
                .frame(width: 146, alignment: .leading)
                .accessibilityAddTraits(.isHeader)
            rows(group.lists)
        }
        .padding(.vertical, 6.5)
        .overlay(alignment: .top) { Hairline() }
    }

    private func rows(_ lists: [String]) -> some View {
        ColumnGrid(columns: .adaptive(minimum: 212), spacing: 4, rowSpacing: 0) {
            ForEach(lists.compactMap(app.list)) { list in
                ListRingRow(app: app, list: list, inset: 8, marks: true)
                    .contextMenu { ListActions(app: app, list: list) }
            }
        }
    }

    /// The groups that stay folded, and the lists of the one that was asked for, under the line that opens it.
    @ViewBuilder private func also(_ proxy: ScrollViewProxy) -> some View {
        if !data.folded.isEmpty {
            let open = data.folded.first { $0.rounds.first == app.drawnMemo[Self.foldedMemo] }
            VStack(alignment: .leading, spacing: 10) {
                AlsoHere(rounds: data.folded.compactMap { $0.rounds.first.flatMap(HomeFile.shared.round) }, open: open?.rounds.first) { round in
                    app.setMemo(Self.foldedMemo, round.id == open?.rounds.first ? nil : round.id)
                    // They open at the page's end, under the window's edge: the page goes down to them.
                    DispatchQueue.main.async { proxy.scrollTo(Self.foldedMemo) }
                }
                if let open { rows(open.lists).padding(.horizontal, -8) }
            }
            .padding(.top, 18)
            .frame(maxWidth: .infinity, alignment: .leading)
            .overlay(alignment: .top) { Hairline() }
            .id(Self.foldedMemo)
        }
    }
}

/// A page button's words after a plus in the accent.
struct PlusLabel: View {
    let title: String

    var body: some View {
        HStack(spacing: 7) {
            Image(systemName: "plus").font(.ui(11.5, .bold)).foregroundStyle(Palette.accentText)
            Text(title)
        }
    }
}

/// What the Lists page is made from, read once.
struct ListsPageData {
    /// Each question's round, for what a list of yours says it holds.
    var rounds: [String: String] = [:]
    var picks: [String] = []
    var open: [HomeFile.Group] = []
    var folded: [HomeFile.Group] = []

    @MainActor
    static func read(_ app: AppModel) -> ListsPageData {
        let file = HomeFile.shared
        let tabs = file.tabs(for: app.settings.preparing)
        let curated = app.allLists.filter { !$0.isMine }
        let byID = Dictionary(curated.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        let groups = file.groups(of: curated.map { ($0.id, app.category(of: $0)) }, for: tabs) { list, other in
            guard let a = byID[list], let b = byID[other] else { return false }
            return Set(a.items.map(\.id)) == Set(b.items.map(\.id))
        }
        return ListsPageData(rounds: app.repo?.questionRounds() ?? [:], picks: file.picks(for: tabs).filter { byID[$0] != nil },
                             open: groups.open, folded: groups.folded)
    }
}

/// A list at the top of the page: whose it is, its name, what it holds and how far along it is. The whole card opens it.
struct ListCard: View {
    @Bindable var app: AppModel
    let list: ListView
    let kind: HomeFile.CardKind
    /// Each question's round.
    let rounds: [String: String]
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
        let tally = app.tally(of: list)
        let marks = app.squares(of: list)
        Button { app.open(.list(list.id)) } label: {
            VStack(alignment: .leading, spacing: 0) {
                heading
                Text(name).font(.ui(19, .semibold)).tracking(-0.49).foregroundStyle(Palette.label).lineLimit(2).help(name).padding(.top, 4)
                Text(line).font(.ui(13)).foregroundStyle(Palette.label2).lineLimit(2).padding(.top, 3.5)
                Spacer(minLength: 16)
                ListSquares(marks: marks, grid: Self.grid(count: marks.count))
                HStack {
                    Text(Format.count(tally.total, "question")).foregroundStyle(Palette.label2)
                    Spacer(minLength: 8)
                    if let words = HomeProgress.doneWords(tally.done) { Text(words).fontWeight(.semibold).foregroundStyle(Palette.positive) }
                }
                .font(.ui(12.5)).monospacedDigit()
                .padding(.top, 13)
            }
            .multilineTextAlignment(.leading)
            .padding(.init(top: 16, leading: 18, bottom: 15, trailing: 18))
            .frame(maxWidth: .infinity, minHeight: 171, maxHeight: .infinity, alignment: .topLeading)
            .background {
                shape.fill(kind == .goal ? Palette.panel : Palette.card).shadow(color: Palette.panelShadow, radius: 1, y: 1)
                if kind == .goal { shape.fill(Palette.accentTint) }
            }
            .overlay(shape.strokeBorder(kind == .goal || hovering ? Palette.accentRing : Palette.line2, lineWidth: 1))
            .overlay { if hovering { RoundedRectangle(cornerRadius: 17, style: .continuous).strokeBorder(Palette.accentTint, lineWidth: 3).padding(-3) } }
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .contextMenu { ListActions(app: app, list: list) }
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(spoken(tally))
        .accessibilityAddTraits(.isButton)
    }

    /// Small squares for a long list, larger ones for a short one, and never more than five lines.
    static func grid(count: Int) -> SquareGrid { SquareGrid(size: count <= 50 ? 13 : 9, gap: 3, maxLines: 5) }

    private var heading: some View {
        HStack(spacing: 6) {
            switch kind {
            case .goal:
                Image(systemName: "flag.fill").font(.ui(10.5)).foregroundStyle(Palette.accentText)
                Text("Your goal").fontWeight(.semibold).foregroundStyle(Palette.accentText)
                Spacer(minLength: 8)
                if let daysLeft { Text(daysLeft).monospacedDigit().foregroundStyle(Palette.label2) }
            case .pinned:
                Image(systemName: "pin.fill").font(.ui(10.5)).foregroundStyle(Palette.label3)
                Text(whose).foregroundStyle(Palette.label2)
            case .mine, .pick:
                Text(whose).foregroundStyle(Palette.label2)
            }
        }
        .font(.ui(12.5, .medium))
        .lineLimit(1)
        .frame(height: 17)
    }

    private var daysLeft: String? { app.progress.goal?.date.map { GoalDays.left(until: $0) } }
    private var name: String { kind == .goal ? app.progress.goal.map(app.goalName) ?? app.shortName(of: list) : app.shortName(of: list) }
    private var whose: String { list.isMine ? "Your list" : app.roundWords(of: list, rounds: rounds) }

    private var line: String {
        guard list.isMine else { return HomeFile.shared.lists[list.id]?.card ?? list.list.description }
        let words = app.roundWords(of: list, rounds: rounds)
        return words.isEmpty ? "Nothing in it yet" : words
    }

    private func spoken(_ tally: WorkTally) -> String {
        let mark = switch kind {
        case .goal: ["Your goal", daysLeft].compactMap(\.self).joined(separator: ", ")
        case .pinned: "Pinned, " + whose
        case .mine, .pick: whose
        }
        let count = Format.count(tally.total, "question")
        return ([name, mark, line, count] + [HomeProgress.doneWords(tally.done)].compactMap(\.self)).joined(separator: ". ")
    }
}

/// A list's right-click menu on the Lists page: what its row in the sidebar offers.
struct ListActions: View {
    @Bindable var app: AppModel
    let list: ListView

    var body: some View {
        if let goal = app.progress.goal, goal.list == list.id {
            GoalActions(app: app, goal: goal)
        } else {
            Button("Open") { app.open(.list(list.id)) }
            Button(app.isPinned(list: list.id) ? "Unpin" : "Pin to the sidebar") { app.togglePin(list.id) }
                .disabled(app.progressIsReadOnly)
        }
        if list.isMine {
            Divider()
            Button("Rename…") { app.listSheet = .rename(list.id) }
                .disabled(app.progressIsReadOnly)
        }
    }
}
