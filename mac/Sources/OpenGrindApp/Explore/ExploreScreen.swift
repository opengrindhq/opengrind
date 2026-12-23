import OpenGrindSession
import SwiftUI

/// Explore: one library, a tab for each category. System Design and Fundamentals are read a subject at a time from a column
/// beside the table; the other categories narrow by chips. Filters and a search do the rest. The list is read from catalog.db and
/// drawn by an AppKit table (`ExploreTable`).
struct ExploreScreen: View {
    @Bindable var app: AppModel
    @Bindable var model: ExploreModel
    /// The search or the company filter has the keyboard: a card's bare keys are for typing.
    @State private var searching = false
    @State private var choosingCompany = false

    var body: some View {
        Group {
            if model.hasNoQuestions {
                VStack(alignment: .leading, spacing: 0) {
                    ScreenTitle(title: "Explore")
                        .padding(.horizontal, Metrics.pageMargin)
                        .padding(.top, Metrics.pageTop)
                    NoQuestionsYet()
                    Spacer(minLength: 0)
                }
            } else {
                library
            }
        }
        .onAppear {
            // Review is put in its new order when you come back to it.
            if model.isReview { model.reload(resetScroll: true) }
            model.refreshIfNeeded()
        }
        .onChange(of: app.catalogRevision) { model.refreshIfNeeded() }
        .onChange(of: app.progress) { model.refreshIfNeeded() }
        .onChange(of: app.history.count) { model.refreshIfNeeded() }
        // The table stays on screen while you mark, and nothing else redraws it.
        .onChange(of: app.rooms.marks) { model.refreshIfNeeded() }
    }

    private var library: some View {
        // The card runs the page's whole height, as on a list's page.
        CardPanelSplit(app: app, keysEnabled: !searching && !choosingCompany, ruleAboveCard: false, eyebrow: .subject,
                       cardSet: { model.cardSet() }, changed: { model.panelMoved(to: $0) }) {
            VStack(alignment: .leading, spacing: 0) {
                VStack(alignment: .leading, spacing: 22) {
                    HStack(spacing: 2) {
                        ScreenTitle(title: "Explore")
                            .fixedSize()
                        Spacer(minLength: 16)
                        search
                            .layoutPriority(1)
                            .padding(.trailing, 10)
                        RandomMenu(app: app, model: model)
                    }
                    ExploreTabs(categories: model.categories, selection: $model.category)
                }
                .pageMargins()
                .padding(.top, Metrics.pageTop)
                ExploreColumns(app: app, model: model, choosingCompany: $choosingCompany)
                    .padding(.top, 18)
            }
        }
    }

    private var search: some View {
        SearchWell(text: $model.search, focusPending: $app.searchFocusPending, focusChanged: { searching = $0 })
            .frame(minWidth: 140, maxWidth: 260)
    }
}

/// What sits under the tabs: the column of subjects, when the category has one, and beside it the heading or chips, the filters and the
/// table. One tree for every category, so the table, the filters and the scroll are never rebuilt when the column comes or goes.
private struct ExploreColumns: View {
    let app: AppModel
    @Bindable var model: ExploreModel
    @Binding var choosingCompany: Bool
    /// The whole page's width with a card open; 0 with none.
    @Environment(\.widthBesidePanel) private var besideCard
    /// The whole page's width, card or no card.
    @Environment(\.listPageWidth) private var pageWidth
    @State private var mainWidth: CGFloat = 0

    /// With the rows' own inset, the page's margin.
    private static let tableLeading = Metrics.pageMargin - ExploreLayout.inset

    var body: some View {
        let columnWidth = ExploreLayout.subjectColumnWidth(content: max(0, pageWidth - 2 * Metrics.pageMargin), kind: model.kind)
        // No animation, for the reason opening the panel has none: it would lay the table out again on every frame.
        let hasColumn = model.showsSubjectColumn && ExploreLayout.subjectColumnFits(main: mainWidth, column: columnWidth, cardOpen: besideCard > 0)
        HStack(alignment: .top, spacing: 0) {
            if hasColumn {
                SubjectColumn(model: model)
                    .frame(width: columnWidth)
                    .padding(.leading, Metrics.pageMargin)
                    .padding(.trailing, ExploreLayout.subjectColumnGap - ExploreLayout.inset)
            }
            VStack(alignment: .leading, spacing: 0) {
                bar
                    .padding(.leading, ExploreLayout.inset)
                    .padding(.trailing, Metrics.pageMargin)
                // The header and the table reach the panel's right edge, where the table keeps a lane for its scroll bar, and their columns share the rest (`ExploreLayout`).
                listing
            }
            .padding(.leading, hasColumn ? 0 : Self.tableLeading)
        }
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { mainWidth = $0 }
    }

    /// One line, always as tall, so opening a card or changing category moves no row.
    private var bar: some View {
        HStack(spacing: 12) {
            if model.usesSubjectColumn {
                Text(model.heading)
                    .font(.ui(18, .semibold))
                    .tracking(-0.3)
                    .foregroundStyle(Palette.label)
                    .lineLimit(1)
                    .accessibilityAddTraits(.isHeader)
                Spacer(minLength: 0)
            } else if model.showsTrackChips {
                TrackChips(model: model)
            } else {
                Spacer(minLength: 0)
            }
            filters
        }
        .frame(height: 28)
        .padding(.top, 3)
        .padding(.bottom, 18)
    }

    private var filters: some View {
        // The chevron's own margin stands at the end of the row, so its inner edge lines up with the table's.
        HStack(spacing: 8) {
            CompanyFilter(app: app, selection: $model.company, openChanged: { choosingCompany = $0 })
            if model.hasFormatFilter {
                FilterMenu(title: "Format", value: model.withAIOnly ? "With AI" : "Any", quiet: true, sizedFor: ["Any", "With AI"]) {
                    Button("Any") { model.withAIOnly = false }
                    Divider()
                    Button("With AI") { model.withAIOnly = true }
                }
            }
            if model.kind != .stories {
                FilterMenu(title: "Difficulty", value: model.level.map(ExploreText.levelFilter) ?? "Any", quiet: true) {
                    Button("Any") { model.level = nil }
                    Divider()
                    ForEach(1...3, id: \.self) { level in
                        Button(ExploreText.levelFilter(level)) { model.level = level }
                    }
                }
            }
            if model.offersLessonFilter {
                FilterMenu(title: "Includes", value: model.withLessonsOnly ? ExploreText.withLessons : "Any", quiet: true) {
                    Button("Any") { model.withLessonsOnly = false }
                    Divider()
                    Button(ExploreText.withLessons) { model.withLessonsOnly = true }
                }
            }
            FilterMenu(title: statusTitle, value: ExploreText.statusFilter(model.status), quiet: true) {
                ForEach(ExploreText.statusFilters(model.kind), id: \.self) { status in
                    Button(ExploreText.statusFilter(status)) { model.status = status }
                    if status == .any { Divider() }
                }
            }
        }
        .padding(.trailing, -FilterFace.quietMargin)
        .fixedSize()
    }

    private var statusTitle: String {
        switch model.kind {
        case .questions: "Status"
        case .stories: "Story"
        case .cards: "Your mark"
        }
    }

    private var listing: some View {
        VStack(alignment: .leading, spacing: 0) {
            ExploreHeader(model: model)
            Hairline()
                .padding(.leading, ExploreLayout.inset)
                .padding(.trailing, Metrics.pageMargin)
            // A whole number of rows, so nothing cuts one. What's left over is empty page at the foot.
            GeometryReader { room in
                ZStack {
                    ExploreTableView(controller: model.table)
                    if model.count == 0 {
                        emptyState
                            .transition(.opacity)
                    }
                }
                .frame(height: model.count == 0 ? room.size.height : ExploreLayout.tableHeight(in: room.size.height))
                .frame(maxHeight: .infinity, alignment: .top)
            }
            .animation(.easeOut(duration: 0.15), value: model.count == 0)
        }
        .overlay(alignment: .topLeading) {
            // Over the table rather than instead of it, so the table is the same one when a card is marked and Review fills up.
            if model.isReviewUnused {
                Text("Nothing to review yet. Cards you mark come back here, with Didn't know first.")
                    .font(.ui(14))
                    .foregroundStyle(Palette.label2)
                    .lineSpacing(3)
                    .padding(.vertical, 44)
                    .padding(.leading, ExploreLayout.inset + 10)
                    .padding(.trailing, Metrics.pageMargin + 10)
                    .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
                    .background(Palette.panel)
            }
        }
    }

    /// Nothing matches. (A category with no questions isn't offered, so a list is empty only because of what narrows it.)
    private var emptyState: some View {
        VStack(spacing: 10) {
            Text(model.searchMatchesElsewhere ? "Nothing matches in \(model.heading)" : "Nothing matches")
                .font(.ui(15, .semibold))
                .foregroundStyle(Palette.label)
            Text(model.searchMatchesElsewhere ? "Other subjects have matches: the numbers beside them say how many."
                 : ExploreModel.isBlank(model.search) ? "Try fewer filters." : "Try other words, or fewer filters.")
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
            Button("Clear filters") { model.clearFilters() }
                .buttonStyle(.opengrind(.secondary, .small))
                .padding(.top, 4)
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .background(Palette.panel)
    }
}

/// The subjects of System Design or Fundamentals, one of them lit. Taller than a short window, so it scrolls, and the lit one is brought into sight.
/// Its scroll bar is hidden, so an edge with more beyond it fades out: a column cut on a row's edge would look like the whole of it.
private struct SubjectColumn: View {
    @Bindable var model: ExploreModel

    var body: some View {
        ScrollViewReader { proxy in
            ScrollView {
                VStack(alignment: .leading, spacing: 2) {
                    if model.kind == .cards {
                        row(id: ExploreModel.reviewTrack, name: "Review", count: nil)
                    }
                    ForEach(model.subjectGroups) { group in
                        if let name = group.name {
                            Text(name)
                                .font(.mono(10.5))
                                .tracking(0.8)
                                .foregroundStyle(Palette.label3)
                                .padding(.top, 14)
                                .padding(.horizontal, 10)
                                .padding(.bottom, 5)
                                .accessibilityAddTraits(.isHeader)
                        }
                        ForEach(group.subjects) { subject in
                            row(id: subject.id, name: subject.name, count: model.shownCount(subject))
                        }
                    }
                }
                .padding(.bottom, 16)
            }
            .scrollIndicators(.never)
            .verticalFadingEdges()
            .onAppear { reveal(proxy) }
            .onChange(of: model.selectedSubject) { reveal(proxy) }
        }
        .accessibilityElement(children: .contain)
        .accessibilityLabel("Subjects")
    }

    private func row(id: String, name: String, count: Int?) -> some View {
        SubjectRow(name: name, count: count, selected: model.selectedSubject == id, padding: model.kind == .cards ? 7 : 8) { model.chooseSubject(id) }
            .id(id)
    }

    /// No further than it takes: a row already in sight stays where it is.
    private func reveal(_ proxy: ScrollViewProxy) {
        guard let subject = model.selectedSubject else { return }
        DispatchQueue.main.async { proxy.scrollTo(subject) }
    }
}

/// A subject's name wraps rather than being cut, as drawn: the column is narrow at a small window, and the names are how you move on.
struct SubjectRow: View {
    let name: String
    let count: Int?
    let selected: Bool
    let padding: CGFloat
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 7, style: .continuous)
        Button(action: action) {
            HStack(spacing: 8) {
                Text(name)
                    .font(.ui(13.5, selected ? .semibold : .medium))
                    .foregroundStyle(selected ? Palette.accentText : Palette.label2)
                    .lineLimit(2)
                    .fixedSize(horizontal: false, vertical: true)
                Spacer(minLength: 0)
                if let count {
                    Text(count.formatted())
                        .font(.mono(11.5))
                        .foregroundStyle(Palette.label3)
                }
            }
            .padding(.vertical, padding)
            .padding(.horizontal, 10)
            .background(selected ? Palette.accentTint : hovering ? Palette.raised : .clear, in: shape)
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityLabel(count.map { "\(name), \(Format.count($0, "question"))" } ?? name)
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}

/// The categories that have questions, as plain tabs over a rule. They never scroll: the gaps close up before anything would have to.
///
/// They are spaced for the room they have beside a card, card or no card, so opening one moves no tab.
struct ExploreTabs: View {
    let categories: [CatalogRepository.Category]
    @Binding var selection: String
    @Environment(\.widthBesidePanel) private var besideCard
    @Environment(\.listPageWidth) private var pageWidth
    /// The card's width as the split keeps it (`ResizableSplit`).
    @AppStorage(SidePanelWidth.cardPanel.key) private var cardWidth = Double(SidePanelWidth.cardPanel.ideal)
    @Namespace private var namespace
    /// The tab lit now. Only this animates: the page below changes all at once, and a table must not be laid out on every frame of a slide.
    @State private var lit: String?

    var body: some View {
        let on = lit ?? selection
        SpreadRow(widest: 28, tightest: 10, reserve: Self.reserve(cardOpen: besideCard > 0, pageWidth: pageWidth, cardWidth: CGFloat(cardWidth))) {
            ForEach(categories) { category in
                UnderlineTabButton(title: category.name, selected: category.id == on, namespace: namespace, fontSize: 14, topPadding: 4) {
                    selection = category.id
                }
                .accessibilityLabel(category.name)
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .overlay(alignment: .bottom) { Hairline() }
        .onChange(of: selection) { _, now in
            withAnimation(.spring(duration: 0.28, bounce: 0.1)) { lit = now }
        }
        .accessibilityElement(children: .contain)
        .accessibilityLabel("Category")
    }

    /// What a card would take from the row's width: none while one is open and has taken it already, else the card at the width it would
    /// open at, with its rule.
    static func reserve(cardOpen: Bool, pageWidth: CGFloat, cardWidth: CGFloat) -> CGFloat {
        guard !cardOpen, pageWidth > 0 else { return 0 }
        return SidePanelWidth.cardPanel.resolve(cardWidth, available: pageWidth) + 1
    }
}

/// Random, as tall as the search beside it.
private struct RandomFace: View {
    @State private var hovering = false
    @Environment(\.isEnabled) private var isEnabled

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 9, style: .continuous)
        RandomLabel(title: "Random")
            .font(.ui(13, .semibold))
            .foregroundStyle(Palette.label)
            .fixedSize()
            .padding(.horizontal, 13)
            .frame(height: 34)
            .background(SecondarySurface(shape: shape, hovering: hovering && isEnabled))
            .contentShape(shape)
            .opacity(isEnabled ? 1 : 0.45)
            .onHover { hovering = $0 }
            .animation(.easeOut(duration: 0.12), value: hovering)
    }
}

/// A row of fixed items whose gaps go from `widest` down to `tightest` as the room runs out. It takes the whole width it is offered,
/// so the gaps are worked out from that and not from the row's own natural width.
struct SpreadRow: Layout {
    let widest: CGFloat
    let tightest: CGFloat
    /// Width the gaps are worked out without, though the row is drawn in it.
    var reserve: CGFloat = 0

    static func gap(widest: CGFloat, tightest: CGFloat, items: CGFloat, count: Int, room: CGFloat) -> CGFloat {
        guard count > 1 else { return 0 }
        return min(widest, max(tightest, (room - items) / CGFloat(count - 1)))
    }

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout Void) -> CGSize {
        let sizes = subviews.map { $0.sizeThatFits(.unspecified) }
        let items = sizes.reduce(0) { $0 + $1.width }
        let natural = items + widest * CGFloat(max(0, subviews.count - 1))
        let offered = proposal.width.flatMap { $0.isFinite ? $0 : nil } ?? natural
        return CGSize(width: offered, height: sizes.map(\.height).max() ?? 0)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout Void) {
        let sizes = subviews.map { $0.sizeThatFits(.unspecified) }
        let gap = Self.gap(widest: widest, tightest: tightest, items: sizes.reduce(0) { $0 + $1.width }, count: subviews.count, room: bounds.width - reserve)
        var x = bounds.minX
        for (view, size) in zip(subviews, sizes) {
            view.place(at: CGPoint(x: x, y: bounds.minY), anchor: .topLeading, proposal: ProposedViewSize(size))
            x += size.width + gap
        }
    }
}

/// A plain button that brightens a little under the pointer.
struct HoverLift: ButtonStyle {
    func makeBody(configuration: Configuration) -> some View {
        Lifted(configuration: configuration)
    }

    private struct Lifted: View {
        let configuration: Configuration
        @State private var hovering = false
        var body: some View {
            configuration.label
                .opacity(configuration.isPressed ? 0.7 : 1)
                .brightness(hovering && !configuration.isPressed ? 0.03 : 0)
                .onHover { hovering = $0 }
                .animation(.easeOut(duration: 0.12), value: hovering)
        }
    }
}

/// The category's tracks as chips: All, then each track with its count. A new category's row starts at All; the chosen chip is scrolled into
/// sight when the page comes up and when something other than a click here chooses it.
struct TrackChips: View {
    @Bindable var model: ExploreModel
    private static let allID = "all"
    /// Set by a click on a chip: the chip clicked is in sight already, so nothing scrolls.
    @State private var chosenHere = false

    var body: some View {
        ScrollViewReader { proxy in
            ScrollView(.horizontal) {
                HStack(spacing: 6) {
                    chip(id: nil, name: "All", count: model.allCount)
                    ForEach(ExploreModel.trackChips(model.tracks, chosen: model.track)) { track in
                        chip(id: track.id, name: track.name, count: model.shownCount(track))
                    }
                }
                .padding(.vertical, 1)
            }
            .scrollIndicators(.never)
            .fadingEdges()
            .onAppear {
                let chosen = model.track ?? Self.allID
                DispatchQueue.main.async { proxy.scrollTo(chosen, anchor: .center) }
            }
            .onChange(of: [model.category, model.track ?? Self.allID]) {
                if chosenHere {
                    chosenHere = false
                } else {
                    let target = Self.reveal(track: model.track)
                    DispatchQueue.main.async { proxy.scrollTo(target.id, anchor: target.anchor) }
                }
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    /// Where the row goes when the track was chosen somewhere else: to its chip, or back to the start.
    static func reveal(track: String?) -> (id: String, anchor: UnitPoint) {
        track.map { ($0, .center) } ?? (allID, .leading)
    }

    private func chip(id: String?, name: String, count: Int?) -> some View {
        let on = model.track == id
        return Button {
            guard model.track != id else { return }
            chosenHere = true
            withAnimation(.easeOut(duration: 0.15)) { model.track = id }
        } label: {
            PillChip(name: name, count: count, isOn: on)
        }
        .buttonStyle(HoverLift())
        .accessibilityAddTraits(on ? .isSelected : [])
        .id(id ?? Self.allID)
    }
}

/// "Difficulty: Any ▾": a native menu dressed as a filter chip, or as a plain label where a page keeps its filters quiet.
struct FilterMenu<Items: View>: View {
    let title: String
    let value: String
    /// Off where there is only room for the value.
    var showsTitle = true
    /// A plain label: the title alone until something is chosen, then the value alone.
    var quiet = false
    /// Off for a menu that always holds a choice, such as an order: no value of it is a filter, so none is drawn as one.
    var marksChoice = true
    /// Every value the face can show: it is as wide as the widest, so a change of value moves nothing beside it.
    var sizedFor: [String] = []
    @ViewBuilder var items: Items

    var body: some View {
        Menu {
            items
        } label: {
            ZStack(alignment: .leading) {
                ForEach(sizedFor.filter { $0 != value }, id: \.self) { face($0).hidden().accessibilityHidden(true) }
                face(value)
            }
        }
        .menuStyle(.button)
        .buttonStyle(.plain)
        .menuIndicator(.hidden)
        .fixedSize()
        .help(quiet && value != "Any" ? "\(title): \(value)" : showsTitle ? "" : title)
        .accessibilityLabel("\(title): \(value)")
    }

    private func face(_ value: String) -> some View {
        FilterFace(title: showsTitle ? title : nil, value: value, active: marksChoice && value != "Any", quiet: quiet ? title : nil)
    }
}

struct FilterFace: View {
    /// Around a quiet label: room for the pointer, with the label's own place unchanged.
    static let quietMargin: CGFloat = 6

    let title: String?
    let value: String
    let active: Bool
    /// The filter's name, on a face drawn as a plain label: the name alone until something is chosen, then the value alone in the accent.
    var quiet: String?
    @State private var hovering = false

    var body: some View {
        Group {
            if let quiet { quietFace(quiet) } else { boxedFace }
        }
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
    }

    private func quietFace(_ name: String) -> some View {
        HStack(spacing: 5) {
            Text(active ? value : name)
                .font(.ui(13, .medium))
                .foregroundStyle(active ? Palette.accentText : hovering ? Palette.label : Palette.label2)
                .lineLimit(1)
                .frame(maxWidth: 140)
            Image(systemName: "chevron.down")
                .font(.ui(9, .semibold))
                .foregroundStyle(active ? Palette.accentText : hovering ? Palette.label : Palette.label2)
        }
        .frame(height: 24)
        .padding(.horizontal, Self.quietMargin)
        .contentShape(Rectangle())
    }

    private var boxedFace: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        return HStack(spacing: 6) {
            words
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.label2)
                .lineLimit(1)
            Image(systemName: "chevron.down")
                .font(.ui(9, .bold))
                .foregroundStyle(Palette.label3)
        }
        .padding(.horizontal, 11)
        .frame(height: Metrics.filterHeight)
        .background(active ? Palette.accentTint : hovering ? Palette.raised2 : Palette.raised, in: shape)
        .overlay(shape.strokeBorder(active ? .clear : Palette.line2, lineWidth: 1))
        .contentShape(shape)
    }

    private var words: Text {
        let chosen = Text(value).foregroundStyle(active ? Palette.accentText : Palette.label)
        return Text("\(title.map { $0 + ": " } ?? "")\(chosen)")
    }
}

/// Company: a popover that searches every company by name or alias as you type.
struct CompanyFilter: View {
    let app: AppModel
    @Binding var selection: CatalogRepository.CompanyRow?
    /// Told when the picker opens and closes: its field needs every key while it is open.
    var openChanged: ((Bool) -> Void)?
    @State private var open = false
    @State private var text = ""
    @State private var matches: [CatalogRepository.CompanyRow] = []
    @FocusState private var focused: Bool

    var body: some View {
        Button { open.toggle() } label: {
            FilterFace(title: "Company", value: selection?.name ?? "Any", active: selection != nil, quiet: "Company")
        }
        .buttonStyle(.plain)
        .help(selection.map { "Company: \($0.name)" } ?? "")
        .accessibilityLabel("Company: \(selection?.name ?? "Any")")
        .onChange(of: open) { _, isOpen in openChanged?(isOpen) }
        // A page taken away never says the picker closed.
        .onDisappear { openChanged?(false) }
        .popover(isPresented: $open, arrowEdge: .bottom) {
            VStack(alignment: .leading, spacing: 0) {
                HStack(spacing: 8) {
                    Image(systemName: "magnifyingglass").foregroundStyle(Palette.label3)
                    PromptedField("Search companies", text: $text, prompt: "Search companies", well: false)
                        .font(.ui(13))
                        .focused($focused)
                        .onSubmit { if let first = matches.first { pick(first) } }
                }
                .padding(.horizontal, 12)
                .frame(height: 38)
                Hairline()
                ScrollView {
                    LazyVStack(alignment: .leading, spacing: 1) {
                        if selection != nil {
                            row(title: "Any company", selected: false) { pick(nil) }
                        }
                        ForEach(matches) { company in
                            row(title: company.name, selected: company.id == selection?.id) { pick(company) }
                        }
                        if matches.isEmpty {
                            Text("No company by that name")
                                .font(.ui(12.5))
                                .foregroundStyle(Palette.label3)
                                .padding(12)
                        }
                    }
                    .padding(5)
                }
                .frame(height: 280)
            }
            .frame(width: 260)
            .onAppear {
                focused = true
                matches = app.repo?.closestCompanies(search: text, limit: 60) ?? []
            }
            // Read once per keystroke, not on every draw.
            .onChange(of: text) { matches = app.repo?.closestCompanies(search: text, limit: 60) ?? [] }
        }
    }

    private func pick(_ company: CatalogRepository.CompanyRow?) {
        selection = company
        open = false
        text = ""
    }

    private func row(title: String, selected: Bool, action: @escaping () -> Void) -> some View {
        Button(action: action) {
            HStack {
                Text(title).lineLimit(1).help(title)
                Spacer()
                if selected { Image(systemName: "checkmark").font(.ui(11, .semibold)).foregroundStyle(Palette.accentText) }
            }
            .font(.ui(13))
            .foregroundStyle(Palette.label)
            .padding(.horizontal, 8)
            .frame(height: 28)
            .contentShape(Rectangle())
        }
        .buttonStyle(MenuRowStyle())
    }
}

struct MenuRowStyle: ButtonStyle {
    func makeBody(configuration: Configuration) -> some View { Row(configuration: configuration) }

    private struct Row: View {
        let configuration: Configuration
        @State private var hovering = false
        var body: some View {
            configuration.label
                .background((hovering || configuration.isPressed) ? Palette.accentTint : .clear, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                .onHover { hovering = $0 }
        }
    }
}

/// The column titles above the table, at the table's own column positions. Click one to sort.
private struct ExploreHeader: View {
    /// To its rule.
    private static let height: CGFloat = 25

    @Bindable var model: ExploreModel

    var body: some View {
        let grid = ExploreGrid(width: model.tableWidth, kind: model.kind, mixesSubjects: model.mixesSubjects, wide: ExploreLayout.Wide(category: model.category))
        ZStack(alignment: .topLeading) {
            if model.tableWidth > 0 {
                // Questions side by side each have their titles. Only the first says what order the list is in, and only it is read out.
                ForEach(0..<grid.columns, id: \.self) { column in
                    titles(grid.cell, note: column == 0 ? model.orderNote : nil)
                        .offset(x: grid.origin(of: column))
                        .accessibilityHidden(column > 0)
                }
            }
        }
        .frame(maxWidth: .infinity, alignment: .topLeading)
        .frame(height: Self.height, alignment: .top)
    }

    private func titles(_ layout: ExploreLayout, note: String?) -> some View {
        ZStack(alignment: .topLeading) {
            if model.isReview {
                label("Question", span: layout.title)
            } else {
                title("Question", .title, span: layout.title, note: note)
            }
            switch layout.kind {
            case .questions:
                title("Difficulty", .level, span: layout.level)
                if layout.showsCompanies { label("Companies", span: layout.companies) }
                if layout.showsLastAsked { title("Last asked", .lastAsked, span: layout.lastAsked) }
            case .stories:
                if layout.showsTopic { label("Topic", span: layout.topic) }
                label("Your story", span: layout.progress)
            case .cards:
                if layout.showsSubject { label("Subject", span: layout.subject) }
            }
            if layout.kind != .stories, layout.shows(.topic) { label("Topic", span: layout.lead) }
            if layout.shows(.asked) { label("Asked · 12 months", span: layout.asked) }
            if layout.shows(.trend) { label("By month", span: layout.trend) }
            switch layout.kind {
            case .questions, .stories: EmptyView()
            case .cards:
                if model.isReview {
                    label("Difficulty", span: layout.level)
                } else {
                    title("Difficulty", .level, span: layout.level)
                }
                label("Your mark", span: layout.progress)
            }
        }
    }

    private func label(_ text: String, span: ClosedRange<CGFloat>) -> some View {
        Text(text)
            .font(.ui(12.5))
            .foregroundStyle(Palette.label3)
            .lineLimit(1)
            .frame(width: span.upperBound - span.lowerBound, alignment: .leading)
            .offset(x: span.lowerBound)
    }

    /// A title you can click to sort by. `note` names the order the list is in, beside the title but not part of its name. An order by a column
    /// the table is too narrow to show is named there too, and clicking the note puts the list's own order back.
    private func title(_ text: String, _ column: ExploreModel.Column, span: ClosedRange<CGFloat>, note: String? = nil) -> some View {
        let arrow = model.arrow(for: column)
        let color = arrow == nil ? Palette.label3 : Palette.label
        let button = Button {
            withAnimation(.easeOut(duration: 0.15)) { model.sort(by: column) }
        } label: {
            HStack(spacing: 3) {
                Text(text)
                    .foregroundStyle(color)
                if let arrow { Text(arrow).font(.ui(10, .semibold)).foregroundStyle(color) }
            }
            .frame(maxWidth: note == nil ? .infinity : nil, alignment: .leading)
            .contentShape(Rectangle())
        }
        .buttonStyle(HoverLift())
        .help(model.sortHelp(column, name: text.lowercased()))
        .accessibilityLabel("Sort by \(text.lowercased())\(arrow == nil ? "" : arrow == "↓" ? ", descending" : ", ascending")")
        return HStack(spacing: 6) {
            button
            if let note { orderNote(note) }
        }
        .font(.ui(12.5))
        .lineLimit(1)
        .frame(width: span.upperBound - span.lowerBound, alignment: .leading)
        .offset(x: span.lowerBound)
    }

    @ViewBuilder private func orderNote(_ note: String) -> some View {
        let words = Text(note).foregroundStyle(Palette.label3.opacity(0.75))
        if model.sortsByHiddenColumn {
            Button {
                withAnimation(.easeOut(duration: 0.15)) { model.useDefaultOrder() }
            } label: {
                HStack(spacing: 4) {
                    words
                    Image(systemName: "xmark").font(.ui(8.5, .bold)).foregroundStyle(Palette.label3)
                }
                .contentShape(Rectangle())
            }
            .buttonStyle(HoverLift())
            .help("Put the list back in its own order")
            .accessibilityLabel("Sorted \(note). Put the list back in its own order")
        } else {
            words
        }
    }
}

extension View {
    /// On a sideways `ScrollView`: content that doesn't fit fades out at the edge where more of it waits,
    /// instead of ending cleanly or cutting a chip's name, and an edge with nothing beyond it stays sharp.
    /// That edge also gets a button: a mouse with no sideways scroll has no other way along it.
    func fadingEdges() -> some View {
        modifier(OverflowFade())
    }
}

private struct OverflowFade: ViewModifier {
    private static var width: CGFloat { 28 }
    @State private var overflow = Overflow()
    @State private var position = ScrollPosition(idType: String.self)
    /// Where the row is now, read when a button is clicked. Not state: it changes on every frame of a scroll.
    @State private var extent = ExtentBox()

    /// Whether the content reaches past each edge.
    struct Overflow: Equatable {
        var leading = false
        var trailing = false
    }

    struct Extent: Equatable {
        var offset: CGFloat = 0
        var shown: CGFloat = 0
        var whole: CGFloat = 0
    }

    final class ExtentBox {
        var now = Extent()
    }

    /// The arrow button's width, with a little air before the row fades in.
    private static var buttonLane: CGFloat { 24 }

    func body(content: Content) -> some View {
        content
            .scrollPosition($position)
            .onScrollGeometryChange(for: Extent.self) { geometry in
                Extent(offset: geometry.contentOffset.x + geometry.contentInsets.leading, shown: geometry.containerSize.width, whole: geometry.contentSize.width)
            } action: { _, now in
                extent.now = now
                let ends = ScrollOverflow.reaches(offset: now.offset, shown: now.shown, whole: now.whole)
                let reaches = Overflow(leading: ends.before, trailing: ends.after)
                if reaches != overflow { withAnimation(.easeOut(duration: 0.15)) { overflow = reaches } }
            }
            // The row stops short of a button rather than running under it, so a chip half hidden by the arrow is cut at the
            // lane's edge and a click on what shows of it reaches the chip, not the arrow.
            .padding(.leading, overflow.leading ? Self.buttonLane : 0)
            .padding(.trailing, overflow.trailing ? Self.buttonLane : 0)
            .mask {
                HStack(spacing: 0) {
                    // Nothing is drawn under a button, so a chip never shows around it or a count behind it.
                    if overflow.leading { Color.clear.frame(width: Self.buttonLane) }
                    LinearGradient(colors: [.black.opacity(0), .black], startPoint: .leading, endPoint: .trailing)
                        .frame(width: overflow.leading ? Self.width : 0)
                    Rectangle()
                    LinearGradient(colors: [.black, .black.opacity(0)], startPoint: .leading, endPoint: .trailing)
                        .frame(width: overflow.trailing ? Self.width : 0)
                    if overflow.trailing { Color.clear.frame(width: Self.buttonLane) }
                }
            }
            .overlay(alignment: .leading) {
                if overflow.leading { more("chevron.left", by: -0.7) }
            }
            .overlay(alignment: .trailing) {
                if overflow.trailing { more("chevron.right", by: 0.7) }
            }
    }

    private func more(_ symbol: String, by share: CGFloat) -> some View {
        Button {
            let now = extent.now
            let target = min(max(0, now.offset + now.shown * share), max(0, now.whole - now.shown))
            withAnimation(.easeOut(duration: 0.25)) { position.scrollTo(x: target) }
        } label: {
            Image(systemName: symbol)
                .font(.ui(10, .bold))
                .foregroundStyle(Palette.label2)
                .frame(width: 22, height: 22)
                .background(Palette.raised, in: Circle())
                .overlay(Circle().strokeBorder(Palette.line2, lineWidth: 1))
                .contentShape(Circle())
        }
        .buttonStyle(HoverLift())
        .help("Show more")
        .accessibilityLabel("Show more")
        .transition(.opacity)
    }
}

/// Whether content reaches past each end of the part of it that is shown.
enum ScrollOverflow {
    static func reaches(offset: CGFloat, shown: CGFloat, whole: CGFloat) -> (before: Bool, after: Bool) {
        (offset > 0.5, offset + shown < whole - 0.5)
    }
}

extension View {
    /// On an up-and-down `ScrollView` whose scroll bar is hidden: an edge with more beyond it fades out, and one with nothing beyond stays sharp.
    func verticalFadingEdges() -> some View {
        modifier(VerticalOverflowFade())
    }
}

private struct VerticalOverflowFade: ViewModifier {
    private static let height: CGFloat = 40

    struct Overflow: Equatable {
        var top = false
        var bottom = false
    }

    @State private var overflow = Overflow()

    func body(content: Content) -> some View {
        content
            .onScrollGeometryChange(for: Overflow.self) { geometry in
                let ends = ScrollOverflow.reaches(offset: geometry.contentOffset.y + geometry.contentInsets.top, shown: geometry.containerSize.height,
                                                  whole: geometry.contentSize.height)
                return Overflow(top: ends.before, bottom: ends.after)
            } action: { _, now in
                withAnimation(.easeOut(duration: 0.15)) { overflow = now }
            }
            .mask {
                VStack(spacing: 0) {
                    LinearGradient(colors: [.black.opacity(0), .black], startPoint: .top, endPoint: .bottom)
                        .frame(height: overflow.top ? Self.height : 0)
                    Rectangle()
                    LinearGradient(colors: [.black, .black.opacity(0.08)], startPoint: .top, endPoint: .bottom)
                        .frame(height: overflow.bottom ? Self.height : 0)
                }
            }
    }
}

/// The search field: ⌘F focuses it, Escape clears it.
struct SearchWell: View {
    @Binding var text: String
    /// ⌘F asked for the search (`AppModel.searchFocusPending`), and no field has it yet.
    @Binding var focusPending: Bool
    /// Told when the field gains or loses the keyboard.
    var focusChanged: ((Bool) -> Void)?
    var prompt = "Search questions"
    var helpText = "Search this category (⌘F)"
    @FocusState private var focused: Bool

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        HStack(spacing: 8) {
            Image(systemName: "magnifyingglass").font(.ui(12)).foregroundStyle(Palette.label3).accessibilityHidden(true)
            PromptedField(prompt, text: $text, prompt: prompt, well: false)
                .font(.ui(13))
                .focused($focused)
                .onExitCommand { text = ""; focused = false }
            if !text.isEmpty {
                Button {
                    text = ""
                } label: {
                    Image(systemName: "xmark.circle.fill").foregroundStyle(Palette.label3)
                }
                .buttonStyle(.plain)
                .help("Clear the search")
            }
        }
        .padding(.leading, 13)
        .padding(.trailing, 8)
        // As tall as the icons beside it.
        .frame(height: 34)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.accent, lineWidth: 1.5).opacity(focused ? 1 : 0))
        .help(helpText)
        .animation(.easeOut(duration: 0.15), value: focused)
        .onChange(of: focused) { _, now in focusChanged?(now) }
        // A page taken away never says the field lost the keyboard.
        .onDisappear { focusChanged?(false) }
        .task(id: focusPending) { await takeFocus() }
    }

    /// ⌘F on another page brings Explore up with a new field; one already on screen gets the
    /// request where it is. A field arriving with its page can't hold the focus at first, and may be replaced as the page settles, so the request stays until a
    /// field has held the focus for a moment: one replaced on the way takes it up again. A
    /// second at most.
    private func takeFocus() async {
        guard focusPending else { return }
        var held = 0
        for _ in 0..<20 {
            if !focused { focused = true; held = 0 }
            try? await Task.sleep(for: .milliseconds(50))
            if Task.isCancelled { return }
            if focused { held += 1 }
            if held >= 2 { break }
        }
        focusPending = false
    }
}

/// Random: start a session on a question picked at random from the list on screen.
struct RandomMenu: View {
    @Bindable var app: AppModel
    let model: ExploreModel

    /// A room no listed question has is shown and can't be chosen, with the reason.
    private var items: [DropdownItem<SessionKind>] {
        let rooms: [(SessionKind, String)] = [
            (.practice, "Leans to ones you tried and didn't solve alone  ⌥⌘R"),
            (.learn, "Leans to ones you haven't started  ⌃⌘R"),
            (.interview, "Its name stays hidden until the report  ⌘R"),
        ]
        return rooms.map { kind, subtitle in
            let has = model.listedModes.contains(kind)
            var item = DropdownItem(id: kind, kind: .action, title: SessionKindTiles.title(kind), subtitle: has ? subtitle : "None of these has \(Self.noun(kind)) yet", systemImage: SessionKindTiles.symbol(kind))
            item.isEnabled = has
            return item
        }
    }

    private static func noun(_ kind: SessionKind) -> String {
        switch kind {
        case .interview: "an interview"
        case .practice: "a practice"
        case .learn: "a lesson"
        case .help: "help"
        }
    }

    /// What a list of stories or cards offers: there is one way to open one, and no room to choose.
    private var openOne: [DropdownItem<String>] {
        [DropdownItem(id: "open", kind: .action, title: ExploreText.openOneAtRandom(model.kind), subtitle: "Picked at random from the list below", systemImage: "arrow.up.forward.square")]
    }

    private var face: some View { RandomFace() }

    // The same control in every category, so the header doesn't change as you move between them.
    var body: some View {
        Group {
            if model.kind == .questions {
                Dropdown(title: "Random from the list below", items: items, selection: nil, listWidth: 300, filterable: false, identifier: "explore.random", chrome: false,
                         onChoose: { app.startRandom($0, among: model.listedEntries()) }) { face }
            } else {
                Dropdown(title: "Random from the list below", items: openOne, selection: nil, listWidth: 300, filterable: false, identifier: "explore.random", chrome: false,
                         onChoose: { _ in app.openRandomListed(ids: model.listedIDs(), title: model.categoryName) }) { face }
            }
        }
        .disabled(model.count == 0)
        .help("Random question")
    }
}
