using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The card under a list's goal button: what the goal is, when the interview is, and what can be done about it.
public sealed partial class GoalCard : UserControl
{
    /// Return presses it as the card comes up: the date before it is optional.
    public OpenGrindButton Main { get; }

    private GoalCard(string title, string line, OptionalDateField field, OpenGrindButton other, OpenGrindButton main)
    {
        Main = main;
        IsTabStop = false;
        var heading = Ui.Text(title, 15, Palette.Label, FontWeights.SemiBold);
        heading.CharacterSpacing = Font.Tracking(-0.2, 15);
        AutomationProperties.SetHeadingLevel(heading, AutomationHeadingLevel.Level2);
        var words = Ui.Text(line, 13, Palette.Label2);
        words.LineHeight = 18;
        words.Margin = new Thickness(0, 5, 0, 0);
        heading.TextWrapping = words.TextWrapping = TextWrapping.Wrap;
        var label = Ui.Text("Interview date", 12.5, Palette.Label2, FontWeights.SemiBold);
        label.Margin = new Thickness(0, 14, 0, 0);
        field.Margin = new Thickness(0, 7, 0, 0);
        var end = Ui.Row(8, other, main);
        end.HorizontalAlignment = HorizontalAlignment.Right;
        end.Margin = new Thickness(0, 18, 0, 0);
        var column = Ui.Column(0, heading, words, label, field, end);
        column.Padding = new Thickness(18, 18, 18, 16);
        column.Width = 326;
        Content = column;
    }

    /// Under "Make this my goal" on a list: what that does, and when the interview is.
    public static GoalCard Make(AppModel app, ListView list, Action close)
    {
        var date = new OptionalDateField(onPage: true);
        var make = Button("Make it my goal", OpenGrindButton.Kind.Primary, () => { close(); app.MakeGoal(list, date.Date); });
        make.IsEnabled = date.IsEnabled = !app.ProgressIsReadOnly;
        return new GoalCard($"Make {app.ShortName(list)} your goal?", app.MakeGoalWords(list), date, Button("Cancel", OpenGrindButton.Kind.Ghost, close), make);
    }

    /// Under "Your goal" on the goal's list: its date, and the way to have no goal.
    public static GoalCard Yours(AppModel app, LocalProgress.GoalType goal, Action close)
    {
        var date = new OptionalDateField(onPage: true) { Date = goal.Date };
        // Written only when the person sets or removes it: showing the card saves nothing.
        date.Changed += app.SetGoalDate;
        var clear = Button("Clear goal", OpenGrindButton.Kind.Ghost, () => { close(); app.AskToClearGoal(); });
        clear.IsEnabled = date.IsEnabled = !app.ProgressIsReadOnly;
        return new GoalCard($"{app.GoalName(goal)} is your goal", "To change it, open another list and make that your goal.", date, clear,
            Button("Done", OpenGrindButton.Kind.Secondary, close));
    }

    private static OpenGrindButton Button(string words, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(words, kind, OpenGrindButton.Size.Page), kind, OpenGrindButton.Size.Page);
        button.Click += (_, _) => action();
        AutomationProperties.SetName(button, words);
        return button;
    }
}

public sealed partial class AppModel
{
    /// What making this list the goal does, and what becomes of the list that is the goal now.
    public string MakeGoalWords(ListView view)
    {
        const string words = "It takes Home's place in the sidebar and comes first on Lists.";
        if (GoalReplacedBy(view.Id) is not { } old) return words;
        // A goal with no list has none that stays: it is the goal itself that goes.
        return GoalList is { } list ? $"{words} {ShortName(list)} stays in your lists." : $"{words} It replaces {GoalName(old)}.";
    }

    /// Makes the list on screen the goal, under its own name.
    public void MakeGoal(ListView view, DateTimeOffset? date)
    {
        if (ProgressIsReadOnly || !CanBeGoal(view) || Progress.Goal?.List == view.Id) return;
        var old = Progress.Goal?.List;
        SetGoalOn(view.Id, ShortName(view), date);
        ShowGoalPage(old);
    }

    /// The goal's date alone: its name, list, company, role and level stay.
    public void SetGoalDate(DateTimeOffset? date)
    {
        if (ProgressIsReadOnly || Progress.Goal is not { } goal || goal.Date == date) return;
        UpdateProgress(p => p.Goal is { } now ? p with { Goal = now with { Date = date } } : p);
    }
}
