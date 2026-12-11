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
