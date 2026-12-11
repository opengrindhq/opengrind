using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The end screen's question, where the verdict will go: write the report now, at about this much, or skip it for now. A quiet card, not a
/// dialog: everything else on the page (time per phase, the final code and runs, the transcript) needs no AI and is already below it.
public sealed class ReportChoiceCard : UserControl
{
    public ReportChoiceCard(string interviewer, ReportCostEstimate? estimate, Action write, Action skip, bool learn = false)
    {
        var eyebrow = Ui.Row(10, new SamOrb(SamOrb.MoodType.Idle, 22, showsAura: false),
            new SectionLabel(learn ? "Session over · the summary is next" : "Interview over · the report is next") { VerticalAlignment = VerticalAlignment.Center });
        var title = Ui.Text(learn ? "Write the summary?" : "Write the report?", 26, Palette.Label, FontWeight.Bold);
        title.Margin = new Thickness(0, 12, 0, 0);
        var about = Ui.Text(learn
            ? $"{interviewer} reads the session and writes down what to keep: the pattern, the key insight, the mistakes along the way and what to practice next. It takes about a minute, and can be written later from History."
            : $"{interviewer} reads the transcript, your code and its runs, and gives a verdict with what to work on. It takes about a minute, and can be written later from History.",
            14, Palette.Label2);
        about.TextWrapping = TextWrapping.Wrap;
        about.LineHeight = Math.Round(14 * 1.19) + 3;
        about.MaxWidth = 560;
        about.HorizontalAlignment = HorizontalAlignment.Left;
        about.Margin = new Thickness(0, 8, 0, 0);

        var verb = learn ? "Write the summary" : "Write the report";
        var writeButton = new OpenGrindButton(OpenGrindButton.Words(estimate?.ButtonTitle(verb) ?? verb, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Large),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Large);
        writeButton.Click += (_, _) => write();
        var skipButton = new OpenGrindButton(OpenGrindButton.Words("Skip for now", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Large),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Large);
        skipButton.Click += (_, _) => skip();
        var buttons = Ui.Row(10, writeButton, skipButton);
        buttons.Margin = new Thickness(0, 20, 0, 0);

        var column = Ui.Column(0, eyebrow, title, about, buttons);
        if (estimate is not null)
        {
            var line = new ReportEstimateLine(estimate) { Margin = new Thickness(0, 12, 0, 0) };
            column.Children.Add(line);
        }
        Content = new Border
        {
            Padding = new Thickness(24),
            MaxWidth = 680,
            HorizontalAlignment = HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(16),
            Background = Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = column,
        };
        Focusable = false;
        KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter || e.KeyModifiers != KeyModifiers.None) return;
            e.Handled = true;
            write();
        };
    }
}

/// The model and its likely price, in one quiet mono line: "Claude Opus 5.5 · $0.10–$0.14". On the plan it is the plan's words, set as the note
/// under Start is, so the two read as one family.
public sealed class ReportEstimateLine : UserControl
{
    public ReportEstimateLine(ReportCostEstimate estimate)
    {
        var text = estimate.Price is ReportCostEstimate.PriceType.OnPlan
            ? ReportText.Wrapped(estimate.Detail, 12, Palette.Label3, selectable: true)
            : ReportText.Wrapped(estimate.Detail, 11, Palette.Label3, selectable: true, mono: true);
        text.HorizontalAlignment = HorizontalAlignment.Left;
        Content = text;
        Focusable = false;
        HorizontalAlignment = HorizontalAlignment.Left;
    }
}
