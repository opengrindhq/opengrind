import AppKit
import Foundation
import OpenGrindCore

/// `--title-bar-check --data-root=<dir> --snapshots=<dir>` (add `--demo` for the interview room): double-clicks along the
/// window's top row on each kind of screen, with real mouse events sent through the window, and writes what acted as a title
/// bar to `title-bar-check.txt`. Then a few single clicks on the row's own buttons, timed, to show they act on the first click.
///
/// The row is meant to be the window's title bar wherever nothing a person clicks is drawn. Accessibility
/// can't tell a button from empty space there, so this sends the clicks and looks at what happened. While it runs the
/// title-bar action is counted instead of done (`TitleBarAction.standIn`), so the window isn't zoomed at every point; where
/// AppKit's own toolbar is under the pointer AppKit zooms by itself, so that is seen in the window's frame and put back.
@MainActor
enum TitleBarCheck {
    /// The row's middle, from the window's top, and the step between points along it.
    static let rowY: CGFloat = 30
    static let step: CGFloat = 32

    private static var acted = 0
    /// Presses handed straight to the title bar's view, when the app is in the background.
    private static var directs = 0
    /// Double-clicks sent through the window's `sendEvent`.
    private static var sent = 0
    private static var lines: [String] = []

    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        MenuWatch.install()
        await ClickWindow.enableAccessibility()
        TitleBarAction.standIn = { _ in acted += 1 }
        lines = ["App active: \(NSApp.isActive). System Settings: a double-click does \(TitleBarAction.current). Legend: . empty and acted, x empty and dead, "
            + "B AppKit and the app both acted, c control left alone, ! control acted as title bar, s control not clicked (it leaves or opens something), e the edge of a control, ? a control read before and gone since, "
            + "A AppKit's toolbar acted, a AppKit's own and didn't, - the lights or a toolbar item."]

        let first = app.allEntries(limit: 1).first?.id
        // First, while nothing has been double-clicked yet: in a long run a press now and then stopped reaching the buttons.
        if let first, let dossier = try? await app.loadDossier(id: first) {
            await firstClicks(app, first: first, dossier: dossier)
        }
        for section in [AppModel.Section.home, .explore, .lists, .companies, .feed, .share, .history] {
            await sweep(section.rawValue, app) { app.go(section) }
        }
        await sweep("settings", app) { app.showSettings(.account) }
        await sweep("explore-no-sidebar", app) {
            UserDefaults.standard.set(false, forKey: LibraryDefaults.showSidebarKey)
            app.go(.explore)
        }
        UserDefaults.standard.set(true, forKey: LibraryDefaults.showSidebarKey)
        await sweep("explore-card", app) {
            app.go(.explore)
            let explore = app.exploreScreenModel()
            explore.show(category: "fundamentals")
            for _ in 0..<20 where app.openCardID == nil {
                try? await Task.sleep(for: .milliseconds(250))
                if let card = explore.listedIDs().first { app.showCard(card, among: explore.listedIDs(), title: explore.categoryName) }
            }
            if app.openCardID == nil { lines.append("explore-card: no card opened") }
        }
        app.closeCard()
        if let first {
            await sweep("question", app) { app.go(.explore); app.open(.question(first)) }
        }
        await sweep("list", app) { app.go(.lists); app.open(.list("dsa-essential-150")) }
        await sweep("company", app) { app.go(.companies); app.open(.company("amazon")) }
        // The start sheet is a sheet over the page, with no title row of its own: nothing to sweep.
        if let design = app.systemDesign.index?.questions.first(where: \.hasSolution)?.id {
            await sweep("full-solution", app) {
                app.go(.explore)
                app.openQuestion(design)
                try? await Task.sleep(for: .milliseconds(800))
                QuestionTabRequest.current = .solutions
                QuestionTabRequest.shared.revealsSolutions = true
                try? await Task.sleep(for: .milliseconds(800))
                QuestionTabRequest.shared.opensFullWindow = true
                try? await Task.sleep(for: .milliseconds(800))
            }
            QuestionTabRequest.shared.opensFullWindow = false
            QuestionTabRequest.shared.revealsSolutions = false
            QuestionTabRequest.current = nil
            app.fullSolution = nil
            await sweep("system-design-room", app, room: true) {
                app.go(.explore)
                app.openSystemDesign(design)
                for _ in 0..<40 where app.systemDesignPractice?.question == nil { try? await Task.sleep(for: .milliseconds(150)) }
            }
            await app.closeSystemDesign()
        }
        if let first, let dossier = try? await app.loadDossier(id: first) {
            await sweep("practice-room", app, room: true) {
                app.go(.explore)
                app.enterPractice(problem: dossier, language: .python, isRandom: false)
                try? await Task.sleep(for: .milliseconds(800))
            }
            app.leavePractice()
        }
        if app.options.demo, let first {
            app.go(.explore)
            app.startSession(on: first, kind: .interview)
            if let setup = app.setup {
                setup.mode = .text
                Task { await setup.start() }
                for _ in 0..<200 where app.interview?.snapshot.problemRevealed != true { try? await Task.sleep(for: .milliseconds(100)) }
                if app.interview != nil {
                    await endClick(app)
                    await sweep("interview-room", app, room: true) {}
                }
                app.leaveRoomQuietly()
            }
        } else {
            lines.append("interview-room: not checked (it needs --demo)")
        }
        TitleBarAction.standIn = nil
        lines.append("Double-clicks: \(sent) went through window.sendEvent, "
            + (directs == 0 ? "none were handed directly to the title bar's view." : "\(directs) were handed directly to the title bar's view (the app was in the background)."))
        write(app)
        try? await Task.sleep(for: .seconds(1))
        // Not `terminate`: after the rooms it can wait on a question nobody answers, and a check left open covers the next run.
        exit(0)
    }

    // MARK: - One screen

    private static var window: NSWindow? { NSApp.windows.first { $0.isVisible && $0.canBecomeMain } }

    /// What the screen is, to tell whether a double-click on a control took the person somewhere.
    private static func place(_ app: AppModel) -> String {
        "\(app.windowScreen.key) \(app.section.rawValue) \(app.path) \(app.listSheet != nil) \(app.searchBox != nil) \(app.fullSolution != nil)"
    }

    /// Double-clicks every `step` points along the row's middle. A control is double-clicked once, wherever the points fall on it;
    /// in a room only its panel toggles are, since the rest leave the room or open something.
    private static func sweep(_ name: String, _ app: AppModel, room: Bool = false, open: () async -> Void) async {
        // `--click-pages=home,question` limits the check as it does the click tour.
        guard app.options.clickPages.isEmpty || app.options.clickPages.contains(where: name.hasPrefix) else { return }
        await open()
        try? await Task.sleep(for: .milliseconds(1200))
        guard let window, let frameView = window.contentView?.superview, let content = window.contentView else {
            lines.append("\(name): no window")
            return
        }
        // In front of any other window, without making the app active: a click on a covered window can be lost.
        window.orderFrontRegardless()
        try? await Task.sleep(for: .milliseconds(300))
        let here = place(app)
        let height = frameView.bounds.height
        var elements = ClickWindow.elements(of: window)
        var row = ""
        var dead: [String] = []
        var actedOnControls: [String] = []
        var triedControls: [CGRect] = []
        var counts = (empty: 0, emptyActed: 0, controls: 0, controlsActed: 0, appKit: 0, appKitActed: 0, both: 0)
        let middle = stride(from: CGFloat(12), to: frameView.bounds.width - 8, by: step).map { CGPoint(x: $0, y: height - rowY) }
        // Every other control in the row, at its centre: a page's own controls can sit off the middle line, beside its title
        // (Lists' New list, Companies' choices). The empty space there is the same space as on the middle line.
        let others = elements.filter { element in
            element.isTitleBarControl && element.centre.y > height - Metrics.toolbarHeight && element.centre.y < height
                && element.clip.contains(element.centre) && !middle.contains { element.frame.insetBy(dx: -1, dy: -1).contains($0) }
        }.map(\.centre)
        for (index, point) in (middle + others).enumerated() {
            let lower = index >= middle.count
            let x = point.x
            if index == middle.count { row += "\n   others: " }
            guard let hit = frameView.hitTest(point) else { row += " "; continue }
            let hitName = String(describing: type(of: hit)).components(separatedBy: "<").first ?? "?"
            // Within 3 points of a control's edge its accessibility frame and its clickable shape can differ: left out.
            if elements.contains(where: { $0.isTitleBarControl && $0.frame.insetBy(dx: -3, dy: -3).contains(point) && !$0.frame.insetBy(dx: 3, dy: 3).contains(point) }) {
                if !lower { row += "e" }
                continue
            }
            let control = elements.first { $0.isTitleBarControl && $0.frame.contains(point) && $0.clip.contains(point) }
            if lower, control == nil { continue }
            if !(hit === content || hit.isDescendant(of: content)) {
                // AppKit's own: the lights and a toolbar item's control are left alone; its toolbar's empty part is AppKit's to zoom.
                if hitName.contains("Theme") && hitName != "NSThemeFrame" || isInToolbarItem(hit) {
                    row += "-"
                    continue
                }
                counts.appKit += 1
                // A toolbar item's own control (the sidebar's toggle) is AppKit's to handle.
                if control != nil {
                    row += "-"
                    continue
                }
                let zoomed = await appKitDoubleClick(point, in: window)
                if zoomed { counts.appKitActed += 1 }
                row += zoomed ? "A" : "a"
                continue
            }
            if let control {
                counts.controls += 1
                // AppKit's hit test sends a press here to the title bar's view: the control would never get it.
                if isTitleBarSpace(hit) {
                    // A control that left the page and was opened again can linger in the list read before: read it again.
                    let fresh = ClickWindow.elements(of: window)
                    guard fresh.contains(where: { $0.frame == control.frame && $0.name == control.name }) else {
                        elements = fresh
                        counts.controls -= 1
                        row += "?"
                        continue
                    }
                    counts.controlsActed += 1
                    let space = hit.convert(hit.bounds, to: nil)
                    actedOnControls.append("\(Int(x)) \(control.role) \"\(control.name)\" is under the title bar's view (x \(Int(space.minX))–\(Int(space.maxX)), "
                        + "\(Int(height - space.maxY))–\(Int(height - space.minY)) from the top; the control \(Int(control.frame.minX))–\(Int(control.frame.maxX)))"
                        + (place(app) != here ? "; the screen is not the one the sweep began on" : ""))
                    row += "!"
                    continue
                }
                if triedControls.contains(control.frame) { row += "c"; continue }
                triedControls.append(control.frame)
                if room ? !control.isToggle : control.leavesOrOpens || control.isMenu {
                    row += "s"
                    continue
                }
                let before = acted
                await doubleClick(point, in: window)
                ClickWindow.closeMenus()
                if acted > before {
                    counts.controlsActed += 1
                    actedOnControls.append("\(Int(x)) \(control.role) \"\(control.name)\"")
                    row += "!"
                } else {
                    row += "c"
                }
                if place(app) != here {
                    await open()
                    try? await Task.sleep(for: .milliseconds(1200))
                    elements = ClickWindow.elements(of: window)
                }
                continue
            }
            counts.empty += 1
            let before = acted
            let (frame, miniaturized) = (window.frame, window.isMiniaturized)
            await doubleClick(point, in: window)
            // AppKit acting by itself as well as the app: one double-click would zoom twice.
            try? await Task.sleep(for: .milliseconds(300))
            let appKitActed = window.frame != frame || window.isMiniaturized != miniaturized
            if appKitActed {
                if window.isMiniaturized { window.deminiaturize(nil) }
                window.setFrame(frame, display: true, animate: false)
                try? await Task.sleep(for: .milliseconds(300))
                counts.both += 1
                row += "B"
                lines.append("   BOTH AppKit and the app acted at \(Int(x))")
            } else if acted > before {
                counts.emptyActed += 1
                row += "."
            } else {
                let under = elements.filter { $0.frame.contains(point) && $0.clip.contains(point) }
                    .min { $0.frame.width * $0.frame.height < $1.frame.width * $1.frame.height }
                dead.append("\(Int(x)) \(hitName) \(under.map { "\($0.role) \"\($0.name.prefix(40))\"" } ?? "")")
                row += "x"
            }
        }
        // Posted clicks reach SwiftUI only in a window that can be seen: another window over this one loses them.
        if !window.occlusionState.contains(.visible) { lines.append("   WINDOW COVERED during \(name): its numbers don't count") }
        lines.append("== \(name): empty \(counts.empty) (\(counts.empty - counts.emptyActed) dead), controls \(counts.controls) "
            + "(\(counts.controlsActed) acted), AppKit \(counts.appKit) (\(counts.appKitActed) zoomed), both \(counts.both)")
        lines.append("   \(row)")
        for line in dead { lines.append("   dead at \(line)") }
        for line in actedOnControls { lines.append("   CONTROL ACTED at \(line)") }
        Log.notice("Title bar check: \(lines.suffix(1 + dead.count + actedOnControls.count + 1).joined(separator: " | "))")
    }

    private static func isInToolbarItem(_ view: NSView) -> Bool {
        var node: NSView? = view
        while let current = node {
            if String(describing: type(of: current)).hasPrefix("ToolbarItemHostingView") { return true }
            node = current.superview
        }
        return false
    }

    // MARK: - Clicks

    /// Press, release, press with a click count of two, release, as the mouse sends a double-click. The first press goes
    /// through the window's `sendEvent`, so AppKit's hit test decides what gets it; the rest wait in the event queue, where a
    /// control's own tracking loop takes them.
    private static func doubleClick(_ point: CGPoint, in window: NSWindow) async {
        // In an app that isn't active AppKit asks the view under a press whether it takes first clicks and then keeps the press
        // from it anyway (an app in the background can't be activated by its own events). A person's click activates the app
        // first. So where SwiftUI's hit test gives the press to the title bar's own view, the events are handed to that view.
        if !NSApp.isActive, let frameView = window.contentView?.superview, let space = frameView.hitTest(point),
           isTitleBarSpace(space) {
            return await handDirectly(point, to: space, in: window)
        }
        let start = ProcessInfo.processInfo.systemUptime
        func event(_ type: NSEvent.EventType, count: Int, at offset: TimeInterval) -> NSEvent? {
            NSEvent.mouseEvent(with: type, location: point, modifierFlags: [], timestamp: start + offset, windowNumber: window.windowNumber,
                               context: nil, eventNumber: 0, clickCount: count, pressure: type == .leftMouseDown ? 1 : 0)
        }
        let later: [(NSEvent.EventType, Int, TimeInterval)] = [(.leftMouseUp, 1, 0.05), (.leftMouseDown, 2, 0.12), (.leftMouseUp, 2, 0.17)]
        for (type, count, offset) in later {
            guard let posted = event(type, count: count, at: offset) else { continue }
            let timer = Timer(timeInterval: offset, repeats: false) { _ in NSApp.postEvent(posted, atStart: false) }
            RunLoop.main.add(timer, forMode: .common)
        }
        if let down = event(.leftMouseDown, count: 1, at: 0) { sent += 1; window.sendEvent(down) }
        // Past the system's double-click time, so the next point's first press isn't taken as a third click.
        try? await Task.sleep(for: .seconds(max(0.45, NSEvent.doubleClickInterval + 0.1)))
    }

    private static func isTitleBarSpace(_ view: NSView) -> Bool {
        NSStringFromClass(type(of: view)).contains("TitleBarSpace")
    }

    private static func handDirectly(_ point: CGPoint, to view: NSView, in window: NSWindow) async {
        let start = ProcessInfo.processInfo.systemUptime
        for (type, count, offset) in [(NSEvent.EventType.leftMouseDown, 1, 0.0), (.leftMouseUp, 1, 0.05), (.leftMouseDown, 2, 0.12), (.leftMouseUp, 2, 0.17)] {
            guard let event = NSEvent.mouseEvent(with: type, location: point, modifierFlags: [], timestamp: start + offset, windowNumber: window.windowNumber,
                                                 context: nil, eventNumber: 0, clickCount: count, pressure: type == .leftMouseDown ? 1 : 0) else { continue }
            if type == .leftMouseDown { view.mouseDown(with: event) } else { view.mouseUp(with: event) }
            try? await Task.sleep(for: .milliseconds(50))
        }
        directs += 1
        try? await Task.sleep(for: .seconds(max(0.45, NSEvent.doubleClickInterval + 0.1)))
    }

    /// Where AppKit's own toolbar is under the pointer: whether AppKit zoomed (or minimized), put back as it was.
    private static func appKitDoubleClick(_ point: CGPoint, in window: NSWindow) async -> Bool {
        let frame = window.frame
        let before = acted
        await doubleClick(point, in: window)
        try? await Task.sleep(for: .milliseconds(300))
        let appKitActed = window.frame != frame || window.isMiniaturized
        if window.isMiniaturized { window.deminiaturize(nil) }
        if window.frame != frame {
            window.setFrame(frame, display: true, animate: false)
            try? await Task.sleep(for: .milliseconds(300))
        }
        // The app acts here only when AppKit didn't; both would make one double-click zoom twice.
        if appKitActed && acted > before {
            lines.append("   BOTH AppKit and the app acted at \(Int(point.x))")
        }
        return appKitActed || acted > before
    }

    // MARK: - First clicks

    /// One click on Back on a question's page and in the practice room, and on Finish, each timed from the release to what it
    /// does. A gesture over a button would hold it until the double-click time had passed.
    private static func firstClicks(_ app: AppModel, first: String, dossier: ProblemDossier) async {
        app.go(.explore)
        app.open(.question(first))
        try? await Task.sleep(for: .milliseconds(1200))
        await timedClick("question Back", app, control: isBack) { app.path.isEmpty }
        app.go(.explore)
        app.open(.question(first))
        try? await Task.sleep(for: .milliseconds(1200))
        // A double-click on Back goes back once and doesn't zoom.
        if let window, let back = backButton(app, in: window) {
            let (before, path) = (acted, app.path.count)
            await doubleClick(back.centre, in: window)
            lines.append("question Back double-clicked: pages pushed \(path) → \(app.path.count), title bar acted \(acted - before) times")
        }
        app.enterPractice(problem: dossier, language: .python, isRandom: false)
        try? await Task.sleep(for: .milliseconds(1500))
        await timedClick("practice Finish", app, control: { $0.role == "AXButton" && $0.name.contains("Finish") }) { app.practice?.isFinished == true || app.practice == nil }
        if app.practice != nil { app.leavePractice() }
        try? await Task.sleep(for: .milliseconds(800))
        app.enterPractice(problem: dossier, language: .python, isRandom: false)
        try? await Task.sleep(for: .milliseconds(1500))
        await timedClick("practice Back", app, control: isBack) {
            app.practice == nil || app.roomLeave != nil
        }
        if app.roomLeave != nil { app.confirmRoomLeave() }
        if app.practice != nil { app.leavePractice() }
        try? await Task.sleep(for: .milliseconds(800))
    }

    private static func endClick(_ app: AppModel) async {
        await timedClick("interview End", app, control: { $0.role == "AXButton" && $0.name.hasPrefix("End") }) { app.interview?.isConfirmingEnd == true }
        app.interview?.isConfirmingEnd = false
    }

    private static func backButton(_ app: AppModel, in window: NSWindow) -> ClickWindow.Element? {
        let top = window.frame.height - Metrics.toolbarHeight
        return ClickWindow.elements(of: window).first { $0.frame.midY >= top && isBack($0) }
    }

    /// Back: the first button of the row past the traffic lights and the toolbar's item.
    private static func isBack(_ element: ClickWindow.Element) -> Bool {
        element.role == "AXButton" && (130...420).contains(element.frame.minX)
    }

    /// Clicks the first control in the row that `control` picks and waits up to a second and a half for `done`.
    private static func timedClick(_ name: String, _ app: AppModel, control: (ClickWindow.Element) -> Bool, done: () -> Bool) async {
        guard let window else { return }
        let top = window.frame.height - Metrics.toolbarHeight
        guard let element = ClickWindow.elements(of: window).first(where: { $0.frame.midY >= top && control($0) }) else {
            lines.append("\(name): not found in the row")
            return
        }
        let before = acted
        ClickWindow.click(element.centre, in: window)
        let released = ProcessInfo.processInfo.systemUptime + ClickWindow.pressTime
        var after: TimeInterval?
        for _ in 0..<150 {
            try? await Task.sleep(for: .milliseconds(10))
            if done() { after = ProcessInfo.processInfo.systemUptime - released; break }
        }
        let result = after.map { "acted \(max(0, Int($0 * 1000))) ms after the release" } ?? "did nothing in 1.5 s"
        lines.append("\(name) clicked once: \(result); title bar acted \(acted - before) times")
    }

    private static func write(_ app: AppModel) {
        let text = lines.joined(separator: "\n") + "\n"
        Log.notice("Title bar check done:\n\(text)")
        guard let directory = app.options.snapshotDirectory else { return }
        try? FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        try? Data(text.utf8).write(to: directory.appending(path: "title-bar-check.txt"))
    }
}

private extension ClickWindow.Element {
    /// What a person clicks or types in, a little wider than the click tour's list: a slider, a segmented control, a web view.
    var isTitleBarControl: Bool {
        isControl || ["AXSlider", "AXSegmentedControl", "AXIncrementor", "AXWebArea", "AXTable", "AXOutline", "AXColorWell"].contains(role)
    }

    /// A room's panel toggle: two presses leave it as it was.
    var isToggle: Bool {
        let words = name.lowercased()
        return words.hasPrefix("hide ") || words.hasPrefix("show ")
    }

    /// A native menu runs a tracking loop of its own, and one opened by posted clicks kept every later click from arriving.
    var isMenu: Bool { ["AXMenuButton", "AXPopUpButton", "AXComboBox"].contains(role) }

    /// A double-click here would leave the page or open a sheet, which the sweep can't put back.
    var leavesOrOpens: Bool {
        let words = name.lowercased()
        return ["finish", "end", "new list", "share", "flag", "interview", "learn", "practice", "start", "sign"].contains { words.contains($0) }
    }
}
