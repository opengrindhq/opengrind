using Avalonia.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings -> Interview's "Report after each session": ask (the default), always write, or never.
public static class ReportPolicySection
{
    public const int TypicalPromptTokens = 12_000;

    public static SettingsSection Make(AppModel app)
    {
        var policy = app.Settings.ReportAfterInterview;
        var line = SettingsRows.Label("Report or summary after each session", Help(policy));
        var words = (TextBlock)line.Children[1];
        var track = ChoiceTrack.Make(Enum.GetValues<ReportPolicy>(), policy, value =>
        {
            app.UpdateSettings(p => p.ReportAfterInterview = value);
            words.Text = Help(value);
        }, Title, help: Help, compact: true);
        var footer = SettingsSection.FooterText(FooterWords(app.Settings.Models.Report, app.UsesPlan));
        return new SettingsSection("Report", SettingsRows.Labeled(line, track), footer);
    }

    private static string FooterWords(RoleModel reportModel, bool usesPlan)
    {
        if (usesPlan) return "A report uses your plan. History can write a skipped one later.";
        var estimate = ReportCostEstimator.Estimate(TypicalPromptTokens, reportModel);
        var price = estimate.Price switch
        {
            ReportCostEstimate.PriceType.Dollars d => $"A typical report with {estimate.ModelName} costs {ReportCostEstimate.Dollars(d.Low)}–{ReportCostEstimate.Dollars(d.High)}.",
            ReportCostEstimate.PriceType.OnThisMac => $"{estimate.ModelName} runs on your computer, so a report is free.",
            ReportCostEstimate.PriceType.OnPlan => "A report uses your plan.",
            _ => $"No price is known for {estimate.ModelName}.",
        };
        return $"{price} History can write a skipped one later.";
    }

    public static string Title(ReportPolicy policy) => policy switch
    {
        ReportPolicy.Ask => "Ask",
        ReportPolicy.Always => "Always write",
        _ => "Never",
    };

    public static string Help(ReportPolicy policy) => policy switch
    {
        ReportPolicy.Ask => "The end screen offers it, with its estimated cost.",
        ReportPolicy.Always => "Written as the session ends; the end screen shows what it costs.",
        _ => "Not written; write one from the end screen or History.",
    };
}
