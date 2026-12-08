using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Where the verdict would be when the report model failed: what failed and why, with Retry and Switch model. The rest of the report (time per
/// phase, the final code and its last run, the transcript) needs no model and is shown around it as usual.
///
/// When the next attempt runs on the plan there is no switcher, which would offer models with no key and rewrite your own roles: the fix is the
/// plan's (sign in again, the sheet, your own key), and Retry writes it with today's settings.
public sealed partial class ReportFailureCard : UserControl
{
    /// `current` is the report model in use (the room's, after a switch; else the settings'). `onPlan`: the next attempt runs on the plan: a plan
    /// session's retry in its room, or History with the plan chosen.
    public ReportFailureCard(
        ModelFailure failure, AppModel app, RoleModel current, bool isRetrying, string? problem, Action retry, Action<RoleModel> switchTo, bool onPlan = false)
    {
        IsTabStop = false;
        var extra = new List<UIElement>();
        if (onPlan)
        {
            if (PlanFailureFix.Of(app, failure, OpenGrindButton.Size.Medium) is { } fix) extra.AddRange(fix);
        }
        else if (UsePlanInsteadButton.Make(app, failure, OpenGrindButton.Size.Medium) is { } instead)
        {
            extra.Add(instead);
        }
        var card = new ModelFailureCard(
            failure, app.Settings, "No report yet · everything else below was saved", isRetrying, retry,
            onPlan ? null : new ModelSwitchDropdown(app, ModelRole.Report, current, switchTo), problem, app.Plan, extra);
        Content = new Border
        {
            MaxWidth = 680, HorizontalAlignment = HorizontalAlignment.Left, CornerRadius = new CornerRadius(16), Background = Palette.Raised,
            BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), Child = card,
        };
        HorizontalAlignment = HorizontalAlignment.Left;
    }
}
