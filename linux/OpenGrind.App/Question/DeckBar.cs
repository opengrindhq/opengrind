using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// Where a page is in the round it steps through, in the header row: "Question 2 of 7 · Phone screen" with Previous and Next.
public sealed class DeckBar : UserControl
{
    public DeckBar(AppModel app, string id)
    {
        Focusable = false;
        var deck = app.Deck(id);
        if (deck.Ids.Count <= 1 || !deck.ShowsBar || deck.Title is not { } title) return;
        var counter = deck.Counter(id) ?? (1, deck.Ids.Count);
        var words = Ui.Text(Line(counter.Place, counter.Count, title, app.BackTitle), 12, Palette.Label2, FontWeight.Medium);
        words.MaxLines = 1;
        words.IsHitTestVisible = false;
        words.Margin = new Thickness(0, 0, 8, 0);
        words.VerticalAlignment = VerticalAlignment.Center;

        var back = Ui.Image("chevron.left", 11, Palette.Label2);
        var previous = new OpenGrindButton(Ui.Row(5, back, OpenGrindButton.Words("Previous", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { IsEnabled = deck.Before(id) is not null };
        previous.Click += (_, _) => { if (deck.Before(id) is { } target) app.OpenQuestion(target); };
        previous.Help("Previous question (Ctrl+Alt+←)");
        AutomationProperties.SetName(previous, "Previous question");
        TopRow.Register(previous);

        var done = deck.After(id) is null;
        var forward = Ui.Image("chevron.right", 11, Palette.Label2);
        var next = new OpenGrindButton(Ui.Row(5, OpenGrindButton.Words(done ? "Done" : "Next", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), forward),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            Margin = new Thickness(0, 0, -OpenGrindButton.Inset(OpenGrindButton.Size.Small), 0),
        };
        next.Click += (_, _) => { if (deck.After(id) is { } target) app.OpenQuestion(target); else app.Back(); };
        next.Help(done ? $"Back to {app.BackTitle}" : "Next question (Ctrl+Alt+→)");
        AutomationProperties.SetName(next, done ? $"Done, back to {app.BackTitle}" : "Next question");
        TopRow.Register(next);

        KeyDown += (_, e) =>
        {
            if (e.KeyModifiers != (KeyModifiers.Control | KeyModifiers.Alt)) return;
            if (e.Key == Key.Left && deck.Before(id) is { } prevTarget) { app.OpenQuestion(prevTarget); e.Handled = true; }
            else if (e.Key == Key.Right)
            {
                if (deck.After(id) is { } nextTarget) app.OpenQuestion(nextTarget);
                else app.Back();
                e.Handled = true;
            }
        };

        Content = Ui.Row(4, words, previous, next);
    }

    public static string Line(int position, int count, string title, string backTitle)
    {
        var place = $"Question {position} of {count}";
        return title == backTitle ? place : $"{place} · {title}";
    }
}
