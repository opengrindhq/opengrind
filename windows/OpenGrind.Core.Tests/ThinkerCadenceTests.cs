using static OpenGrind.Core.Tests.EngineGuardTests;
namespace OpenGrind.Core.Tests;

public class ThinkerCadenceTests
{
    private readonly ThinkerSchedule schedule = new();

    [Fact]
    public void TurnsWaitForTheIntervalExceptTheFirst()
    {
        var c = new ThinkerCadence(schedule);
        c.Request(ThinkerUpdate.Reason.CandidateTurn, at: 10, delay: 1);
        Assert.Equal(new ThinkerCadence.Decision.Wait(11), c.Check(at: 10.5, inFlight: false, phase: Phase.Clarify, codeUnsent: false));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.CandidateTurn]), c.Check(at: 11, inFlight: false, phase: Phase.Clarify, codeUnsent: false));
        // The next turn's run waits until 20 s after the previous run started.
        c.Request(ThinkerUpdate.Reason.CandidateTurn, at: 15, delay: 1);
        Assert.Equal(new ThinkerCadence.Decision.Wait(31), c.Check(at: 16, inFlight: false, phase: Phase.Clarify, codeUnsent: false));
        // Another turn meanwhile goes in the same run.
        c.Request(ThinkerUpdate.Reason.CandidateTurn, at: 25, delay: 1);
        Assert.Equal(new ThinkerCadence.Decision.Wait(31), c.Check(at: 30.9, inFlight: false, phase: Phase.Clarify, codeUnsent: false));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.CandidateTurn]), c.Check(at: 31, inFlight: false, phase: Phase.Clarify, codeUnsent: false));
    }

    [Fact]
    public void TestRunsPhaseChangesAndStallsArentHeld()
    {
        foreach (var (reason, delay) in new[] { (ThinkerUpdate.Reason.TestRun, 0.0), (ThinkerUpdate.Reason.PhaseChange, 1), (ThinkerUpdate.Reason.Stall, 0) })
        {
            var c = new ThinkerCadence(schedule);
            c.Request(ThinkerUpdate.Reason.CandidateTurn, at: 10, delay: 1);
            _ = c.Check(at: 11, inFlight: false, phase: Phase.Approach, codeUnsent: false);
            c.Request(ThinkerUpdate.Reason.CandidateTurn, at: 13, delay: 1);
            Assert.Equal(new ThinkerCadence.Decision.Wait(31), c.Check(at: 14, inFlight: false, phase: Phase.Approach, codeUnsent: false));
            c.Request(reason, at: 15, delay: delay);
            // The waiting turn goes with it.
            Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.CandidateTurn, reason]),
                c.Check(at: 15 + delay, inFlight: false, phase: Phase.Approach, codeUnsent: false));
        }
    }

    /// A Codebase interview's floor: every request but a stall waits for it, and they go out together.
    [Fact]
    public void CodebaseFloorHoldsEverythingButAStall()
    {
        var codebase = schedule with { };
        codebase.CodebaseInterview();
        var c = new ThinkerCadence(codebase);
        c.Request(ThinkerUpdate.Reason.TestRun, at: 10, delay: 0);
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.TestRun]), c.Check(at: 10, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        c.Request(ThinkerUpdate.Reason.CandidateTurn, at: 20, delay: 1);
        c.Request(ThinkerUpdate.Reason.TestRun, at: 30, delay: 0);
        c.Request(ThinkerUpdate.Reason.CodeChanged, at: 40, delay: 1);
        Assert.Equal(new ThinkerCadence.Decision.Wait(100), c.Check(at: 41, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.CandidateTurn, ThinkerUpdate.Reason.TestRun, ThinkerUpdate.Reason.CodeChanged]),
            c.Check(at: 100, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        // No periodic run before three minutes.
        Assert.Equal(new ThinkerCadence.Decision.Idle(), c.Check(at: 200, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.Periodic]), c.Check(at: 280, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        c.Request(ThinkerUpdate.Reason.Stall, at: 290, delay: 0);
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.Stall]), c.Check(at: 290, inFlight: false, phase: Phase.Coding, codeUnsent: false));
    }

    [Fact]
    public void OneRunInFlightAndEditsAfterQuiet()
    {
        var c = new ThinkerCadence(schedule);
        c.Request(ThinkerUpdate.Reason.TestRun, at: 5, delay: 0);
        Assert.Equal(new ThinkerCadence.Decision.Idle(), c.Check(at: 5, inFlight: true, phase: Phase.Coding, codeUnsent: false));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.TestRun]), c.Check(at: 9, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        Assert.Equal(30, c.CodeChanged(at: 10));
        Assert.Equal(new ThinkerCadence.Decision.Idle(), c.Check(at: 29, inFlight: false, phase: Phase.Coding, codeUnsent: true));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.CodeChanged]), c.Check(at: 30, inFlight: false, phase: Phase.Coding, codeUnsent: true));
        // Coding runs at least every 60 s.
        Assert.Equal(new ThinkerCadence.Decision.Idle(), c.Check(at: 89, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.Periodic]), c.Check(at: 90, inFlight: false, phase: Phase.Coding, codeUnsent: false));
    }
}

public class EngineThinkerCadenceTests
{
    [Fact]
    public async Task ATurnWaitsForTheIntervalAndATestRunDoesnt()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        await h.Typed("Can the list be empty?", "No, there's at least one value.");
        await h.Advance(1.25);
        await Fakes.Eventually("the first turn's run, at once", () => h.Thinker.RequestCount == 1);
        await Fakes.Eventually(async () => await h.Read(e => e.ThinkerTask) is null);

        await h.Typed("And can k be negative?", "No, k is at least zero.");
        await h.Advance(10, step: 0.5);
        await Fakes.Settle();  // quiet: no thinker run before 20 s
        Assert.Equal(1, h.Thinker.RequestCount); // a turn's run waits until 20 s after the previous run
        await h.Advance(10, step: 0.5);
        await Fakes.Eventually("20 s after the first", () => h.Thinker.RequestCount == 2);
        await Fakes.Eventually(async () => await h.Read(e => e.ThinkerTask) is null);

        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.RunTests();
        await Fakes.Eventually("a test run's, at once", () => h.Thinker.RequestCount == 3);
    }
}

/// The measurement behind `ThinkerSchedule.minTurnInterval` (docs/mac/modules/core.md § The thinker's
/// cadence): the first recorded interview's thinker triggers (RecordedInterview1Thinker.swift) replayed
/// through `ThinkerCadence` on the engine's tick, each run taking the session's median 6.3 s, and
/// priced with a token model fitted to the session's own 67 calls. No API involved.
public class ThinkerCadenceReplayTests
{
    internal sealed record Triggers
    {
        public List<double> Turns { get; set; }
        public List<(double At, int Characters)> Codes { get; set; }
        public List<double> Tests { get; set; }
        public List<(double At, Phase To)> Phases { get; set; }
        public List<(double At, int Characters)> Lines { get; set; }
        public double End { get; set; }

        public Triggers(
            List<double> turns, List<(double At, int Characters)> codes, List<double> tests, List<(double At, Phase To)> phases,
            List<(double At, int Characters)> lines, double end)
        {
            Turns = turns; Codes = codes; Tests = tests; Phases = phases; Lines = lines; End = end;
        }

        /// A new value on each read: a record is a reference, and Swift's `static let` a value.
        public static Triggers Session => new(
            turns: [.. RecordedInterview1.CandidateTurns], codes: [.. RecordedInterview1.CodeSnapshots], tests: [.. RecordedInterview1.TestRuns],
            phases: [.. RecordedInterview1.PhaseChanges], lines: [.. RecordedInterview1.FinishedLines], end: RecordedInterview1.End);

        /// The session played back to back until `minutes` have passed: an interview of that
        /// length at the session's pace.
        public Triggers Repeated(double toMinutes)
        {
            var total = toMinutes * 60;
            var @out = new Triggers([], [], [], [], [], total);
            var offset = 0.0;
            while (offset < total)
            {
                var o = offset;
                @out.Turns.AddRange(Turns.Select(x => x + o).Where(x => x <= total));
                @out.Codes.AddRange(Codes.Select(x => (x.At + o, x.Characters)).Where(x => x.Item1 <= total));
                @out.Tests.AddRange(Tests.Select(x => x + o).Where(x => x <= total));
                @out.Phases.AddRange(Phases.Select(x => (x.At + o, x.To)).Where(x => x.Item1 <= total));
                @out.Lines.AddRange(Lines.Select(x => (x.At + o, x.Characters)).Where(x => x.Item1 <= total));
                offset += End;
            }
            return @out;
        }
    }

    internal static readonly double RunSeconds = MedianRunSeconds();

    private static double MedianRunSeconds()
    {
        var s = RecordedInterview1.ThinkerRuns.Select(r => r.Seconds).Order().ToList();
        return (s[s.Count / 2 - 1] + s[s.Count / 2]) / 2;
    }

    private enum Kind { Turn, Code, Test, Phase }

    /// When the thinker would have started, and why, as the engine drives `ThinkerCadence`:
    /// requests at the triggers' times, a check on every tick, one run in flight.
    internal static List<(double At, List<ThinkerUpdate.Reason> Reasons)> Replay(Triggers t, ThinkerSchedule schedule)
    {
        var events = new List<(double At, Kind Kind, Phase To)>();
        events.AddRange(t.Turns.Select(x => (x, Kind.Turn, Phase.NotStarted)));
        events.AddRange(t.Codes.Select(x => (x.At, Kind.Code, Phase.NotStarted)));
        events.AddRange(t.Tests.Select(x => (x, Kind.Test, Phase.NotStarted)));
        events.AddRange(t.Phases.Select(x => (x.At, Kind.Phase, x.To)));
        events = events.Select((e, i) => (e, i)).OrderBy(x => x.e.At).ThenBy(x => x.i).Select(x => x.e).ToList();
        var cadence = new ThinkerCadence(schedule);
        var phase = Phase.Clarify;
        int codeVersion = 0, codeSent = 0;
        double? busyUntil = null;
        var runs = new List<(double At, List<ThinkerUpdate.Reason> Reasons)>();
        void Check(double now)
        {
            if (busyUntil is { } b && now >= b) busyUntil = null;
            var decision = cadence.Check(at: now, inFlight: busyUntil is not null, phase: phase, codeUnsent: codeVersion != codeSent);
            if (decision is ThinkerCadence.Decision.Run run)
            {
                runs.Add((now, run.Reasons));
                busyUntil = now + RunSeconds;
                codeSent = codeVersion;
            }
        }
        var tick = new EngineSettings().TickInterval;
        var next = 0;
        var i = 0;
        while (i * tick <= t.End)
        {
            var now = i * tick;
            while (next < events.Count && events[next].At <= now)
            {
                var e = events[next];
                next += 1;
                switch (e.Kind)
                {
                    case Kind.Turn:
                        cadence.Request(ThinkerUpdate.Reason.CandidateTurn, at: e.At, delay: schedule.TurnDebounce);
                        break;
                    case Kind.Code:
                        codeVersion += 1;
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
                }
            }
            Check(now);
            i += 1;
        }
        return runs;
    }

    /// The thinker's tokens, fitted to the session. Its history is append-only, so each call reads
    /// everything before it from the cache and writes its own update plus the previous notebook
    /// (kept with its thinking). The update is a fixed `header` plus the lines finished and the
    /// code changed since the previous call.
    internal sealed record TokenModel
    {
        public double FirstWrite { get; set; }
        public double Output { get; set; }
        public double Header { get; set; }

        public TokenModel(double firstWrite, double output, double header)
        {
            FirstWrite = firstWrite; Output = output; Header = header;
        }

        public static double Content(Triggers t, double after, double through)
        {
            var lines = t.Lines.Where(l => l.At > after && l.At <= through).Aggregate(0.0, (sum, l) => sum + l.Characters) / 4;
            var code = t.Codes.Where(c => c.At > after && c.At <= through).Select(c => (double?)(c.Characters / 3.5)).LastOrDefault() ?? 0;
            return lines + code;
        }

        public static TokenModel Fitted => fitted.Value;

        private static readonly Lazy<TokenModel> fitted = new(() =>
        {
            var runs = RecordedInterview1.ThinkerRuns;
            var n = (double)runs.Length;
            var output = (double)runs.Sum(r => r.Output) / n;
            var firstWrite = (double)runs[0].CacheWrite;
            var writes = (double)runs.Sum(r => r.CacheWrite);
            var content = runs.Zip(runs.Skip(1)).Aggregate(0.0, (sum, pair) => sum + Content(Triggers.Session, pair.First.Start, pair.Second.Start));
            return new TokenModel(firstWrite, output, (writes - firstWrite - (n - 1) * output - content) / (n - 1));
        });

        public sealed record EstimateType
        {
            public double Usd { get; set; }
            public double CacheRead { get; set; }
            public double FinalContext { get; set; }
            /// Calls whose prompt is over 100K tokens (counted, not repriced, as `UsageLedger` does).
            /// Only Haiku 5.5 is priced higher there: the pricing page of 30 Oct 2026 gives Sonnet
            /// 5.5 one rate across its 1M window. Still a measure of how large the prompt gets.
            public int OverStandardTier { get; set; }
            /// Tokens written to the cache, sent uncached and generated (filled in by `HistoryModel`).
            public double CacheWrite { get; set; } = 0.0;
            public double Uncached { get; set; } = 0.0;
            public double Output { get; set; } = 0.0;

            public EstimateType(double usd, double cacheRead, double finalContext, int overStandardTier)
            {
                Usd = usd; CacheRead = cacheRead; FinalContext = finalContext; OverStandardTier = overStandardTier;
            }
        }

        public EstimateType Estimate(List<double> starts, Triggers t)
        {
            var price = SessionPrices.Sonnet;
            double context = 0.0, read = 0.0, write = 0.0;
            var over = 0;
            for (var i = 0; i < starts.Count; i++)
            {
                var s = starts[i];
                var w = i == 0 ? FirstWrite : Output + Header + Content(t, starts[i - 1], s);
                if (context + w + 4 > Pricing.StandardContextLimit) over += 1;
                read += context;
                write += w;
                context += w;
            }
            var n = (double)starts.Count;
            var usd = (read * price.CacheReadMultiplier + write * price.CacheWriteMultiplier + 4 * n) * price.InputPerMTok / 1e6
                + n * Output * price.OutputPerMTok / 1e6;
            return new EstimateType(usd, read, context, over);
        }
    }

    /// What each design for the thinker's history would send per run (amendment of
    /// 30 Oct 2026), from the fitted pieces above plus the session's own notebooks
    /// (`RecordedInterview1.notebooks`). Prose is 4 characters a token and code 3.5, as above.
    internal sealed record HistoryModel
    {
        internal abstract record Design
        {
            private Design() { }

            /// Before: one conversation, every reply replayed with its thinking.
            public sealed record Replayed : Design;
            /// (b) One conversation, every reply replayed as its text, the thinking dropped.
            public sealed record TextOnly : Design;
            /// (b) One conversation, every earlier reply replayed as its summary; the latest
            /// notebook in full after the breakpoint.
            public sealed record Summaries : Design;
            /// (c) As before until a prompt would pass `at` tokens, then a fresh conversation
            /// whose first message is the log so far, the latest notebook and the code.
            public sealed record Compacted(double At) : Design;
            /// (a) Chosen: no conversation. The cached log, then the state with the latest notebook.
            public sealed record Stateless : Design;

            public string Description => this switch
            {
                Replayed => "replayed, with thinking (before)",
                TextOnly => "(b) replies replayed without thinking",
                Summaries => "(b) replies replayed as summaries",
                Compacted c => $"(c) compacted past {(int)(c.At / 1000)}K",
                Stateless => "(a) stateless: log + latest notebook",
                _ => throw new InvalidOperationException(),
            };
        }

        public TokenModel Fitted { get; set; }
        /// From output = thinking + characters / charactersPerToken over the session's 67 replies.
        public double CharactersPerToken { get; set; }
        public double Thinking { get; set; }
        /// A notebook replayed as text; carried forward without its evidence and clarifications;
        /// its summary alone.
        public double Text { get; set; }
        public double Carried { get; set; }
        public double Summary { get; set; }
        /// Evidence and clarifications as log lines, per second of interview.
        public double NotesPerSecond { get; set; }
        /// The system prompt: the first call's write less its update.
        public double System { get; set; }

        public HistoryModel(
            TokenModel fitted, double charactersPerToken, double thinking, double text, double carried, double summary,
            double notesPerSecond, double system)
        {
            Fitted = fitted; CharactersPerToken = charactersPerToken; Thinking = thinking; Text = text; Carried = carried;
            Summary = summary; NotesPerSecond = notesPerSecond; System = system;
        }

        /// "[12:34] Interviewer: " in front of each logged line, and a log block's heading.
        public const double PerLine = 5.0;
        public const double BlockHeading = 9.0;
        /// "[0:42] Evidence you recorded (communication, positive): " and " Quote: \"…\"".
        public const double NoteLabelCharacters = 65.0;

        public static HistoryModel Session => session.Value;

        private static readonly Lazy<HistoryModel> session = new(() =>
        {
            var fitted = TokenModel.Fitted;
            var pairs = RecordedInterview1.ThinkerRuns.Select(r => (double)r.Output).Zip(RecordedInterview1.Notebooks.Select(b => (double)b.Characters)).ToList();
            var n = (double)RecordedInterview1.Notebooks.Length;
            var meanOut = pairs.Aggregate(0.0, (sum, p) => sum + p.First) / n;
            var meanChars = pairs.Aggregate(0.0, (sum, p) => sum + p.Second) / n;
            var slope = pairs.Aggregate(0.0, (sum, p) => sum + (p.Second - meanChars) * (p.First - meanOut))
                / pairs.Aggregate(0.0, (sum, p) => sum + (p.Second - meanChars) * (p.Second - meanChars));
            var rate = 1 / slope;
            double Mean(Func<(int Characters, int WithoutNotes, int Notes, int NoteCharacters, int Summary), int> f) =>
                (double)RecordedInterview1.Notebooks.Sum(f) / n;
            var notes = RecordedInterview1.Notebooks.Aggregate(0.0, (sum, b) => sum + (double)b.NoteCharacters + (double)b.Notes * NoteLabelCharacters);
            var firstUpdate = fitted.Header + TokenModel.Content(Triggers.Session, double.NegativeInfinity, RecordedInterview1.ThinkerRuns[0].Start);
            return new HistoryModel(
                fitted, charactersPerToken: rate, thinking: meanOut - meanChars / rate,
                text: Mean(b => b.Characters) / rate, carried: Mean(b => b.WithoutNotes) / rate, summary: Mean(b => b.Summary) / 4,
                notesPerSecond: notes / RecordedInterview1.End, system: fitted.FirstWrite - firstUpdate);
        });

        /// What the stateless log gains between two runs: the lines finished, and the notes of the
        /// notebook written in between (none before the first run).
        public double Logged(Triggers t, double after, double through)
        {
            var lines = t.Lines.Where(l => l.At > after && l.At <= through).ToList();
            var notes = double.IsFinite(after) ? NotesPerSecond * (through - after) / 4 : 0;
            var text = lines.Aggregate(0.0, (sum, l) => sum + l.Characters) / 4 + PerLine * lines.Count + notes;
            return text > 0 ? text + BlockHeading : 0;
        }

        public static double Code(Triggers t, double at) =>
            t.Codes.Where(c => c.At <= at).Select(c => (double?)(c.Characters / 3.5)).LastOrDefault() ?? 0;

        /// - Parameter outputScale: for the stateless thinker re-deriving reasoning it can no longer read.
        public TokenModel.EstimateType Estimate(
            Design design, List<double> starts, Triggers t, ModelPricing price, double outputScale = 1)
        {
            double read = 0.0, write = 0.0, input = 0.0, output = 0.0, prompt = 0.0;
            var over = 0;
            var context = 0.0; // a conversation's cached tokens, system prompt included
            var log = 0.0; // the interview log, as the stateless thinker keeps it
            for (var i = 0; i < starts.Count; i++)
            {
                var s = starts[i];
                var previous = i == 0 ? double.NegativeInfinity : starts[i - 1];
                var content = TokenModel.Content(t, previous, s);
                var added = Logged(t, previous, s);
                log += added;
                var code = Code(t, s);
                switch (design)
                {
                    case Design.Replayed or Design.TextOnly or Design.Summaries:
                    {
                        var reply = design is Design.Replayed ? Fitted.Output : design is Design.TextOnly ? Text : Summary;
                        var w = i == 0 ? Fitted.FirstWrite : reply + Fitted.Header + content;
                        var state = design is Design.Summaries && i > 0 ? Carried : 0;
                        read += context;
                        write += w;
                        input += 4 + state;
                        context += w;
                        prompt = context + 4 + state;
                        break;
                    }
                    case Design.Compacted compacted:
                    {
                        var w = i == 0 ? Fitted.FirstWrite : Fitted.Output + Fitted.Header + content;
                        if (i > 0 && context + w + 4 > compacted.At)
                        {
                            // The system prompt is still cached; the seed is written once.
                            context = System;
                            w = log + Carried + code + Fitted.Header;
                        }
                        read += context;
                        write += w;
                        input += 4;
                        context += w;
                        prompt = context + 4;
                        break;
                    }
                    case Design.Stateless:
                    {
                        var state = Fitted.Header + code + (i == 0 ? 0 : Carried);
                        if (i == 0) { write += System + added; } else { read += System + log - added; write += added; }
                        input += state;
                        prompt = System + log + state;
                        break;
                    }
                }
                output += Fitted.Output * (design is Design.Stateless ? outputScale : 1);
                if (prompt > Pricing.StandardContextLimit) over += 1;
            }
            var usd = (read * price.CacheReadMultiplier + write * price.CacheWriteMultiplier + input) * price.InputPerMTok / 1e6
                + output * price.OutputPerMTok / 1e6;
            return new TokenModel.EstimateType(usd, read, prompt, over) { CacheWrite = write, Uncached = input, Output = output };
        }
    }

    /// Sonnet 5.5's cache reads at 0.05× input, as the pricing page has them on 30 Oct 2026;
    /// `Pricing` and the bundled API guide say 0.1×.
    internal static ModelPricing PricingPage => new(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25);

    /// For each candidate turn, seconds until a notebook that has seen it is ready.
    internal static List<double> NotesLag(List<double> starts, List<double> turns)
    {
        var @out = new List<double>();
        foreach (var t in turns)
        {
            if (starts.Cast<double?>().FirstOrDefault(s => s >= t) is { } first) @out.Add(first + RunSeconds - t);
        }
        return @out;
    }

    /// When the talker answers each candidate turn, how long ago the oldest earlier turn its latest
    /// notebook hasn't seen ended (0 when it has seen them all).
    internal static List<double> Unseen(List<double> starts, List<double> turns)
    {
        var @out = new List<double>();
        for (var k = 0; k < turns.Count; k++)
        {
            var t = turns[k];
            var seen = starts.Cast<double?>().LastOrDefault(s => s + RunSeconds <= t);
            if (seen is not { } seenAt) continue;
            var oldest = turns.Take(k).Cast<double?>().FirstOrDefault(x => x > seenAt);
            @out.Add(oldest is { } o ? t - o : 0);
        }
        return @out;
    }

    internal static double Percentile(List<double> xs, double p)
    {
        var s = xs.Order().ToList();
        return s[Math.Min(s.Count - 1, (int)(s.Count * p))];
    }

    private static void Print(string line) => TestContext.Current.TestOutputHelper?.WriteLine(line);
    private static string Inv(FormattableString s) => FormattableString.Invariant(s);

    [Fact]
    public void TheReplayReproducesTheSession()
    {
        var before = new ThinkerSchedule { MinTurnInterval = 0 };
        var runs = Replay(Triggers.Session, before);
        Assert.Equal(66, runs.Count); // the session made 67 calls
        var real = RecordedInterview1.ThinkerRuns.Select(r => r.Start).ToList();
        Assert.True(runs.Take(20).Zip(real).All(p => Math.Abs(p.First.At - p.Second) < 1), "the first 20 starts within a second");

        // The session's own bill, and the token model on its own call times.
        var price = SessionPrices.Sonnet;
        var bill = RecordedInterview1.ThinkerRuns.Aggregate(0.0, (sum, r) =>
            sum + (r.CacheRead * price.CacheReadMultiplier + r.CacheWrite * price.CacheWriteMultiplier + 4)
                * price.InputPerMTok / 1e6 + r.Output * price.OutputPerMTok / 1e6);
        Assert.True(Math.Abs(bill - 1.387) < 0.001);
        var model = TokenModel.Fitted;
        var modelled = model.Estimate(real, Triggers.Session);
        var realRead = (double)RecordedInterview1.ThinkerRuns.Sum(r => r.CacheRead);
        Assert.True(Math.Abs(modelled.CacheRead / realRead - 1) < 0.02);
        Assert.True(Math.Abs(modelled.Usd - bill) < 0.02);
        Assert.True(model.Header > 100 && model.Header < 300, $"{model.Header}");
    }

    /// 20 s: the knee. Below it the cost falls slowly; above it the notes the talker answers from
    /// fall a second turn behind much more often (docs/mac/modules/core.md has the table).
    [Fact]
    public void ATwentySecondIntervalHalvesTheThinkersCost()
    {
        var before = new ThinkerSchedule { MinTurnInterval = 0 };
        var after = new ThinkerSchedule();
        Assert.Equal(20, after.MinTurnInterval);
        var model = TokenModel.Fitted;

        var session = Replay(Triggers.Session, after);
        Assert.Equal(41, session.Count);
        // Test runs, phase changes and the first turn still go at once.
        Assert.True(Math.Abs(session[0].At - (RecordedInterview1.CandidateTurns[0] + 1)) < 0.3);
        var test = RecordedInterview1.TestRuns[0];
        Assert.Contains(session, r => r.Reasons.Contains(ThinkerUpdate.Reason.TestRun) && Math.Abs(r.At - test) < 0.3);

        // A 45-minute interview at this session's pace.
        var longTriggers = Triggers.Session.Repeated(45);
        var was = model.Estimate(Replay(longTriggers, before).Select(r => r.At).ToList(), longTriggers);
        var now = model.Estimate(Replay(longTriggers, after).Select(r => r.At).ToList(), longTriggers);
        Assert.True(Replay(longTriggers, before).Count == 203 && Replay(longTriggers, after).Count == 128);
        Assert.True(Math.Abs(was.Usd - 7.13) < 0.01 && Math.Abs(now.Usd - 3.52) < 0.01, $"{was.Usd} → {now.Usd}");
        Assert.True(was.OverStandardTier > 100 && now.OverStandardTier < 50, $"{was.OverStandardTier} → {now.OverStandardTier}");

        // How stale the talker's notes get.
        var starts = session.Select(r => r.At).ToList();
        var lag = NotesLag(starts, [.. RecordedInterview1.CandidateTurns]);
        Assert.True(lag.Max() < 27, $"a turn is in the notes within {lag.Max()} s");
        var behind = Unseen(starts, [.. RecordedInterview1.CandidateTurns]);
        Assert.True(Percentile(behind, 0.9) < 14 && behind.Max() < 19);
    }

    /// The table in docs/mac/modules/core.md.
    [Fact]
    public void IntervalTable()
    {
        var model = TokenModel.Fitted;
        var longTriggers = Triggers.Session.Repeated(45);
        foreach (var interval in new[] { 0.0, 10, 15, 20, 25, 30, 45, 60 })
        {
            var s = new ThinkerSchedule { MinTurnInterval = interval };
            var starts = Replay(Triggers.Session, s).Select(r => r.At).ToList();
            var longRuns = Replay(longTriggers, s).Select(r => r.At).ToList();
            var e = model.Estimate(longRuns, longTriggers);
            var lag = NotesLag(starts, [.. RecordedInterview1.CandidateTurns]);
            var behind = Unseen(starts, [.. RecordedInterview1.CandidateTurns]);
            var stateless = HistoryModel.Session.Estimate(new HistoryModel.Design.Stateless(), longRuns, longTriggers, SessionPrices.Sonnet);
            Print(Inv($"interval {interval,2:F0} s: session {starts.Count,2} runs, ${model.Estimate(starts, Triggers.Session).Usd:F2} | 45 min {longRuns.Count,3} runs, ${e.Usd:F2}, final context {e.FinalContext / 1000,3:F0}K, {e.OverStandardTier,3} over 100K")
                + Inv($" | turn in notes median {Percentile(lag, 0.5),4:F1} max {lag.Max(),4:F1} s | unseen at reply p90 {Percentile(behind, 0.9),4:F1} max {behind.Max(),4:F1} s | stateless 45 min ${stateless.Usd:F2}"));
        }
    }
}

/// The measurement behind what the thinker is sent (amendment of 30 Oct 2026; the table
/// in docs/mac/modules/core.md § What the thinker is sent): the same replay at the 20 s cadence,
/// priced for each history design.
public class ThinkerHistoryReplayTests
{
    private static List<double> Starts(ThinkerCadenceReplayTests.Triggers t) =>
        ThinkerCadenceReplayTests.Replay(t, new ThinkerSchedule()).Select(r => r.At).ToList();

    private static void Print(string line) => TestContext.Current.TestOutputHelper?.WriteLine(line);
    private static string Inv(FormattableString s) => FormattableString.Invariant(s);

    /// Each replayed reply is mostly notebook, not thinking: dropping only the thinking would
    /// shrink what the history grows by each run by about an eighth.
    [Fact]
    public void RepliesAreMostlyNotebook()
    {
        var m = ThinkerCadenceReplayTests.HistoryModel.Session;
        Assert.True(Math.Abs(m.CharactersPerToken - 3.0) < 0.1, $"{m.CharactersPerToken}");
        Assert.True(Math.Abs(m.Thinking - 137) < 5, $"{m.Thinking}");
        Assert.True(Math.Abs(m.Text - 725) < 10 && Math.Abs(m.Carried - 620) < 10, $"{m.Text} {m.Carried}");
        Assert.True(Math.Abs(m.System - 10_920) < 50, $"{m.System}");
    }

    [Fact]
    public void TheStatelessThinkerCostsLinearly()
    {
        var m = ThinkerCadenceReplayTests.HistoryModel.Session;
        var price = SessionPrices.Sonnet;
        var longTriggers = ThinkerCadenceReplayTests.Triggers.Session.Repeated(45);
        var starts = Starts(longTriggers);
        Assert.Equal(128, starts.Count);

        // The design model reproduces the fitted one for the old history.
        var before = m.Estimate(new ThinkerCadenceReplayTests.HistoryModel.Design.Replayed(), starts, longTriggers, price);
        Assert.True(Math.Abs(before.Usd - ThinkerCadenceReplayTests.TokenModel.Fitted.Estimate(starts, longTriggers).Usd) < 1e-9);
        Assert.True(Math.Abs(before.Usd - 3.52) < 0.01 && before.OverStandardTier == 46);

        var after = m.Estimate(new ThinkerCadenceReplayTests.HistoryModel.Design.Stateless(), starts, longTriggers, price);
        Assert.True(Math.Abs(after.Usd - 1.95) < 0.01, $"{after.Usd}");
        Assert.True(after.OverStandardTier == 0 && after.FinalContext < 35_000, $"{after.FinalContext}");
        // Still below the old cost if the thinker, without its earlier reasoning, wrote over twice as much.
        Assert.True(m.Estimate(new ThinkerCadenceReplayTests.HistoryModel.Design.Stateless(), starts, longTriggers, price, outputScale: 2.4).Usd < before.Usd);

        // Twice the interview costs a little over twice as much (the log it reads grows); before,
        // three times as much.
        var doubleTriggers = ThinkerCadenceReplayTests.Triggers.Session.Repeated(90);
        var doubleStarts = Starts(doubleTriggers);
        var ratioAfter = m.Estimate(new ThinkerCadenceReplayTests.HistoryModel.Design.Stateless(), doubleStarts, doubleTriggers, price).Usd / after.Usd;
        var ratioBefore = m.Estimate(new ThinkerCadenceReplayTests.HistoryModel.Design.Replayed(), doubleStarts, doubleTriggers, price).Usd / before.Usd;
        Assert.True(ratioAfter < 2.35 && ratioBefore > 3, $"{ratioAfter} {ratioBefore}");

        // Cheaper than every other design considered, at either length.
        ThinkerCadenceReplayTests.HistoryModel.Design[] others =
        [
            new ThinkerCadenceReplayTests.HistoryModel.Design.TextOnly(), new ThinkerCadenceReplayTests.HistoryModel.Design.Summaries(),
            new ThinkerCadenceReplayTests.HistoryModel.Design.Compacted(60_000), new ThinkerCadenceReplayTests.HistoryModel.Design.Compacted(30_000),
        ];
        foreach (var d in others)
        {
            Assert.True(m.Estimate(d, starts, longTriggers, price).Usd > after.Usd, d.Description);
            Assert.True(m.Estimate(d, doubleStarts, doubleTriggers, price).Usd > after.Usd * ratioAfter, d.Description);
        }
    }

    /// The table in docs/mac/modules/core.md.
    [Fact]
    public void DesignTable()
    {
        var m = ThinkerCadenceReplayTests.HistoryModel.Session;
        var list = SessionPrices.Sonnet;
        var session = ThinkerCadenceReplayTests.Triggers.Session;
        var longTriggers = session.Repeated(45);
        var doubleTriggers = session.Repeated(90);
        var starts = Starts(session);
        var longStarts = Starts(longTriggers);
        var doubleStarts = Starts(doubleTriggers);
        ThinkerCadenceReplayTests.HistoryModel.Design[] designs =
        [
            new ThinkerCadenceReplayTests.HistoryModel.Design.Replayed(), new ThinkerCadenceReplayTests.HistoryModel.Design.TextOnly(),
            new ThinkerCadenceReplayTests.HistoryModel.Design.Summaries(), new ThinkerCadenceReplayTests.HistoryModel.Design.Compacted(60_000),
            new ThinkerCadenceReplayTests.HistoryModel.Design.Compacted(30_000), new ThinkerCadenceReplayTests.HistoryModel.Design.Stateless(),
        ];
        foreach (var d in designs)
        {
            var e = m.Estimate(d, longStarts, longTriggers, list);
            Print(FormattableString.Invariant(
                $"{d.Description,-40} session ${m.Estimate(d, starts, session, list).Usd:F2} | 45 min ${e.Usd:F2} (cache reads at 0.05×: ${m.Estimate(d, longStarts, longTriggers, ThinkerCadenceReplayTests.PricingPage).Usd:F2}), final {e.FinalContext / 1000,3:F0}K, {e.OverStandardTier,2} over 100K | 90 min ${m.Estimate(d, doubleStarts, doubleTriggers, list).Usd:F2}"));
        }
        foreach (var scale in new[] { 1.0, 1.25, 1.5 })
        {
            Print(FormattableString.Invariant(
                $"stateless, output ×{scale:F2}: 45 min ${m.Estimate(new ThinkerCadenceReplayTests.HistoryModel.Design.Stateless(), longStarts, longTriggers, list, outputScale: scale).Usd:F2}"));
        }
        var s = m.Estimate(new ThinkerCadenceReplayTests.HistoryModel.Design.Stateless(), longStarts, longTriggers, list);
        var perToken = list.InputPerMTok / 1e6;
        var systemReads = m.System * (longStarts.Count - 1);
        Print(FormattableString.Invariant(
            $"stateless 45 min: system reads ${systemReads * list.CacheReadMultiplier * perToken:F2}, log reads ${(s.CacheRead - systemReads) * list.CacheReadMultiplier * perToken:F2}, state ${s.Uncached * perToken:F2}, writes ${s.CacheWrite * list.CacheWriteMultiplier * perToken:F2}, output ${s.Output * list.OutputPerMTok / 1e6:F2}; log {(s.CacheWrite - m.System) / 1000:F1}K, notes {m.NotesPerSecond * 2700 / 4 / 1000:F1}K"));
    }
}

/// The table the session's own bill and the documented replays used (Sonnet cache reads at
/// 0.1×, before `Pricing` was corrected to the pricing page): the replays reproduce the
/// session's recorded $1.387 with it, and their before/after figures stay comparable.
internal static class SessionPrices
{
    public static ModelPricing Sonnet => new(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1.25);
}
