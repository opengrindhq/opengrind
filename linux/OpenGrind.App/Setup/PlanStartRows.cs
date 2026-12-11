using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// On the start sheet, signed out with nothing set up: the plan's sign-in, or an Anthropic key pasted inline.
public sealed class PlanOrKeyStartChoice : UserControl
{
    public PlanOrKeyStartChoice(AppModel app)
    {
        var glyph = Ui.Image("sparkles", 12, Palette.AccentText);
        glyph.FontWeight = FontWeight.SemiBold;
        var title = Ui.Text("Use the OpenGrind plan", 13, Palette.Label, FontWeight.Medium);
        title.VerticalAlignment = VerticalAlignment.Center;
        var signIn = new OpenGrindButton(OpenGrindButton.Words("Sign in", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
        signIn.Click += (_, _) => app.RequestSignIn(null);
        var plan = new Grid { ColumnSpacing = 10 };
        plan.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        plan.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        plan.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(title, 1);
        Grid.SetColumn(signIn, 2);
        plan.Children.Add(glyph);
        plan.Children.Add(title);
        plan.Children.Add(signIn);

        var or = Ui.Text("OR", 10, Palette.Label3, FontWeight.SemiBold);
        or.LetterSpacing = 0.6;
        var rule = new Grid { ColumnSpacing = 10 };
        rule.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        rule.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        rule.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var right = new Rectangle { Height = 1, Fill = Palette.Line, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(or, 1);
        Grid.SetColumn(right, 2);
        rule.Children.Add(new Rectangle { Height = 1, Fill = Palette.Line, VerticalAlignment = VerticalAlignment.Center });
        rule.Children.Add(or);
        rule.Children.Add(right);

        var key = new APIKeyEntry(app.KeyController(APIKeyAccount.Anthropic), onSaved: () => app.ChoosePlan(false));
        Content = new Border
        {
            Padding = new Thickness(14),
            CornerRadius = new CornerRadius(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Column(10, plan, rule, key),
        };
        Focusable = false;
    }
}

/// On the start sheet, on the plan with nothing left: amber banner with Buy a pack and optional Use my own key.
public sealed class PlanUsedUpStartLine : UserControl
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
        var buy = new OpenGrindButton(OpenGrindButton.Words("Buy a pack", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        buy.Click += (_, _) => app.OpenPlanBuy(PlanCheckoutKind.Pack);
        side.Children.Add(buy);
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(words, 1);
        Grid.SetColumn(side, 2);
        row.Children.Add(glyph);
        row.Children.Add(words);
        row.Children.Add(side);
        Content = new Border
        {
            Padding = new Thickness(14, 10, 14, 10),
            CornerRadius = new CornerRadius(10),
            Background = Palette.WarningFill,
            BorderBrush = Palette.Faded(Palette.Warning, 0.35),
            BorderThickness = new Thickness(1),
            Child = row,
        };
        Focusable = false;
    }
}
