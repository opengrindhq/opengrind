using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Account → OpenGrind plan: the plan's state in one card, the same layout for every state (`PlanCardWords`): the title and a line, what is left of
/// the month and the pack, and the buttons. The models are the plan's, so no provider or model is asked for. Only percentages and dates. It looks again
/// when the pane opens (`AccountPane`) and when the app comes back to the front (`BecameActive`), which is where a purchase made in the browser ends
/// up. Signed out, it shows what can be bought and never says a plan is there.
public static class PlanCard
{
    private const string Header = "OpenGrind plan";

    public static IEnumerable<SettingsSection> Sections(AppModel app)
    {
        if (app.Account is null) yield return SignedOut();
        else if (app.Plan is { } plan) yield return Known(app, plan);
        else if (app.PlanFailure is not null && !app.IsPlanBusy) yield return CouldntCheck(app);
        else yield return Checking();
    }

    // Signed out

    private static SettingsSection SignedOut() =>
        new(Header, [Words("Learn and Interview without your own key. Models are chosen for you.", Palette.Label2, 13), Tiles(new PlanChoiceTiles(PlanChoiceTiles.Buttons.None))],
            SettingsSection.FooterText("Sign in to buy."));

    // Known

    private static SettingsSection Known(AppModel app, PlanState plan)
    {
        // A check that says the plan can't be used now (sign-in expired, this account, an old app) is the state: it heads the card, and its fix leads.
        if (app.PlanFailure is (PlanFailure.Unauthorized or PlanFailure.Forbidden or PlanFailure.UpdateRequired) and var failure)
        {
            var blocking = failure.Headline();
            var title = TitleBlock(blocking.Title, line: failure is PlanFailure.Unauthorized ? "Sign in again to see and use your plan." : blocking.Reason);
            return new SettingsSection(Header, TitleRow(title, Ui.Row(8, [.. PlanCardFix.Buttons(app, failure)])));
        }
        if (app.PlanFailure is PlanFailure.DailyLimit) return Card(app, PlanCardWords.DailyLimit(plan), "clock");
        var words = PlanCardWords.Make(plan);
        if (words.IsWarning) return Warning(app, words);
        if (words.ShowsOffers) return NoPlan(app, words);
        return Card(app, words, null);
    }

    /// S6 and the states like it: title and line, a bar for each of the month and the pack, the buttons in a row of their own.
    private static SettingsSection Card(AppModel app, PlanCardWords words, string? icon)
    {
        var head = TitleBlock(words.Title, words.Status, words.StatusIsGood, words.Line);
        FrameworkElement lead = head;
        if (icon is not null)
        {
            var glyph = Ui.Image(icon, 13, Palette.Label2);
            glyph.VerticalAlignment = VerticalAlignment.Center;
            lead = Ui.Row(12, glyph, head);
        }
        var rows = new List<UIElement> { TitleRow(lead, words.ActionBesideTitle ? Actions(app, words) : null) };
        foreach (var bar in words.Bars) rows.Add(new PlanBarRow(bar));
        // "Works on every computer you sign in on as @priyash.": under the buttons, in the card, as the mock has it.
        var where = app.Account is { } account && AccountWords.LoginName(account, AccountWords.SignedInWith(account)) is { } name
            ? $"Works on every computer you sign in on as {name}." : null;
        if (!words.ActionBesideTitle && words.Actions.Count > 0)
        {
            var column = Ui.Column(8, Actions(app, words));
            if (ProblemLine(app) is { } problem) column.Children.Add(problem);
            if (where is not null) column.Children.Add(Words(where, Palette.Label3, 11.5));
            rows.Add(column);
            return new SettingsSection(Header, rows);
        }
        return new SettingsSection(Header, rows, where is null ? null : SettingsSection.FooterText(where));
    }

    /// S7 c: a payment that failed, as a warning that fills the card.
    private static SettingsSection Warning(AppModel app, PlanCardWords words)
    {
        var glyph = Ui.Image("exclamationmark.triangle.fill", 13, Palette.Warning);
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var title = Ui.Text(words.Title, 13, Palette.Warning, FontWeights.SemiBold);
        var text = Ui.Column(2, title);
        if (words.Line is { } line) text.Children.Add(Words(line, Palette.Label2));
        var head = new Grid { ColumnSpacing = 12 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var actions = Actions(app, words);
        actions.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(text, 1);
        Grid.SetColumn(actions, 2);
        head.Children.Add(glyph);
        head.Children.Add(text);
        head.Children.Add(actions);
        var column = new StackPanel { Spacing = 12 };
        column.Children.Add(head);
        foreach (var bar in words.Bars) column.Children.Add(new PlanBarRow(bar));
        if (ProblemLine(app) is { } problem) column.Children.Add(problem);
        var box = new Border
        {
            Padding = new Thickness(16, 12, 16, 12), CornerRadius = new CornerRadius(12), Background = Palette.WarningFill,
            BorderBrush = Palette.Faded(Palette.Warning, 0.35), BorderThickness = new Thickness(1), Child = column,
        };
        return new SettingsSection(Header, box) { Bare = true };
    }

    /// S4: nothing bought yet. The two offers, each with Choose, which opens the buy sheet straight at paying.
    private static SettingsSection NoPlan(AppModel app, PlanCardWords words)
    {
        var column = Ui.Column(12, Words(words.Title, Palette.Label, 13), new PlanChoiceTiles(PlanChoiceTiles.Buttons.Choose, kind => app.OpenPlanBuy(kind)),
            Words(PlanOffer.PricesLine, Palette.Label3));
        // A plan bought under the other login is on another account until the two are linked.
        return new SettingsSection(Header, column,
            SettingsSection.FooterText("Bought the plan with your other sign-in? Sign out and sign in with that one, then add this one under Sign-ins."));
    }

    // Not known yet

    /// S7 h: nothing seen yet and the check failed. Never "no plan" with a buy button, which may not be true.
    private static SettingsSection CouldntCheck(AppModel app)
    {
        var failure = app.PlanFailure!;
        var line = PlanFailureFix.FixFor(failure) is null ? PlanCardWords.CouldntCheck.Line : failure.Line;
        // As the Windows mock has it: the offline mark before the title, and the way on under the words.
        var text = TitleBlock(PlanCardWords.CouldntCheck.Title, line: line);
        var buttons = Ui.Row(8, [.. PlanCardFix.Buttons(app, failure)]);
        if (buttons.Children.Count > 0)
        {
            buttons.Margin = new Thickness(0, 10, 0, 0);
            text.Children.Add(buttons);
        }
        var glyph = Ui.Image("wifi.slash", 13, Palette.Label2);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 2, 0, 0);
        return new SettingsSection(Header, Ui.Row(12, glyph, text));
    }

    /// S7 a: the first check is running.
    private static SettingsSection Checking()
    {
        var rows = new List<UIElement>
        {
            Ui.Row(8, Ui.Spinner(14), Ui.Text(PlanCardWords.Checking.Title, 13, Palette.Label2)),
        };
        for (var index = 0; index < 2; index++)
        {
            var label = new Border { Width = index == 0 ? 150 : 110, Height = 9, CornerRadius = new CornerRadius(4.5), Background = Palette.Fill, HorizontalAlignment = HorizontalAlignment.Left };
            var bar = new Border { Height = 6, CornerRadius = new CornerRadius(3), Background = Palette.Fill };
            rows.Add(Ui.Column(8, label, bar));
        }
        return new SettingsSection(Header, rows);
    }

    // Parts

    private static TextBlock Words(string text, Brush color, double size = 12)
    {
        var block = Ui.Text(text, size, color);
        block.TextWrapping = TextWrapping.Wrap;
        return block;
    }

    private static FrameworkElement Tiles(PlanChoiceTiles tiles)
    {
        tiles.Margin = new Thickness(0, 4, 0, 4);
        return tiles;
    }

    /// The title block on the left, and what sits beside it on the right.
    private static Grid TitleRow(FrameworkElement title, FrameworkElement? side)
    {
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        title.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(title);
        if (side is not null)
        {
            side.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(side, 1);
            row.Children.Add(side);
        }
        return row;
    }

    private static StackPanel TitleBlock(string title, string? status = null, bool statusIsGood = false, string? line = null)
    {
        var head = new TextBlock { TextWrapping = TextWrapping.Wrap };
        Font.Ui(head, 13, FontWeights.SemiBold);
        head.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = title, Foreground = Palette.Label });
        if (status is not null)
        {
            head.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = " · ", Foreground = Palette.Label3, FontWeight = FontWeights.Normal });
            head.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = status, Foreground = statusIsGood ? Palette.Positive : Palette.Label2, FontWeight = FontWeights.Medium });
        }
        var column = Ui.Column(2, head);
        if (line is not null) column.Children.Add(Words(line, Palette.Label2));
        return column;
    }

    private static StackPanel Actions(AppModel app, PlanCardWords words)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        // The Windows mock fills the first button when it buys (month used up with no pack: Buy a pack; pack only: Get the monthly plan) and no other leads.
        var lead = words.Primary ?? (words.Actions.FirstOrDefault() is PlanCardWords.Action.BuyPack or PlanCardWords.Action.GetMonthly ? (PlanCardWords.Action?)words.Actions[0] : null);
        foreach (var action in words.Actions)
        {
            var kind = action == lead ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
            switch (action)
            {
                case PlanCardWords.Action.Manage or PlanCardWords.Action.FixPayment:
                    row.Children.Add(new PlanPageButton(app, action.Title, kind, OpenGrindButton.Size.Regular, PlanChoiceSheet.Choice.FixPayment,
                        () => _ = app.ManagePlan(), external: true));
                    break;
                case PlanCardWords.Action.BuyPack or PlanCardWords.Action.BuyAnotherPack:
                    row.Children.Add(Button(action.Title, kind, () => app.OpenPlanBuy(PlanCheckoutKind.Pack)));
                    break;
                default:
                    row.Children.Add(Button(action.Title, kind, () => app.OpenPlanBuy(PlanCheckoutKind.Monthly)));
                    break;
            }
        }
        return row;
    }

    private static OpenGrindButton Button(string text, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(text, kind), kind);
        button.Click += (_, _) => action();
        return button;
    }

    /// A page that refused to open says why under the buttons.
    private static TextBlock? ProblemLine(AppModel app) => app.PlanProblem is { } problem ? Words(problem, Palette.Warning) : null;
}

/// "This month  63% left        resets Jan 8", then the bar of what is left, and a note under it when it has one.
public sealed partial class PlanBarRow : UserControl
{
    public PlanBarRow(PlanCardWords.Bar bar)
    {
        var label = Ui.Text(bar.Label, 12.5, Palette.Label, FontWeights.Medium);
        // What is left reads in the accent, as the mock has it; amber when low.
        var left = Ui.Text(bar.Left, 12.5, bar.IsLow ? Palette.Warning : Palette.AccentText, FontWeights.SemiBold);
        var head = new Grid { ColumnSpacing = 8 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(left, 1);
        head.Children.Add(label);
        head.Children.Add(left);
        if (bar.Detail is { } detail)
        {
            var right = Ui.Text(detail, 12, Palette.Label3);
            right.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(right, 2);
            head.Children.Add(right);
        }
        var column = Ui.Column(7, head, new PlanBar(bar.Fraction, bar.IsLow));
        if (bar.Note is { } note) column.Children.Add(Ui.Text(note, 12, Palette.Label3));
        Content = column;
        IsTabStop = false;
    }
}

/// The way past a failed check: sign in again, update, or look again. A page's own refusal (a conflict) needs none.
public static class PlanCardFix
{
    public static IEnumerable<UIElement> Buttons(AppModel app, PlanFailure failure)
    {
        OpenGrindButton Make(string text, OpenGrindButton.Kind kind, Action action)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(text, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium);
            button.Click += (_, _) => action();
            return button;
        }
        switch (failure)
        {
            case PlanFailure.Unauthorized:
                yield return Make("Sign in again", OpenGrindButton.Kind.Primary, app.SignInAgainForPlan);
                break;
            case PlanFailure.UpdateRequired:
                if (app.Updater.CanUpdate) yield return Make("Update the app", OpenGrindButton.Kind.Primary, app.Updater.CheckNow);
                // A build that can't update itself (a development build) still has a way on.
                yield return Make(PlanFailureFix.OwnKeyTitle(app), app.Updater.CanUpdate ? OpenGrindButton.Kind.Secondary : OpenGrindButton.Kind.Primary, app.UseOwnKey);
                break;
            case PlanFailure.Offline or PlanFailure.Unavailable or PlanFailure.RateLimited or PlanFailure.Other:
                var retry = Make("Try again", OpenGrindButton.Kind.Secondary, () => _ = app.RefreshPlan());
                retry.IsEnabled = !app.IsPlanBusy;
                yield return retry;
                break;
            case PlanFailure.Forbidden:
                yield return Make("Use my own key", OpenGrindButton.Kind.Primary, app.UseOwnKey);
                break;
        }
    }
}
