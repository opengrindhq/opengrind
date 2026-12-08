import Foundation
import Observation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindLLM
import OpenGrindRunner
import OpenGrindSession

/// A Codebase question's part of the start sheet: the format, Fast or Strong where it allows a choice, and
/// the project's languages. The sheet's `SetupModel` owns it and sets its kind and talk mode as Start is pressed.
@MainActor @Observable
final class CodebaseStartModel: Identifiable {
    let id = UUID()
    let entry: CatalogEntry
    var format: CodebaseFormat
    /// Practice, or an Interview.
    var kind: SessionKind
    var model: CodebaseAssistantModel = .fast
    /// The languages the project comes in, once the question is read. The sheet's Language row shows only for two or more.
    var languages: [CodeLanguage] = []
    /// The language picked: nil until the question is read, then the one last chosen when the project has it.
    var language: CodeLanguage?
    /// The language an "again" asks for, picked once the project is read if it comes in it.
    var preferredLanguage: CodeLanguage?
    /// An app task's frameworks, once the question is read; empty for a project. The sheet's Framework row offers them in place of
    /// languages, and the one picked is the one whose code is `language`.
    var frameworks: [CodebaseFramework] = []
    /// The question's phases, once it is read: the format tiles say what each format runs.
    var phases: [CodebasePhase] = []
    /// The framework picked, for an app task.
    var framework: CodebaseFramework? { frameworks.first { $0.language == language } }
    /// The picked framework's packages and runtime on this Mac, for Before you start; nil until known, and for a project.
    var frameworkState: SessionReadiness.Framework?
    /// An app task, known from its topic before the question is read.
    var isApp: Bool { !frameworks.isEmpty || entry.topics.first?.hasPrefix("apps/") == true }
    /// Start waits while an app task's framework is still being looked at: before the question is read, and after a new pick.
    var waitsForFramework: Bool { isApp && frameworkState == nil }
    /// A random interview's pick: its room keeps the question unnamed and puts no page under it, as every random room does.
    var isRandom = false
    /// An Interview's way of talking: typed, or aloud.
    var mode: IOMode = .text
    var isStarting = false
    var failure: String?
    /// The practice kept on this question, unfinished: the sheet offers Resume practice beside starting fresh. Nil when there is none.
    var kept: CodebaseKept?
    /// Start was pressed over a kept practice: the sheet asks before it is thrown away.
    var asksToDiscard = false

    init(entry: CatalogEntry, format: CodebaseFormat, kind: SessionKind = .practice) {
        self.entry = entry
        self.format = format
        self.kind = kind
    }
}

extension AppModel {
    // MARK: - Formats

    /// The format a Codebase question opens on: the one picked on its page, else the first it offers. With AI formats come first,
    /// since those are what is new.
    func codebaseFormat(forQuestion id: String, offered: [CodebaseFormat]) -> CodebaseFormat? {
        if let picked = codebaseFormatChoice[id], offered.contains(picked) { return picked }
        return offered.first
    }

    // MARK: - Loading

    /// The question as the room may read it, with its hidden tests: from a built catalog folder first, else the catalog's page
    /// with its hidden tests, fetched once and kept (as `loadDossier`). Offline without them, a Run has the examples only. A tour
    /// reads the page's own copy (`fetch: false`), as it does for every other room.
    func loadCodebaseQuestion(id: String, fetch: Bool = true) async throws -> CodebaseQuestion {
        let library = paths.problemLibrary()
        if let local = try? await Task.detached(operation: { try library.codebaseQuestion(id: id) }).value { return local }
        guard let repo, let entry = entry(id) else { throw ProblemLibraryError.notFound(id: id) }
        var tests: Data?
        if fetch, entry.hasCodeJudge, let file = repo.testsFile(id: id), let cache = testsCache {
            do {
                tests = try await cache.tests(hash: file.hash, shardBase: shardBase, protecting: [file.hash])
                testsMissing.remove(id)
            } catch {
                testsMissing.insert(id)
                Log.error("Hidden tests for \(id): \(error.localizedDescription)")
            }
        }
        return try await Task.detached { try repo.codebaseQuestion(id: id, hiddenTests: tests) }.value
    }

    /// Loads what a Codebase question holds back, when the code that needs it asks: On your own's explain keys in the room, the
    /// chapter behind the page's Show solution. Never the assistant.
    func codebaseHeldBackLoader(id: String) -> @Sendable () async throws -> CodebaseHeldBack {
        let library = paths.problemLibrary()
        let repo = repo
        let cache = testsCache
        let base = shardBase
        return {
            if let local = try? library.codebaseHeldBack(id: id) { return local }
            guard let repo, let cache, let file = repo.heldFile(id: id) else { throw ProblemLibraryError.notFound(id: id) }
            return try CodebasePage.heldBack(try await cache.tests(hash: file.hash, shardBase: base, protecting: [file.hash]))
        }
    }

    // MARK: - Starting

    /// The start sheet's Codebase part while the sheet is up for a Codebase question.
    var codebaseStart: CodebaseStartModel? { setup?.codebase }

    /// The sheet's Start: the room, with the assistant built for it now. A model that can't be built keeps the sheet up with why.
    func startCodebaseFromSheet(_ sheet: CodebaseStartModel) {
        guard codebaseStart === sheet, !sheet.isStarting else { return }
        sheet.isStarting = true
        sheet.failure = nil
        openCodebaseRoom(on: sheet.entry.id, format: sheet.format, model: sheet.model, sheet: sheet)
    }

    /// The language a Codebase room opens in: the last one chosen for a Codebase room when the project has it, else the last one
    /// used anywhere, else the project's first.
    func codebaseLanguage(for question: CodebaseQuestion) -> CodeLanguage {
        for preferred in [settings.interview.codebaseLanguage, settings.interview.language] {
            if let preferred, question.languages.contains(preferred) { return preferred }
        }
        return question.languages.first ?? .python
    }

    /// The language an app task's room opens in: its framework's, the last framework chosen when the task comes in it, else the
    /// task's first.
    func codebaseFrameworkLanguage(for question: CodebaseQuestion) -> CodeLanguage {
        let remembered = question.frameworks.first { $0.id == settings.interview.codebaseFramework }
        return (remembered ?? question.frameworks.first)?.language ?? codebaseLanguage(for: question)
    }

    /// Reads the sheet's question for the languages it comes in, and sets the Language row to the last choice. An app task's
    /// Framework row is set to the last framework chosen, and Before you start learns where its packages stand. A question that
    /// can't be read leaves the row out; Start reports the same failure.
    func loadStartLanguages(_ sheet: CodebaseStartModel) async {
        if sheet.kept == nil { sheet.kept = await keptCodebase(for: sheet.entry.id) }
        guard sheet.languages.isEmpty, let question = try? await loadCodebaseQuestion(id: sheet.entry.id) else { return }
        await applyStartLanguages(sheet, question: question)
    }

    /// The sheet's rows from a question already read: its languages or frameworks, and where the picked framework stands.
    func applyStartLanguages(_ sheet: CodebaseStartModel, question: CodebaseQuestion) async {
        sheet.languages = question.languages
        sheet.frameworks = question.frameworks
        sheet.phases = question.phases
        if let wanted = sheet.preferredLanguage, question.languages.contains(wanted) {
            sheet.language = wanted
        } else {
            sheet.language = question.isApp ? codebaseFrameworkLanguage(for: question) : codebaseLanguage(for: question)
        }
        await refreshFramework(sheet)
    }

    /// The Framework row's pick.
    func chooseFramework(_ framework: CodebaseFramework, on sheet: CodebaseStartModel) {
        sheet.language = framework.language
        sheet.frameworkState = nil
        Task { await refreshFramework(sheet) }
    }

    /// Where the sheet's framework stands on this Mac: its runtime, and its packages. A download already going is followed.
    func refreshFramework(_ sheet: CodebaseStartModel) async {
        guard let framework = sheet.framework, let stack = Stacks.named(framework.id) else { return }
        let runtime = await runner.runtimeProblem(for: stack)
        let packages = await PackageStore.shared.state(of: stack)
        guard sheet.framework?.id == framework.id else { return }
        sheet.frameworkState = SessionReadiness.Framework(name: stack.name, packages: Self.packages(packages), runtime: runtime)
        if case .downloading = packages { downloadFrameworkPackages(sheet) }
    }

    /// Before you start's Download: the framework's packages, once, with the row following the bytes. It keeps going if the sheet
    /// closes; a sheet opened later follows it.
    func downloadFrameworkPackages(_ sheet: CodebaseStartModel) {
        guard let framework = sheet.framework, let stack = Stacks.named(framework.id) else { return }
        let name = stack.name
        let runtime = sheet.frameworkState?.runtime
        let show: @Sendable (PackageState) -> Void = { [weak sheet] state in
            Task { @MainActor in
                guard let sheet, sheet.framework?.id == framework.id else { return }
                sheet.frameworkState = SessionReadiness.Framework(name: name, packages: AppModel.packages(state), runtime: runtime)
            }
        }
        if sheet.frameworkState?.packages == .ready { return }
        show(.downloading(received: 0, total: stack.totalBytes))
        Task.detached { _ = try? await PackageStore.shared.provide(stack, progress: show) }
    }

    nonisolated static func packages(_ state: PackageState) -> SessionReadiness.Framework.Packages {
        switch state {
        case .ready: .ready
        case .missing(let bytes): .missing(bytes: bytes)
        case .downloading(let received, let total): .downloading(received: received, total: total)
        case .failed(let why): .failed(why)
        }
    }

    /// The language a started room opens in: the sheet's pick when the project has it, else `codebaseLanguage(for:)`. A pick is
    /// remembered for the next Codebase room: an app task's as its framework.
    func chosenCodebaseLanguage(for question: CodebaseQuestion, sheet: CodebaseStartModel?) -> CodeLanguage {
        guard let pick = sheet?.language, question.languages.contains(pick) else {
            return question.isApp ? codebaseFrameworkLanguage(for: question) : codebaseLanguage(for: question)
        }
        if let framework = question.frameworks.first(where: { $0.language == pick }) {
            settings.interview.codebaseFramework = framework.id
        } else {
            settings.interview.codebaseLanguage = pick
        }
        return pick
    }

    /// Reads the question, builds the assistant for a With AI format (and only then), and opens the room on the question's page.
    func openCodebaseRoom(on id: String, format: CodebaseFormat, model: CodebaseAssistantModel, sheet: CodebaseStartModel? = nil) {
        guard practiceOpening == nil, canStartSomethingNew else { return }
        practiceOpening = id
        Task { [self] in
            defer { practiceOpening = nil }
            do {
                let question = try await loadCodebaseQuestion(id: id)
                try await enterCodebase(question, format: format, model: model, sheet: sheet)
            } catch {
                Log.error("Codebase room on \(id) didn't open: \(error.localizedDescription)", Log.interview)
                if let sheet, codebaseStart === sheet {
                    sheet.failure = error.localizedDescription
                    sheet.isStarting = false
                } else {
                    appProblem = "The question couldn't be opened: \(error.localizedDescription)"
                }
            }
        }
    }

    /// The room on a question already read. The assistant is built here and only for a With AI format, through `factories`,
    /// so a test can see that On your own never asks for one.
    /// `kept`: a practice kept to resume, opened again as it was left, in its own format and language.
    func enterCodebase(
        _ question: CodebaseQuestion, format: CodebaseFormat, model: CodebaseAssistantModel, sheet: CodebaseStartModel? = nil, kept: CodebaseKept? = nil
    ) async throws {
        let id = question.id
        let format = kept?.format ?? format
        let assistant = format.withAI ? try await factories.codebaseAssistant(self, format) : nil
        guard canStartSomethingNew, sheet == nil || codebaseStart === sheet else { return }
        let language = kept?.language ?? chosenCodebaseLanguage(for: question, sheet: sheet)
        let session = try CodebaseSession(
            question: question, format: format, language: language, runner: runner, assistant: assistant,
            heldBack: format == .onYourOwn ? codebaseHeldBackLoader(id: id) : nil)
        if let kept {
            try session.resume(from: kept.attempt, gatePassed: kept.resume.gatePassed, revealedKeys: kept.resume.revealedKeys)
        } else if model == .strong, session.rights?.strongOnRequest == true {
            try? session.choose(.strong)
        }
        if sheet != nil { replaceSetup(with: nil) }
        if sheet?.isRandom != true { standOnCodebaseQuestion(id) }
        let practice = codebasePractice(session, isRandom: sheet?.isRandom == true, kept: kept)
        // A fresh room opens on its plan (`CodebaseKickoffView`); a resumed one where it was left.
        practice.codebase?.showsKickoff = kept == nil
        Log.notice("Codebase practice \(kept == nil ? "started" : "resumed") on \(id) (\(format.rawValue), \(language.displayName))", Log.interview)
        wireCodebaseRoom(practice)
        showPractice(practice)
        if format == .onYourOwn { loadCodebaseHelpRound(for: practice, question: question, language: language) }
    }

    /// The Practice model of a Codebase room, for a practice, a start over and an Interview alike. Its problem is the session's own
    /// question, filled in for the room's language, never the question as given: the record it saves carries that statement.
    func codebasePractice(_ session: CodebaseSession, interview: CodebaseInterviewLink? = nil, isRandom: Bool = false, kept: CodebaseKept? = nil) -> PracticeModel {
        let practice = PracticeModel(
            problem: session.question.dossier, language: session.language, isRandom: isRandom, settings: settings, runner: runner, store: store,
            testsMissing: session.question.testsMissing, codebase: session, interview: interview, kept: kept)
        practice.keepPause = codebaseKeepPause
        return practice
    }

    /// Lets a Codebase room start over in another language through the app (`restartCodebase(_:in:)`).
    func wireCodebaseRoom(_ practice: PracticeModel) {
        practice.restartCodebase = { [weak self, weak practice] language in
            guard let self, let practice else { return false }
            return await self.restartCodebase(practice, in: language)
        }
    }

    /// The room's language menu (dated note): a fresh attempt at the same question in `language`, in the same format
    /// and with the same assistant and model (reused, never built again). Work done so far is kept to resume as Back keeps it, so
    /// nothing is lost and nothing is judged; with none, the old room just goes. Returns false when the room stays open: the keep
    /// failed, or the project doesn't come in `language`.
    func restartCodebase(_ old: PracticeModel, in language: CodeLanguage) async -> Bool {
        guard practice === old, let room = old.codebase, old.codebaseInterview == nil, !old.codebaseHelpLive, !old.isFinished,
              !holdsRoomActions else { return false }
        let session: CodebaseSession
        do { session = try room.session.fresh(in: language) } catch {
            appProblem = "The question couldn't be opened in \(language.displayName): \(error.localizedDescription)"
            return false
        }
        await old.syncCodebaseFromPage()
        guard practice === old else { return false }
        // The same keep Back makes; a failed one keeps the room open with its reason. Nothing to keep keeps nothing.
        guard await old.flushCodebaseKeep(), practice === old else { return false }
        let question = room.session.original
        old.close()
        clearPractice()
        settings.interview.codebaseLanguage = language
        let next = codebasePractice(session)
        Log.notice("Codebase practice on \(question.id) started over in \(language.displayName)", Log.interview)
        wireCodebaseRoom(next)
        showPractice(next)
        if session.format == .onYourOwn { loadCodebaseHelpRound(for: next, question: question, language: language) }
        Task { await reloadHistory() }
        return true
    }

    /// On your own offers Ask Sam once the teacher has what it works from: the dossier, the bugs and the chapter,
    /// from what the room holds back. Read from the catalog only, never a model; a question without a dossier offers no help.
    func loadCodebaseHelpRound(for practice: PracticeModel, question: CodebaseQuestion, language: CodeLanguage) {
        let load = codebaseHeldBackLoader(id: question.id)
        Task { [weak practice] in
            guard let held = try? await load() else { return }
            practice?.codebase?.helpRound = question.interviewDossier(format: .onYourOwn, heldBack: held, language: language)
        }
    }

    /// Puts the question's page under the room, as Practice from a list does.
    func standOnCodebaseQuestion(_ id: String) {
        guard path.last != .question(id) else { return }
        let here = place
        if [.settings, .history, .share].contains(section) {
            navigate(to: LibraryPlace(section: .explore, path: [.question(id)]))
        } else {
            navigate(to: LibraryPlace(section: section, path: path + [.question(id)]))
        }
        roomStartedFrom = here
    }

    /// The assistant's models: the plan's or the person's own, and in a demo run a scripted stand-in that reaches nothing.
    func makeCodebaseAssistant(for format: CodebaseFormat) async throws -> CodebaseAssistantModels? {
        guard format.withAI else { return nil }
        if options.demo { return Self.demoAssistant(for: format, pacing: demoAssistantPacing) }
        if usesPlan, plan?.roles.map(\.hasAssistant) == false {
            throw PlanSessionError("The plan has no assistant yet. Use your own key, or practise On your own.")
        }
        let settings = try await sessionSettings(from: self.settings)
        do {
            return try ChatModelFactory(settings: settings, keys: keys, plan: planAccess).makeCodebaseAssistant(for: format)
        } catch ChatModelFactoryError.missingAPIKey(let account) where offersPlan {
            throw PlanSessionError(SessionBlocker.missingAPIKey(account).message(offersPlan: true))
        }
    }

    /// A demo's assistant: scripted, reads nothing and is never a provider (`CodebaseDemoAssistant`).
    static func demoAssistant(for format: CodebaseFormat, pacing: ScriptedChatModel.Pacing = .realistic) -> CodebaseAssistantModels {
        CodebaseDemoAssistant.make(for: format, pacing: pacing)
    }

    // MARK: - Readiness

    /// What a With AI room still needs before Start: the plan with an assistant, or the person's own key for the assistant (and
    /// the thinker's, for Strong). On your own needs nothing. Asks no server and reads no key, as `sessionReadiness` doesn't.
    func codebaseReadiness(format: CodebaseFormat) -> SessionReadiness {
        var chat = SessionReadiness.Chat.ready
        if format.withAI, !options.demo {
            if usesPlan {
                chat = chatReadiness(speaksWithTeacher: false)
                if chat == .ready, plan?.roles.map(\.hasAssistant) == false { chat = .planNoAssistant }
            } else {
                chat = assistantKeyReadiness(format: format)
            }
        }
        return SessionReadiness(.init(
            kind: .interview, mode: .text, chat: chat, recognition: settings.recognition, voice: settings.voice, downloaded: [],
            appleInstalled: false, microphone: .authorized, download: .idle, speaksWithTeacher: false, offersPlan: offersPlan,
            usedUpTitle: PlanWords.usedUpTitle(plan), usedUpReason: PlanChoiceSheet.make(.usedUp, plan: plan).message,
            planProblem: planFailure?.line, speaker: "assistant"))
    }

    /// Whether the assistant's models could be built from the person's own keys and servers, with the keys only seen.
    func assistantKeyReadiness(format: CodebaseFormat) -> SessionReadiness.Chat {
        var roles: [ModelRole] = [.assistant]
        if format.assistant?.strongOnRequest == true { roles.append(.thinker) }
        var seen: [APIKeyAccount: String] = [:]
        for role in roles {
            guard let account = settings.models[role].provider.keyAccount else { continue }
            let controller = keyController(account)
            if case .rejected = controller.status, account.provider.requiresKey { return .rejectedKey(account) }
            if controller.isKeyStored { seen[account] = "stand-in" }
        }
        let standIn = APIKeyStore(backend: InMemorySecretBackend(seen), environment: [:])
        do {
            _ = try ChatModelFactory(settings: settings, keys: standIn).makeCodebaseAssistant(for: format)
            return .ready
        } catch ChatModelFactoryError.missingAPIKey(let account) {
            return .missingKey(account)
        } catch {
            return .settings(error.localizedDescription)
        }
    }

    /// The plan's line under Start, only when the plan says what a With AI practice uses.
    func codebasePlanNote() -> String? {
        guard usesPlan, !options.demo, planStartCheck == .ready, plan?.estimates?.assisted != nil else { return nil }
        return "This session runs on your OpenGrind plan." + (PlanUse.startNote(.assisted, plan: plan).map { " \($0)" } ?? "")
    }
}
