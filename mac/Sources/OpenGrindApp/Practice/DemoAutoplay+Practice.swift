import Foundation
import OpenGrindCore
import OpenGrindSession

extension DemoAutoplay {
    /// Practice in the tour: the setup with Practice chosen; the room fresh, then with two hints
    /// shown under the problem and a failing Run, a passing Run, the solution open in the problem
    /// panel; the appearance flipped while the editor is open; the question again with its hints;
    /// Finish, and the attempt in History. Nothing here touches a model, the speech stack or the
    /// microphone.
    static func practiceTour(_ app: AppModel) async {
        app.section = .explore
        app.selectedProblemID = app.visibleProblems.first?.id
        await pause(1.5)
        guard let setup = app.setup else {
            Log.error("Autoplay: no setup for practice")
            return
        }
        setup.kind = .practice
        step("setup: Practice chosen for \(setup.entry.id)")
        await pause(1.5)
        await snap("setup-practice")
        await setup.start()
        guard await waitFor("the practice room", timeout: 15, { app.practice != nil }), let practice = app.practice else { return }
        step("practice room open on \(practice.problem.id), target \(Int(practice.timer.targetMinutes)) min")
        await pause(3)
        await snap("practice-room")
        // The demo's sample drawing, counted as drawn so Finish saves it and History shows it.
        practice.board.load(scene: DemoBoard.scene)
        practice.board.handle(.activity)
        await boardTour(practice, app: app, name: "practice", sideKey: nil)

        practice.revealNextHint()
        practice.revealNextHint()
        step("hints 1 and 2 shown, the first folded")
        practice.run()
        _ = await waitFor("the starter's run", timeout: 60) { practice.runs == 1 && !practice.isRunningCode }
        step("starter run: \(practice.runSummary?.headline ?? "no result")")
        await pause(2)
        await snap("practice-timer-hint-run")

        if practice.language == .python || practice.language == .sql, let reference = practice.solution?.referencePython {
            await practice.editor.setCode(reference)
            step("editor set to the reference solution")
        }
        await pause(1)
        practice.run()
        _ = await waitFor("the run", timeout: 60) { practice.runs == 2 && !practice.isRunningCode }
        step("run: \(practice.runSummary.map { $0.headline + ($0.hiddenSummary.map { "; " + $0 } ?? "") } ?? "no result")")
        await pause(1.5)
        await snap("practice-passing-run")

        practice.openSolution()
        step("solution shown: \(practice.solutionStage), open \(practice.solutionOpen)")
        await pause(1)
        await snap("practice-solution")
        await flipAppearance(app, editor: practice.editor, name: "practice")
        practice.readsSolution = false
        step("back on the question, the hint under it")
        await pause(1)
        await snap("practice-question-with-hint")
        practice.hideSolution()
        await pause(0.5)

        await app.finishPractice()
        let saved = practice.savedSessionID
        step("practice finished; saved as \(saved ?? "nothing")")
        _ = await waitFor("the attempt in History", timeout: 10) { app.section == .history && app.historyPath.last == saved }
        await pause(2.5)
        await snap("history-practice-attempt")
        app.historyPath = []
        await pause(2)
        await snap("history-with-practice")
        app.settings.interview.kind = .interview
    }
}
