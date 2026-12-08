// Ported in full, as code-built controls.
using OpenGrind.Core;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
#endif

namespace OpenGrind.App;

/// What a report page is about, as the tag at the top of its header says it.
public enum PageKind { Interview, Practice, Learn, Assessment, Progress }

public static class PageKindWords
{
    extension(PageKind kind)
    {
        /// The tag's word, in capitals.
        public string Tag => kind switch
        {
            PageKind.Interview => "INTERVIEW",
            PageKind.Practice => "PRACTICE",
            PageKind.Learn => "LEARN",
            PageKind.Assessment => "ASSESSMENT",
            _ => "PROGRESS",
        };

        public string Symbol => kind switch
        {
            PageKind.Interview => "person.wave.2",
            PageKind.Practice => "pencil.and.scribble",
            PageKind.Learn => "graduationcap",
            PageKind.Assessment => "timer",
            _ => "chart.line.uptrend.xyaxis",
        };
    }
}

#if !OG_PURE
/// The top of every report page: the kind's tag and the date, the title, then the difficulty and the facts (language, time used, mode,
/// interviewer) on one line.
///
///     new ReportHeader(PageKind.Interview, document.Problem.Title, document.StartedAt, difficulty: document.Problem.Difficulty,
///         facts: ["Python 3", "44 of 45 min", "Voice"])
///
/// `lead` is a line above the title ("Random interview. The problem was"). Leave out what a page doesn't have: no date, no difficulty,
/// no facts.
public sealed partial class ReportHeader : UserControl
{
    public ReportHeader(PageKind kind, string title, DateTimeOffset? date = null, string? lead = null, Difficulty? difficulty = null,
        IReadOnlyList<string>? facts = null)
    {
        IsTabStop = false;
        var eyebrow = Ui.Row(10, new PageTag(kind) { VerticalAlignment = VerticalAlignment.Center });
        if (date is { } when)
        {
            var stamp = Ui.Text(Format.LongDateTime(when), 11.5, Palette.Label3);
            stamp.VerticalAlignment = VerticalAlignment.Center;
            eyebrow.Children.Add(stamp);
        }
        var column = Ui.Column(0, eyebrow);
        if (lead is not null)
        {
            var line = Ui.Text(lead, 13, Palette.Label2);
            line.Margin = new Thickness(0, 10, 0, 0);
            column.Children.Add(line);
        }
        var heading = ReportText.Display(title, 36, Palette.Label, selectable: true);
        heading.TextWrapping = TextWrapping.Wrap;
        heading.Margin = new Thickness(0, 8, 0, 0);
        column.Children.Add(heading);
        if (difficulty is not null || facts is { Count: > 0 })
        {
            var meta = Ui.Row(10);
            if (difficulty is { } level) meta.Children.Add(new DifficultyPill(level) { VerticalAlignment = VerticalAlignment.Center });
            if (facts is { Count: > 0 }) meta.Children.Add(new MiddotFlow(facts, size: 13) { VerticalAlignment = VerticalAlignment.Center });
            meta.Margin = new Thickness(0, 12, 0, 0);
            column.Children.Add(meta);
        }
        Content = column;
    }
}

/// The kind's tag: its symbol and word in a quiet outlined pill, as `KindTag` draws a History row's.
public sealed partial class PageTag : UserControl
{
    public PageTag(PageKind kind)
    {
        var symbol = Ui.Image(kind.Symbol, 9, Palette.Label2);
        symbol.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text(kind.Tag, 9.5, Palette.Label2, FontWeights.SemiBold);
        words.CharacterSpacing = Font.Tracking(0.6, 9.5);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 18, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), Background = Palette.Sunken, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = Ui.Row(4, symbol, words),
        };
        IsTabStop = false;
        AutomationProperties.SetName(this, kind.Tag);
    }
}
#endif
