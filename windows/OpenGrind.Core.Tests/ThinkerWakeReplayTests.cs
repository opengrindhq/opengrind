using System.Text.Json;
using CadenceReplay = OpenGrind.Core.Tests.ThinkerCadenceReplayTests;

namespace OpenGrind.Core.Tests;

/// A proposed schedule for the thinker, measured on the first recorded interview before anything is
/// built. Dialogue phases keep today's rule; in a working phase (`.coding`: coding, building, the
/// high-level design) the thinker no longer runs 20 s after the last edit or at least every
/// minute, and wakes only on a test run, a phase change, a stall, a candidate turn that asks a
/// direct question or says they are done, a settled board, and a heartbeat (`codingPeriod`, here
/// 2 minutes since the previous run). Same replay, token model and history as
/// `ThinkerCadenceReplayTests` and `ThinkerHistoryReplayTests` (log + latest notebook).
///
/// Not replayed: stalls (the session had none) and a "quiet run" whose result changed (it doesn't
/// exist yet); `quietEvery` stands in for it as one extra run every so often in a working phase.
public class ThinkerWakeReplayTests
{
    internal sealed record Proposal
    {
        public double Heartbeat { get; set; } = 120;
        /// Edits outside a working phase still run the thinker after 20 s of quiet, as today.
        public bool EditsInDialogue { get; set; } = true;
        /// One extra run this often in a working phase (sensitivity for the quiet run).
        public double? QuietEvery { get; set; }
        public HashSet<Phase> Working { get; set; } = [Phase.Coding];

        public Proposal() { }
    }

    /// The session's triggers, plus which candidate turns wake the thinker in a working phase and
    /// when the candidate's drawing settled on the whiteboard.
    internal sealed record Wake
    {
        public CadenceReplay.Triggers T { get; set; }
        public List<double> Waking { get; set; }
        public List<double> Boards { get; set; } = [];

        public Wake(CadenceReplay.Triggers t, List<double> waking, List<double>? boards = null)
        {
            T = t; Waking = waking; Boards = boards ?? [];
        }

        public Wake Repeated(double toMinutes)
        {
            var total = toMinutes * 60;
            var @out = new Wake(T.Repeated(toMinutes), [], []);
            var offset = 0.0;
            while (offset < total)
            {
                var o = offset;
                @out.Waking.AddRange(Waking.Select(x => x + o).Where(x => x <= total));
                @out.Boards.AddRange(Boards.Select(x => x + o).Where(x => x <= total));
                offset += T.End;
            }
            return @out;
        }
    }

    /// The coding-phase turns of the session that ask the interviewer a direct question or say the
    /// code is done (classified by hand from its transcript: two questions to the interviewer, one
    /// "it works"). The other 20 of its 23 coding-phase turns were answers, acknowledgements and
    /// narration of the code being written.
    internal static readonly List<double> WakingTurns = [348.32, 513.42, 518.78];

    /// A new value on each read: a record is a reference, and Swift's `static let` a value.
    internal static Wake Session => new(CadenceReplay.Triggers.Session, [.. WakingTurns]);

    private enum Kind { Turn, Code, Test, Phase, Board, Quiet }

    /// `Replay.replay`, plus the whiteboard and the proposal. `proposal == nil` is today's schedule.
    internal static List<(double At, List<ThinkerUpdate.Reason> Reasons)> Replay(Wake w, Proposal? proposal)
    {
        var t = w.T;
        var schedule = new ThinkerSchedule();
        if (proposal is { } given) schedule.CodingPeriod = given.Heartbeat;
        var events = new List<(double At, Kind Kind, Phase To)>();
        events.AddRange(t.Turns.Select(x => (x, Kind.Turn, Phase.NotStarted)));
        events.AddRange(t.Codes.Select(x => (x.At, Kind.Code, Phase.NotStarted)));
        events.AddRange(t.Tests.Select(x => (x, Kind.Test, Phase.NotStarted)));
        events.AddRange(t.Phases.Select(x => (x.At, Kind.Phase, x.To)));
        events.AddRange(w.Boards.Select(x => (x, Kind.Board, Phase.NotStarted)));
        if (proposal is { QuietEvery: { } every } quiet)
        {
            for (var i = 0; i < t.Phases.Count; i++)
            {
                var mark = t.Phases[i];
                if (!quiet.Working.Contains(mark.To)) continue;
                var until = i + 1 < t.Phases.Count ? t.Phases[i + 1].At : t.End;
                var at = mark.At + every;
                while (at < until) { events.Add((at, Kind.Quiet, Phase.NotStarted)); at += every; }
            }
        }
        events = events.Select((e, i) => (e, i)).OrderBy(x => x.e.At).ThenBy(x => x.i).Select(x => x.e).ToList();
        var waking = w.Waking.ToHashSet();
        var cadence = new ThinkerCadence(schedule);
        var phase = Phase.Clarify;
        int codeVersion = 0, codeSent = 0, boardVersion = 0, boardSent = 0;
        double? busyUntil = null;
        var runs = new List<(double At, List<ThinkerUpdate.Reason> Reasons)>();
        void Check(double now)
        {
            if (busyUntil is { } b && now >= b) busyUntil = null;
            var decision = cadence.Check(at: now, inFlight: busyUntil is not null, phase: phase,
                                         codeUnsent: codeVersion != codeSent, boardUnsent: boardVersion != boardSent);
            if (decision is ThinkerCadence.Decision.Run run)
            {
                runs.Add((now, run.Reasons));
                busyUntil = now + CadenceReplay.RunSeconds;
                codeSent = codeVersion;
                boardSent = boardVersion;
            }
        }
        bool Working(Proposal p) => p.Working.Contains(phase);
        var tick = new EngineSettings().TickInterval;
        var next = 0;
        var n = 0;
        while (n * tick <= t.End)
        {
            var now = n * tick;
            while (next < events.Count && events[next].At <= now)
            {
                var e = events[next];
                next += 1;
                switch (e.Kind)
                {
                    case Kind.Turn:
                        if (proposal is { } turnProposal && Working(turnProposal) && !waking.Contains(e.At)) break;
                        cadence.Request(ThinkerUpdate.Reason.CandidateTurn, at: e.At, delay: schedule.TurnDebounce);
                        break;
                    case Kind.Code:
                        codeVersion += 1;
                        if (proposal is { } codeProposal && (Working(codeProposal) || !codeProposal.EditsInDialogue)) break;
                        _ = cadence.CodeChanged(at: e.At);
                        break;
                    case Kind.Test:
                        cadence.Request(ThinkerUpdate.Reason.TestRun, at: e.At, delay: 0);
                        Check(e.At);
                        break;
                    case Kind.Phase:
                        phase = e.To;
                        if (e.To is Phase.Coding or Phase.Testing or Phase.FollowUps)
                        {
                            cadence.Request(ThinkerUpdate.Reason.PhaseChange, at: e.At, delay: schedule.TurnDebounce);
                        }
                        break;
                    case Kind.Board:
                        boardVersion += 1;
                        _ = cadence.BoardChanged(at: e.At);
                        break;
                    case Kind.Quiet:
                        cadence.Request(ThinkerUpdate.Reason.CodeChanged, at: e.At, delay: 0);
                        break;
                }
            }
            Check(now);
            n += 1;
        }
        return runs;
    }

    internal sealed record Row
    {
        public int Runs { get; set; }
        public double Usd { get; set; }
        public int LongRuns { get; set; }
        public double LongUSD { get; set; }
        public double LagMedian { get; set; }
        public double LagMax { get; set; }
        public double UnseenP90 { get; set; }
        public double UnseenMax { get; set; }
        public double WorkingLagMedian { get; set; }
        public double WorkingLagMax { get; set; }
    }

    /// The figures of the tables in docs/mac/modules/core.md § The thinker's cadence, under the
    /// chosen history (log + latest notebook, `HistoryModel.stateless`).
    internal static Row MakeRow(Wake w, Proposal? p, double outputScale = 1)
    {
        var m = CadenceReplay.HistoryModel.Session;
        var price = SessionPrices.Sonnet;
        var starts = Replay(w, p).Select(r => r.At).ToList();
        var longWake = w.Repeated(45);
        var longStarts = Replay(longWake, p).Select(r => r.At).ToList();
        var turns = w.T.Turns;
        var lag = CadenceReplay.NotesLag(starts, turns);
        var behind = CadenceReplay.Unseen(starts, turns);
        var from = w.T.Phases.First(x => x.To == Phase.Coding).At;
        var to = w.T.Phases.First(x => x.To > Phase.Coding).At;
        var workingLag = CadenceReplay.NotesLag(starts, turns).Where((_, k) => turns[k] > from && turns[k] < to).ToList();
        var stateless = new CadenceReplay.HistoryModel.Design.Stateless();
        return new Row
        {
            Runs = starts.Count, Usd = m.Estimate(stateless, starts, w.T, price, outputScale).Usd,
            LongRuns = longStarts.Count, LongUSD = m.Estimate(stateless, longStarts, longWake.T, price, outputScale).Usd,
            LagMedian = CadenceReplay.Percentile(lag, 0.5), LagMax = lag.Max(),
            UnseenP90 = CadenceReplay.Percentile(behind, 0.9), UnseenMax = behind.Max(),
            WorkingLagMedian = CadenceReplay.Percentile(workingLag, 0.5), WorkingLagMax = workingLag.Max(),
        };
    }

    private static void Print(string line) => TestContext.Current.TestOutputHelper?.WriteLine(line);
    private static string Inv(FormattableString s) => FormattableString.Invariant(s);

    [Fact]
    public void TodayIsReproduced()
    {
        // Without the whiteboard, this replay is `Replay.replay`.
        var mine = Replay(Session, null).Select(r => r.At).ToList();
        Assert.Equal(CadenceReplay.Replay(CadenceReplay.Triggers.Session, new ThinkerSchedule()).Select(r => r.At).ToList(), mine);
        var r = MakeRow(Session, null);
        Assert.True(r.Runs == 41 && r.LongRuns == 128);
        Assert.True(Math.Abs(r.Usd - 0.58) < 0.005 && Math.Abs(r.LongUSD - 1.95) < 0.005, $"{r.Usd} {r.LongUSD}");
    }

    [Fact]
    public void TheProposalOnTheFirstInterview()
    {
        var r = MakeRow(Session, new Proposal());
        Assert.True(r.Runs == 32 && r.LongRuns == 101, $"{r.Runs} {r.LongRuns}");
        Assert.True(Math.Abs(r.Usd - 0.46) < 0.005 && Math.Abs(r.LongUSD - 1.56) < 0.005, $"{r.Usd} {r.LongUSD}");
    }

    /// The numbers reported for the proposal (printed; run with `--filter ThinkerWakeReplayTests`).
    [Fact]
    public void ProposalTable()
    {
        var coding = Session.T.Turns.Where(x => x > 271.66 && x < 532.52).ToList();
        var all = Session with { Waking = coding };
        var none = Session with { Waking = [] };
        var noDialogueEdits = new Proposal { EditsInDialogue = false };
        var rows = new List<(string, Wake, Proposal?)>
        {
            ("today (20 s)", Session, null),
            ("proposal: 3 waking turns", Session, new Proposal()),
            ("proposal: no coding turn wakes", none, new Proposal()),
            ("proposal: every coding turn wakes", all, new Proposal()),
            ("proposal, no edit runs anywhere", Session, noDialogueEdits),
        };
        foreach (var n in new[] { 1.0, 2, 5 })
        {
            rows.Add((FormattableString.Invariant($"proposal + quiet run every {n:F0} min"), Session, new Proposal { QuietEvery = n * 60 }));
        }
        foreach (var (name, w, p) in rows)
        {
            var r = MakeRow(w, p);
            Print(Inv($"{name,-38} session {r.Runs,2} runs ${r.Usd:F3} | 45 min {r.LongRuns,3} runs ${r.LongUSD:F3} | turn in notes median {r.LagMedian,4:F1} max {r.LagMax,5:F1} s")
                + Inv($" (coding turns: median {r.WorkingLagMedian,5:F1} max {r.WorkingLagMax,5:F1}) | unseen at reply p90 {r.UnseenP90,4:F1} max {r.UnseenMax,5:F1} s"));
        }
        // Where the runs go: by the phase they start in, and why.
        foreach (var (name, p) in new (string, Proposal?)[] { ("today", null), ("proposal", new Proposal()) })
        {
            var runs = Replay(Session, p);
            var inCoding = runs.Where(x => x.At > 271.66 && x.At < 532.52).ToList();
            var why = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach (var r in inCoding)
            {
                foreach (var reason in r.Reasons) why[RawEnum.Of(reason)] = why.GetValueOrDefault(RawEnum.Of(reason)) + 1;
            }
            Print($"{name}: {runs.Count} runs, {inCoding.Count} in coding, reasons there [{string.Join(", ", why.Select(x => $"({x.Key}, {x.Value})"))}]");
        }
        // Patch notes on top: output = thinking + notebook, the notebook part scaled by the share
        // of its characters a section-level patch writes (measured outside the repo).
        var m = CadenceReplay.HistoryModel.Session;
        foreach (var written in new[] { 1.0, 0.905, 0.863, 0.774 })
        {
            var scale = (m.Thinking + m.Text * written) / (m.Thinking + m.Text);
            var today = MakeRow(Session, null, outputScale: scale);
            var proposal = MakeRow(Session, new Proposal(), outputScale: scale);
            Print(FormattableString.Invariant(
                $"patch writes {written * 100:F1}% of the notebook (output ×{scale:F3}): 45 min today ${today.LongUSD:F3}, with the proposal ${proposal.LongUSD:F3}"));
        }
        var longWake = Session.Repeated(45);
        var e = m.Estimate(new CadenceReplay.HistoryModel.Design.Stateless(), Replay(longWake, null).Select(x => x.At).ToList(), longWake.T, SessionPrices.Sonnet);
        Print(FormattableString.Invariant($"today 45 min output ${e.Output * 10 / 1e6:F3} of ${e.Usd:F3}; thinking {m.Thinking:F0} + notebook {m.Text:F0} tokens a run"));
    }
}

/// The same comparison on saved sessions, read at run time and never copied: runs only with
/// `OPENGRIND_THINKER_SESSIONS` pointing at a sessions folder, and `OPENGRIND_THINKER_SESSION`
/// naming the folders to replay (comma-separated). A candidate turn wakes the thinker in a working
/// phase if it ends in a question mark or says the code is done; a board change counts as the
/// candidate's unless the interviewer drew in the 3 s before it.
public class ThinkerWakeSavedSessionTests
{
    internal static readonly string[] DoneWords = ["should work", "i'm done", "i am done", "that's it", "finished", "done coding", "it's done", "this works"];

    internal sealed record Loaded
    {
        public ThinkerWakeReplayTests.Wake Wake { get; set; }
        public List<double> AllBoards { get; set; }
        public List<double> RunStarts { get; set; }
        public double ThinkerUSD { get; set; }
        public double ThinkerOutput { get; set; }

        public Loaded(ThinkerWakeReplayTests.Wake wake, List<double> allBoards, List<double> runStarts, double thinkerUSD, double thinkerOutput)
        {
            Wake = wake; AllBoards = allBoards; RunStarts = runStarts; ThinkerUSD = thinkerUSD; ThinkerOutput = thinkerOutput;
        }
    }

    internal static Loaded Load(string dir)
    {
        var text = File.ReadAllText(Path.Combine(dir, "events.jsonl"));
        List<double> turns = [], waking = [], tests = [], boards = [], allBoards = [], drew = [], starts = [];
        List<(double At, int Characters)> codes = [], lines = [];
        List<(double At, Phase To)> phases = [];
        double usd = 0.0, output = 0.0, end = 0.0;
        var phase = Phase.NotStarted;
        var price = SessionPrices.Sonnet;
        foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            JsonDocument document;
            try { document = JsonDocument.Parse(line); }
            catch (JsonException) { continue; }
            using (document)
            {
                var e = document.RootElement;
                if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty("t", out var tValue) || tValue.ValueKind != JsonValueKind.Number
                    || !e.TryGetProperty("kind", out var kind) || kind.ValueKind != JsonValueKind.Object) continue;
                var first = kind.EnumerateObject().FirstOrDefault();
                if (first.Value.ValueKind == JsonValueKind.Undefined) continue;
                var name = first.Name;
                var b = first.Value.ValueKind == JsonValueKind.Object ? first.Value : default;
                string? Str(JsonElement o, string key) =>
                    o.ValueKind == JsonValueKind.Object && o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
                var t = tValue.GetDouble();
                end = Math.Max(end, t);
                switch (name)
                {
                    case "transcript":
                    {
                        var entry = b.ValueKind == JsonValueKind.Object && b.TryGetProperty("entry", out var en) ? en : default;
                        var said = Str(entry, "text") ?? "";
                        lines.Add((t, Characters.Count(said)));
                        if (Str(entry, "speaker") == "candidate")
                        {
                            turns.Add(t);
                            var lower = said.ToLowerInvariant();
                            if (phase == Phase.Coding && (SwiftSubstrings.TrimmingWhitespaces(said).EndsWith('?') || DoneWords.Any(w => lower.Contains(w, StringComparison.Ordinal))))
                            {
                                waking.Add(t);
                            }
                        }
                        break;
                    }
                    case "code": codes.Add((t, Characters.Count(Str(b, "text") ?? ""))); break;
                    case "testRun": tests.Add(t); break;
                    case "phaseChanged":
                        if (RawEnum.Parse<Phase>(Str(b, "to")) is { } to && to != Phase.Intro && to != Phase.Ended)
                        {
                            phases.Add((t, to)); phase = to;
                        }
                        break;
                    case "interviewerDrew": drew.Add(t); break;
                    case "boardChanged":
                        allBoards.Add(t);
                        if (!drew.Any(d => d <= t && t - d < 3)) boards.Add(t);
                        break;
                    case "modelCall" when Str(b, "purpose") == "thinker":
                    {
                        var u = b.TryGetProperty("usage", out var usage) ? usage : default;
                        double N(string k) => u.ValueKind == JsonValueKind.Object && u.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;
                        var total = b.TryGetProperty("totalTime", out var tt) && tt.ValueKind == JsonValueKind.Number ? tt.GetDouble() : 0;
                        starts.Add(t - total);
                        usd += (N("cacheReadTokens") * price.CacheReadMultiplier + N("cacheWriteTokens") * price.CacheWriteMultiplier
                                + N("inputTokens")) * price.InputPerMTok / 1e6 + N("outputTokens") * price.OutputPerMTok / 1e6;
                        output += N("outputTokens");
                        break;
                    }
                }
            }
        }
        var triggers = new ThinkerCadenceReplayTests.Triggers(turns, codes, tests, phases, lines, end);
        return new Loaded(new ThinkerWakeReplayTests.Wake(triggers, waking, boards), allBoards, starts, usd, output);
    }

    private static string? Root => Environment.GetEnvironmentVariable("OPENGRIND_THINKER_SESSIONS");

    private static void Print(string line) => TestContext.Current.TestOutputHelper?.WriteLine(line);
    private static string Inv(FormattableString s) => FormattableString.Invariant(s);

    [Fact]
    public void SavedSessions()
    {
        Assert.SkipUnless(Root is not null, "OPENGRIND_THINKER_SESSIONS names no sessions folder");
        var root = Root!;
        // The extraction reproduces the fixture from the first interview's log.
        Loaded? first = null;
        try { first = Load(Path.Combine(root, "2026-10-30-0516-best-time-to-buy-and-sell-stock-a4b7e0")); }
        catch (IOException) { }
        if (first is not null)
        {
            var t = first.Wake.T;
            Assert.Equal(RecordedInterview1.CandidateTurns.Length, t.Turns.Count);
            var maxError = t.Turns.Zip(RecordedInterview1.CandidateTurns).Select(p => Math.Abs(p.First - p.Second)).DefaultIfEmpty(-1).Max();
            Print(FormattableString.Invariant(
                $"first interview: turns {t.Turns.Count} vs {RecordedInterview1.CandidateTurns.Length}, max turn error {maxError} | lines {t.Lines.Count} vs {RecordedInterview1.FinishedLines.Length} | codes {t.Codes.Count} vs {RecordedInterview1.CodeSnapshots.Length} | waking [{string.Join(", ", first.Wake.Waking)}] vs [{string.Join(", ", ThinkerWakeReplayTests.WakingTurns)}]"));
        }
        var names = (Environment.GetEnvironmentVariable("OPENGRIND_THINKER_SESSION") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (var name in names)
        {
            var s = Load(Path.Combine(root, name));
            var w = s.Wake;
            var allBoards = w with { Boards = s.AllBoards };
            var today = ThinkerWakeReplayTests.Replay(w, null).Count;
            var todayAllBoards = ThinkerWakeReplayTests.Replay(allBoards, null).Count;
            var proposal = ThinkerWakeReplayTests.Replay(w, new ThinkerWakeReplayTests.Proposal()).Count;
            var none = w with { Waking = [] };
            var all = w;
            if (w.T.Phases.FirstOrDefault(x => x.To == Phase.Coding) is { } coding && coding.To == Phase.Coding)
            {
                var to = w.T.Phases.Any(x => x.To > Phase.Coding) ? w.T.Phases.First(x => x.To > Phase.Coding).At : w.T.End;
                all = w with { Waking = w.T.Turns.Where(x => x > coding.At && x < to).ToList() };
            }
            var lower = ThinkerWakeReplayTests.Replay(none, new ThinkerWakeReplayTests.Proposal()).Count;
            var upper = ThinkerWakeReplayTests.Replay(all, new ThinkerWakeReplayTests.Proposal()).Count;
            var rows = "";
            foreach (var n in new[] { 1.0, 2, 5 })
            {
                var p = new ThinkerWakeReplayTests.Proposal { QuietEvery = n * 60 };
                rows += FormattableString.Invariant($" quiet/{n:F0}min {ThinkerWakeReplayTests.Replay(w, p).Count}");
            }
            var perRun = s.ThinkerUSD / s.RunStarts.Count;
            // 45 minutes at this session's pace, and how long a working-phase turn waits for notes.
            var longWake = w.Repeated(45);
            var longToday = ThinkerWakeReplayTests.Replay(longWake, null).Count;
            var longProposal = ThinkerWakeReplayTests.Replay(longWake, new ThinkerWakeReplayTests.Proposal()).Count;
            var codingStart = w.T.Phases.FirstOrDefault(x => x.To == Phase.Coding);
            var hasCoding = codingStart.To == Phase.Coding;
            if (hasCoding)
            {
                var from = codingStart.At;
                var to = w.T.Phases.Any(x => x.To > Phase.Coding) ? w.T.Phases.First(x => x.To > Phase.Coding).At : w.T.End;
                var turns = w.T.Turns;
                (double, double) Lag(ThinkerWakeReplayTests.Proposal? p)
                {
                    var l = ThinkerCadenceReplayTests.NotesLag(ThinkerWakeReplayTests.Replay(w, p).Select(x => x.At).ToList(), turns)
                        .Where((_, k) => turns[k] > from && turns[k] < to).ToList();
                    return l.Count == 0 ? (double.NaN, double.NaN) : (ThinkerCadenceReplayTests.Percentile(l, 0.5), l.Max());
                }
                var (a, b) = Lag(null);
                var (c, d) = Lag(new ThinkerWakeReplayTests.Proposal());
                Print(FormattableString.Invariant(
                    $"{name}: 45 min today {longToday} runs (${perRun * longToday:F3} at the real cost a run), proposal {longProposal} (${perRun * longProposal:F3}) | working-phase turn in notes: today median {a:F1} max {b:F1} s, proposal median {c:F1} max {d:F1} s"));
            }
            double codingSeconds = 0;
            if (hasCoding)
            {
                codingSeconds = (w.T.Phases.Any(x => x.To > Phase.Coding) ? w.T.Phases.First(x => x.To > Phase.Coding).At : w.T.End) - codingStart.At;
            }
            Print(Inv($"{name}: {w.T.End / 60:F1} min (working phase {codingSeconds / 60:F1} min), {w.T.Turns.Count} candidate turns ({w.Waking.Count} waking in it), {s.AllBoards.Count} boards ({w.Boards.Count} the candidate's) | real {s.RunStarts.Count} runs ${s.ThinkerUSD:F3} (${perRun:F4} a run)")
                + Inv($" | replay today {today} (all boards {todayAllBoards}) | proposal {proposal} (no turn wakes {lower}, every working turn {upper}){rows}")
                + Inv($" | at the real cost a run: today ${perRun * today:F3}, proposal ${perRun * proposal:F3}"));
        }
    }
}
