import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession
import WebKit

/// `--solution-tour --snapshots=<dir>`: a DSA solution on its question's page (its top, its end, switched to Java), a SQL
/// one, and the DSA one in practice while writing Java, in light and then dark. Then the app quits.
@MainActor
enum SolutionTour {
    static let dsa = "0-1-knapsack"
    static let sql = "sql-accounts-with-overlapping-sessions-from-different-ips"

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
            QuestionTabRequest.shared.revealsSolutions = true
            app.go(.explore)
            app.open(.question(dsa))
            QuestionTabRequest.current = .solutions
            await snap("solution-dsa-\(suffix)", wait: 2000)
            await page("document.querySelector('.langs button[data-lang=\"java\"]').click()")
            await snap("solution-dsa-java-\(suffix)")
            await page("document.getElementById('doc').scrollTop = 1e6")
            await snap("solution-dsa-end-\(suffix)")
            app.go(.explore)
            app.open(.question(sql))
            await snap("solution-sql-\(suffix)", wait: 2000)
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
