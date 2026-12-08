import CoreGraphics
import Foundation

/// The click tour's judgments (`ClickTour`), apart from any window so they are tested on their
/// own: which controls are never clicked, which repeats are enough to try, what a click did, and
/// whether a page fits its panel.
enum ClickRules {
    // MARK: - What is never clicked

    /// A first word that means the click destroys, sends, starts a timed interview, calls a
    /// model, makes a sound or reaches outside the app. Only short names are read this way: a
    /// long one is content (a question row's title), not a command.
    static let unsafeVerbs: [String: String] = [
        "delete": "destroys", "remove": "destroys", "reset": "destroys", "discard": "destroys", "erase": "destroys",
        "forget": "destroys", "unshare": "destroys",
        "send": "sends", "post": "sends", "report": "sends", "submit": "sends", "publish": "sends", "resend": "sends",
        "start": "starts an interview or practice", "begin": "starts an interview or practice", "generate": "calls a model",
        "resume": "starts an interview or practice",
        "copy": "writes the clipboard", "export": "opens a save panel", "download": "downloads", "install": "installs",
        "update": "updates the app", "relaunch": "quits", "restart": "quits", "quit": "quits",
        "play": "makes a sound", "listen": "makes a sound", "record": "uses the microphone", "stop": "stops a sound or a recording",
        // The plan's checkout and payment pages open in the browser.
        "buy": "opens a checkout", "manage": "opens the web",
    ]

    /// Words anywhere in a name that mean the same.
    static let unsafePhrases: [String: String] = [
        "sign in": "signs in on the web", "sign out": "destroys", "log out": "destroys", "clear goal": "destroys", "github": "opens the web", "google": "opens the web", "fix the payment": "opens the web",
        "finder": "opens Finder", "data folder": "opens Finder", "microphone": "uses the microphone",
        "write report": "calls a model", "verify": "calls a model", "write the report": "calls a model", "check for updates": "updates the app",
        "add a voice": "uses the microphone", "get a key": "opens the web", "save as": "opens a save panel",
        "try again": "calls a server or a model", "retry": "calls a server or a model",
        "play a sample": "makes a sound", "privacy settings": "opens System Settings", "get a code": "signs in on the web", "helpful": "sends", "test connection": "reaches outside the app",
    ]

    /// Why a control is not clicked, or nil to click it.
    static func skipReason(role: String, subrole: String, label: String) -> String? {
        if ["AXCloseButton", "AXMinimizeButton", "AXZoomButton", "AXFullScreenButton"].contains(subrole) {
            return "the window's own button"
        }
        if role == "AXLink" { return "a link opens the web" }
        if ["AXSlider", "AXIncrementor", "AXScrollBar", "AXValueIndicator", "AXSplitter"].contains(role) {
            return "not a click target"
        }
        let words = words(of: label)
        let text = " " + words.joined(separator: " ") + " "
        for (phrase, reason) in unsafePhrases where text.contains(" \(phrase) ") { return reason }
        if let first = words.first, words.count <= 5, let reason = unsafeVerbs[first] { return reason }
        return nil
    }

    static func words(of label: String) -> [String] {
        label.lowercased().split { !$0.isLetter && !$0.isNumber }.map(String.init)
    }

    // MARK: - Repeats

    /// A control as the tour first finds it on a page.
    struct Candidate: Equatable {
        var key: String
        var role: String
        var label: String
        var frame: CGRect
    }

    /// The controls worth clicking: every one, except that a run of look-alikes (a list's rows:
    /// one role, one left edge, one size, at least `run` of them) and a name repeated down the
    /// page ("Pin" on every card) are tried `keep` times each. A row that works works for its
    /// list; the rest are named in the report as repeats. `clickedBefore` (from higher up the
    /// page) counts towards both.
    static func picks(_ candidates: [Candidate], clickedBefore: [Candidate] = [], keep: Int = 2, run: Int = 5)
        -> (click: [Candidate], repeats: [Candidate]) {
        func family(_ candidate: Candidate) -> String {
            let frame = candidate.frame
            return "\(candidate.role)|\(Int((frame.minX / 4).rounded()))|\(Int((frame.width / 4).rounded()))|\(Int((frame.height / 2).rounded()))"
        }
        func name(_ candidate: Candidate) -> String { "\(candidate.role)|\(candidate.label)" }
        var families: [String: Int] = [:]
        for candidate in candidates + clickedBefore { families[family(candidate), default: 0] += 1 }
        var seenFamily: [String: Int] = [:]
        var seenName: [String: Int] = [:]
        for candidate in clickedBefore {
            seenFamily[family(candidate), default: 0] += 1
            seenName[name(candidate), default: 0] += 1
        }
        var click: [Candidate] = []
        var repeats: [Candidate] = []
        for candidate in candidates {
            let inRun = families[family(candidate), default: 0] >= run
            if (inRun && seenFamily[family(candidate), default: 0] >= keep) || (!candidate.label.isEmpty && seenName[name(candidate), default: 0] >= keep) {
                repeats.append(candidate)
                continue
            }
            seenFamily[family(candidate), default: 0] += 1
            seenName[name(candidate), default: 0] += 1
            click.append(candidate)
        }
        return (click, repeats)
    }

    // MARK: - What a click did

    /// What the tour can see of the app before and after a click.
    struct Observation: Equatable {
        /// The page on screen, by name, with what it had chosen (its tab, its filters).
        var place: String
        var memo: [String: String] = [:]
        /// The window's sheets, other windows (a dropdown's list), an open menu's items.
        var sheets: [String] = []
        var windows: [String] = []
        var menu: [String]? = nil
        var responder: String = ""
        /// App-wide choices by facet ("explore", "appearance", "settings", …), each a short
        /// description or a digest.
        var state: [String: String] = [:]
        /// Something that would have left the app (a web page, the clipboard), stopped by the tour.
        var external: [String] = []
        /// Errors the app logged.
        var errors: [String] = []
        /// The window's accessibility tree: every element's role, name, value and selection.
        var tree: [String] = []
    }

    enum Result: String, Codable {
        /// The click did something a person would see.
        case changed
        /// Nothing changed.
        case dead
        /// Nothing changed, and the control was already the chosen one (the tab on screen, the
        /// option picked): a second click has nothing to do.
        case chosen
        /// AppKit sent the click to another view than the control under it.
        case stolen
        /// The app logged an error.
        case error
        case skipped
        /// One of a run of look-alikes already tried.
        case repeated
        /// The control wasn't there when the page was put back.
        case missing
    }

    /// Judges a click from what was seen before and after it, and whether AppKit's hit test sent
    /// it to the control (`landed`, with what took it otherwise).
    static func judge(before: Observation, after: Observation, landed: Bool, takenBy: String?, wasChosen: Bool = false) -> (Result, String) {
        if !after.errors.isEmpty { return (.error, after.errors.joined(separator: "; ")) }
        let change = describe(before: before, after: after)
        if !landed { return (.stolen, "taken by \(takenBy ?? "another view")" + (change.map { "; then \($0)" } ?? "")) }
        if let change { return (.changed, change) }
        return wasChosen ? (.chosen, "already chosen") : (.dead, "nothing changed")
    }

    /// What changed, most telling first; nil when nothing did.
    static func describe(before: Observation, after: Observation) -> String? {
        if !after.external.isEmpty { return "would have left the app: " + after.external.joined(separator: ", ") }
        if after.place != before.place { return "went to \(after.place)" }
        if let sheet = after.sheets.first(where: { !before.sheets.contains($0) }) { return "opened the sheet \(sheet)" }
        if let menu = after.menu { return "opened a menu (\(menu.prefix(6).joined(separator: ", ")))" }
        if let window = after.windows.first(where: { !before.windows.contains($0) }) { return "opened \(window)" }
        let facets = after.state.keys.sorted().filter { after.state[$0] != before.state[$0] }
        if !facets.isEmpty { return "changed " + facets.map { "\($0) (\(after.state[$0] ?? "none"))" }.joined(separator: ", ") }
        if after.memo != before.memo {
            let keys = Set(after.memo.keys).union(before.memo.keys).sorted().filter { after.memo[$0] != before.memo[$0] }
            return "chose " + keys.map { "\($0) \(after.memo[$0] ?? "none")" }.joined(separator: ", ")
        }
        if after.sheets.count < before.sheets.count { return "closed the sheet" }
        if after.windows.count < before.windows.count { return "closed \(before.windows.filter { !after.windows.contains($0) }.joined(separator: ", "))" }
        if after.responder != before.responder { return "focused \(after.responder.isEmpty ? "nothing" : after.responder)" }
        if after.tree != before.tree { return "the page changed: " + treeDifference(before.tree, after.tree) }
        return nil
    }

    /// A few of the elements that appeared and went, for the report.
    static func treeDifference(_ before: [String], _ after: [String]) -> String {
        var counts: [String: Int] = [:]
        for line in before { counts[line, default: 0] -= 1 }
        for line in after { counts[line, default: 0] += 1 }
        let added = after.filter { counts[$0, default: 0] > 0 }.uniqued().prefix(3)
        let gone = before.filter { counts[$0, default: 0] < 0 }.uniqued().prefix(3)
        var parts: [String] = []
        if !added.isEmpty { parts.append("+ " + added.joined(separator: " | ")) }
        if !gone.isEmpty { parts.append("- " + gone.joined(separator: " | ")) }
        return parts.isEmpty ? "the same elements in another order" : parts.joined(separator: " ")
    }

    // MARK: - How a page fits its panel

    /// One element on the page: where it is, and the scroll area it is inside, if any.
    struct Placed {
        var label: String
        var frame: CGRect
        var scrollArea: CGRect?
    }

    struct Fit: Codable, Equatable {
        var panelWidth: Int
        var contentWidth: Int
        /// The content's share of the panel's width.
        var used: Double
        /// Elements cut off at the panel's side: wider than the panel and not in a scroll area
        /// of their own.
        var clipped: [String]
        /// A wide panel (`wide` points or more) whose content takes less than `least` of it.
        var narrow: Bool
    }

    /// Whether the page's content fits `panel` and uses its width. The window's top row (where
    /// a page's header sits, `band` tall) is left out of the width: a header always spans the panel.
    static func fit(panel: CGRect, elements: [Placed], band: CGFloat = 52, windowHeight: CGFloat,
                    wide: CGFloat = 1000, least: Double = 0.7) -> Fit {
        var minX = CGFloat.infinity
        var maxX = -CGFloat.infinity
        var clipped: [String] = []
        for element in elements {
            let frame = element.frame
            guard frame.width > 1, frame.height > 1, frame.maxX > panel.minX + 1, frame.minX < panel.maxX - 1 else { continue }
            // A strip that scrolls sideways inside the panel may run past its edge.
            let ownScroller = element.scrollArea.map { $0.width < panel.width - 4 && $0.minX >= panel.minX - 1 && $0.maxX <= panel.maxX + 1 } ?? false
            if !ownScroller, frame.maxX > panel.maxX + 2 || frame.minX < panel.minX - 2 {
                clipped.append(element.label.isEmpty ? "an element at x \(Int(frame.minX))" : element.label)
            }
            if frame.midY > windowHeight - band { continue }
            minX = min(minX, max(frame.minX, panel.minX))
            maxX = max(maxX, min(frame.maxX, panel.maxX))
        }
        let content = maxX > minX ? maxX - minX : 0
        let used = panel.width > 0 ? Double(content / panel.width) : 0
        return Fit(panelWidth: Int(panel.width), contentWidth: Int(content), used: (used * 100).rounded() / 100,
                   clipped: Array(clipped.uniqued().prefix(8)), narrow: panel.width >= wide && used < least)
    }
}

extension ClickRules {
    /// The lines of the report a person should look at: every click that did nothing, went to
    /// the wrong view or logged an error, every back button that misnames its page or doesn't
    /// return, and every page cut off at the panel's side or using little of a wide panel.
    static func problems(in report: ClickReport) -> [String] {
        var lines: [String] = []
        for run in report.runs {
            for page in run.pages {
                let at = "\(run.size) \(page.name)"
                if let fit = page.fit {
                    if !fit.clipped.isEmpty { lines.append("\(at): cut off at the panel's side: \(fit.clipped.joined(separator: ", "))") }
                    if fit.narrow { lines.append("\(at): uses \(Int(fit.used * 100))% of a \(fit.panelWidth) pt panel") }
                }
                for control in page.controls {
                    if control.result == .changed, let destination = destination(of: control), emptyPageTitles.contains(destination) {
                        lines.append("\(at): \(control.label) — opened a page that can't find what it shows (titled \(destination))")
                    }
                    if [.dead, .stolen, .error, .missing].contains(control.result) {
                        lines.append("\(at): \(control.label.isEmpty ? control.role : control.label) — \(control.result.rawValue): \(control.detail ?? "")")
                    }
                    if let back = control.back, back != "ok" {
                        lines.append("\(at): \(control.label) — back: \(back)")
                    }
                }
            }
        }
        return lines
    }
}

extension ClickRules {
    /// Whether a control's name says where its click went: a word of the place's name in the
    /// control's, or the other way round. Short words (of, to, the) don't count.
    static func names(_ destination: String, in label: String) -> Bool {
        let named = Set(words(of: label).filter { $0.count >= 3 })
        return !named.isDisjoint(with: words(of: destination).filter { $0.count >= 3 })
    }

    /// The titles a page has when what it shows is missing (`AppModel.title(of:)`): a list or a
    /// question it can't find.
    static let emptyPageTitles: Set<String> = ["List", "Question", "Interview post", "Report"]

    /// The place a click went to, from its detail ("went to Amazon [companies/…]").
    static func destination(of control: ClickReport.Control) -> String? {
        // The place's id is in the last brackets: a name can hold some of its own ("[24]7.ai").
        guard let detail = control.detail, detail.hasPrefix("went to "), let end = detail.range(of: " [", options: .backwards),
              end.lowerBound >= detail.index(detail.startIndex, offsetBy: 8) else { return nil }
        return String(detail[detail.index(detail.startIndex, offsetBy: 8)..<end.lowerBound])
    }

    /// The clicks that opened a place the control's name doesn't mention ("Practice" opening a
    /// setup, a card opening Explore): a person reads them one by one to find a wrong destination.
    static func movesToRead(in report: ClickReport) -> [String] {
        var lines: [String] = []
        for run in report.runs {
            for page in run.pages {
                for control in page.controls where control.result == .changed {
                    guard let destination = destination(of: control) else { continue }
                    if !names(destination, in: control.label) {
                        lines.append("\(run.size) \(page.name): \(control.label.isEmpty ? control.role : control.label) → \(destination)")
                    }
                }
            }
        }
        return lines
    }
}

/// What the click tour writes to `click-report.json`.
struct ClickReport: Codable {
    struct Control: Codable, Equatable {
        var label: String
        var role: String
        /// x and y from the window's top-left corner, width, height.
        var frame: [Int]
        var result: ClickRules.Result
        var detail: String?
        /// For a click that opened another page: "ok" when that page's back button names this
        /// page and returns here, else what was wrong.
        var back: String?
    }

    struct Page: Codable {
        var name: String
        var place: String?
        var fit: ClickRules.Fit?
        var picture: String?
        var note: String?
        var controls: [Control] = []
    }

    struct Run: Codable {
        var size: String
        var window: [Int]
        var pages: [Page] = []
    }

    var build: String
    var started: String
    var finished = false
    var problems: [String] = []
    /// Clicks that opened a place their control's name doesn't mention, to read one by one.
    var movesToRead: [String] = []
    var runs: [Run] = []
}

private extension Sequence where Element: Hashable {
    /// The elements in order, each once.
    func uniqued() -> [Element] {
        var seen = Set<Element>()
        return filter { seen.insert($0).inserted }
    }
}
