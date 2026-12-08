import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// `--report-tour`: the report's choice screens with the demo's scripted models. The demo
/// interview is ended at once, the end screen's question photographed, the report skipped (the
/// skipped report's screen), then History's Write report, Settings → Interview's setting, and a
/// second interview under "Always write" while its report is being written. Nothing calls a
/// provider; the setting is put back as it was.
@MainActor
enum DemoReportTour {
    /// Set while the tour opens its own room, so `AppModel.enterRoom` doesn't start the main
    /// autoplay over it.
    static var isRunning = false

    static func run(_ room: InterviewModel, app: AppModel, snap: (String) async -> Void) async {
        isRunning = true
        defer { isRunning = false }
        let policy = app.settings.reportAfterInterview
        app.settings.reportAfterInterview = .ask

        _ = await waitFor("the problem", { room.snapshot.problemRevealed })
        await pause(1.5)
        room.end()
        guard await waitFor("the end screen's question", timeout: 60, { room.isAskingForReport }) else { return }
        step("asking: \(room.reportEstimate?.buttonTitle() ?? "no estimate"); \(room.reportEstimate?.detail ?? "")")
        await pause(1.5)
        await snap("report-choice")
        room.chooseSkipReport()
        await pause(1)
        await snap("report-skipped")

        app.leaveRoom()
        _ = await waitFor("History", timeout: 10) { app.section == .history && !app.historyPath.isEmpty }
        await pause(2.5)
        await snap("history-write-report")
        app.historyPath = []
        await pause(1.5)
        await snap("history-skipped-row")

        app.showSettings(.interview)
        await pause(2)
        await snap("settings-interview-report")
        app.settings.reportAfterInterview = .never
        await pause(1)
        await snap("settings-interview-report-never")

        app.settings.reportAfterInterview = .always
        await alwaysWrite(app, snap: snap)
        app.settings.reportAfterInterview = policy
        step("report tour finished; setting back to \(policy.rawValue)")
    }

    /// A second demo interview with "Always write": the finishing screen names the model and
    /// the estimate while the (scripted, 1.5 s) report is written.
    private static func alwaysWrite(_ app: AppModel, snap: (String) async -> Void) async {
        app.section = .explore
        app.selectedProblemID = app.visibleProblems.first?.id
        await pause(1.5)
        guard let setup = app.setup else { return Log.error("Autoplay: no setup for the report tour") }
        setup.mode = .text
        Task { await setup.start() }
        guard await waitFor("the second room", { app.interview != nil }), let room = app.interview else { return }
        _ = await waitFor("the problem", { room.snapshot.problemRevealed })
        await pause(1)
        room.end()
        _ = await waitFor("the report being written", timeout: 20) { room.isFinishing && room.reportEstimate != nil }
        step("always: writing with \(room.reportEstimate?.short ?? "no estimate")")
        // The demo's report takes 1.5 s, less than `snap`'s settling pause and the overlay's fade:
        // a short settle of its own catches the finishing screen.
        if let directory = app.options.snapshotDirectory {
            await pause(0.35)
            await WindowSnapshot.saveAll("report-always-writing", into: directory)
        }
        _ = await waitFor("the report", timeout: 60) { room.reportDocument?.report != nil }
        await pause(1.5)
        await snap("report-always-written")
        app.leaveRoom()
        await pause(1.5)
    }

    private static func step(_ message: String) { Log.notice("Autoplay: \(message)") }
    private static func pause(_ seconds: Double) async { try? await Task.sleep(for: .seconds(seconds)) }

    private static func waitFor(_ what: String, timeout: Double = 30, _ condition: () -> Bool) async -> Bool {
        let deadline = Date().addingTimeInterval(timeout)
        while !condition() {
            if Date() > deadline {
                Log.error("Autoplay: timed out waiting for \(what)")
                return false
            }
            await pause(0.1)
        }
        return true
    }
}
