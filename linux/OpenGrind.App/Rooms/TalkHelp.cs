using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using OpenGrind.Core;

namespace OpenGrind.App;

/// Help on a card or a story: minimal Milestone 3 bridge record (full Ask Sam card/story talk help lands in Milestone 4).
public abstract record TalkPlace
{
    private TalkPlace() { }
    public sealed record Card(string Id) : TalkPlace;
    public sealed record Story(string Id) : TalkPlace;
}

/// The help button, the same in every place that offers it: "Ask <teacher>", the app's AI mark in its accent colour on a secondary button.
public sealed class AskTeacherButton : UserControl
{
    public AskTeacherButton(Action action, bool offered = true, OpenGrindButton.Size size = OpenGrindButton.Size.Medium)
    {
        Focusable = false;
        if (!offered)
        {
            IsVisible = false;
            return;
        }
        var name = $"Ask {AppModel.Current?.Settings.Interview.InterviewerName ?? "Sam"}";
        var icon = Ui.Image("sparkles", 12, Palette.AccentText);
        var button = new OpenGrindButton(Ui.Row(6, icon, OpenGrindButton.Words(name, OpenGrindButton.Kind.Secondary, size)),
            OpenGrindButton.Kind.Secondary, size)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Click += (_, _) => action();
        button.Help("An AI teacher looks at your work and helps you find the next step. It won't give you the solution.");
        AutomationProperties.SetName(button, name);
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Content = button;
    }
}

public static class TalkHelpExtensions
{
    extension(SetupModel model)
    {
        public string HelpSubtitle => model.HelpFor?.HelpDesign is not null
            ? $"{model.InterviewerName} looks at your work and asks questions to get you moving."
            : $"{model.InterviewerName} looks at your code and runs and asks questions to get you moving.";
    }
}
