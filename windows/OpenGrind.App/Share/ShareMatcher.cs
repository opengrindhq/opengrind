using OpenGrind.Session;
using Candidate = OpenGrind.Session.CatalogRepository.MatchCandidate;

namespace OpenGrind.App;

/// Step 2's one box: what was typed, and which catalog questions it may mean. The name comes first, from the catalog on this PC, on every
/// keystroke. The API's matcher is asked only on Enter or a pause in typing, for three words or more, when the name search has no clear answer.
/// Any failure, a 429 included, leaves the name search's results and "Add it as a new question": sharing never waits on the matcher. After a
/// 429 or 503 it isn't asked again until Retry-After, or with none for the rest of the session.
public sealed class ShareMatcher : Observable
{
    /// When the matcher may be asked again, shared by every Share page of this session.
    public sealed class BackoffState
    {
        public static BackoffState Shared { get; } = new();
        public DateTimeOffset? Until { get; set; }
        public bool IsWaiting(DateTimeOffset now) => Until is { } until && now < until;
        public void Note(CommunityClient.MatchBusy busy, DateTimeOffset now) =>
            Until = busy.RetryAfter is { } wait ? now + wait : DateTimeOffset.MaxValue;
    }

    /// Where the suggestions came from.
    public enum SourceType { None, Name, Matcher }

    /// The catalog's best questions for the words, every word needed (the name search).
    public Func<string, List<Candidate>> Search { get; set; }
    /// The matcher's shortlist: the best 30, any one word enough.
    public Func<string, List<Candidate>> Shortlist { get; set; }
    /// The API's matcher; null while it can't be asked (signed out).
    public Func<CommunityClient.MatchRequest, Task<CommunityClient.MatchResult>>? Ask { get; set; }
    /// How long typing must stop before the matcher is asked.
    public TimeSpan Pause { get; set; }

    private string text = "";
    public string Text { get => text; private set => Set(ref text, value); }

    private List<Candidate> suggestions = [];
    /// The best first, then up to two others.
    public List<Candidate> Suggestions { get => suggestions; private set => Set(ref suggestions, value); }

    private SourceType source = SourceType.None;
    public SourceType Source { get => source; private set => Set(ref source, value); }

    private List<Candidate> unsure = [];
    /// The matcher's low-confidence picks when it had no other: plain rows under "None of these?", never the headline.
    public List<Candidate> Unsure { get => unsure; private set => Set(ref unsure, value); }

    private bool isAsking;
    /// The matcher is being asked about the text on screen.
    public bool IsAsking { get => isAsking; private set => Set(ref isAsking, value); }

    private bool settled;
    /// The matcher answered, or failed, for the text on screen: what's shown is all there is.
    public bool Settled { get => settled; private set => Set(ref settled, value); }

    /// How many times the matcher was asked: for the tests.
    public int Asks { get; private set; }

    private CancellationTokenSource? waiting;
    /// What the matcher said for a text already, so the same words don't ask twice.
    private readonly Dictionary<string, Answer> answered = [];
    public BackoffState Backoff { get; set; }
    public Func<DateTimeOffset> Now { get; set; } = () => DateTimeOffset.UtcNow;

    private sealed record Answer(List<Candidate> Sure, List<Candidate> Unsure);

    public const int MinimumWords = 3;
    public const int Shown = 3;

    public ShareMatcher(Func<string, List<Candidate>> search, Func<string, List<Candidate>> shortlist,
        Func<CommunityClient.MatchRequest, Task<CommunityClient.MatchResult>>? ask, TimeSpan? pause = null,
        BackoffState? backoff = null)
    {
        Backoff = backoff ?? BackoffState.Shared;
        Search = search;
        Shortlist = shortlist;
        Ask = ask;
        Pause = pause ?? TimeSpan.FromMilliseconds(900);
    }

    /// A key typed: the name search's answer at once, and the matcher after a pause if it may be needed.
    public void Type(string value)
    {
        if (value == Text) return;
        Text = value;
        waiting?.Cancel();
        waiting = null;
        IsAsking = false;
        Settled = false;
        Unsure = [];
        var words = Words(value);
        if (words.Count == 0)
        {
            Suggestions = [];
            Source = SourceType.None;
            return;
        }
        var hits = NameHits(Search(value), words);
        Suggestions = [.. hits.Take(Shown)];
        Source = hits.Count == 0 ? SourceType.None : SourceType.Name;
        if (answered.TryGetValue(Key(value), out var known))
        {
            Show(known);
            return;
        }
        if (!ShouldAsk(value, IsClear(hits.FirstOrDefault(), words), CanAsk)) return;
        var cancel = new CancellationTokenSource();
        waiting = cancel;
        var pause = Pause;
        _ = Wait();
        async Task Wait()
        {
            try { await Task.Delay(pause, cancel.Token); } catch (OperationCanceledException) { return; }
            if (cancel.IsCancellationRequested) return;
            await AskNow();
        }
    }

    /// Enter: ask now rather than after the pause. Returns false when there was nothing to ask, so Enter can do its other work.
    public async Task<bool> Submit()
    {
        waiting?.Cancel();
        waiting = null;
        var words = Words(Text);
        if (Settled || answered.ContainsKey(Key(Text))
            || !ShouldAsk(Text, IsClear(NameHits(Search(Text), words).FirstOrDefault(), words), CanAsk)) return false;
        await AskNow();
        return true;
    }

    public void Clear() => Type("");

    /// Signed in, and not told to wait.
    private bool CanAsk => Ask is not null && !Backoff.IsWaiting(Now());

    private async Task AskNow()
    {
        if (Ask is not { } ask || IsAsking) return;
        var asked = Text;
        var list = Shortlist(asked);
        if (list.Count == 0)
        {
            Settled = true;
            return;
        }
        IsAsking = true;
        Asks += 1;
        var request = new CommunityClient.MatchRequest(asked, [.. list.Select(c => new CommunityClient.MatchRequest.Candidate(c.Id, c.Title, c.Summary))]);
        CommunityClient.MatchResult? result;
        try { result = await ask(request); }
        catch (CommunityClient.MatchBusy busy) { Backoff.Note(busy, Now()); result = null; }
        catch { result = null; }
        // Typing went on meanwhile: that answer is about other words.
        if (asked != Text) return;
        IsAsking = false;
        Settled = true;
        if (result is null) return;
        var answer = Sort(result.Picks, list);
        answered[Key(asked)] = answer;
        Show(answer);
    }

    /// High and medium picks are shown; low ones only when there are no others, and then never as the headline.
    private static Answer Sort(List<CommunityClient.MatchResult.Pick> picks, List<Candidate> shortlist)
    {
        var byID = new Dictionary<string, Candidate>();
        foreach (var candidate in shortlist) byID.TryAdd(candidate.Id, candidate);
        List<Candidate> Of(IEnumerable<CommunityClient.MatchResult.Pick> chosen) => [.. chosen.Select(p => byID.GetValueOrDefault(p.Id)).OfType<Candidate>()];
        var sure = Of(picks.Where(p => p.Confidence != "low"));
        var low = Of(picks.Where(p => p.Confidence == "low"));
        return new Answer(sure, sure.Count == 0 ? low : []);
    }

    /// The matcher's sure picks take the place of the name search's, which stay when it picked none.
    private void Show(Answer answer)
    {
        Settled = true;
        if (answer.Sure.Count == 0)
        {
            Unsure = [.. answer.Unsure.Where(pick => !Suggestions.Any(s => s.Id == pick.Id)).Take(Shown)];
            return;
        }
        Suggestions = [.. answer.Sure.Take(Shown)];
        Source = SourceType.Matcher;
    }

    // The rules

    public static List<string> Words(string text) => CatalogRepository.SearchWords(text);

    private static string Key(string text) => string.Join(" ", Words(text).Select(w => w.ToLowerInvariant()));

    /// The matcher is asked only for three words or more, when the name search has no clear answer and there's an account to ask with.
    public static bool ShouldAsk(string text, bool nameIsClear, bool canAsk) => canAsk && !nameIsClear && Words(text).Count >= MinimumWords;

    /// How closely a question's names hold the words: its title, or the best of the names people know it by. Null when none does.
    public static CatalogRepository.NameMatch? NameMatch(Candidate candidate, List<string> words) =>
        new[] { candidate.Title }.Concat(candidate.KnownAs).Select(n => CatalogRepository.NameMatchOf(n, words)).Where(m => m is not null).Min();

    /// The questions whose name holds the words: shown at once as "Is it this one?", the closest first.
    public static List<Candidate> NameHits(List<Candidate> candidates, List<string> words) =>
        [.. candidates.Select((candidate, place) => (candidate, place, match: NameMatch(candidate, words)))
            .Where(x => x.match is not null)
            .OrderBy(x => (int)x.match!.Value).ThenBy(x => x.place)
            .Select(x => x.candidate)];

    /// A name that is the words, or holds every one of them whole: no need to ask the matcher.
    public static bool IsClear(Candidate? best, List<string> words) =>
        best is not null && NameMatch(best, words) is CatalogRepository.NameMatch.Exact or CatalogRepository.NameMatch.WholeWords;
}
