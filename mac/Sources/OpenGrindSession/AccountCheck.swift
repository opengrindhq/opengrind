import Foundation

/// When the app asks the API what became of the account (`/v1/me`). Its answer changes by itself only while a post waits for the
/// review or a sent flag is still open, so the catalog's hourly sync asks only then; otherwise once a launch and once a day. A ban needs
/// no asking: the server refuses a banned account's writes, and the plan's server checks bans itself.
public enum AccountCheck {
    /// The least time between two checks while something waits.
    public static let waitingGap: TimeInterval = 30 * 60
    /// The most time between two checks when nothing waits.
    public static let idleGap: TimeInterval = 24 * 3600

    /// Whether a post or flag waits for an answer only the server has: a post not yet sent or held for the review, or a sent flag
    /// that isn't fixed or declined.
    public static func isWaiting(postStatuses: [String], flags: [LocalQuestionFlag]) -> Bool {
        postStatuses.contains { $0 == "unsent" || $0 == "held" } || flags.contains { $0.isSent && !$0.isClosed }
    }

    /// Whether this sync should ask: always the first time in a launch, then after `waitingGap` while something waits, and after
    /// `idleGap` when nothing does.
    public static func isDue(lastCheck: Date?, waiting: Bool, now: Date) -> Bool {
        guard let lastCheck else { return true }
        return now.timeIntervalSince(lastCheck) >= (waiting ? waitingGap : idleGap)
    }
}
