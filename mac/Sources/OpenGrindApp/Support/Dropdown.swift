import AppKit
import Observation
import OpenGrindSession
import SwiftUI

// OpenGrind's dropdown: a raised button that opens a list in a borderless child window under it.
//
// Not a SwiftUI `Menu` (the first build's `MenuPicker`): an AppKit menu draws its own rows, so
// it can't show a subtitle, a price or a badge in the app's type, and it runs a modal tracking
// loop the snapshot tour can neither open nor photograph. Not `.popover` either: on macOS 26 a
// popover is the system's glass with an arrow, a callout rather than a list, and the tour draws
// its glass as a rainbow rim (docs/mac/ui.md § Dropdowns). The list's window never becomes key, so
// the window behind keeps its focus and active look, as it does under a menu; keys reach the
// list through a local event monitor while it is open.

// MARK: - Rows

/// One row of a `Dropdown`.
struct DropdownItem<ID: Hashable>: Identifiable, Equatable {
    enum Kind: Equatable {
        /// A value: choosing it closes the list; a checkmark while it is the selection.
        case option
        /// A command (Refresh), with an icon.
        case action
        /// A line that can't be chosen ("Server not reachable").
        case note
    }

    var id: ID
    var kind: Kind = .option
    var title: String
    var subtitle: String?
    /// Trailing text: a price, an address, a key's status.
    var detail: String?
    var detailMono = false
    /// A status dot before `detail`.
    var detailTone: DropdownTone?
    var badges: [DropdownBadge] = []
    /// Shown in the checkmark's column when the row isn't selected (actions, notes, "Custom…").
    var systemImage: String?
    var titleMono = false
    /// Consecutive rows with the same group sit together; a new group starts with a rule, and
    /// a named one with a small header.
    var group: String?
    var isEnabled = true
    /// Choosing it leaves the list open (Refresh).
    var keepsOpen = false
    /// Stays while the list is filtered ("Custom model id…": what you want when nothing matches).
    var pinned = false
    /// More text the filter matches (a model's id behind its name).
    var keywords: String?
    /// Not a name a search can find, so typing takes it away ("Any company" would otherwise win a search for "co").
    var leavesWhenSearched = false

    var isChoosable: Bool { kind != .note && isEnabled }
}

enum DropdownTone: Hashable {
    case neutral, accent, positive, warning, negative

    var color: Color {
        switch self {
        case .neutral: Palette.label3
        case .accent: Palette.accentText
        case .positive: Palette.positive
        case .warning: Palette.warning
        case .negative: Palette.negative
        }
    }

    var fill: Color {
        switch self {
        case .neutral: Palette.fillStrong
        case .accent: Palette.accentTint
        case .positive: Palette.positiveFill
        case .warning: Palette.warningFill
        case .negative: Palette.negativeFill
        }
    }
}

/// "Preview", "Recommended for the talker": a small tinted tag after a row's title.
struct DropdownBadge: Hashable {
    var text: String
    var tone: DropdownTone = .neutral

}

/// What the list draws, in order: rows, and the headers and rules between their groups.
enum DropdownLine<ID: Hashable>: Identifiable {
    case header(String, Int)
    case rule(Int)
    case item(DropdownItem<ID>)
    case noMatch(String)

    private struct Marker: Hashable { var kind: Int; var index: Int }

    var id: AnyHashable {
        switch self {
        case .header(_, let index): AnyHashable(Marker(kind: 0, index: index))
        case .rule(let index): AnyHashable(Marker(kind: 1, index: index))
        case .item(let item): AnyHashable(item.id)
        case .noMatch: AnyHashable(Marker(kind: 2, index: 0))
        }
    }

    var height: CGFloat {
        switch self {
        case .header: DropdownMetrics.headerHeight
        case .rule: DropdownMetrics.ruleHeight
        case .item(let item): item.subtitle == nil ? DropdownMetrics.rowHeight : DropdownMetrics.richRowHeight
        case .noMatch: DropdownMetrics.rowHeight
        }
    }
}

/// Sizes are fixed per kind of line, so the list's size is known before it is drawn: the
/// window is placed once, never measured after layout and moved.
enum DropdownMetrics {
    static let inset: CGFloat = 5
    static let rowHeight: CGFloat = 28
    static let richRowHeight: CGFloat = 42
    static let headerHeight: CGFloat = 26
    static let ruleHeight: CGFloat = 9
    static let filterHeight: CGFloat = 34
    /// Room around the list inside its window for the list's own shadow, which the snapshot
    /// tour draws (a window's shadow it doesn't).
    static let shadowMargin: CGFloat = 18
    static let maxHeight: CGFloat = 440
    static let maxWidth: CGFloat = 520
    static let minWidth: CGFloat = 150
    /// Between the button and the list.
    static let gap: CGFloat = 4
    /// Lists with more choices than this filter as you type; shorter ones jump to the row
    /// starting with what was typed.
    static let filterThreshold = 10

    static func textWidth(_ text: String, size: CGFloat, weight: NSFont.Weight = .regular, mono: Bool = false) -> CGFloat {
        let font = mono ? NSFont.monospacedSystemFont(ofSize: size, weight: weight) : NSFont.systemFont(ofSize: size, weight: weight)
        return ceil((text as NSString).size(withAttributes: [.font: font]).width)
    }

    /// The width a row needs to show everything untruncated: padding, the checkmark column,
    /// the text, the 10 pt spacer with the row's spacing either side, any detail, padding.
    static func width<ID>(of item: DropdownItem<ID>) -> CGFloat {
        let title = textWidth(item.title, size: item.titleMono ? 12 : 13, weight: .semibold, mono: item.titleMono)
        let badges = item.badges.reduce(CGFloat(0)) { $0 + 6 + textWidth($1.text, size: 10, weight: .semibold) + 10 }
        let subtitle = item.subtitle.map { textWidth($0, size: 11.5) } ?? 0
        let detail = item.detail.map {
            8 + textWidth($0, size: item.detailMono ? 11 : 11.5, mono: item.detailMono) + (item.detailTone == nil ? 0 : 11)
        } ?? 0
        return 8 + 14 + 8 + max(title + badges, subtitle) + 8 + 10 + detail + 8 + 4
    }
}

/// A key the open list acts on.
enum DropdownKey: Equatable {
    case up, down, home, end, pageUp, pageDown, choose, escape, tab, backspace
    case character(String)

    init?(_ event: NSEvent) {
        switch event.keyCode {
        case 126: self = .up
        case 125: self = .down
        case 115: self = .home
        case 119: self = .end
        case 116: self = .pageUp
        case 121: self = .pageDown
        case 36, 76: self = .choose
        case 53: self = .escape
        case 48: self = .tab
        case 51, 117: self = .backspace
        default:
            // Arrow and function keys arrive as private-use characters; they aren't text.
            guard let text = event.characters, !text.isEmpty,
                  text.unicodeScalars.allSatisfy({ !CharacterSet.controlCharacters.contains($0) && !(0xF700...0xF8FF).contains($0.value) })
            else { return nil }
            self = .character(text)
        }
    }
}

// MARK: - The list's state and window

/// One dropdown's list: its rows, the highlighted row, the filter, and the window it is shown
/// in. The keyboard rules (`handle(_:)`) are plain logic, tested without a window.
@MainActor @Observable
final class DropdownController<ID: Hashable> {
    private(set) var items: [DropdownItem<ID>] = []
    var selection: ID?
    var highlighted: ID?
    private(set) var filter = ""
    var filterable = false
    /// The filter follows the rule for names (`CatalogRepository.nameMatch`): only whole words and the starts of words, the closest first,
    /// and the best match is the one Return takes. Off for model ids and voices, which are matched anywhere.
    var searchesNames = false
    private(set) var isOpen = false
    /// Bumped to ask the `Dropdown` to open itself with its current rows (the snapshot tour).
    var openRequests = 0
    /// The least width the call site asks for; wider rows still widen the list.
    var preferredWidth: CGFloat?
    private(set) var listWidth: CGFloat = 240
    /// The most height the screen leaves below (or above) the button.
    private(set) var heightLimit = DropdownMetrics.maxHeight

    @ObservationIgnored var onChoose: (ID) -> Void = { _ in }
    @ObservationIgnored weak var anchor: NSView?
    /// A long list is read several times per keystroke; the rule for names is worked out once.
    @ObservationIgnored private var namesFound: (query: String, rows: [DropdownItem<ID>])?
    @ObservationIgnored private var typeAhead = ""
    @ObservationIgnored private var typedAt = Date.distantPast
    @ObservationIgnored private var panel: DropdownPanel?
    @ObservationIgnored private var monitors: [Any] = []
    @ObservationIgnored private var observers: [NSObjectProtocol] = []

    init() {}

    // MARK: Rows

    func setItems(_ items: [DropdownItem<ID>]) {
        self.items = items
        namesFound = nil
        settleHighlight()
        if isOpen { place() }
    }

    /// The rows the filter leaves: options that match, every action and pinned row (Refresh and
    /// "Custom model id…" stay reachable), no notes.
    var visibleItems: [DropdownItem<ID>] {
        let query = filter.trimmingCharacters(in: .whitespaces)
        guard !query.isEmpty else { return items }
        if searchesNames { return names(matching: query) }
        return items.filter { item in
            if item.pinned { return true }
            switch item.kind {
            case .action: return true
            case .note: return false
            case .option: return [item.title, item.subtitle, item.keywords].compactMap { $0 }.contains { $0.localizedStandardContains(query) }
            }
        }
    }

    /// Options found by their name, or by another name they have (those come last), the closest first. Actions and pinned rows stay, after them.
    private func names(matching query: String) -> [DropdownItem<ID>] {
        if let namesFound, namesFound.query == query { return namesFound.rows }
        let words = CatalogRepository.searchWords(query)
        func isFound(_ item: DropdownItem<ID>) -> Bool {
            [item.title, item.keywords].compactMap { $0 }.contains { CatalogRepository.nameMatch($0, words: words) != nil }
        }
        let options = items.filter { $0.kind == .option && !$0.pinned && !$0.leavesWhenSearched && isFound($0) }
        let rows = CatalogRepository.closestNamesFirst(options, words: words, keepingOthers: true, name: \.title) + items.filter { $0.pinned || $0.kind == .action }
        namesFound = (query, rows)
        return rows
    }

    var choosableIDs: [ID] { visibleItems.filter(\.isChoosable).map(\.id) }

    var lines: [DropdownLine<ID>] {
        var lines: [DropdownLine<ID>] = []
        let visible = visibleItems
        if !filter.isEmpty, !visible.contains(where: { $0.kind == .option && !$0.pinned }) { lines.append(.noMatch(filter)) }
        var group: String??
        for (index, item) in visible.enumerated() {
            if group == nil {
                if let name = item.group, !name.isEmpty { lines.append(.header(name, index)) }
            } else if group! != item.group {
                lines.append(.rule(index))
                if let name = item.group, !name.isEmpty { lines.append(.header(name, index)) }
            }
            group = .some(item.group)
            lines.append(.item(item))
        }
        return lines
    }

    /// Height of every line, before the screen's limit.
    var contentHeight: CGFloat {
        lines.reduce(2 * DropdownMetrics.inset) { $0 + $1.height } + (filterable ? DropdownMetrics.filterHeight : 0)
    }

    var listHeight: CGFloat { min(contentHeight, heightLimit) }
    var scrolls: Bool { contentHeight > heightLimit + 0.5 }

    var fittingWidth: CGFloat {
        let rows = items.map(DropdownMetrics.width(of:)).max() ?? 0
        return rows + 2 * DropdownMetrics.inset
    }

    // MARK: Keys

    /// Acts on a key while the list is open. Returns whether it was used (every key is, so
    /// nothing behind the list reacts while it is open).
    @discardableResult
    func handle(_ key: DropdownKey, now: Date = Date()) -> Bool {
        switch key {
        case .up: move(by: -1)
        case .down: move(by: 1)
        case .pageUp: move(by: -8)
        case .pageDown: move(by: 8)
        case .home: highlighted = choosableIDs.first
        case .end: highlighted = choosableIDs.last
        case .choose:
            if let highlighted { choose(highlighted) }
        case .escape:
            if filter.isEmpty { close() } else { setFilter("") }
        case .tab:
            close()
        case .backspace:
            if filterable, !filter.isEmpty { setFilter(String(filter.dropLast())) }
        case .character(let text):
            if filterable {
                setFilter(filter + text)
            } else if text == " ", typeAhead.isEmpty || now.timeIntervalSince(typedAt) > 1 {
                if let highlighted { choose(highlighted) }
            } else {
                typeSelect(text, now: now)
            }
        }
        return true
    }

    func choose(_ id: ID) {
        guard let item = items.first(where: { $0.id == id }), item.isChoosable else { return }
        if !item.keepsOpen { close() }
        onChoose(id)
    }

    private func move(by delta: Int) {
        let ids = choosableIDs
        guard !ids.isEmpty else { return }
        guard let current = highlighted, let index = ids.firstIndex(of: current) else {
            highlighted = delta > 0 ? ids.first : ids.last
            return
        }
        highlighted = ids[min(max(index + delta, 0), ids.count - 1)]
    }

    private func setFilter(_ text: String) {
        filter = text
        if searchesNames, !filter.isEmpty { highlighted = choosableIDs.first } else { settleHighlight() }
        if isOpen { place() }
    }

    /// Menus' type-select: letters typed within a second of each other pick the first row
    /// whose title starts with them.
    private func typeSelect(_ text: String, now: Date) {
        typeAhead = now.timeIntervalSince(typedAt) > 1 ? text : typeAhead + text
        typedAt = now
        let match = visibleItems.first { $0.isChoosable && $0.title.lowercased().hasPrefix(typeAhead.lowercased()) }
        if let match { highlighted = match.id }
    }

    /// Keeps the highlight on a row that can be chosen: where it was, else the selection,
    /// else the first.
    private func settleHighlight() {
        let ids = choosableIDs
        if let highlighted, ids.contains(highlighted) { return }
        if let selection, ids.contains(selection) { highlighted = selection } else { highlighted = ids.first }
    }

    // MARK: Window

    /// Shows the list under `anchor`. With `scrollIntoView`, scrolls the pane first so the
    /// button and the list fit (the tour opens lists further down a pane).
    func open(scrollIntoView: Bool = false) {
        guard !isOpen, let anchor, let window = anchor.window else { return }
        filter = ""
        typeAhead = ""
        highlighted = nil
        settleHighlight()
        if scrollIntoView {
            let room = min(contentHeight, DropdownMetrics.maxHeight) + DropdownMetrics.gap + 12
            anchor.scrollToVisible(NSRect(x: 0, y: anchor.isFlipped ? 0 : -room, width: anchor.bounds.width,
                                          height: anchor.bounds.height + room))
            anchor.window?.layoutIfNeeded()
        }
        let panel = DropdownPanel()
        let host = DropdownHostingView(rootView: DropdownList(controller: self))
        host.sizingOptions = []
        panel.contentView = host
        self.panel = panel
        isOpen = true
        place()
        panel.alphaValue = 0
        window.addChildWindow(panel, ordered: .above)
        NSAnimationContext.runAnimationGroup { context in
            context.duration = 0.1
            panel.animator().alphaValue = 1
        }
        watch(window)
        DropdownRegistry.opened(self)
    }

    func close() {
        guard isOpen else { return }
        isOpen = false
        monitors.forEach(NSEvent.removeMonitor)
        monitors = []
        observers.forEach(NotificationCenter.default.removeObserver)
        observers = []
        if let panel {
            panel.parent?.removeChildWindow(panel)
            panel.orderOut(nil)
        }
        panel = nil
        filter = ""
        DropdownRegistry.closed(self)
    }

    /// Below the button, or above it when the screen has more room there. Lined up with the
    /// button's edge nearer the window's: a control on the right of a settings row opens its
    /// list leftwards, over the row, rather than past the card.
    private func place() {
        guard let panel, let anchor, let window = anchor.window else { return }
        let button = window.convertToScreen(anchor.convert(anchor.bounds, to: nil))
        let screen = (window.screen ?? NSScreen.main)?.visibleFrame ?? window.frame
        let margin = DropdownMetrics.shadowMargin
        let gap = DropdownMetrics.gap

        let wanted = max(preferredWidth ?? 0, fittingWidth, button.width, DropdownMetrics.minWidth)
        listWidth = min(wanted, DropdownMetrics.maxWidth, screen.width - 16)

        let below = button.minY - gap - (screen.minY + 8)
        let above = (screen.maxY - 8) - (button.maxY + gap)
        let drop = min(contentHeight, DropdownMetrics.maxHeight)
        let opensUp = drop > below && above > below
        heightLimit = max(min(DropdownMetrics.maxHeight, opensUp ? above : below), DropdownMetrics.rowHeight * 3)
        let height = listHeight

        let right = min(window.frame.maxX, screen.maxX) - 8
        var x = button.midX > window.frame.midX ? button.maxX - listWidth : button.minX
        x = min(x, right - listWidth)
        x = max(x, max(window.frame.minX, screen.minX) + 8)
        let y = opensUp ? button.maxY + gap : button.minY - gap - height
        panel.setFrame(NSRect(x: x - margin, y: y - margin, width: listWidth + 2 * margin, height: height + 2 * margin), display: true)
    }

    /// Closes the list the way a menu closes: a click anywhere else (which does nothing else),
    /// a scroll behind it, another app, or the window losing key, resizing or closing.
    private func watch(_ window: NSWindow) {
        // Monitors run on the main thread, and these closures inherit the controller's isolation.
        let keys = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { [weak self] event in
            guard let self, self.isOpen else { return event }
            if !event.modifierFlags.intersection([.command, .control]).isEmpty {
                self.close()
                return event
            }
            if let key = DropdownKey(event) { self.handle(key) }
            return nil
        }
        let clicks = NSEvent.addLocalMonitorForEvents(matching: [.leftMouseDown, .rightMouseDown, .otherMouseDown]) { [weak self] event in
            guard let self, self.isOpen, event.window !== self.panel else { return event }
            self.close()
            return nil
        }
        let scrolls = NSEvent.addLocalMonitorForEvents(matching: .scrollWheel) { [weak self] event in
            guard let self, self.isOpen, event.window !== self.panel else { return event }
            self.close()
            return event
        }
        monitors = [keys, clicks, scrolls].compactMap { $0 }

        let center = NotificationCenter.default
        let close: @Sendable (Notification) -> Void = { [weak self] _ in
            MainActor.assumeIsolated { self?.close() }
        }
        observers = [center.addObserver(forName: NSApplication.didResignActiveNotification, object: nil, queue: .main, using: close)]
        for name in [NSWindow.didResignKeyNotification, NSWindow.didResizeNotification, NSWindow.willCloseNotification,
                     NSWindow.willBeginSheetNotification] {
            observers.append(center.addObserver(forName: name, object: window, queue: .main, using: close))
        }
    }
}

/// The list's window: borderless, transparent around the list, never key.
final class DropdownPanel: NSPanel {
    init() {
        super.init(contentRect: .zero, styleMask: [.borderless, .nonactivatingPanel], backing: .buffered, defer: false)
        isOpaque = false
        backgroundColor = .clear
        // The list draws its own shadow inside the window, where the snapshot tour can see it.
        hasShadow = false
        // An NSPanel hides when the app isn't active; the tour runs in the background.
        hidesOnDeactivate = false
        isReleasedWhenClosed = false
        animationBehavior = .none
        collectionBehavior = [.transient, .ignoresCycle, .fullScreenAuxiliary]
    }

    override var canBecomeKey: Bool { false }
    override var canBecomeMain: Bool { false }
}

/// Takes the first click: the list's window is never key, and without this a click on a row
/// would only try to activate it.
final class DropdownHostingView<Content: View>: NSHostingView<Content> {
    override func acceptsFirstMouse(for event: NSEvent?) -> Bool { true }
}

/// Opens dropdowns by name for the snapshot tour, and closes whatever is open.
@MainActor
enum DropdownRegistry {
    private static var openers: [String: (token: UUID, open: () -> Void)] = [:]
    private static var open: [ObjectIdentifier: () -> Void] = [:]

    static func register(_ name: String, token: UUID, open: @escaping () -> Void) {
        openers[name] = (token, open)
    }

    static func unregister(_ name: String, token: UUID) {
        if openers[name]?.token == token { openers[name] = nil }
    }

    /// Opens the dropdown registered as `name` (its `identifier`, or its title); false if none
    /// is on screen.
    @discardableResult
    static func open(_ name: String) -> Bool {
        guard let entry = openers[name] else { return false }
        entry.open()
        return true
    }

    static func closeAll() {
        for close in open.values { close() }
    }

    static func opened<ID>(_ controller: DropdownController<ID>) {
        open[ObjectIdentifier(controller)] = { [weak controller] in controller?.close() }
    }

    static func closed<ID>(_ controller: DropdownController<ID>) {
        open[ObjectIdentifier(controller)] = nil
    }
}

// MARK: - The button

/// A dropdown: `face` on a raised button (value and chevron), and the list under it on click.
/// `identifier` names it for the snapshot tour (`DropdownRegistry`); the title does otherwise.
struct Dropdown<ID: Hashable, Face: View>: View {
    let title: String
    let items: [DropdownItem<ID>]
    let selection: ID?
    /// The list's least width; it widens to fit its rows (up to `DropdownMetrics.maxWidth`).
    var listWidth: CGFloat?
    /// Filter as you type; nil filters lists of more than `DropdownMetrics.filterThreshold` choices.
    var filterable: Bool?
    /// The filter finds names by the rule every name search follows, not any text anywhere in a row.
    var searchesNames = false
    var identifier: String?
    /// Draw the raised button and chevron around `face`; off for a face that is its own
    /// control (the library's filter chips).
    var chrome = true
    /// Called as the list opens (a server's models are fetched then).
    var onOpen: () -> Void = {}
    let onChoose: (ID) -> Void
    @ViewBuilder var face: () -> Face

    @State private var controller = DropdownController<ID>()
    @State private var token = UUID()

    var body: some View {
        Button {
            if controller.isOpen { controller.close() } else { open(scrollIntoView: false) }
        } label: {
            face()
        }
        .buttonStyle(DropdownButtonStyle(isOpen: controller.isOpen, chrome: chrome))
        .background(DropdownAnchor(controller: controller))
        .fixedSize()
        .onChange(of: items) { _, items in controller.setItems(items) }
        .onChange(of: selection) { _, selection in controller.selection = selection }
        .onChange(of: controller.openRequests) {
            if !controller.isOpen { open(scrollIntoView: true) }
        }
        .onAppear {
            DropdownRegistry.register(identifier ?? title, token: token) { [controller] in controller.openRequests += 1 }
        }
        .onDisappear {
            controller.close()
            DropdownRegistry.unregister(identifier ?? title, token: token)
        }
        .accessibilityLabel(title)
        .accessibilityValue(items.first { $0.id == selection }?.title ?? "")
        .accessibilityHint("Opens a list")
    }

    private func open(scrollIntoView: Bool) {
        controller.onChoose = onChoose
        controller.selection = selection
        controller.preferredWidth = listWidth
        controller.filterable = filterable ?? (items.filter { $0.kind == .option }.count > DropdownMetrics.filterThreshold)
        controller.searchesNames = searchesNames
        controller.setItems(items)
        onOpen()
        controller.open(scrollIntoView: scrollIntoView)
    }
}

extension Dropdown where Face == Text {
    /// A dropdown whose face is the selected row's title (or `placeholder`).
    init(
        title: String, items: [DropdownItem<ID>], selection: ID?, placeholder: String = "Choose…", listWidth: CGFloat? = nil,
        filterable: Bool? = nil, searchesNames: Bool = false, identifier: String? = nil, onOpen: @escaping () -> Void = {}, onChoose: @escaping (ID) -> Void
    ) {
        let text = items.first { $0.id == selection }?.title ?? placeholder
        self.init(title: title, items: items, selection: selection, listWidth: listWidth, filterable: filterable, searchesNames: searchesNames,
                  identifier: identifier, onOpen: onOpen, onChoose: onChoose) { Text(text) }
    }
}

/// Hands the button's AppKit view to the controller, to place the list under it.
private struct DropdownAnchor<ID: Hashable>: NSViewRepresentable {
    let controller: DropdownController<ID>

    func makeNSView(context: Context) -> NSView {
        let view = NSView()
        controller.anchor = view
        return view
    }

    func updateNSView(_ view: NSView, context: Context) {
        controller.anchor = view
    }
}

struct DropdownButtonStyle: ButtonStyle {
    var isOpen = false
    var chrome = true

    @ViewBuilder func makeBody(configuration: Configuration) -> some View {
        if chrome {
            DropdownChrome(isOpen: isOpen, isPressed: configuration.isPressed) { configuration.label }
        } else {
            configuration.label
                .opacity(configuration.isPressed ? 0.75 : 1)
                .contentShape(Rectangle())
        }
    }
}

/// The face every dropdown shares: the value and a chevron on a raised, outlined button. It
/// brightens on hover, darkens while pressed, and wears the focus ring while its list is open.
struct DropdownChrome<Label: View>: View {
    var isOpen = false
    var isPressed = false
    var height: CGFloat = 28
    @ViewBuilder var label: Label
    @State private var hovering = false
    @Environment(\.isEnabled) private var isEnabled

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 7, style: .continuous)
        HStack(spacing: 8) {
            label
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.label)
                .lineLimit(1)
            Image(systemName: "chevron.up.chevron.down")
                .font(.ui(9, .semibold))
                .foregroundStyle(isOpen ? Palette.accentText : Palette.label3)
        }
        .padding(.leading, 10)
        .padding(.trailing, 8)
        .frame(height: height)
        .overlay(shape.fill(Palette.fillStrong).opacity(isPressed ? 1 : 0))
        .focusRing(shape, fill: hovering || isOpen ? Palette.raised2 : Palette.raised, active: isOpen)
        .overlay(shape.inset(by: 1).stroke(LinearGradient(colors: [Palette.highlight, .clear], startPoint: .top, endPoint: .center), lineWidth: 1))
        .contentShape(shape)
        .opacity(isEnabled ? 1 : 0.45)
        .onHover { hovering = $0 && isEnabled }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .animation(.easeOut(duration: 0.12), value: isOpen)
    }
}

// MARK: - The list

/// The open list: an optional filter line, then the rows, on a raised card with a rim and a
/// drop shadow.
struct DropdownList<ID: Hashable>: View {
    let controller: DropdownController<ID>

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        VStack(spacing: 0) {
            if controller.filterable {
                DropdownFilterLine(text: controller.filter)
                Hairline()
            }
            ScrollViewReader { proxy in
                ScrollView(.vertical) {
                    LazyVStack(spacing: 0) {
                        ForEach(controller.lines) { line in
                            lineView(line).id(line.id)
                        }
                    }
                    .padding(DropdownMetrics.inset)
                }
                .scrollIndicators(controller.scrolls ? .automatic : .never)
                .scrollDisabled(!controller.scrolls)
                .onAppear {
                    if controller.scrolls, let highlighted = controller.highlighted {
                        proxy.scrollTo(AnyHashable(highlighted), anchor: .center)
                    }
                }
                .onChange(of: controller.highlighted) { _, highlighted in
                    if controller.scrolls, let highlighted { proxy.scrollTo(AnyHashable(highlighted)) }
                }
            }
        }
        .frame(width: controller.listWidth, height: controller.listHeight)
        .background {
            shape.fill(Palette.menu)
                .shadow(color: Palette.dropShadow, radius: 14, y: 6)
                .shadow(color: Palette.dropShadow.opacity(0.6), radius: 1, y: 0.5)
        }
        .clipShape(shape)
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
        .overlay(shape.inset(by: 1).stroke(LinearGradient(colors: [Palette.highlight, .clear], startPoint: .top, endPoint: UnitPoint(x: 0.5, y: 0.12)), lineWidth: 1))
        .padding(DropdownMetrics.shadowMargin)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
        .accessibilityElement(children: .contain)
    }

    @ViewBuilder private func lineView(_ line: DropdownLine<ID>) -> some View {
        switch line {
        case .header(let text, _):
            SectionLabel(text)
                .lineLimit(1)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .bottomLeading)
                .padding(.leading, 9)
                .padding(.bottom, 6)
                .frame(height: DropdownMetrics.headerHeight)
        case .rule:
            Hairline()
                .padding(.horizontal, 4)
                .frame(height: DropdownMetrics.ruleHeight)
        case .item(let item):
            DropdownRow(item: item, selected: item.id == controller.selection && item.kind == .option,
                        highlighted: item.id == controller.highlighted, controller: controller)
        case .noMatch(let text):
            Text("Nothing matches “\(text)”")
                .font(.ui(12.5))
                .foregroundStyle(Palette.label3)
                .frame(maxWidth: .infinity, alignment: .leading)
                .padding(.leading, 30)
                .frame(height: DropdownMetrics.rowHeight)
        }
    }
}

private struct DropdownRow<ID: Hashable>: View {
    let item: DropdownItem<ID>
    let selected: Bool
    let highlighted: Bool
    let controller: DropdownController<ID>

    var body: some View {
        Button {
            controller.choose(item.id)
        } label: {
            content
        }
        .buttonStyle(DropdownRowStyle(highlighted: highlighted && item.isChoosable))
        .disabled(!item.isChoosable)
        .onHover { inside in
            if inside, item.isChoosable { controller.highlighted = item.id }
        }
        .accessibilityLabel([item.title, item.subtitle, item.detail].compactMap { $0 }.joined(separator: ", "))
        .accessibilityAddTraits(selected ? .isSelected : [])
    }

    private var content: some View {
        HStack(spacing: 8) {
            // A fixed column even when empty: an empty conditional takes no room in a stack,
            // and the titles of unselected rows slid under the checkmark.
            Color.clear
                .frame(width: 14)
                .overlay { leading }
            VStack(alignment: .leading, spacing: 2) {
                HStack(spacing: 6) {
                    Text(item.title)
                        .font(item.titleMono ? .mono(12, selected ? .semibold : .medium) : .ui(13, selected ? .semibold : .medium))
                        .foregroundStyle(item.kind == .note ? Palette.label2 : Palette.label)
                        .truncationMode(.middle)
                    ForEach(item.badges, id: \.self) { badge in
                        Text(badge.text)
                            .font(.ui(10, .semibold))
                            .foregroundStyle(badge.tone.color)
                            .padding(.horizontal, 5)
                            .frame(height: 16)
                            .background(badge.tone.fill, in: RoundedRectangle(cornerRadius: 4, style: .continuous))
                            .fixedSize()
                    }
                }
                if let subtitle = item.subtitle {
                    Text(subtitle)
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                }
            }
            .lineLimit(1)
            Spacer(minLength: 10)
            if let detail = item.detail {
                HStack(spacing: 5) {
                    if let tone = item.detailTone { StatusDot(color: tone.color, size: 6) }
                    Text(detail)
                        .font(item.detailMono ? .mono(11) : .ui(11.5))
                        .foregroundStyle(Palette.label2)
                }
                .fixedSize()
            }
        }
        .padding(.horizontal, 8)
        .frame(height: item.subtitle == nil ? DropdownMetrics.rowHeight : DropdownMetrics.richRowHeight)
        .opacity(item.isEnabled || item.kind == .note ? 1 : 0.45)
        .contentShape(Rectangle())
    }

    @ViewBuilder private var leading: some View {
        if selected {
            Image(systemName: "checkmark")
                .font(.ui(10.5, .bold))
                .foregroundStyle(Palette.accentText)
        } else if let systemImage = item.systemImage {
            Image(systemName: systemImage)
                .font(.ui(11, .medium))
                .foregroundStyle(item.detailTone == .warning && item.kind == .note ? Palette.warning : Palette.label2)
        }
    }
}

/// A row's highlight: the accent tint under the keyboard or the pointer, a deeper one while
/// pressed.
private struct DropdownRowStyle: ButtonStyle {
    var highlighted: Bool

    func makeBody(configuration: Configuration) -> some View {
        configuration.label
            .background {
                RoundedRectangle(cornerRadius: 6, style: .continuous)
                    .fill(configuration.isPressed ? Palette.accentRing.opacity(0.55) : highlighted ? Palette.accentTint : .clear)
            }
    }
}

/// "Type to filter", or what has been typed, over a long list. The list's window is never key,
/// so this is drawn text fed by the key monitor rather than a field.
private struct DropdownFilterLine: View {
    let text: String

    var body: some View {
        HStack(spacing: 7) {
            Image(systemName: "magnifyingglass")
                .font(.ui(11.5, .medium))
                .foregroundStyle(Palette.label3)
            if text.isEmpty {
                Text("Type to filter")
                    .foregroundStyle(Palette.label3)
            } else {
                Text(text)
                    .foregroundStyle(Palette.label)
                Rectangle()
                    .fill(Palette.accent)
                    .frame(width: 1.5, height: 14)
            }
            Spacer(minLength: 0)
            if !text.isEmpty { KeyHint("esc") }
        }
        .font(.ui(12.5))
        .lineLimit(1)
        .padding(.horizontal, 13)
        .frame(height: DropdownMetrics.filterHeight - 1)
    }
}
