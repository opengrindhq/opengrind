import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The interview feed: one column of posts, newest first, grouped by week and then by month. It starts on your companies (the goal's
/// and the pinned ones) when there are any, and narrows by the kind of round and the level. A post opens its own page, where its
/// rounds' notes are.
struct FeedView: View {
    @Bindable var app: AppModel
    @State private var filter: FeedFilter

    init(app: AppModel) {
        self.app = app
        // Coming back to the feed finds the narrowing it was left on.
        _filter = State(initialValue: FeedFilter(
            scope: app.memo("scope").flatMap(FeedFilter.Scope.init(rawValue:)) ?? (app.yourCompanies.isEmpty ? .all : .yours),
            kind: app.memo("kind").flatMap(FeedFilter.Kind.init(rawValue:)),
            level: app.memo("level")))
    }

    private var yours: Set<String> { app.yourCompanies }
    private var inScope: [Experience] { filter.inScope(app.feed, yours: yours, saved: app.savedFeed) }
    private var posts: [Experience] { filter.posts(app.feed, yours: yours, saved: app.savedFeed) }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            if app.feed.isEmpty {
                header
                    .padding(.horizontal, Metrics.pageMargin)
                    .padding(.top, Metrics.pageTop)
                Spacer()
                EmptyNote(systemImage: "waveform.path.ecg", title: "No interviews shared yet",
                          message: "The feed shows interviews people share here: the rounds, and the questions in each. Yours could be the first.") {
                    Button("Share your interview") { app.show(.share) }
                        .buttonStyle(.opengrind(.primary, .medium))
                }
                .frame(maxWidth: .infinity)
                Spacer()
                Spacer()
            } else {
                ScrollView {
                    VStack(alignment: .leading, spacing: 0) {
                        header
                        chips.padding(.top, 14)
                        if posts.isEmpty {
                            emptyNote.padding(.top, 24)
                        } else {
                            LazyVStack(alignment: .leading, spacing: 8) {
                                ForEach(FeedFilter.groups(posts), id: \.title) { group in
                                    SectionLabel(group.title)
                                        .padding(.top, 14)
                                        .padding(.bottom, 2)
                                    ForEach(group.posts) { post in
                                        FeedCard(app: app, experience: post) { app.open(.experience(post.id)) }
                                    }
                                }
                            }
                            .padding(.top, 6)
                        }
                    }
                    .frame(maxWidth: Self.width, alignment: .leading)
                    .padding(.horizontal, Metrics.pageMargin)
                    .padding(.top, Metrics.pageTop)
                    .padding(.bottom, 36)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .pageTopAsTitleBar()
                }
                .keepsScrollPlace(app, key: "scrollY.feed")
                .scrollEdgeEffectStyle(.soft, for: .top)
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .onChange(of: filter.scope) { filter.keepOnlyWhatIsIn(inScope) }
        .onChange(of: filter) {
            app.setMemo("scope", filter.scope.rawValue)
            app.setMemo("kind", filter.kind?.rawValue)
            app.setMemo("level", filter.level)
        }
    }

    /// The column's width at most: a card's questions and tip read in one glance.
    static let width: CGFloat = 760

    private var header: some View {
        HStack(alignment: .firstTextBaseline) {
            ScreenTitle(title: "Interviews")
            Spacer(minLength: 12)
            Button { app.show(.share) } label: {
                Label("Share yours", systemImage: "plus")
            }
            .buttonStyle(.opengrind(.secondary, .medium))
        }
    }

    private var chips: some View {
        WrappingRow(spacing: 6) {
            ForEach([FeedFilter.Scope.yours, .all], id: \.self) { scope in
                ShareChip(title: scope.title, isOn: filter.scope == scope) { filter.scope = scope }
            }
            ForEach(FeedFilter.Kind.allCases, id: \.self) { kind in
                ShareChip(title: kind.title, isOn: filter.kind == kind) { filter.kind = filter.kind == kind ? nil : kind }
            }
            levelMenu
            ShareChip(title: FeedFilter.Scope.saved.title, isOn: filter.scope == .saved, systemImage: filter.scope == .saved ? "bookmark.fill" : "bookmark") {
                filter.scope = filter.scope == .saved ? (yours.isEmpty ? .all : .yours) : .saved
            }
        }
    }

    private var levelMenu: some View {
        let levels = FeedFilter.levels(in: inScope)
        let items = [DropdownItem<String?>(id: nil, title: "Any level")] + levels.map { DropdownItem<String?>(id: $0, title: $0) }
        let on = filter.level != nil
        return Dropdown(title: "Level", items: items, selection: filter.level, listWidth: 160, filterable: levels.count > 10,
                        identifier: "Feed level", chrome: false, onChoose: { filter.level = $0 }) {
            HStack(spacing: 5) {
                Text(filter.level ?? "Any level")
                Image(systemName: "chevron.down").font(.ui(8.5, .bold))
            }
            .font(.ui(12.5, on ? .semibold : .medium))
            .foregroundStyle(on ? Palette.accentText : Palette.label2)
            .padding(.horizontal, 12)
            .frame(height: 28)
            .background(on ? Palette.accentTint : .clear, in: Capsule())
            .overlay(Capsule().strokeBorder(on ? Palette.accentRing : Palette.line2, lineWidth: 1))
            .contentShape(Capsule())
        }
    }

    /// Why this view has no posts, and the way out.
    @ViewBuilder private var emptyNote: some View {
        if filter.scope == .saved && inScope.isEmpty {
            EmptyNote(systemImage: "bookmark", title: "Nothing saved yet",
                      message: "Save a post from its page and it waits here.") {
                Button("Show all posts") { filter.scope = .all }.buttonStyle(.secondary)
            }
        } else if filter.scope == .yours && yours.isEmpty {
            EmptyNote(systemImage: "pin", title: "No companies of yours yet",
                      message: "Set a goal for a company, or pin one from its page, and its interviews gather here.") {
                Button("Show all posts") { filter.scope = .all }.buttonStyle(.secondary)
            }
        } else if inScope.isEmpty {
            EmptyNote(systemImage: "pin", title: "Nothing from your companies yet",
                      message: "Their interviews show here as people share them.") {
                Button("Show all posts") { filter.scope = .all }.buttonStyle(.secondary)
            }
        } else {
            EmptyNote(systemImage: "line.3.horizontal.decrease", title: "No posts match",
                      message: "Nothing in this view has that kind of round or level.") {
                Button("Clear filters") {
                    filter.kind = nil
                    filter.level = nil
                }
                .buttonStyle(.secondary)
            }
        }
    }
}

extension AppModel {
    /// The companies the feed starts on: the goal's, then the pinned ones.
    var yourCompanies: Set<String> {
        Set(progress.pinnedCompanies + [progress.goal?.company].compactMap { $0 }.filter { !$0.isEmpty })
    }
}

/// A post in the feed: the company and level, how long ago; then the questions asked,
/// "1 new" for ones the catalog doesn't have yet, and the number of rounds.
struct FeedRow: View {
    @Bindable var app: AppModel
    let experience: Experience
    var selected = false
    /// "now" for the share page's preview.
    var time: String?
    /// Off on a company's own page, where every row would repeat its name.
    var showsCompany = true
    var action: () -> Void = {}
    @State private var hovering = false

    /// The hover's reach past the text on each side.
    static let inset: CGFloat = 12

    var body: some View {
        Button(action: action) {
            FeedRowContent(app: app, experience: experience, time: time, showsCompany: showsCompany)
                .padding(.horizontal, Self.inset)
                .padding(.vertical, 11)
                .background(RowBackground(selected: selected, hovering: hovering, radius: 10))
                .overlay {
                    if selected {
                        RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.accentRing, lineWidth: 1)
                    }
                }
                .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}

/// The two lines of a feed row, without the row's button and background.
struct FeedRowContent: View {
    @Bindable var app: AppModel
    let experience: Experience
    var time: String?
    var showsCompany = true
    /// The questions may take two lines: the share page's narrow preview, where one line shows barely a name.
    var wraps = false

    var body: some View {
        VStack(alignment: .leading, spacing: 5) {
            HStack(spacing: 10) {
                if showsCompany {
                    let name = app.companyName(experience.company)
                    CompanyTile(name: name, size: 26)
                    Text(name)
                        .font(.ui(13, .semibold))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                        .layoutPriority(1)
                        .help(name)
                    if let rank = experience.rank {
                        Text(rank)
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                            .lineLimit(1)
                            .help(rank)
                    }
                } else {
                    let rank = experience.rank ?? "Interview"
                    Text(rank)
                        .font(.ui(13, .semibold))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                        .help(rank)
                }
                Spacer(minLength: 6)
                if app.isMine(experience.id) { Tag("Yours") }
                Text(time ?? Ago.day(experience.postedAt))
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .fixedSize()
                    .help(Format.dateTime(experience.postedAt))
            }
            summary
                .font(.ui(12))
                .padding(.leading, showsCompany ? 36 : 0)
        }
    }

    /// The questions, whole names only while they fit, then how many more, then just how many; "1 new" and the round count always show.
    @ViewBuilder private var summary: some View {
        let titles = questionTitles
        let new = experience.newQuestionCount
        let dot = Text("  ·  ").foregroundStyle(Palette.glyph3)
        if wraps {
            // A narrow preview gives each question its own line, so no dot is left at the end of one or at the start of the next.
            let shown = Array(titles.prefix(3))
            VStack(alignment: .leading, spacing: 1) {
                ForEach(Array(shown.enumerated()), id: \.offset) { _, title in
                    Text(title).foregroundStyle(Palette.label2).lineLimit(1).help(title)
                }
                if titles.count > shown.count {
                    Text("and \(titles.count - shown.count) more").foregroundStyle(Palette.label3)
                }
                Text("\(new > 0 ? Text("\(new) new").foregroundStyle(Palette.accentText) : Text(""))\(new > 0 ? dot : Text(""))\(Text(experience.roundCountText).foregroundStyle(Palette.label3))")
                    .lineLimit(1)
                    .help(new > 0 ? Self.newHelp(new) : "")
            }
            .frame(maxWidth: .infinity, alignment: .leading)
        } else {
            // Every name, then one fewer each time, then the count, so no name is cut. A post's lone round name, which is short, is the only one that can give up its end.
            ViewThatFits(in: .horizontal) {
                ForEach(Self.namesShown(titles.count), id: \.self) { shown in
                    HStack(spacing: 0) {
                        if !titles.isEmpty {
                            middotted(Array(titles.prefix(shown)), color: Palette.label2)
                                .lineLimit(1)
                                .truncationMode(.tail)
                        }
                        if titles.count > shown {
                            Text("\(dot)\(Text("and \(titles.count - shown) more").foregroundStyle(Palette.label3))").fixedSize()
                        }
                        newAndRounds(new: new, dot: dot, afterSomething: !titles.isEmpty)
                    }
                }
                if let count = Self.countInsteadOfNames(titles: titles, questionIDs: experience.questionIDs) {
                    HStack(spacing: 0) {
                        Text(count).foregroundStyle(Palette.label2).fixedSize()
                        newAndRounds(new: new, dot: dot, afterSomething: true)
                    }
                }
            }
            .help(titles.joined(separator: ", "))
        }
    }

    private func newAndRounds(new: Int, dot: Text, afterSomething: Bool) -> some View {
        Group {
            if new > 0 {
                Text("\(afterSomething ? dot : Text(""))\(Text("\(new) new").foregroundStyle(Palette.accentText))")
                    .help(Self.newHelp(new))
            }
            Text("\(dot)\(Text(experience.roundCountText).foregroundStyle(Palette.label3))")
        }
        .fixedSize()
    }

    /// What the row says when not even one whole name fits. A post with no questions of its own shows a round's name, which isn't a question to count.
    static func countInsteadOfNames(titles: [String], questionIDs: [String]) -> String? {
        titles.isEmpty || questionIDs.isEmpty ? nil : Format.count(titles.count, "question")
    }

    /// What "1 new" means, on the word itself.
    static func newHelp(_ count: Int) -> String {
        count == 1 ? "1 question here isn't in Explore yet" : "\(count) questions here aren't in Explore yet"
    }

    /// How many names each try at the one line shows, most first. Always one try, even with no names.
    static func namesShown(_ count: Int) -> [Int] { Array(stride(from: max(count, 1), through: 1, by: -1)) }

    /// The question names, each once; a post with none of its own says what its first round was.
    private var questionTitles: [String] {
        var titles: [String] = []
        for id in experience.questionIDs {
            let title = app.entry(id)?.title ?? app.companyName(id)
            if !titles.contains(title) { titles.append(title) }
        }
        if titles.isEmpty && experience.newQuestionCount == 0 { titles.append(experience.rounds.first.map(RoundWords.title(of:)) ?? "Interview") }
        return titles
    }
}
