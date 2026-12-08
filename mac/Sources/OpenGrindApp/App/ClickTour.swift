import AppKit
import Foundation
import OpenGrindData
import OpenGrindSession

/// `--click-tour --data-root=<scratch> --snapshots=<dir>`: on every kind of library page, clicks
/// each control a person can click, the way the mouse does, and writes what every click did to
/// `click-report.json` in the snapshots folder, then quits. `--click-tour=large` or `=small` runs
/// one window size; `--click-pages=question,company` only the pages whose names start so.
///
/// For each page (`pages`) it reads the window's accessibility tree, scrolls through the page's
/// scroll views, and for each enabled control it hasn't tried: puts the page back as it was,
/// clicks the control's centre through `NSWindow.sendEvent` (`ClickWindow.click`), waits, and
/// compares what it sees with before (`ClickRules.judge`). A click that opens another page has
/// that page's back button checked: it must name this page and return here. A menu, a dropdown's
/// list or a sheet the click opened has its own items tried too. Controls that destroy, send,
/// start an interview, call a model or reach outside the app are never clicked
/// (`ClickRules.skipReason`), and while the tour runs a web page, Finder or the clipboard can't be
/// reached anyway (`ExternalGuard`). The account is never signed in, so nothing can be posted.
@MainActor
final class ClickTour {
    /// A page to try: how to put it on screen from anywhere, and the window to click in.
    struct Page {
        var name: String
        /// False when this catalog has no such page.
        var open: @MainActor (AppModel) async -> Bool
        var window: @MainActor (AppModel) -> NSWindow? = { _ in ClickTour.mainWindow }
        /// Whether the page's fit in the library's panel is measured.
        var inPanel = true
        /// False for a page only looked at: a room, whose controls end what the page was opened to show.
        var clicks = true
    }

    /// One scroll position of a page: the scroll view (by where it sits in the window) and how far down.
    struct Pass: Equatable {
        var scroller: CGRect?
        var offset: CGFloat = 0
    }

    let app: AppModel
    let directory: URL
    var report: ClickReport
    var runIndex = 0
    var size = ""
    private var kept: Kept

    /// What a click may change app-wide, as it was before the tour, put back after each click.
    struct Kept {
        var appearance: AppAppearance
        var settings: OpenGrindSettings
        var progress: LocalProgress
        var flags: [LocalQuestionFlag]
        var defaults: [String: Any]
        var settingsPane: SettingsPane
        /// Explore's category and filters, as `String(describing:)` of its query.
        var exploreCategory: String
        var exploreQuery: String
    }

    /// The library's window, found as the tour starts.
    static weak var mainWindow: NSWindow?

    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        // Only ever on a data root and a bundle id of their own (`LaunchOptions.tourRefusal`): a click may save a setting or a list.
        app.options.refuseUnsafeTour()
        mainWindow = NSApp.windows.first { $0.isVisible && $0.canBecomeMain }
        guard let directory = app.options.snapshotDirectory, mainWindow != nil else {
            Log.error("Click tour: needs --snapshots=")
            return NSApp.terminate(nil)
        }
        try? FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        ExternalGuard.install()
        MenuWatch.install()
        Log.listen()
        await ClickWindow.enableAccessibility()
        await prepare(app)
        let tour = ClickTour(app: app, directory: directory)
        await tour.go()
        NSApp.terminate(nil)
    }

    private init(app: AppModel, directory: URL) {
        self.app = app
        self.directory = directory
        let version = ClientVersion.current
        report = ClickReport(build: version, started: Date().formatted(.iso8601))
        kept = Kept(appearance: app.appearance, settings: app.settings, progress: app.progress, flags: app.questionFlags,
                    defaults: Self.defaultsDomain, settingsPane: app.settingsPane, exploreCategory: app.exploreScreenModel().category,
                    exploreQuery: String(describing: app.exploreScreenModel().query))
    }

    private func go() async {
        let wanted = app.options.clickTourSize
        let pages = Self.pages(app).filter { page in app.options.clickPages.isEmpty || app.options.clickPages.contains { page.name.hasPrefix($0) } }
        for (windowSize, label) in ShellTour.sizes where wanted == nil || wanted == label {
            size = label
            Self.mainWindow?.setContentSize(windowSize)
            report.runs.append(.init(size: label, window: [Int(windowSize.width), Int(windowSize.height)]))
            runIndex = report.runs.count - 1
            for page in pages {
                let result = await tour(page)
                report.runs[runIndex].pages.append(result)
                write()
            }
        }
        await putBack()
        app.go(.home)
        report.finished = true
        write()
    }

    // MARK: - A page

    private func tour(_ page: Page) async -> ClickReport.Page {
        var result = ClickReport.Page(name: page.name)
        guard await reopen(page, at: Pass()), let window = page.window(app) else {
            result.note = "not in this catalog"
            return result
        }
        result.place = app.title(of: app.place)
        if page.inPanel { result.fit = fit(of: window) }
        result.picture = await picture("\(size)-\(page.name)")
        dumpTree(of: window, as: "\(size)-\(page.name)")
        guard page.clicks else {
            app.listSheet = nil
            if let practice = app.practice {
                practice.close()
                app.clearPractice()
            }
            return result
        }
        // The sidebar and the window's own buttons are the same on every page: tried on two.
        let triesShell = Self.shellPages.contains(page.name)
        let panelRect = panel(of: window)
        var tried: Set<String> = []
        var clicked: [ClickRules.Candidate] = []
        for pass in passes(in: window) {
            if pass != Pass() { guard await reopen(page, at: pass) else { break } }
            let baseline = observe(window)
            var candidates: [ClickRules.Candidate] = []
            var shell: [ClickRules.Candidate] = []
            for (element, key) in controls(in: window, at: pass) where tried.insert(key).inserted {
                let inShell = window === Self.mainWindow && (element.centre.x < panelRect.minX - 1 || element.subrole.hasSuffix("Button") && element.subrole != "")
                if inShell, !triesShell { continue }
                let candidate = ClickRules.Candidate(key: key, role: element.role, label: element.name, frame: element.frame)
                if let reason = ClickRules.skipReason(role: element.role, subrole: element.subrole, label: element.name) {
                    result.controls.append(row(candidate, window, .skipped, reason))
                } else if inShell {
                    shell.append(candidate)
                } else {
                    candidates.append(candidate)
                }
            }
            let picks = ClickRules.picks(candidates, clickedBefore: clicked)
            result.controls += picks.repeats.map { row($0, window, .repeated, nil) }
            for candidate in picks.click + shell {
                clicked.append(candidate)
                result.controls += await attempt(candidate, on: page, at: pass, baseline: baseline)
            }
        }
        return result
    }

    /// The pages whose sidebar and window buttons are tried: a first page and a pushed one.
    static let shellPages: Set<String> = ["home", "question-dsa-problem"]

    /// The page's scroll positions: the top, then each scroll view a screenful at a time.
    private func passes(in window: NSWindow) -> [Pass] {
        var passes = [Pass()]
        for scroller in ClickWindow.scrollViews(in: window, within: panel(of: window)) {
            let visible = scroller.contentView.bounds.height
            let end = (scroller.documentView?.frame.height ?? 0) - visible
            let step = max(visible - 140, 120)
            var offset = step
            while offset < end + step, passes.count < 24 {
                passes.append(Pass(scroller: scroller.convert(scroller.bounds, to: nil), offset: min(offset, end)))
                offset += step
            }
        }
        return passes
    }

    /// The enabled controls a person can see at this pass, each with a key that finds it again:
    /// its role, name and place on the page (scrolled content counted from the page's top).
    private func controls(in window: NSWindow, at pass: Pass) -> [(ClickWindow.Element, String)] {
        let scrolledArea = pass.scroller.flatMap { scrollView(at: $0, in: window) }.map { $0.convert($0.bounds, to: nil) }
        let all = ClickWindow.elements(of: window).filter { $0.isControl && $0.enabled && $0.frame.width > 2 && $0.frame.height > 2 }
        // SwiftUI can give one control two elements, one inside or beside the other (a menu's
        // title and its chevron): it is clicked once, by the larger.
        let inner = all.filter { element in
            all.contains { other in
                other.role == element.role && other.name == element.name && other.frame != element.frame
                    && other.frame.insetBy(dx: -16, dy: -8).intersects(element.frame)
                    && other.frame.width * other.frame.height >= element.frame.width * element.frame.height
            }
        }.map(\.frame)
        return all.compactMap { element in
            guard !inner.contains(element.frame) else { return nil }
            var visible = element.clip.insetBy(dx: 1, dy: 1)
            var pageY = element.frame.midY
            if let area = scrolledArea, let scroll = element.scrollArea, area.insetBy(dx: -2, dy: -2).contains(scroll) {
                // Scrolled down, the page's top runs under its header: only the middle is clicked.
                visible = visible.intersection(CGRect(x: area.minX, y: area.minY + 10, width: area.width, height: area.height - 80))
                pageY -= pass.offset
            }
            guard visible.contains(element.centre) else { return nil }
            return (element, "\(element.role)|\(element.name)|\(Int((element.frame.minX / 6).rounded()))|\(Int((pageY / 8).rounded()))")
        }
    }

    // MARK: - A click

    /// Clicks one control and judges it against the page just before; a menu, a list, a popover
    /// or a sheet it opened has its items tried too.
    private func attempt(_ candidate: ClickRules.Candidate, on page: Page, at pass: Pass,
                         baseline: ClickRules.Observation) async -> [ClickReport.Control] {
        guard let window = await ready(page, at: pass, baseline: baseline), let element = await find(candidate, in: window, at: pass) else {
            let named = page.window(app).map { ClickWindow.elements(of: $0).filter { $0.name == candidate.label }.count } ?? 0
            _ = await picture("\(size)-\(page.name)-missing")
            return [row(candidate, Self.mainWindow, .missing, "not there once the page was put back (\(named) elements of that name; the page is \(placeName()))")]
        }
        let place = app.place
        let cameFrom = app.title(of: place)
        let before = observe(window)
        let windowsBefore = Set(NSApp.windows.filter(\.isVisible).map(ObjectIdentifier.init))
        let (verdict, detail, after) = await click(element, in: window, judgedAgainst: before, page: page.name)
        var result = row(candidate, window, verdict, detail)
        // A move forward must offer a way back here. Not a Back, which leaves a way forward.
        if !app.place.isSame(as: place), app.canGoBack, !app.canGoForward, app.canStartSomethingNew {
            result.back = await checkBack(returningTo: place, named: cameFrom)
        }
        var rows = [result]
        guard verdict == .changed else { return rows }
        let opened = NSApp.windows.first { $0.isVisible && !windowsBefore.contains(ObjectIdentifier($0)) && $0.sheetParent == nil }
        if after.sheets.count > before.sheets.count, window === Self.mainWindow {
            rows += await tryInside(opener: candidate, on: page, at: pass, baseline: baseline, kind: .sheet) { window.sheets.last }
        } else if after.menu != nil {
            rows += await tryMenu(opener: candidate, on: page, at: pass, baseline: baseline)
        } else if let opened {
            let name = String(describing: type(of: opened))
            // The frontmost of its kind: a list closed a moment ago can linger behind the new one.
            rows += await tryInside(opener: candidate, on: page, at: pass, baseline: baseline, kind: opened is DropdownPanel ? .list : .popover) {
                (NSApp.orderedWindows + NSApp.windows).first { $0.isVisible && String(describing: type(of: $0)) == name && $0 !== Self.mainWindow }
            }
        }
        return rows
    }

    /// Clicks `element` and waits for what it does: a little, and longer when nothing shows yet.
    private func click(_ element: ClickWindow.Element, in window: NSWindow, judgedAgainst before: ClickRules.Observation,
                       watching: NSWindow? = nil, page: String) async -> (ClickRules.Result, String, ClickRules.Observation) {
        let watched = watching ?? window
        let wasChosen = element.selected || element.focused
        note("\(size) \(page): \(element.role) \(element.name)")
        let landing = ClickWindow.landing(of: element, in: window)
        _ = Log.heardErrors()
        ExternalGuard.calls = []
        _ = MenuWatch.take()
        // In the background a window's first click only brings it forward, unless the view under
        // it takes first clicks (the library's do; a toolbar item doesn't): such a control is
        // pressed as an assistive app would press it, and the report says so.
        let clicks = ClickWindow.takesFirstClick(at: element.centre, in: window)
        func press() async {
            if clicks {
                ClickWindow.click(element.centre, in: window)
            } else {
                _ = (element.node as AnyObject?)?.accessibilityPerformPress?()
            }
        }
        await press()
        try? await Task.sleep(for: .milliseconds(320))
        var after = observe(watched)
        if ClickRules.describe(before: before, after: after) == nil {
            try? await Task.sleep(for: .milliseconds(600))
            after = observe(watched)
        }
        var (verdict, detail) = ClickRules.judge(before: before, after: after, landed: landing.landed, takenBy: landing.takenBy,
                                                 wasChosen: wasChosen)
        if verdict == .dead {
            // Once more: a click the tour made can be lost while someone uses the Mac (the real
            // pointer's own events reach the window too). Twice dead is dead.
            let hit = (window.contentView?.superview ?? window.contentView)?.hitTest(element.centre)
            await press()
            try? await Task.sleep(for: .milliseconds(500))
            after = observe(watched)
            (verdict, detail) = ClickRules.judge(before: before, after: after, landed: landing.landed, takenBy: landing.takenBy,
                                                 wasChosen: wasChosen)
            if verdict == .changed {
                detail += " (at the second click)"
            } else if verdict == .dead {
                detail = "nothing changed, twice (the click reached \(hit.map { String(describing: type(of: $0)).components(separatedBy: "<")[0] } ?? "nothing"))"
            }
        }
        if !clicks {
            detail += " (pressed through accessibility: in the background this control takes no first click)"
        }
        if [.dead, .stolen, .error].contains(verdict) { _ = await picture("\(size)-\(page)-\(verdict.rawValue)") }
        return (verdict, detail, after)
    }

    /// A click opened another page: its back button must name the page the click was on, and
    /// clicked, return there.
    private func checkBack(returningTo place: LibraryPlace, named title: String) async -> String {
        guard let window = Self.mainWindow else { return "no window" }
        try? await Task.sleep(for: .milliseconds(150))
        guard let back = ClickWindow.elements(of: window).first(where: { $0.role == "AXButton" && $0.name.hasPrefix("Back to ") && $0.clip.contains($0.centre) }) else {
            return "no back button on the new page"
        }
        var problems: [String] = []
        let says = String(back.name.dropFirst("Back to ".count))
        if says != title { problems.append("it says ‹ \(says), but the click came from \(title)") }
        let landing = ClickWindow.landing(of: back, in: window)
        let left = app.place
        ClickWindow.click(back.centre, in: window)
        try? await Task.sleep(for: .milliseconds(380))
        if app.place.isSame(as: left) {
            // Lost, as a click can be while someone uses the Mac: once more.
            ClickWindow.click(back.centre, in: window)
            try? await Task.sleep(for: .milliseconds(380))
        }
        if !app.place.isSame(as: place) {
            problems.append(landing.landed ? "clicked, it went to \(app.title(of: app.place))" : "its click was taken by \(landing.takenBy ?? "another view")")
        }
        return problems.isEmpty ? "ok" : problems.joined(separator: "; ")
    }

    /// Each item of the native menu the opener showed, chosen in turn by `MenuWatch` as the menu
    /// opens again (a native menu takes no clicks the app makes itself), and judged on the page.
    private func tryMenu(opener: ClickRules.Candidate, on page: Page, at pass: Pass, baseline: ClickRules.Observation) async -> [ClickReport.Control] {
        var rows: [ClickReport.Control] = []
        let items = MenuWatch.items
        let checked = MenuWatch.checked
        for item in items.prefix(12) {
            var shown = opener
            shown.label = "\(opener.label) ▸ \(item)"
            shown.role = "AXMenuItem"
            if let reason = ClickRules.skipReason(role: "AXMenuItem", subrole: "", label: item) {
                rows.append(row(shown, Self.mainWindow, .skipped, reason))
                continue
            }
            guard let window = await ready(page, at: pass, baseline: baseline), let element = await find(opener, in: window, at: pass) else {
                rows.append(row(shown, Self.mainWindow, .missing, "the menu's button wasn't there once the page was put back"))
                continue
            }
            let before = observe(window)
            MenuWatch.choice = item
            note("\(size) \(page.name): menu item \(item)")
            ClickWindow.click(element.centre, in: window)
            try? await Task.sleep(for: .milliseconds(600))
            var after = observe(window)
            after.menu = nil
            let opened = MenuWatch.choice == nil
            MenuWatch.choice = nil
            let (verdict, detail) = opened
                ? ClickRules.judge(before: before, after: after, landed: true, takenBy: nil,
                                   wasChosen: checked.contains(item) || opener.label.hasSuffix(": \(item)"))
                : (ClickRules.Result.missing, "the menu didn't open again")
            rows.append(row(shown, window, verdict, detail + " (chosen as the menu opened: a native menu takes no clicks the app makes itself)"))
        }
        return rows
    }

    /// What a click opened, whose own controls are tried next.
    enum Surface {
        /// Judged against it open: its Cancel closes it.
        case sheet, popover
        /// A dropdown's list closes once a row is chosen: judged against the page, which shows
        /// what the row did.
        case list
    }

    /// The controls in a sheet, a popover, a dropdown's list or a menu the opener showed, each
    /// clicked after opening it again.
    private func tryInside(opener: ClickRules.Candidate, on page: Page, at pass: Pass, baseline: ClickRules.Observation,
                           kind: Surface, surface: @escaping () -> NSWindow?) async -> [ClickReport.Control] {
        guard let first = surface() else { return [] }
        func controls(in window: NSWindow) -> [ClickWindow.Element] {
            ClickWindow.elements(of: window).filter { $0.isControl && $0.enabled && $0.clip.contains($0.centre) }
        }
        let inside = controls(in: first)
        let candidates = inside.map { ClickRules.Candidate(key: "\($0.role)|\($0.name)", role: $0.role, label: $0.name, frame: $0.frame) }
            .uniqued(by: \.key)
        var rows: [ClickReport.Control] = []
        let picks = ClickRules.picks(candidates.filter { ClickRules.skipReason(role: $0.role, subrole: "", label: $0.label) == nil }, keep: 4, run: 8)
        let onThePage = kind == .list
        for candidate in candidates {
            var shown = candidate
            shown.label = "\(opener.label) ▸ \(candidate.label)"
            if let reason = ClickRules.skipReason(role: candidate.role, subrole: "", label: candidate.label) {
                rows.append(row(shown, first, .skipped, reason))
                continue
            }
            guard picks.click.contains(candidate) else {
                rows.append(row(shown, first, .repeated, nil))
                continue
            }
            guard let window = await ready(page, at: pass, baseline: baseline), let openerElement = await find(opener, in: window, at: pass) else {
                rows.append(row(shown, first, .missing, "the opener wasn't there once the page was put back"))
                continue
            }
            let pageBefore = observe(window)
            for _ in 0..<2 where surface() == nil {  // a click can be lost: once more
                ClickWindow.click(openerElement.centre, in: window)
                try? await Task.sleep(for: .milliseconds(300))
            }
            await settle(surface())
            if let open = surface(), !controls(in: open).contains(where: { "\($0.role)|\($0.name)" == candidate.key }) {
                try? await Task.sleep(for: .milliseconds(400))  // a long list fills its rows a moment after it opens
            }
            guard let open = surface(), let element = controls(in: open).first(where: { "\($0.role)|\($0.name)" == candidate.key }) else {
                rows.append(row(shown, first, .missing, "not there when it was opened again"))
                continue
            }
            var (verdict, detail, _) = await click(element, in: open, judgedAgainst: onThePage ? pageBefore : observe(open),
                                                   watching: onThePage ? window : open, page: page.name)
            if kind == .list, let still = surface(), let again = controls(in: still).first(where: { "\($0.role)|\($0.name)" == candidate.key }) {
                // A row chosen closes its list: one still open didn't take the click (lost while
                // someone uses the Mac, or dead). Once more.
                ClickWindow.click(again.centre, in: still)
                try? await Task.sleep(for: .milliseconds(450))
                let after = observe(window)
                if surface() != nil {
                    (verdict, detail) = (.dead, "the list stayed open, twice")
                } else {
                    (verdict, detail) = ClickRules.judge(before: pageBefore, after: after, landed: true, takenBy: nil, wasChosen: element.selected)
                    detail += " (at the second click)"
                }
            }
            rows.append(row(shown, open, verdict, detail))
        }
        return rows
    }

    // MARK: - Putting the page back

    /// The page as it was before the last click, or put back if anything changed.
    private func ready(_ page: Page, at pass: Pass, baseline: ClickRules.Observation) async -> NSWindow? {
        if let window = page.window(app), observe(window) == baseline { return window }
        guard await reopen(page, at: pass), let window = page.window(app) else { return nil }
        // A page that reads its content after it appears (a company's loop) can look settled
        // before it has: wait a little for what was there before.
        for _ in 0..<10 where ClickWindow.elements(of: window).compactMap(\.line) != baseline.tree {
            try? await Task.sleep(for: .milliseconds(200))
        }
        return window
    }

    /// Closes whatever a click opened, puts back what it changed app-wide, and opens the page
    /// afresh (through another page, so its view is made anew) at `pass`.
    private func reopen(_ page: Page, at pass: Pass) async -> Bool {
        DropdownRegistry.closeAll()
        ClickWindow.closeMenus()
        QuestionTabRequest.shared.showsFlagSheet = false
        QuestionTabRequest.shared.showsTapSheet = false
        app.isSignInPresented = false
        app.isOnboardingPresented = false
        app.listSheet = nil
        if app.practice != nil { app.leavePractice() }
        if app.systemDesignPractice != nil { await app.closeSystemDesign() }
        if app.interview != nil { app.leaveRoomQuietly() }
        await putBack()
        app.go(app.section == .history ? .home : .history)
        // A start sheet left up by a click goes.
        app.selectedProblemID = nil
        if let window = Self.mainWindow {
            // A sheet shown again before the last has gone comes back as it was left.
            for _ in 0..<10 where !window.sheets.isEmpty { try? await Task.sleep(for: .milliseconds(100)) }
            for sheet in window.sheets { window.endSheet(sheet) }
            window.makeFirstResponder(nil)
        }
        guard await page.open(app) else { return false }
        await settle(page.window(app))
        if let frame = pass.scroller, let window = page.window(app) {
            guard let scroller = scrollView(at: frame, in: window) else { return false }
            ClickWindow.scroll(scroller, to: pass.offset)
            await settle(window)
        }
        return true
    }

    /// The page's scroll view at `frame`, as the pass found it.
    private func scrollView(at frame: CGRect, in window: NSWindow) -> NSScrollView? {
        ClickWindow.scrollViews(in: window, within: panel(of: window))
            .min { a, b in
                let fa = a.convert(a.bounds, to: nil), fb = b.convert(b.bounds, to: nil)
                return abs(fa.minX - frame.minX) + abs(fa.width - frame.width) < abs(fb.minX - frame.minX) + abs(fb.width - frame.width)
            }
            .flatMap { abs($0.convert($0.bounds, to: nil).minX - frame.minX) < 24 ? $0 : nil }
    }

    /// Waits until the window's accessibility tree holds still: a page that is still laying
    /// itself out (measuring a table's width, choosing between layouts) can drop a click.
    private func settle(_ window: NSWindow?) async {
        try? await Task.sleep(for: .milliseconds(250))
        guard let window else { return }
        var last = ClickWindow.elements(of: window).compactMap(\.line)
        for _ in 0..<12 {
            try? await Task.sleep(for: .milliseconds(150))
            let now = ClickWindow.elements(of: window).compactMap(\.line)
            if now == last { return }
            last = now
        }
        Log.error("Click tour: the page never held still")
    }

    /// What a click may have changed app-wide, as it was before the tour.
    private func putBack() async {
        if app.appearance != kept.appearance { app.appearance = kept.appearance }
        if app.settings != kept.settings { app.settings = kept.settings }
        if app.progress != kept.progress { app.progress = kept.progress }
        if app.questionFlags != kept.flags { app.questionFlags = kept.flags }
        if app.settingsPane != kept.settingsPane { app.settingsPane = kept.settingsPane }
        Self.restore(defaults: kept.defaults, in: .standard)
        let explore = app.exploreScreenModel()
        if String(describing: explore.query) != kept.exploreQuery {
            explore.category = kept.exploreCategory
            explore.clearFilters()
            if String(describing: explore.query) != kept.exploreQuery { explore.useDefaultOrder() }
        }
    }

    /// Puts the app's own defaults domain back as `kept` had it by setting and removing the keys that differ, one by one. It never
    /// replaces the whole domain, which would also rewrite keys nothing changed.
    static func restore(defaults kept: [String: Any], in defaults: UserDefaults, domain: String? = Bundle.main.bundleIdentifier) {
        guard let domain else { return }
        let now = defaults.persistentDomain(forName: domain) ?? [:]
        for (key, value) in kept where !((now[key] as AnyObject?)?.isEqual(value) ?? false) { defaults.set(value, forKey: key) }
        for key in now.keys where kept[key] == nil { defaults.removeObject(forKey: key) }
    }

    private static var defaultsDomain: [String: Any] {
        Bundle.main.bundleIdentifier.flatMap { UserDefaults.standard.persistentDomain(forName: $0) } ?? [:]
    }

    // MARK: - What is seen

    private func observe(_ window: NSWindow) -> ClickRules.Observation {
        var seen = ClickRules.Observation(place: placeName())
        seen.memo = app.pageMemo
        let main = Self.mainWindow
        seen.sheets = (main?.sheets ?? []).map { sheet in
            ClickWindow.elements(of: sheet).first { $0.role == "AXStaticText" && !$0.value.isEmpty }?.value ?? "untitled"
        }
        seen.windows = NSApp.windows.filter { $0.isVisible && $0 !== main && !(main?.sheets.contains($0) ?? false) && $0.frame.width > 20 }
            .map { $0 is DropdownPanel ? "a dropdown's list" : ($0.title.isEmpty ? String(describing: type(of: $0)) : $0.title) }
            .sorted()
        seen.menu = MenuWatch.take()
        seen.responder = responderName(window.firstResponder)
        seen.state = [
            "Explore filters": String(describing: app.exploreScreenModel().query),
            "appearance": app.appearance.rawValue,
            "settings": String(app.settings.hashValue),
            "your progress": String(app.progress.hashValue),
            "stored choices": String((Self.defaultsDomain as NSDictionary).description.hashValue),
            "room": app.interview != nil ? "interview" : app.practice != nil ? "practice" : app.systemDesignPractice != nil ? "System Design board" : "none",
            "flags": String(app.questionFlags.count),
        ]
        seen.external = ExternalGuard.calls
        seen.errors = Log.heardErrors()
        seen.tree = ClickWindow.elements(of: window).compactMap(\.line)
        if window === main { for sheet in main?.sheets ?? [] { seen.tree += ClickWindow.elements(of: sheet).compactMap(\.line) } }
        return seen
    }

    private func placeName() -> String {
        let place = app.place
        var name = app.title(of: place)
        if place.section == .settings { name += " · \(place.settingsPane?.title ?? "")" }
        return "\(name) [\(place.section.rawValue)\(place.path.map { "/\($0)" }.joined())]"
    }

    private func responderName(_ responder: NSResponder?) -> String {
        guard let responder, !(responder is NSWindow) else { return "" }
        if let editor = responder as? NSTextView, editor.isFieldEditor, let field = editor.delegate as? NSTextField {
            // Fields can share a placeholder (five "Paste a key"): where it is tells them apart.
            let place = field.convert(field.bounds, to: nil)
            return "the field \(field.placeholderString ?? "") at \(Int(place.minX)), \(Int(place.minY))"
        }
        if responder is NSTableView { return "" }
        return String(describing: type(of: responder)).components(separatedBy: "<").first ?? "a view"
    }

    /// The control again after the page was put back: same role and name, nearest the same spot,
    /// or the only one so named wherever the page now has it, scrolled into view.
    private func find(_ candidate: ClickRules.Candidate, in window: NSWindow, at pass: Pass = Pass()) async -> ClickWindow.Element? {
        let centre = CGPoint(x: candidate.frame.midX, y: candidate.frame.midY)
        func distance(_ element: ClickWindow.Element) -> CGFloat { hypot(element.centre.x - centre.x, element.centre.y - centre.y) }
        var named = ClickWindow.elements(of: window).filter { $0.role == candidate.role && $0.name == candidate.label && $0.enabled }
        // A lazy list scrolled back to the same offset can lay out a little differently, and the
        // control isn't made yet: look a little above and below.
        if named.isEmpty, !candidate.label.isEmpty, let frame = pass.scroller, let scroller = scrollView(at: frame, in: window) {
            for delta: CGFloat in [-300, 300, -600, 600, -900, 900] where named.isEmpty {
                ClickWindow.scroll(scroller, to: max(0, pass.offset + delta))
                try? await Task.sleep(for: .milliseconds(200))
                named = ClickWindow.elements(of: window).filter { $0.role == candidate.role && $0.name == candidate.label && $0.enabled }
            }
        }
        if let near = named.min(by: { distance($0) < distance($1) }), distance(near) < 40 { return near }
        guard named.count == 1, !candidate.label.isEmpty, let only = named.first else { return nil }
        if only.clip.insetBy(dx: 1, dy: 1).contains(only.centre) { return only }
        guard ClickWindow.reveal(only, in: window) else { return nil }
        try? await Task.sleep(for: .milliseconds(200))
        return ClickWindow.elements(of: window).first { $0.role == candidate.role && $0.name == candidate.label && $0.clip.insetBy(dx: 1, dy: 1).contains($0.centre) }
    }

    static var dropdown: NSWindow? { NSApp.windows.first { $0 is DropdownPanel && $0.isVisible } }

    // MARK: - The page's fit

    /// The library's panel: right of the sidebar, inside the window's gutters.
    private func panel(of window: NSWindow) -> CGRect {
        guard window === Self.mainWindow else { return CGRect(origin: .zero, size: window.frame.size) }
        let showsSidebar = UserDefaults.standard.object(forKey: LibraryDefaults.showSidebarKey) as? Bool ?? true
        let stored = UserDefaults.standard.double(forKey: SidePanelWidth.sidebar.key)
        let sidebar = showsSidebar ? SidePanelWidth.sidebar.resolve(stored > 0 ? stored : SidePanelWidth.sidebar.ideal, available: window.frame.width) : Metrics.gutter
        let size = window.frame.size
        return CGRect(x: sidebar, y: Metrics.gutter, width: size.width - sidebar - Metrics.gutter, height: size.height - 2 * Metrics.gutter)
    }

    private func fit(of window: NSWindow) -> ClickRules.Fit {
        // A side panel's edge is a thin strip astride the panel's side, not content.
        let elements = ClickWindow.elements(of: window).filter { (!$0.hasChildren || $0.isControl) && $0.role != "AXSplitter" && $0.name != "Column divider" }
            .map { ClickRules.Placed(label: $0.name.isEmpty ? $0.value : $0.name, frame: $0.frame, scrollArea: $0.scrollArea) }
        return ClickRules.fit(panel: panel(of: window), elements: elements, windowHeight: window.frame.height)
    }

    // MARK: - The report

    private func row(_ candidate: ClickRules.Candidate, _ window: NSWindow?, _ result: ClickRules.Result, _ detail: String?) -> ClickReport.Control {
        let height = window?.frame.height ?? 0
        let frame = candidate.frame
        return ClickReport.Control(label: candidate.label, role: candidate.role,
                                   frame: [Int(frame.minX), Int(height - frame.maxY), Int(frame.width), Int(frame.height)],
                                   result: result, detail: detail)
    }

    private func write() {
        report.problems = ClickRules.problems(in: report)
        report.movesToRead = ClickRules.movesToRead(in: report)
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
        guard let data = try? encoder.encode(report) else { return }
        try? data.write(to: directory.appending(path: "click-report.json"), options: .atomic)
    }

    /// The last click tried, so a run that stops can be traced.
    private func note(_ line: String) {
        let file = directory.appending(path: "click-progress.txt")
        let data = Data((Date().formatted(.iso8601.time(includingFractionalSeconds: false)) + " " + line + "\n").utf8)
        if let handle = try? FileHandle(forWritingTo: file) {
            handle.seekToEndOfFile()
            handle.write(data)
            try? handle.close()
        } else {
            try? data.write(to: file)
        }
    }

    /// The page's accessibility tree beside its picture (`<name>.ax.txt`): what the tour saw.
    private func dumpTree(of window: NSWindow, as name: String) {
        let height = window.frame.height
        let lines = ClickWindow.elements(of: window).map { element in
            let frame = element.frame
            return "\(element.role)\(element.subrole.isEmpty ? "" : "/\(element.subrole)") \(element.name.debugDescription) "
                + "value=\(element.value.prefix(40).debugDescription) at \(Int(frame.minX)),\(Int(height - frame.maxY)) \(Int(frame.width))×\(Int(frame.height))"
                + (element.enabled ? "" : " disabled") + (element.selected ? " selected" : "") + (element.clip.contains(element.centre) ? "" : " hidden")
        }
        try? lines.joined(separator: "\n").write(to: directory.appending(path: "\(name).ax.txt"), atomically: true, encoding: .utf8)
    }

    private func picture(_ name: String) async -> String? {
        await WindowSnapshot.saveAll(name, into: directory)
        return name
    }
}

private extension Array {
    func uniqued<Key: Hashable>(by key: (Element) -> Key) -> [Element] {
        var seen = Set<Key>()
        return filter { seen.insert(key($0)).inserted }
    }
}
