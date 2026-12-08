using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Estimated model spend for one interview, per purpose (talker, thinker, report, warm-up).
public sealed record CostSummary
{
    public sealed record Line
    {
        [JsonRequired] public ChatRequest.PurposeType Purpose { get; set; }
        [JsonRequired] public int Calls { get; set; }
        [JsonRequired] public Usage Usage { get; set; } = new();
        [JsonRequired] public double CostUSD { get; set; }
        /// Model ids used for this purpose, in first-use order.
        [JsonRequired] public List<string> Models { get; set; } = [];

        public Line(ChatRequest.PurposeType purpose, int calls, Usage usage, double costUSD, List<string> models)
        {
            Purpose = purpose; Calls = calls; Usage = usage; CostUSD = costUSD; Models = models;
        }

        [JsonConstructor] internal Line() { }
    }

    /// Talker, thinker, report, then anything else.
    [JsonRequired] public List<Line> Lines { get; set; } = [];
    [JsonRequired] public double TotalUSD { get; set; }
    /// Models without a price (a local server); their calls count as free.
    [JsonRequired] public List<string> UnpricedModels { get; set; } = [];
    /// Calls whose prompt was over 100K tokens, which the provider prices higher than estimated.
    [JsonRequired] public int CallsOverStandardContext { get; set; }

    /// What the estimate leaves out, for the report screen.
    public const string Caveat = "Estimated from list prices. Requests cancelled mid-stream (speculative starts, "
        + "replies cut short) are billed for their input but not counted here, so the real cost is somewhat higher.";

    public CostSummary(UsageLedger ledger)
    {
        Lines = ledger.ByPurpose
            .Select(pair => new Line(pair.Key, pair.Value.Calls, pair.Value.Usage, pair.Value.CostUSD, [.. pair.Value.Models]))
            .OrderBy(line => Rank(line.Purpose))
            .ToList();
        TotalUSD = ledger.TotalCostUSD;
        UnpricedModels = ledger.UnpricedModels.Order(StringComparer.Ordinal).ToList();
        CallsOverStandardContext = ledger.CallsOverStandardContext;
    }

    [JsonConstructor] internal CostSummary() { }

    public static CostSummary Empty => new(new UsageLedger());

    /// Adds one model call to a summary that was already built: a report written later from History, whose session's ledger is gone
    /// (only this summary was saved in `outcome.json`). Priced exactly as `UsageLedger` prices a call.
    public void Record(Usage usage, string model, ChatRequest.PurposeType purpose)
    {
        var call = new UsageLedger();
        call.Record(usage, model, purpose);
        var cost = call.TotalCostUSD;
        var lines = Lines.ToList();
        var index = lines.FindIndex(line => line.Purpose == purpose);
        if (index >= 0)
        {
            var line = lines[index];
            var models = line.Models.Contains(model) ? line.Models : [.. line.Models, model];
            lines[index] = line with { Calls = line.Calls + 1, Usage = line.Usage + usage, CostUSD = line.CostUSD + cost, Models = models };
        }
        else
        {
            lines.Add(new Line(purpose, 1, usage, cost, [model]));
            lines = lines.OrderBy(l => Rank(l.Purpose)).ToList();
        }
        Lines = lines;
        TotalUSD += cost;
        UnpricedModels = UnpricedModels.Union(call.UnpricedModels).Order(StringComparer.Ordinal).ToList();
        CallsOverStandardContext += call.CallsOverStandardContext;
    }

    /// Talker, thinker, report, then anything else.
    private static int Rank(ChatRequest.PurposeType purpose)
    {
        ChatRequest.PurposeType[] order =
        [
            ChatRequest.PurposeType.Talker, ChatRequest.PurposeType.Thinker, ChatRequest.PurposeType.Report,
            ChatRequest.PurposeType.Warmup, ChatRequest.PurposeType.SimulatedCandidate, ChatRequest.PurposeType.Other,
        ];
        var index = Array.IndexOf(order, purpose);
        return index >= 0 ? index : order.Length;
    }
}

/// How quickly the interviewer answered, from the engine's per-turn latency records.
///
/// Only replies to the candidate count (`candidateTurn` and `typed` triggers): the intro, nudges and cut-ins have no "candidate
/// stopped talking" moment, and mixing them in would make the number mean something else. Totals run from the candidate's silence
/// (or the end of their typed turn) to the first audio of the reply, or to the first sentence shown in text mode; see
/// `TurnLatency.Total`.
public sealed record LatencySummary
{
    /// Median duration of one pipeline stage (the time from the previous recorded point to this one).
    public sealed record Stage
    {
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public double Median { get; set; }
        /// Turns that recorded this stage.
        [JsonRequired] public int Count { get; set; }

        public Stage(string name, double median, int count) { Name = name; Median = median; Count = count; }

        [JsonConstructor] internal Stage() { }
    }

    /// Replies with a measured total.
    [JsonRequired] public int MeasuredTurns { get; set; }
    public double? MedianTotal { get; set; }
    public double? P90Total { get; set; }
    public double? WorstTotal { get; set; }
    /// Request sent → first text token: the talker's network plus model time.
    public double? MedianTimeToFirstToken { get; set; }
    /// In pipeline order.
    [JsonRequired] public List<Stage> Stages { get; set; } = [];
    /// The connection warm-up round trip before the interview, a network baseline.
    public double? ConnectionRoundTrip { get; set; }

    public static readonly HashSet<string> ReplyTriggers = ["candidateTurn", "typed"];

    public LatencySummary(List<TurnLatency> turns, double? connectionRoundTrip = null)
    {
        var replies = turns.Where(t => ReplyTriggers.Contains(t.Trigger)).ToList();
        var totals = replies.Where(t => t.Total is not null).Select(t => t.Total!.Value).Order().ToList();
        MeasuredTurns = totals.Count;
        MedianTotal = Percentile(totals, 0.5);
        P90Total = Percentile(totals, 0.9);
        WorstTotal = totals.Count > 0 ? totals[^1] : null;
        MedianTimeToFirstToken = Percentile(
            replies.Where(t => t.RequestSentAt is not null && t.FirstTokenAt is not null)
                .Select(t => t.FirstTokenAt!.Value - t.RequestSentAt!.Value).Order().ToList(), 0.5);

        var byName = new Dictionary<string, List<double>>();
        var order = new List<string>();
        foreach (var turn in replies)
        {
            foreach (var (name, seconds) in turn.Stages)
            {
                if (!byName.TryGetValue(name, out var values))
                {
                    order.Add(name);
                    byName[name] = values = [];
                }
                values.Add(seconds);
            }
        }
        string[] canonical = ["pause detected", "end of turn", "request sent", "first byte", "first token", "first sentence", "to speech", "first audio"];
        int Place(string name) { var i = Array.IndexOf(canonical, name); return i >= 0 ? i : canonical.Length; }
        // A stable sort, as Swift's is.
        order = order.Select((name, i) => (name, i)).OrderBy(p => Place(p.name)).ThenBy(p => p.i).Select(p => p.name).ToList();
        Stages = order.Select(name => Percentile(byName[name].Order().ToList(), 0.5) is { } median ? new Stage(name, median, byName[name].Count) : null)
            .Where(s => s is not null).Select(s => s!).ToList();
        ConnectionRoundTrip = connectionRoundTrip;
    }

    [JsonConstructor] internal LatencySummary() { }

    public static LatencySummary Empty => new([]);

    /// Nearest-rank percentile of sorted values.
    internal static double? Percentile(List<double> sorted, double p)
    {
        if (sorted.Count == 0) return null;
        var rank = (int)Math.Ceiling(p * sorted.Count);
        return sorted[Math.Min(Math.Max(rank, 1), sorted.Count) - 1];
    }
}

/// The session's event sink: appends every event to `events.jsonl` and keeps the latency records for the summary.
///
/// Events arriving after `Close()` are dropped: engine tasks that were already in flight when
/// the interview ended can still log, and writing to a closed file raises.
internal sealed class SessionRecorder : ISessionEventSink
{
    private readonly JSONLinesEventSink? file;
    private readonly Lock gate = new();
    private readonly List<TurnLatency> latencyList = [];
    private bool closed;

    /// - Parameter fileURL: `events.jsonl`; null keeps nothing on disk.
    public SessionRecorder(string? fileURL)
    {
        file = fileURL is null ? null : new JSONLinesEventSink(fileURL);
    }

    public void Record(SessionEvent @event)
    {
        // Under the lock, so `Close()` can't slip in between the check and the write.
        lock (gate)
        {
            if (closed) return;
            file?.Record(@event);
            if (@event.Kind is SessionEvent.KindType.Latency latency) latencyList.Add(latency.Turn);
        }
    }

    public List<TurnLatency> Latencies
    {
        get { lock (gate) return [.. latencyList]; }
    }

    public bool IsClosed
    {
        get { lock (gate) return closed; }
    }

    public void Close()
    {
        lock (gate)
        {
            if (closed) return;
            closed = true;
            file?.Close();
        }
    }
}
