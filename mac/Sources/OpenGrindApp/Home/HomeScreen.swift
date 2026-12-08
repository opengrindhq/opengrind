import OpenGrindSession
import SwiftUI

/// Home, for someone with no goal yet: where to start. First the short lists, one for each kind of interview with its
/// category's drawing, and the lists by area; then a company for an interview coming up; then a line into Explore for browsing. With a
/// goal there is no Home: the goal's tile takes its place in the sidebar.
struct HomeScreen: View {
    @Bindable var app: AppModel
    /// Read when Home appears and when the catalog changes, never on a plain redraw.
    @State private var data = HomeData()
    @State private var page = CGSize(width: 1000, height: 700)
    /// The heights of what sits above and below the tiles, which share out what is left.
    @State private var above: CGFloat = 120
    @State private var below: CGFloat = 220
    /// One start for the drawings, made again each time Home appears.
    @State private var artClock = HomeArtClock()

    var body: some View {
        let tilesHeight = HomeLayout.tilesHeight(page: page.height, above: above, below: below)
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                VStack(alignment: .leading, spacing: 0) {
                    ScreenTitle(title: "Home")
                    notices
                    if data.isRead, data.starters.isEmpty, data.categories.isEmpty { NoQuestionsYet() }
                    if !data.starters.isEmpty {
                        HomeHeading("Start with a short list", "A small set that covers the ground. Pick one and begin.")
                            .padding(.top, 22)
                    }
                }
                .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { above = $0 }
                if !data.starters.isEmpty {
                    StarterTiles(app: app, starters: data.starters, clock: artClock, width: page.width - 2 * Metrics.pageMargin)
                        .frame(height: tilesHeight)
                        .padding(.top, 14)
                }
                VStack(alignment: .leading, spacing: 0) {
                    if !data.starters.isEmpty || !data.areas.isEmpty { areaRow.padding(.top, 16) }
                    if !app.companiesWithQuestions.isEmpty {
                        CompanyBand(app: app, wide: page.width >= HomeLayout.wideCompanyBand).padding(.top, 22)
                    }
                    if !data.categories.isEmpty { browseLine.padding(.top, 20) }
                }
                .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { below = $0 }
            }
            .pageMargins()
            .padding(.top, Metrics.pageTop)
            .pageTopAsTitleBar()
            .padding(.bottom, Metrics.pageMargin)
        }
        .scrollBounceBehavior(.basedOnSize)
        .scrollIndicators(.automatic)
        .onGeometryChange(for: CGSize.self) { $0.size } action: { page = $0 }
        .onAppear { data = HomeData.read(app) }
        .onChange(of: app.catalogRevision) { data = HomeData.read(app) }
        .onChange(of: app.isCatalogOpening) { data = HomeData.read(app) }
        .onChange(of: app.progress.myPosts) { data = HomeData.read(app) }
    }

    /// The lists by area, and the way to every list.
    private var areaRow: some View {
        HStack(spacing: 8) {
            if !data.areas.isEmpty {
                Text("By area").font(.ui(13)).foregroundStyle(Palette.label2).padding(.trailing, 4)
                ForEach(data.areas, id: \.id) { area in
                    Button { app.open(.list(area.id)) } label: { HomeChip(title: area.title) }
                        .buttonStyle(.plain)
                        .help(area.name)
                }
            }
            Spacer(minLength: 12)
            Button { app.show(.lists) } label: {
                HStack(spacing: 4) { Text("All lists"); Image(systemName: "arrow.right").font(.ui(11, .semibold)) }
                    .font(.ui(13, .medium)).foregroundStyle(Palette.accentText)
            }
            .buttonStyle(.plain)
        }
    }

    /// Every question, by category, for browsing.
    private var browseLine: some View {
        HStack(spacing: 0) {
            Text("Or browse everything").font(.ui(13)).foregroundStyle(Palette.label2).padding(.trailing, 14)
            ForEach(Array(data.categories.enumerated()), id: \.element.category.id) { index, item in
                if index > 0 { Text("·").font(.ui(13)).foregroundStyle(Palette.label3).padding(.horizontal, 9) }
                Button {
                    // The category as a whole: nothing left from an earlier visit narrows it.
                    app.exploreScreenModel().show(category: item.category.id)
                    app.show(.explore)
                } label: {
                    Text(item.category.name).font(.ui(13, .medium)).foregroundStyle(Palette.label)
                }
                .buttonStyle(.plain)
            }
        }
        .lineLimit(1)
    }

    /// A post of yours that others can't see yet: said at the top of Home.
    private var notices: some View {
        Group {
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
}

/// A part's heading on Home, with one line beside it.
struct HomeHeading: View {
    let title: String
    let line: String?

    init(_ title: String, _ line: String? = nil) {
        self.title = title
        self.line = line
    }

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 12) {
            Text(title).font(.ui(19, .semibold)).tracking(-0.3).foregroundStyle(Palette.label)
            if let line { Text(line).font(.ui(13)).foregroundStyle(Palette.label2).lineLimit(1) }
        }
        .accessibilityElement(children: .combine)
        .accessibilityAddTraits(.isHeader)
    }
}

/// A rounded name that opens something: an area's list, a company.
struct HomeChip: View {
    let title: String
    @State private var hovering = false

    var body: some View {
        Text(title)
            .font(.ui(13, .medium))
            .foregroundStyle(Palette.label)
            .lineLimit(1)
            .fixedSize()
            .padding(.horizontal, 13)
            .frame(height: 30)
            .background(hovering ? Palette.raised2 : Palette.panel, in: Capsule())
            .overlay(Capsule().strokeBorder(hovering ? Palette.accentRing : Palette.line2, lineWidth: 1))
            .contentShape(Capsule())
            .onHover { hovering = $0 }
            .animation(.easeOut(duration: 0.12), value: hovering)
    }
}

/// The short lists. On a wide page the first is one tall tile and the others sit beside it in two rows (`HomeLayout.featuredRows`);
/// otherwise, or when the catalog has another number of them, they are an even grid.
struct StarterTiles: View {
    @Bindable var app: AppModel
    let starters: [HomeData.Starter]
    let clock: HomeArtClock
    let width: CGFloat

    var body: some View {
        let gap = HomeLayout.gap
        if width >= HomeLayout.featuredWidth, let top = HomeLayout.featuredRows(starters.count)?.top {
            HStack(spacing: gap) {
                tile(starters[0], large: true).frame(width: ((width - gap) * 0.34).rounded())
                VStack(spacing: gap) {
                    HStack(spacing: gap) { ForEach(starters[1...top], id: \.id) { tile($0) } }
                    HStack(spacing: gap) { ForEach(starters[(top + 1)...], id: \.id) { tile($0) } }
                }
            }
        } else {
            let columns = HomeLayout.gridColumns(tiles: starters.count, width: width)
            let rows = (starters.count + columns - 1) / columns
            VStack(spacing: gap) {
                ForEach(0..<rows, id: \.self) { row in
                    HStack(spacing: gap) {
                        ForEach(starters[(row * columns)..<min(starters.count, (row + 1) * columns)], id: \.id) { tile($0) }
                        // A short last row keeps its tiles the width of the others.
                        ForEach(0..<max(0, (row + 1) * columns - starters.count), id: \.self) { _ in Color.clear }
                    }
                }
            }
        }
    }

    private func tile(_ starter: HomeData.Starter, large: Bool = false) -> some View {
        StarterTile(starter: starter, large: large, clock: clock) { app.open(.list(starter.id)) }
    }
}

/// A short list: its category's drawing, then the category and its size, its name and what it covers. The whole tile opens the list.
struct StarterTile: View {
    let starter: HomeData.Starter
    let large: Bool
    let clock: HomeArtClock
    let open: () -> Void
    @State private var hovering = false
    @Environment(\.colorScheme) private var scheme

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
        Button(action: open) {
            VStack(alignment: .leading, spacing: 0) {
                GeometryReader { proxy in
                    let box = starter.art.viewBox
                    let room = CGSize(width: proxy.size.width * (large ? 0.92 : 0.86), height: proxy.size.height)
                    let width = max(0, min(room.width, room.height * box.width / box.height, large ? 560 : 340)).rounded(.down)
                    // A drawing too small to read is left out: the words alone still say what the list is.
                    if width >= 90 {
                        HomeArt(kind: starter.art, clock: clock)
                            .frame(width: width, height: (width * box.height / box.width).rounded())
                            .frame(maxWidth: .infinity, maxHeight: .infinity)
                            .allowsHitTesting(false)
                            .accessibilityHidden(true)
                    }
                }
                .padding(.bottom, 14)
                VStack(alignment: .leading, spacing: 0) {
                    Text(starter.meta)
                        .font(.mono(11.5, .medium)).tracking(0.6).foregroundStyle(Palette.label3)
                        .lineLimit(1)
                    Text(starter.name)
                        .font(.ui(large ? 30 : 21, .bold)).tracking(-0.5).foregroundStyle(Palette.label)
                        .lineLimit(1).minimumScaleFactor(0.8)
                        .padding(.top, large ? 8 : 5)
                    Text(starter.blurb)
                        .font(.ui(large ? 15 : 13.5)).foregroundStyle(Palette.label2)
                        .lineLimit(2, reservesSpace: true)
                        .fixedSize(horizontal: false, vertical: true)
                        .padding(.top, 5)
                }
            }
            .padding(large ? 26 : 20)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .leading)
            .background(hovering && scheme == .dark ? Palette.raised2 : Palette.raised, in: shape)
            .overlay(shape.strokeBorder(hovering ? Palette.accentRing : Palette.line, lineWidth: 1))
            .clipShape(shape)
            .contentShape(shape)
            .offset(y: hovering ? -1 : 0)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.18), value: hovering)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("\(starter.name). \(starter.meta). \(starter.blurb)")
        .accessibilityAddTraits(.isButton)
    }
}

/// An interview coming up: find the company, or pick one of those asked about most, and its page makes the goal. Or a goal with no company.
struct CompanyBand: View {
    @Bindable var app: AppModel
    let wide: Bool
    @State private var query = ""

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
        Group {
            if wide {
                HStack(alignment: .center, spacing: 28) {
                    words.frame(minWidth: 230, alignment: .leading)
                    field.frame(width: 280)
                    chips
                }
            } else {
                VStack(alignment: .leading, spacing: 14) {
                    words
                    HStack(spacing: 14) { field.frame(width: 240); chips }
                }
            }
        }
        .padding(.horizontal, 24)
        .padding(.vertical, 18)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
    }

    private var words: some View {
        VStack(alignment: .leading, spacing: 4) {
            Text("Interview coming up?").font(.ui(19, .semibold)).tracking(-0.3).foregroundStyle(Palette.label)
                .accessibilityAddTraits(.isHeader)
            HStack(spacing: 4) {
                Text("or").foregroundStyle(Palette.label2)
                Button { app.listSheet = .setGoal() } label: { Text("set a goal without a company").foregroundStyle(Palette.accentText) }
                    .buttonStyle(.plain)
                    .disabled(app.progressIsReadOnly)
            }
            .font(.ui(13))
        }
        .fixedSize()
    }

    private var field: some View {
        FieldChrome(height: 32) {
            HStack(spacing: 7) {
                Image(systemName: "magnifyingglass").font(.ui(12)).foregroundStyle(Palette.label3)
                PromptedField("Find a company", text: $query, prompt: "Find a company", well: false)
                    .onSubmit { if let first = shown.first { app.openCompany(first.id) } }
            }
        }
    }

    /// Those asked about most, or what the search finds. As many whole chips as the row has room for.
    private var shown: [CompanyBrowse.Entry] {
        let typed = query.trimmingCharacters(in: .whitespaces)
        return Array((typed.isEmpty ? app.companies(in: .mostAsked) : app.companyMatches(for: typed) ?? []).prefix(12))
    }

    @ViewBuilder private var chips: some View {
        let found = shown
        if found.isEmpty {
            Text("No company by that name").font(.ui(13)).foregroundStyle(Palette.label2)
                .frame(maxWidth: .infinity, alignment: .leading)
        } else {
            OneLineRow(spacing: 8) {
                ForEach(found, id: \.id) { company in
                    Button { app.openCompany(company.id) } label: { HomeChip(title: company.name) }
                        .buttonStyle(.plain)
                }
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            .clipped()
        }
    }
}

/// Views side by side on one line, as many as fit whole. The rest aren't drawn, so a row never wraps or cuts a name.
struct OneLineRow: Layout {
    var spacing: CGFloat = 8

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let sizes = subviews.map { $0.sizeThatFits(.unspecified) }
        let height = sizes.map(\.height).max() ?? 0
        let natural = sizes.map(\.width).reduce(0, +) + spacing * CGFloat(max(0, sizes.count - 1))
        return CGSize(width: proposal.width ?? natural, height: height)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        var x = bounds.minX
        for subview in subviews {
            let size = subview.sizeThatFits(.unspecified)
            if x + size.width <= bounds.maxX + 0.5 {
                subview.place(at: CGPoint(x: x, y: bounds.midY), anchor: .leading, proposal: ProposedViewSize(size))
                x += size.width + spacing
            } else {
                // Past the end: far outside the row, which is clipped, so it is never seen or clicked.
                x = .infinity
                subview.place(at: CGPoint(x: bounds.maxX + 100_000, y: bounds.midY), anchor: .leading, proposal: ProposedViewSize(size))
            }
        }
    }
}

/// Everything Home reads once, when it draws.
struct HomeData {
    /// The categories Home has a drawing for, in the catalog's order, that have questions: the browse line.
    var categories: [Item] = []
    /// The short lists the catalog has, in Home's order.
    var starters: [Starter] = []
    /// The lists by area the catalog has.
    var areas: [Area] = []
    /// Read with the catalog open, so an empty list means the catalog has nothing, not that it isn't here yet.
    var isRead = false
    var pendingPosts: [PendingPost] = []

    struct Item {
        var category: CatalogRepository.Category
        var art: HomeArtKind
    }

    /// A short list to start with: what the catalog calls it and holds, and our line on what it covers.
    struct Starter: Equatable {
        var id: String
        var name: String
        var meta: String
        var blurb: String
        var art: HomeArtKind
    }

    struct Area: Equatable {
        var id: String
        var title: String
        var name: String
    }

    /// A post of yours that others can't see yet, and why. Two about one company read the same,
    /// so each is known by its post.
    struct PendingPost: Identifiable, Equatable {
        var id: Int
        var text: String
    }

    /// Home's short lists, by the catalog's ids (`catalog/list-rules`). One that the catalog doesn't have is left out.
    static let starterLists: [(id: String, art: HomeArtKind, blurb: String)] = [
        ("blind-75", .dsa, "The classic coding set: arrays, trees, graphs and dynamic programming."),
        ("system-design-hld-core", .systemDesign, "The parts every large system is built from."),
        ("build-core", .build, "Design the classes for a small working program."),
        ("sql-essential-50", .sql, "Joins, grouping and window functions."),
        ("behavioural-core", .behavioural, "Your stories, ready to tell."),
        ("cs-core", .fundamentals, "OS, networks, databases and more."),
        ("codebase-core", .debugReview, "Fix, extend and speed up code you didn't write, with an AI assistant."),
    ]

    /// The System Design areas Home offers, by track, with the short name a chip shows.
    static let areaLists: [(id: String, title: String)] = [
        ("system-design-genai", "Gen AI"), ("system-design-ml", "ML"), ("system-design-data", "Data"),
        ("system-design-aiinfra", "AI infra"), ("system-design-frontend", "Frontend"), ("system-design-mobile", "Mobile"),
    ]

    @MainActor
    static func read(_ app: AppModel) -> HomeData {
        _ = app.catalogRevision
        var data = HomeData()
        data.isRead = !app.isCatalogOpening
        guard app.repo != nil else { return data }
        // A category with no drawing (one that is paused) stays in Explore and never shows here.
        data.categories = app.shownCategories.compactMap { category in HomeArtKind(rawValue: category.id).map { Item(category: category, art: $0) } }
        let names = Dictionary(app.shownCategories.map { ($0.id, $0.name) }, uniquingKeysWith: { first, _ in first })
        data.starters = starterLists.compactMap { item in
            guard let view = app.list(item.id) else { return nil }
            let count = app.questionCount(of: view)
            guard count > 0 else { return nil }
            let category = (names[item.art.rawValue] ?? item.art.rawValue).uppercased()
            return Starter(id: item.id, name: app.shortName(of: view), meta: "\(category) · \(count.formatted()) \(count == 1 ? "question" : "questions")",
                           blurb: item.blurb, art: item.art)
        }
        data.areas = areaLists.compactMap { item in
            app.list(item.id).flatMap { app.questionCount(of: $0) > 0 ? Area(id: item.id, title: item.title, name: $0.name) : nil }
        }
        data.pendingPosts = app.progress.myPosts.filter { $0.status == "held" || $0.status == "unsent" }.prefix(2).map { post in
            let company = app.companyName(post.experience.company)
            return PendingPost(id: post.experience.id, text: post.status == "held"
                ? "Your post about \(company) is being checked. Only you can see it until then."
                : "Your post about \(company) is saved on this Mac and sends when OpenGrind can be reached.")
        }
        return data
    }
}

/// A line at the top of a page that says something about the app or your data, with its actions.
struct NoticeBar<Actions: View>: View {
    enum Tone { case quiet, warning }
    let tone: Tone
    let text: String
    @ViewBuilder var actions: Actions

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        HStack(alignment: .center, spacing: 12) {
            if tone == .quiet {
                Circle().fill(Palette.brandGradient).frame(width: 7, height: 7)
            } else {
                Image(systemName: "exclamationmark.triangle.fill")
                    .font(.ui(12))
                    .foregroundStyle(Palette.warning)
            }
            Text(text)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity, alignment: .leading)
            HStack(spacing: 6) { actions }
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 10)
        .background(tone == .quiet ? Palette.raised : Palette.warningFill, in: shape)
        .overlay(shape.strokeBorder(tone == .quiet ? Palette.line : .clear, lineWidth: 1))
        .accessibilityElement(children: .contain)
    }
}
