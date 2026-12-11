import AppKit
import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindSession

/// `--build-tour --demo --snapshots=<dir> --catalog-dir=<dir>`: the Build room on the Parking Lot question in its three formats,
/// with the reference code run through the real toolchains, and each format's solution shown, then the app quits. Nothing calls a provider.
@MainActor
enum BuildRoomTour {
    static var question = "lld-parking-lot"

    static func run(_ app: AppModel) async {
        if let chosen = app.options.buildTourQuestion { question = chosen }
        try? await Task.sleep(for: .seconds(1.5))
        guard let directory = app.options.snapshotDirectory else { return }
        func snap(_ name: String, wait: Double = 1.4) async {
            try? await Task.sleep(for: .seconds(wait))
            await WindowSnapshot.saveAll(name, into: directory)
        }
        func note(_ line: String) {
            let file = directory.appending(path: "tour.txt")
            let old = (try? String(contentsOf: file, encoding: .utf8)) ?? ""
            try? (old + line + "\n").write(to: file, atomically: true, encoding: .utf8)
        }
        let library = app.paths.problemLibrary()
        let dossier: ProblemDossier
        do {
            dossier = try library.load(id: question)
        } catch {
            note("can't load \(question): \(error.localizedDescription)")
            return NSApp.terminate(nil)
        }
        // The question page reads the catalog, which a demo run doesn't sync, so the question goes in by hand.
        if listTheQuestion(app) {
            app.open(.question(question))
            await snap("build-question-page", wait: 2)
            // The Solutions tab: the chapter of the format the page has picked, or the old text without one.
            QuestionTabRequest.shared.revealsSolutions = true
            QuestionTabRequest.current = .solutions
            await snap("build-question-solutions", wait: 2)
            // Across the whole window.
            QuestionTabRequest.shared.opensFullWindow = true
            await snap("build-question-solutions-window", wait: 2)
            QuestionTabRequest.shared.opensFullWindow = false
            app.fullSolution = nil
            QuestionTabRequest.shared.revealsSolutions = false
            QuestionTabRequest.current = nil
        }
        func open(_ format: BuildFormat) async -> (PracticeModel, BuildRoom)? {
            app.buildFormatChoice[question] = format
            app.enterPractice(problem: dossier, language: .python, isRandom: false)
            guard let model = app.practice, let build = model.build, await waitFor({ model.editor.isReady }) else { return nil }
            return (model, build)
        }
        /// Show solution, as a candidate would: it opens across the room, a step at a time, then all of it; Back puts the code back.
        func showSolution(_ model: PracticeModel, _ build: BuildRoom, _ format: BuildFormat) async {
            model.openSolution()
            let steps = build.solutionSteps(language: .python)
            note("\(format.rawValue) solution: \(build.hasSolution ? steps.map(\.title).joined(separator: " | ") : "none yet"); open \(build.solutionOpen)")
            try? build.solutionPage(language: .python, step: nil).write(to: directory.appending(path: "chapter-\(format.rawValue).html"), atomically: true, encoding: .utf8)
            await snap("build-\(format.rawValue)-solution", wait: 2)
            build.solutionPlace.showsAll = true
            await snap("build-\(format.rawValue)-solution-all", wait: 2)
            build.solutionPlace.showsAll = false
            // Back to your code, clicked as the mouse clicks it.
            if !(await SolutionTour.clickBack(app, closed: { !build.solutionOpen })) {
                note("\(format.rawValue): Back didn't close the solution")
                model.hideSolution()
            }
            await snap("build-\(format.rawValue)-solution-back", wait: 1.5)
        }
        func leave(_ model: PracticeModel) {
            model.close()
            app.clearPractice()
        }
        func runAndWait(_ model: PracticeModel) async {
            model.run()
            _ = await waitFor(timeout: 40) { !model.isRunningCode }
        }
        func useReference(_ model: PracticeModel, _ build: BuildRoom) async {
            let files = build.blueprint.reference["python"] ?? [:]
            build.files = BuildFiles(project: BuildProject(language: .python, files: files, entry: "solution.py"), openFiles: ["solution.py"] + files.keys.sorted().filter { $0 != "solution.py" }.prefix(1), activeFile: "solution.py")
            await model.openProjectInEditor(build)
        }

        if let (model, build) = await open(.implementation) {
            await snap("build-implementation-start")
            await useReference(model, build)
            await runAndWait(model)
            note("implementation: \(model.lastResult?.result.summary ?? "no run"); on \(build.progress.stage ?? "?"); passed \(build.progress.passed)")
            await snap("build-implementation-stage-2")

            let broken = "def broken(:\n"
            let target = (build.blueprint.reference["python"] ?? [:]).keys.sorted().first { $0 != "solution.py" } ?? "solution.py"
            build.files.setText(broken, for: target)
            model.editor.setFileText(path: target, code: broken)
            await runAndWait(model)
            let location = model.buildErrorLocation
            note("an error in \(target) points at: \(location.map { "\($0.path):\($0.line)" } ?? "nothing")")
            if let location { model.openLocation(location) }
            await snap("build-implementation-error")

            // The whole way through: every stage opens, and every main stage passed counts.
            await useReference(model, build)
            for _ in 0..<build.blueprint.stages.count {
                await runAndWait(model)
            }
            note("then: on \(build.progress.stage ?? "?"); passed \(build.progress.passed); solved \(build.progress.countsAsSolved)")
            await snap("build-implementation-last-stage")
            await showSolution(model, build, .implementation)
            leave(model)
        }
        if let (model, build) = await open(.machineCoding) {
            await snap("build-machine-coding-start")
            await useReference(model, build)
            await runAndWait(model)
            note("machine coding: \(model.lastResult?.result.summary ?? "no run"); live change open \(build.progress.isLiveChangeOpen); solved \(build.progress.countsAsSolved)")
            await snap("build-machine-coding-live-change")
            await showSolution(model, build, .machineCoding)
            leave(model)
        }
        if let (model, build) = await open(.classic) {
            for _ in 0..<3 { model.revealNext() }
            await snap("build-classic-board")
            model.showPane(.code)
            await runAndWait(model)
            note("classic: \(build.notice ?? "no notice")")
            await snap("build-classic-class-added")
            await useReference(model, build)
            await runAndWait(model)
            note("classic ran: \(model.runSummary?.headline ?? "no run"); solved \(build.progress.countsAsSolved)")
            await snap("build-classic-ran")
            await showSolution(model, build, .classic)
            leave(model)
        }
        NSApp.terminate(nil)
    }

    private static func listTheQuestion(_ app: AppModel) -> Bool {
        guard let file = app.catalogFile?.config.file, let folder = app.options.catalogDirectory,
              let page = try? Data(contentsOf: folder.appending(path: "q/\(question).json")),
              let db = try? SQLiteDatabase(path: file.path)
        else { return false }
        defer { db.close() }
        do {
            try db.executeScript("""
                INSERT OR IGNORE INTO category VALUES ('build', 'Build', 'design', 2, 1);
                INSERT OR IGNORE INTO track VALUES ('lld', 'build', 'Low-level design', 1, 1);
                INSERT OR IGNORE INTO topic VALUES ('lld/apps', 'lld', 'Apps');
                INSERT OR IGNORE INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes, formats)
                  VALUES (900001, '\(question)', 'build', 'lld', 'lld/apps', '\(question)', 'Tour listing.', '', 1, 'build', 'verified', 1, 7);
                """)
            try db.execute("INSERT OR REPLACE INTO question_page VALUES (900001, ?)", [.blob(page)])
        } catch {
            Log.error("Build tour: couldn't list the question: \(error.localizedDescription)")
            return false
        }
        app.catalogRevision += 1
        return app.entry(question) != nil
    }

    private static func waitFor(timeout: Double = 15, _ done: () -> Bool) async -> Bool {
        let deadline = Date().addingTimeInterval(timeout)
        while !done() {
            if Date() >= deadline { return false }
            try? await Task.sleep(for: .milliseconds(120))
        }
        return true
    }
}
