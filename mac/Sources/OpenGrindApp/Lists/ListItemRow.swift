import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// How an open list shares its page. Pure, so it is tested without a window.
struct ListPageLayout: Equatable {
    /// The column with the count done and the map; 0 when the page has no room for it.
    var side: CGFloat
    var gap: CGFloat
    /// The rows' own width.
    var list: CGFloat
    /// The page is too narrow for the side column, so its count is a line under the name.
    var showsTotals: Bool
    /// The buttons over the rows say less.
    var isShort: Bool

    /// `page` is the whole page's width, and `room` what an open card's panel leaves of it. The count never comes under the name because
    /// a card opened: that would move every row under the pointer.
    init(page: CGFloat, room: CGFloat) {
        let content = page - 2 * Metrics.pageMargin, here = room - 2 * Metrics.pageMargin
        let isNarrow = here < 1000
        let hasSide = here >= 780
        side = hasSide ? (isNarrow ? 248 : 300) : 0
        gap = hasSide ? (isNarrow ? 32 : 40) : 0
        list = max(0, here - side - gap)
        showsTotals = content < 780
        isShort = isNarrow
    }

    /// The columns after a row's name. One with no room is 0 wide and not drawn: the name needs it more.
    func columns(isMine: Bool, showsCompanies: Bool) -> (topic: CGFloat, companies: CGFloat) {
        let hasRoom = list >= 480
        // The names of a card's topics are long, and here they have the companies' room too.
        guard showsCompanies else { return (hasRoom ? (isShort ? 180 : 230) : 0, 0) }
        if isShort { return (0, hasRoom ? 150 : 0) }
        return isMine ? (150, 176) : (156, 180)
    }
}

extension EnvironmentValues {
    /// Set above the rows, so a live resize or a card opening redraws only those on screen.
    @Entry var listPageLayout = ListPageLayout(page: 1204, room: 1204)
}

/// The cross at the end of a row of yours. Nothing is asked first: the question is still there to add again.
private struct TakeOutButton: View {
    static let label = "Take it out of this list"
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button { RowClick.onFirst(action) } label: {
            Image(systemName: "xmark").font(.ui(10.5, .semibold)).foregroundStyle(Palette.label2)
                .frame(width: 26, height: 26)
                .background(hovering ? Palette.fill : .clear, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
                .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help(Self.label)
        .accessibilityLabel(Self.label)
    }
}

/// A question in a list: whether you've done it, its name, what it is about, who asks it and how hard it is. The whole row opens it.
struct ListItemRow: View {
    static let inset: CGFloat = 12
    static let height: CGFloat = 44

    @Bindable var app: AppModel
    let id: String
    var tier: CatalogLists.Tier?
    /// The list the row is on, which a finished practice steps on through.
    var listID: String?
    /// Whether the list has the column of companies at all. Decided for the list, so a row with no company to name still lines up with those that have one.
    var showsCompanies = true
    /// The section inside its section that the row is in. With none, the row says the question's own topic.
    var topic: String?
    /// The heading over the row: a topic that only repeats it is left out.
    var heading: String?
    /// A rule over the row; the first of a section has none.
    var hasRule = true
    /// The rows on screen in their order, and the list's name: what a card or a story opened here steps through.
    var shown: [String] = []
    var listTitle: String?
    /// Each question's place on a list with no sections, which a card or story opened here counts by.
    var places: [String: Int] = [:]
    /// The list is yours, so its rows keep a place for the cross.
    var isMine = false
    var onRemove: (() -> Void)?
    @Environment(\.listPageLayout) private var layout
    @State private var hovering = false

    static func showsTopic(_ topic: String, under heading: String?) -> Bool { heading?.caseInsensitiveCompare(topic) != .orderedSame }

    /// `toggles`: a click on the open card's row closes it. A menu's Open only ever opens.
    private func open(toggles: Bool = true) {
        if let listID { app.openListRow(id, listID: listID, among: shown, title: listTitle, toggles: toggles, places: places) } else { app.openQuestion(id) }
    }

    var body: some View {
        if let entry = app.entry(id) {
            let state = app.roomState(of: id, domain: entry.domain)
            let isDone = app.isDone(id)
            let columns = layout.columns(isMine: isMine, showsCompanies: showsCompanies)
            let about = topic ?? entry.topics.first.map(app.topicName) ?? ""
            let names = showsCompanies ? app.topCompanies(id) ?? "" : ""
            Button { RowClick.onFirst { open() } } label: {
                HStack(spacing: 14) {
                    QuestionGlyph(app: app, id: id, domain: entry.domain, reported: !entry.isPlayable, size: 18).frame(width: 20)
                    HStack(spacing: 8) {
                        Text(entry.title)
                            .font(.ui(14.5, isDone ? .medium : .semibold)).tracking(-0.17)
                            .foregroundStyle(isDone ? Palette.label3 : Palette.label)
                            .lineLimit(1).layoutPriority(1).help(entry.title)
                        // Core is what most questions are; only a Stretch one is marked.
                        if tier == .stretch { TierTag(tier: .stretch) }
                        if entry.offersAI { WithAIMark(compact: true) }
                        if !entry.isPlayable { QuestionStatusTag(status: entry.status) }
                    }
                    .frame(maxWidth: .infinity, alignment: .leading)
                    if columns.topic > 0 { column(Self.showsTopic(about, under: heading) ? about : "", width: columns.topic, help: about) }
                    if columns.companies > 0 { column(HomeQuestionRow.companies(names, room: columns.companies), width: columns.companies, help: names) }
                    Group {
                        if let state { RoomStateLabel(state: state) } else { DifficultyPill(difficulty: entry.difficulty) }
                    }
                    .frame(width: 70, alignment: .leading)
                    // With the row's own margin, the cross's place: showing it moves nothing.
                    if isMine { Color.clear.frame(width: 12, height: 1) }
                }
                .padding(.horizontal, Self.inset)
                .frame(height: Self.height)
                .background { CardRowLight(app: app, id: id, hover: hovering ? Palette.raised : nil, cornerRadius: 10) }
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .accessibilityElement(children: .ignore)
            .accessibilityLabel(spoken(entry, state: state, about: about, names: names))
            .accessibilityAddTraits(.isButton)
            .overlay(alignment: .top) {
                if hasRule { Hairline().padding(.leading, 46).padding(.trailing, Self.inset).opacity(hovering ? 0 : 1) }
            }
            .overlay(alignment: .trailing) {
                if let onRemove, hovering { TakeOutButton(action: onRemove).padding(.trailing, 5) }
            }
            .onHover { hovering = $0 }
            .accessibilityActions { if let onRemove { Button(TakeOutButton.label, action: onRemove) } }
            .animation(.easeOut(duration: 0.12), value: hovering)
            .contextMenu {
                QuestionContextMenu(app: app, id: id, entry: entry, open: { open(toggles: false) }, beforeSession: { open(toggles: false) }, onRemove: onRemove)
            }
        }
    }

    private func column(_ text: String, width: CGFloat, help: String) -> some View {
        Text(text).font(.ui(13)).foregroundStyle(Palette.label2).lineLimit(1).frame(width: width, alignment: .leading).help(help)
    }

    private func spoken(_ entry: CatalogEntry, state: RoomState?, about: String, names: String) -> String {
        [entry.title, state?.description ?? app.status(of: id).title, state == nil ? Format.difficulty(entry.difficulty) : "",
         tier == .stretch ? "Stretch" : "", about, names.isEmpty ? "" : "asked at \(names)"]
            .filter { !$0.isEmpty }.joined(separator: ", ")
    }
}
