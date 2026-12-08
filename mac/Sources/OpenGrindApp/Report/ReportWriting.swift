import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession

extension AppModel {
    /// Deletes a saved session from disk.
    /// An attempt's help sessions go with it: they have no row of their own, so left behind they would stay hidden,
    /// still counted, and still seed the next help's `earlier`.
    func deleteSession(_ id: String) {
        let helpIDs = history.first { $0.id == id }?.practice?.helpSessions ?? []
        do {
            try store.delete(id: id)
        } catch {
            // It is still on disk: the page stays open and the trail keeps it.
            appProblem = "The session couldn't be deleted: \(error.localizedDescription)"
            return
        }
        for helpID in helpIDs {
            do {
                try store.delete(id: helpID)
            } catch SessionStoreError.notFound(_) {
                continue
            } catch {
                Log.error("A help session of the deleted attempt couldn't be deleted: \(error.localizedDescription)", Log.interview)
                appProblem = "The session was deleted, but its help session couldn't be: \(error.localizedDescription)"
            }
        }
        forgetReport(id)
        if historyPath.contains(id) { back() }
        historyPath.removeAll { $0 == id }
        Task { await reloadHistory() }
    }

    /// Writes the report for a saved session that has none, with the report model in today's
    /// settings (`SessionStore.writeReport`: the call is added to the saved cost before its
    /// answer is read, so a billed report that can't be read is still counted).
    ///
    /// A Learn session gets its summary instead, from the same model (`SessionStore.writeSummary`).
    func writeReport(sessionID: String) async throws {
        // On the plan the report model is the plan's too, asked for now.
        let settings = try await sessionSettings(from: self.settings, forReport: true)
        let generator = try settings.reportGenerator()
        let store = store
        let saved = try await Task.detached { try store.load(id: sessionID) }.value
        let learn = saved.entry.isLearn
        let model: any ChatModel
        if options.demo {
            guard let input = saved.reportInput else { throw SessionError.noReportInput }
            model = DemoInterview.models(for: input.config.dossier, language: input.config.language, learn: learn).report
        } else {
            do {
                model = try ChatModelFactory(settings: settings, keys: keys, plan: planAccess).makeModel(for: .report)
            } catch ChatModelFactoryError.missingAPIKey(let account) where offersPlan {
                throw PlanSessionError(SessionBlocker.missingAPIKey(account).message(offersPlan: true))
            }
        }
        if learn {
            _ = try await store.writeSummary(id: sessionID, generator: generator, model: model, choice: settings.models.report)
        } else {
            _ = try await store.writeReport(id: sessionID, generator: generator, model: model, choice: settings.models.report)
        }
    }

    // MARK: - From a Learn session to the other kinds

    /// "Practise this" from a Learn session's summary: the start sheet with Practice chosen, in `language`, and the room opens
    /// from its starter code: retrieval from your own memory is the point, so nothing from the Learn session carries over
    ///. One Return on the sheet.
    func practiseNow(problemID: String, language: CodeLanguage) {
        guard practice == nil, interview.map({ $0.result != nil }) ?? true, let entry = entry(problemID) else { return }
        leaveRoomQuietly()
        showStartSheet(for: entry, kind: .practice, prefill: StartPrefill(kind: .practice, language: language))
    }

    /// "Interview on this": the start sheet with Interview chosen. Not started at once: an interview prepares speech, keys and
    /// models first, and the sheet is where that shows.
    func interviewOn(problemID: String) {
        guard practice == nil, interview.map({ $0.result != nil }) ?? true, let entry = entry(problemID) else { return }
        leaveRoomQuietly()
        showStartSheet(for: entry, kind: .interview)
    }
}
