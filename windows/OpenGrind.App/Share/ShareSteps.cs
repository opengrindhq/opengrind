using OpenGrind.Session;

namespace OpenGrind.App;

/// The three steps of Share your interview, and the rules each one keeps: what it needs before Continue, how the rounds' stages follow from the
/// parts ticked, and how the list of questions in step 2 maps onto the draft's rounds. No view here.
public enum ShareStep { Interview, Asked, Review }

public static class ShareStepExtensions
{
    extension(ShareStep step)
    {
        public string Title => step switch
        {
            ShareStep.Interview => "The interview",
            ShareStep.Asked => "What they asked",
            _ => "Review",
        };

        /// The step a draft opens on. One saved before the steps opens on the first, with what it holds.
        public static ShareStep Of(ShareDraft draft) =>
            draft.Step is { } raw && Enum.IsDefined(typeof(ShareStep), raw) ? (ShareStep)raw : ShareStep.Interview;
    }
}

public static partial class ShareFlow
{
    // Step 1

    /// The parts of the process step 1 offers, earliest first: the stage each sets, and its name there.
    public static readonly (string Id, string Name)[] Parts = [("oa", "Online assessment"), ("phone", "Phone screen"), ("loop", "Onsite")];

    /// How it went: the API's outcomes, and Rather not say, which sends none.
    public static readonly (string Id, string Title)[] Outcomes =
    [
        ("offer", "Offer"), ("rejected", "No offer"), ("waiting", "Still waiting"), ("unsaid", "Rather not say"),
    ];

    /// The outcome as the API takes it: Rather not say is no outcome.
    public static string? SentOutcome(string? raw) => raw == "unsaid" ? null : raw;

    public enum When { ThisMonth, LastMonth, Earlier }

    public static readonly When[] Whens = [When.ThisMonth, When.LastMonth, When.Earlier];

    public static string Title(this When when) => when switch
    {
        When.ThisMonth => "This month",
        When.LastMonth => "Last month",
        _ => "Earlier…",
    };

    /// Whole months from `date` back to `now`, in UTC, as the post's month is.
    public static int MonthsBack(DateTimeOffset date, DateTimeOffset now)
    {
        var a = date.UtcDateTime;
        var b = now.UtcDateTime;
        return (b.Year - a.Year) * 12 + b.Month - a.Month;
    }

    public static When WhenOf(DateTimeOffset date, DateTimeOffset? now = null) => MonthsBack(date, now ?? DateTimeOffset.UtcNow) switch
    {
        <= 0 => When.ThisMonth,
        1 => When.LastMonth,
        _ => When.Earlier,
    };

    /// The date a chip sets: today, a month ago, or two months ago for Earlier, whose month and year are then picked.
    public static DateTimeOffset DateFor(When when, DateTimeOffset? now = null)
    {
        var back = when == When.ThisMonth ? 0 : when == When.LastMonth ? 1 : 2;
        return (now ?? DateTimeOffset.UtcNow).ToUniversalTime().AddMonths(-back);
    }

    /// What step 1 needs before Continue: only the company.
    public static string? InterviewProblem(ShareDraft draft) => draft.Company.Length == 0 ? "Choose the company first." : null;

    // Stages from the parts

    /// Each round's stage from the parts ticked: the first round gets the earliest part, the last the latest, and a round between them the part at
    /// its place, never past the latest. Null when no part is ticked: the rounds keep the stages they have.
    public static List<string>? Stages(int rounds, List<string> parts)
    {
        var ordered = Parts.Select(p => p.Id).Where(parts.Contains).ToList();
        if (ordered.Count == 0 || rounds <= 0) return null;
        return [.. Enumerable.Range(0, rounds).Select(index =>
        {
            if (index == 0) return ordered[0];
            if (index == rounds - 1) return ordered[^1];
            return ordered[Math.Min(index, ordered.Count - 1)];
        })];
    }

    /// A draft from the older form, which had no steps: a round whose stage isn't the default was chosen there, so ticking parts in step 1
    /// leaves it alone. Run once, as the draft opens; it then has a step.
    public static void Migrate(ShareDraft draft)
    {
        if (draft.Step is not null) return;
        var standard = new ShareDraft.DraftRound().RoundStage;
        foreach (var round in draft.Rounds)
            round.StageChosen ??= round.RoundStage != standard;
        draft.Step = (int)ShareStep.Interview;
    }

    /// Sets the stage of every round whose stage wasn't picked from its own menu.
    public static void ApplyStages(ShareDraft draft)
    {
        if (Stages(draft.Rounds.Count, draft.Parts ?? []) is not { } stages) return;
        for (var index = 0; index < draft.Rounds.Count; index++)
        {
            var round = draft.Rounds[index];
            if (round.StageChosen == true) continue;
            var category = round.RoundCategory;
            if (round.Stage != stages[index] || round.Category != category)
            {
                round.Stage = stages[index];
                round.Category = category;
            }
        }
    }

    // Step 2: the list

    /// One question in step 2's list: where it is in the draft, and the round it's in. `RoundNumber` is 1-based.
    public sealed record Row(Guid Round, int Index, int RoundNumber, Experience.QuestionRef Question)
    {
        /// What a drag carries.
        public string Id => $"{Round}/{Index}";

        public static (Guid Round, int Index)? Parse(string id)
        {
            var parts = id.Split('/');
            if (parts.Length != 2 || !Guid.TryParse(parts[0], out var round) || !int.TryParse(parts[1], out var index)) return null;
            return (round, index);
        }
    }

    public static List<Row> Rows(ShareDraft draft) =>
        [.. draft.Rounds.SelectMany((round, number) => round.Questions.Select((question, index) => new Row(round.Id, index, number + 1, question)))];

    /// A question goes in a round of its own after the last; its category is the question's, or for a new one the last round's.
    public static void Add(Experience.QuestionRef question, string? category, ShareDraft draft)
    {
        if (question.Id is { } id && draft.Rounds.Any(r => r.Questions.Any(q => q.Id == id))) return;
        // The blank round a new draft starts with takes the first question.
        if (draft.Rounds.Count == 1 && !draft.Rounds[0].HasContent && draft.Rounds[0].StageChosen != true)
        {
            var first = draft.Rounds[0];
            first.Questions = [question];
            first.Category = category ?? first.Category;
            first.Stage = first.RoundStage;
        }
        else
        {
            draft.Rounds.Add(new ShareDraft.DraftRound
            {
                Minutes = null,
                Category = category ?? draft.Rounds.LastOrDefault()?.RoundCategory ?? "dsa",
                Questions = [question],
            });
        }
        ApplyStages(draft);
    }

    public static void Remove(string row, ShareDraft draft)
    {
        if (Row.Parse(row) is not { } place) return;
        var r = draft.Rounds.FindIndex(x => x.Id == place.Round);
        if (r < 0 || place.Index >= draft.Rounds[r].Questions.Count) return;
        draft.Rounds[r].Questions.RemoveAt(place.Index);
        DropEmptyRounds(draft);
        ApplyStages(draft);
    }

    /// A row dragged onto another joins that round, after it. Dragged to the end (`onto` null), it gets a round of its own after the last.
    public static void Move(string row, string? onto, ShareDraft draft)
    {
        if (Row.Parse(row) is not { } from) return;
        var r = draft.Rounds.FindIndex(x => x.Id == from.Round);
        if (r < 0 || from.Index >= draft.Rounds[r].Questions.Count || row == onto) return;
        var moving = draft.Rounds[r].Questions[from.Index];
        var category = draft.Rounds[r].RoundCategory;
        if (onto is not null && Row.Parse(onto) is { } to && draft.Rounds.Any(x => x.Id == to.Round))
        {
            draft.Rounds[r].Questions.RemoveAt(from.Index);
            var t = draft.Rounds.FindIndex(x => x.Id == to.Round);
            if (t < 0) return;
            var at = to.Index + 1;
            if (t == r && from.Index < to.Index) at -= 1;
            draft.Rounds[t].Questions.Insert(Math.Min(Math.Max(at, 0), draft.Rounds[t].Questions.Count), moving);
        }
        else
        {
            // Already alone in the last round: nothing to do.
            if (r == draft.Rounds.Count - 1 && draft.Rounds[r].Questions.Count == 1) return;
            draft.Rounds[r].Questions.RemoveAt(from.Index);
            draft.Rounds.Add(new ShareDraft.DraftRound { Minutes = null, Category = category, Questions = [moving] });
        }
        DropEmptyRounds(draft);
        ApplyStages(draft);
    }

    /// A round left with nothing in it goes, unless it's the only one.
    public static void DropEmptyRounds(ShareDraft draft)
    {
        draft.Rounds.RemoveAll(r => !r.HasContent);
        if (draft.Rounds.Count == 0) draft.Rounds = [new ShareDraft.DraftRound()];
    }

    /// The round's stage, picked from its tag's menu: the parts ticked no longer set it.
    public static void SetStage(string stage, Guid round, ShareDraft draft)
    {
        if (draft.Rounds.FirstOrDefault(r => r.Id == round) is not { } found) return;
        var category = found.RoundCategory;
        found.Stage = stage;
        found.Category = category;
        found.StageChosen = true;
    }

    /// Questions the catalog doesn't have yet, which the API takes at most three of in a post.
    public const int NewQuestionLimit = 3;

    public static int NewCount(ShareDraft draft) => draft.Rounds.SelectMany(r => r.Questions).Count(q => q.Id is null);

    /// What step 2 needs before Continue: a question, and no more new ones than a post can carry. An older draft's round notes count.
    public static string? AskedProblem(ShareDraft draft)
    {
        var hasQuestion = draft.Rounds.Any(r => r.Questions.Count > 0);
        var hasNote = draft.Rounds.Any(r => r.Notes.Trim().Length > 0);
        if (!hasQuestion && !hasNote) return "Add a question they asked.";
        if (NewCount(draft) > NewQuestionLimit)
            return $"A post can have {NewQuestionLimit} new questions at most. Remove one, or pick it from the catalog.";
        return null;
    }

    /// What stops the step from going on, null when nothing does. Review checks the steps before it too.
    public static string? Problem(ShareStep step, ShareDraft draft) => step switch
    {
        ShareStep.Interview => InterviewProblem(draft),
        ShareStep.Asked => AskedProblem(draft),
        _ => InterviewProblem(draft) ?? AskedProblem(draft),
    };

    /// "5 questions · 3 rounds" under step 2's list.
    public static string Tally(ShareDraft draft)
    {
        var questions = draft.Rounds.SelectMany(r => r.Questions).Count();
        var rounds = draft.Rounds.Count(r => r.HasContent);
        return $"{Format.Count(questions, "question")} · {Format.Count(rounds, "round")}";
    }

    // The words

    /// Under "Sign in to share", on the page and on the sign-in sheet.
    public const string SignInWords = "You can edit or delete your post later. It's anonymous unless you choose to show a name.";

    /// A category as a question's tag says it.
    public static string? CategoryName(string? id) => id switch
    {
        "dsa" => "Coding",
        "system-design" => "System design",
        "behavioural" => "Behavioural",
        "build" => "Build",
        "sql" => "SQL",
        "fundamentals" => "Fundamentals",
        "debug-review" => "Codebase",
        _ => null,
    };

    /// What the done screen says the post adds: questions asked there that count once it's live, and new ones that go for review.
    public sealed record Adds(int Asked, int New);

    public static Adds AddsOf(Experience post) =>
        new(post.QuestionIDs.Distinct().Count(), post.Rounds.SelectMany(r => r.Questions).Count(q => q.Id is null));
}
