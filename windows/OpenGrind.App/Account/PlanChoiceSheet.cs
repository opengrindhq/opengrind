// Ported in part: the sheet, the page buttons, the fixes of a plan failure and `UsePlanInsteadButton`.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "This month's plan is used up" (or the packs', no plan at all, a payment on hold): said once, with the ways on. It comes up over whatever found the
/// plan empty: a session's start, a model call that answered 402, a report. Setup's own row says it there instead. Only dates and words: no amount, no
/// count. Laid out as the app's other sheets are (`SignInSheet`): a glyph, the title, one line.
public sealed partial class PlanChoiceSheetView : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly PlanSheetRequest request;
    private readonly Action close;
    private readonly PlanChoiceSheet words;
    private readonly TextBlock problem = Ui.Text("", 12, Palette.Warning);

    public PlanChoiceSheetView(AppModel app, PlanSheetRequest request, Action close)
    {
        this.app = app;
        this.request = request;
        this.close = close;
        words = PlanChoiceSheet.Make(request.Kind, app.Plan, request.InSession);
        var glyph = Ui.Image(words.Kind switch
        {
            PlanChoiceSheet.KindType.UsedUp => request.InSession ? "clock" : "gauge.with.dots.needle.100percent",
            PlanChoiceSheet.KindType.NoPlan => "sparkles",
            _ => "creditcard",
        }, 18, Palette.AccentText);
        var chip = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint, Child = glyph, VerticalAlignment = VerticalAlignment.Top };
        var title = new TextBlock { Text = words.Title, Foreground = Palette.Label };
        Font.Display(title, 20, FontWeights.Bold);
        var message = Ui.Text(words.Message, 12.5, Palette.Label2);
        message.TextWrapping = TextWrapping.Wrap;
        var head = new Grid { ColumnSpacing = 12 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var text = Ui.Column(4, title, message);
        Grid.SetColumn(text, 1);
        head.Children.Add(chip);
        head.Children.Add(text);
        problem.TextWrapping = TextWrapping.Wrap;
        problem.Margin = new Thickness(52, 12, 0, 0);

        // The way out on the left, the main choice last on the right.
        var buttons = new Grid { Margin = new Thickness(0, 22, 0, 0) };
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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

        var column = new StackPanel { Padding = new Thickness(26), Width = 580, Background = Palette.Panel };
        column.Children.Add(head);
        column.Children.Add(problem);
        column.Children.Add(buttons);
        Content = column;
        IsTabStop = false;
        Show();
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
    }

    private static OpenGrindButton Own(string text, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(text, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => action();
        return button;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.PlanProblem)) Show();
    }

    private void Show()
    {
        problem.Text = app.PlanProblem ?? "";
        problem.Visibility = app.PlanProblem is null ? Visibility.Collapsed : Visibility.Visible;
    }

    public void Cancel() => close();
    public void Confirm() { }
    public void Opened() { }
}

/// A button that opens one of the plan's pages in the browser (a checkout, a pack, manage). While its page is being asked for it says so with a spinner,
/// and every such button waits.
public sealed partial class PlanPageButton : UserControl
{
    private readonly AppModel app;
    private readonly PlanChoiceSheet.Choice? page;
    private readonly OpenGrindButton button;
    private readonly Grid label = new();
    private readonly FrameworkElement title;
    private readonly StackPanel opening = new() { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Visibility = Visibility.Collapsed };

    /// `external`: the page opens in the browser from this button, so it carries the external-link arrow.
    public PlanPageButton(AppModel app, string text, OpenGrindButton.Kind kind, OpenGrindButton.Size size, PlanChoiceSheet.Choice? page, Action action, bool external = false)
    {
        this.app = app;
        this.page = page;
        // The title keeps its room while the spinner shows, so nothing beside it moves.
        var words = OpenGrindButton.Words(text, kind, size);
        title = external ? Ui.Row(5, words, ExternalArrow.Make()) : words;
        opening.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 12, Height = 12 });
        opening.Children.Add(OpenGrindButton.Words("Opening…", kind, size));
        label.Children.Add(title);
        label.Children.Add(opening);
        button = new OpenGrindButton(label, kind, size);
        button.Click += (_, _) => action();
        Content = button;
        IsTabStop = false;
        Show();
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.PlanPageOpening)) Show();
    }

    private void Show()
    {
        var isOpening = page is not null && app.PlanPageOpening == page;
        title.Opacity = isOpening ? 0 : 1;
        opening.Visibility = isOpening ? Visibility.Visible : Visibility.Collapsed;
        // The others wait; this one stays lit while it says what it is doing.
        button.IsEnabled = !(page is not null && app.PlanPageOpening is not null && !isOpening);
        button.Opacity = 1;
    }
}

/// The one fix a plan failure has, beside Retry: sign in again, the sheet of choices for use that ran out, update the app, or the person's own key.
/// Nothing for a failure that only needs a moment (busy, a short limit, the network): Retry is the way on.
public static class PlanFailureFix
{
    public enum Fix { SignInAgain, Options, Update, OwnKey }

    /// What `failure` offers, null when Retry is enough.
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

    /// "Use my own key" says what it does: with no key saved yet it is where one is added.
    public static string OwnKeyTitle(AppModel app) => app.OwnKeysCanRun ? "Use my own key" : "Add my own key";

    /// Whether `failure` is only a moment's trouble (nothing here fixes it, Retry does): a place that leads with Retry still offers the person's own key
    /// beside it.
    public static bool IsTemporary(PlanFailure failure) => FixFor(failure) is null;

    /// For a failed model call, when it went through the plan; null otherwise. (Swift's `init?(app:failure:kind:size:inSession:)`.)
    public static IEnumerable<UIElement>? Of(AppModel app, ModelFailure failure, OpenGrindButton.Size size, OpenGrindButton.Kind? kind = null, bool inSession = false) =>
        ModelFailureText.IsPlan(failure) ? Buttons(app, PlanFailure.Read(failure.Detail), size, kind, inSession) : null;

    /// The fix's buttons, in the order they are drawn. `kind` null is primary, since it fixes the cause.
    public static IEnumerable<UIElement> Buttons(AppModel app, PlanFailure failure, OpenGrindButton.Size size, OpenGrindButton.Kind? kind = null, bool inSession = false)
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
                // A build that can't update itself (a development build) still has a way on.
                if (app.Updater.CanUpdate) yield return Make("Update the app", style, app.Updater.CheckNow);
                yield return Make(OwnKeyTitle(app), app.Updater.CanUpdate ? OpenGrindButton.Kind.Secondary : style, app.UseOwnKey);
                break;
            case (Fix.OwnKey, _): yield return Make(OwnKeyTitle(app), style, app.UseOwnKey); break;
        }
    }
}

/// "Use the OpenGrind plan" beside a failure of the person's own key (refused, missing, out of credit), where the app offers the plan. It switches
/// Settings → Models to the plan; a room's session stays on its own keys and the plan is used from the next one.
public static class UsePlanInsteadButton
{
    public static bool Shows(ModelFailure failure, bool offersPlan, bool usesPlan) =>
        offersPlan && !usesPlan && !ModelFailureText.IsPlan(failure) && failure.Kind is ModelFailureKind.KeyRejected or ModelFailureKind.OutOfCredit
        && ModelFailureText.ProviderOf(failure) != ModelProvider.Custom;

    /// The button, or null where the plan isn't offered for this failure.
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
    public static TextBlock Make(Microsoft.UI.Xaml.Media.Brush? color = null)
    {
        var glyph = Ui.Image("arrow.up.right", 9.5, color ?? Palette.Label);
        // With no colour of its own it takes the button's, as the words beside it do.
        if (color is null) glyph.ClearValue(TextBlock.ForegroundProperty);
        glyph.FontWeight = FontWeights.Bold;
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(glyph, "Opens in your browser");
        return glyph;
    }
}
