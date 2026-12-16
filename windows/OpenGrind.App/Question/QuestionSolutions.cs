// Ported whole. Under OG_PURE (OpenGrind.App.Tests) only `QuestionAttempts` is compiled.
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Dossier;
#endif
using OpenGrind.Session;

namespace OpenGrind.App;

#if !OG_PURE
/// What a question's page opens as its solution: a DSA or SQL question's approaches with the question and the hints before them, a Build
/// question's chapter in the format picked, or a Codebase question's chapter, loaded only once it is asked for.
public static class QuestionSolutions
{
    /// `loadHeldBack` reads what a Codebase question holds back. The page keeps what it read, as this is asked again on each change.
    public static SolutionOpener.Source Source(AppModel app, CatalogEntry entry, QuestionPageData page, SolutionPlace place, Func<Task<CodebaseHeldBack>> loadHeldBack)
    {
        if (!entry.ListsSolution) return new SolutionOpener.Source.None();
        PageSolution Solution(string category, PageSolution.Kind kind) => new(entry.Title, category, kind, place) { Practice = Practice(app, entry) };
        if (entry.IsCodebase)
        {
            return new SolutionOpener.Source.HeldBack(async () => Solution("Codebase", new PageSolution.Kind.Codebase(entry, await loadHeldBack())));
        }
        if (page.IsLoading) return new SolutionOpener.Source.Reading();
        // The Problem tab says why, and offers to try again.
        if (page.FailureValue is not null) return new SolutionOpener.Source.None();
        // A Build question's solution is its chapter; one without a chapter has none yet.
        if (entry.IsBuild)
        {
            return page.Question is { Chapter: { Offered.Count: > 0 } chapter } question
                ? new SolutionOpener.Source.Ready(Solution("Build", new PageSolution.Kind.Build(entry, question, chapter)))
                : new SolutionOpener.Source.None();
        }
        var approaches = new ApproachSolution(page.Question, page.Dossier);
        if (approaches.IsEmpty) return new SolutionOpener.Source.None();
        var statement = page.Statement is { } read ? read with { Title = entry.Title } : null;
        return new SolutionOpener.Source.Ready(Solution(entry.IsSQL ? "SQL" : "DSA", new PageSolution.Kind.Approaches(approaches, statement, Hints(page))));
    }

    /// The question's hints, gentlest first.
    public static List<string> Hints(QuestionPageData page) =>
        [.. (page.Question?.Hints ?? page.Dossier?.Hints ?? []).Select(h => h.Text)];

    /// Practice on the question, as the page's Practice tile starts it; null where the tile can't.
    public static Action? Practice(AppModel app, CatalogEntry entry)
    {
        if (!entry.IsPlayable) return null;
        return () =>
        {
            if (!app.CanStartSomethingNew || app.PracticeOpening is not null) return;
            app.FullSolution = null;
            app.StartSession(entry.Id, SessionKind.Practice);
        };
    }
}

// Attempts

/// Your sessions on this question, newest first; each opens its report or attempt in History.
public sealed partial class QuestionAttemptsTab : UserControl
{
    public QuestionAttemptsTab(AppModel app, CatalogEntry entry)
    {
        var rows = QuestionAttempts.Rows(app.History, entry.Id);
        if (rows.Count == 0)
        {
            UIElement? action = null;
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
        IsTabStop = false;
    }
}
#endif

/// What a question's page reads from History: its own rows (a help session has none), and what each row says under its date. Pure, so it
/// is tested without a window.
public static class QuestionAttempts
{
    /// This question's own History rows, newest first: what its Attempts tab lists and counts, its status says and its start strip's nudge reads.
    public static List<SessionHistoryEntry> Rows(IEnumerable<SessionHistoryEntry> history, string question) =>
        [.. history.Where(e => e.Problem.Id == question && e.HasOwnRow)];

    /// "12 of 30 min · 1 hint · Python 3": the time used, the help taken and the language.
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

#if !OG_PURE
/// A question's sessions, newest first; each opens its report.
public sealed partial class QuestionAttemptsList : UserControl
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
            Padding = new Thickness(4), Background = Palette.Card, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), Child = column,
        };
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;
        IsTabStop = false;
    }
}

internal sealed partial class AttemptRow : UserControl
{
    public AttemptRow(SessionHistoryEntry entry, Action open)
    {
        var tag = new KindTag(entry.Kind) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        var when = Ui.Text(Ago.Day(entry.Date), 13, Palette.Label, FontWeights.Medium);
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
        chevron.FontWeight = FontWeights.SemiBold;
        chevron.VerticalAlignment = VerticalAlignment.Center;

        var line = new Grid { ColumnSpacing = 16 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(96) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
        IsTabStop = false;
    }

    private static FrameworkElement Outcome(SessionHistoryEntry entry)
    {
        if (entry.Kept is not null)
        {
            // Unfinished: pressing the row resumes it.
            var play = Ui.Image("play.fill", 12.5, Palette.AccentColor);
            play.VerticalAlignment = VerticalAlignment.Center;
            var words = Ui.Text("Unfinished, resume", 12.5, Palette.AccentColor, FontWeights.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            return Ui.Row(6, play, words);
        }
        if (entry.IsPractice)
        {
            if (entry.Practice?.FinalTally is { } final)
            {
                var glyph = Ui.Image(final.PassedEveryTest ? "checkmark.circle.fill" : "xmark.circle.fill", 12.5, final.PassedEveryTest ? Palette.Positive : Palette.Negative);
                return Tally(glyph, Ui.Text($"{final.Passed}/{final.Total} passed", 12.5, Palette.Label, FontWeights.Medium));
            }
            if (entry.Practice?.ExamplesOnlyTally is { } run)
            {
                var glyph = Ui.Image("circle.dashed", 12.5, Palette.Label3);
                return Tally(glyph, Ui.Text($"Examples {run.ExamplesPassed}/{run.ExamplesTotal}", 12.5, Palette.Label2, FontWeights.Medium));
            }
            return Ui.Text("Not run", 12.5, Palette.Label3, FontWeights.Medium);
        }
        if (entry.Record.Kind == SessionKind.Learn && entry.Outcome?.Pattern is { } pattern)
        {
            var words = Ui.Text(pattern, 12.5, Palette.Label, FontWeights.Medium);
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
#endif
