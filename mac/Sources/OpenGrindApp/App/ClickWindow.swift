import AppKit
import ApplicationServices
import ObjectiveC

/// The click tour's eyes and hands on a window (`ClickTour`): its accessibility tree read in
/// process, AppKit's own hit test, a click made of real mouse events, and guards that keep a
/// click inside the app.
@MainActor
enum ClickWindow {
    /// One element of a window's accessibility tree.
    struct Element {
        /// The element itself, to press it as an assistive app would.
        let node: NSObject?
        let role: String
        let subrole: String
        let name: String
        let value: String
        /// In the window's coordinates.
        let frame: CGRect
        let enabled: Bool
        let selected: Bool
        /// Has the keyboard's focus (a text field being typed in).
        let focused: Bool
        /// The part of the window it can be seen in: the window, cut by every scroll area it is in.
        let clip: CGRect
        /// The innermost scroll area it is in.
        let scrollArea: CGRect?
        /// The nearest AppKit view it belongs to: a click on it should reach that view.
        let owner: NSView?
        let hasChildren: Bool

        var centre: CGPoint { CGPoint(x: frame.midX, y: frame.midY) }
        /// What the tree digest keeps of it: no frame, so scrolling isn't a change; nothing for a
        /// scroll bar, whose value is the scroll position, or for an empty element.
        var line: String? {
            if ["AXScrollBar", "AXValueIndicator"].contains(role) || (role.isEmpty && name.isEmpty && value.isEmpty) { return nil }
            return "\(role)|\(name)|\(value.prefix(48))|\(selected ? "on" : "")|\(enabled ? "" : "off")"
        }

        /// The roles a person clicks.
        var isControl: Bool {
            ["AXButton", "AXRadioButton", "AXCheckBox", "AXPopUpButton", "AXMenuButton", "AXDisclosureTriangle", "AXLink",
             "AXRow", "AXTextField", "AXTextArea", "AXComboBox", "AXSearchField", "AXMenuItem", "AXTab"].contains(role)
        }
    }

    // MARK: - The accessibility tree

    /// SwiftUI builds its accessibility tree only once an assistive app asks for it. Asking
    /// through the accessibility API, from another thread so the main thread can answer, is
    /// enough; this process asks itself, which needs no permission.
    static func enableAccessibility() async {
        let pid = getpid()
        await Task.detached {
            let app = AXUIElementCreateApplication(pid)
            AXUIElementSetMessagingTimeout(app, 5)
            var windows: CFTypeRef?
            _ = AXUIElementCopyAttributeValue(app, kAXWindowsAttribute as CFString, &windows)
        }.value
        try? await Task.sleep(for: .milliseconds(300))
    }

    /// Every element in `window`, in the tree's order.
    static func elements(of window: NSWindow) -> [Element] {
        var out: [Element] = []
        let bounds = CGRect(origin: .zero, size: window.frame.size)
        func walk(_ object: Any, clip: CGRect, scrollArea: CGRect?, owner: NSView?, depth: Int) {
            guard depth < 80 else { return }
            let node = object as AnyObject
            let role = string(node, "accessibilityRole")
            let screen = node.accessibilityFrame?() ?? .zero
            // An element with no place of its own answers with an infinite or null frame.
            let finite = [screen.minX, screen.minY, screen.width, screen.height].allSatisfy(\.isFinite) && !screen.isNull
            let frame = finite ? window.convertFromScreen(screen) : .zero
            // A table answers with a stand-in for every row, drawn or not; the rows on screen are what a person clicks.
            let children: [Any] = if let table = node as? NSTableView {
                Array(table.rows(in: table.visibleRect).lowerBound..<table.rows(in: table.visibleRect).upperBound)
                    .compactMap { table.rowView(atRow: $0, makeIfNecessary: false) }
            } else {
                (node.accessibilityChildren?() ?? nil) ?? []
            }
            var (clip, scrollArea, owner) = (clip, scrollArea, owner)
            if let view = node as? NSView { owner = view }
            if role == "AXScrollArea" {
                clip = clip.intersection(frame)
                scrollArea = frame
            }
            if depth > 0 {
                out.append(Element(
                    node: node as? NSObject, role: role, subrole: string(node, "accessibilitySubrole"), name: name(of: node, role: role),
                    value: text(node.accessibilityValue?() ?? nil), frame: frame, enabled: node.isAccessibilityEnabled?() ?? true,
                    selected: node.isAccessibilitySelected?() ?? false, focused: node.isAccessibilityFocused?() ?? false, clip: clip, scrollArea: scrollArea, owner: owner,
                    hasChildren: !children.isEmpty))
            }
            for child in children { walk(child, clip: clip, scrollArea: scrollArea, owner: owner, depth: depth + 1) }
        }
        walk(window, clip: bounds, scrollArea: nil, owner: nil, depth: 0)
        return out
    }

    /// A control's name: its label, title or help, or for a row the text in it.
    private static func name(of node: AnyObject, role: String) -> String {
        for selector in ["accessibilityLabel", "accessibilityTitle"] {
            let candidate = string(node, selector)
            if !candidate.isEmpty { return candidate }
        }
        if ["AXRow", "AXCell", "AXButton", "AXGroup"].contains(role) {
            var parts: [String] = []
            func collect(_ object: Any, depth: Int) {
                guard depth < 6, parts.joined(separator: " ").count < 80 else { return }
                let child = object as AnyObject
                if string(child, "accessibilityRole") == NSAccessibility.Role.staticText.rawValue {
                    let words = text(child.accessibilityValue?() ?? nil)
                    if !words.isEmpty { parts.append(words) }
                }
                for next in (child.accessibilityChildren?() ?? nil) ?? [] { collect(next, depth: depth + 1) }
            }
            for child in (node.accessibilityChildren?() ?? nil) ?? [] { collect(child, depth: 0) }
            if !parts.isEmpty { return String(parts.joined(separator: " ").prefix(80)) }
        }
        return string(node, "accessibilityHelp")
    }

    /// An attribute that should be a string, read without trusting its type: SwiftUI answers
    /// some with an attributed string, which a typed call would fail to bridge.
    private static func string(_ node: AnyObject, _ name: String) -> String {
        let selector = NSSelectorFromString(name)
        guard let object = node as? NSObject, object.responds(to: selector) else { return "" }
        return text(object.perform(selector)?.takeUnretainedValue())
    }

    private static func text(_ value: Any?) -> String {
        switch value {
        case let string as String: string
        case let attributed as NSAttributedString: attributed.string
        case let number as NSNumber: number.stringValue
        default: ""
        }
    }

    // MARK: - Where a click goes

    /// Whether AppKit's hit test sends a click at the element's centre to the view it belongs to,
    /// and if not, what takes it: another view, a scroll view laid over it, the title bar.
    static func landing(of element: Element, in window: NSWindow) -> (landed: Bool, takenBy: String?) {
        guard let frameView = window.contentView?.superview ?? window.contentView else { return (false, "no window") }
        guard let hit = frameView.hitTest(element.centre) else { return (false, "nothing") }
        guard let owner = element.owner else { return (true, nil) }
        let inside = hit === owner || hit.isDescendant(of: owner)
        let hitScroll = (hit as? NSScrollView) ?? hit.enclosingScrollView
        let ownerScroll = (owner as? NSScrollView) ?? owner.enclosingScrollView
        if inside, hitScroll === ownerScroll { return (true, nil) }
        return (false, String(describing: type(of: hit)).components(separatedBy: "<").first ?? "a view")
    }

    // MARK: - A click

    /// Whether a click at `point` does its work in a window that isn't the active app's key
    /// window: the view under it takes first clicks (the library's views do, for the tours).
    static func takesFirstClick(at point: CGPoint, in window: NSWindow) -> Bool {
        if NSApp.isActive, window.isKeyWindow { return true }
        guard let frameView = window.contentView?.superview ?? window.contentView, let hit = frameView.hitTest(point),
              let event = NSEvent.mouseEvent(with: .leftMouseDown, location: point, modifierFlags: [], timestamp: 0,
                                             windowNumber: window.windowNumber, context: nil, eventNumber: 0, clickCount: 1, pressure: 1)
        else { return true }
        return hit.acceptsFirstMouse(for: event)
    }

    /// A left click at `point` (window coordinates), as the mouse makes one: the press goes
    /// through `NSWindow.sendEvent`, so AppKit's hit test decides what gets it. The release
    /// waits in the event queue, where a control that tracks the mouse (an AppKit button, a
    /// menu) takes it, or the run loop delivers it right after.
    static func click(_ point: CGPoint, in window: NSWindow) {
        let time = ProcessInfo.processInfo.systemUptime
        func event(_ type: NSEvent.EventType, at moment: TimeInterval) -> NSEvent? {
            NSEvent.mouseEvent(with: type, location: point, modifierFlags: [], timestamp: moment, windowNumber: window.windowNumber,
                               context: nil, eventNumber: 0, clickCount: 1, pressure: type == .leftMouseDown ? 1 : 0)
        }
        guard let down = event(.leftMouseDown, at: time), let up = event(.leftMouseUp, at: time + Self.pressTime) else { return }
        // The release comes a moment later, as a finger lifts: SwiftUI drops a press released in
        // the same turn of the run loop. A timer in the common modes posts it even while a
        // control's own tracking loop runs.
        let release = Timer(timeInterval: Self.pressTime, repeats: false) { _ in NSApp.postEvent(up, atStart: false) }
        RunLoop.main.add(release, forMode: .common)
        window.sendEvent(down)
    }

    /// Closes any open native menu, as Escape would.
    static func closeMenus() {
        for window in NSApp.windows where window.isVisible && String(describing: type(of: window)).contains("Menu") {
            for menu in elements(of: window) where menu.role == "AXMenu" {
                _ = (menu.node as AnyObject?)?.accessibilityPerformCancel?()
            }
            if window.isVisible { window.orderOut(nil) }
        }
    }

    /// How long a click holds the button down; callers wait at least this long after `click`.
    static let pressTime: TimeInterval = 0.09

    /// Scrolls `scrollView` so `offset` points of its content are above the visible part.
    static func scroll(_ scrollView: NSScrollView, to offset: CGFloat) {
        let clip = scrollView.contentView
        let flipped = scrollView.documentView?.isFlipped ?? true
        let height = scrollView.documentView?.frame.height ?? 0
        // Never past the end, where a person can't scroll: a clip view moved there shows only the page's background.
        let offset = min(offset, max(0, height - clip.bounds.height))
        let y = flipped ? offset : max(0, height - clip.bounds.height - offset)
        clip.scroll(to: NSPoint(x: clip.bounds.origin.x, y: y))
        scrollView.reflectScrolledClipView(clip)
    }

    /// Scrolls the scroll view that holds `element` so it sits in the middle of what shows;
    /// false when no scroll view holds it.
    static func reveal(_ element: Element, in window: NSWindow) -> Bool {
        guard let root = window.contentView else { return false }
        func all(_ view: NSView) -> [NSScrollView] { ((view as? NSScrollView).map { [$0] } ?? []) + view.subviews.flatMap(all) }
        let holders = all(root).filter { scroll in
            guard !scroll.isHiddenOrHasHiddenAncestor, let document = scroll.documentView else { return false }
            let frame = scroll.convert(scroll.bounds, to: nil)
            return frame.minX <= element.centre.x && element.centre.x <= frame.maxX
                && document.convert(document.bounds, to: nil).insetBy(dx: -1, dy: -1).contains(element.centre)
        }
        // The innermost: the smallest that holds it.
        guard let scroll = holders.min(by: { $0.frame.width * $0.frame.height < $1.frame.width * $1.frame.height }),
              let document = scroll.documentView else { return false }
        let shown = scroll.convert(scroll.bounds, to: nil)
        let clip = scroll.contentView
        let delta = shown.midY - element.centre.y
        var origin = clip.bounds.origin
        origin.y += (document.isFlipped ? 1 : -1) * delta
        clip.scroll(to: clip.constrainBoundsRect(NSRect(origin: origin, size: clip.bounds.size)).origin)
        scroll.reflectScrolledClipView(clip)
        return true
    }

    /// The scroll views in `rect` with more content than they show, left to right: the
    /// page's own and a side panel's. A table (Explore's list) is left alone: its rows are alike.
    static func scrollViews(in window: NSWindow, within rect: CGRect) -> [NSScrollView] {
        guard let root = window.contentView else { return [] }
        func all(_ view: NSView) -> [NSScrollView] { ((view as? NSScrollView).map { [$0] } ?? []) + view.subviews.flatMap(all) }
        return all(root).filter { scroll in
            guard !scroll.isHiddenOrHasHiddenAncestor, let document = scroll.documentView, !(document is NSTableView) else { return false }
            let frame = scroll.convert(scroll.bounds, to: nil)
            return rect.insetBy(dx: -2, dy: -2).contains(frame.insetBy(dx: 2, dy: 2)) && document.frame.height > scroll.contentView.bounds.height + 60
        }
        .sorted { $0.convert($0.bounds, to: nil).minX < $1.convert($1.bounds, to: nil).minX }
    }
}

// MARK: - Menus

/// A native menu (a SwiftUI `Menu`) runs its own tracking loop once open, sometimes inside the
/// very click that opened it, which then doesn't return until the menu closes. So the tour
/// never waits on an open menu: as one opens this notes its items and, a moment later, from a
/// timer that runs inside the menu's loop, chooses the item asked for (`choice`) or closes it.
/// Should the timer not run, a thread of its own presses Escape after two seconds.
@MainActor
enum MenuWatch {
    /// The items of the menu that opened since the last look.
    static var opened: [String]?
    /// The last menu's items, and which carried a checkmark: the choice already made.
    static var items: [String] = []
    static var checked: Set<String> = []
    /// The item to choose the next time a menu opens, instead of closing it.
    static var choice: String?
    nonisolated(unsafe) private static var tracking = false

    static func install() {
        NotificationCenter.default.addObserver(forName: NSMenu.didBeginTrackingNotification, object: nil, queue: nil) { note in
            guard let menu = note.object as? NSMenu, menu !== NSApp.mainMenu else { return }
            MainActor.assumeIsolated { began(menu) }
        }
        NotificationCenter.default.addObserver(forName: NSMenu.didEndTrackingNotification, object: nil, queue: nil) { _ in
            MainActor.assumeIsolated { tracking = false }
        }
    }

    private static func began(_ menu: NSMenu) {
        let shown = menu.items.filter { !$0.isSeparatorItem && !$0.isHidden }
        items = shown.map(\.title)
        checked = Set(shown.filter { $0.state == .on }.map(\.title))
        opened = items
        tracking = true
        let wanted = choice
        choice = nil
        let timer = Timer(timeInterval: 0.2, repeats: false) { _ in
            MainActor.assumeIsolated {
                menu.cancelTracking()
                if let wanted, let index = menu.items.firstIndex(where: { $0.title == wanted && $0.isEnabled }) {
                    menu.performActionForItem(at: index)
                }
            }
        }
        RunLoop.main.add(timer, forMode: .common)
        DispatchQueue.global().asyncAfter(deadline: .now() + 2) {
            guard tracking, let escape = NSEvent.keyEvent(with: .keyDown, location: .zero, modifierFlags: [], timestamp: 0, windowNumber: 0,
                                                         context: nil, characters: "\u{1B}", charactersIgnoringModifiers: "\u{1B}",
                                                         isARepeat: false, keyCode: 53) else { return }
            NSApp.postEvent(escape, atStart: true)
        }
    }

    static func take() -> [String]? {
        defer { opened = nil }
        return opened
    }
}

// MARK: - Nothing leaves the app

/// While the tour runs, a click that would open a web page, show Finder or write the
/// clipboard is noted instead (`ClickRules.Observation.external`).
@MainActor
enum ExternalGuard {
    static var calls: [String] = []

    static func install() {
        swap(NSWorkspace.self, #selector(NSWorkspace.open(_:)), #selector(NSWorkspace.clickTourOpen(_:)))
        swap(NSWorkspace.self, #selector(NSWorkspace.open(_:configuration:completionHandler:)),
             #selector(NSWorkspace.clickTourOpen(_:configuration:completionHandler:)))
        swap(NSWorkspace.self, #selector(NSWorkspace.activateFileViewerSelecting(_:)), #selector(NSWorkspace.clickTourReveal(_:)))
        swap(NSPasteboard.self, #selector(NSPasteboard.clearContents), #selector(NSPasteboard.clickTourClear))
        swap(NSPasteboard.self, #selector(NSPasteboard.setString(_:forType:)), #selector(NSPasteboard.clickTourSetString(_:forType:)))
    }

    private static func swap(_ type: AnyClass, _ original: Selector, _ replacement: Selector) {
        guard let a = class_getInstanceMethod(type, original), let b = class_getInstanceMethod(type, replacement) else {
            Log.error("Click tour: couldn't guard \(original)")
            return
        }
        method_exchangeImplementations(a, b)
    }

    /// Called from the swapped methods, which any thread may call: on the main thread it is noted at once, so the click that made
    /// the call sees it; from another thread it is noted on the main queue, and never traps.
    nonisolated static func note(_ what: String) {
        if Thread.isMainThread {
            MainActor.assumeIsolated { calls.append(what) }
        } else {
            DispatchQueue.main.async { MainActor.assumeIsolated { calls.append(what) } }
        }
    }
}

extension NSWorkspace {
    @objc func clickTourOpen(_ url: URL) -> Bool {
        ExternalGuard.note(url.isFileURL ? "a file" : "a web page (\(url.host() ?? url.absoluteString))")
        return true
    }

    @objc func clickTourOpen(_ url: URL, configuration: NSWorkspace.OpenConfiguration,
                             completionHandler: ((NSRunningApplication?, (any Error)?) -> Void)?) {
        ExternalGuard.note(url.isFileURL ? "a file" : "a web page (\(url.host() ?? url.absoluteString))")
    }

    @objc func clickTourReveal(_ urls: [URL]) {
        ExternalGuard.note("Finder")
    }
}

extension NSPasteboard {
    /// After the swap these call the originals, for every pasteboard but the clipboard.
    @objc func clickTourClear() -> Int {
        guard name == .general else { return clickTourClear() }
        ExternalGuard.note("the clipboard")
        return changeCount
    }

    @objc func clickTourSetString(_ string: String, forType type: NSPasteboard.PasteboardType) -> Bool {
        guard name == .general else { return clickTourSetString(string, forType: type) }
        ExternalGuard.note("the clipboard")
        return true
    }
}
