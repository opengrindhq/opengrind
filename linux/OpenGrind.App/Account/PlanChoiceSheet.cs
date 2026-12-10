using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "This month's plan is used up" (or the packs', no plan at all, a payment on hold): said once, with the ways on.
public sealed class PlanChoiceSheetView : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly Action close;
    private readonly TextBlock problem = Ui.Text("", 12, Palette.Warning);

    public PlanChoiceSheetView(AppModel app, PlanSheetRequest request, Action close)
    {
        this.app = app;
        this.close = close;
        var words = PlanChoiceSheet.Make(request.Kind, app.Plan, request.InSession);
        var glyph = Ui.Image(words.Kind switch
        {
            PlanChoiceSheet.KindType.UsedUp => request.InSession ? "clock" : "gauge.with.dots.needle.100percent",
            PlanChoiceSheet.KindType.NoPlan => "sparkles",
            _ => "creditcard",
        }, 18, Palette.AccentText);
        var chip = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint, Child = glyph, VerticalAlignment = VerticalAlignment.Top };
        var title = new TextBlock { Text = words.Title, Foreground = Palette.Label };
        Font.Display(title, 20, FontWeight.Bold);
        var message = Ui.Text(words.Message, 12.5, Palette.Label2);
        message.TextWrapping = TextWrapping.Wrap;

        var head = new Grid { ColumnSpacing = 12 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var text = Ui.Column(4, title, message);
        Grid.SetColumn(text, 1);
        head.Children.Add(chip);
        head.Children.Add(text);

        problem.TextWrapping = TextWrapping.Wrap;
        problem.Margin = new Thickness(52, 12, 0, 0);

        var buttons = new Grid { Margin = new Thickness(0, 22, 0, 0) };
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var notNow = new OpenGrindButton(OpenGrindButton.Words("Not now", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Medium);
        notNow.Click += (_, _) => close();

        var choices = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        for (var index = words.Choices.Count - 1; index >= 0; index--)
        {
            var choice = words.Choices[index];
            var kind = index == 0 ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
            choices.Children.Add(choice == PlanChoiceSheet.Choice.UseOwnKey
                ? Own(PlanChoiceSheet.Label(choice, request.InSession), kind, () => app.Choose(choice))
                : new PlanPageButton(app, PlanChoiceSheet.Label(choice), kind, OpenGrindButton.Size.Medium, choice, () => app.Choose(choice)));
        }
        Grid.SetColumn(choices, 2);
        buttons.Children.Add(notNow);
        buttons.Children.Add(choices);

        var column = new StackPanel();
        column.Children.Add(head);
        column.Children.Add(problem);
        column.Children.Add(buttons);
        Content = new Border { Padding = new Thickness(26), Width = 580, Background = Palette.Panel, Child = column };
        Focusable = false;
        Show();
        app.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
    }

    private static OpenGrindButton Own(string text, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(text, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => action();
        return button;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(AppModel.PlanProblem)) return;
        if (Dispatcher.UIThread.CheckAccess()) Show();
        else Dispatcher.UIThread.Post(Show);
    }

    private void Show()
    {
        problem.Text = app.PlanProblem ?? "";
        problem.IsVisible = app.PlanProblem is not null;
    }

    public void Cancel() => close();
    public void Confirm() { }
    public void Opened() { }
}

/// A button that opens one of the plan's pages in the browser (a checkout, a pack, manage).
public sealed class PlanPageButton : UserControl
{
    private readonly AppModel app;
    private readonly PlanChoiceSheet.Choice? page;
    private readonly OpenGrindButton button;
    private readonly Control title;
    private readonly StackPanel opening = new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = 6,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        IsVisible = false,
    };

    public PlanPageButton(AppModel app, string text, OpenGrindButton.Kind kind, OpenGrindButton.Size size, PlanChoiceSheet.Choice? page, Action action, bool external = false)
    {
        this.app = app;
        this.page = page;
        var words = OpenGrindButton.Words(text, kind, size);
        title = external ? Ui.Row(5, words, ExternalArrow.Make(OpenGrindButton.InkFor(kind))) : words;
        opening.Children.Add(new ProgressRing(0.65) { Width = 12, Height = 12 });
        opening.Children.Add(OpenGrindButton.Words("Opening…", kind, size));
        var label = new Grid();
        label.Children.Add(title);
        label.Children.Add(opening);
        button = new OpenGrindButton(label, kind, size);
        button.Click += (_, _) => action();
        Content = button;
        Focusable = false;
        Show();
        app.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(AppModel.PlanPageOpening)) return;
        if (Dispatcher.UIThread.CheckAccess()) Show();
        else Dispatcher.UIThread.Post(Show);
    }

    private void Show()
    {
        var isOpening = page is not null && app.PlanPageOpening == page;
        title.Opacity = isOpening ? 0 : 1;
        opening.IsVisible = isOpening;
        button.IsEnabled = !(page is not null && app.PlanPageOpening is not null && !isOpening);
        button.Opacity = 1;
    }
}

/// The one fix a plan failure has, beside Retry.
public static class PlanFailureFix
{
    public enum Fix { SignInAgain, Options, Update, OwnKey }

    public static (Fix Fix, PlanChoiceSheet.KindType? Sheet)? FixFor(PlanFailure failure) => failure switch
    {
        PlanFailure.Unauthorized => (Fix.SignInAgain, null),
        PlanFailure.UsedUp => (Fix.Options, PlanChoiceSheet.KindType.UsedUp),
        PlanFailure.NoPlan => (Fix.Options, PlanChoiceSheet.KindType.NoPlan),
        PlanFailure.UpdateRequired => (Fix.Update, null),
        PlanFailure.Forbidden or PlanFailure.DailyLimit or PlanFailure.Conflict => (Fix.OwnKey, null),
        PlanFailure.Other other when other.Status is >= 400 and < 500 => (Fix.OwnKey, null),
        _ => null,
    };

    public static string OwnKeyTitle(AppModel app) => app.OwnKeysCanRun ? "Use my own key" : "Add my own key";

    public static bool IsTemporary(PlanFailure failure) => FixFor(failure) is null;

    public static IEnumerable<Control>? Of(AppModel app, ModelFailure failure, OpenGrindButton.Size size, OpenGrindButton.Kind? kind = null, bool inSession = false) =>
        ModelFailureText.IsPlan(failure) ? Buttons(app, PlanFailure.Read(failure.Detail), size, kind, inSession) : null;

    public static IEnumerable<Control> Buttons(AppModel app, PlanFailure failure, OpenGrindButton.Size size, OpenGrindButton.Kind? kind = null, bool inSession = false)
    {
        var style = kind ?? OpenGrindButton.Kind.Primary;
        OpenGrindButton Make(string text, OpenGrindButton.Kind k, Action action)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(text, k, size), k, size);
            button.Click += (_, _) => action();
            return button;
        }
        switch (FixFor(failure))
        {
            case (Fix.SignInAgain, _): yield return Make("Sign in again", style, app.SignInAgainForPlan); break;
            case (Fix.Options, { } sheet): yield return Make("See options", style, () => app.ShowPlanSheet(sheet, inSession)); break;
            case (Fix.Update, _):
                if (app.Updater.CanUpdate) yield return Make("Update the app", style, app.Updater.CheckNow);
                yield return Make(OwnKeyTitle(app), app.Updater.CanUpdate ? OpenGrindButton.Kind.Secondary : style, app.UseOwnKey);
                break;
            case (Fix.OwnKey, _): yield return Make(OwnKeyTitle(app), style, app.UseOwnKey); break;
        }
    }
}

/// "Use the OpenGrind plan" beside a failure of the person's own key.
public static class UsePlanInsteadButton
{
    public static bool Shows(ModelFailure failure, bool offersPlan, bool usesPlan) =>
        offersPlan && !usesPlan && !ModelFailureText.IsPlan(failure) && failure.Kind is ModelFailureKind.KeyRejected or ModelFailureKind.OutOfCredit
        && ModelFailureText.ProviderOf(failure) != ModelProvider.Custom;

    public static OpenGrindButton? Make(AppModel app, ModelFailure failure, OpenGrindButton.Size size, bool inSession = false)
    {
        if (!Shows(failure, app.OffersPlan, app.UsesPlan)) return null;
        var button = new OpenGrindButton(OpenGrindButton.Words("Use the OpenGrind plan", OpenGrindButton.Kind.Secondary, size), OpenGrindButton.Kind.Secondary, size);
        button.Click += (_, _) => app.ChoosePlan(true);
        button.Help(inSession ? "From the next session: this one stays on your own key" : "Learn and Interview run on your plan, with no key");
        return button;
    }
}

/// The small arrow on a button that opens the browser.
public static class ExternalArrow
{
    public static TextBlock Make(IBrush? color = null)
    {
        var glyph = Ui.Image("arrow.up.right", 9.5, color ?? Palette.Label);
        glyph.FontWeight = FontWeight.Bold;
        AutomationProperties.SetName(glyph, "Opens in your browser");
        return glyph;
    }
}
