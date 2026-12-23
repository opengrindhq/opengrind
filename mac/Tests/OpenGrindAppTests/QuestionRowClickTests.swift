import AppKit
import SwiftUI
import Testing
@testable import OpenGrindApp

/// A question's row clicked with the mouse, in the whole window: Explore's table, the search box's results and an open list.
@Suite("Question rows clicked", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
@MainActor
struct QuestionRowClickTests {
    enum Place: String, CaseIterable { case explore, search, list }

    enum Click: String, CaseIterable {
        case single
        /// The second click comes before the page has changed.
        case quickDouble
        /// The second click lands on the page the first one opened.
        case slowDouble
    }

    /// Says it is the key window, and stays far off every screen.
    private final class FarWindow: NSWindow {
        override func constrainFrameRect(_ frame: NSRect, to screen: NSScreen?) -> NSRect { frame }
        override var canBecomeKey: Bool { true }
        override var isKeyWindow: Bool { true }
        override var isMainWindow: Bool { true }
    }

    private static let size = CGSize(width: 1440, height: 900)

    private func window(_ app: AppModel) -> NSWindow {
        let window = FarWindow(contentRect: CGRect(origin: CGPoint(x: -20_000, y: -20_000), size: Self.size), styleMask: .borderless, backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        let view = NSHostingView(rootView: RootView(app: app))
        view.sizingOptions = []  // the window keeps its size, whatever page is in it
        window.contentView = view
        window.setContentSize(Self.size)
        window.orderBack(nil)
        return window
    }

    /// Taking an event from the app's queue stops the run loop it is taken in, and the test process quits when its own stops. So a test
    /// that clicks runs in a run loop inside that one, which starts again.
    private final class InnerRunLoop {
        private var isOver = false

        init() {
            CFRunLoopPerformBlock(CFRunLoopGetMain(), CFRunLoopMode.defaultMode.rawValue) { [self] in
                while !isOver { CFRunLoopRunInMode(.defaultMode, 0.2, false) }
            }
            CFRunLoopWakeUp(CFRunLoopGetMain())
        }

        func end() { isOver = true }
    }

    /// The app says it is in front while a test clicks, as it is when a person does: in an app behind another, AppKit keeps the first
    /// click from a table.
    @MainActor
    private enum InFront {
        static func swap() {
            guard let own = class_getInstanceMethod(NSApplication.self, #selector(getter: NSApplication.isActive)),
                  let always = class_getInstanceMethod(NSApplication.self, #selector(getter: NSApplication.isActiveForClicks)) else { return }
            method_exchangeImplementations(own, always)
        }
    }

    /// One press and release, taken from the app's event queue as real ones are: a table reads the release itself while it tracks the
    /// mouse, and `NSApp.currentEvent`, which the rows ask for the click count, is the event being handled.
    private func click(_ point: CGPoint, in window: NSWindow, count: Int) throws {
        for kind in [NSEvent.EventType.leftMouseDown, .leftMouseUp] {
            NSApp.postEvent(try #require(NSEvent.mouseEvent(
                with: kind, location: point, modifierFlags: [], timestamp: ProcessInfo.processInfo.systemUptime, windowNumber: window.windowNumber,
                context: nil, eventNumber: 1, clickCount: count, pressure: kind == .leftMouseDown ? 1 : 0)), atStart: false)
        }
        deliver(in: window)
    }

    /// Hands the window every click waiting in the queue, as the app's own loop would. AppKit can hold a table's click for a moment and
    /// put it back in the queue, so waiting for a page delivers too.
    private func deliver(in window: NSWindow) {
        while let event = NSApp.nextEvent(matching: [.leftMouseDown, .leftMouseUp], until: .distantPast, inMode: .default, dequeue: true) {
            window.sendEvent(event)
        }
    }

    /// What the window shows, once two looks in a row are the same.
    @discardableResult
    private func still(_ window: NSWindow) async throws -> Data {
        let view = try #require(window.contentView)
        var last: Data?
        try await eventually("the page is still") {
            deliver(in: window)
            view.layoutSubtreeIfNeeded()
            let picture = view.bitmapImageRepForCachingDisplay(in: view.bounds)
            if let picture { view.cacheDisplay(in: view.bounds, to: picture) }
            let now = picture.flatMap { p in p.bitmapData.map { Data(bytes: $0, count: p.bytesPerRow * p.pixelsHigh) } }
            defer { last = now }
            return now != nil && now == last
        }
        return try #require(last)
    }

    /// Puts the place on screen, scrolled when asked. The ids are the questions it can open.
    private func show(_ place: Place, _ app: AppModel, _ window: NSWindow, scrolled: Bool) async throws -> Set<String> {
        let ids: [String]
        switch place {
        case .explore:
            try await eventually("Explore has rows") { app.exploreModel?.table.table.window === window && (app.exploreModel?.table.ids.count ?? 0) > 100 }
            try await still(window)
            let table = try #require(app.exploreModel?.table)
            table.table.scrollRowToVisible(scrolled ? 80 : 0)
            ids = (0..<120).compactMap { table.row(at: $0)?.id }
        case .search:
            app.openSearch()
            let box = try #require(app.searchBox)
            box.text = "tree"
            try await eventually("the box found questions") { box.hits.contains { $0.kind == .question } }
            window.contentView?.layoutSubtreeIfNeeded()
            return Set(box.hits.compactMap { if case .question(let id) = $0.target { id } else { nil } })
        case .list:
            try await still(window)
            ids = app.deckIDs(of: try #require(app.list("blind-75")))
            let middle = CGPoint(x: Self.points[0].0, y: Self.size.height / 2)
            let scroll = try #require(window.contentView?.hitTest(middle)?.enclosingScrollView)
            ClickWindow.scroll(scroll, to: scrolled ? 865 : 0)  // every point on a row, none on a heading
        }
        try await still(window)
        return Set(ids)
    }

    @Test("Explore: a click opens the row's question once, a double-click presses nothing more, and Back returns", arguments: Click.allCases)
    func explore(_ kind: Click) async throws { try await clicked(.explore, kind) }

    @Test("Search: a click opens the row's question once, a double-click presses nothing more, and Back returns", arguments: Click.allCases)
    func search(_ kind: Click) async throws { try await clicked(.search, kind) }

    @Test("A list: a click opens the row's question once, a double-click presses nothing more, and Back returns", arguments: Click.allCases)
    func list(_ kind: Click) async throws { try await clicked(.list, kind) }

    /// The page's start buttons lie where a row was: Practice, Solution, Learn and Interview, across the page at one height.
    @Test("The second click of a double-click starts nothing on the question's page", arguments: [(Place.explore, 350.0), (.search, 500.0), (.search, 700.0), (.list, 900.0)])
    func startButtons(_ place: Place, x: Double) async throws {
        try await clicked(place, .slowDouble, at: [(x, 260)])
    }

    /// Where a click can land on rows: down the page, and across it, so a second click meets different parts of the page that opened.
    private static let points = [(620.0, 380.0), (860.0, 760.0)]

    /// The search box's rows are fewer and higher up.
    private static let boxPoints = [(620.0, 300.0), (900.0, 380.0)]

    private func clicked(_ place: Place, _ kind: Click, at chosen: [(Double, Double)]? = nil) async throws {
        let loop = InnerRunLoop()
        defer { loop.end() }
        InFront.swap()
        defer { InFront.swap() }
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.launchWorkDone && app.repo != nil }
        app.go(.explore)
        if place == .list { app.open(.list("blind-75"), in: .lists) }
        let window = window(app)
        defer { window.close() }
        let (before, section) = (app.path, app.section)
        // The first click a window like this gets never reaches a table, so it goes to the empty top of the page.
        _ = try await show(place, app, window, scrolled: false)
        try click(CGPoint(x: 700, y: Self.size.height - 10), in: window, count: 1)
        app.closeSearch()
        try await still(window)
        for scrolled in place == .search || chosen != nil ? [false] : [false, true] {
            for (x, y) in chosen ?? (place == .search ? Self.boxPoints : Self.points) {
                let ids = try await show(place, app, window, scrolled: scrolled)
                let rows = shownRows(app)
                let point = CGPoint(x: x, y: Self.size.height - y)
                try click(point, in: window, count: 1)
                if kind == .quickDouble { try click(point, in: window, count: 2) }
                try await still(window)
                guard case .question(let id)? = app.path.last else {
                    Issue.record("\(place), scrolled \(scrolled), at \(x), \(y): nothing opened")
                    continue
                }
                #expect(app.path == before + [.question(id)] && ids.contains(id), "one question, of the place's own")
                if kind == .slowDouble {
                    let there = app.place
                    try click(point, in: window, count: 2)
                    try await still(window)
                    #expect(app.place == there)
                }
                let started = app.isSheetUp || app.fullSolution != nil || app.windowScreen.key != "library"
                #expect(!started && app.searchBox == nil, "\(place) at \(x), \(y): the second click pressed something on \(id)")
                app.back()
                #expect(app.path == before && app.section == section, "Back returns")
                try await still(window)
                if place == .explore { #expect(shownRows(app) == rows, "Back returns to the same rows") }
            }
        }
    }

    private func shownRows(_ app: AppModel) -> NSRange? {
        app.exploreModel.map { $0.table.table.rows(in: $0.table.table.visibleRect) }
    }
}

private extension NSApplication {
    @objc var isActiveForClicks: Bool { true }
}
