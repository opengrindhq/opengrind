// The twin of `ShareDraft` in LocalProgress.swift. Ported in part: the value and its rules. Missing: its place in user.db (the `draft` table): the
// draft is kept in memory, and lost when the app closes.
namespace OpenGrind.Session;

/// The share-your-interview form, kept between visits. A value: change a copy (`Copy`, then set) and give it back to the app.
public sealed record ShareDraft
{
    public string Company { get; set; } = "";
    public string Role { get; set; } = "";
    public string Level { get; set; } = "";
    public string Location { get; set; } = "";
    public DateTimeOffset Date { get; set; } = DateTimeOffset.UtcNow;
    /// `day` or `month`.
    public string Precision { get; set; } = "month";
    public string? Outcome { get; set; }
    public string Notes { get; set; } = "";
    public bool Anonymous { get; set; } = true;
    /// Shown instead of Anonymous when `Anonymous` is off; the GitHub username by default.
    public string ShownName { get; set; } = "";
    public List<DraftRound> Rounds { get; set; } = [new DraftRound()];
    /// Picked from the company's ladder (`Role` and `Level` then hold its words); null when typed.
    public string? Family { get; set; }
    public string? Band { get; set; }
    /// The post this draft was put back from, which the new one takes the place of. Null on any other draft.
    public int? Reopened { get; set; }
    /// The step of the three the form is on: 0 the interview, 1 what they asked, 2 review. Null in a draft from before the steps, which opens on the
    /// first.
    public int? Step { get; set; }
    /// Which parts of the process the person did (`oa`, `phone`, `loop`), in that order: each round's stage follows from them.
    public List<string>? Parts { get; set; }

    public ShareDraft() { }

    /// A post put back in the form, to change and send again. `shownName` is the name offered if it went out anonymously.
    public ShareDraft(Experience post, string shownName)
    {
        Reopened = post.Id;
        Company = post.Company;
        Role = post.Role ?? "";
        Level = post.Level ?? "";
        Location = post.Location ?? "";
        Date = post.Date;
        Precision = post.Precision;
        Outcome = post.Outcome;
        Notes = post.Notes ?? "";
        Anonymous = post.Name is null;
        ShownName = post.Name ?? shownName;
        Family = post.Family;
        Band = post.Band;
        if (post.Rounds.Count > 0) Rounds = [.. post.Rounds.OrderBy(r => r.Position).Select(r => new DraftRound(r))];
    }

    public sealed record DraftRound
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        /// The older form's round kind, kept so a draft saved by it still opens; `RoundStage` and `RoundCategory` read it.
        public string Kind { get; set; } = RoundKind.Coding.Raw();
        public int? Minutes { get; set; } = 60;
        public string Notes { get; set; } = "";
        public List<Experience.QuestionRef> Questions { get; set; } = [];
        /// Where in the process, and which of the seven categories. Null in a draft the older form saved.
        public string? Stage { get; set; } = "loop";
        public string? Category { get; set; } = "dsa";
        /// The stage was picked from the round's own menu, so the parts ticked in step 1 no longer set it.
        public bool? StageChosen { get; set; }

        public DraftRound() { }

        internal DraftRound(Experience.Round round)
        {
            Kind = round.Kind;
            Minutes = round.Minutes;
            Notes = round.Notes ?? "";
            Questions = [.. round.Questions];
            Stage = round.Stage;
            Category = round.Category;
        }

        public string RoundStage => Stage ?? RoundWords.Legacy(Kind).Stage;
        /// Null for a round that is about something other than the seven categories.
        public string? RoundCategory => Stage is null ? RoundWords.CategoryForKind(RoundWords.Legacy(Kind).Kind) : Category;

        /// Whether removing it would lose something typed or picked.
        public bool HasContent => Questions.Count > 0 || Notes.Trim().Length > 0;

        public DraftRound Copy() => this with { Questions = [.. Questions] };
    }

    public bool IsEmpty =>
        Company.Length == 0 && Role.Length == 0 && Level.Length == 0 && Location.Length == 0 && Outcome is null && Notes.Length == 0 && (Parts ?? []).Count == 0
        && Rounds.Count <= 1 && Rounds.All(r => !r.HasContent);

    /// A copy to change: the rounds and their questions are copies too.
    public ShareDraft Copy() => this with { Rounds = [.. Rounds.Select(r => r.Copy())], Parts = Parts is null ? null : [.. Parts] };

    /// The company changed, and another company has another ladder: words picked from the old one go, words you typed stay.
    public void LeaveLadder()
    {
        if (Family is not null || Band is not null)
        {
            Role = "";
            Level = "";
        }
        Family = null;
        Band = null;
    }
}
