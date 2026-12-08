import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession

/// The online assessment's stops, `<screen>:<coding id>+<app task id>`: the two parts are named so both apps draw the same questions.
/// Nothing calls a model or fetches the tests. Both parts' hidden tests come from a built catalog when `OPENGRIND_TOUR_CATALOG` names
/// one (its `q/<id>.json`, copied into the tour's data root); without it the sheet holds each part's page, and a hand-in judges the
/// examples. The assistant is the demo's, the run's clock is moved by the stop, and the Start check's key is a stand-in kept in memory.
extension SharedTour {
    /// A run a stop handed in for its picture only: its parts are deleted as the stop is left, so History shows the History stop's run.
    private static var throwawayRun: UUID?
    /// The History stop's run, made once and kept for both appearances.
    private static var keptRun: UUID?
    /// The stand-in keys the ready sheet stored, removed as the stop is left.
    private static var standInKeys: [APIKeyAccount] = []

    /// `assessment-start` (the sheet with what a new computer is missing: the key, and the tests with Try again), `assessment-ready`
    /// (nothing missing: Start can be pressed), `assessment-part1` (part 1's room 6:12 in), `assessment-late` (3:20 left, the warning
    /// colour), `assessment-hand-in` (Submit part 1's question), `assessment-between` (the card between the parts), `assessment-part2`
    /// (part 2's room 11:05 in) and `assessment-history` (History after a whole run, part 1 on the reference solution).
    static func openAssessment(_ screen: String, _ argument: String, _ app: AppModel) async -> Bool {
        let ids = argument.split(separator: "+").map(String.init)
        guard ids.count == 2, let coding = app.entry(ids[0]), let task = app.entry(ids[1]),
              AppModel.isAssessmentCoding(coding), AppModel.isAssessmentApp(task),
              // Questions the menu's pick could draw, so the pictures show what a person gets.
              coding.difficulty == AssessmentRunPick.difficulty, task.difficulty == AssessmentRunPick.difficulty else { return false }
        if screen == "assessment-history", keptRun != nil { return await showHistory(app) }
        app.go(.home)
        guard app.canStartAssessmentRun() else { return false }
        // The menu's sheet with the stop's two parts, filled before it is shown; its own fetch sees one going and waits.
        let sheet = AssessmentRunSheet(part1: coding, part2: task)
        sheet.isFetching = true
        let setup = app.makeSetup(for: task, isRandom: true, kind: .practice, run: sheet)
        guard let codebase = setup.codebase else { return false }
        let seeded = seed(ids, app)
        let page = try? await app.loadCodebaseQuestion(id: task.id, fetch: false)
        if let question = seeded.question ?? page { await app.applyStartLanguages(codebase, question: question) }
        if screen == "assessment-start" {
            sheet.fetchFailed = true
        } else {
            sheet.part1Dossier = seeded.dossier
            if sheet.part1Dossier == nil { sheet.part1Dossier = try? await app.loadDossier(id: coding.id, fetch: false) }
            sheet.part2Question = seeded.question ?? page
        }
        if screen == "assessment-ready" { storeStandInKeys(app) }
        app.replaceSetup(with: setup)
        if screen == "assessment-start" || screen == "assessment-ready" { return true }

        let clock = ManualClock()
        let factories = app.factories
        app.factories.codebaseAssistant = { _, format in CodebaseDemoAssistant.make(for: format, pacing: .instant, app: true) }
        defer { app.factories = factories }
        await app.beginAssessmentRun(setup, clock: clock)
        guard let practice = app.practice, let run = practice.assessment else { return false }
        for _ in 0..<60 where !practice.editor.isReady { try? await Task.sleep(for: .milliseconds(250)) }
        switch screen {
        case "assessment-part1":
            clock.advance(by: 6 * 60 + 12)
            return true
        case "assessment-late":
            clock.advance(by: 45 * 60 - 200)
            return true
        case "assessment-hand-in":
            clock.advance(by: 6 * 60 + 12)
            run.isConfirmingHandIn = true
            return true
        default:
            break
        }
        if screen == "assessment-history", let reference = practice.solution?.referencePython {
            await practice.editor.setCode(reference)
            practice.noteCodeOnScreen(reference)
        }
        clock.advance(by: 6 * 60 + 12)
        await run.submitPart1()
        guard run.stage == .between else { return false }
        if screen == "assessment-between" {
            throwawayRun = run.id
            return true
        }
        app.startAssessmentPart2()
        guard let part2 = app.practice, part2.assessment === run else { return false }
        for _ in 0..<60 where !part2.editor.isReady { try? await Task.sleep(for: .milliseconds(250)) }
        clock.advance(by: 11 * 60 + 5)
        if screen == "assessment-part2" {
            throwawayRun = run.id
            return true
        }
        // End assessment: part 2's Submit runs its tests through the framework, then both parts are in History.
        await run.endAssessment()
        guard run.stage == .ended else { return false }
        keptRun = run.id
        Log.notice("Tour: \(screen): run \(run.id) saved")
        return await showHistory(app)
    }

    /// After an assessment stop: the hand-in question down, the run's clock stopped, the stand-in keys gone and a throwaway run deleted.
    static func leaveAssessment(_ app: AppModel) async {
        if let run = app.practice?.assessment {
            run.isConfirmingHandIn = false
            run.stop()
            try? await Task.sleep(for: .milliseconds(600))
        }
        for account in standInKeys {
            try? app.keys.deleteKey(for: account)
            app.keyController(account).refresh()
        }
        standInKeys = []
        if let id = throwawayRun {
            throwawayRun = nil
            for entry in app.history where entry.record.run?.id == id { app.deleteSession(entry.id) }
            await app.reloadHistory()
        }
    }

    private static func showHistory(_ app: AppModel) async -> Bool {
        await ensureSamples(app)
        app.go(.home)
        app.go(.history)
        return true
    }

    /// The assistant's keys as a person would have them, in the tour's own memory (a tour never reaches the Keychain): the sheet's
    /// key row is satisfied, and nothing checks the key, since Start is never pressed.
    private static func storeStandInKeys(_ app: AppModel) {
        let roles: [ModelRole] = [.assistant, .thinker]
        for account in Set(roles.compactMap { app.settings.models[$0].provider.keyAccount }) where !app.keyController(account).isKeyStored {
            guard (try? app.keys.setKey("tour-stand-in", for: account)) != nil else { continue }
            app.keyController(account).refresh()
            standInKeys.append(account)
        }
    }

    /// Both parts with their hidden tests, from the built catalog `OPENGRIND_TOUR_CATALOG` names, copied into the tour's data root.
    private static func seed(_ ids: [String], _ app: AppModel) -> (dossier: ProblemDossier?, question: CodebaseQuestion?) {
        guard let source = ProcessInfo.processInfo.environment["OPENGRIND_TOUR_CATALOG"], !source.isEmpty else { return (nil, nil) }
        let folder = app.paths.root.appending(path: "tour-catalog", directoryHint: .isDirectory)
        let files = folder.appending(path: "q", directoryHint: .isDirectory)
        try? FileManager.default.createDirectory(at: files, withIntermediateDirectories: true)
        for id in ids {
            let target = files.appending(path: "\(id).json")
            if !FileManager.default.fileExists(atPath: target.path) {
                try? FileManager.default.copyItem(at: URL(fileURLWithPath: source).appending(path: "q/\(id).json"), to: target)
            }
        }
        let library = ProblemLibrary(catalogDirectories: [folder])
        return (try? library.load(id: ids[0]), try? library.codebaseQuestion(id: ids[1]))
    }
}
