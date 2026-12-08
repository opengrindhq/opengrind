using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

// Saying a question is wrong: what a flag is, where it waits, how a reply is read, and what a page should show. Everything
// here is plain data and sentences, so screens hold almost no logic and another client has one thing to copy.
//
// A flag is always stored first and sent after: nothing typed is lost to an error.

// MARK: - What a flag says

/// The reasons the sheet offers. The raw values are the API's `kind`.
public enum QuestionFlagKind { Statement, Test, Solution, Other }

public static class QuestionFlagKindExtensions
{
    extension(QuestionFlagKind)
    {
        public static List<QuestionFlagKind> AllCases => [QuestionFlagKind.Statement, QuestionFlagKind.Test, QuestionFlagKind.Solution, QuestionFlagKind.Other];

        /// The statement and "something else" fit every question; the others need something to be wrong.
        public static List<QuestionFlagKind> Offered(bool hasTests, bool hasSolution) =>
            [.. QuestionFlagKind.AllCases.Where(kind => kind switch
            {
                QuestionFlagKind.Test => hasTests,
                QuestionFlagKind.Solution => hasSolution,
                _ => true,
            })];
    }

    extension(QuestionFlagKind kind)
    {
        public string Id => kind.RawValue;

        public string RawValue => kind switch
        {
            QuestionFlagKind.Statement => "statement",
            QuestionFlagKind.Test => "test",
            QuestionFlagKind.Solution => "solution",
            _ => "other",
        };

        public string Title => kind switch
        {
            QuestionFlagKind.Statement => "The statement is wrong or unclear",
            QuestionFlagKind.Test => "A test looks wrong",
            QuestionFlagKind.Solution => "The solution is wrong",
            _ => "Something else",
        };
    }
}

/// A question that can be flagged, as the sheet and the screens need it.
public sealed record QuestionFlagSubject(string Id, string Title, List<QuestionFlagKind> Reasons)
{
    /// What the sheet calls a question whose identity is hidden.
    public const string HiddenTitle = "Today's problem";

    public string Title { get; set; } = Title;
    public List<QuestionFlagKind> Reasons { get; set; } = Reasons;
    public bool IsIdentityHidden { get; set; }
    /// The first test the last run failed, in a room.
    public string? LastFailedTest { get; set; }
    /// In a hidden room, only flags made since it opened count: an earlier one on the same question would hint which question this is.
    public DateTimeOffset? FlagsSince { get; set; }

    /// Null for a Reported question: it has nothing to correct.
    public static QuestionFlagSubject? Of(CatalogEntry entry)
    {
        if (!entry.IsPlayable) return null;
        // DSA and SQL are the categories with tests, and each published one has a solution.
        var coded = entry.Domain == "dsa" || entry.Domain == "build" || entry.IsSQL;
        return new QuestionFlagSubject(entry.Id, entry.Title, QuestionFlagKind.Offered(coded, coded));
    }

    /// A system design question isn't a catalog entry: its listing says what it has.
    public static QuestionFlagSubject Of(Dossier.SystemDesignListing listing) =>
        new(listing.Id, listing.Title, QuestionFlagKind.Offered(false, listing.HasSolution));

    /// The same question as a room sees it right now.
    public QuestionFlagSubject InRoom(bool isIdentityHidden, string? lastFailedTest, DateTimeOffset openedAt)
    {
        var subject = this with { IsIdentityHidden = isIdentityHidden, LastFailedTest = lastFailedTest };
        if (isIdentityHidden)
        {
            subject.Title = HiddenTitle;
            subject.FlagsSince = openedAt;
        }
        return subject;
    }

    public bool Equals(QuestionFlagSubject? other) =>
        other is not null && Id == other.Id && Title == other.Title && Reasons.SequenceEqual(other.Reasons) && IsIdentityHidden == other.IsIdentityHidden &&
        LastFailedTest == other.LastFailedTest && FlagsSince == other.FlagsSince;

    public override int GetHashCode() => HashCode.Combine(Id, Title, Reasons.Count);
}

/// One flag on this PC. `Kind` and `Status` are plain strings, so a value this version doesn't know reads as itself rather than failing the
/// file.
public sealed record LocalQuestionFlag
{
    public const string Unsent = "unsent";
    public const string Refused = "refused";
    public const string Open = "open";
    public const string Fixed = "fixed";
    public const string Declined = "declined";

    /// A lower-case UUID, the same for every attempt, so a lost reply duplicates nothing.
    [JsonRequired] public string ClientID { get; set; } = "";
    [JsonRequired] public string QuestionID { get; set; } = "";
    [JsonRequired] public string Kind { get; set; } = "";
    public string? TestID { get; set; }
    /// Kept until the server has it, then deleted from this PC.
    public string? Note { get; set; }
    /// `unsent`, `refused`, or what the server last said. A status not known here counts as open.
    [JsonRequired] public string Status { get; set; } = Unsent;
    /// The server's sentence, when it refused the flag.
    public string? Reason { get; set; }
    [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset At { get; set; }
    /// When this PC last learned something about it.
    [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset UpdatedAt { get; set; }

    [JsonIgnore] public string Id => ClientID;

    /// `clientID` is a new lower-case UUID when null, `at` now, and `updatedAt` `at`.
    public LocalQuestionFlag(
        string? clientID, string questionID, string kind, string? testID = null, string? note = null,
        string status = Unsent, string? reason = null, DateTimeOffset? at = null, DateTimeOffset? updatedAt = null)
    {
        ClientID = clientID ?? Guid.NewGuid().ToString("D").ToLowerInvariant();
        QuestionID = questionID;
        Kind = kind;
        TestID = testID;
        Note = note;
        Status = status;
        Reason = reason;
        At = at ?? DateTimeOffset.UtcNow;
        UpdatedAt = updatedAt ?? At;
    }

    [JsonConstructor] internal LocalQuestionFlag() { }

    [JsonIgnore] public bool IsUnsent => Status == Unsent;
    [JsonIgnore] public bool IsRefused => Status == Refused;
    /// The server has it. Any status but these two came from the server.
    [JsonIgnore] public bool IsSent => !IsUnsent && !IsRefused;
    /// The server took this flag with its first words, and these came after. Nothing can carry them: its id or a new one would answer 200 and
    /// store nothing, and a 200 deletes the note.
    [JsonIgnore] public bool ChangedAfterItWent => IsRefused && Reason == QuestionFlagWords.ChangedTooLate;
    /// Fixed or declined: the flag is over, and the person can flag the question again.
    [JsonIgnore] public bool IsClosed => Status == Fixed || Status == Declined;

    internal bool SaysTheSame(LocalQuestionFlag other) => Kind == other.Kind && TestID == other.TestID && Note == other.Note;
}

// MARK: - flags.json

/// Reads and writes `flags.json`, one record at a time: a record that can't be read is skipped, and a problem here can never reach
/// `progress.json`.
public sealed record QuestionFlagStore(string File)
{
    public List<LocalQuestionFlag> Load()
    {
        byte[] data;
        try { data = System.IO.File.ReadAllBytes(File); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return []; }
        var flags = new List<LocalQuestionFlag>();
        try
        {
            using var document = JsonDocument.Parse(data);
            if (document.RootElement.ValueKind != JsonValueKind.Array) return [];
            foreach (var record in document.RootElement.EnumerateArray())
            {
                try
                {
                    if (record.Deserialize(SessionJson.Default.LocalQuestionFlag) is { } flag) flags.Add(flag);
                }
                catch (Exception error) when (error is JsonException or InvalidOperationException) { }
            }
        }
        catch (JsonException) { return []; }
        return flags;
    }

    public void Save(List<LocalQuestionFlag> flags)
    {
        var json = SwiftJSON.PrettySorted(JsonSerializer.SerializeToUtf8Bytes(flags, SessionJson.Default.ListLocalQuestionFlag), escapeSlashes: true);
        if (Path.GetDirectoryName(File) is { Length: > 0 } directory) Directory.CreateDirectory(directory);
        AtomicFile.Write(File, json);
    }
}

// MARK: - Reading a reply

/// What a reply to a flag means for the record that was sent.
public abstract record FlagOutcome
{
    /// The server has it: mark it open and delete the note.
    public sealed record Sent : FlagOutcome;
    /// Keep it and move on to the next record.
    public sealed record TryLater : FlagOutcome;
    /// Keep it and stop for now, for this many seconds when the server said.
    public sealed record Wait(int? Seconds) : FlagOutcome;
    /// Keep it, stop, sign out, and send it after sign-in.
    public sealed record SignIn : FlagOutcome;
    /// Keep it and stop: this version of the app has to be updated first.
    public sealed record UpdateRequired : FlagOutcome;
    /// Keep it with the server's sentence until the person discards or changes it.
    public sealed record Refused(string Message) : FlagOutcome;

    /// A reply that says nothing about this flag in particular ends the whole flush.
    public bool StopsFlush => this is Wait or SignIn or UpdateRequired;

    /// The longest wait any answer can ask for. The Worker's own longest is about a day.
    public const int LongestWait = 2 * 86_400;

    /// Whole seconds, which is all the Worker sends, up to `LongestWait`. Anything else (a date, a fraction, a negative, `inf`, `1e30`) says nothing,
    /// wherever it came from.
    internal static int? WaitSeconds(string? retryAfter)
    {
        if (retryAfter is null || !int.TryParse(retryAfter.Trim(' ', '\t'), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var seconds) || seconds < 0) return null;
        return Math.Min(seconds, LongestWait);
    }

    /// Only the Worker's own JSON is believed: a captive portal's page, a rollback's 404 and a proxy's 401 all leave the flag as it was. This route never
    /// answers 404 itself.
    public static FlagOutcome Classify(int status, byte[] body, string? retryAfter)
    {
        var sentence = CommunityClient.ErrorMessage(body);
        switch (status)
        {
            case 200:
                return CommunityClient.ParseObject(body)?["ok"]?.BoolValue == true ? new Sent() : new TryLater();
            case 429:
                return new Wait(WaitSeconds(retryAfter));
            case 426:
                return new UpdateRequired();
            case 401:
                return sentence is null ? new TryLater() : new SignIn();
            case 404:
                return new TryLater();
            case >= 400 and < 500:
                return sentence is { } message ? new Refused(message) : new TryLater();
            default:
                return new TryLater();
        }
    }
}

// MARK: - The outbox

public static class QuestionFlagOutbox
{
    /// Sends one flag and reads the reply. A network error or a timeout is just `TryLater`.
    public static async Task<FlagOutcome> Send(LocalQuestionFlag flag, CommunityClient client, string session)
    {
        try
        {
            var reply = await client.SendFlag(new CommunityClient.NewQuestionFlag(flag), session).ConfigureAwait(false);
            return FlagOutcome.Classify(reply.Status, reply.Body, reply.RetryAfter);
        }
        catch (Exception)
        {
            return new FlagOutcome.TryLater();
        }
    }

    /// Tries each unsent flag once, oldest first, and returns the outcome that stopped it, if one did. `pending` is read before each send, so
    /// a flag discarded or changed during a flush is not sent as it was. While `canPost` is false nothing is sent, so a new account's flag
    /// waits instead of being refused.
    ///
    /// It goes on in the caller's context (no `ConfigureAwait(false)`), so `pending` and `record` can touch the caller's state. `record` gets
    /// the flag as it went out, which isn't always the flag as it is now.
    public static async Task<FlagOutcome?> Flush(
        bool canPost, Func<List<LocalQuestionFlag>> pending, Func<LocalQuestionFlag, Task<FlagOutcome>> send, Action<LocalQuestionFlag, FlagOutcome> record)
    {
        if (!canPost) return null;
        var tried = new HashSet<string>();
        while (pending().UnsentOldestFirst.FirstOrDefault(f => !tried.Contains(f.ClientID)) is { } flag)
        {
            tried.Add(flag.ClientID);
            var outcome = await send(flag);
            record(flag, outcome);
            if (outcome.StopsFlush) return outcome;
        }
        return null;
    }
}

// MARK: - The records

public static class QuestionFlagsExtensions
{
    extension(List<LocalQuestionFlag>)
    {
        /// A flag still unsent after this long is dropped quietly (seconds).
        public static double UnsentLimit => 90 * 86_400;
        /// A sent flag the server no longer lists stays this long: the reply may predate the insert.
        public static double UnlistedGrace => 86_400;
        /// How long a page says what came of a closed flag.
        public static double OutcomeShownFor => 14 * 86_400;
    }

    extension(List<LocalQuestionFlag> flags)
    {
        public bool HasUnsent => flags.Any(f => f.IsUnsent);

        public List<LocalQuestionFlag> UnsentOldestFirst => [.. flags.Where(f => f.IsUnsent).OrderBy(f => f.At)];

        /// Stores what the sheet's Send has, as a new flag or over the one being changed. Returns its id. A flag the server has can't change:
        /// its id would add nothing there, so this is a new one.
        public string Save(string question, QuestionFlagKind kind, string note, string? failedTest, string? replacing = null, DateTimeOffset? now = null)
        {
            var at = now ?? DateTimeOffset.UtcNow;
            var text = QuestionFlagWords.Trimmed(note);
            string? kept = text.Length == 0 ? null : text;
            var test = kind == QuestionFlagKind.Test ? failedTest : null;
            if (replacing is not null && flags.FindIndex(f => f.ClientID == replacing && !f.IsSent) is var index and >= 0)
            {
                if (flags[index].ChangedAfterItWent) return replacing;
                flags[index] = flags[index] with
                {
                    Kind = kind.RawValue, TestID = test, Note = kept, Status = LocalQuestionFlag.Unsent, Reason = null, UpdatedAt = at,
                };
                return replacing;
            }
            var flag = new LocalQuestionFlag(null, question, kind.RawValue, test, kept, at: at);
            flags.Add(flag);
            return flag.ClientID;
        }

        /// What a reply to `sent`, the flag as it went out, changes. Every answer but a 200 leaves the note where it is, and so does a 200 for
        /// words that have changed since: the server keeps the first it was sent, so the newer ones never went. They stay until the person
        /// discards them, and the line says why.
        public void Apply(FlagOutcome outcome, LocalQuestionFlag sent, DateTimeOffset? now = null)
        {
            var index = flags.FindIndex(f => f.ClientID == sent.ClientID);
            if (index < 0) return;
            var at = now ?? DateTimeOffset.UtcNow;
            switch (outcome)
            {
                case FlagOutcome.Sent when !flags[index].SaysTheSame(sent):
                    flags[index] = flags[index] with { Status = LocalQuestionFlag.Refused, Reason = QuestionFlagWords.ChangedTooLate, UpdatedAt = at };
                    break;
                case FlagOutcome.Sent:
                    flags[index] = flags[index] with { Status = LocalQuestionFlag.Open, Note = null, Reason = null, UpdatedAt = at };
                    break;
                case FlagOutcome.Refused refused:
                    flags[index] = flags[index] with { Status = LocalQuestionFlag.Refused, Reason = refused.Message, UpdatedAt = at };
                    break;
                default:
                    break;
            }
        }

        public void DropExpired(DateTimeOffset? now = null)
        {
            var at = now ?? DateTimeOffset.UtcNow;
            flags.RemoveAll(f => f.IsUnsent && (at - f.At).TotalSeconds > List<LocalQuestionFlag>.UnsentLimit);
        }

        /// Takes in what `/me` lists. Null means the server didn't say, which isn't the same as none. Unsent and refused records are never
        /// touched: a lost reply's flag sends again and the server answers 200 without adding a row.
        public void Merge(List<CommunityClient.FlagState>? server, DateTimeOffset? now = null)
        {
            if (server is null) return;
            var at = now ?? DateTimeOffset.UtcNow;
            var listed = new Dictionary<string, CommunityClient.FlagState>();
            foreach (var state in server) listed.TryAdd(state.ClientID, state);
            var known = new HashSet<string>();
            var merged = new List<LocalQuestionFlag>();
            foreach (var flag in flags)
            {
                known.Add(flag.ClientID);
                if (!flag.IsSent) { merged.Add(flag); continue; }
                if (!listed.TryGetValue(flag.ClientID, out var state))
                {
                    if ((at - flag.UpdatedAt).TotalSeconds <= List<LocalQuestionFlag>.UnlistedGrace) merged.Add(flag);
                    continue;
                }
                merged.Add(flag with { Status = state.Status, UpdatedAt = state.ChangedAt ?? flag.UpdatedAt });
            }
            flags.Clear();
            flags.AddRange(merged);
            foreach (var state in server)
            {
                if (known.Contains(state.ClientID)) continue;
                // Sent from another computer. `/me` doesn't say which reason it gave, and nothing shows it.
                flags.Add(new LocalQuestionFlag(state.ClientID, state.QuestionID, QuestionFlagKind.Other.RawValue, status: state.Status, at: state.ChangedAt ?? at));
                known.Add(state.ClientID);
            }
        }

        /// The flag on a question that still waits for the person: the sheet reopens with it.
        public LocalQuestionFlag? Waiting(string question, DateTimeOffset? since = null) =>
            flags.Records(question, since).Where(f => !f.IsSent).MaxBy(f => f.At);

        /// What a page or a room should show for a question.
        public QuestionFlagState State(string question, CommunityClient.Account? account, DateTimeOffset? now = null, DateTimeOffset? since = null)
        {
            var at = now ?? DateTimeOffset.UtcNow;
            if (flags.Waiting(question, since) is { } waiting)
            {
                return waiting.IsRefused
                    ? new QuestionFlagState.Refused(waiting.Reason ?? QuestionFlagWords.RefusedFallback, waiting.ClientID)
                    : new QuestionFlagState.Unsent(QuestionFlagState.WaitingType.Of(account, at));
            }
            var records = flags.Records(question, since);
            if (records.Any(f => !f.IsClosed)) return new QuestionFlagState.Open();
            if (records.MaxBy(f => f.UpdatedAt) is not { } last || (at - last.UpdatedAt).TotalSeconds > List<LocalQuestionFlag>.OutcomeShownFor)
                return new QuestionFlagState.None();
            return last.Status == LocalQuestionFlag.Fixed ? new QuestionFlagState.Fixed() : new QuestionFlagState.Declined();
        }

        private List<LocalQuestionFlag> Records(string question, DateTimeOffset? since) =>
            [.. flags.Where(f => f.QuestionID == question && f.At >= (since ?? DateTimeOffset.MinValue))];
    }

    extension(RunResult result)
    {
        /// The test a flag names when someone says a test looks wrong.
        public string? FirstFailedTest => result.Cases.FirstOrDefault(c => c.RanAndFailed)?.TestID;
    }

    extension(CommunityClient.Account account)
    {
        /// `Since`, a date or a full time, plus the 30 days a new account waits.
        public DateTimeOffset? FlagsCanSendFrom
        {
            get
            {
                var since = account.Since;
                DateTimeOffset? made = since.Contains('T') ? PlanState.Date(since) : DateTimeOffset.TryParseExact(
                    since, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var day) ? day : null;
                return made?.AddDays(30);
            }
        }
    }

    extension(CommunityClient.FlagState state)
    {
        /// `updated_at`, UTC, as `YYYY-MM-DD HH:MM:SS`.
        public DateTimeOffset? ChangedAt => DateTimeOffset.TryParseExact(
            state.UpdatedAt, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var date)
            ? date
            : null;
    }
}

// MARK: - What a page shows

/// The state a page shows for a question. The difference never depends on hovering.
public abstract record QuestionFlagState
{
    public sealed record None : QuestionFlagState;
    public sealed record Unsent(WaitingType Waiting) : QuestionFlagState;
    public sealed record Refused(string Sentence, string ClientID) : QuestionFlagState;
    public sealed record Open : QuestionFlagState;
    public sealed record Fixed : QuestionFlagState;
    public sealed record Declined : QuestionFlagState;

    /// Why a flag hasn't gone yet. (`Waiting` in Swift; the name clashes with the case's member.)
    public abstract record WaitingType
    {
        public sealed record SignedOut : WaitingType;
        public sealed record Unreachable : WaitingType;
        public sealed record AccountTooNew(DateTimeOffset Until) : WaitingType;
        /// The server said this account can't post, with no date to wait for.
        public sealed record CantPost(string? Reason) : WaitingType;

        /// `init(account:now:)`.
        public static WaitingType Of(CommunityClient.Account? account, DateTimeOffset? now = null)
        {
            if (account is null) return new SignedOut();
            if (account.CanPost) return new Unreachable();
            if (account.FlagsCanSendFrom is { } until && until > (now ?? DateTimeOffset.UtcNow)) return new AccountTooNew(until);
            return new CantPost(account.WaitReason);
        }
    }

    public string ButtonTitle => this switch
    {
        Unsent or Refused => "Not sent",
        Open => "Flagged",
        _ => "Flag",
    };

    /// Saved here, not on the server yet: pressing it reopens the sheet.
    public bool IsNotSent => this is Unsent or Refused;

    /// The line under a page's summary.
    public string? Line => this switch
    {
        Unsent { Waiting: WaitingType.SignedOut } => "Saved on this PC. Sign in to send it.",
        Unsent { Waiting: WaitingType.Unreachable } => "Saved on this PC. It sends when OpenGrind can be reached.",
        Unsent { Waiting: WaitingType.AccountTooNew until } => $"Saved on this PC. It can send from {QuestionFlagWords.Day(until.Until)}.",
        Unsent { Waiting: WaitingType.CantPost cant } => $"Saved on this PC. {cant.Reason ?? "It sends when this account can post."}",
        Refused refused => refused.Sentence,
        Fixed => "This question was corrected after you flagged it. If what you saw is still there, flag it again.",
        Declined => "You flagged this. Nothing was changed.",
        _ => null,
    };

    public const string OpenHelp = "Thanks, we got it. What comes of it shows here.";
}

/// What the sheet can do with a flag right now. The server keeps the first it is sent and answers 200 to anything more, so words changed
/// once a flag has gone would be deleted here and never reach it. So a flag is left out of the outbox while its sheet is open, and can't
/// change while a request carries it.
public enum QuestionFlagSheetStage
{
    /// It can be changed and sent.
    Editing,
    /// A request carries it now, so the reply decides what happens next.
    Sending,
    /// The server has a flag from this person on this question, so Send would add nothing.
    AlreadyThere,
    /// The server has this flag with its first words, and newer ones stay here until discarded. The flag's own line says so.
    KeptHere,
}

public static class QuestionFlagSheetStageExtensions
{
    extension(QuestionFlagSheetStage stage)
    {
        public string? Line => stage switch
        {
            QuestionFlagSheetStage.Sending => "This is on its way, so it can't change for now.",
            QuestionFlagSheetStage.AlreadyThere =>
                "OpenGrind already has your flag on this question, as first sent, and it keeps one at a time. "
                + "What's in this box won't go, so copy it if you want to keep it.",
            _ => null,
        };
    }
}

/// The sheet's words and its one rule.
public static class QuestionFlagWords
{
    /// In UTF-16 units, as the server counts.
    public const int NoteLimit = 1000;
    public const int CounterFrom = 800;
    internal const string RefusedFallback = "OpenGrind didn't accept this flag.";
    internal const string ChangedTooLate = "OpenGrind has this flag as first sent, and it keeps one at a time. What you changed stayed on this PC.";

    internal static string Trimmed(string note) => note.Trim();

    /// A flag with nothing to read can't be acted on, so a note is required unless the app knows which test failed.
    public static bool CanSend(QuestionFlagKind kind, string note, string? failedTest)
    {
        var text = Trimmed(note);
        if (text.Length > NoteLimit) return false;
        return text.Length > 0 || (kind == QuestionFlagKind.Test && failedTest is not null);
    }

    public static string NoteLabel(QuestionFlagKind kind, string? failedTest) =>
        kind == QuestionFlagKind.Test && failedTest is not null ? "Optional. We know which test failed." : "What's wrong? One line is enough.";

    /// "812 / 1,000", once the note is long enough to need it.
    public static string? Counter(string note)
    {
        var count = Trimmed(note).Length;
        if (count < CounterFrom) return null;
        return $"{count.ToString("N0", CultureInfo.InvariantCulture)} / {NoteLimit.ToString("N0", CultureInfo.InvariantCulture)}";
    }

    public static bool IsOverLimit(string note) => Trimmed(note).Length > NoteLimit;

    public static string SmallPrint(QuestionFlagKind kind, string? failedTest, CommunityClient.Account? account, DateTimeOffset? now = null)
    {
        var sends = kind == QuestionFlagKind.Test && failedTest is not null
            ? "This sends the question, your choice, what you write and the test that failed."
            : "This sends the question, your choice and what you write.";
        var parts = new List<string> { sends, "An AI model reads your note first. Your code isn't sent. Please leave out personal details." };
        if (account is null) parts.Add("Sending needs a sign-in with Google or GitHub. Reading and practicing never do.");
        else if (QuestionFlagState.WaitingType.Of(account, now) is QuestionFlagState.WaitingType.AccountTooNew young)
            parts.Add($"Your account is new, so this waits until {Day(young.Until)}.");
        return string.Join(" ", parts);
    }

    /// A date the server works in: its rule counts from midnight UTC.
    public static string Day(DateTimeOffset date) => date.UtcDateTime.ToString("d MMMM yyyy", CultureInfo.InvariantCulture);
}
