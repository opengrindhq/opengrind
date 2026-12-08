import Foundation
import Testing

/// Speed budgets: how fast something is on this Mac, not whether it is right. A busy Mac breaks them by definition, so they are
/// checked only when `OPENGRIND_BUDGETS=1`, which `jobs/local/local.sh budgets` sets to run them one at a time on an idle Mac
/// (docs/mac/testing.md). Everywhere else the work still runs and its checks of behaviour still hold; only the timing is not judged.
enum Budgets {
    static let on = ProcessInfo.processInfo.environment["OPENGRIND_BUDGETS"] == "1"
}

/// A speed budget: recorded as a failure only under `Budgets.on`.
func withinBudget(_ holds: Bool, _ message: @autoclosure () -> String, sourceLocation: SourceLocation = #_sourceLocation) {
    guard Budgets.on, !holds else { return }
    Issue.record("Over budget: \(message())", sourceLocation: sourceLocation)
}
