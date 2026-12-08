using System.Globalization;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// What writing a session's report is expected to cost, before it is written: the end screen's
/// choice, the finishing screen under "Always write", and History's "Write report".
///
/// The input side is the report request itself (system prompt, the session rendered as the user
/// message, the report's JSON schema) counted in characters; the output side is a typical length
/// for that input. Both were fitted to measured real reports (docs/mac/modules/session.md §
/// Report cost estimate), so this is an estimate of the order of the bill, not the bill.
public sealed partial record ReportCostEstimate
{
    public abstract record PriceType
    {
        private PriceType() { }

        /// List-price dollars: a plausible low, the typical value, a plausible high.
        public sealed record Dollars(double Low, double Typical, double High) : PriceType;
        /// A server on this PC: nothing is billed.
        public sealed record OnThisMac() : PriceType;
        /// The plan pays for it: no figure is shown, since the app never says an amount for the plan.
        public sealed record OnPlan() : PriceType;
        /// No price is known for the model (a custom server elsewhere, a model `Pricing` lacks).
        public sealed record Unknown() : PriceType;
    }

    /// The report model the estimate is for.
    public RoleModel Choice { get; set; }
    /// The model's name as the catalogue gives it ("Claude Opus 5.5"), else its id.
    public string ModelName { get; set; }
    /// Estimated prompt tokens: the whole request, uncached.
    public int InputTokens { get; set; }
    /// Estimated output tokens (thinking included), typical.
    public int OutputTokens { get; set; }
    public PriceType Price { get; set; }
    /// On the plan: what the report or summary uses of it, in the plan's words (`PlanUse.afterLine`). Null until the app sets it, and
    /// when the server gave no estimate.
    public string? PlanLine { get; set; }

    public ReportCostEstimate(RoleModel choice, string modelName, int inputTokens, int outputTokens, PriceType price, string? planLine = null)
    {
        Choice = choice; ModelName = modelName; InputTokens = inputTokens; OutputTokens = outputTokens; Price = price; PlanLine = planLine;
    }

    /// The price in a few words: "about $0.12", "free, runs on your PC", "price unknown".
    public string Short => Price switch
    {
        PriceType.Dollars d => $"about {Dollars(d.Typical)}",
        PriceType.OnThisMac => "free, runs on your PC",
        PriceType.OnPlan => "uses your plan",
        _ => "price unknown",
    };

    /// The button's words: "Write the report (about $0.12)", "Write the report (free)".
    public string ButtonTitle(string verb = "Write the report") => Price switch
    {
        PriceType.Dollars d => $"{verb} (about {Dollars(d.Typical)})",
        PriceType.OnThisMac => $"{verb} (free)",
        _ => verb,
    };

    /// One line on what the estimate is: the model and the range.
    public string Detail => Price switch
    {
        PriceType.Dollars d => $"{ModelName} · {Dollars(d.Low)}–{Dollars(d.High)}",
        PriceType.OnThisMac => $"{ModelName} on this PC",
        PriceType.OnPlan => PlanLine ?? "Uses your plan",
        _ => $"{ModelName} · no price known for this model",
    };

    /// "$0.12"; under a cent reads "<$0.01".
    public static string Dollars(double value)
    {
        if (value < 0.005) return "<$0.01";
        return "$" + value.ToString("F2", CultureInfo.InvariantCulture);
    }
}

/// Builds `ReportCostEstimate`s. The constants are the fit to measured real reports.
public static class ReportCostEstimator
{
    /// Characters per prompt token, fitted to Claude's counts for measured report requests.
    internal const double CharactersPerToken = 2.72;
    /// Tokens the provider adds that the request's text doesn't show (the structured-output
    /// instructions around the schema, message framing).
    internal const int PromptOverheadTokens = 500;
    /// Output at effort high: about a quarter of the prompt plus a fixed part. Opus 5.5's
    /// reports (thinking included) were 2.6K–5K tokens for 9.4K–18.5K-token prompts.
    internal const double OutputBase = 400.0;
    internal const double OutputPerInputToken = 0.25;
    /// The spread around the typical output the low and high prices use (the real reports were
    /// within -14% and +15% of the fit).
    internal const double LowOutputFactor = 0.8;
    internal const double HighOutputFactor = 1.3;

    /// Prompt tokens for a report request, estimated from its text and schema, plus its
    /// pictures at Claude's rate (`BoardSnapshot.estimatedTokens`).
    public static int PromptTokens(ChatRequest request)
    {
        var characters = request.System.Sum(b => new StringInfo(b.Text).LengthInTextElements);
        characters += request.Messages.Sum(m => new StringInfo(m.Text).LengthInTextElements);
        if (request.JsonSchema is { } schema)
        {
            characters += JsonSerializer.SerializeToUtf8Bytes(schema, CoreJson.Default.JSONValue).Length;
        }
        var pictures = request.Messages.SelectMany(m => m.Content).Sum(block =>
            block is ContentBlock.Image image && BoardSnapshot.PngSize(image.Data) is { } size
                ? BoardSnapshot.EstimatedTokensFor(size.Width, size.Height) : 0);
        return (int)Math.Round(characters / CharactersPerToken, MidpointRounding.AwayFromZero) + PromptOverheadTokens + pictures;
    }

    /// Prompt tokens for writing `input`'s report with `generator`; `images` as the report model takes them
    /// (`ReportGenerator.Request(input, images)`).
    public static int PromptTokens(ReportInput input, ReportGenerator generator, bool images = true) =>
        PromptTokens(generator.Request(input, images));

    /// Typical output tokens for a prompt of `inputTokens` at `effort`. Only `high` was measured;
    /// the others scale it by a guess (less thinking at lower effort, more above).
    internal static int OutputTokens(int forInput, Effort effort)
    {
        var atHigh = OutputBase + OutputPerInputToken * forInput;
        var scale = effort switch
        {
            Effort.Low => 0.5,
            Effort.Medium => 0.75,
            Effort.High => 1,
            Effort.Xhigh => 1.5,
            _ => 2,
        };
        return (int)Math.Round(atHigh * scale, MidpointRounding.AwayFromZero);
    }

    /// The estimate for a report of `inputTokens` prompt tokens written by `choice`.
    ///
    /// - Parameter provider: where the servers you run are, to tell a custom server on this PC
    ///   (free) from one elsewhere (unknown). The defaults when null.
    public static ReportCostEstimate Estimate(int inputTokens, RoleModel choice, ProviderSettings? provider = null, DateTimeOffset? on = null)
    {
        provider ??= new ProviderSettings();
        var output = OutputTokens(inputTokens, choice.Effort);
        var name = ModelName(choice);
        ReportCostEstimate.PriceType price;
        if (choice.Plan is not null)
        {
            price = new ReportCostEstimate.PriceType.OnPlan();
        }
        else if (RunsOnThisMac(choice.Provider, provider))
        {
            price = new ReportCostEstimate.PriceType.OnThisMac();
        }
        else if (choice.Provider == ModelProvider.Custom)
        {
            // A custom server elsewhere may be anything behind any id; its bill isn't ours to guess.
            price = new ReportCostEstimate.PriceType.Unknown();
        }
        else if (Pricing.PricingFor(choice.Model, on) is { } pricing)
        {
            double Cost(double factor) => pricing.Cost(new Usage(inputTokens: inputTokens, outputTokens: (int)(output * factor)));
            price = new ReportCostEstimate.PriceType.Dollars(Cost(LowOutputFactor), Cost(1), Cost(HighOutputFactor));
        }
        else
        {
            price = new ReportCostEstimate.PriceType.Unknown();
        }
        return new ReportCostEstimate(choice, name, inputTokens, output, price);
    }

    /// The estimate for writing `input`'s report with the report model in `settings`; null if the report prompt can't be built (its
    /// template is missing, or the session has no report).
    /// - Parameter onPlan: the report will be written on the plan (the session ran on it, or "Use my plan" is on): no price is said.
    public static ReportCostEstimate? Estimate(ReportInput input, OpenGrindSettings settings, bool onPlan = false, DateTimeOffset? on = null)
    {
        settings = settings.Copy();
        if (onPlan && settings.Models.Report.Plan is null) settings.Models.Report.Plan = new PlanRoute(PlanFormat.Claude, ModelRole.Report);
        var choice = settings.Models.Report;
        var images = ModelCatalog.AcceptsImages(choice.Provider, choice.Model);
        // Learn's summary: its own prompt over the same session; the output fit is the report's
        // (unmeasured for summaries, which are shorter, so the estimate leans high).
        int? tokens;
        try
        {
            tokens = input.Config.IsLearning
                ? PromptTokens(new LearnSummaryGenerator(settings.ReportGenerator()).Request(input, images))
                : PromptTokens(input, settings.ReportGenerator(), images);
        }
        catch { tokens = null; }
        if (tokens is not { } count) return null;
        return Estimate(count, settings.Models.Report, settings.Provider, on);
    }

    /// "Claude Opus 5.5", "Gemini 4 Argon", or the id for a model the catalogue doesn't know.
    internal static string ModelName(RoleModel choice)
    {
        if (ModelCatalog.Model(choice.Model, choice.Provider) is not { } known) return choice.Model;
        return choice.Provider == ModelProvider.Anthropic ? $"Claude {known.Name}" : known.Name;
    }

    internal static bool RunsOnThisMac(ModelProvider provider, ProviderSettings servers)
    {
        switch (provider)
        {
            case ModelProvider.Ollama:
            case ModelProvider.LmStudio:
                return true;
            case ModelProvider.Custom:
                if (servers.BaseURL(ModelProvider.Custom)?.Host.ToLowerInvariant() is not { } host) return false;
                return host == "localhost" || host == "127.0.0.1" || host == "::1" || host == "[::1]" || host.EndsWith(".localhost", StringComparison.Ordinal);
            default:
                return false;
        }
    }
}
