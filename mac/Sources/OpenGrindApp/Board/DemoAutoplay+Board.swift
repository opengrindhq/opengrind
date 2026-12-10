import AppKit
import Foundation
import OpenGrindCore

extension DemoAutoplay {
    /// The whiteboard in the tour: the Board tab with the side panels shown, then with both side
    /// panels hidden the Board tab, stacked and side by side, then side by side asked for with the
    /// side panels back (too narrow, so drawn stacked), and the board through a live appearance
    /// switch. Every layout choice is put back afterwards: `UserDefaults` is shared with any other
    /// copy of the app.
    static func boardTour(_ host: any EditorPanelHost, app: AppModel, name: String, sideKey: String?) async {
        let defaults = UserDefaults.standard
        let keys = EditorPanelDefaults.allKeys + [RoomDefaults.showStatementKey] + (sideKey.map { [$0] } ?? [])
        let saved = keys.map { ($0, defaults.object(forKey: $0)) }
        func layout(_ layout: PanelLayout) { defaults.set(layout.rawValue, forKey: EditorPanelDefaults.layoutKey) }
        func sidePanels(_ shown: Bool) {
            defaults.set(shown, forKey: RoomDefaults.showStatementKey)
            if let sideKey { defaults.set(shown, forKey: sideKey) }
        }

        layout(.tabs)
        sidePanels(true)
        host.showPane(.board)
        await pause(1.5)
        step("\(name): board tab; page \(await host.board.pageState())")
        await snap("\(name)-board")
        await flipAppearance(app, editor: nil, name: "\(name)-board")
        step("\(name): board page after the switches: \(await host.board.pageState())")

        sidePanels(false)
        await pause(1)
        await snap("\(name)-board-wide")
        layout(.stacked)
        step("\(name): stacked")
        await pause(1)
        await snap("\(name)-board-stacked")
        await savePage(host.board, as: "\(name)-board-stacked-page")
        layout(.sideBySide)
        step("\(name): side by side")
        await pause(1)
        await snap("\(name)-board-side-by-side")
        host.showPane(.code)
        await pause(0.5)
        sidePanels(true)
        step("\(name): side by side asked for in a narrow panel (drawn stacked)")
        await pause(1.2)
        await snap("\(name)-board-narrow-fallback")

        for (key, value) in saved {
            if let value { defaults.set(value, forKey: key) } else { defaults.removeObject(forKey: key) }
        }
        host.showPane(.code)
        step("\(name): layout put back")
        await pause(1)
    }

    /// The scripted interviewer has put cues on the board while the code tab was shown and the candidate wasn't
    /// typing: the board shown at once, what it draws beside the sample and "Back to code ⌘1" at its foot. Then, standing in for a
    /// candidate typing and a second drawing (a one-line note, performed by the page as the engine would send it), the stronger
    /// mention and the board shown at their pause; then back to the code. What the board holds is read from the page's own report.
    static func interviewerDrawingTour(_ room: InterviewModel) async {
        await pause(1)
        step("the interviewer drew \(room.snapshot.boardDrawings.map(\.drawing.tag).joined(separator: " ")); "
             + "shown \(room.panel.shown.title), back to code \(room.panel.backToCode), news \(room.panel.boardNews)")
        await snap("room-interviewer-drew")
        let report = await room.board.engineCall(.report)?.report
        step("the board holds: \(report?.text.replacingOccurrences(of: "\n", with: " ") ?? "no report")")
        await savePage(room.board, as: "room-interviewer-drew-page")

        room.showPane(.code)
        await pause(0.5)
        step("back to code; hint \(room.panel.backToCode)")
        if let code = await room.editor.currentCode() { room.handleEditorEvent(.change(code)) }
        // The second drawing goes through the page as a cue would; its seq is far above the engine's own.
        if let board = room.setup.board,
           let tag = CueReader.read("BOARD note \"drawn while you type\"", now: CueNow(
               room: CueRights.room(purpose: room.setup.purpose), has: CueRights.has(facts: board.facts), can: ClientInfo.current.verbs)).tag {
            let response = await room.board.engineCall(.cue(seq: 1_000, tag: tag))
            step("a second drawing: \(response?.results?.map { $0.ok ? ($0.did ?? "done") : ($0.failure ?? "refused") }.joined(separator: "; ") ?? "no answer")")
        }
        room.panel.interviewerDrew()
        room.considerShowingBoard()
        step("drawn again while typing: shown \(room.panel.shown.title), waits \(room.panel.boardNewsWaits), "
             + "mention: \(room.drawingMention ?? "none")")
        await snap("room-interviewer-drew-typing")
        _ = await waitFor("the pause", timeout: BoardSwitchPolicy.pause + 3) { room.panel.shown == .board }
        step("after the pause: shown \(room.panel.shown.title), back to code \(room.panel.backToCode)")
        await snap("room-interviewer-drew-pause")
        room.showPane(.code)
        await pause(0.5)
    }

    /// The board's page on its own, from WebKit's snapshot of the web view, to tell what the
    /// page draws from what the window picture composites over it.
    private static func savePage(_ board: BoardController, as name: String) async {
        guard let directory = AppModel.current?.options.snapshotDirectory,
              let image = try? await board.webView?.takeSnapshot(configuration: nil),
              let tiff = image.tiffRepresentation, let bitmap = NSBitmapImageRep(data: tiff),
              let png = bitmap.representation(using: .png, properties: [:]) else { return }
        try? png.write(to: directory.appending(path: "\(name).png"))
        step("saved \(name).png (\(Int(image.size.width)) × \(Int(image.size.height)))")
    }
}
