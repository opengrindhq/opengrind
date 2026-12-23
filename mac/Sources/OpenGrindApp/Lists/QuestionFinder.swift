import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// What the finder on a list of yours has found. The page keeps it: an empty list's page and a full one draw the finder in different
/// places, and the first question added must leave what was typed and found as it was.
@MainActor @Observable
final class QuestionFinder {
    var text = ""
    private(set) var rows: [CatalogRepository.ExploreRow] = []
    /// The rows are what was asked lately, since nothing is typed.
    private(set) var isLately = true
    /// What the rows are for; nil before the first reading.
    private(set) var asked: Asked?
    var hasRead: Bool { asked != nil }

    struct Asked: Equatable {
        var words: String
        var catalog: Int
    }

    var words: String { text.trimmingCharacters(in: .whitespacesAndNewlines) }

    /// Read when the words or the catalog change, never when a question is added: its row stays and says so.
    func read(_ app: AppModel, list: String, count: Int) {
        guard let repo = app.repo else { return }
        asked = Asked(words: words, catalog: app.catalogRevision)
        isLately = words.isEmpty
        guard !isLately else {
            let items = app.list(list)?.items.map(\.id) ?? []
            let held = Set(items)
            func offers(_ rounds: [HomeFile.Round]) -> [String] { Self.lately(in: rounds, without: held, count: count, of: repo) }
            // Of the list's own rounds, or of yours while it has none.
            let own = offers(RoundTally.of(items, roundOf: app.round(of:), isDone: { _ in false }).compactMap { HomeFile.shared.round($0.round) })
            rows = repo.rows(ids: own.isEmpty ? offers(HomeFile.shared.tabs(for: app.settings.preparing)) : own)
            return
        }
        var query = CatalogRepository.ExploreQuery()
        query.everyCategory = true
        query.search = words
        query.sort = .relevance
        query.limit = count
        rows = repo.exploreRows(rids: repo.exploreIDs(query), for: query)
    }

    /// Questions asked lately, one from each round in turn, so the first round doesn't take every row. A round whose questions nobody has
    /// dated isn't among them.
    private static func lately(in rounds: [HomeFile.Round], without held: Set<String>, count: Int, of repo: CatalogRepository) -> [String] {
        let each = rounds.filter { $0.shows == .lately }.map { Array(repo.leadIDs(of: $0).lazy.filter { !held.contains($0) }.prefix(count)) }
        return taking(count, inTurnFrom: each)
    }

    nonisolated static func taking(_ count: Int, inTurnFrom lists: [[String]]) -> [String] {
        var out: [String] = []
        for place in 0..<(lists.map(\.count).max() ?? 0) {
            for list in lists where place < list.count && !out.contains(list[place]) { out.append(list[place]) }
        }
        return Array(out.prefix(count))
    }
}

/// Finds questions and adds them to a list of yours without leaving it.
struct QuestionFinderView: View {
    @Bindable var app: AppModel
    @Bindable var finder: QuestionFinder
    let listID: String
    /// The page is this list's start: a larger field with no card around it.
    var isFresh = false
    /// How many rows it shows.
    private var count: Int { isFresh ? 8 : 5 }
    let close: () -> Void
    @FocusState private var hasFocus: Bool

    var body: some View {
        let wanted = QuestionFinder.Asked(words: finder.words, catalog: app.catalogRevision)
        let held = Set(app.list(listID)?.items.map(\.id) ?? [])
        VStack(alignment: .leading, spacing: 0) {
            FieldChrome(height: isFresh ? 42 : 38, onPage: true) {
                HStack(spacing: 8) {
                    Image(systemName: "magnifyingglass").font(.ui(12.5)).foregroundStyle(Palette.label3)
                    PromptedField("Find a question to add", text: $finder.text, prompt: "Find a question to add", well: false)
                        .font(.ui(isFresh ? 14 : 13))
                        .accessibilityLabel("Find a question to add")
                        .focused($hasFocus)
                        .onExitCommand(perform: close)
                }
            }
            if finder.hasRead, finder.isLately ? !finder.rows.isEmpty : finder.rows.isEmpty {
                SectionLabel(finder.isLately ? "Asked lately" : "No question matches").padding(.top, 18).padding(.bottom, 4)
            }
            VStack(spacing: 0) {
                ForEach(finder.rows) { row in
                    FinderRow(app: app, row: row, isAdded: held.contains(row.id), hasRule: row.id != finder.rows.first?.id) {
                        app.addToMyList(listID, question: row.id)
                    }
                }
            }
            .padding(.top, finder.isLately ? 0 : 8)
        }
        .modifier(FinderCard(isFresh: isFresh))
        .onAppear { hasFocus = true }
        .task(id: wanted) {
            // Moved to the other page by the first question added: what was found stands.
            guard finder.asked != wanted else { return }
            // A fast typist asks once for a word, not once for each letter.
            if finder.hasRead { try? await Task.sleep(for: .milliseconds(120)) }
            guard !Task.isCancelled else { return }
            finder.read(app, list: listID, count: count)
        }
    }

    private struct FinderCard: ViewModifier {
        let isFresh: Bool

        func body(content: Content) -> some View {
            if isFresh {
                content
            } else {
                let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
                content
                    .padding(.horizontal, 16).padding(.top, 14).padding(.bottom, 8)
                    .background(Palette.raised, in: shape)
                    .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
            }
        }
    }
}

/// A question the finder found, with Add at its end. Once it is in the list it says so, and stays.
private struct FinderRow: View {
    @Bindable var app: AppModel
    let row: CatalogRepository.ExploreRow
    let isAdded: Bool
    let hasRule: Bool
    let add: () -> Void
    @Environment(\.listPageLayout) private var layout

    var body: some View {
        HStack(spacing: 14) {
            Text(row.title).font(.ui(14.5, .semibold)).tracking(-0.17).foregroundStyle(Palette.label).lineLimit(1).help(row.title)
                .frame(maxWidth: .infinity, alignment: .leading)
            if !layout.isShort {
                Text(app.entry(row.id)?.topics.first.map(app.topicName) ?? "").font(.ui(13)).foregroundStyle(Palette.label2).lineLimit(1)
                    .frame(width: 170, alignment: .leading)
            }
            if layout.list >= 480 {
                let room: CGFloat = layout.isShort ? 150 : 180
                Text(HomeQuestionRow.companies(row.companies, room: room)).font(.ui(13)).foregroundStyle(Palette.label2).lineLimit(1)
                    .frame(width: room, alignment: .leading)
            }
            Group {
                if ListDetailView.rowShowsDifficulty(app.workKind(row.id)) { DifficultyPill(level: row.level) } else { Color.clear.frame(height: 1) }
            }
            .frame(width: 70, alignment: .leading)
            Group {
                if isAdded {
                    HStack(spacing: 5) {
                        Image(systemName: "checkmark").font(.ui(10.5, .bold))
                        Text("Added")
                    }
                    .font(.ui(12.5, .semibold)).foregroundStyle(Palette.positive).padding(.trailing, 4)
                    .accessibilityElement(children: .ignore)
                    .accessibilityLabel("\(row.title) added")
                } else {
                    Button { RowClick.onFirst(add) } label: {
                        HStack(spacing: 6) {
                            Image(systemName: "plus").font(.ui(10, .bold)).foregroundStyle(Palette.accentText)
                            Text("Add")
                        }
                    }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .disabled(app.progressIsReadOnly)
                    .accessibilityLabel("Add \(row.title)")
                }
            }
            .frame(width: 76, alignment: .trailing)
        }
        .frame(height: 48)
        .overlay(alignment: .top) { if hasRule { Hairline() } }
    }
}

/// A list of yours with nothing in it yet: its name and the ways to start it.
struct EmptyOwnList: View {
    @Bindable var app: AppModel
    @Bindable var finder: QuestionFinder
    let list: ListView
    let title: String

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(title).display(26, .bold).foregroundStyle(Palette.label).lineLimit(2).help(title).accessibilityAddTraits(.isHeader)
            if app.progress.goal?.list == list.id { ListAbout(app: app, list: list, rounds: []).padding(.top, 6) }
            Text("Your list. Add a few questions to start it, or use Add to list on any question.")
                .font(.ui(14)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true).padding(.top, 6)
            QuestionFinderView(app: app, finder: finder, listID: list.id, isFresh: true) { finder.text = "" }.padding(.top, 24)
            HStack(spacing: 12) {
                Text("Or").foregroundStyle(Palette.label2)
                Button { app.listSheet = .addTo(list.id) } label: {
                    Text("bring in a whole list").fontWeight(.medium).foregroundStyle(Palette.accentText).contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .disabled(app.progressIsReadOnly)
            }
            .font(.ui(13))
            .padding(.top, 26)
        }
        .frame(maxWidth: 860, alignment: .leading)
        .frame(maxWidth: .infinity)
    }
}
