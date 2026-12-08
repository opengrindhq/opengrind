import AppKit
import OpenGrindSession
import SwiftUI

/// Where Explore's columns sit at a width. The table's rows and the SwiftUI header above them
/// both lay out from this, so they always line up.
///
/// The table reaches the panel's right edge, and its rows stop short of it: the last
/// `trailing` points are the scroll bar's lane, clear of any row, so the bar can be grabbed
/// without lighting or opening a question.
struct ExploreLayout: Equatable {
    /// Code, queries and designs are solved and have a difficulty. Stories are written, so their rows show the topic and where
    /// you stand. Cards are marked, and the column beside them names their subject, so they show the difficulty and the mark; a list
    /// that mixes subjects, which no lit row names, shows each card's subject too (`mixesSubjects`).
    enum Kind: Equatable {
        case questions, stories, cards

        init(category: String) {
            switch category {
            case "behavioural": self = .stories
            case "fundamentals": self = .cards
            default: self = .questions
            }
        }
    }

    var width: CGFloat
    var kind = Kind.questions
    /// Cards from several subjects: Review, or a search across Fundamentals.
    var mixesSubjects = false
    /// What this subject's rows add as they widen.
    var wide = Wide()

    /// What a row can add as it widens.
    enum Extra: Equatable { case topic, asked, trend }

    /// A subject's extras, most useful first. A field is offered only where most of its subject's rows have a value (
    /// note of 11 Nov): SQL has almost no reports, so it gets only the topic, and a story's row shows its topic already. Build has six
    /// topics and nearly every question has all three formats, so neither would tell one row from the next.
    struct Wide: Equatable {
        var extras: [Extra] = []

        init(extras: [Extra] = []) { self.extras = extras }

        init(category: String) {
            switch category {
            case "dsa": extras = [.topic, .asked, .trend]
            case "system-design": extras = [.topic, .asked]
            case "build": extras = [.asked]
            case "sql": extras = [.topic]
            case "behavioural": extras = [.asked]
            case "fundamentals": extras = [.topic, .asked]
            default: extras = []
            }
        }
    }

    /// The row widths at which a row takes its first, second and third extra.
    static let extraSteps: [CGFloat] = [1_040, 1_340, 1_640]
    static let askedWidth: CGFloat = 150
    static let trendWidth: CGFloat = 84

    func shows(_ extra: Extra) -> Bool {
        guard let index = wide.extras.firstIndex(of: extra), index < Self.extraSteps.count else { return false }
        return width >= Self.extraSteps[index]
    }

    /// Any extra is drawn, so the companies keep their base width and the rest goes to the extras and the name.
    private var showsExtras: Bool { !wide.extras.isEmpty && width >= Self.extraSteps[0] }

    static let inset: CGFloat = 16
    /// From the row's content to the table's right edge, the scroll bar's lane included; the
    /// page's other rules end as far from the panel's edge.
    static let trailing = Metrics.pageMargin
    /// The scroll bar's lane at the right edge, where rows neither light up nor take clicks.
    static let lane: CGFloat = 16
    static let gap: CGFloat = 16
    static let rowHeight: CGFloat = 44

    /// The tallest whole number of rows that fits.
    static func wholeRows(in height: CGFloat) -> CGFloat { max(rowHeight, floor(height / rowHeight) * rowHeight) }

    /// The least left under the last row, so its rule never sits on the page's edge.
    static let footRoom: CGFloat = 10

    /// How tall the table is in the room under the column titles.
    static func tableHeight(in room: CGFloat) -> CGFloat { wholeRows(in: room - footRoom) }

    static let subjectColumnGap: CGFloat = 36
    /// The least a table keeps beside the column of subjects while a card is open. Below that the column gives way.
    static let leastTableBesideCard: CGFloat = 440

    /// How wide the column of subjects is. Measured on the page as if no card were open, so opening one doesn't change it.
    static func subjectColumnWidth(content: CGFloat, kind: Kind) -> CGFloat {
        let share: CGFloat = kind == .cards ? 0.2 : 0.16
        return min(280, max(kind == .cards ? 210 : 200, content * share))
    }

    /// Whether the column stays beside the table. `main` is the width the page has beside a card, which hiding the column
    /// doesn't change, so this can't flip back and forth.
    static func subjectColumnFits(main: CGFloat, column: CGFloat, cardOpen: Bool) -> Bool {
        !cardOpen || main - 2 * Metrics.pageMargin - column - subjectColumnGap >= leastTableBesideCard
    }

    var showsCompanies: Bool { kind == .questions && width >= 560 }
    var showsLastAsked: Bool { kind == .questions && width >= 720 }
    var showsTopic: Bool { kind == .stories && width >= 520 }
    /// Narrower than this the card's name would be too short to read; the open card's eyebrow still names its subject.
    var showsSubject: Bool { kind == .cards && mixesSubjects && width >= 560 }

    /// Between a card's columns. A pill and a mark are short, so the room they don't use goes to the name, as drawn.
    private var columnGap: CGFloat { kind == .cards ? 12 : Self.gap }

    /// What a row's tooltip says: the texts drawn too wide for their column, whole. Nil when none is cut.
    static func tooltip(_ columns: [(text: String, width: CGFloat, room: ClosedRange<CGFloat>)]) -> String? {
        let cut = columns.filter { $0.width > $0.room.upperBound - $0.room.lowerBound }.map(\.text)
        return cut.isEmpty ? nil : cut.joined(separator: "\n")
    }

    /// A row's tooltip: every text it draws in a column of its own, whole, if that column cut it.
    @MainActor func tooltip(title: String, companies: String, subject: String, topic: String, lead: String = "") -> String? {
        var columns = [(text: title, width: ExploreDrawing.width(title, font: ExploreDrawing.titleFont), room: self.title)]
        func add(_ text: String, shown: Bool, room: ClosedRange<CGFloat>) {
            guard shown, !text.isEmpty else { return }
            columns.append((text: text, width: ExploreDrawing.width(text, font: ExploreDrawing.bodyFont), room: room))
        }
        add(subject, shown: showsSubject, room: self.subject)
        add(topic, shown: showsTopic, room: self.topic)
        add(companies, shown: showsCompanies, room: self.companies)
        add(lead, shown: kind != .stories && shows(.topic), room: self.lead)
        return Self.tooltip(columns)
    }

    /// A comma list cut to the names that fit whole, so none ends in the middle of a word. The first stays even if it alone is too wide.
    /// Every row that names companies writes them this way.
    static func wholeNames(_ list: String, room: CGFloat, width: (String) -> CGFloat) -> String {
        guard width(list) > room else { return list }
        let names = list.components(separatedBy: ", ")
        for count in stride(from: names.count - 1, to: 0, by: -1) {
            let shorter = names.prefix(count).joined(separator: ", ")
            if width(shorter) <= room { return shorter }
        }
        return names[0]
    }

    /// How far a row's content sits inside its lit background and its rule, as on a list's page.
    static let contentInset: CGFloat = 10
    /// The row's lit background: the same span as its rule, so it never reaches past it (as a list's row).
    var highlight: ClosedRange<CGFloat> { Self.inset...(width - Self.trailing) }
    var status: ClosedRange<CGFloat> { (Self.inset + Self.contentInset)...(Self.inset + Self.contentInset + 16) }
    /// Where a row's content stops.
    private var end: CGFloat { width - Self.trailing - Self.contentInset }
    private var rowWidth: CGFloat { width - Self.inset - Self.trailing - 2 * Self.contentInset }
    var lastAsked: ClosedRange<CGFloat> { showsLastAsked ? (end - 104)...end : end...end }
    var companies: ClosedRange<CGFloat> {
        let end = showsLastAsked ? lastAsked.lowerBound - Self.gap : end
        let base = min(260, max(150, width * 0.22))
        let span = showsExtras ? base : TableColumns.companies(base: base, rowWidth: rowWidth)
        return showsCompanies ? (end - span)...end : end...end
    }
    /// Questions: the last 12 months' reports as marks, before the companies.
    var trend: ClosedRange<CGFloat> {
        let anchor = companies.lowerBound
        return shows(.trend) ? (anchor - Self.gap - Self.trendWidth)...(anchor - Self.gap) : anchor...anchor
    }
    /// Times asked in the last 12 months and by how many companies: before the trend on a question, before your story or mark on the others.
    var asked: ClosedRange<CGFloat> {
        let anchor = kind == .questions ? trend.lowerBound : progress.lowerBound
        return shows(.asked) ? (anchor - columnGap - Self.askedWidth)...(anchor - columnGap) : anchor...anchor
    }
    /// A card's span holds its widest pill, "Medium", with a little air: what was left over sat empty beside a cut name.
    var level: ClosedRange<CGFloat> {
        let end = kind == .cards ? asked.lowerBound - columnGap : showsCompanies ? asked.lowerBound - Self.gap : end
        return (end - (kind == .cards ? 76 : 96))...end
    }
    /// Beside the name: the topic. Stories have a topic column of their own.
    var lead: ClosedRange<CGFloat> {
        let anchor = kind == .cards && showsSubject ? subject.lowerBound : level.lowerBound
        let shown = kind != .stories && shows(.topic)
        let span = min(240, max(160, width * 0.12))
        return shown ? (anchor - columnGap - span)...(anchor - columnGap) : anchor...anchor
    }
    /// Stories and cards: your story or your mark. A mark is at most "Didn't know".
    var progress: ClosedRange<CGFloat> { (end - (kind == .cards ? 90 : 104))...end }
    /// Cards on a list that mixes subjects: the subject each belongs to.
    var subject: ClosedRange<CGFloat> {
        let end = level.lowerBound - columnGap
        return showsSubject ? (end - min(200, max(120, width * 0.2)))...end : end...end
    }
    /// Stories: the question's topic.
    var topic: ClosedRange<CGFloat> {
        let end = asked.lowerBound - Self.gap
        let span = TableColumns.companies(base: min(280, max(150, width * 0.26)), rowWidth: rowWidth)
        return showsTopic ? (end - span)...end : end...end
    }
    var title: ClosedRange<CGFloat> {
        let end: CGFloat
        switch kind {
        case .questions, .cards: end = lead.lowerBound
        case .stories: end = showsTopic ? topic.lowerBound : progress.lowerBound
        }
        return (status.upperBound + 14)...max(status.upperBound + 60, end - columnGap)
    }
}

/// Explore's questions down the table, one to a line, across the page's whole width. A wider row shows more about each question
/// (`ExploreLayout.Wide`); past its last extra the name takes the rest (note of 11 Nov). The table still works in lines of
/// `columns` questions, which is always one.
struct ExploreGrid: Equatable {
    var width: CGFloat
    var kind = ExploreLayout.Kind.questions
    var mixesSubjects = false
    var wide = ExploreLayout.Wide()

    var columns: Int { 1 }
    var cell: ExploreLayout { ExploreLayout(width: width, kind: kind, mixesSubjects: mixesSubjects, wide: wide) }
    func origin(of column: Int) -> CGFloat { 0 }
    func column(at x: CGFloat) -> Int { 0 }
}

/// The NSTableView behind Explore and what feeds it. The list is only ids; rows are read in
/// blocks of 100 when they come near the screen and dropped when they are far from it, so
/// memory stays flat however long the list is.
@MainActor
final class ExploreTableController: NSObject, NSTableViewDataSource, NSTableViewDelegate {
    static let block = 100

    let scroll = NSScrollView()
    let table = ExploreNSTable()
    var load: ([Int]) -> [CatalogRepository.ExploreRow] = { _ in [] }
    var open: (CatalogRepository.ExploreRow) -> Void = { _ in }
    /// The right-click menu for a row.
    var menuForRow: (CatalogRepository.ExploreRow) -> NSMenu? = { _ in nil }
    var widthChanged: (CGFloat) -> Void = { _ in }

    private(set) var ids: [Int] = []
    /// The row whose card is open beside the table, lit even when the table doesn't have the keyboard.
    private(set) var current: Int?
    private var blocks: [Int: [Int: CatalogRepository.ExploreRow]] = [:]
    /// Blocks that came back short (a read failed, or rows went in a sync): shown as they are and read again after the next scroll.
    private var short: [Int: [Int: CatalogRepository.ExploreRow]] = [:]
    private var grid = ExploreGrid(width: 600)
    private var perLine: Int { grid.columns }
    /// The columns the rows draw: a category's kind (`ExploreModel.kind`).
    var kind = ExploreLayout.Kind.questions {
        didSet { if kind != oldValue { relayout(ExploreGrid(width: grid.width, kind: kind, mixesSubjects: mixesSubjects, wide: wide)) } }
    }
    /// The list mixes subjects, so a card's row says its own (`ExploreModel.mixesSubjects`).
    var mixesSubjects = false {
        didSet { if mixesSubjects != oldValue { relayout(ExploreGrid(width: grid.width, kind: kind, mixesSubjects: mixesSubjects, wide: wide)) } }
    }
    /// What the subject's rows add as they widen (`ExploreModel.category`).
    var wide = ExploreLayout.Wide() {
        didSet { if wide != oldValue { relayout(ExploreGrid(width: grid.width, kind: kind, mixesSubjects: mixesSubjects, wide: wide)) } }
    }
    /// Blocks read since the list last changed, for the memory check.
    private(set) var blocksRead = 0
    var blocksHeld: Int { blocks.count }

    override init() {
        super.init()
        let column = NSTableColumn(identifier: .init("row"))
        column.resizingMask = .autoresizingMask
        table.addTableColumn(column)
        table.headerView = nil
        table.style = .plain
        table.rowHeight = ExploreLayout.rowHeight
        table.intercellSpacing = .zero
        table.backgroundColor = .clear
        table.gridStyleMask = []
        table.selectionHighlightStyle = .none
        table.columnAutoresizingStyle = .uniformColumnAutoresizingStyle
        table.focusRingType = .none
        table.allowsEmptySelection = true
        table.dataSource = self
        table.delegate = self
        table.target = self
        table.action = #selector(clicked)
        table.onReturn = { [weak self] in self?.openSelected() }
        table.menuForRow = { [weak self] index in self?.menu(forRowAt: index) }
        table.setAccessibilityLabel("Questions")

        scroll.documentView = table
        scroll.hasVerticalScroller = true
        scroll.autohidesScrollers = true
        scroll.drawsBackground = false
        scroll.borderType = .noBorder
        // The end of the list must reach the end of the view.
        scroll.automaticallyAdjustsContentInsets = false
        scroll.contentInsets = NSEdgeInsetsZero
        scroll.contentView.postsBoundsChangedNotifications = true
        NotificationCenter.default.addObserver(self, selector: #selector(scrolled), name: NSView.boundsDidChangeNotification, object: scroll.contentView)
        table.postsFrameChangedNotifications = true
        NotificationCenter.default.addObserver(self, selector: #selector(resized), name: NSView.frameDidChangeNotification, object: table)
        // The rows draw the accent through `Ink`, which reads the colour theme as it draws.
        NotificationCenter.default.addObserver(self, selector: #selector(themeChanged), name: .colorThemeDidChange, object: nil)
    }

    @objc private func themeChanged() { table.redrawRows() }

    /// A new list. Unless `resetScroll`, the row at the top stays at the top if it is still in it.
    func show(ids new: [Int], resetScroll: Bool) {
        let anchor = resetScroll ? nil : topRow().map { ids[$0] }
        // The selection follows its question, not its place, so Return still opens what was selected.
        let selected = selectedIndex.map { ids[$0] }
        ids = new
        table.questions = new.count
        blocks = [:]
        short = [:]
        blocksRead = 0
        table.reloadData()
        if let selected, let index = new.firstIndex(of: selected) {
            select(index)
        } else {
            table.deselectAll(nil)
        }
        if let anchor, let index = new.firstIndex(of: anchor) {
            scroll.contentView.scroll(to: NSPoint(x: 0, y: CGFloat(index / perLine) * ExploreLayout.rowHeight))
        } else if resetScroll {
            scroll.contentView.scroll(to: .zero)
        }
        // A shorter list must not leave the view scrolled past its end.
        let clip = scroll.contentView
        clip.scroll(to: clip.constrainBoundsRect(clip.bounds).origin)
        scroll.reflectScrolledClipView(clip)
        table.hovered = -1
        table.refreshHover()
    }

    /// How far down the list is, kept with a place on the trail.
    var scrollTop: CGFloat {
        get { scroll.contentView.bounds.origin.y }
        set {
            let clip = scroll.contentView
            clip.scroll(to: clip.constrainBoundsRect(NSRect(origin: NSPoint(x: 0, y: newValue), size: clip.bounds.size)).origin)
            scroll.reflectScrolledClipView(clip)
        }
    }

    /// The row of the card open in the panel: lit, selected and kept in sight as the card steps.
    func setCurrent(_ rid: Int?) {
        guard rid != current else { return }
        current = rid
        table.enumerateAvailableRowViews { view, line in
            (view as? ExploreRowView)?.setCurrent(self.currentColumn(onLine: line))
        }
        guard let rid, let index = ids.firstIndex(of: rid) else { return }
        select(index)
        table.scrollRowToVisible(index / perLine)
    }

    /// Where the open card's question is on a line, when it is on that one.
    private func currentColumn(onLine line: Int) -> Int? {
        let first = line * perLine
        guard let current, first < ids.count else { return nil }
        return ids[first..<Swift.min(first + perLine, ids.count)].firstIndex(of: current).map { $0 - first }
    }

    /// The question the keyboard is on.
    private var selectedIndex: Int? {
        let line = table.selectedRow
        guard line >= 0, !ids.isEmpty else { return nil }
        return Swift.min(line * perLine + table.selectedCell, ids.count - 1)
    }

    private func select(_ index: Int) {
        table.selectedCell = index % perLine
        table.selectRowIndexes(IndexSet(integer: index / perLine), byExtendingSelection: false)
        table.redrawRows()
    }

    func row(at index: Int) -> CatalogRepository.ExploreRow? {
        guard ids.indices.contains(index) else { return nil }
        let block = index / Self.block
        if blocks[block] == nil, short[block] == nil {
            let start = block * Self.block
            let slice = Array(ids[start..<min(ids.count, start + Self.block)])
            let read = Dictionary(load(slice).map { ($0.rid, $0) }, uniquingKeysWith: { a, _ in a })
            blocksRead += 1
            if read.count == slice.count { blocks[block] = read } else { short[block] = read }
        }
        return blocks[block]?[ids[index]] ?? short[block]?[ids[index]]
    }

    private func topRow() -> Int? {
        let range = table.rows(in: scroll.contentView.bounds)
        let index = range.location * perLine
        return range.length > 0 && ids.indices.contains(index) ? index : nil
    }

    // MARK: Table

    func numberOfRows(in tableView: NSTableView) -> Int { lines }

    /// A line for every `perLine` questions, and one for what is left over.
    private var lines: Int { (ids.count + perLine - 1) / perLine }

    func tableView(_ tableView: NSTableView, viewFor tableColumn: NSTableColumn?, row: Int) -> NSView? { nil }

    func tableView(_ tableView: NSTableView, rowViewForRow index: Int) -> NSTableRowView? {
        let id = NSUserInterfaceItemIdentifier("explore-row")
        let view = tableView.makeView(withIdentifier: id, owner: nil) as? ExploreRowView ?? {
            let made = ExploreRowView()
            made.identifier = id
            return made
        }()
        let first = index * perLine
        let hovered = (first..<first + perLine).contains(table.hovered) ? table.hovered - first : nil
        view.configure(rows: (first..<Swift.min(first + perLine, ids.count)).map { row(at: $0) }, grid: grid, hovered: hovered, current: currentColumn(onLine: index),
                       isLast: index == lines - 1)
        return view
    }

    func tableView(_ tableView: NSTableView, shouldSelectRow row: Int) -> Bool { true }

    func tableViewSelectionDidChange(_ notification: Notification) { table.redrawRows() }

    @objc private func clicked() {
        guard table.clickedRow >= 0 else { return }
        let event = NSApp.currentEvent
        let column = perLine > 1 ? event.map { grid.column(at: table.convert($0.locationInWindow, from: nil).x) } ?? 0 : 0
        table.selectedCell = column
        table.redrawRows()
        rowClicked(table.clickedRow * perLine + column, event: event)
    }

    /// With no double action, the table sends its action for every click of a double-click.
    func rowClicked(_ index: Int, event: NSEvent?) {
        guard !RowClick.isSecond(of: event), index >= 0, let row = row(at: index) else { return }
        open(row)
    }

    /// Right-click on a row: it is selected and offered its own menu. While a card is open only that card's row is lit, so the selection stays on it.
    private func menu(forRowAt index: Int) -> NSMenu? {
        guard let row = row(at: index) else { return nil }
        if current == nil { select(index) }
        return menuForRow(row)
    }

    private func openSelected() {
        guard let index = selectedIndex, let row = row(at: index) else { return }
        open(row)
    }

    // MARK: Scrolling and size

    @objc private func scrolled() {
        let visible = table.rows(in: scroll.contentView.bounds)
        guard visible.length > 0 else { return }
        keepBlocks(around: visible.location * perLine..<(visible.location + visible.length) * perLine)
        table.refreshHover()
    }

    /// Keeps the blocks within two of the rows on screen and drops the rest.
    func keepBlocks(around visible: Range<Int>) {
        let low = visible.lowerBound / Self.block - 2, high = visible.upperBound / Self.block + 2
        for block in blocks.keys where block < low || block > high { blocks[block] = nil }
        short = [:]
    }

    @objc private func resized() {
        let width = table.bounds.width
        guard abs(width - grid.width) > 0.5 else { return }
        relayout(ExploreGrid(width: width, kind: kind, mixesSubjects: mixesSubjects, wide: wide))
        // Told after this layout pass, so the header's change doesn't land inside it.
        DispatchQueue.main.async { [weak self] in self?.widthChanged(width) }
    }

    private func relayout(_ new: ExploreGrid) {
        // A different number on a line is a different number of lines. The top question and the selection stay what they were.
        let top = new.columns == perLine ? nil : topRow()
        let selected = new.columns == perLine ? nil : selectedIndex
        let reflows = new.columns != perLine
        grid = new
        table.grid = new
        guard reflows else {
            table.enumerateAvailableRowViews { view, _ in (view as? ExploreRowView)?.place(in: new) }
            return
        }
        table.reloadData()
        if let selected { select(selected) }
        if let top { scroll.contentView.scroll(to: NSPoint(x: 0, y: CGFloat(top / perLine) * ExploreLayout.rowHeight)) }
    }
}

/// The table: a row under the pointer is lit, Return opens the selected row.
final class ExploreNSTable: NSTableView {
    /// The question under the pointer, by its place in the list.
    var hovered = -1
    var grid = ExploreGrid(width: 600)
    /// How many questions the list has. A line can have fewer than it has places for.
    var questions = 0
    /// Which question on the selected line the keyboard is on. A table selects whole lines.
    var selectedCell = 0
    var onReturn: () -> Void = {}
    var menuForRow: (Int) -> NSMenu? = { _ in nil }
    private var tracking: NSTrackingArea?
    /// Right of this is the scroll bar's lane.
    private var inert: CGFloat { bounds.width - ExploreLayout.lane }

    override func updateTrackingAreas() {
        super.updateTrackingAreas()
        if let tracking { removeTrackingArea(tracking) }
        let area = NSTrackingArea(rect: .zero, options: [.mouseMoved, .mouseEnteredAndExited, .activeInKeyWindow, .inVisibleRect], owner: self)
        addTrackingArea(area)
        tracking = area
    }

    override func mouseMoved(with event: NSEvent) { setHovered(questionOutsideLane(at: convert(event.locationInWindow, from: nil))) }
    override func mouseExited(with event: NSEvent) { setHovered(-1) }

    /// Off the window no pointer events come, so a click that opens a page would leave the pointing hand over that page, and the row
    /// lit for the way back.
    override func viewWillMove(toWindow newWindow: NSWindow?) {
        super.viewWillMove(toWindow: newWindow)
        if newWindow == nil { setHovered(-1) }
    }

    /// After a scroll the pointer is over another row without moving.
    func refreshHover() {
        guard let window, window.isKeyWindow else { return setHovered(-1) }
        let point = convert(window.mouseLocationOutsideOfEventStream, from: nil)
        setHovered(visibleRect.contains(point) ? questionOutsideLane(at: point) : -1)
    }

    /// The scroll bar's lane takes no clicks and lights no row: a click there that misses the
    /// bar goes to the scroll view, which does nothing with it.
    override func hitTest(_ point: NSPoint) -> NSView? {
        let local = convert(point, from: superview)
        return local.x > inert ? nil : super.hitTest(point)
    }

    private func questionOutsideLane(at point: NSPoint) -> Int {
        let line = point.x > inert ? -1 : row(at: point)
        guard line >= 0 else { return -1 }
        let index = line * grid.columns + grid.column(at: point.x)
        return index < questions ? index : -1
    }

    private func setHovered(_ index: Int) {
        guard index != hovered else { return }
        let old = hovered
        hovered = index
        let perLine = grid.columns
        for item in [old, index] where item >= 0 && item / perLine < numberOfRows {
            if let view = rowView(atRow: item / perLine, makeIfNecessary: false) as? ExploreRowView {
                view.setHovered(index >= 0 && index / perLine == item / perLine ? index % perLine : nil)
            }
        }
        if index >= 0 { NSCursor.pointingHand.set() } else { NSCursor.arrow.set() }
    }

    /// Right-click on a row offers its own menu. The scroll bar's lane and the space below the rows have none.
    override func menu(for event: NSEvent) -> NSMenu? {
        let point = convert(event.locationInWindow, from: nil)
        let index = questionOutsideLane(at: point)
        return index >= 0 ? menuForRow(index) : nil
    }

    override func keyDown(with event: NSEvent) {
        if event.keyCode == 36 || event.keyCode == 76 {
            onReturn()
        } else if grid.columns > 1, event.keyCode == 123 || event.keyCode == 124 {
            step(by: event.keyCode == 123 ? -1 : 1)
        } else {
            super.keyDown(with: event)
        }
    }

    /// Left and right along the questions, on to the next line at the end of one. Up and down are the table's own.
    func step(by offset: Int) {
        guard questions > 0 else { return }
        let perLine = grid.columns
        let index = selectedRow >= 0 ? Swift.max(0, Swift.min(questions - 1, selectedRow * perLine + selectedCell + offset)) : 0
        selectedCell = index % perLine
        selectRowIndexes(IndexSet(integer: index / perLine), byExtendingSelection: false)
        scrollRowToVisible(index / perLine)
        redrawRows()
    }

    func redrawRows() {
        enumerateAvailableRowViews { view, _ in (view as? ExploreRowView)?.redraw() }
    }

    override func becomeFirstResponder() -> Bool {
        let became = super.becomeFirstResponder()
        redrawRows()
        return became
    }

    override func resignFirstResponder() -> Bool {
        let resigned = super.resignFirstResponder()
        redrawRows()
        return resigned
    }
}

/// A line of the table: one question, or as many as the width holds side by side. The views are made once for a line and used again as it scrolls.
final class ExploreRowView: NSTableRowView {
    private var grid = ExploreGrid(width: 600)
    private var cells: [ExploreCellView] = []

    override var isFlipped: Bool { true }
    override var isOpaque: Bool { false }
    override var isSelected: Bool { didSet { if isSelected != oldValue { redraw() } } }

    func configure(rows: [CatalogRepository.ExploreRow?], grid: ExploreGrid, hovered: Int?, current: Int?, isLast: Bool = false) {
        while cells.count < grid.columns {
            let cell = ExploreCellView()
            addSubview(cell)
            cells.append(cell)
        }
        place(in: grid)
        for (column, cell) in cells.enumerated() {
            cell.column = column
            cell.isHidden = column >= rows.count
            guard column < rows.count else { continue }
            cell.configure(row: rows[column], hovered: hovered == column, isCurrent: current == column, isLast: isLast)
        }
        let spoken = cells.prefix(rows.count).map(\.spoken).filter { !$0.isEmpty }.joined(separator: ". ")
        setAccessibilityLabel(spoken.isEmpty ? nil : spoken)
    }

    /// The table changed width: the same questions in their new places.
    func place(in new: ExploreGrid) {
        grid = new
        for (column, cell) in cells.enumerated() {
            cell.layout = new.cell
            cell.frame = NSRect(x: new.origin(of: column), y: 0, width: new.cell.width, height: ExploreLayout.rowHeight)
        }
        redraw()
    }

    func redraw() { cells.forEach { $0.needsDisplay = true } }
    func setHovered(_ column: Int?) { for (index, cell) in cells.enumerated() { cell.hovered = index == column } }
    func setCurrent(_ column: Int?) { for (index, cell) in cells.enumerated() { cell.isCurrent = index == column } }

    override func drawBackground(in dirtyRect: NSRect) {}
    override func drawSelection(in dirtyRect: NSRect) {}
    override func drawSeparator(in dirtyRect: NSRect) {}
}

/// One drawn question: status, title, difficulty, companies, last asked. Drawn
/// in one pass with no subviews, so a scroll creates nothing.
final class ExploreCellView: NSView {
    var row: CatalogRepository.ExploreRow?
    var layout = ExploreLayout(width: 600) { didSet { if layout != oldValue { updateTooltip() } } }
    var column = 0
    /// What VoiceOver says for it.
    private(set) var spoken = ""
    /// The texts a row draws, made when the row is set rather than on every draw.
    private var companies = "", asked: String?
    /// A wide row's extras: the topic beside the name, how often it was asked, and the last 12 months' reports.
    private var lead = "", askedText = "", trend: [Int] = []
    var hovered = false { didSet { if hovered != oldValue { needsDisplay = true } } }
    /// Its card is open in the panel.
    var isCurrent = false { didSet { if isCurrent != oldValue { needsDisplay = true } } }
    /// The list's last line: nothing follows it to rule off.
    private var isLast = false

    override var isFlipped: Bool { true }
    override var isOpaque: Bool { false }

    func configure(row: CatalogRepository.ExploreRow?, hovered: Bool, isCurrent: Bool, isLast: Bool) {
        self.row = row
        self.isLast = isLast
        self.hovered = hovered
        self.isCurrent = isCurrent
        needsDisplay = true
        guard let row else {
            spoken = ""
            toolTip = nil
            return
        }
        companies = row.companies
        asked = ExploreText.month(row.lastOn)
        lead = row.topicName
        askedText = ExploreText.asked(times: row.asked12, companies: row.companies12)
        trend = layout.wide.extras.contains(.trend) ? ExploreText.lastTwelve(row.months) : []
        let label: [String?]
        switch layout.kind {
        case .questions:
            label = [row.title, ExploreText.level(row.level), ExploreText.status(row.status),
                     row.companies.isEmpty ? nil : "asked at \(row.companies)", asked.map { "last asked \($0.lowercased())" }]
        case .stories:
            label = [row.title, row.topicName.isEmpty ? nil : row.topicName, row.hasStory ? "story written" : "no story yet"]
        case .cards:
            let subject = layout.mixesSubjects && !row.trackName.isEmpty ? row.trackName : nil
            label = [row.title, subject, ExploreText.level(row.level), row.topicName.isEmpty ? nil : row.topicName, row.cardMark.map { "marked \($0.title.lowercased())" } ?? "not seen yet"]
        }
        spoken = label.compactMap { $0 }.joined(separator: ", ")
        updateTooltip()
    }

    /// Whatever the row had to cut reads whole here. The row is drawn in one pass, so a SwiftUI tooltip can't reach it.
    private func updateTooltip() {
        guard let row else {
            toolTip = nil
            return
        }
        toolTip = layout.tooltip(title: row.title, companies: companies, subject: row.trackName, topic: row.topicName, lead: lead)
    }

    override func viewDidChangeEffectiveAppearance() {
        super.viewDidChangeEffectiveAppearance()
        needsDisplay = true
    }

    override func draw(_ dirtyRect: NSRect) {
        let bounds = self.bounds
        let table = superview?.superview as? ExploreNSTable
        let focused = table.map { $0.window?.firstResponder === $0 } ?? false
        let isSelected = (superview as? NSTableRowView)?.isSelected == true && table?.selectedCell == column
        let lit = NSRect(x: layout.highlight.lowerBound, y: bounds.minY + 2,
                         width: layout.highlight.upperBound - layout.highlight.lowerBound, height: bounds.height - 4)
        if isCurrent || (isSelected && focused) {
            Ink.accentTint.setFill()
            NSBezierPath(roundedRect: lit, xRadius: 7, yRadius: 7).fill()
        } else if hovered {
            Ink.hover.setFill()
            NSBezierPath(roundedRect: lit, xRadius: 7, yRadius: 7).fill()
        }
        if !isLast {
            Ink.line.setFill()
            NSRect(x: ExploreLayout.inset, y: bounds.maxY - 1, width: layout.width - ExploreLayout.inset - ExploreLayout.trailing, height: 1).fill()
        }
        guard let row else { return }
        let mid = bounds.midY
        let statusCenter = NSPoint(x: layout.status.lowerBound + 8, y: mid)

        switch layout.kind {
        case .questions: break
        case .stories, .cards:
            if layout.kind == .stories {
                ExploreDrawing.story(row.hasStory, center: statusCenter)
                ExploreDrawing.text(RoomState.story(written: row.hasStory).title, font: ExploreDrawing.bodyFont, color: row.hasStory ? Ink.positive : Ink.label3,
                                    in: layout.progress, midY: mid)
            } else {
                ExploreDrawing.card(row.cardMark, center: statusCenter)
                ExploreDrawing.pill(level: row.level, at: layout.level.lowerBound, midY: mid)
                // Only a mark is written: a card not marked yet leaves the column empty, rather than "Not seen" down every row.
                if row.cardMark != nil {
                    ExploreDrawing.text(RoomState.card(row.cardMark).title, font: ExploreDrawing.bodyFont, color: ExploreDrawing.ink(row.cardMark),
                                        in: layout.progress, midY: mid)
                }
            }
            ExploreDrawing.text(row.title, font: ExploreDrawing.titleFont, color: Ink.label, in: layout.title, midY: mid)
            if layout.showsSubject {
                ExploreDrawing.text(row.trackName, font: ExploreDrawing.bodyFont, color: Ink.label2, in: layout.subject, midY: mid)
            }
            if layout.showsTopic {
                ExploreDrawing.text(row.topicName, font: ExploreDrawing.bodyFont, color: Ink.label2, in: layout.topic, midY: mid)
            }
            drawExtras(mid: mid)
            return
        }

        ExploreDrawing.status(row.status, center: statusCenter)
        ExploreDrawing.text(row.title, font: ExploreDrawing.titleFont, color: Ink.label, in: layout.title, midY: mid)
        ExploreDrawing.pill(level: row.level, at: layout.level.lowerBound, midY: mid)
        if layout.showsCompanies {
            let room = layout.companies.upperBound - layout.companies.lowerBound
            ExploreDrawing.text(ExploreLayout.wholeNames(companies, room: room) { ExploreDrawing.width($0, font: ExploreDrawing.bodyFont) },
                                font: ExploreDrawing.bodyFont, color: Ink.label2, in: layout.companies, midY: mid)
        }
        if layout.showsLastAsked {
            ExploreDrawing.text(asked ?? "", font: ExploreDrawing.bodyFont, color: Ink.label2, in: layout.lastAsked, midY: mid)
        }
        drawExtras(mid: mid)
    }

    /// What a wide row adds, each where its subject offers it and the width allows.
    private func drawExtras(mid: CGFloat) {
        if layout.kind != .stories, layout.shows(.topic) {
            ExploreDrawing.text(lead, font: ExploreDrawing.bodyFont, color: Ink.label2, in: layout.lead, midY: mid)
        }
        if layout.shows(.asked) {
            ExploreDrawing.text(askedText, font: ExploreDrawing.bodyFont, color: Ink.label2, in: layout.asked, midY: mid)
        }
        if layout.shows(.trend) {
            ExploreDrawing.trend(trend, in: layout.trend, midY: mid)
        }
    }
}

/// The pieces a row draws, with their fonts made once.
@MainActor
enum ExploreDrawing {
    static let titleFont = NSFont.systemFont(ofSize: 13.5, weight: .medium)
    static let bodyFont = NSFont.systemFont(ofSize: 13)
    static let pillFont = NSFont.systemFont(ofSize: 12, weight: .semibold)

    static func width(_ text: String, font: NSFont) -> CGFloat { (text as NSString).size(withAttributes: [.font: font]).width }

    private static func style(_ alignment: NSTextAlignment) -> NSParagraphStyle {
        let style = NSMutableParagraphStyle()
        style.lineBreakMode = .byTruncatingTail
        style.alignment = alignment
        return style
    }

    private static let left = style(.left)
    private static let right = style(.right)

    static func text(_ string: String, font: NSFont, color: NSColor, in span: ClosedRange<CGFloat>, midY: CGFloat, alignment: NSTextAlignment = .left) {
        let width = span.upperBound - span.lowerBound
        guard width > 4 else { return }
        let height = ceil(font.ascender - font.descender + font.leading)
        let rect = NSRect(x: span.lowerBound, y: midY - height / 2, width: width, height: height)
        NSAttributedString(string: string, attributes: [.font: font, .foregroundColor: color, .paragraphStyle: alignment == .right ? right : left])
            .draw(with: rect, options: [.usesLineFragmentOrigin, .truncatesLastVisibleLine])
    }

    static func pill(level: Int, at x: CGFloat, midY: CGFloat) {
        let (ink, fill) = Ink.level(level)
        let label = ExploreText.level(level) as NSString
        let attributes: [NSAttributedString.Key: Any] = [.font: pillFont, .foregroundColor: ink]
        let size = label.size(withAttributes: attributes)
        let rect = NSRect(x: x, y: midY - 10, width: ceil(size.width) + 16, height: 20)
        fill.setFill()
        NSBezierPath(roundedRect: rect, xRadius: 10, yRadius: 10).fill()
        label.draw(at: NSPoint(x: rect.minX + 8, y: midY - size.height / 2), withAttributes: attributes)
    }

    /// The last 12 months' reports as bars against the row's own busiest month, on a hairline. The current month is dashed: it is still
    /// being counted.
    static func trend(_ counts: [Int], in span: ClosedRange<CGFloat>, midY: CGFloat) {
        guard counts.count == 12 else { return }
        let bar: CGFloat = 5, gap: CGFloat = 2, tall: CGFloat = 16
        let peak = CGFloat(Swift.max(1, counts.max() ?? 1))
        let base = midY + tall / 2
        Ink.line2.setFill()
        NSRect(x: span.lowerBound, y: base, width: 12 * bar + 11 * gap, height: 1).fill()
        for (index, count) in counts.enumerated() {
            let x = span.lowerBound + CGFloat(index) * (bar + gap)
            let height = count > 0 ? Swift.max(2, tall * CGFloat(count) / peak) : 0
            if index == counts.count - 1 {
                let shown = Swift.max(height, 4)
                let outline = NSBezierPath(roundedRect: NSRect(x: x + 0.5, y: base - shown + 0.5, width: bar - 1, height: shown - 1), xRadius: 1, yRadius: 1)
                outline.lineWidth = 1
                outline.setLineDash([1.5, 1], count: 2, phase: 0)
                Ink.label3.setStroke()
                outline.stroke()
            } else if height > 0 {
                Ink.accent.setFill()
                NSBezierPath(roundedRect: NSRect(x: x, y: base - height, width: bar, height: height), xRadius: 1, yRadius: 1).fill()
            }
        }
    }

    /// No story yet: a ring. Written: a filled disc with a tick, as a solved question.
    static func story(_ written: Bool, center: NSPoint) {
        status(written ? .solved : .none, center: center)
    }

    /// Not seen: a ring. Didn't know: a red ring with a dot. Partly: half filled. Knew it: a
    /// filled disc with a tick.
    static func card(_ mark: CardMark?, center: NSPoint) {
        switch mark {
        case nil: status(.none, center: center)
        case .knew: status(.solved, center: center)
        case .partly: status(.attempted, center: center)
        case .not:
            let ring = NSBezierPath(ovalIn: statusRect(center).insetBy(dx: 0.75, dy: 0.75))
            ring.lineWidth = 1.5
            Ink.negative.setStroke()
            ring.stroke()
            Ink.negative.setFill()
            NSBezierPath(ovalIn: NSRect(x: center.x - 3, y: center.y - 3, width: 6, height: 6)).fill()
        }
    }

    /// A card mark's word in its colour; not seen is quiet.
    static func ink(_ mark: CardMark?) -> NSColor {
        switch mark {
        case nil: Ink.label3
        case .knew: Ink.positive
        case .partly: Ink.warning
        case .not: Ink.negative
        }
    }

    /// The status circle's square: `StatusGlyph`'s size, so a ring is the same here as on a list or a company's page.
    private static func statusRect(_ center: NSPoint) -> NSRect { NSRect(x: center.x - 8, y: center.y - 8, width: 16, height: 16) }

    /// Not started: a ring. Tried: half filled. Solved: a filled disc with a tick.
    static func status(_ status: QuestionStatus, center: NSPoint) {
        let rect = statusRect(center)
        switch status {
        case .none:
            let ring = NSBezierPath(ovalIn: rect.insetBy(dx: 0.75, dy: 0.75))
            ring.lineWidth = 1.5
            Ink.glyph3.setStroke()
            ring.stroke()
        case .attempted:
            let ring = NSBezierPath(ovalIn: rect.insetBy(dx: 0.75, dy: 0.75))
            ring.lineWidth = 1.5
            Ink.warning.setStroke()
            ring.stroke()
            let half = NSBezierPath()
            half.move(to: center)
            half.appendArc(withCenter: center, radius: 8, startAngle: 90, endAngle: 270)
            half.close()
            Ink.warning.setFill()
            half.fill()
        case .solvedWithHelp, .solved:
            (status == .solved ? Ink.positive : Ink.positive.withAlphaComponent(0.7)).setFill()
            NSBezierPath(ovalIn: rect).fill()
            let tick = NSBezierPath()
            tick.move(to: NSPoint(x: center.x - 3.6, y: center.y + 0.2))
            tick.line(to: NSPoint(x: center.x - 0.9, y: center.y + 3))
            tick.line(to: NSPoint(x: center.x + 3.9, y: center.y - 2.7))
            tick.lineWidth = 1.7
            tick.lineCapStyle = .round
            tick.lineJoinStyle = .round
            Ink.panel.setStroke()
            tick.stroke()
        }
    }
}

/// Words Explore shows for its values.
enum ExploreText {
    /// The Includes filter's one choice (Explore and a list): questions that open Learn and Interview.
    static let withLessons = "Learn & Interview"

    /// Random's one choice where a list has no rooms to choose between.
    static func openOneAtRandom(_ kind: ExploreLayout.Kind) -> String {
        switch kind {
        case .questions: "Open a question"
        case .stories: "Open a story"
        case .cards: "Open a card"
        }
    }

    /// The status filter's choices for a kind of question, Any first.
    static func statusFilters(_ kind: ExploreLayout.Kind) -> [CatalogRepository.ExploreQuery.Status] {
        switch kind {
        case .questions: [.any, .notSolved, .solved, .attempted, .notStarted]
        case .stories: [.any, .noStory, .storyWritten]
        case .cards: [.any, .unmarked, .marked(.not), .marked(.partly), .marked(.knew)]
        }
    }

    static func statusFilter(_ status: CatalogRepository.ExploreQuery.Status) -> String {
        switch status {
        case .any: "Any"
        case .notSolved: "Not done"
        case .solved: "Solved"
        case .attempted: "Tried"
        case .notStarted: "Not started"
        case .storyWritten: "Written"
        case .noStory: "Not written"
        case .marked(let mark): mark.title
        case .unmarked: "Not seen"
        }
    }

    /// The Difficulty filter's words for a level: hard takes in expert, and says so.
    static func levelFilter(_ level: Int) -> String {
        level >= 3 ? "Hard and expert" : self.level(level)
    }

    static func level(_ level: Int) -> String {
        switch level {
        case 1: "Easy"
        case 2: "Medium"
        case 3: "Hard"
        default: "Expert"
        }
    }

    static func status(_ status: QuestionStatus) -> String {
        switch status {
        case .none: "not started"
        case .attempted: "tried"
        case .solvedWithHelp: "solved with help"
        case .solved: "solved"
        }
    }

    /// "146× · 67 companies": the last 12 months. A dash when it wasn't asked in them.
    static func asked(times: Int, companies: Int) -> String {
        guard times > 0 else { return "—" }
        return companies > 0 ? "\(times)× · \(companies) \(companies == 1 ? "company" : "companies")" : "\(times)×"
    }

    /// The last 12 months' report counts, oldest first, from `q_stats.months` (`YYYY-MM:n,…`).
    static func lastTwelve(_ months: String, now: Date = Date()) -> [Int] {
        var counts: [String: Int] = [:]
        for part in months.split(separator: ",") {
            let pair = part.split(separator: ":")
            if pair.count == 2, let count = Int(pair[1]) { counts[String(pair[0])] = count }
        }
        return EvidenceDate.recentMonths(12, now: now).map { counts[$0] ?? 0 }
    }

    /// A report month, in the app's one way of saying how long ago.
    static func month(_ text: String?, now: Date = Date()) -> String? {
        guard let text, text.count >= 7, let year = Int(text.prefix(4)), let month = Int(text.dropFirst(5).prefix(2)) else { return nil }
        let calendar = Calendar(identifier: .gregorian)
        let today = calendar.dateComponents([.year, .month], from: now)
        return Ago.months(((today.year ?? year) - year) * 12 + ((today.month ?? month) - month))
    }
}

/// The table in SwiftUI. The controller and its views outlive this wrapper, so coming back to
/// Explore finds the list where it was left.
struct ExploreTableView: NSViewRepresentable {
    let controller: ExploreTableController

    func makeNSView(context: Context) -> NSScrollView {
        controller.scroll.removeFromSuperview()
        return controller.scroll
    }

    func updateNSView(_ view: NSScrollView, context: Context) {}
}
