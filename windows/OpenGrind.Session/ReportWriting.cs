using OpenGrind.Core;

namespace OpenGrind.Session;

/// The report call, as the session makes it at the end of an interview and as History's
/// "Write Report" makes it later: the answer is fetched, then counted and logged by the caller,
/// then read. A report cut off at the token limit, refused or unreadable is billed in full,
/// and `ReportGenerator.Generate` would throw that completion away when reading fails.
internal sealed record ReportCall(ReportGenerator Generator, IChatModel Model)
{
    /// The model's answer, not yet read. The final whiteboard's picture goes only to a model
    /// that can see it.
    public Task<ChatCompletion> Complete(ReportInput input, CancellationToken cancellationToken = default) =>
        Model.Complete(Generator.Request(input, Model.AcceptsImages(Generator.Model)), cancellationToken);

    /// Reads the answer and copies its quotes from what they cite in the session. A report read
    /// leniently (a near-miss value mapped, a bad entry dropped) is kept, with a notice for the log
    /// that says what was repaired; a citation that names nothing shown is removed, with a notice
    /// that counts them.
    public (Report Report, List<SessionEvent.KindType> Notices) Read(ChatCompletion completion, ReportInput input)
    {
        var report = Generator.Read(completion, input);
        var notices = new List<SessionEvent.KindType>();
        if (report.DecodingRepairs.Count > 0)
        {
            notices.Add(new SessionEvent.KindType.Notice(new EngineNotice(
                input.Elapsed, EngineNotice.KindType.ModelError, $"The report model's answer needed {report.DecodingRepairs.Summary}")));
        }
        if (report.QuoteCheck is { Dropped: > 0 } check)
        {
            notices.Add(new SessionEvent.KindType.Notice(new EngineNotice(
                input.Elapsed, EngineNotice.KindType.ModelError,
                $"The report's quotes: {check.Dropped} of {check.Checked} cited nothing in the session, dropped")));
        }
        return (report, notices);
    }

    /// Learn's summary instead of the report: the same model and settings, its own prompt.
    public Task<ChatCompletion> CompleteSummary(ReportInput input, CancellationToken cancellationToken = default)
    {
        var summary = new LearnSummaryGenerator(Generator);
        return Model.Complete(summary.Request(input, Model.AcceptsImages(Generator.Model)), cancellationToken);
    }

    public (LearnSummary Summary, SessionEvent.KindType? Repairs) ReadSummary(ChatCompletion completion, double elapsed)
    {
        var summary = new LearnSummaryGenerator(Generator).Parse(completion);
        if (summary.DecodingRepairs.Count == 0) return (summary, null);
        return (summary, new SessionEvent.KindType.Notice(new EngineNotice(
            elapsed, EngineNotice.KindType.ModelError, $"The summary model's answer needed {summary.DecodingRepairs.Summary}")));
    }

    /// The call's line in `events.jsonl`, like the engine's model calls, so the log alone
    /// accounts for every billed token.
    public static SessionEvent.KindType LogLine(ChatCompletion completion) =>
        new SessionEvent.KindType.ModelCall(
            ChatRequest.PurposeType.Report, completion.Model, completion.Usage, completion.StopReason, completion.TimeToFirstToken,
            completion.TotalTime);
}

public static class SessionOutcomeReportExtensions
{
    extension(SessionOutcome)
    {
        /// `ReportError` while the report is being written. The outcome is rewritten when the call
        /// returns, so this is only read back if OpenGrind stopped first (a crash, a forced quit).
        public static string ReportPending =>
            "Report pending: OpenGrind stopped while the report was being written. Everything it needs was saved.";

        /// `ReportError` when the report was abandoned because the app quit while it was being
        /// written (`InterviewSession.End(generateReport: false)` while finishing).
        public static string ReportSkippedAtQuit =>
            "Report skipped at quit: OpenGrind quit while the report was being written. Everything it needs was saved.";

        /// An outcome rebuilt from a saved report input, for a session whose `outcome.json` was
        /// never written (a build older than the pending outcome, or a crash while saving). Cost
        /// and latency are unknown and start empty.
        public static SessionOutcome Provisional(ReportInput input, DateTimeOffset endedAt, string? reportError) =>
            new(endedAt, input.EndReason, input.Elapsed,
                input.PhaseTimeline.LastOrDefault(p => p.Phase != Phase.Ended)?.Phase ?? Phase.NotStarted, null,
                reportError, input.TestRuns.Count == 0 ? null : new TestTally(input.TestRuns[^1].Result),
                CostSummary.Empty, LatencySummary.Empty, input.LanguageSwitches is null ? null : input.FinalLanguage);
    }
}

public sealed partial record SessionStore
{
    /// Writes the report for a saved session that has none (History's "Write Report": the
    /// report failed, was skipped, or the app quit), from its `report-input.json`.
    ///
    /// The call is added to the saved cost summary and logged in `events.jsonl` before the
    /// answer is read, and the outcome is saved either way, so a billed report that can't be
    /// read is still counted on disk, with its error. A missing `outcome.json` is rebuilt from
    /// the report input. If the call itself fails nothing is written: nothing is known to have
    /// been billed.
    ///
    /// - Parameter choice: the report model as the settings name it. With it, a call that fails
    ///   outright is saved as the outcome's `ReportFailure` (nothing billed, nothing else
    ///   written), so the report screen can say why after a restart too.
    public async Task<Report> WriteReport(string id, ReportGenerator generator, IChatModel model, RoleModel? choice = null)
    {
        var saved = Load(id);
        var input = saved.ReportInput ?? throw new SessionError.NoReportInput();
        var directory = saved.Directory;
        var outcome = saved.Entry.Outcome ?? SessionOutcome.Provisional(input, saved.Entry.Record.StartedAt.AddSeconds(input.Elapsed), null);
        var call = new ReportCall(generator, model);
        ChatCompletion completion;
        try
        {
            completion = await call.Complete(input).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            if (choice is not null && error is not OperationCanceledException)
            {
                outcome.ReportError = ErrorText.Describe(error);
                outcome.ReportFailure = ModelFailure.Of(error, ModelRole.Report, choice);
                try { directory.WriteOutcome(outcome); } catch { }
            }
            throw;
        }
        outcome.Cost.Record(completion.Usage, completion.Model, ChatRequest.PurposeType.Report);
        directory.Append(ReportCall.LogLine(completion), input.Elapsed);
        try
        {
            var (report, notices) = call.Read(completion, input);
            foreach (var notice in notices) directory.Append(notice, input.Elapsed);
            directory.WriteReport(report);
            outcome.Overall = report.Overall;
            outcome.ReportError = null;
            outcome.ReportFailure = null;
            directory.WriteOutcome(outcome);
            return report;
        }
        catch (Exception error)
        {
            outcome.ReportError = ErrorText.Describe(error);
            outcome.ReportFailure = choice is null ? null : ModelFailure.Of(error, ModelRole.Report, choice);
            try { directory.WriteOutcome(outcome); } catch { }
            throw;
        }
    }

    /// Writes Learn's summary for a saved session that has none (History's "Write summary"),
    /// from its `report-input.json`, the way `WriteReport(id…)` writes a report: counted and
    /// logged before it is read, the outcome saved either way.
    public async Task<LearnSummary> WriteSummary(string id, ReportGenerator generator, IChatModel model, RoleModel? choice = null)
    {
        var saved = Load(id);
        var input = saved.ReportInput ?? throw new SessionError.NoReportInput();
        var directory = saved.Directory;
        var outcome = saved.Entry.Outcome ?? SessionOutcome.Provisional(input, saved.Entry.Record.StartedAt.AddSeconds(input.Elapsed), null);
        var call = new ReportCall(generator, model);
        ChatCompletion completion;
        try
        {
            completion = await call.CompleteSummary(input).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            if (choice is not null && error is not OperationCanceledException)
            {
                outcome.ReportError = ErrorText.Describe(error);
                outcome.ReportFailure = ModelFailure.Of(error, ModelRole.Report, choice);
                try { directory.WriteOutcome(outcome); } catch { }
            }
            throw;
        }
        outcome.Cost.Record(completion.Usage, completion.Model, ChatRequest.PurposeType.Report);
        directory.Append(ReportCall.LogLine(completion), input.Elapsed);
        try
        {
            var (summary, repairs) = call.ReadSummary(completion, input.Elapsed);
            if (repairs is not null) directory.Append(repairs, input.Elapsed);
            directory.WriteSummary(summary);
            outcome.Pattern = summary.PatternName;
            outcome.ReportError = null;
            outcome.ReportFailure = null;
            directory.WriteOutcome(outcome);
            return summary;
        }
        catch (Exception error)
        {
            outcome.ReportError = ErrorText.Describe(error);
            outcome.ReportFailure = choice is null ? null : ModelFailure.Of(error, ModelRole.Report, choice);
            try { directory.WriteOutcome(outcome); } catch { }
            throw;
        }
    }

    /// The learner's earlier problems for Learn's prompts, from History: one per problem, newest
    /// first, at most `limit`, with how each was met in the order Learn, Practice, Interview.
    /// `topics` gives a problem's topics (the catalogue's), when known.
    public static List<PriorProblem> PriorProblems(
        List<SessionHistoryEntry> history, string excluding, Func<string, List<string>>? topics = null, int limit = 12)
    {
        topics ??= _ => [];
        var order = new List<string>();
        var kinds = new Dictionary<string, HashSet<SessionKind>>();
        var titles = new Dictionary<string, string>();
        foreach (var entry in history.Where(e => e.IsComplete && e.Problem.Id != excluding))
        {
            var id = entry.Problem.Id;
            if (!kinds.ContainsKey(id)) { order.Add(id); titles[id] = entry.Problem.Title; kinds[id] = []; }
            kinds[id].Add(entry.Kind);
        }
        var words = new Dictionary<SessionKind, string>
        {
            [SessionKind.Learn] = "learned", [SessionKind.Practice] = "practiced", [SessionKind.Interview] = "interviewed",
        };
        return order.Take(limit).Select(id => new PriorProblem(
            titles.GetValueOrDefault(id, id), topics(id),
            new[] { SessionKind.Learn, SessionKind.Practice, SessionKind.Interview }.Where(k => kinds[id].Contains(k)).Select(k => words.GetValueOrDefault(k)).OfType<string>().ToList())).ToList();
    }
}

public sealed partial record SessionDirectory
{
    /// Appends one line to `events.jsonl` after the interview (its clock reading is 0: there is
    /// no interview clock any more). Best effort, like the session's own log.
    internal void Append(SessionEvent.KindType kind, double elapsed)
    {
        JSONLinesEventSink sink;
        try { sink = new JSONLinesEventSink(EventsURL); }
        catch { return; }
        sink.Record(new SessionEvent(elapsed, 0, kind));
        sink.Close();
    }
}
