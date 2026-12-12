import AppKit
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import WebKit

/// `--system-design-tour --snapshots=<dir>`: System Design's Explore, Practice with and without
/// a solution, every solution's chapter as one whole picture, a drawing kept and brought back,
/// and the DSA screens beside it, in light and then dark. Then the app quits. Pair it with
/// `--data-root=` and `--demo`.
@MainActor
enum SystemDesignTour {
    /// For `--system-design-open`: the first question with a solution, the solution open.
    static func openFirstSolution(_ app: AppModel) async {
        let solved = app.systemDesign.index?.questions.filter(\.hasSolution).map(\.id) ?? []
        guard let id = solved.contains("hld-url-shortener") ? "hld-url-shortener" : solved.first else { return }
        app.openSystemDesign(id)
        for _ in 0..<40 {
            try? await Task.sleep(for: .milliseconds(150))
            if let practice = app.systemDesignPractice, practice.question != nil {
                practice.solutionPlace.step = 3
                practice.solutionOpen = true
                return
            }
        }
    }

    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        let directory = app.options.snapshotDirectory
        func snap(_ name: String, wait: Int = 900) async {
            try? await Task.sleep(for: .milliseconds(wait))
            guard let directory else { return }
            await WindowSnapshot.saveAll(name, into: directory)
        }
        func note(_ line: String) {
            guard let directory else { return }
            let file = directory.appending(path: "tour.txt")
            let old = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
            try? (old + line + "\n").write(to: file, atomically: true, encoding: .utf8)
        }
        func practice(_ id: String) async -> SystemDesignPractice? {
            app.openSystemDesign(id)
            for _ in 0..<40 {
                try? await Task.sleep(for: .milliseconds(150))
                if app.systemDesignPractice?.question != nil { break }
            }
            return app.systemDesignPractice
        }
        let questions = app.systemDesign.index?.questions ?? []
        // OPENGRIND_TOUR_QUESTIONS=<id>,<id> takes only those, each step by step with every figure of its board drawn.
        let chosen = ProcessInfo.processInfo.environment["OPENGRIND_TOUR_QUESTIONS"]?.split(separator: ",").map(String.init)
        let withSolution = chosen ?? questions.filter(\.hasSolution).map(\.id)
        let without = questions.first { !$0.hasSolution }?.id
        for appearance in [AppAppearance.light, .dark] {
            app.appearance = appearance
            let suffix = appearance == .light ? "light" : "dark"
            app.go(.explore)
            let explore = app.exploreScreenModel()
            explore.category = "system-design"
            await snap("sd-explore-\(suffix)")
            explore.track = "hld"
            explore.level = 3
            await snap("sd-explore-filtered-\(suffix)")
            explore.clearFilters()
            explore.category = "dsa"

            // A question's page: what a click on a row opens.
            if let id = questions.first(where: \.hasRooms)?.id ?? withSolution.first {
                app.openQuestion(id)
                await snap("sd-question-problem-\(suffix)", wait: 1500)
                QuestionTabRequest.current = .solutions
                await snap("sd-question-hidden-\(suffix)", wait: 400)
                QuestionTabRequest.shared.revealsSolutions = true
                await snap("sd-question-solution-\(suffix)", wait: 1500)
                // Across the whole window, on the step the tab was on.
                QuestionTabRequest.shared.solutionStep = 3
                await snap("sd-question-solution-step3-\(suffix)", wait: 1200)
                QuestionTabRequest.shared.opensFullWindow = true
                await snap("sd-question-solution-window-\(suffix)", wait: 1500)
                QuestionTabRequest.shared.opensFullWindow = false
                app.fullSolution = nil
                await snap("sd-question-solution-back-\(suffix)", wait: 800)
                QuestionTabRequest.shared.solutionStep = nil
                QuestionTabRequest.shared.revealsSolutions = false
                QuestionTabRequest.current = .attempts
                await snap("sd-question-attempts-\(suffix)", wait: 400)
                QuestionTabRequest.current = nil
                app.path = []
            }

            for id in withSolution {
                guard let p = await practice(id), let q = p.question, let chapter = q.chapter else { continue }
                if id == withSolution.first { await snap("sd-practice-closed-\(suffix)", wait: 1500) }
                let html = SystemDesignChapter.solutionPage(chapter, step: nil)
                await wholePage(html, dark: appearance == .dark, to: directory?.appending(path: "chapter-\(id)-\(suffix).png"))
                if chosen != nil || id == "hld-url-shortener" || id == "hld-stock-exchange" {
                    p.solutionOpen = true
                    for step in [1, 2, 3, 4, 5] {
                        p.solutionPlace.step = step
                        await snap("sd-solution-\(id)-step\(step)-\(suffix)", wait: 1200)
                    }
                    if chosen != nil, appearance == .light { await drawEveryFigure(id, on: p, app: app, snap: snap, note: note) }
                    if id == "hld-url-shortener" {
                        // Press a diagram's real button, then see what opens.
                        p.solutionPlace.step = 3
                        try? await Task.sleep(for: .seconds(1.2))
                        if let window = NSApp.windows.first(where: \.isVisible) {
                            for web in webViews(in: window.contentView) where web.accessibilityLabel() == "System Design page" {
                                _ = try? await web.callAsyncJavaScript("document.querySelector('.expand').click()", contentWorld: .defaultClient)
                            }
                        }
                        await snap("sd-expanded-\(suffix)", wait: 1500)
                        // The reader drawn afresh puts the figure away.
                        p.solutionOpen = false
                        try? await Task.sleep(for: .milliseconds(300))
                        p.solutionOpen = true
                        p.solutionPlace.showsAll = true
                        await snap("sd-solution-all-\(suffix)", wait: 1200)
                        p.solutionPlace.showsAll = false
                        p.solutionPlace.step = 2
                        // Back to the board, clicked as the mouse clicks it: the question and the drawing as they were.
                        if !(await SolutionTour.clickBack(app, closed: { !p.solutionOpen })) {
                            Log.error("System design tour: Back didn't close the solution")
                            p.solutionOpen = false
                        }
                        await snap("sd-solution-back-to-board-\(suffix)", wait: 1000)
                        p.solutionOpen = true
                        if let window = NSApp.windows.first(where: \.isVisible) {
                            let frame = window.frame
                            window.setContentSize(NSSize(width: 1000, height: 640))
                            await snap("sd-small-solution-\(suffix)", wait: 1200)
                            p.solutionOpen = false
                            await snap("sd-small-question-\(suffix)", wait: 1000)
                            window.setFrame(frame, display: true)
                        }
                    }
                }
                await app.closeSystemDesign()
            }
            // A drawing kept and brought back. Nothing draws on a practice board but the person, so the stand-in is the page's own
            // engine, opened on the question's board data: it shows the first figure of the menu, as a lesson's mentor would. What
            // it puts on the board is part of the scene, so the drawing is kept when the room closes and loaded when it opens.
            if appearance == .light, let id = withSolution.last, let p = await practice(id) {
                if let data = app.repo?.boardData(id: id),
                   let figure = data.facts["figures"]?.arrayValue?.compactMap({ $0["id"]?.stringValue }).first,
                   let tag = CueReader.read("BOARD show \(figure)", now: CueNow(
                       room: .lesson, has: CueRights.has(facts: data.facts), can: ClientInfo.current.verbs)).tag {
                    try? await Task.sleep(for: .seconds(1.5))
                    let opened = await p.board.openEngine(room: .lesson, board: data)
                    let response = await p.board.engineCall(.cue(seq: 1, tag: tag))
                    note("opened \(opened?.ok == true), drawn \(figure): \(response?.results?.map { $0.ok ? ($0.did ?? "done") : ($0.failure ?? "refused") }.joined(separator: "; ") ?? "no answer")")
                    try? await Task.sleep(for: .seconds(3.5))
                    note("drawn: \(await p.board.pageState()), hasDrawn \(p.board.hasDrawn)")
                    await app.closeSystemDesign()
                    let again = await practice(id)
                    note("reopened, scene \(again?.board.latestScene?.count ?? -1) chars")
                    await snap("sd-drawing-restored-\(suffix)", wait: 2000)
                    note("after 2 s: \(await again?.board.pageState() ?? "?")")
                } else {
                    note("\(id) has no board data or no figure on its menu: nothing to draw")
                }
                await app.closeSystemDesign()
            }
            if let without, await practice(without) != nil {
                await snap("sd-practice-nosolution-\(suffix)", wait: 1500)
                await app.closeSystemDesign()
            }

            app.go(.explore)
            await snap("dsa-explore-\(suffix)")
            if let first = app.allEntries(limit: 1).first?.id {
                app.open(.question(first))
                await snap("dsa-question-\(suffix)")
                app.startSession(on: first, kind: .practice)
                await snap("dsa-setup-\(suffix)")
                if let dossier = try? await app.loadDossier(id: first) {
                    app.enterPractice(problem: dossier, language: .python, isRandom: false)
                    await snap("dsa-practice-\(suffix)", wait: 2000)
                    app.leavePractice()
                }
            }
        }
        try? await Task.sleep(for: .seconds(1))
        NSApp.terminate(nil)
    }

    /// Every figure on the question's board menu, cued one at a time as a lesson's teacher would, each saved with what the engine said.
    private static func drawEveryFigure(_ id: String, on p: SystemDesignPractice, app: AppModel, snap: (String, Int) async -> Void,
                                        note: (String) -> Void) async {
        guard let data = app.repo?.boardData(id: id) else { note("\(id): no board data"); return }
        let figures = data.facts["figures"]?.arrayValue?.compactMap { $0["id"]?.stringValue } ?? []
        // The board alone, as the room shows it with the solution put away.
        p.solutionOpen = false
        try? await Task.sleep(for: .seconds(1.5))
        let opened = await p.board.openEngine(room: .lesson, board: data)
        note("\(id): board opened \(opened?.ok == true), \(figures.count) figures")
        var seq = 0
        for (index, figure) in figures.enumerated() {
            guard let tag = CueReader.read("BOARD show \(figure)", now: CueNow(
                room: .lesson, has: CueRights.has(facts: data.facts), can: ClientInfo.current.verbs)).tag else {
                note("\(id) \(figure): the cue doesn't read"); continue
            }
            seq += 1
            let response = await p.board.engineCall(.cue(seq: seq, tag: tag))
            var said = response?.results?.map { $0.ok ? ($0.did ?? "done") : ($0.failure ?? "refused") } ?? ["no answer"]
            // `show` puts up the first reveal group; each `add` gives the next. Add until nothing is left, so the
            // picture is the whole figure.
            for _ in 0..<12 {
                guard let more = CueReader.read("BOARD add \(figure)", now: CueNow(
                    room: .lesson, has: CueRights.has(facts: data.facts), can: ClientInfo.current.verbs)).tag else { break }
                seq += 1
                let added = await p.board.engineCall(.cue(seq: seq, tag: more))
                guard let result = added?.results?.first, result.ok else { break }
                said.append(result.did ?? "added")
            }
            note("\(id) \(figure): " + said.joined(separator: "; "))
            await snap("sd-board-\(id)-\(index + 1)-\(figure)", 4000)
        }
    }

    private static func webViews(in view: NSView?) -> [WKWebView] {
        guard let view else { return [] }
        return (view as? WKWebView).map { [$0] } ?? view.subviews.flatMap(webViews)
    }

    /// The page as one tall picture: the window only ever shows part of a chapter.
    private static func wholePage(_ html: String, dark: Bool, to file: URL?) async {
        guard let file else { return }
        let frame = NSRect(x: 0, y: 0, width: 760, height: 900)
        let window = NSWindow(contentRect: frame, styleMask: [.borderless], backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        let web = WKWebView(frame: frame)
        web.appearance = NSAppearance(named: dark ? .darkAqua : .aqua)
        window.backgroundColor = dark ? NSColor(srgbRed: 0.075, green: 0.078, blue: 0.098, alpha: 1) : .white
        window.contentView = web
        window.orderBack(nil)
        web.loadHTMLString(PageTheme.fill(html, css: SystemDesignChapter.themeCSS(for: .current)), baseURL: nil)
        for _ in 0..<40 where web.isLoading { try? await Task.sleep(for: .milliseconds(50)) }
        try? await Task.sleep(for: .milliseconds(300))
        let height = (try? await web.evaluateJavaScript("document.querySelector('article').offsetHeight") as? Double) ?? 3000
        web.frame = NSRect(x: 0, y: 0, width: 760, height: height)
        window.setContentSize(NSSize(width: 760, height: height))
        try? await Task.sleep(for: .milliseconds(400))
        if let image = try? await web.takeSnapshot(configuration: nil),
           let tiff = image.tiffRepresentation, let png = NSBitmapImageRep(data: tiff)?.representation(using: .png, properties: [:]) {
            try? FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
            try? png.write(to: file)
        }
        window.close()
    }
}
