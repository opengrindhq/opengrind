import CoreGraphics
import Foundation
import Testing
@testable import OpenGrindApp

/// The click tour's judgments (`ClickRules`), without a window.
@Suite("Click tour rules")
struct ClickRulesTests {
    typealias Candidate = ClickRules.Candidate
    typealias Observation = ClickRules.Observation

    @Test("Controls that destroy, send, start, call a model or leave the app are never clicked")
    func unsafeControls() {
        func reason(_ label: String, role: String = "AXButton", subrole: String = "") -> String? {
            ClickRules.skipReason(role: role, subrole: subrole, label: label)
        }
        #expect(reason("Delete list") == "destroys")
        #expect(reason("Clear goal") == "destroys")
        #expect(reason("Clear filters") == nil && reason("Clear my mark") == nil, "only the goal's")
        #expect(reason("Remove from list") == "destroys")
        #expect(reason("Send flag") == "sends")
        #expect(reason("Post") == "sends")
        #expect(reason("Start interview") == "starts an interview or practice")
        #expect(reason("Copy") == "writes the clipboard")
        #expect(reason("Show in Finder") == "opens Finder")
        #expect(reason("Allow microphone…") == "uses the microphone")
        #expect(reason("Sign in with GitHub") != nil)
        #expect(reason("Sign in with Google") != nil && reason("Add Google") != nil)
        #expect(reason("Buy") == "opens a checkout" && reason("Manage") == "opens the web" && reason("Buy the plan") != nil)
        #expect(reason("Export as Markdown…") == "opens a save panel")
        #expect(reason("Get a code") != nil)
        #expect(reason("Close", subrole: "AXCloseButton") == "the window's own button")
        #expect(reason("Read more", role: "AXLink") == "a link opens the web")
        // Safe ones, and content whose first word only looks like a command.
        #expect(reason("Back to Explore") == nil)
        #expect(reason("Share your interview") == nil)
        #expect(reason("DSA Starter") == nil)
        #expect(reason("Practice") == nil)
        #expect(reason("Remove Duplicates from Sorted Array Easy asked 32 times") == nil)
    }

    @Test("A list's rows are tried twice; distinct controls and short runs every time")
    func repeats() {
        func row(_ index: Int, x: CGFloat = 260, label: String? = nil) -> Candidate {
            Candidate(key: "\(index)", role: "AXButton", label: label ?? "Question \(index)", frame: CGRect(x: x, y: CGFloat(index) * 40, width: 600, height: 36))
        }
        let rows = (0..<6).map { row($0) }
        let picked = ClickRules.picks(rows)
        #expect(picked.click.map(\.key) == ["0", "1"])
        #expect(picked.repeats.count == 4)

        // Four look-alikes are not a run: the sidebar's rows, a pane list.
        #expect(ClickRules.picks(Array(rows.prefix(4))).click.count == 4)

        // One name all down the page ("Pin" on every card), at different places.
        let pins = (0..<5).map { row($0, x: CGFloat($0) * 300, label: "Pin") }
        #expect(ClickRules.picks(pins).click.count == 2)

        // Rows clicked higher up the page count.
        let lower = (6..<9).map { row($0) }
        #expect(ClickRules.picks(lower, clickedBefore: Array(rows.prefix(2))).click.isEmpty)
    }

    @Test("A click is judged by what changed, and by whether it reached its control")
    func judging() {
        let before = Observation(place: "Explore [explore]", tree: ["AXButton|Problem||on|", "AXButton|Asked at|||"])

        var moved = before
        moved.place = "Two Sum [explore/question(\"two-sum\")]"
        #expect(ClickRules.judge(before: before, after: moved, landed: true, takenBy: nil).0 == .changed)
        #expect(ClickRules.judge(before: before, after: moved, landed: true, takenBy: nil).1.hasPrefix("went to Two Sum"))

        #expect(ClickRules.judge(before: before, after: before, landed: true, takenBy: nil) == (.dead, "nothing changed"))

        let stolen = ClickRules.judge(before: before, after: before, landed: false, takenBy: "HostingScrollView")
        #expect(stolen.0 == .stolen)
        #expect(stolen.1 == "taken by HostingScrollView")

        var failed = moved
        failed.errors = ["Couldn't open the list"]
        #expect(ClickRules.judge(before: before, after: failed, landed: true, takenBy: nil).0 == .error)

        var sheet = before
        sheet.sheets = ["Flag this question"]
        #expect(ClickRules.describe(before: before, after: sheet) == "opened the sheet Flag this question")

        var menu = before
        menu.menu = ["Any", "Easy", "Medium", "Hard"]
        #expect(ClickRules.describe(before: before, after: menu) == "opened a menu (Any, Easy, Medium, Hard)")

        var tab = before
        tab.tree = ["AXButton|Problem|||", "AXButton|Asked at||on|"]
        let changedTab = ClickRules.describe(before: before, after: tab) ?? ""
        #expect(changedTab.hasPrefix("the page changed: + "))
        #expect(changedTab.contains("AXButton|Asked at||on|"))
        #expect(changedTab.contains("- AXButton|Problem||on|"))

        var left = before
        left.external = ["the clipboard"]
        #expect(ClickRules.describe(before: before, after: left) == "would have left the app: the clipboard")
    }

    @Test("A page is cut off when content runs past the panel, outside a strip of its own")
    func fitting() {
        let panel = CGRect(x: 228, y: 8, width: 1564, height: 984)
        let wide = ClickRules.Placed(label: "Title", frame: CGRect(x: 260, y: 600, width: 1500, height: 20), scrollArea: panel)
        let past = ClickRules.Placed(label: "Chart", frame: CGRect(x: 260, y: 400, width: 1700, height: 200), scrollArea: panel)
        let strip = CGRect(x: 300, y: 300, width: 900, height: 60)
        let inStrip = ClickRules.Placed(label: "Rung", frame: CGRect(x: 1150, y: 310, width: 200, height: 40), scrollArea: strip)
        let header = ClickRules.Placed(label: "Back to Home", frame: CGRect(x: 250, y: 960, width: 1500, height: 30), scrollArea: nil)

        let cut = ClickRules.fit(panel: panel, elements: [wide, past, inStrip], windowHeight: 1000)
        #expect(cut.clipped == ["Chart"])

        let fits = ClickRules.fit(panel: panel, elements: [wide, inStrip, header], windowHeight: 1000)
        #expect(fits.clipped.isEmpty)
        #expect(!fits.narrow)

        // A narrow column on a wide panel; the header row doesn't count as content.
        let column = ClickRules.Placed(label: "Story", frame: CGRect(x: 600, y: 500, width: 820, height: 300), scrollArea: panel)
        let narrow = ClickRules.fit(panel: panel, elements: [column, header], windowHeight: 1000)
        #expect(narrow.narrow)
        #expect(narrow.contentWidth == 820)
        // The same column fills a small window's panel well enough.
        let small = CGRect(x: 228, y: 8, width: 864, height: 684)
        #expect(!ClickRules.fit(panel: small, elements: [column], windowHeight: 700).narrow)
    }

    @Test("A destination's name may hold brackets of its own")
    func destinationWithBrackets() {
        func control(_ detail: String) -> ClickReport.Control {
            .init(label: "x", role: "AXButton", frame: [0, 0, 10, 10], result: .changed, detail: detail)
        }
        #expect(ClickRules.destination(of: control("went to [24]7.ai [companies/247-ai]")) == "[24]7.ai")
        #expect(ClickRules.destination(of: control("went to Amazon [companies/amazon]")) == "Amazon")
        #expect(ClickRules.destination(of: control("went to [x")) == nil)
    }

    @Test("The report's problems: dead, stolen and missing clicks, bad back buttons, cut-off and narrow pages")
    func problems() {
        var report = ClickReport(build: "test", started: "now")
        var page = ClickReport.Page(name: "question-dsa-problem")
        page.fit = ClickRules.Fit(panelWidth: 1564, contentWidth: 700, used: 0.45, clipped: ["Chart"], narrow: true)
        page.controls = [
            .init(label: "Asked at", role: "AXButton", frame: [0, 0, 10, 10], result: .changed, detail: "chose tab askedAt"),
            .init(label: "Hint", role: "AXButton", frame: [0, 0, 10, 10], result: .dead, detail: "nothing changed"),
            .init(label: "Open", role: "AXButton", frame: [0, 0, 10, 10], result: .stolen, detail: "taken by NSTitlebarView"),
            .init(label: "Two Sum", role: "AXButton", frame: [0, 0, 10, 10], result: .changed, detail: "went to Two Sum", back: "it says ‹ Lists, but the click came from Explore"),
            .init(label: "Delete", role: "AXButton", frame: [0, 0, 10, 10], result: .skipped, detail: "destroys"),
        ]
        page.controls.append(.init(label: "Amazon SDE II: plan", role: "AXButton", frame: [0, 0, 10, 10], result: .changed,
                                   detail: "went to List [companies/company(\"amazon\")/list(\"plan-amazon--swe--mid\")]"))
        report.runs = [.init(size: "large", window: [1800, 1000], pages: [page])]
        let lines = ClickRules.problems(in: report)
        #expect(lines.count == 6)
        #expect(lines.contains("large question-dsa-problem: Amazon SDE II: plan — opened a page that can't find what it shows (titled List)"))
        #expect(lines.contains("large question-dsa-problem: cut off at the panel's side: Chart"))
        #expect(lines.contains("large question-dsa-problem: uses 45% of a 1564 pt panel"))
        #expect(lines.contains("large question-dsa-problem: Hint — dead: nothing changed"))
        #expect(lines.contains { $0.contains("back: it says ‹ Lists") })
        #expect(!lines.contains { $0.contains("Delete") })
    }

    @Test("A move whose control doesn't name the place it opened is listed to read")
    func movesToRead() {
        var report = ClickReport(build: "test", started: "now")
        var page = ClickReport.Page(name: "company-what-to-expect")
        page.controls = [
            .init(label: "House Robber", role: "AXButton", frame: [0, 0, 1, 1], result: .changed, detail: "went to House Robber [companies/company(\"amazon\")/question(\"house-robber\")]"),
            .init(label: "Practice this round", role: "AXButton", frame: [0, 0, 1, 1], result: .changed, detail: "went to House Robber [companies/company(\"amazon\")/question(\"house-robber\")]"),
            .init(label: "Back to Companies", role: "AXButton", frame: [0, 0, 1, 1], result: .changed, detail: "went to Companies [companies]"),
            .init(label: "Questions", role: "AXButton", frame: [0, 0, 1, 1], result: .changed, detail: "chose tab Questions"),
        ]
        report.runs = [.init(size: "small", window: [1100, 700], pages: [page])]
        #expect(ClickRules.movesToRead(in: report) == ["small company-what-to-expect: Practice this round → House Robber"])
        #expect(ClickRules.names("Interview feed", in: "Open the feed"))
        #expect(!ClickRules.names("Two Sum setup", in: "Practice"))
    }

    @Test("--click-tour takes a window size, --click-pages a list, and neither touches the Keychain")
    func launchFlags() {
        let both = LaunchOptions.parse(["app", "--click-tour", "--data-root=/tmp/x"])
        #expect(both.clickTour && both.clickTourSize == nil && !both.usesKeychain)
        let small = LaunchOptions.parse(["app", "--click-tour=small", "--click-pages=question,company"])
        #expect(small.clickTourSize == "small")
        #expect(small.clickPages == ["question", "company"])
        #expect(!small.usesKeychain)
        let wrong = LaunchOptions.parse(["app", "--click-tour=huge"])
        #expect(wrong.clickTour && wrong.clickTourSize == nil && wrong.problems.count == 1)
    }

    @Test("A --data-root with no folder attached stops any launch, so it never opens the person's own data")
    func unreadDataRootStopsTheLaunch() {
        let spaced = LaunchOptions.parse(["app", "--data-root", "/tmp/x"])
        #expect(spaced.dataRootUnread && spaced.dataRoot == nil)
        #expect(spaced.tourRefusal(bundleIdentifier: "com.dev.opengrind.live") != nil)
        let attached = LaunchOptions.parse(["app", "--data-root=/tmp/x"])
        #expect(attached.tourRefusal(bundleIdentifier: "com.dev.opengrind.live") == nil)
        #expect(LaunchOptions.parse(["app"]).tourRefusal(bundleIdentifier: LaunchOptions.releaseBundleIdentifier) == nil)
    }
}

@MainActor
@Suite("Click tour's guard against outside calls")
struct ExternalGuardTests {
    @Test func aCallFromAnotherThreadIsNotedOnTheMainQueueInsteadOfTrapping() async {
        ExternalGuard.calls = []
        defer { ExternalGuard.calls = [] }
        ExternalGuard.note("on the main thread")
        await withCheckedContinuation { done in
            DispatchQueue.global().async {
                ExternalGuard.note("the clipboard")
                DispatchQueue.main.async { done.resume() }
            }
        }
        #expect(ExternalGuard.calls == ["on the main thread", "the clipboard"])
    }
}
