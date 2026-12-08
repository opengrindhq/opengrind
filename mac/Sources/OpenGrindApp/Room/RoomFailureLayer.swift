import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Over the room when the interviewer's model fails: the paused interview's card. The room
/// stays visible under it, its transcript and code as they were; nothing is lost while it waits.
struct RoomFailureLayer: View {
    @Bindable var model: InterviewModel
    let app: AppModel

    var body: some View {
        ZStack(alignment: .top) {
            if let failure = model.talkerFailure {
                PausedForFailure(model: model, app: app, failure: failure)
                    .transition(.opacity)
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .animation(.spring(duration: 0.35, bounce: 0.1), value: model.talkerFailure)
    }
}

/// Over the editor when the background analysis stops: a banner above the control dock. On
/// the editor, not the room: centred on the room it covered the statement's figure.
struct AnalysisFailureLayer: View {
    @Bindable var model: InterviewModel
    let app: AppModel

    var body: some View {
        ZStack(alignment: .top) {
            if model.talkerFailure == nil, let failure = model.thinkerFailure {
                ModelFailureBanner(
                    failure: failure, settings: app.settings, isRetrying: model.failures.isRetryingThinker,
                    retry: { model.retryThinker() },
                    // A plan session stays on the plan: no switcher, which would offer models with no key and rewrite your own roles.
                    switcher: model.runsOnPlan ? nil : ModelSwitchDropdown(app: app, role: .thinker, current: model.failures.models.thinker) {
                        model.switchModel(.thinker, to: $0)
                    },
                    keys: model.runsOnPlan ? nil : OpenKeyPaneButton(app: app, failure: failure, kind: .secondary, size: .small, covers: { model.roomCoverChanged(.keys, open: $0) }) { model.reloadKey(provider: $0) },
                    options: model.runsOnPlan ? PlanFailureFix(app: app, failure: failure, size: .small, inSession: true) : nil,
                    plan: app.plan,
                    dismiss: { model.hideThinkerFailure() })
                    .frame(maxWidth: 700)
                    // Above the control dock, where the editor is usually empty, rather than over
                    // the first lines of the code.
                    .padding(.bottom, 132)
                    .padding(.horizontal, 16)
                    .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .bottom)
                    .transition(.move(edge: .bottom).combined(with: .opacity))
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .animation(.spring(duration: 0.35, bounce: 0.1), value: model.thinkerFailure)
    }
}

/// The room dimmed, the clock stopped, and one card: what failed, why, what to do.
private struct PausedForFailure: View {
    @Bindable var model: InterviewModel
    let app: AppModel
    let failure: ModelFailure

    var body: some View {
        ZStack {
            Rectangle()
                .fill(Palette.base.opacity(0.62))
                .ignoresSafeArea()
                .allowsHitTesting(true)
                // The room's controls are blocked; the window can still be moved and zoomed from its row.
                .titleBarOverDim()
            VStack(alignment: .leading, spacing: 0) {
                HStack(spacing: 8) {
                    StatusDot(color: Palette.warning, ringed: true)
                    Text(model.isHelp ? "Help paused" : "Interview paused")
                        .font(.ui(12, .semibold))
                        .foregroundStyle(Palette.label2)
                    Text("·")
                        .foregroundStyle(Palette.label3)
                    Text("clock stopped at \(Format.clock(model.snapshot.elapsed))")
                        .font(.mono(11.5, .medium))
                        .foregroundStyle(Palette.label3)
                    Spacer()
                    Text("Transcript and code are kept")
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                }
                .padding(.horizontal, 20)
                .padding(.top, 16)
                .padding(.bottom, 2)
                ModelFailureCard(
                    failure: failure, settings: app.settings, isRetrying: model.failures.isRetryingTalker || model.failures.isSwitching,
                    retry: { model.retryTalker() },
                    // Learn's voice is the teacher's role: a switch there sets the teacher, not the interview's talker.
                    // A plan session stays on the plan: its one fix replaces the switcher and Keys.
                    switcher: model.runsOnPlan ? nil : ModelSwitchDropdown(app: app, role: model.voiceRole, current: model.failures.models[model.voiceRole]) {
                        model.switchModel(model.voiceRole, to: $0)
                    },
                    problem: model.failures.problem, plan: app.plan
                ) {
                    if model.runsOnPlan {
                        PlanFailureFix(app: app, failure: failure, size: .medium, inSession: true)
                    } else {
                        OpenKeyPaneButton(app: app, failure: failure, kind: .secondary, size: .medium) { model.reloadKey(provider: $0) }
                        UsePlanInsteadButton(app: app, failure: failure, size: .medium, inSession: true)
                    }
                    if model.isHelp {
                        // Help's way out keeps the attempt as it is: the code, the drafts, the time.
                        Button(model.helpBackLabel) { model.helpActions?.turnOff() }
                            .buttonStyle(.opengrind(.secondary, .medium))
                            .help(model.helpBackTip)
                    } else {
                    Button(model.isLearn ? "End session" : "End interview") { model.end() }
                        .buttonStyle(.opengrind(.ghost, .medium))
                        .help(InterviewModel.endHelp(policy: model.reportPolicy, isLearn: model.isLearn))
                    // The person's choice, never the app's: the same problem, code
                    // and time, as practice with no interviewer and no more model calls.
                    // Not while the plan only asks for a moment: nothing is wrong that practice would get around.
                    if !ModelFailureText(failure, settings: app.settings.provider).isCalm {
                        Button("Continue as practice") { Task { await app.continueWithoutInterviewer(model) } }
                            .buttonStyle(.opengrind(.ghost, .medium))
                            .help("Keep working on this problem without the interviewer: no AI, no report")
                    }
                    }
                }
            }
            .frame(width: 740)
            .panel(radius: 18)
            .shadow(color: Palette.dropShadow, radius: 30, y: 12)
        }
        // A call that answered 402 says what is left in a sheet with the choices, once for each failure.
        .task(id: failure) {
            if let kind = app.planSheetKind(for: failure) { app.showPlanSheet(kind, inSession: true) }
        }
    }
}
