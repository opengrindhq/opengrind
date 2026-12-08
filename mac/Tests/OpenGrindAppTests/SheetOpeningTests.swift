import AppKit
import SwiftUI
import Testing
@testable import OpenGrindApp

/// A window placed far off every screen and ordered behind everything, so a sheet really opens on it without anyone seeing it.
private final class HiddenWindow: NSWindow {
    override func constrainFrameRect(_ frameRect: NSRect, to screen: NSScreen?) -> NSRect { frameRect }
}

@Observable private final class BareSheetSwitch { var isUp = false }

/// The least a SwiftUI sheet can be: one line of text.
private struct BareSheetRoot: View {
    @Bindable var state: BareSheetSwitch
    var body: some View {
        Color.clear.frame(width: 1100, height: 732)
            .sheet(isPresented: $state.isUp) { Text("Empty").frame(width: 420, height: 300) }
    }
}

/// Opening a sheet holds the window for about 0.3 s whatever the sheet is: AppKit's own `beginSheet` does not return for about
/// 0.27 s even for an empty AppKit sheet, outside SwiftUI. These tests check that the app adds little to
/// that, measured against a bare sheet in the same hidden window, and that no sheet reads its rows before it is up.
@MainActor
@Suite("Opening a sheet", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct SheetOpeningTests {
    private func hiddenWindow(_ view: some View) -> NSWindow {
        let window = HiddenWindow(contentRect: NSRect(x: -20_000, y: -20_000, width: 1100, height: 732), styleMask: [.titled, .resizable],
                                  backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        window.contentView = NSHostingView(rootView: view)
        window.orderBack(nil)
        return window
    }

    private func seconds(_ duration: Duration) -> Double {
        Double(duration.components.seconds) + Double(duration.components.attoseconds) / 1e18
    }

    /// The longest the main thread was held while `open` brought a sheet up, as the pictures' timings measure it.
    private func stall(on window: NSWindow, _ open: () -> Void, close: () -> Void) async throws -> Double {
        try await Task.sleep(for: .milliseconds(300))
        let clock = ContinuousClock()
        var last = clock.now
        var worst = Duration.zero
        open()
        let start = clock.now
        while start.duration(to: clock.now) < .milliseconds(900) {  // waits: the main thread's stall over 0.9 s is what is measured, a budget
            try await Task.sleep(for: .milliseconds(5))
            worst = max(worst, last.duration(to: clock.now))
            last = clock.now
        }
        #expect(window.attachedSheet != nil, "the sheet is up")
        close()
        try await eventually { window.attachedSheet == nil }
        return seconds(worst)
    }

    @Test("Every sheet holds the window little longer than an empty sheet does", .enabled(if: Budgets.on, "a speed budget: jobs/local/local.sh budgets runs it"))
    func everySheetOpensAboutAsFastAsAnEmptyOne() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        app.isOnboardingPresented = false
        let curated = try #require(app.allLists.first { !$0.isMine })
        let mine = app.createList(named: "Mine")
        let company = try #require(app.companyListDraft(company: "amazon", family: nil, band: nil))

        let bareSwitch = BareSheetSwitch()
        let bareWindow = hiddenWindow(BareSheetRoot(state: bareSwitch))
        defer { bareWindow.close() }
        var bare = Double.infinity
        for _ in 0..<2 {
            bare = min(bare, try await stall(on: bareWindow, { bareSwitch.isUp = true }, close: { bareSwitch.isUp = false }))
        }

        let window = hiddenWindow(RootView(app: app))
        defer { window.close() }
        app.go(.lists)
        let sheets: [(String, ListSheet)] = [
            ("Duplicate", .duplicate(curated.id)), ("Combine", .combine()), ("Add to", .addTo(mine)), ("Set a goal", .setGoal()),
            ("Set a goal with a search", .setGoal(search: "system")), ("a company's list", .company(company)),
        ]
        var seen = ["empty \(Int(bare * 1000)) ms"]
        for (name, sheet) in sheets {
            // The faster of two: the first sheet in a process also pays once for its first text field.
            var best = Double.infinity
            for _ in 0..<2 {
                best = min(best, try await stall(on: window, { app.listSheet = sheet }, close: { app.listSheet = nil }))
            }
            seen.append("\(name) \(Int(best * 1000)) ms")
            withinBudget(best - bare < 0.08, "\(name): \(best) s against \(bare) s for an empty sheet")
        }
        print("Sheets opening, the window held: " + seen.joined(separator: ", "))
    }

    @Test("Set a goal comes up before it reads its lists, and they follow a frame later")
    func setAGoalReadsItsListsAfterItIsUp() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        let sheet = Hosted(SetGoalSheet(app: app, preselected: nil, search: "a", combine: {}))
        let first = try #require(sheet.mainScroll?.documentView?.frame.height)
        #expect(first < SheetLine.height, "no rows, no companies and no note in the frame the sheet opens with")
        try await sheet.settle(until: "the lists and the companies that match have come") {
            (sheet.mainScroll?.documentView?.frame.height ?? 0) > SheetLine.height * CGFloat(SheetLine.shown)
        }
    }
}
