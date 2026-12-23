using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Under Home's and Lists' titles: who the page is for, and the box that changes it. The page behind follows each click.
public sealed partial class PreparingLine : UserControl
{
    private readonly AppModel app;
    private readonly TextBlock line = Ui.Text("", 13, Palette.Label2);
    private readonly TextBlock words = Ui.Text("", 13, Palette.AccentText, FontWeights.Medium);
    private readonly PlainButton change = new() { HorizontalAlignment = HorizontalAlignment.Left };
    private CardPopover? card;

    public PreparingLine(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        line.MaxLines = 1;
        line.LineHeight = words.LineHeight = 17.5;
        line.TextTrimming = TextTrimming.CharacterEllipsis;
        change.Content = words;
        change.Click += (_, _) => Toggle(card is not { IsOpen: true });
        Hover.Track(change, (hovering, pressed) => words.Opacity = pressed ? 0.6 : hovering ? 0.85 : 1);
        var row = new Grid { ColumnSpacing = 8, HorizontalAlignment = HorizontalAlignment.Left };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(change, 1);
        row.Children.Add(line);
        row.Children.Add(change);
        Content = row;
        WhileShown.Attach(this, app, (_, e) => { if (e.PropertyName == nameof(AppModel.Settings)) Show(); });
        // What was chosen on the first screen, which covers this line until it is done with.
        Loaded += (_, _) => Show();
        HomeTourRequest.Shared.Follow(this, box => Toggle(box is HomeTourRequest.BoxType.Change));
        Show();
    }

    private void Show()
    {
        var said = HomeFile.Shared.LineFor(app.Settings.Preparing);
        line.Text = said ?? "Everyday software rounds.";
        words.Text = said is null ? "Say what you're preparing for" : "Change";
        AutomationProperties.SetName(change, said is null ? "Say what you're preparing for" : "Change what you're preparing for");
    }

    private void Toggle(bool opens)
    {
        if (!opens) { card?.Close(); return; }
        card = CardPopover.Open(this, new PreparingBox(app), gap: 10);
    }
}

/// The six things to prepare for, and the years worked.
public sealed partial class PreparingBox : UserControl
{
    public PreparingBox(AppModel app)
    {
        IsTabStop = false;
        var lines = new StackPanel { Margin = new Thickness(-8, 6, -8, 14) };
        foreach (var choice in HomeFile.Shared.Choices)
        {
            CheckLine? line = null;
            line = new CheckLine(choice.Name, app.Settings.Preparing.Choices.Contains(choice.Id), () =>
            {
                app.UpdateSettings(s => s.Preparing = s.Preparing.Toggled(choice.Id));
                line!.IsOn = app.Settings.Preparing.Choices.Contains(choice.Id);
            }, isQuiet: true);
            lines.Children.Add(line);
        }
        var years = HomeFile.Shared.Years;
        var track = ChoiceTrack.Make([.. years.Select(y => y.Id)], app.Settings.Preparing.Years,
            id => app.UpdateSettings(s => s.Preparing = s.Preparing with { Years = id }), id => years.FirstOrDefault(y => y.Id == id)?.Name ?? id, fills: true);
        track.Margin = new Thickness(0, 9, 0, 0);
        var column = Ui.Column(0, Heading("Preparing for"), lines, Heading("Years worked"), track);
        column.Width = 296;
        column.Padding = new Thickness(16);
        Content = column;
    }

    private static TextBlock Heading(string title)
    {
        var words = Ui.Text(title, 12.5, Palette.Label2, FontWeights.SemiBold);
        words.LineHeight = 17;
        AutomationProperties.SetHeadingLevel(words, Microsoft.UI.Xaml.Automation.Peers.AutomationHeadingLevel.Level2);
        return words;
    }
}

public static class PreparingExtensions
{
    /// With one of the things you prepare for added or taken away, kept in the order they are offered.
    public static Preparing Toggled(this Preparing preparing, string id)
    {
        var made = preparing.Choices.ToHashSet();
        if (!made.Remove(id)) made.Add(id);
        return preparing with { Choices = [.. HomeFile.Shared.Choices.Select(c => c.Id).Where(made.Contains)] };
    }
}
