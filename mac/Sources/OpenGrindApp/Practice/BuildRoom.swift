import Foundation
import Observation
import OpenGrindCore
import OpenGrindSession

/// What a Practice room holds for a question converted to a blueprint: the format, the project and
/// how far the attempt has got. `PracticeModel+Build.swift` is what moves it, and talks to the editor.
@MainActor @Observable
final class BuildRoom {
    let format: BuildFormat
    let blueprint: BuildBlueprint
    let problem: ProblemDossier
    /// The project on screen, in the current language. Its active file's text can be up to 300 ms behind the page.
    var files: BuildFiles
    var progress: BuildProgress
    /// What the current language started from, to tell the candidate's own work from it.
    var starter: BuildFiles
    /// Classic: how many of `reveals` have been shown.
    var revealed = 0
    /// The dossier the last run used: its signature and tests are the narrowed ones.
    var runDossier: ProblemDossier?
    /// What the last run opened, if anything.
    var lastChange = BuildProgress.Change.none
    /// Whether the last run passed everything it covered, twist or live change included.
    var lastRunPassed = false
    /// Whether a list should step on from this room: the attempt is solved, the last run didn't just open the live change or a
    /// twist stage, which the candidate hasn't seen yet, and it passed. A run that fails on the twist leaves the room open.
    var stepsOnWhenSolved: Bool { progress.countsAsSolved && !progress.hasMoreToOpen && lastChange == .none && lastRunPassed }
    /// Something the strip says in place of a result.
    var notice: String?
    /// A file operation the path rules refused.
    var fileProblem: String?
    /// The solution is open in the problem panel, as a system design room opens it: Brief and Solution tabs, the panel wide.
    var solutionOpen = false
    /// Of the two tabs, the solution is the one on screen.
    var readsSolution = false
    /// The step on screen, from 1, or every step at once.
    var solutionStep = 1
    var showsAllSteps = false
    /// A chapter figure opened over the room.
    var expandedFigure: ExpandedFigure?

    /// This format's solution chapter; empty when the question has no solution yet.
    var chapterParts: [BuildChapter.Part] { blueprint.chapterParts(for: format) }

    var hasSolution: Bool { !chapterParts.isEmpty }

    /// The chapter in the reader's code language among the reference's two (Python when theirs isn't one), read a step at a
    /// time as the question page's Solutions tab reads it.
    func solution(language: CodeLanguage) -> BuildSolution {
        let reference = reference(language: language)
        return BuildSolution(parts: chapterParts, language: BuildChapter.codeLanguage(for: language.rawValue),
                             reference: reference?.files, entry: reference?.entry)
    }

    func solutionSteps(language: CodeLanguage) -> [BuildSolution.Step] { solution(language: language).steps }

    /// One step as a page, or the whole chapter with the reference code at its foot. Written once per language and step.
    func solutionPage(language: CodeLanguage, step: Int?) -> String {
        let solution = solution(language: language)
        let key = "\(solution.language)/\(step.map(String.init) ?? "all")"
        if let page = pages[key] { return page }
        let page = solution.page(step: step)
        pages[key] = page
        return page
    }

    /// The reference project in the language the chapter's code is shown in, and its entry file.
    private func reference(language: CodeLanguage) -> (files: [String: String], entry: String)? {
        let shown = BuildChapter.codeLanguage(for: language.rawValue)
        guard let files = blueprint.reference[shown], !files.isEmpty, let code = CodeLanguage(rawValue: shown) else { return nil }
        return (files, BuildProject.entryFile(for: code, signature: problem.signature))
    }

    @ObservationIgnored private var pages: [String: String] = [:]

    @ObservationIgnored let store: BuildDraftStore?
    @ObservationIgnored var saveTask: Task<Void, Never>?
    @ObservationIgnored var firstUnsavedAt: TimeInterval?
    /// The project, the reveals and the stages as the room opened: a resumed draft left as it was is not work of this sitting.
    @ObservationIgnored private var opened: (files: [String: String], revealed: Int, progress: BuildProgress)?

    init(problem: ProblemDossier, blueprint: BuildBlueprint, format: BuildFormat, language: CodeLanguage, store: BuildDraftStore?, testsMissing: Bool) {
        self.format = format
        self.blueprint = blueprint
        self.problem = problem
        self.store = store
        let entry = BuildProject.entryFile(for: language, signature: problem.signature)
        let draft = store?.load(question: problem.id, format: format, language: language, entry: entry)
        let progress = BuildProgress(blueprint: blueprint, format: format, testsMissing: testsMissing, stage: draft?.state.stage, skipped: draft?.state.skippedStages ?? [])
        self.progress = progress
        let starter = Self.starterFiles(problem: problem, format: format, language: language, scope: progress.scope)
        self.starter = starter
        files = draft?.files ?? starter
        revealed = min(draft?.state.revealed ?? 0, Self.reveals(blueprint).count)
        opened = (files.project.files, revealed, progress)
    }

    /// Something changed since the room opened: a file, a reveal, a stage skipped or reached.
    var isChangedSinceOpening: Bool {
        guard let opened else { return true }
        return Self.differ(files.project.files, opened.files) || revealed != opened.revealed || progress != opened.progress
    }

    /// Further on than a fresh start: a stage passed, skipped or reached.
    var hasProgress: Bool { progress != BuildProgress(blueprint: blueprint, format: format, testsMissing: progress.testsMissing) }

    /// Classic: everything an interviewer would only say when asked, in the order it is drawn out.
    struct Reveal: Equatable, Identifiable {
        var id: String
        /// The candidate's question, or the interviewer's twist.
        var line: String
        /// The interviewer's answer; nil for a twist, which is asked of the candidate.
        var answer: String?
        var listenFor: [String] = []
    }

    /// Requirements a classic round tells without being asked.
    var told: [BuildRequirement] {
        let main = Set(blueprint.mainStages.map(\.id))
        return blueprint.requirements.filter { main.contains($0.stage) && $0.volunteer == true }
    }

    var reveals: [Reveal] { Self.reveals(blueprint) }

    private static func reveals(_ blueprint: BuildBlueprint) -> [Reveal] {
        let main = Set(blueprint.mainStages.map(\.id))
        let asked = blueprint.requirements.filter { main.contains($0.stage) && $0.volunteer != true }.map {
            Reveal(id: "r-\($0.id)", line: $0.ask, answer: $0.answer)
        }
        let twists = blueprint.twists.map { Reveal(id: "t-\($0.id)", line: $0.say, answer: nil, listenFor: $0.listenFor) }
        return asked + twists
    }

    /// The candidate has code of their own here: any file differs from the starter (whitespace at the ends aside).
    var isProjectEdited: Bool { Self.differ(files.project.files, starter.project.files) }

    private static func differ(_ a: [String: String], _ b: [String: String]) -> Bool {
        guard Set(a.keys) == Set(b.keys) else { return true }
        return a.contains { path, text in
            text.trimmingCharacters(in: .whitespacesAndNewlines) != (b[path] ?? "").trimmingCharacters(in: .whitespacesAndNewlines)
        }
    }

    // MARK: Starters

    /// A project starts as just the entry file. A coding format shows the methods reached so far; classic only a place to
    /// sketch, since its methods are shown when the candidate wants to run something.
    static func starterFiles(problem: ProblemDossier, format: BuildFormat, language: CodeLanguage, scope: String?) -> BuildFiles {
        let entry = BuildProject.entryFile(for: language, signature: problem.signature)
        let code = format == .classic
            ? classicNote(language)
            : ProblemCatalog.starterCode(for: problem.forBuildStage(through: scope), language: language)
        return BuildFiles(project: BuildProject(language: language, files: [entry: code], entry: entry))
    }

    static func classicNote(_ language: CodeLanguage) -> String {
        let comment = language == .python ? "#" : "//"
        return "\(comment) Sketch your classes here. Run adds the class the tests call, if you want to try something.\n\n"
    }

    /// The class the tests call, with every main stage's method, for a classic candidate who asks to run.
    func classicClassCode(language: CodeLanguage) -> String {
        ProblemCatalog.starterCode(for: problem.forBuildStage(through: nil), language: language)
    }
}

/// Where an error points: which file, which line.
struct BuildErrorLocation: Equatable {
    var path: String
    var line: Int

    /// "Line 3: …" and "(line 3)" are the entry file; "models/spot.cpp line 3: …" and "(models.py line 3)" name another.
    static func find(in text: String, project: BuildProject) -> BuildErrorLocation? {
        ErrorLines.links(in: text).first.flatMap { at($0, project: project) }
    }

    /// Where a link in an error goes in the project, or nil when the file isn't one of its files.
    static func at(_ link: ErrorLineLink, project: BuildProject) -> BuildErrorLocation? {
        let path = link.path ?? project.entry
        return project.files[path] == nil ? nil : BuildErrorLocation(path: path, line: link.line)
    }

    /// The first place a run's errors point at: the compiler's or the runtime's message, then the first test that raised.
    static func find(in result: RunResult, project: BuildProject) -> BuildErrorLocation? {
        if let message = result.message, let found = find(in: message, project: project) { return found }
        for failed in result.cases where failed.ranAndFailed {
            if let error = failed.error, let found = find(in: error, project: project) { return found }
        }
        return nil
    }
}

/// One stage in the results strip.
struct BuildStageRow: Equatable, Identifiable {
    var id: String
    /// 1-based, among all stages.
    var number: Int
    var title: String
    var ticks: [Bool]
    var passed: Int { ticks.filter { $0 }.count }
}

extension BuildRoom {
    /// The last run by stage: what the strip ticks.
    func stageRows(of result: RunResult) -> [BuildStageRow] {
        guard let dossier = runDossier else { return [] }
        let stageOfTest = Dictionary(dossier.tests.compactMap { test in test.stage.map { (test.id, $0) } }, uniquingKeysWith: { first, _ in first })
        return blueprint.stages.enumerated().compactMap { index, stage in
            let ticks = result.testedCases.filter { stageOfTest[$0.testID] == stage.id }.map(\.passed)
            return ticks.isEmpty ? nil : BuildStageRow(id: stage.id, number: index + 1, title: stage.title, ticks: ticks)
        }
    }

    /// What the last run opened, in words for the strip.
    var openedLine: String? {
        switch lastChange {
        case .none: return nil
        case .opened(let next):
            return blueprint.stages.first { $0.id == next }.map { "\($0.title) is open." }
        case .liveChangeOpened: return "The live change is open."
        }
    }

    /// A passing run with nothing left to open, in words for the strip: the last stage is done too.
    var finishedLine: String? {
        guard format.testsJudge, lastRunPassed, lastChange == .none, !progress.hasMoreToOpen else { return nil }
        if progress.countsAsSolved { return "Every stage passed." }
        if !progress.skipped.isEmpty { return "The last stage passed, with a stage skipped." }
        return nil
    }

    /// The statement panel's page: the blueprint as this format presents it.
    func statement(language: CodeLanguage) -> StatementContent {
        switch format {
        case .classic: StatementContent(markdown: blueprint.scenario.opener)
        case .machineCoding: BuildBrief.machineCoding(self, language: language)
        case .implementation: BuildBrief.implementation(self, language: language)
        }
    }

    /// The methods the current stage adds, ready to paste, when it adds any to a project already started.
    func newMethodStubs(language: CodeLanguage) -> String? {
        guard let stage = progress.currentStage else { return nil }
        // The first stage's methods are in the starter already.
        if stage.id == blueprint.stages.first?.id, format == .implementation { return nil }
        let names = BuildBrief.methods(of: stage.id, in: problem).map(\.name)
        guard !names.isEmpty else { return nil }
        return ProblemCatalog.methodStubs(for: problem, methods: names, language: language)
    }
}

/// The blueprint as Markdown for the statement panel. Nothing beyond the stages reached is written, so nothing can leak.
@MainActor
enum BuildBrief {
    static func methods(of stage: String, in problem: ProblemDossier) -> [DesignSignature.Method] {
        guard case .design(let design) = problem.signature, let build = problem.build else { return [] }
        return design.methods.filter { build.methodStages[$0.name] == stage }
    }

    /// The name as this language calls it: the signature's names are snake_case, and only Python keeps them.
    static func methodName(_ name: String, language: CodeLanguage) -> String {
        guard language != .python else { return name }
        let parts = name.split(separator: "_")
        guard let first = parts.first else { return name }
        return String(first) + parts.dropFirst().map { $0.prefix(1).uppercased() + $0.dropFirst() }.joined()
    }

    private static func requirements(of stage: String, in blueprint: BuildBlueprint) -> String {
        blueprint.requirements.filter { $0.stage == stage }.map { "- \($0.text)" }.joined(separator: "\n")
    }

    private static func methodList(of stage: String, room: BuildRoom, language: CodeLanguage) -> String {
        methods(of: stage, in: room.problem).map { method in
            let params = method.params.map { methodName($0.name, language: language) }.joined(separator: ", ")
            let about = room.blueprint.methodNotes[method.name].map { " \($0)" } ?? ""
            return "- `\(methodName(method.name, language: language))(\(params))`\(about)"
        }.joined(separator: "\n")
    }

    private static func section(_ title: String, _ body: String) -> String? {
        body.isEmpty ? nil : "### \(title)\n\n\(body)"
    }

    private static func stageBlock(_ stage: BuildStage, room: BuildRoom, language: CodeLanguage) -> [String] {
        [stage.goal, section("Requirements", requirements(of: stage.id, in: room.blueprint)), section("Methods", methodList(of: stage.id, room: room, language: language))]
            .compactMap { $0 }
    }

    static func implementation(_ room: BuildRoom, language: CodeLanguage) -> StatementContent {
        guard let stage = room.progress.currentStage else { return StatementContent(markdown: room.blueprint.scenario.brief) }
        var parts = [room.blueprint.scenario.brief]
        if let twist = room.blueprint.twists.first(where: { $0.stage == stage.id }) { parts.append("> \(twist.say)") }
        parts += ["## \(stage.title)"] + stageBlock(stage, room: room, language: language)
        if let stubs = room.newMethodStubs(language: language) { parts.append("### Add to your class\n\n```\n\(stubs)```") }
        for earlier in room.progress.reached.dropLast().reversed() {
            parts += ["## Earlier: \(earlier.title)"] + stageBlock(earlier, room: room, language: language)
        }
        let narrowed = room.problem.forBuildStage(through: stage.id)
        return StatementContent(markdown: parts.joined(separator: "\n\n"), examples: narrowed.examples)
    }

    static func machineCoding(_ room: BuildRoom, language: CodeLanguage) -> StatementContent {
        var parts = [room.blueprint.scenario.brief]
        if room.progress.isLiveChangeOpen, let stage = room.progress.currentStage, let twist = room.blueprint.liveChange {
            parts += ["## Live change", "> \(twist.say)"] + stageBlock(stage, room: room, language: language).dropFirst()
            if let stubs = room.newMethodStubs(language: language) { parts.append("### Add to your class\n\n```\n\(stubs)```") }
        }
        for stage in room.blueprint.mainStages {
            parts += ["## \(stage.title)"] + stageBlock(stage, room: room, language: language)
        }
        let narrowed = room.problem.forBuildStage(through: room.progress.scope)
        return StatementContent(markdown: parts.joined(separator: "\n\n"), examples: narrowed.examples)
    }
}
