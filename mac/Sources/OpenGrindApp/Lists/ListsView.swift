import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// The lists page, in the order people look for them: your lists, then the curated ones under their category headings.
/// A company's questions are on its own page.
struct ListsView: View {
    @Bindable var app: AppModel
    /// Which headings are folded, remembered across launches.
    @State private var folds = ListFoldMemory.gallery().load()

    /// As many columns as the panel holds, however wide the window.
    private let columns = [GridItem(.adaptive(minimum: ShelfSize.minimumWidth), spacing: ShelfSize.gap, alignment: .top)]

    var body: some View {
        let categories = app.repo?.categories() ?? []
        let groups = ListsGallery.groups(app.allLists, categories: categories, category: app.category(of:))
        VStack(alignment: .leading, spacing: 0) {
            ScrollView {
                VStack(alignment: .leading, spacing: 24) {
                    HStack(alignment: .firstTextBaseline) {
                        ScreenTitle(title: "Lists")
                        Spacer()
                        newListButton
                    }
                    if !groups.contains(where: { $0.group == .mine }) {
                        VStack(alignment: .leading, spacing: 6) {
                            SectionLabel(ListsGallery.title(of: .mine, categories: categories))
                            Text("None yet. Make one with New list.")
                                .font(.ui(12.5)).foregroundStyle(Palette.label3)
                        }
                        .padding(.leading, ListHeadingRow.textInset)
                    }
                    ForEach(groups) { section in
                        self.section(section, title: ListsGallery.title(of: section.group, categories: categories))
                    }
                }
                .pageMargins()
                .padding(.top, Metrics.pageTop)
                .pageTopAsTitleBar()
                .padding(.bottom, 26)
            }
            .keepsScrollPlace(app, key: "scrollY.lists")
        }
        .onChange(of: folds) { ListFoldMemory.gallery().save(folds) }
    }

    private var newListButton: some View {
        Button { app.listSheet = .combine() } label: {
            HStack(spacing: 6) {
                Image(systemName: "plus").font(.ui(11, .bold))
                Text("New list")
            }
            .font(.ui(12.5, .semibold))
            .foregroundStyle(Palette.label)
            .padding(.horizontal, 12)
            .frame(height: 28)
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .fixedSize()
        .disabled(app.progressIsReadOnly)
        .accessibilityLabel("New list")
    }

    @ViewBuilder private func section(_ section: ListSection, title: String) -> some View {
        let fallback = ListsGallery.startsOpen(section.group)
        let open = folds.isOpen(section.group.memo, default: fallback)
        VStack(alignment: .leading, spacing: 10) {
            ListHeadingRow(title: title, count: section.lists.count, open: open) {
                withAnimation(.easeOut(duration: 0.15)) { folds.set(section.group.memo, open: !open, default: fallback) }
            }
            if open {
                LazyVGrid(columns: columns, alignment: .leading, spacing: ShelfSize.gap) {
                    ForEach(section.lists) { list in
                        ListCard(app: app, list: list, shownName: ListsGallery.shownName(list.name, in: section.group, title: title))
                    }
                }
            }
        }
    }
}

/// A heading of the gallery, which folds what is under it.
private struct ListHeadingRow: View {
    private static let chevronWidth: CGFloat = 10
    private static let gap: CGFloat = 7
    /// Where a heading's words start, past the chevron.
    static let textInset = chevronWidth + gap

    let title: String
    let count: Int
    let open: Bool
    let toggle: () -> Void
    @State private var hovering = false

    var body: some View {
        Button { RowClick.onFirst(toggle) } label: {
            HStack(spacing: Self.gap) {
                Image(systemName: "chevron.right")
                    .font(.ui(9, .bold))
                    .foregroundStyle(Palette.label3)
                    .rotationEffect(.degrees(open ? 90 : 0))
                    .frame(width: Self.chevronWidth)
                SectionLabel(title, color: hovering ? Palette.label2 : Palette.label3)
                Text(Format.count(count, "list")).font(.ui(11.5)).foregroundStyle(Palette.label3)
                Spacer(minLength: 0)
            }
            .frame(height: 18)
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityLabel("\(open ? "Collapse" : "Expand") \(title), \(Format.count(count, "list"))")
    }
}

/// A group of the gallery: your lists, or one category's.
enum ListGroup: Hashable {
    case mine
    case category(String)

    /// How the group is kept in the page's memo.
    var memo: String {
        switch self {
        case .mine: "mine"
        case .category(let id): "category:" + id
        }
    }

    init?(memo: String) {
        switch memo {
        case "mine": self = .mine
        case let text where text.hasPrefix("category:"): self = .category(String(text.dropFirst(9)))
        default: return nil
        }
    }
}

/// One group of the gallery with its lists, in order.
struct ListSection: Identifiable {
    var group: ListGroup
    var lists: [ListView]
    var id: ListGroup { group }
}

/// A list or track that can be picked in a sheet. `shownName` is what its row says under its heading; `name` is what is searched.
struct ListPickRow: Identifiable, Hashable {
    var source: ListSource
    var name: String
    var shownName: String
    var count: Int
    var id: ListSource { source }
    var listID: String? { if case .list(let id) = source { id } else { nil } }
}

/// One heading of a sheet's picker.
struct ListPickGroup: Identifiable {
    var group: ListGroup
    var title: String
    var rows: [ListPickRow]
    var id: ListGroup { group }
}

/// How the gallery groups and orders lists. Pure, so the order is tested without a window.
enum ListsGallery {
    /// The categories that lead, in this order; any other follows in the catalog's order.
    static let leading = ["dsa", "system-design", "build", "sql", "behavioural", "fundamentals"]

    /// Every category in the order the page shows them. `others` are ones the catalog doesn't name.
    static func categoryOrder(categories: [CatalogRepository.Category], others: [String]) -> [String] {
        let catalogOrder = categories.map(\.id)
        return leading + catalogOrder.filter { !leading.contains($0) } + others.filter { !leading.contains($0) && !catalogOrder.contains($0) }.sorted()
    }

    /// The groups that have lists, in order, each with its lists in order. `category` names a
    /// catalog list's category (nil for one across categories, which goes after the categories).
    static func groups(_ lists: [ListView], categories: [CatalogRepository.Category],
                       category: (ListView) -> String?) -> [ListSection] {
        var mine: [ListView] = [], byCategory: [String: [ListView]] = [:], other: [ListView] = []
        for list in lists {
            switch list.kind {
            case .mine: mine.append(list)
            case .company, .plan: continue            // a company's questions are on its page
            case .path, .classic:
                if let id = category(list) { byCategory[id, default: []].append(list) } else { other.append(list) }
            }
        }
        let order = categoryOrder(categories: categories, others: Array(byCategory.keys))
        var out: [ListSection] = []
        if !mine.isEmpty { out.append(.init(group: .mine, lists: mine)) }
        for id in order {
            if let lists = byCategory[id], !lists.isEmpty { out.append(.init(group: .category(id), lists: lists.sorted(by: starterFirst))) }
        }
        if !other.isEmpty { out.append(.init(group: .category(""), lists: other.sorted(by: starterFirst))) }
        return out
    }

    /// Fundamentals' lists repeat Explore's topics, so that heading starts folded. Every other starts open.
    static func startsOpen(_ group: ListGroup) -> Bool { group != .category("fundamentals") }

    /// What a row or card under this heading calls a list.
    static func shownName(_ name: String, in group: ListGroup, title: String) -> String {
        if case .category(let id) = group, !id.isEmpty { return shortName(name, categoryName: title) }
        return name
    }

    /// "DSA", "System Design".
    static func title(of group: ListGroup, categories: [CatalogRepository.Category]) -> String {
        switch group {
        case .mine: "Your lists"
        case .category(""): "Across categories"
        case .category(let id): categories.first { $0.id == id }?.name ?? id
        }
    }

    /// A name under its own category's heading, without repeating the category: "System Design: Caching" is "Caching" under System Design.
    static func shortName(_ name: String, categoryName: String) -> String {
        let prefix = categoryName + ":"
        guard name.range(of: prefix, options: [.anchored, .caseInsensitive]) != nil else { return name }
        let rest = name.dropFirst(prefix.count).trimmingCharacters(in: .whitespaces)
        return rest.isEmpty ? name : rest
    }

    /// What can be picked, in the gallery's order, each category's lists and then its tracks. A track is a plain row like a list,
    /// and one a list of the category already stands for is left out: it has that list's name, or exactly its questions, which
    /// `sameQuestions` is asked only for a list of the track's size. Rows with no questions are left out unless `keeping` names them.
    static func pickGroups(lists: [ListView], tracks: [CatalogRepository.Track], categories: [CatalogRepository.Category],
                           category: (ListView) -> String?, count: (ListView) -> Int,
                           sameQuestions: (CatalogRepository.Track, ListView) -> Bool = { _, _ in false },
                           excluding: String? = nil, keeping: String? = nil) -> [ListPickGroup] {
        let sections = groups(lists.filter { $0.id != excluding }, categories: categories, category: category)
        let tracksByCategory = Dictionary(grouping: tracks.filter { $0.count > 0 }, by: \.categoryID)
        let named = sections.compactMap { section -> String? in
            if case .category(let id) = section.group, !id.isEmpty { id } else { nil }
        }
        let order = [ListGroup.mine] + categoryOrder(categories: categories, others: Array(Set(named + tracksByCategory.keys))).map(ListGroup.category) + [.category("")]
        var out: [ListPickGroup] = []
        for group in order {
            let title = title(of: group, categories: categories)
            let views = sections.first { $0.group == group }?.lists ?? []
            let counted = views.map { (view: $0, total: count($0)) }
            var rows = counted.compactMap { view, total -> ListPickRow? in
                guard total > 0 || view.id == keeping else { return nil }
                return ListPickRow(source: .list(view.id), name: view.name, shownName: shownName(view.name, in: group, title: title), count: total)
            }
            if case .category(let id) = group {
                let named = views.flatMap { [$0.name, shortName($0.name, categoryName: title)] }
                rows += (tracksByCategory[id] ?? [])
                    .filter { track in !named.contains { ListMaking.sameName($0, track.name) } }
                    .filter { track in !counted.contains { $0.total == track.count && sameQuestions(track, $0.view) } }
                    .map { ListPickRow(source: .track($0.id), name: $0.name, shownName: $0.name, count: $0.count) }
            }
            if !rows.isEmpty { out.append(ListPickGroup(group: group, title: title, rows: rows)) }
        }
        return out
    }

    /// `groups` narrowed to what holds what was typed, without the groups left empty. A row is searched as it is seen: its short name
    /// and the heading above it, so "dsa" keeps every DSA list and "system hld" finds HLD Core. Names that hold the words come first.
    static func filtered(_ groups: [ListPickGroup], query: String) -> [ListPickGroup] {
        let words = CatalogRepository.searchWords(query)
        guard !words.isEmpty else { return groups }
        return groups.compactMap { group in
            let rows = CatalogRepository.closestNamesFirst(group.rows, words: words, keepingOthers: true, name: \.shownName)
                .filter { CatalogRepository.nameMatch($0.shownName + " " + group.title, words: words) != nil }
            return rows.isEmpty ? nil : ListPickGroup(group: group.group, title: group.title, rows: rows)
        }
    }

    /// Within a category the curated starters lead: the hand-picked paths, smallest first (each
    /// takes in the one before), then the starter, core or complete list they lead up to, then the rest by name.
    static func starterFirst(_ a: ListView, _ b: ListView) -> Bool {
        let (ra, rb) = (starterRank(a), starterRank(b))
        if ra != rb { return ra < rb }
        if ra == 0, a.list.allItems.count != b.list.allItems.count { return a.list.allItems.count < b.list.allItems.count }
        return a.name.localizedStandardCompare(b.name) == .orderedAscending
    }

    static func starterRank(_ list: ListView) -> Int {
        if list.list.kind == .path { return 0 }
        if ["-starter", "-core", "-complete"].contains(where: { list.id.hasSuffix($0) }) { return 1 }
        return 2
    }

}

extension AppModel {
    /// The category a catalog list's questions come from: the catalog says, or its first question does.
    func category(of view: ListView) -> String? {
        if let category = view.list.category, !category.isEmpty { return category }
        return view.list.allItems.first.flatMap { entry($0.id)?.category }
    }

    /// A curated list's name without the category that the words around it already give: "HLD Essential" under "System Design list".
    func shortName(of view: ListView) -> String {
        guard view.kind == .path || view.kind == .classic, let id = category(of: view),
              let name = repo?.categories().first(where: { $0.id == id })?.name else { return view.name }
        return ListsGallery.shortName(view.name, categoryName: name)
    }

    /// Everything New list and Add more lists offer. `excluding` is the list being added to.
    func listPickGroups(excluding: String? = nil) -> [ListPickGroup] {
        ListsGallery.pickGroups(lists: allLists, tracks: listSourceTracks, categories: repo?.categories() ?? [], category: category(of:),
                                count: questionCount(of:), sameQuestions: holdsSameQuestions, excluding: excluding)
    }

    private func holdsSameQuestions(_ track: CatalogRepository.Track, as view: ListView) -> Bool {
        guard let questions = repo?.trackSource(track.id)?.questionIDs else { return false }
        return Set(questions) == Set(view.list.allItems.map(\.id))
    }

    /// "DSA list", "Loop plan", "Your list": what a list is, above its name.
    func listLabel(_ view: ListView) -> String {
        switch view.kind {
        case .mine: return "Your list"
        case .plan: return "Loop plan"
        case .company: return "Company list"
        case .path, .classic:
            let name = category(of: view).flatMap { id in repo?.categories().first { $0.id == id }?.name }
            return name.map { "\($0) list" } ?? "List"
        }
    }
}

enum ShelfSize {
    static let minimumWidth: CGFloat = 220
    static let gap: CGFloat = 12
    static let listHeight: CGFloat = 100
}

/// A list's card on the Lists page: what it is on top, then how many questions and, once there are any, how many are done, at the bottom in one place.
struct ShelfCard<Top: View>: View {
    let total: Int
    let done: Int
    let open: () -> Void
    @ViewBuilder var top: Top
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        Button(action: open) {
            VStack(alignment: .leading, spacing: 6) {
                top
                Spacer(minLength: 0)
                HStack {
                    Text(Format.count(total, "question")).font(.ui(12)).foregroundStyle(Palette.label2)
                    Spacer()
                    if let words = HomeProgress.doneWords(done) { Text(words).font(.ui(12)).monospacedDigit().foregroundStyle(Palette.label3) }
                }
                // A little done still shows as a little. Before anything is done its place stays, so the lines of neighbouring cards keep level.
                FillBar(value: max(0.02, HomeProgress.fraction(done, of: total)), height: 3)
                    .opacity(done > 0 ? 1 : 0)
            }
            .padding(.horizontal, 15)
            .padding(.vertical, 13)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            .background(hovering ? Palette.raised2 : Palette.raised, in: shape)
            .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
    }
}

struct ListCard: View {
    @Bindable var app: AppModel
    let list: ListView
    /// The name without its heading's category.
    let shownName: String
    @State private var confirmDelete = false

    var body: some View {
        let tally = app.tally(of: list)
        let isGoal = app.progress.goal?.list == list.id
        ShelfCard(total: tally.total, done: tally.done, open: { app.open(.list(list.id)) }) {
            HStack(alignment: .top, spacing: 6) {
                Text(shownName).font(.ui(15, .bold)).tracking(-0.2).foregroundStyle(Palette.label).lineLimit(2).help(list.name)
                Spacer(minLength: 4)
                if isGoal {
                    Image(systemName: "flag.fill").font(.ui(9.5)).foregroundStyle(Palette.accentText).padding(.top, 3).help("Your goal")
                } else if app.isPinned(list: list.id) {
                    Image(systemName: "pin.fill").font(.ui(9.5)).foregroundStyle(Palette.label3).padding(.top, 3).help("Pinned to the sidebar")
                }
            }
        }
        .frame(height: ShelfSize.listHeight)
        .accessibilityLabel(isGoal ? "\(list.name), your goal" : list.name)
        .contextMenu {
            Button("Open") { app.open(.list(list.id)) }
            if !isGoal {
                Button(app.isPinned(list: list.id) ? "Unpin from sidebar" : "Pin to sidebar") { app.togglePin(list.id) }
            }
            Divider()
            Button("Duplicate…") { app.listSheet = .duplicate(list.id) }
                .disabled(app.progressIsReadOnly)
            Button("Combine with other lists…") { app.listSheet = .combine(with: list.id) }
                .disabled(app.progressIsReadOnly)
            if !isGoal, app.canBeGoal(list) {
                Divider()
                Button("Make this my goal") { app.listSheet = .setGoal(list: list.id) }
                    .disabled(app.progressIsReadOnly)
            }
            if list.isMine {
                Divider()
                Button("Rename…") { app.listSheet = .rename(list.id) }
                    .disabled(app.progressIsReadOnly)
                Button("Delete…", role: .destructive) { confirmDelete = true }
                    .disabled(app.progressIsReadOnly)
            }
        }
        .deleteListDialog(app: app, listID: list.id, name: list.name, isPresented: $confirmDelete)
    }
}
