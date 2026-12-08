import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindSession

/// A Codebase question's Interview, and the review a With AI practice asks for at Finish.
extension AppModel {
    // MARK: - Starting

    /// What an Interview still needs before Start: the plan or a key for the interviewer and the report,
    /// the assistant's too with AI, and the voice for a spoken round.
    func codebaseInterviewReadiness(format: CodebaseFormat, mode: IOMode, voice: VoiceSettings? = nil) -> SessionReadiness {
        let interviewer = chatReadiness(speaksWithTeacher: false)
        var assistant = SessionReadiness.Chat.ready
        if format.withAI, interviewer == .ready, !options.demo {
            if usesPlan {
                if plan?.roles.map(\.hasAssistant) == false { assistant = .planNoAssistant }
            } else {
                assistant = assistantKeyReadiness(format: format)
            }
        }
        return sessionReadiness(kind: .interview, mode: mode, voice: voice, chat: interviewer == .ready ? assistant : interviewer)
    }

    /// The sheet's Start on an Interview: the question with what it holds back, the interviewer prepared and started, the assistant
    /// for a With AI format, then the room. A failure keeps the sheet up with why.
    func startCodebaseInterviewFromSheet(_ sheet: CodebaseStartModel) {
        guard codebaseStart === sheet, !sheet.isStarting, practiceOpening == nil, canStartSomethingNew else { return }
        sheet.isStarting = true
        sheet.failure = nil
        practiceOpening = sheet.entry.id
        Task { [self] in
            defer { practiceOpening = nil }
            do {
                try await enterCodebaseInterview(sheet)
            } catch {
                Log.error("Codebase interview on \(sheet.entry.id) didn't start: \(error.localizedDescription)", Log.interview)
                if codebaseStart === sheet {
                    sheet.failure = error.localizedDescription
                    sheet.isStarting = false
                }
            }
        }
    }

    private func enterCodebaseInterview(_ sheet: CodebaseStartModel) async throws {
        let id = sheet.entry.id
        let format = sheet.format
        let question = try await loadCodebaseQuestion(id: id)
        let held = try await codebaseHeldBackLoader(id: id)()
        let language = chosenCodebaseLanguage(for: question, sheet: sheet)
        guard let dossier = question.interviewDossier(format: format, heldBack: held, language: language) else {
            throw PlanSessionError("This question has no interviewer's notes for \(format.title) yet.")
        }
        let assistant = format.withAI ? try await factories.codebaseAssistant(self, format) : nil
        settleChoice()
        var settings = try await sessionSettings(from: self.settings)
        settings.voice = self.settings.voice
        var setup = InterviewSetup(
            problem: dossier, language: language, durationMinutes: SessionStore.codebaseMinutes, strictness: settings.interview.strictness,
            mode: sheet.mode, interviewerName: settings.interview.interviewerName, candidateName: settings.interview.candidateName, kind: .interview)
        setup.board = nil
        // The room's own session runs the tests and keeps the record: the interview saves nothing and runs nothing itself.
        var services = services(for: setup)
        services.store = nil
        services.runner = nil
        let interview = InterviewSession(setup: setup, settings: settings, services: services)
        await interview.setReportAtEnd(false)
        await interview.prepare()
        let state = await interview.state
        if case .blocked(let blocker) = state.status { throw PlanSessionError(blocker.message) }
        guard codebaseStart === sheet else { await interview.cancel(); return }
        try await interview.start()
        let session = try CodebaseSession(question: question, format: format, language: language, runner: runner, assistant: assistant)
        if sheet.model == .strong, session.rights?.strongOnRequest == true { try? session.choose(.strong) }
        let link = CodebaseInterviewLink(interview: interview, codebase: session)
        replaceSetup(with: nil)
        if !sheet.isRandom { standOnCodebaseQuestion(id) }
        let practice = codebasePractice(session, interview: link, isRandom: sheet.isRandom)
        // The round opens on its plan; its clock runs while the card is up.
        practice.codebase?.showsKickoff = true
        Log.notice("Codebase interview started on \(id) (\(format.rawValue), \(language.displayName), \(sheet.mode))", Log.interview)
        showPractice(practice)
    }

    // MARK: - The report and the review

    /// Writes a Codebase attempt's report (an Interview) or review (a With AI practice, when asked for), saves it beside the
    /// attempt, and returns it. One call on the report's model, through `factories`.
    func writeCodebaseReport(sessionID: String, kind: CodebaseReportKind) async throws -> CodebaseReport {
        guard !codebaseReportsWriting.contains(sessionID) else { throw PlanSessionError("This report is already being written.") }
        codebaseReportsWriting.insert(sessionID)
        defer { codebaseReportsWriting.remove(sessionID) }
        let store = store
        let saved = try await Task.detached { try store.load(id: sessionID) }.value
        let directory = saved.directory
        guard let attempt = directory.readCodebase() else { throw PlanSessionError("The attempt's work log is missing.") }
        let question = try await loadCodebaseQuestion(id: attempt.question)
        let held = try await codebaseHeldBackLoader(id: attempt.question)()
        let input = CodebaseReportInput(kind: kind, question: question, format: attempt.format, heldBack: held, attempt: attempt)
        let (model, choice) = try await factories.codebaseReportModel(self)
        let writer = CodebaseReportWriter(model: choice.model, effort: choice.effort)
        let (report, _) = try await writer.generate(input, using: model)
        try directory.writeCodebaseReport(report)
        Log.notice("Codebase \(kind.rawValue) written for \(sessionID)", Log.interview)
        return report
    }

    /// The report's model, from the plan or the person's own key, as an Interview's report is made.
    func makeCodebaseReportModel() async throws -> (any ChatModel, RoleModel) {
        if options.demo { throw PlanSessionError("The demo writes no report.") }
        let settings = try await sessionSettings(from: self.settings, forReport: true)
        let model = try ChatModelFactory(settings: settings, keys: keys, plan: planAccess).makeModel(for: .report)
        return (model, settings.models.report)
    }
}
