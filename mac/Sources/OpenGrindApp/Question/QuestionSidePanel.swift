import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Beside the tabs: your status (and a mark you set by hand), the lists it's in and a way to
/// add it to yours, the variants companies asked, and related questions.
struct QuestionSidePanel: View {
    @Bindable var app: AppModel
    let entry: CatalogEntry
    let sightings: [Sighting]?

    var body: some View {
        // A wider rail lays its blocks out across, so a wide window has no blank half.
        PageMasonry(minimum: 260, spacing: 32) {
            statusSection
            QuestionListsSection(app: app, entry: entry)
            if !variants.isEmpty { variantsSection }
            if !related.isEmpty { relatedSection }
        }
    }

    // MARK: Status

    private var statusSection: some View {
        let status = app.status(of: entry.id)
        return VStack(alignment: .leading, spacing: 8) {
            RailHeading(title: "Your status") {
                if entry.isPlayable { markMenu }
            }
            HStack(spacing: 8) {
                StatusGlyph(status: status, reported: !entry.isPlayable)
                Text(entry.isPlayable ? status.title : "Can't be practiced yet")
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
            }
            if let statusDetail {
                Text(statusDetail)
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
            }
        }
    }

    /// "2 attempts · 3 days ago". With no attempts there is nothing more to say than the status, except that an unmarked question may have no write-up.
    private var statusDetail: String? {
        let attempts = QuestionAttempts.rows(app.history, question: entry.id)
        if let last = attempts.first {
            return "\(attempts.count) attempt\(attempts.count == 1 ? "" : "s") · \(Ago.day(last.date))"
        }
        return entry.isPlayable || app.progress.marks[entry.id] != nil ? nil : "No write-up yet."
    }

    private var markMenu: some View {
        let mark = app.progress.marks[entry.id]?.status
        var items = QuestionStatus.allCases.map { DropdownItem(id: $0.rawValue, title: $0.title) }
        if mark != nil {
            items.append(DropdownItem(id: "clear", kind: .action, title: "Clear my mark", subtitle: "Back to what History says",
                                      systemImage: "arrow.uturn.backward", group: "clear"))
        }
        return Dropdown(
            title: "Mark as", items: items, selection: mark?.rawValue, listWidth: 200, filterable: false, chrome: false,
            onChoose: { choice in
                app.setMark(QuestionStatus(rawValue: choice), on: entry.id)
            }
        ) {
            MenuFace(text: "Mark")
        }
        .help("Set your status by hand")
    }

    // MARK: Variants

    /// Distinct variants across every sighting, most asked first.
    private var variants: [(text: String, count: Int)] { Self.variants(in: sightings) }

    /// None while the sightings load, and the section only shows with one, so it doesn't flash in and out.
    static func variants(in sightings: [Sighting]?) -> [(text: String, count: Int)] {
        var counts: [String: (text: String, count: Int)] = [:]
        for sighting in sightings ?? [] {
            guard let raw = sighting.variant?.trimmingCharacters(in: .whitespacesAndNewlines), !raw.isEmpty else { continue }
            let key = raw.lowercased()
            counts[key, default: (raw.prefix(1).uppercased() + raw.dropFirst(), 0)].count += 1
        }
        return counts.values.sorted { $0.count != $1.count ? $0.count > $1.count : $0.text < $1.text }
    }

    private var variantsSection: some View {
        VStack(alignment: .leading, spacing: 8) {
            SectionLabel("Variants asked")
            ForEach(variants, id: \.text) { variant in
                HStack(alignment: .firstTextBaseline, spacing: 6) {
                    Text(variant.text)
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }

    // MARK: Related

    private var related: [(entry: CatalogEntry, relation: String)] {
        entry.related.compactMap { item in app.entry(item.id).map { ($0, item.relation.replacingOccurrences(of: "-", with: " ")) } }
    }

    private var relatedSection: some View {
        VStack(alignment: .leading, spacing: 8) {
            SectionLabel("Related")
            ForEach(related, id: \.entry.id) { item in
                SideLink {
                    app.openQuestion(item.entry.id)
                } label: {
                    VStack(alignment: .leading, spacing: 1) {
                        Text(item.entry.title).foregroundStyle(Palette.accentText)
                        Text(item.relation).font(.ui(11)).foregroundStyle(Palette.label3)
                    }
                }
            }
        }
    }
}

/// A rail block's heading and its control, at the far end of an ordinary rail. A wide block doesn't take the control away from its heading.
struct RailHeading<Control: View>: View {
    static var longestGap: CGFloat { 160 }

    let title: String
    @ViewBuilder let control: Control

    var body: some View {
        HStack(spacing: 0) {
            SectionLabel(title)
            Spacer(minLength: 8).frame(maxWidth: Self.longestGap)
            control
        }
    }
}

/// How much of a long list shows before a button for the rest: `short`, but a row or two over that shows whole, since a button would take the room of what it hides.
enum ShortList {
    static func count(of total: Int, short: Int) -> Int { total <= short + 2 ? total : short }
}

/// The lists a question is in, the ones that matter most first: the ones you pinned or work from and your own, then the lists of
/// companies you pinned, then the most specific. Of hand-made lists that is the shortest; of company lists, the company that
/// asked this question most, since a short list at a company nobody asks about says little. A question can be in thirty or more.
enum QuestionListOrder {
    typealias Item = (list: ListView, group: String?)

    /// How many show before "Show all".
    static let shortCount = 5

    static func ranked(_ lists: [Item], first: Set<String>, companies: Set<String>, timesAsked: (String) -> Int) -> [Item] {
        func company(_ list: ListView) -> String? { list.list.rule?.company ?? AppModel.planCompany(list.id) }
        func tier(_ list: ListView) -> Int {
            if first.contains(list.id) || list.isMine { return 0 }
            guard let company = company(list) else { return 2 }
            return companies.contains(company) ? 1 : 3
        }
        func asked(_ list: ListView) -> Int { company(list).map(timesAsked) ?? 0 }
        return lists.sorted { a, b in
            if tier(a.list) != tier(b.list) { return tier(a.list) < tier(b.list) }
            if asked(a.list) != asked(b.list) { return asked(a.list) > asked(b.list) }
            if a.list.items.count != b.list.items.count { return a.list.items.count < b.list.items.count }
            return a.list.name.localizedCaseInsensitiveCompare(b.list.name) == .orderedAscending
        }
    }

    static func shortList(_ ranked: [Item]) -> [Item] {
        Array(ranked.prefix(ShortList.count(of: ranked.count, short: shortCount)))
    }
}

/// The lists a question is in, the ones that matter most first, and a way to add it to yours.
struct QuestionListsSection: View {
    @Bindable var app: AppModel
    let entry: CatalogEntry
    @State private var showsAllLists = false

    var body: some View {
        let evidence = app.questionEvidence(entry.id)
        let lists = QuestionListOrder.ranked(
            app.lists(containing: entry.id), first: Set(app.progress.pinnedLists + [app.progress.goal?.list].compactMap { $0 }),
            companies: Set(app.progress.pinnedCompanies + [app.progress.goal?.company].compactMap { $0 })) { evidence?.companies[$0]?.n ?? 0 }
        let short = QuestionListOrder.shortList(lists)
        let shown = showsAllLists ? lists : short
        VStack(alignment: .leading, spacing: 8) {
            SectionLabel("In lists")
            if lists.isEmpty {
                Text("Not in a list yet.")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label3)
            }
            VStack(alignment: .leading, spacing: 0) {
                ForEach(shown, id: \.list.id) { item in
                    SideLink {
                        app.open(.list(item.list.id))
                    } label: {
                        VStack(alignment: .leading, spacing: 1) {
                            let name = app.shortName(of: item.list)
                            Text(name).foregroundStyle(Palette.label).lineLimit(1).help(item.list.name)
                            if let group = item.group {
                                Text(group).font(.ui(11)).foregroundStyle(Palette.label3).lineLimit(1).help(group)
                            }
                        }
                    }
                }
                if short.count < lists.count {
                    Button(showsAllLists ? "Show fewer" : "Show all \(lists.count)") {
                        withAnimation(.easeOut(duration: 0.18)) { showsAllLists.toggle() }
                    }
                    .buttonStyle(.plain)
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.accentText)
                    .padding(.top, 5)
                }
            }
            AddToListMenu(app: app, id: entry.id).padding(.top, 6)
        }
    }
}

/// "Add to list ⌄": a card of your lists, ticked where the question is. A tick puts it in or takes it out at once and the card stays, so a
/// question goes on several lists in one visit.
struct AddToListMenu: View {
    @Bindable var app: AppModel
    let id: String
    /// The quiet face, for a row of small controls.
    var compact = false
    /// Says when the card comes and goes, for a page with keys of its own.
    var opened: (Bool) -> Void = { _ in }
    @State private var isOpen = false

    var body: some View {
        face
            // A list can't be saved while progress is read-only.
            .disabled(app.progressIsReadOnly)
            .cardPopover(isPresented: $isOpen, edge: compact ? .trailing : .leading) { AddToListCard(app: app, id: id) { isOpen = false } }
            .onChange(of: isOpen) { opened(isOpen) }
            .onDisappear { if isOpen { opened(false) } }
    }

    @ViewBuilder private var face: some View {
        if compact {
            Button { isOpen.toggle() } label: { MenuFace(text: "Add to list") }.buttonStyle(.plain)
        } else {
            Button { isOpen.toggle() } label: {
                HStack(spacing: 7) {
                    Text("Add to list")
                    Image(systemName: "chevron.down").font(.ui(9, .bold)).foregroundStyle(Palette.accentText)
                }
            }
            .buttonStyle(.opengrind(isOpen ? .open : .secondary, .regular))
        }
    }
}

/// One of your lists in Add to list, and whether it has the question.
struct AddToListRow: Identifiable, Equatable {
    var id: String
    var name: String
    var has: Bool

    /// Your lists newest first, as the Lists page has them.
    static func of(_ mine: [CatalogLists.List], question: String) -> [AddToListRow] {
        mine.reversed().map { list in AddToListRow(id: list.id, name: list.name, has: list.allItems.contains { $0.id == question }) }
    }
}

struct AddToListCard: View {
    @Bindable var app: AppModel
    let id: String
    let close: () -> Void
    private static let rowHeight: CGFloat = 34
    /// Eight lists and half of the next, which says there are more.
    private static let longest = rowHeight * 8.5

    var body: some View {
        let rows = AddToListRow.of(app.progress.myLists, question: id)
        VStack(alignment: .leading, spacing: 0) {
            if !rows.isEmpty {
                ScrollView {
                    VStack(spacing: 0) {
                        ForEach(rows) { row in
                            CheckLine(title: row.name, isOn: row.has) { app.setInMyList(row.id, question: id, !row.has) }.help(row.name)
                        }
                    }
                }
                .scrollBounceBehavior(.basedOnSize)
                .frame(height: min(CGFloat(rows.count) * Self.rowHeight, Self.longest))
                CardMenuRule()
            }
            NewListLine {
                close()
                app.listSheet = .newList(adding: id)
            }
        }
        .padding(.vertical, 8)
        .padding(.horizontal, 6)
        .frame(width: 232)
    }

    private struct NewListLine: View {
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
            Button(action: action) {
                HStack(spacing: 10) {
                    Image(systemName: "plus").font(.ui(11.5, .bold)).frame(width: 17)
                    Text("New list…").font(.ui(13.5, .medium))
                    Spacer(minLength: 0)
                }
                .foregroundStyle(Palette.accentText)
                .padding(.horizontal, 8)
                .frame(height: AddToListCard.rowHeight)
                .background(hovering ? Palette.fill : .clear, in: shape)
                .contentShape(shape)
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
        }
    }
}

extension AppModel {
    /// A tick on Add to list: the question goes into the list or comes out of it.
    func setInMyList(_ list: String, question: String, _ isIn: Bool) {
        guard !progressIsReadOnly else { return }
        if isIn { addToMyList(list, question: question) } else { removeFromMyList(list, question: question) }
    }
}

/// A quiet text face for a dropdown in a side panel.
struct MenuFace: View {
    let text: String
    @State private var hovering = false
    @Environment(\.isEnabled) private var isEnabled

    var body: some View {
        HStack(spacing: 3) {
            Text(text)
            Image(systemName: "chevron.down").font(.ui(8.5, .bold))
        }
        .font(.ui(11.5, .medium))
        .foregroundStyle(hovering ? Palette.accentText : Palette.label2)
        .padding(.horizontal, 6)
        .frame(height: 20)
        .background(hovering ? Palette.fill : .clear, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
        .contentShape(Rectangle())
        .opacity(isEnabled ? 1 : 0.45)
        .onHover { hovering = $0 && isEnabled }
    }
}

/// A row in the side panel that opens something: full width, a faint fill on hover.
struct SideLink<Label: View>: View {
    let action: () -> Void
    @ViewBuilder var label: Label
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            HStack(spacing: 4) {
                label
                    .font(.ui(12.5))
                    .lineLimit(2)
                    .multilineTextAlignment(.leading)
                Spacer(minLength: 4)
                Image(systemName: "chevron.right")
                    .font(.ui(9, .semibold))
                    .foregroundStyle(Palette.label3)
                    .opacity(hovering ? 1 : 0)
            }
            .padding(.horizontal, 6)
            .padding(.vertical, 4)
            .background(hovering ? Palette.fill2 : .clear, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .padding(.horizontal, -6)
        .onHover { hovering = $0 }
    }
}
