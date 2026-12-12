using OpenGrind.Dossier;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
#endif

namespace OpenGrind.App;

/// A story question's checkpoints at Finish practice (`practice.yaml`): the cases a finished board should pass. The learner ticks
/// the ones their board passes, opens a checkpoint's hints one at a time, reads the step that teaches it, or asks Sam to check the
/// board against them all. Nothing is graded or kept: the ticks last for this visit.
public sealed record DesignChecks
{
    /// The checkpoints ticked as passing, by id.
    public HashSet<string> Ticked { get; private set; } = [];
    /// How many of a checkpoint's hints are open, by id.
    public Dictionary<string, int> HintsOpen { get; private set; } = [];

    public void Toggle(string id)
    {
        if (!Ticked.Remove(id)) Ticked.Add(id);
    }

    /// Opens the checkpoint's next hint, up to its last.
    public void NextHint(SystemDesignStory.PracticeType.Checkpoint checkpoint) =>
        HintsOpen[checkpoint.Id] = Math.Min(HintsOpen.GetValueOrDefault(checkpoint.Id) + 1, checkpoint.Hints.Count);

    /// The hints open for a checkpoint, gentlest first.
    public List<string> Hints(SystemDesignStory.PracticeType.Checkpoint checkpoint) =>
        checkpoint.Hints.Take(HintsOpen.GetValueOrDefault(checkpoint.Id)).ToList();

    /// Whether the checkpoint has a hint not yet open.
    public bool HasMoreHints(SystemDesignStory.PracticeType.Checkpoint checkpoint) =>
        HintsOpen.GetValueOrDefault(checkpoint.Id) < checkpoint.Hints.Count;

    /// The count line: "2 of 5 pass", or a nudge while none is ticked.
    public string Summary(IReadOnlyList<SystemDesignStory.PracticeType.Checkpoint> checkpoints)
    {
        var passing = checkpoints.Count(c => Ticked.Contains(c.Id));
        return passing == 0 ? "Tick each case your board handles" : $"{passing} of {checkpoints.Count} pass";
    }

    /// The checkpoints as Sam is asked to check them: each case, then what passing looks like.
    public static List<string> HelpLines(IReadOnlyList<SystemDesignStory.PracticeType.Checkpoint> checkpoints) =>
        checkpoints.Select(c => $"{c.Case} Passes when: {c.Passes}").ToList();
}

#if !OG_PURE
/// The checkpoints under the finished card.
public sealed partial class DesignCheckpointsView : UserControl
{
    private readonly IReadOnlyList<SystemDesignStory.PracticeType.Checkpoint> checkpoints;
    private readonly DesignChecks checks;
    private readonly Func<string, string?> stepTitle;
    private readonly Action<string> read;
    private readonly Action? askSam;
    private readonly StackPanel body = Ui.Column(10);

    public DesignCheckpointsView(IReadOnlyList<SystemDesignStory.PracticeType.Checkpoint> checkpoints, DesignChecks checks,
                                 Func<string, string?> stepTitle, Action<string> read, Action? askSam, bool animates)
    {
        this.checkpoints = checkpoints;
        this.checks = checks;
        this.stepTitle = stepTitle;
        this.read = read;
        this.askSam = askSam;
        Content = MomentCard.Wrap(body, new Thickness(18, 14, 16, 14));
        IsTabStop = false;
        Draw();
        if (animates) MomentCard.Rise(this);
    }

    private void Draw()
    {
        body.Children.Clear();
        var head = new Grid { ColumnSpacing = 8 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(Ui.Text("Check your design", 14, Palette.Label, FontWeights.SemiBold));
        var summary = Ui.Text(checks.Summary(checkpoints), 12.5, Palette.Label2);
        Grid.SetColumn(summary, 1);
        head.Children.Add(summary);
        body.Children.Add(head);
        var rows = Ui.Column(0);
        foreach (var (checkpoint, i) in checkpoints.Select((c, i) => (c, i)))
        {
            if (i > 0) rows.Children.Add(new Border { Height = 1, Background = Palette.Line });
            rows.Children.Add(Row(checkpoint));
        }
        body.Children.Add(new Border
        {
            Child = rows, Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
        });
        if (askSam is { } ask)
        {
            var button = new OpenGrindButton(OpenGrindButton.Label("checklist", "Ask Sam to check my board"))
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            button.Click += (_, _) => ask();
            button.Help("Sam looks at your drawing and goes through each case with you");
            body.Children.Add(button);
        }
    }

    private FrameworkElement Row(SystemDesignStory.PracticeType.Checkpoint checkpoint)
    {
        var ticked = checks.Ticked.Contains(checkpoint.Id);
        var mark = new Button
        {
            Content = Ui.Image(ticked ? "checkmark.circle.fill" : "circle", 15, ticked ? Palette.Positive : Palette.Label3),
            Background = null, BorderThickness = new Thickness(0), Padding = new Thickness(0), VerticalAlignment = VerticalAlignment.Top,
        };
        AutomationProperties.SetName(mark, ticked ? "Passes. Click to untick" : "Tick if your board passes");
        mark.Click += (_, _) => { checks.Toggle(checkpoint.Id); Draw(); };
        var text = Ui.Column(5);
        var words = Ui.Text(checkpoint.Case, 13, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        text.Children.Add(words);
        if (ticked)
        {
            var passes = Ui.Text($"Passes when: {checkpoint.Passes}", 12, Palette.Label2);
            passes.TextWrapping = TextWrapping.Wrap;
            text.Children.Add(passes);
        }
        foreach (var hint in checks.Hints(checkpoint))
        {
            var line = Ui.Text(hint, 12, Palette.Label2);
            line.TextWrapping = TextWrapping.Wrap;
            var bulb = Ui.Image("lightbulb", 10.5, Palette.Warning);
            bulb.VerticalAlignment = VerticalAlignment.Top;
            bulb.Margin = new Thickness(0, 2, 0, 0);
            var row = new Grid { ColumnSpacing = 6 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(bulb);
            Grid.SetColumn(line, 1);
            row.Children.Add(line);
            text.Children.Add(row);
        }
        var links = Ui.Row(14);
        if (checks.HasMoreHints(checkpoint))
        {
            var more = Link(checks.Hints(checkpoint).Count == 0 ? "Hint" : "Another hint");
            more.Click += (_, _) => { checks.NextHint(checkpoint); Draw(); };
            links.Children.Add(more);
        }
        if (checkpoint.Steps.FirstOrDefault() is { } step && stepTitle(step) is { } title)
        {
            var open = Link($"Read: {title}").Help("Open the solution at the step that teaches this");
            open.Click += (_, _) => read(step);
            links.Children.Add(open);
        }
        if (links.Children.Count > 0) text.Children.Add(links);
        var grid = new Grid { ColumnSpacing = 10, Padding = new Thickness(12, 10, 12, 10) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(mark);
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);
        return grid;
    }

    private static HyperlinkButton Link(string words) => new()
    {
        Content = Ui.Text(words, 12, Palette.AccentText), Padding = new Thickness(0), MinHeight = 0,
    };
}
#endif
