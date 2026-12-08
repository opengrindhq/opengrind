import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// The failure screens, after the demo's main tour (`DemoAutoplay`): a start blocked by a model
/// the key can't use, the stopped analysis's banner, the room paused on the interviewer's
/// failure (and its model list open), the room carrying on after Switch model, the report
/// without its AI part, and the same in History.
/// The failing models are `DemoFailures`' stand-ins; nothing calls a provider.
@MainActor
enum DemoFailureTour {
    /// Set while the tour opens its own room, so `AppModel.enterRoom` doesn't start the main
    /// autoplay over it.
    static var isRunning = false

    static func run(_ app: AppModel, snap: (String) async -> Void) async {
        isRunning = true
        defer {
            isRunning = false
            DemoFailures.scenario.withLock { $0 = .none }
        }
        await blockedStart(app, snap: snap)
        await failingInterview(app, snap: snap)
        step("failure tour finished")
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

    private static func openList(_ name: String, picture: String, snap: (String) async -> Void) async {
        guard DropdownRegistry.open(name) else {
            Log.error("Autoplay: no dropdown named \(name) on screen")
            return
        }
        await pause(0.5)
        await snap(picture)
        DropdownRegistry.closeAll()
        await pause(0.4)
    }

    /// The start check says the talker isn't in the provider's list for the key.
    private static func blockedStart(_ app: AppModel, snap: (String) async -> Void) async {
        DemoFailures.scenario.withLock { $0 = .blockedStart }
        app.section = .explore
        app.filters = LibraryFilters()
        app.selectedProblemID = app.visibleProblems.first?.id
        await pause(1.5)
        guard let setup = app.setup else { return Log.error("Autoplay: no setup for the failure tour") }
        setup.mode = .text
        await setup.start()
        step("start with a model the key can't use: \(setup.stage)")
        await pause(1)
        await snap("failure-setup-blocked")
        await openList("failure.switch.talker", picture: "failure-setup-blocked-switcher", snap: snap)
        await setup.cancel()
    }

    /// Thinker banner, paused room, switch, the report without its AI part, History.
    private static func failingInterview(_ app: AppModel, snap: (String) async -> Void) async {
        DemoFailures.scenario.withLock { $0 = .failingInterview }
        guard let setup = app.setup else { return }
        setup.mode = .text
        Task { await setup.start() }
        guard await waitFor("the failing interview's room", { app.interview != nil }), let room = app.interview else { return }
        func interviewerLines() -> Int {
            room.snapshot.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count
        }
        func say(_ text: String) {
            room.draft = text
            room.send()
            step("sent “\(text)”")
        }
        _ = await waitFor("the problem", { room.snapshot.problemRevealed })
        await pause(1.5)
        let before = interviewerLines()
        say("Can the input be empty?")
        _ = await waitFor("the reply") { interviewerLines() > before }
        _ = await waitFor("the analysis to fail", timeout: 20) { room.thinkerFailure != nil }
        step("analysis stopped: \(room.snapshot.thinkerFailure?.kind.rawValue ?? "no failure")")
        await pause(1)
        await snap("failure-room-thinker-banner")

        say("I'd keep a running best and extend it in one pass.")
        _ = await waitFor("the interviewer to fail", timeout: 20) { room.talkerFailure != nil }
        step("interview paused: \(room.snapshot.talkerFailure?.kind.rawValue ?? "no failure"); clock \(Int(room.snapshot.elapsed)) s")
        await pause(1.2)
        let clockAtPause = room.snapshot.elapsed
        await snap("failure-room-paused")
        await pause(1.5)
        step("clock while paused: \(Int(clockAtPause)) s → \(Int(room.snapshot.elapsed)) s")
        await openList("failure.switch.talker", picture: "failure-room-switch-list", snap: snap)

        let linesBefore = interviewerLines()
        room.switchModel(.talker, to: RoleModel(provider: .anthropic, model: "claude-sonnet-5-5", effort: .low))
        _ = await waitFor("the interview to resume") { room.talkerFailure == nil && interviewerLines() > linesBefore }
        step("resumed on the new talker; \(room.snapshot.transcript.count) transcript lines kept")
        await pause(1.5)
        await snap("failure-room-resumed")

        room.end()
        _ = await waitFor("the end screen", timeout: 60) { room.result != nil }
        if room.isAskingForReport { await room.chooseWriteReport() }
        _ = await waitFor("the report screen", timeout: 60) { room.reportDocument != nil }
        step("report: \(room.reportFailure?.kind.rawValue ?? "no failure")")
        await pause(2)
        await snap("failure-report")
        await openList("failure.switch.report", picture: "failure-report-switch-list", snap: snap)

        app.leaveRoom()
        _ = await waitFor("History", timeout: 10) { app.section == .history && !app.historyPath.isEmpty }
        await pause(2.5)
        await snap("failure-history-report")
        app.historyPath = []
        DemoFailures.scenario.withLock { $0 = .none }
    }
}
