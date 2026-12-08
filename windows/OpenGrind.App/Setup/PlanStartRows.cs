using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// On the start sheet, signed out with nothing set up: the plan's sign-in, or a Claude key pasted here. Sign-in opens over the sheet and comes back to
/// it; a key saved here switches Learn and Interview to it, and Start can go.
public sealed partial class PlanOrKeyStartChoice : UserControl
{
    public PlanOrKeyStartChoice(AppModel app)
    {
        var glyph = Ui.Image("sparkles", 12, Palette.AccentText);
        glyph.FontWeight = FontWeights.SemiBold;
        var title = Ui.Text("Use the OpenGrind plan", 13, Palette.Label, FontWeights.Medium);
        title.VerticalAlignment = VerticalAlignment.Center;
        var signIn = new OpenGrindButton(OpenGrindButton.Words("Sign in", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
        signIn.Click += (_, _) => app.RequestSignIn(null);
        var plan = new Grid { ColumnSpacing = 10 };
        plan.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        plan.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        plan.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(title, 1);
        Grid.SetColumn(signIn, 2);
        plan.Children.Add(glyph);
        plan.Children.Add(title);
        plan.Children.Add(signIn);

        var or = Ui.Text("OR", 10, Palette.Label3, FontWeights.SemiBold);
        or.CharacterSpacing = Font.Tracking(0.6, 10);
        var rule = new Grid { ColumnSpacing = 10 };
        rule.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        rule.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        rule.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var right = new Rectangle { Height = 1, Fill = Palette.Line, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(or, 1);
        Grid.SetColumn(right, 2);
        rule.Children.Add(new Rectangle { Height = 1, Fill = Palette.Line, VerticalAlignment = VerticalAlignment.Center });
        rule.Children.Add(or);
        rule.Children.Add(right);

        var key = new APIKeyEntry(app.KeyController(APIKeyAccount.Anthropic), onSaved: () => app.ChoosePlan(false));
        Content = new Border
        {
            Padding = new Thickness(14), CornerRadius = new CornerRadius(12), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = Ui.Column(10, plan, rule, key),
        };
        IsTabStop = false;
    }
}

/// On the start sheet, on the plan with nothing left: "This month's plan is used up. It resets on Jan 8.", with Buy a pack, and Use my own key when a
/// key is saved. The start sheet looks at the plan again when this row appears (`StartSheet`), and the app does when it comes back to the front
/// (`BecameActive`, while a start sheet is up), so a pack bought in the browser lets Start go at once. Looking again from here would redraw the sheet,
/// and this row with it, for ever.
public sealed partial class PlanUsedUpStartLine : UserControl
{
    public static string Words(PlanState? plan)
    {
        var when = plan?.HasMonth == true && plan.ResetsDate is { } resets ? $" It resets on {PlanWords.ShortDay(resets)}." : "";
        return PlanWords.UsedUpTitle(plan) + "." + when;
    }

    public PlanUsedUpStartLine(AppModel app)
    {
        var glyph = Ui.Image("exclamationmark.triangle.fill", 11.5, Palette.Warning);
        var words = Ui.Text(Words(app.Plan), 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        words.VerticalAlignment = VerticalAlignment.Center;
        var side = Ui.Row(10);
        side.VerticalAlignment = VerticalAlignment.Center;
        if (app.OwnKeysCanRun) side.Children.Add(new TextLink("Use my own key", app.UseOwnKey));
        var buy = new OpenGrindButton(OpenGrindButton.Words("Buy a pack", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        buy.Click += (_, _) => app.OpenPlanBuy(PlanCheckoutKind.Pack);
        side.Children.Add(buy);
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(words, 1);
        Grid.SetColumn(side, 2);
        row.Children.Add(glyph);
        row.Children.Add(words);
        row.Children.Add(side);
        Content = new Border
        {
            Padding = new Thickness(14, 10, 14, 10), CornerRadius = new CornerRadius(10), Background = Palette.WarningFill,
            BorderBrush = Palette.Faded(Palette.Warning, 0.35), BorderThickness = new Thickness(1), Child = row,
        };
        IsTabStop = false;
    }
}
