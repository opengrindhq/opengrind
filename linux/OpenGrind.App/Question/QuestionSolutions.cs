using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed class QuestionSolutionsTab : UserControl
{
    public QuestionSolutionsTab(AppModel app, CatalogEntry entry, QuestionPageData page, Action retry, bool revealed, Action reveal)
    {
        if (QuestionTabRequest.Shared.RevealsSolutions && !revealed) reveal();
        var solution = new ApproachSolution(page.Question, page.Dossier);
        Control content;
        if (page.IsLoading)
        {
            content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false) { Margin = new Thickness(26, 22, 26, 0) };
        }
        else if (page.FailureValue is { } failure)
        {
            content = Padded(QuestionUnavailableNote.Make(failure, retry));
        }
        else if (entry.Formats.Count > 0)
        {
            content = Padded(NoSolutionYet.Make());
        }
        else if (solution.IsEmpty)
        {
            content = Padded(new EmptyNote("lightbulb", "No solutions yet",
                entry.IsPlayable ? "None are published for this question yet." : "This question isn't written up yet, so it has no solutions."));
        }
        else if (!revealed)
        {
            var show = new OpenGrindButton(OpenGrindButton.Words("Show solutions"));
            show.Click += (_, _) => reveal();
            content = Padded(new EmptyNote("eye.slash", "Solutions are hidden", "They give the approach away. Practice or Learn first, then come back to compare.", show));
        }
        else
        {
            content = new ApproachSolutionView(solution, app.Defaults.SolutionLanguage, language =>
            {
                app.Defaults.SolutionLanguage = language;
                if (!app.Options.IsTour) app.Defaults.Save();
            });
        }
        Content = content;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        Focusable = false;
    }

    private static Control Padded(Control note)
    {
        note.Margin = new Thickness(26, 42, 26, 0);
        note.VerticalAlignment = VerticalAlignment.Top;
        return note;
    }
}

public sealed class QuestionAttemptsTab : UserControl
{
    public QuestionAttemptsTab(AppModel app, CatalogEntry entry)
    {
        var rows = QuestionAttempts.Rows(app.History, entry.Id);
        if (rows.Count == 0)
        {
            Control? action = null;
            if (entry.IsPlayable)
            {
                var button = SessionKindButton.Make(SessionKind.Practice, () => app.StartSession(entry.Id, SessionKind.Practice));
                button.IsEnabled = app.CanStartSomethingNew;
                action = button;
            }
            Content = new EmptyNote("clock.arrow.circlepath", "No attempts yet", "Your Learn, Practice and Interview sessions on this question will be listed here.", action)
            {
                Margin = new Thickness(0, 20, 0, 0),
            };
        }
        else
        {
            Content = new QuestionAttemptsList(app, rows);
        }
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Focusable = false;
    }
}

public static class QuestionAttempts
{
    public static List<SessionHistoryEntry> Rows(IEnumerable<SessionHistoryEntry> history, string question) =>
        [.. history.Where(e => e.Problem.Id == question && e.HasOwnRow)];

    public static string Details(SessionHistoryEntry entry)
    {
        var parts = new List<string>();
        if (entry.Practice is { } practice)
        {
            parts.Add(Format.MinutesUsed(practice.TimeTaken, practice.TargetMinutes));
            if (practice.HintsRevealed.Count > 0) parts.Add($"{practice.HintsRevealed.Count} hint{(practice.HintsRevealed.Count == 1 ? "" : "s")}");
            if (practice.SolutionShown) parts.Add("solution shown");
        }
        else if (entry.Duration is { } elapsed)
        {
            parts.Add(entry.Record.Kind == SessionKind.Learn ? Format.Duration(elapsed) : Format.MinutesUsed(elapsed, entry.Record.DurationMinutes));
        }
        parts.Add(entry.LanguageLabel);
        return string.Join(" · ", parts);
    }
}

public sealed class QuestionAttemptsList : UserControl
{
    public QuestionAttemptsList(AppModel app, List<SessionHistoryEntry> rows)
    {
        var column = new StackPanel();
        foreach (var row in rows)
        {
            if (row != rows[0])
            {
                var rule = Hairline.Make();
                rule.Margin = new Thickness(14, 0, 14, 0);
                column.Children.Add(rule);
            }
            var id = row.Id;
            column.Children.Add(new AttemptRow(row, () => app.OpenReport(id)));
        }
        Content = new Border
        {
            Padding = new Thickness(4),
            Background = Palette.Card,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Child = column,
        };
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;
        Focusable = false;
    }
}

internal sealed class AttemptRow : UserControl
{
    public AttemptRow(SessionHistoryEntry entry, Action open)
    {
        var tag = new KindTag(entry.Kind) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        var when = Ui.Text(Ago.Day(entry.Date), 13, Palette.Label, FontWeight.Medium);
        when.Help(Format.DateTime(entry.Date));
        var details = Ui.Text(QuestionAttempts.Details(entry), 12, Palette.Label3);
        details.MaxLines = 1;
        details.TextTrimming = TextTrimming.CharacterEllipsis;
        var middle = Ui.Column(3, when, details);
        middle.VerticalAlignment = VerticalAlignment.Center;
        var outcome = Outcome(entry);
        outcome.Width = 150;
        outcome.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.right", 11, Palette.Label3);
        chevron.FontWeight = FontWeight.SemiBold;
        chevron.VerticalAlignment = VerticalAlignment.Center;

        var line = new Grid { ColumnSpacing = 16 };
        line.ColumnDefinitions.Add(new ColumnDefinition(96, GridUnitType.Pixel));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(150, GridUnitType.Pixel));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(middle, 1);
        Grid.SetColumn(outcome, 2);
        Grid.SetColumn(chevron, 3);
        line.Children.Add(tag);
        line.Children.Add(middle);
        line.Children.Add(outcome);
        line.Children.Add(chevron);

        var face = new Border { Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(10), Child = line };
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch };
        Hover.Track(button, (hovering, _) => RowBackground.Paint(face, false, hovering));
        button.Click += (_, _) => open();
        AutomationProperties.SetName(button, entry.Kept is not null ? "Unfinished, resume" : entry.OpenLabel);
        Content = button;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Focusable = false;
    }

    private static Control Outcome(SessionHistoryEntry entry)
    {
        if (entry.Kept is not null)
        {
            var play = Ui.Image("play.fill", 12.5, Palette.AccentColor);
            play.VerticalAlignment = VerticalAlignment.Center;
            var words = Ui.Text("Unfinished, resume", 12.5, Palette.AccentColor, FontWeight.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            return Ui.Row(6, play, words);
        }
        if (entry.IsPractice)
        {
            if (entry.Practice?.FinalTally is { } final)
            {
                var glyph = Ui.Image(final.PassedEveryTest ? "checkmark.circle.fill" : "xmark.circle.fill", 12.5, final.PassedEveryTest ? Palette.Positive : Palette.Negative);
                return Tally(glyph, Ui.Text($"{final.Passed}/{final.Total} passed", 12.5, Palette.Label, FontWeight.Medium));
            }
            if (entry.Practice?.ExamplesOnlyTally is { } run)
            {
                var glyph = Ui.Image("circle.dashed", 12.5, Palette.Label3);
                return Tally(glyph, Ui.Text($"Examples {run.ExamplesPassed}/{run.ExamplesTotal}", 12.5, Palette.Label2, FontWeight.Medium));
            }
            return Ui.Text("Not run", 12.5, Palette.Label3, FontWeight.Medium);
        }
        if (entry.Record.Kind == SessionKind.Learn && entry.Outcome?.Pattern is { } pattern)
        {
            var words = Ui.Text(pattern, 12.5, Palette.Label, FontWeight.Medium);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            return words;
        }
        if (entry.Overall is { } overall) return new SignalLabel(overall, 12.5);
        return Ui.Text(entry.IsComplete ? "No report" : "Interrupted", 12.5, Palette.Label3);
    }

    private static StackPanel Tally(TextBlock glyph, TextBlock words)
    {
        glyph.VerticalAlignment = VerticalAlignment.Center;
        words.VerticalAlignment = VerticalAlignment.Center;
        return Ui.Row(6, glyph, words);
    }
}
