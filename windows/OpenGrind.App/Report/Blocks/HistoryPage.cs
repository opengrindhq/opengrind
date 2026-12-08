// Ported in full. Swift's enum with a value is a record with an optional run id here: null is Your progress.
using OpenGrind.Session;

namespace OpenGrind.App;

/// A page in History's stack that isn't one session's: `HistoryPath` holds its token where a report holds its session id. "progress" is Your
/// progress; "run-<uuid>" is an online assessment's page, the id its parts share (`AssessmentRunMark.Id`).
public sealed record HistoryPage
{
    /// "Your progress" in History's list.
    public const bool ShowsProgress = true;
    /// An online assessment's row title opens the run's page.
    public const bool OpensRunPage = true;

    public const string ProgressToken = "progress";
    public const string RunPrefix = "run-";

    /// The run's id; null for Your progress.
    public Guid? Run { get; }

    private HistoryPage(Guid? run) { Run = run; }

    public static readonly HistoryPage Progress = new((Guid?)null);

    public static HistoryPage RunPage(Guid id) => new(id);

    /// The page a token names; null for a session's id.
    public static HistoryPage? FromToken(string token)
    {
        if (token == ProgressToken) return Progress;
        if (token.StartsWith(RunPrefix, StringComparison.Ordinal) && Guid.TryParse(token[RunPrefix.Length..], out var id)) return RunPage(id);
        return null;
    }

    /// What `HistoryPath` holds for it; a run's is `AssessmentRunRows.Row`'s id.
    public string Token => Run is { } id ? RunPrefix + id.ToString().ToUpperInvariant() : ProgressToken;

    /// What Back calls it.
    public string Title => Run is null ? "Your progress" : "Online assessment";

    /// Whether it can still be shown: Your progress always, a run while one of its parts is in History.
    public bool Exists(IEnumerable<SessionHistoryEntry> history) => Run is not { } id || history.Any(e => e.Record.Run?.Id == id);

    /// Whether a token in `HistoryPath` still names something: a session in History, or a page that `Exists`.
    public static bool Keeps(string token, IReadOnlyList<SessionHistoryEntry> history) =>
        history.Any(e => e.Id == token) || FromToken(token)?.Exists(history) == true;
}
