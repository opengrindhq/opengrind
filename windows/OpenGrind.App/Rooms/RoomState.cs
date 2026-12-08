// Ported in part: the state of a story or a card, and the glyph and label that show it. Stories and cards are read from user.db; writing them
// comes with the Windows rooms.
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Where you stand on a question that is never solved: a Behavioural question's story, a Fundamentals card's mark. A row shows this in place of
/// the solved circle and the difficulty, which mean nothing for them.
public abstract record RoomState
{
    public sealed record Story(bool Written) : RoomState;
    public sealed record Card(CardMark? Mark) : RoomState;

    /// What a row says.
    public string Title => this switch
    {
        Story s => s.Written ? "Written" : "Not written",
        Card c => c.Mark?.Title ?? "Not seen",
        _ => "",
    };

    /// The same, standing on its own in a tooltip or for a screen reader.
    public string Description => this switch
    {
        Story s => s.Written ? "Story written" : "No story yet",
        Card c => c.Mark is { } mark ? $"Marked {mark.Title}" : "Not seen",
        _ => "",
    };

    public Brush Ink => this switch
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
    /// A story's or a card's own state; null for a question you solve. `domain` is the question's (`CatalogEntry.Domain`).
    public RoomState? RoomStateOf(string id, string? domain) => domain switch
    {
        "behavioural" => new RoomState.Story(StoryDates.ContainsKey(id)),
        "fundamentals" => new RoomState.Card(CardMarks.TryGetValue(id, out var record) ? record.Mark : null),
        _ => null,
    };

    /// Whether a question counts as done in a list's count: solved, a story written for it, or a card you knew.
    public bool IsDone(string id) => WorkFacts.IsDone(id);
}

/// A question's circle in a row: your status, or for a story or a card its own state, drawn as Explore draws it.
public sealed partial class QuestionGlyph : UserControl
{
    public QuestionGlyph(AppModel app, string id, string? domain, QuestionStatus? status = null, bool reported = false, double size = 16)
    {
        FrameworkElement glyph;
        switch (app.RoomStateOf(id, domain))
        {
            case RoomState.Story story:
                glyph = StatusGlyph.Make(story.Written ? QuestionStatus.Solved : QuestionStatus.None, false, size, story.Description);
                break;
            case RoomState.Card { Mark: CardMark.Not } card:
                var ring = new Grid { Width = size, Height = size };
                ring.Children.Add(new Ellipse { Width = size - 1.5, Height = size - 1.5, Stroke = Palette.Negative, StrokeThickness = 1.5 });
                ring.Children.Add(new Ellipse { Width = size * 0.38, Height = size * 0.38, Fill = Palette.Negative });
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
        IsTabStop = false;
    }
}

/// A story's or a card's state as a word, where a question's difficulty would be.
public sealed partial class RoomStateLabel : UserControl
{
    public RoomStateLabel(RoomState state)
    {
        var words = Ui.Text(state.Title, 11.5, state.Ink, FontWeights.Medium);
        words.MaxLines = 1;
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = words;
        IsTabStop = false;
        this.Help(state.Description);
    }
}
