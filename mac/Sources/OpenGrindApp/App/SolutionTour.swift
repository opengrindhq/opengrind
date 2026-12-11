import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession
import WebKit

/// `--solution-tour --snapshots=<dir>`: a DSA question's Solutions card, its solution across the window (the question, the code, switched
/// to Java, all on one page), a SQL one, and the DSA one in practice while writing Java, in light and then dark. Then the app quits.
@MainActor
enum SolutionTour {
    static let dsa = "0-1-knapsack"
    static let sql = "sql-accounts-with-overlapping-sessions-from-different-ips"

    /// Clicks the reader's Back with mouse events sent through the window, so AppKit's hit test picks what gets them, and says
    /// whether the reader closed. Written to `back-check.txt` beside the pictures.
    static func clickBack(_ app: AppModel, closed: () -> Bool) async -> Bool {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }) else { return false }
        await ClickWindow.enableAccessibility()
        guard let back = ClickWindow.elements(of: window).first(where: { $0.role == "AXButton" && $0.name.hasPrefix("Back") }) else {
            note("no Back in the reader", app)
            return false
        }
        ClickWindow.click(back.centre, in: window)
        try? await Task.sleep(for: .milliseconds(800))
        let closed = closed()
        note("\(back.name): " + (closed ? "closed the reader" : "did nothing, the click went to \(ClickWindow.landing(of: back, in: window).takenBy ?? "?")"), app)
        return closed
    }

    private static func note(_ line: String, _ app: AppModel) {
        guard let file = app.options.snapshotDirectory?.appending(path: "back-check.txt") else { return }
        let old = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
        try? (old + line + "\n").write(to: file, atomically: true, encoding: .utf8)
    }

    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        let directory = app.options.snapshotDirectory
        func snap(_ name: String, wait: Int = 1200) async {
            try? await Task.sleep(for: .milliseconds(wait))
            guard let directory else { return }
            await WindowSnapshot.saveAll(name, into: directory)
        }
        for appearance in [AppAppearance.light, .dark] {
            app.appearance = appearance
            let suffix = appearance == .light ? "light" : "dark"
            app.go(.explore)
            app.open(.question(dsa))
            QuestionTabRequest.current = .solutions
            await snap("solution-dsa-card-\(suffix)", wait: 2000)
            QuestionTabRequest.shared.revealsSolutions = true
            QuestionTabRequest.shared.opensFullWindow = true
            await snap("solution-dsa-\(suffix)", wait: 2000)
            // Back, clicked as the mouse clicks it: a scroll view under the row once took the click and Back did nothing.
            if !(await clickBack(app, closed: { app.fullSolution == nil })) { Log.error("Solution tour: Back didn't close the reader") }
            QuestionTabRequest.shared.opensFullWindow = false
            try? await Task.sleep(for: .milliseconds(300))
            QuestionTabRequest.shared.opensFullWindow = true
            await snap("solution-dsa-reopened-\(suffix)", wait: 1500)
            // Esc, as the key sends it, does the same.
            if let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }),
               let down = NSEvent.keyEvent(with: .keyDown, location: .zero, modifierFlags: [], timestamp: ProcessInfo.processInfo.systemUptime,
                                           windowNumber: window.windowNumber, context: nil, characters: "\u{1b}", charactersIgnoringModifiers: "\u{1b}",
                                           isARepeat: false, keyCode: 53) {
                NSApp.sendEvent(down)
                try? await Task.sleep(for: .milliseconds(600))
                note("Esc: " + (app.fullSolution == nil ? "closed the reader" : "did nothing"), app)
            }
            QuestionTabRequest.shared.opensFullWindow = false
            try? await Task.sleep(for: .milliseconds(300))
            QuestionTabRequest.shared.opensFullWindow = true
            try? await Task.sleep(for: .milliseconds(1500))
            // The best approach's code, switched to Java in the page, then the whole solution on one page.
            if let place = app.fullSolution?.place {
                place.step = 4
                await snap("solution-dsa-code-\(suffix)", wait: 1500)
                await page("document.querySelector('.langs button[data-lang=\"java\"]').click()")
                await snap("solution-dsa-java-\(suffix)")
                place.showsAll = true
                // The list and the bar follow the scroll: part way down, then a step gone to as its row would, then the foot.
                await snap("solution-dsa-all-\(suffix)", wait: 1500)
                await page("const d = document.getElementById('doc'); d.scrollTop = (d.scrollHeight - d.clientHeight) * 0.45")
                await snap("solution-dsa-all-middle-\(suffix)", wait: 1200)
                await page("ogGo(1)")
                await snap("solution-dsa-all-jump-\(suffix)", wait: 1500)
                await page("document.getElementById('doc').scrollTop = 1e6")
                await snap("solution-dsa-end-\(suffix)", wait: 1500)
                place.showsAll = false
                place.step = nil
            }
            QuestionTabRequest.shared.opensFullWindow = false
            app.fullSolution = nil
            app.go(.explore)
            app.open(.question(sql))
            QuestionTabRequest.shared.opensFullWindow = true
            await snap("solution-sql-\(suffix)", wait: 2000)
            QuestionTabRequest.shared.opensFullWindow = false
            app.fullSolution = nil
            QuestionTabRequest.current = nil
            QuestionTabRequest.shared.revealsSolutions = false
            if let dossier = try? await app.loadDossier(id: dsa) {
                app.enterPractice(problem: dossier, language: .java, isRandom: false)
                try? await Task.sleep(for: .seconds(1.5))
                app.practice?.openSolution()
                await snap("solution-practice-\(suffix)", wait: 2000)
                app.leavePractice()
                try? await Task.sleep(for: .milliseconds(600))
            }
        }
        try? await Task.sleep(for: .seconds(1))
        NSApp.terminate(nil)
    }

    /// Runs a line in each solution page shown, in our own script world.
    private static func page(_ script: String) async {
        guard let window = NSApp.windows.first(where: \.isVisible) else { return }
        for web in webViews(in: window.contentView) {
            _ = try? await web.callAsyncJavaScript(script, contentWorld: .defaultClient)
        }
    }

    private static func webViews(in view: NSView?) -> [WKWebView] {
        guard let view else { return [] }
        return (view as? WKWebView).map { [$0] } ?? view.subviews.flatMap(webViews)
    }
}
