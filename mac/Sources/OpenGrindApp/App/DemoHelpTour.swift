import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// Help when stuck in the tour, with the demo's scripted teacher: a practice attempt with code and a hint, Ask Sam's
/// start sheet, the room with help on, a line from the teacher, Turn off help back to the same practice, and the attempt in History
/// "with help". `--help-tour` plays only this. Nothing calls a provider.
@MainActor
enum DemoHelpTour {
    static var isRunning = false

    static func run(_ app: AppModel, snap: (String) async -> Void) async {
        isRunning = true
        defer { isRunning = false }
        app.section = .explore
        guard let id = app.visibleProblems.first(where: { !$0.isBuild && !$0.isSQL })?.id,
              let dossier = try? await app.loadDossier(id: id) else { return Log.error("Autoplay: no question for help") }
        app.enterPractice(problem: dossier, language: .python, isRandom: false)
        guard let practice = app.practice else { return Log.error("Autoplay: no practice room") }
        _ = await waitFor("the editor") { practice.editor.isReady }
        let written = practice.latestCode + "    # stuck here\n"
        await practice.editor.setCode(written)
        practice.noteCodeOnScreen(written)
        practice.revealNextHint()
        await pause(1.5)
        await snap("help-practice-before")

        app.askForHelp(practice)
        guard let sheet = app.helpStart else { return Log.error("Autoplay: no help sheet") }
        sheet.mode = .text
        await pause(1.5)
        await snap("help-sheet")
        Task { await sheet.start() }
        guard await waitFor("the help room", timeout: 30, { app.interview?.isHelp == true }), let room = app.interview else { return }
        _ = await waitFor("the teacher's first line", timeout: 30) {
            room.snapshot.transcript.contains { $0.speaker == .interviewer && $0.end != nil }
        }
        await pause(2)
        await snap("help-room")
        room.draft = "I don't see why my loop is wrong."
        room.send()
        _ = await waitFor("the teacher's reply", timeout: 30) {
            room.snapshot.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count >= 2
        }
        await pause(2)
        await snap("help-room-reply")

        await app.turnOffHelp()
        await pause(2)
        Log.notice("Autoplay: back in practice; code kept: \(practice.latestCode == written ? "yes" : "no")")
        await snap("help-practice-after")
        await app.finishPractice()
        _ = await waitFor("History", timeout: 10) { app.section == .history && !app.historyPath.isEmpty }
        await pause(2.5)
        await snap("help-history-attempt")
        app.historyPath = []
        await pause(1.5)
        await snap("help-history-list")
        await buildRoom(app, snap: snap)
        await cardRoom(app, snap: snap)
        Log.notice("Autoplay: help tour finished")
    }

    /// A Fundamentals card: Ask Sam on the open card, the help room, Reveal in it, then Back, which turns help off and shows the
    /// same card in its list, revealed.
    private static func cardRoom(_ app: AppModel, snap: (String) async -> Void) async {
        app.section = .explore
        // The card the shared tour shows, opened as search or Home opens one: in Explore's Fundamentals, beside its list.
        let id = "card-access-token-versus-refresh-token"
        guard app.entry(id) != nil, let card = app.rooms.card(id) else { return Log.error("Autoplay: no card for help") }
        app.openQuestion(id)
        await pause(1.5)
        let help = CardHelp(card: card, revealed: false, app: app)
        app.askForHelp(help)
        guard let sheet = app.helpStart else { return Log.error("Autoplay: no help sheet on a card") }
        sheet.mode = .text
        Task { await sheet.start() }
        guard await waitFor("the card help room", timeout: 30, { app.interview?.isHelp == true }), let room = app.interview else { return }
        _ = await waitFor("the teacher's first line", timeout: 30) {
            room.snapshot.transcript.contains { $0.speaker == .interviewer && $0.end != nil }
        }
        await pause(2)
        await snap("help-card-room")
        help.reveal()
        await pause(1)
        await snap("help-card-revealed")
        Log.notice("Autoplay: card help Back enabled: \(app.canGoBackFromRoom ? "yes" : "no")")
        app.goBackCommand()
        let left = await waitFor("Back to leave the card help room", timeout: 15) { app.interview == nil }
        await pause(1.5)
        Log.notice("Autoplay: card help Back left the room: \(left ? "yes" : "no"); card open: \(app.openCardID == id ? "yes" : "no")")
        await snap("help-card-after")
        // Help again, and this time a mark in the room: saved, help ends, and the list's next card opens.
        let again = CardHelp(card: card, revealed: true, app: app)
        app.askForHelp(again)
        guard let second = app.helpStart else { return Log.error("Autoplay: no second help sheet on the card") }
        second.mode = .text
        Task { await second.start() }
        guard await waitFor("the card help room again", timeout: 30, { app.interview?.isHelp == true }) else { return }
        await pause(2)
        await snap("help-card-revealed-marks")
        again.mark(.partly)
        let marked = await waitFor("a mark to end help", timeout: 15) { app.interview == nil }
        await pause(1.5)
        Log.notice("Autoplay: card marked in help: \(app.rooms.marks[id]?.mark.title ?? "none"); help ended: \(marked ? "yes" : "no"); next card: \(app.openCardID ?? "none")")
        await snap("help-card-after-mark")
        app.closeCard()
    }

    /// A Build practice room: Ask Sam beside its hints, the help room on its project and its own problem panel, and
    /// the project back as it was.
    private static func buildRoom(_ app: AppModel, snap: (String) async -> Void) async {
        app.section = .explore
        var found: ProblemDossier?
        for entry in app.allEntries() where entry.isBuild {
            if let dossier = try? await app.loadDossier(id: entry.id), dossier.buildRound(format: .implementation) != nil { found = dossier; break }
        }
        guard let dossier = found else { return Log.error("Autoplay: no Build question with a round for help") }
        app.enterPractice(problem: dossier, language: .python, isRandom: false)
        guard let practice = app.practice, practice.build != nil else { return Log.error("Autoplay: no Build practice room") }
        _ = await waitFor("the editor") { practice.editor.isReady }
        await pause(1.5)
        await snap("help-build-practice-before")
        app.askForHelp(practice)
        guard let sheet = app.helpStart else { return Log.error("Autoplay: no help sheet on Build") }
        sheet.mode = .text
        Task { await sheet.start() }
        guard await waitFor("the Build help room", timeout: 30, { app.interview?.isHelp == true }), let room = app.interview else { return }
        _ = await waitFor("the teacher's first line", timeout: 30) {
            room.snapshot.transcript.contains { $0.speaker == .interviewer && $0.end != nil }
        }
        await pause(2)
        await snap("help-build-room")
        await app.turnOffHelp()
        await pause(2)
        await snap("help-build-practice-after")
        app.leavePractice()
    }

    private static func pause(_ seconds: Double) async { try? await Task.sleep(for: .seconds(seconds)) }

    private static func waitFor(_ what: String, timeout: Double = 20, _ condition: () -> Bool) async -> Bool {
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
