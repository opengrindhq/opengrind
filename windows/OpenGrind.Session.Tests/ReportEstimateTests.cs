using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// The report's cost estimate: tokens × the report model's price, unknown and local prices.
public class ReportEstimateTests
{
    private static readonly RoleModel Opus = new("claude-opus-5-5", Effort.High, ModelProvider.Anthropic);

    internal static ReportInput Input() => new(
        new InterviewConfig(Fixtures.Dossier()),
        [
            new TranscriptEntry(Speaker.Interviewer, "Walk me through your approach.", 0, end: 2),
            new TranscriptEntry(Speaker.Candidate, "I'd keep the running minimum and the best profit so far.", 3, end: 8),
        ],
        [new CodeSnapshot(300, "def f(prices):\n    return 0\n")],
        [new TestRunRecord(320, "x", Fixtures.PassingRun)],
        [], null, [new PhaseMark(Phase.Intro, 0)], 0,
        EndReason.UserEnded, 600);

    [Fact]
    public void IsTheTokensTimesTheModelsPrice()
    {
        var estimate = ReportCostEstimator.Estimate(12_000, Opus);
        // Output at high: 400 + 12,000 / 4 = 3,400. Opus: $4 in, $20 out per million.
        Assert.Equal(3_400, estimate.OutputTokens);
        var price = Assert.IsType<ReportCostEstimate.PriceType.Dollars>(estimate.Price);
        Assert.True(Math.Abs(price.Typical - (12_000 * 4 + 3_400 * 20) / 1_000_000.0) < 1e-9);
        Assert.True(Math.Abs(price.Low - (12_000 * 4 + 2_720 * 20) / 1_000_000.0) < 1e-9);
        Assert.True(Math.Abs(price.High - (12_000 * 4 + 4_420 * 20) / 1_000_000.0) < 1e-9);
        Assert.Equal("Claude Opus 5.5", estimate.ModelName);
        Assert.Equal("about $0.12", estimate.Short);
        Assert.Equal("Write the report (about $0.12)", estimate.ButtonTitle());
        Assert.Equal("Claude Opus 5.5 · $0.10–$0.14", estimate.Detail); // the model and the price, not the tokens behind them
    }

    [Fact]
    public void EffortScalesTheOutputAndACheaperModelCostsLess()
    {
        var low = ReportCostEstimator.Estimate(12_000, new RoleModel("claude-opus-5-5", Effort.Low));
        var max = ReportCostEstimator.Estimate(12_000, new RoleModel("claude-opus-5-5", Effort.Max));
        Assert.Equal(1_700, low.OutputTokens);
        Assert.Equal(6_800, max.OutputTokens);
        var sonnet = Assert.IsType<ReportCostEstimate.PriceType.Dollars>(
            ReportCostEstimator.Estimate(12_000, new RoleModel("claude-sonnet-5-5", Effort.High)).Price);
        var opus = Assert.IsType<ReportCostEstimate.PriceType.Dollars>(ReportCostEstimator.Estimate(12_000, Opus).Price);
        Assert.True(Math.Abs(sonnet.Typical - opus.Typical / 2) < 1e-9, "Sonnet is half Opus's price on both sides");
    }

    [Fact]
    public void AModelWithoutAPriceSaysSo()
    {
        var groq = ReportCostEstimator.Estimate(12_000, new RoleModel("llama-3.3-70b-versatile", Effort.High, ModelProvider.Groq));
        Assert.Equal(new ReportCostEstimate.PriceType.Unknown(), groq.Price);
        Assert.Equal("price unknown", groq.Short);
        Assert.Equal("Write the report", groq.ButtonTitle()); // no made-up number on the button
        Assert.Contains("no price known", groq.Detail);

        // A custom server elsewhere is unknown even for an id `Pricing` knows: it may bill anything.
        var servers = new ProviderSettings { LocalBaseURL = "https://inference.example.com/v1" };
        var custom = ReportCostEstimator.Estimate(12_000, new RoleModel("claude-opus-5-5", Effort.High, ModelProvider.Custom), servers);
        Assert.Equal(new ReportCostEstimate.PriceType.Unknown(), custom.Price);
    }

    [Fact]
    public void AModelOnThisMacIsFree()
    {
        foreach (var provider in new[] { ModelProvider.Ollama, ModelProvider.LmStudio })
        {
            var local = ReportCostEstimator.Estimate(12_000, new RoleModel("qwen3:4b", Effort.High, provider));
            Assert.Equal(new ReportCostEstimate.PriceType.OnThisMac(), local.Price);
            Assert.Equal("free, runs on your PC", local.Short);
            Assert.Equal("Write the report (free)", local.ButtonTitle());
        }
        // The custom server's default address is this PC.
        var custom = ReportCostEstimator.Estimate(12_000, new RoleModel("mlx-community/Qwen3-4B", Effort.High, ModelProvider.Custom));
        Assert.Equal(new ReportCostEstimate.PriceType.OnThisMac(), custom.Price);
    }

    [Fact]
    public void PromptTokensCountTheWholeRequest()
    {
        var generator = new OpenGrindSettings().ReportGenerator();
        var input = Input();
        var tokens = ReportCostEstimator.PromptTokens(input, generator);
        var request = generator.Request(input);
        var text = string.Concat(request.System.Select(s => s.Text)).Length + string.Concat(request.Messages.Select(m => m.Text)).Length;
        Assert.True(tokens > text / 4, "the schema and the overhead are counted too");

        var longer = input with { Transcript = [.. input.Transcript, .. Enumerable.Repeat(input.Transcript[^1], 40)] };
        Assert.True(ReportCostEstimator.PromptTokens(longer, generator) > tokens + 500);
    }

    [Fact]
    public void TinyAmountsDontRoundToZero()
    {
        Assert.Equal("<$0.01", ReportCostEstimate.Dollars(0.001));
        Assert.Equal("$0.12", ReportCostEstimate.Dollars(0.123));
    }

    /// The fit against real reports. Runs only with `OPENGRIND_REPORT_CALIBRATION` pointing at a
    /// copy of a sessions folder (each session's `report-input.json` and `events.jsonl`); prints
    /// each report's estimated and real tokens and cost. Never pointed at the live folder.
    [Fact]
    public void CalibrationAgainstRealReports()
    {
        var folder = Environment.GetEnvironmentVariable("OPENGRIND_REPORT_CALIBRATION");
        Assert.SkipWhen(folder is null, "runs only with OPENGRIND_REPORT_CALIBRATION set");
        var generator = new OpenGrindSettings().ReportGenerator();
        var rows = new List<string>();
        var inputErrors = new List<double>();
        var costErrors = new List<double>();
        foreach (var directory in Directory.GetDirectories(folder!).Order(StringComparer.Ordinal))
        {
            ReportInput input;
            string[] log;
            try
            {
                input = SessionJSON.Read(Path.Combine(directory, "report-input.json"), CoreJson.Default.ReportInput);
                log = File.ReadAllLines(Path.Combine(directory, "events.jsonl"));
            }
            catch { continue; }
            var calls = log.Where(l => l.Length > 0).Select(line =>
            {
                try { return System.Text.Json.JsonSerializer.Deserialize(line, CoreJson.Default.SessionEvent)?.Kind; } catch { return null; }
            }).OfType<SessionEvent.KindType.ModelCall>().Where(c => c.Purpose == ChatRequest.PurposeType.Report).ToList();
            if (calls.Count == 0) continue;
            var (model, usage) = (calls[^1].Model, calls[^1].Usage);
            var tokens = ReportCostEstimator.PromptTokens(input, generator);
            var estimate = ReportCostEstimator.Estimate(tokens, new RoleModel(model, Effort.High));
            var realInput = usage.InputTokens + usage.CacheReadTokens + usage.CacheWriteTokens;
            var realCost = Pricing.Cost(usage, model) ?? 0;
            if (estimate.Price is not ReportCostEstimate.PriceType.Dollars(var low, var typical, var high)) continue;
            inputErrors.Add((double)(tokens - realInput) / realInput);
            costErrors.Add((typical - realCost) / realCost);
            rows.Add(string.Create(System.Globalization.CultureInfo.InvariantCulture,
                $"{Path.GetFileName(directory)}  in {realInput} est {tokens} ({100 * inputErrors[^1]:+0;-0}%)  out {usage.OutputTokens} est {estimate.OutputTokens} " +
                $"({100.0 * (estimate.OutputTokens - usage.OutputTokens) / usage.OutputTokens:+0;-0}%)  cost ${realCost:F3} est ${typical:F3} " +
                $"({100 * costErrors[^1]:+0;-0}%) range ${low:F3}–${high:F3} {(realCost >= low && realCost <= high ? "inside" : "OUTSIDE")}"));
        }
        static double MeanAbs(List<double> xs) => xs.Select(Math.Abs).Sum() / Math.Max(xs.Count, 1);
        Console.WriteLine($"Report estimate calibration, {rows.Count} reports\n" + string.Join("\n", rows)
            + string.Create(System.Globalization.CultureInfo.InvariantCulture, $"\nmean |input error| {100 * MeanAbs(inputErrors):F1}%, mean |cost error| {100 * MeanAbs(costErrors):F1}%"));
        Assert.NotEmpty(rows);
    }
}
