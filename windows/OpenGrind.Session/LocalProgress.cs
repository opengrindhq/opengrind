// Ported in part: where you stand on a question and what the app keeps about you: marks, your lists, pins, saved and voted posts, your posts, taps
// and the goal, and the interview-sharing draft. Missing: the old progress.json reader and the rules that read a status off History.
using OpenGrind.Core;
using OpenGrind.Dossier;

namespace OpenGrind.Session;

/// Where you stand on a question. It belongs to the question, not a list: solving it once ticks it in every list that has it.
public enum QuestionStatus { None, Attempted, SolvedWithHelp, Solved }

public static class QuestionStatusExtensions
{
    extension(QuestionStatus status)
    {
        public string Title => status switch
        {
            QuestionStatus.None => "Not started",
            QuestionStatus.Attempted => "Tried",
            QuestionStatus.SolvedWithHelp => "Solved with help",
            _ => "Solved",
        };

        public bool IsSolved => status is QuestionStatus.Solved or QuestionStatus.SolvedWithHelp;

        /// `rawValue`: the word user.db keeps.
        public string RawValue => status switch
        {
            QuestionStatus.None => "none",
            QuestionStatus.Attempted => "attempted",
            QuestionStatus.SolvedWithHelp => "solvedWithHelp",
            _ => "solved",
        };
    }

    extension(QuestionStatus)
    {
        /// `QuestionStatus(rawValue:)`.
        public static QuestionStatus? FromRawValue(string? raw) => raw switch
        {
            "none" => QuestionStatus.None,
            "attempted" => QuestionStatus.Attempted,
            "solvedWithHelp" => QuestionStatus.SolvedWithHelp,
            "solved" => QuestionStatus.Solved,
            _ => null,
        };

        /// A question's status from History: a practice run that passed every test is Solved, or Solved with help if a hint or the solution
        /// was shown; an interview whose last run passed every test is Solved; a Learn session that reached its end, or whose own code passed,
        /// is Solved with help; anything else finished is Attempted. A mark set by hand stands until a session after it does strictly better;
        /// sessions before it never count against it.
        public static QuestionStatus From(IEnumerable<SessionHistoryEntry> history, LocalProgress.Mark? mark)
        {
            var best = QuestionStatus.None;
            // A help session is no attempt of its own: the practice it joined carries "with help", so its runs never count.
            foreach (var entry in history.Where(e => e.IsComplete && !e.IsHelp))
            {
                if (mark is not null && entry.Date <= mark.At) continue;
                var status = QuestionStatus.Of(entry);
                if (status.Rank > best.Rank) best = status;
            }
            if (mark is not null && best.Rank <= mark.Status.Rank) return mark.Status;
            return best;
        }

        /// What one finished session counts as, by the rule `From(history, mark)` applies.
        public static QuestionStatus Of(SessionHistoryEntry entry)
        {
            if (entry.Practice is { } practice) return QuestionStatus.Of(practice);
            return QuestionStatus.Of(entry.Record.Kind, entry.Outcome?.LastRun, entry.Outcome?.LastPhase);
        }

        /// A practice attempt: every test passing (hidden ones included; an older attempt's Run checked the examples only) is Solved, or Solved
        /// with help after a hint, the solution or help.
        public static QuestionStatus Of(PracticeOutcome practice)
        {
            if (practice.FinalTally is not { Total: > 0 } run || run.Passed != run.Total) return QuestionStatus.Attempted;
            return practice.HintsRevealed.Count == 0 && !practice.SolutionShown && !practice.HadHelp ? QuestionStatus.Solved : QuestionStatus.SolvedWithHelp;
        }

        /// An interview or a Learn session: an interview whose last run passed every test is Solved, anything else is Tried. Learn is Solved
        /// with help when the lesson reached its end (its wrap-up, the recap step) or its last run passed every test; a lesson left early is
        /// Tried. Help whose last run passed is Solved with help.
        public static QuestionStatus Of(SessionKind kind, TestTally? run, Phase? lastPhase)
        {
            var passed = run is { Total: > 0 } && run.Passed == run.Total;
            if (kind == SessionKind.Learn) return passed || (lastPhase ?? Phase.NotStarted) >= Phase.WrapUp ? QuestionStatus.SolvedWithHelp : QuestionStatus.Attempted;
            if (passed) return kind == SessionKind.Help ? QuestionStatus.SolvedWithHelp : QuestionStatus.Solved;
            return QuestionStatus.Attempted;
        }
    }

    extension(QuestionStatus status)
    {
        public int Rank => status switch
        {
            QuestionStatus.None => 0,
            QuestionStatus.Attempted => 1,
            QuestionStatus.SolvedWithHelp => 2,
            _ => 3,
        };
    }
}

/// Everything the app keeps about you besides History: marks you set by hand, your lists, your pinned lists and companies, saved and voted
/// posts, your own posts as you sent them and your goal. Saved in user.db (`UserProgressStore`); it never leaves this PC. A value: change a
/// copy (`with { }`) and give it back to the app.
public sealed record LocalProgress
{
    public Dictionary<string, Mark> Marks { get; init; } = [];
    public List<CatalogLists.List> MyLists { get; init; } = [];
    public List<string> PinnedLists { get; init; } = [];
    /// Saved in the `follow` table: the table keeps its old name, the word on every screen is Pin.
    public List<string> PinnedCompanies { get; init; } = [];
    public List<int> SavedExperiences { get; init; } = [];
    public List<int> HelpfulExperiences { get; init; } = [];
    public List<int> ReportedExperiences { get; init; } = [];
    public List<MyPost> MyPosts { get; init; } = [];
    public List<Tap> Taps { get; init; } = [];
    public GoalType? Goal { get; init; }
    /// The interview-sharing form, kept between visits with the step it is on and the parts ticked (in memory only on Windows for now: see
    /// `ShareDraft`).
    public ShareDraft? Draft { get; init; }
    /// The list you last worked in: what "Continue" walks when there is no goal to walk.
    public string? LastList { get; init; }

    public sealed record Mark(QuestionStatus Status, DateTimeOffset At);

    /// A post as it was sent, so it shows at once (the feed catches up within the hour).
    public sealed record MyPost(Experience Experience, string Status, string? Reason = null, string? ClientID = null);

    /// An "I was asked this too".
    public sealed record Tap(string Question, string Company, string Month, string? Round, DateTimeOffset At);

    /// The one interview you are preparing for. It points at exactly one list of any kind; `List` is null only when a goal from before lists had
    /// no list to take and its screen asks for one.
    public sealed record GoalType(string Title, DateTimeOffset? Date, string? Company, string? Family = null, string? Band = null, string? List = null);

    public HashSet<int> SavedPosts => [.. SavedExperiences];
}
