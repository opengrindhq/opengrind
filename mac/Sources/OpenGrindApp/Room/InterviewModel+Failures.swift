import Foundation
import OpenGrindCore
import OpenGrindSession

/// What the room keeps about model failures beyond the engine's snapshot.
struct RoomFailureState {
    /// The models this interview uses now: the settings' at the start, then what Switch model
    /// picked (the session holds the same; this copy is for the pickers' ticks).
    var models: ModelSettings
    var isRetryingTalker = false
    var isRetryingThinker = false
    var isSwitching = false
    /// A switch that couldn't be made (no key for the new provider, say).
    var problem: String?
    /// The thinker failure whose banner was hidden; a new failure shows again.
    var hiddenThinkerFailure: ModelFailure?
}

/// The room's side of a failed model: the paused interview's Retry, Switch model and End, the
/// stopped analysis's banner, and the report's Switch model. Every switch is the person's
/// choice; nothing here picks a model by itself.
extension InterviewModel {
    /// The role whose model speaks here: the talker, or Learn's teacher (`ModelRole.voice(for:)`).
    var voiceRole: ModelRole { setup.speaksWithTeacher ? .teacher : ModelRole.voice(for: setup.purpose) }

    /// Some role of this session runs on the plan: its cost isn't shown, since the plan's use is a percentage and nothing else.
    var runsOnPlan: Bool { ModelRole.allCases.contains { failures.models[$0].plan != nil } }

    /// The interviewer's model failed and the interview is paused for it.
    var talkerFailure: ModelFailure? {
        guard isLive else { return nil }
        return snapshot.talkerFailure
    }

    /// The analysis stopped on a failure, unless its banner was hidden.
    var thinkerFailure: ModelFailure? {
        guard isLive, let failure = snapshot.thinkerFailure, failure != failures.hiddenThinkerFailure else { return nil }
        return failure
    }

    func retryTalker() {
        guard talkerFailure != nil, !failures.isRetryingTalker else { return }
        failures.isRetryingTalker = true
        failures.problem = nil
        Task {
            await session.retryTalker()
            // The flag clears when the snapshot shows the failure gone, or a new one.
            try? await Task.sleep(for: .milliseconds(300))
            failures.isRetryingTalker = false
        }
    }

    func retryThinker() {
        guard snapshot.thinkerFailure != nil, !failures.isRetryingThinker else { return }
        failures.isRetryingThinker = true
        Task {
            await session.retryThinker()
            failures.isRetryingThinker = false
        }
    }

    func hideThinkerFailure() {
        failures.hiddenThinkerFailure = snapshot.thinkerFailure
    }

    /// Puts `choice` in `role`'s place and carries on: the paused interview resumes on the new
    /// talker; the analysis restarts on the new thinker; the report is written again.
    func switchModel(_ role: ModelRole, to choice: RoleModel) {
        guard !failures.isSwitching else { return }
        failures.isSwitching = true
        failures.problem = nil
        Log.notice("Switching the \(role.rawValue) to \(choice.provider.rawValue)/\(choice.model) (chosen in the room)", Log.interview)
        Task {
            defer { failures.isSwitching = false }
            do {
                try await session.switchModel(role, to: choice)
            } catch {
                failures.problem = "Couldn't switch to \(choice.model): \(error.localizedDescription)"
                return
            }
            failures.models.choose(choice, for: role)
            switch role {
            case .talker, .teacher: await session.retryTalker()
            case .thinker: await session.retryThinker()
            case .report: await retryReport()
            case .assistant: break  // never an interview's role
            }
        }
    }

    /// A key was saved from the room. A session's clients keep the key they were made with, so Retry alone would send the old one:
    /// every role on that provider gets a new client, and what stopped goes again.
    func reloadKey(provider: ModelProvider) {
        let roles = [voiceRole, .thinker, .report].filter { failures.models[$0].provider == provider }
        guard !roles.isEmpty, !failures.isSwitching else { return }
        failures.isSwitching = true
        failures.problem = nil
        Task {
            defer { failures.isSwitching = false }
            for role in roles {
                do {
                    try await session.switchModel(role, to: failures.models[role])
                } catch {
                    failures.problem = "Couldn't use the new key: \(error.localizedDescription)"
                    return
                }
            }
            retryTalker()
            retryThinker()
        }
    }

    /// The report model's failure, for the report screen's card.
    var reportFailure: ModelFailure? {
        // Written again from the saved session (a plan session's retry): what was saved is the latest word.
        if reportWrittenAgain { return savedSession?.entry.outcome?.reportFailure }
        // Otherwise the session's result is (a retry that failed again updates only it).
        return result.map { $0.outcome.reportFailure } ?? savedSession?.entry.outcome?.reportFailure
    }
}
