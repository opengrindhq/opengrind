import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Where the verdict would be when the report model failed: what failed and why, with Retry and
/// Switch model. The rest of the report (time per phase, the final code and its last run, the
/// transcript) needs no model and is shown around it as usual.
///
/// When the next attempt runs on the plan there is no switcher, which would offer models with no key and rewrite your own roles:
/// the fix is the plan's (sign in again, the sheet, your own key), and Retry writes it with today's settings.
struct ReportFailureCard: View {
    let failure: ModelFailure
    let app: AppModel
    /// The report model in use (the room's, after a switch; else the settings').
    let current: RoleModel
    var isRetrying = false
    var problem: String?
    let retry: () -> Void
    let switchTo: (RoleModel) -> Void
    /// The next attempt runs on the plan: a plan session's retry in its room, or History with the plan chosen.
    var onPlan = false

    var body: some View {
        ModelFailureCard(
            failure: failure, settings: app.settings, context: "No report yet · everything else below was saved",
            isRetrying: isRetrying, retry: retry,
            switcher: onPlan ? nil : ModelSwitchDropdown(app: app, role: .report, current: current, onChoose: switchTo),
            problem: problem, plan: app.plan
        ) {
            if onPlan {
                PlanFailureFix(app: app, failure: failure, size: .medium)
            } else {
                UsePlanInsteadButton(app: app, failure: failure, size: .medium)
            }
        }
            .frame(maxWidth: 680, alignment: .leading)
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 16, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 16, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
    }
}
