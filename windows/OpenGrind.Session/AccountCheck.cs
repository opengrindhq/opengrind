namespace OpenGrind.Session;

/// When the app asks the API what became of the account (`/v1/me`). Its answer changes by itself only while a post waits for the
/// review or a sent flag is still open, so the catalog's hourly sync asks only then; otherwise once a launch and once a day. A ban needs
/// no asking: the server refuses a banned account's writes, and the plan's server checks bans itself.
public static class AccountCheck
{
    /// The least time between two checks while something waits.
    public static readonly TimeSpan WaitingGap = TimeSpan.FromMinutes(30);
    /// The most time between two checks when nothing waits.
    public static readonly TimeSpan IdleGap = TimeSpan.FromHours(24);

    /// Whether a post or flag waits for an answer only the server has: a post not yet sent or held for the review, or a sent flag
    /// that isn't fixed or declined.
    public static bool IsWaiting(IEnumerable<string> postStatuses, IEnumerable<LocalQuestionFlag> flags) =>
        postStatuses.Any(s => s == "unsent" || s == "held") || flags.Any(f => f.IsSent && !f.IsClosed);

    /// Whether this sync should ask: always the first time in a launch, then after `WaitingGap` while something waits, and after
    /// `IdleGap` when nothing does.
    public static bool IsDue(DateTimeOffset? lastCheck, bool waiting, DateTimeOffset now) =>
        lastCheck is not { } last || now - last >= (waiting ? WaitingGap : IdleGap);
}
