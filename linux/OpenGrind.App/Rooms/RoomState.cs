using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Where you stand on a question that is never solved: a Behavioural question's story, a Fundamentals card's mark.
public abstract record RoomState
{
    public sealed record Story(bool Written) : RoomState;
    public sealed record Card(CardMark? Mark) : RoomState;

    public string Title => this switch
    {
        Story s => s.Written ? "Written" : "Not written",
        Card c => c.Mark?.Title ?? "Not seen",
        _ => "",
    };

    public string Description => this switch
    {
        Story s => s.Written ? "Story written" : "No story yet",
        Card c => c.Mark is { } mark ? $"Marked {mark.Title}" : "Not seen",
        _ => "",
    };

    public IBrush Ink => this switch
    {
        Story s => s.Written ? Palette.Positive : Palette.Label3,
        Card c => c.Mark is { } mark ? RoomStateInk.Of(mark) : Palette.Label3,
        _ => Palette.Label3,
    };
}

public static class RoomStateInk
{
    public static SolidColorBrush Of(CardMark mark) => mark switch { CardMark.Knew => Palette.Positive, CardMark.Partly => Palette.Warning, _ => Palette.Negative };
    public static SolidColorBrush Fill(CardMark mark) => mark switch { CardMark.Knew => Palette.PositiveFill, CardMark.Partly => Palette.WarningFill, _ => Palette.NegativeFill };
}

public sealed partial class AppModel
{
    public RoomState? RoomStateOf(string id, string? domain) => domain switch
    {
        "behavioural" => new RoomState.Story(StoryDates.ContainsKey(id)),
        "fundamentals" => new RoomState.Card(CardMarks.TryGetValue(id, out var record) ? record.Mark : null),
        _ => null,
    };

    public bool IsDone(string id) => WorkFacts.IsDone(id);
}

public sealed class QuestionGlyph : UserControl
{
    public QuestionGlyph(AppModel app, string id, string? domain, QuestionStatus? status = null, bool reported = false, double size = 16)
    {
        Control glyph;
        switch (app.RoomStateOf(id, domain))
        {
            case RoomState.Story story:
                glyph = StatusGlyph.Make(story.Written ? QuestionStatus.Solved : QuestionStatus.None, false, size, story.Description);
                break;
            case RoomState.Card { Mark: CardMark.Not } card:
                var ring = new Grid { Width = size, Height = size };
                ring.Children.Add(new Ellipse { Width = size - 1.5, Height = size - 1.5, Stroke = Palette.Negative, StrokeThickness = 1.5, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
                ring.Children.Add(new Ellipse { Width = size * 0.38, Height = size * 0.38, Fill = Palette.Negative, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
                ring.Help(card.Description);
                AutomationProperties.SetName(ring, card.Description);
                glyph = ring;
                break;
            case RoomState.Card card:
                glyph = StatusGlyph.Make(card.Mark == CardMark.Knew ? QuestionStatus.Solved : card.Mark == CardMark.Partly ? QuestionStatus.Attempted : QuestionStatus.None, false, size, card.Description);
                break;
            default:
                glyph = StatusGlyph.Make(status ?? app.Status(id), reported, size, null);
                break;
        }
        Content = glyph;
        Width = size;
        Height = size;
        Focusable = false;
    }
}

public sealed class RoomStateLabel : UserControl
{
    public RoomStateLabel(RoomState state)
    {
        var words = Ui.Text(state.Title, 11.5, state.Ink, FontWeight.Medium);
        words.MaxLines = 1;
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = words;
        Focusable = false;
        this.Help(state.Description);
    }
}
