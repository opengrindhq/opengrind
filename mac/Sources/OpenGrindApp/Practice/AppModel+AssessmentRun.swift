import Foundation
import Observation
import OpenGrindCore
import OpenGrindSession

/// An online assessment's part of the start sheet: the two questions, picked as the sheet opens and never named, and what each has
/// fetched. Before you start names exactly what both parts need from these.
@MainActor @Observable
final class AssessmentRunSheet {
    /// Part 1's coding question, and part 2's app task (also the sheet's `entry`).
    let part1: CatalogEntry
    let part2: CatalogEntry
    /// Part 1's question with its tests, once read.
    var part1Dossier: ProblemDossier?
    /// Part 2's app task with its hidden tests, once read.
    var part2Question: CodebaseQuestion?
    /// A fetch failed: the tests aren't here, and Try again fetches them.
    var fetchFailed = false
    /// A fetch is going.
    var isFetching = false

    init(part1: CatalogEntry, part2: CatalogEntry) {
        self.part1 = part1
        self.part2 = part2
    }

    /// Both parts' tests are here: nil while they are fetched, false when they couldn't be.
    var testsHere: Bool? {
        if part1Dossier != nil, part2Question != nil { return true }
        return fetchFailed ? false : nil
    }
}

extension AppModel {
    // MARK: - What the run draws from

    /// A coding question part 1 can be (`AssessmentRunPick.isCoding`).
    nonisolated static func isAssessmentCoding(_ entry: CatalogEntry) -> Bool { AssessmentRunPick.isCoding(entry) }

    /// An app task part 2 can be (`AssessmentRunPick.isApp`).
    nonisolated static func isAssessmentApp(_ entry: CatalogEntry) -> Bool { AssessmentRunPick.isApp(entry) }

    /// Every question a part can be, whatever Explore is filtered to (`AssessmentRunPick.entries`), read once per catalog revision, since
    /// the menu asks on every redraw.
    private func assessmentEntries() -> [CatalogEntry] {
        guard let repo else { return [] }
        if let kept = assessmentEntriesCache, kept.revision == catalogRevision { return kept.entries }
        let entries = AssessmentRunPick.entries(in: repo)
        assessmentEntriesCache = (catalogRevision, entries)
        return entries
    }

    /// The menu's Online assessment…: nothing else open, and a Medium coding question and a Medium app task to draw.
    func canStartAssessmentRun() -> Bool {
        guard canStartSomethingNew, !isNavigationHeld, !isSheetUp else { return false }
        let all = assessmentEntries()
        return all.contains { Self.isAssessmentCoding($0) && $0.difficulty == AssessmentRunPick.difficulty }
            && all.contains { Self.isAssessmentApp($0) && $0.difficulty == AssessmentRunPick.difficulty }
    }

    /// The two parts' picks from every question, by the run's rules (`AssessmentRunPick.pick`).
    func pickAssessmentRun(now: Date = Date()) -> (part1: CatalogEntry, part2: CatalogEntry)? {
        AssessmentRunPick.pick(from: assessmentEntries(), past: AssessmentRunPick.past(history), now: now) { status(of: $0) }
    }

    // MARK: - The sheet

    /// Menu → Online assessment… (⇧⌘R): the run's start sheet, both parts picked now and hidden.
    func startAssessmentRun() {
        guard isWindowFree, canStartAssessmentRun(), let pick = pickAssessmentRun() else { return }
        selectedProblemID = nil
        replaceSetup(with: makeSetup(for: pick.part2, isRandom: true, kind: .practice, run: AssessmentRunSheet(part1: pick.part1, part2: pick.part2)))
    }

    /// Reads both parts with their tests, and part 2's frameworks for the Framework row and Before you start. Again on Try again.
    func loadAssessmentRun(_ setup: SetupModel) async {
        guard let run = setup.run, let sheet = setup.codebase, !run.isFetching else { return }
        run.isFetching = true
        run.fetchFailed = false
        defer { run.isFetching = false }
        let dossier = try? await loadDossier(id: run.part1.id)
        let question = try? await loadCodebaseQuestion(id: run.part2.id)
        run.part1Dossier = dossier.flatMap { testsMissing.contains($0.id) ? nil : $0 }
        run.part2Question = question.flatMap { $0.testsMissing ? nil : $0 }
        run.fetchFailed = run.part1Dossier == nil || run.part2Question == nil
        if let question, sheet.languages.isEmpty { await applyStartLanguages(sheet, question: question) }
    }

    /// Before you start's own rows for the run: the coding language's toolchain, and both parts' tests.
    func assessmentReadiness(_ run: AssessmentRunSheet, language: CodeLanguage) -> SessionReadiness.AssessmentReadiness {
        SessionReadiness.AssessmentReadiness(
            language: language, toolchainFound: toolchains.map { $0.runnable.contains(language) }, testsHere: run.testsHere)
    }

    // MARK: - The run

    /// The sheet's Start: both parts are made now, part 2's session with its assistant and project, and part 1's room opens with its
    /// clock. Nothing is fetched or checked between the parts. A part that can't be made keeps the sheet up with why.
    func beginAssessmentRun(_ setup: SetupModel, clock: any InterviewClock = SystemClock()) async {
        guard let sheet = setup.run, let codebase = setup.codebase, let dossier = sheet.part1Dossier, let question = sheet.part2Question,
              !codebase.isStarting, canStartSomethingNew else { return }
        codebase.isStarting = true
        codebase.failure = nil
        defer { codebase.isStarting = false }
        let part2: CodebaseSession
        do {
            let assistant = try await factories.codebaseAssistant(self, .assessment)
            guard setup === self.setup else { return }
            let language = chosenCodebaseLanguage(for: question, sheet: codebase)
            part2 = try CodebaseSession(question: question, format: .assessment, language: language, runner: runner, assistant: assistant)
        } catch {
            codebase.failure = error.localizedDescription
            return
        }
        settings.interview.language = setup.language
        let run = AssessmentRun(language: setup.language, clock: clock)
        run.part2 = part2
        replaceSetup(with: nil)
        let practice = PracticeModel(
            problem: dossier, language: setup.language, isRandom: true, settings: settings, runner: runner, store: store, assessment: run)
        wireAssessmentRun(run)
        Log.notice("Online assessment started: part 1 on \(dossier.id) (\(setup.language.displayName)), part 2 on \(question.id)", Log.interview)
        showPractice(practice)
        run.begin()
    }

    /// What the run's clock and buttons do through the app: part 1 handed in, part 2 ended.
    private func wireAssessmentRun(_ run: AssessmentRun) {
        run.handInPart1 = { [weak self, weak run] in
            guard let self, let practice = self.practice, practice.assessment === run else { return false }
            await practice.handInAssessmentPart()
            // A failed save leaves the attempt unfinished, with its reason on screen: the room stays.
            guard practice.isFinished else { return false }
            await self.reloadHistory()
            return true
        }
        run.endPart2 = { [weak self, weak run] in
            guard let self, let practice = self.practice, practice.assessment === run else { return false }
            await practice.finish()
            guard self.practice === practice else { return true }
            // A failed save keeps the room open with its reason, so the work isn't lost.
            if practice.savedSessionID == nil, !practice.isFinished { return false }
            self.leavePractice()
            return true
        }
    }

    /// The between card's Start part 2: the app task's room in the Assessment format, its clock starting now.
    func startAssessmentPart2() {
        guard let old = practice, let run = old.assessment, run.stage == .between, let prepared = run.part2 else { return }
        let session: CodebaseSession
        do {
            // Its own time starts now: the session made at Start would count the gap.
            session = try prepared.fresh(in: prepared.language, clock: SystemClock())
        } catch {
            appProblem = "Part 2 couldn't be opened: \(error.localizedDescription)"
            return
        }
        run.part2 = nil
        old.close()
        clearPractice()
        let next = PracticeModel(
            problem: session.question.dossier, language: session.language, isRandom: true, settings: settings, runner: runner, store: store,
            testsMissing: session.question.testsMissing, codebase: session, assessment: run)
        wireCodebaseRoom(next)
        Log.notice("Online assessment: part 2 started on \(session.question.id) (\(session.language.displayName))", Log.interview)
        run.startPart2()
        showPractice(next)
    }

    /// The room's Finish in a run: part 1's asks first (Submit part 1), part 2's is End assessment.
    func finishAssessmentPart(_ practice: PracticeModel) async {
        guard let run = practice.assessment else { return }
        switch run.stage {
        case .part1: run.isConfirmingHandIn = true
        case .part2: await run.endAssessment()
        case .between, .ended: break
        }
    }
}
