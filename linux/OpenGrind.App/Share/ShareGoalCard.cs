using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// On the goal company's page: "Interviewed at Acme? Share what they asked."
internal sealed class ShareGoalCard : UserControl
{
    public ShareGoalCard(string company, Action share)
    {
        var icon = Ui.Image("text.bubble", 17, Palette.AccentText);
        icon.Width = 24;
        var title = Ui.Text($"Interviewed at {company}?", 13, Palette.Label, FontWeight.SemiBold);
        var line = Ui.Text("Share what they asked. It takes 2 minutes and helps the next person.", 12, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        var words = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
        words.Children.Add(title);
        words.Children.Add(line);
        var button = new OpenGrindButton(
            OpenGrindButton.Words("Share your interview", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Primary,
            OpenGrindButton.Size.Small);
        button.Click += (_, _) => share();
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(words, 1);
        Grid.SetColumn(button, 2);
        row.Children.Add(icon);
        row.Children.Add(words);
        row.Children.Add(button);
        Content = new Border
        {
            Padding = new Thickness(14, 11, 14, 11),
            CornerRadius = new CornerRadius(11),
            Background = Palette.Faded(Palette.AccentTint, 0.55),
            BorderBrush = Palette.Faded(Palette.AccentRing, 0.7),
            BorderThickness = new Thickness(1),
            Child = row,
        };
        Focusable = false;
    }
}
