using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace OpenGrind.App;

/// Where a page is in the round it steps through, in the header row: "Question 2 of 7 · Phone screen" with Previous and Next. Nothing
/// with no round. Back leaves the round wherever it was opened, however many steps were taken.
public sealed partial class DeckBar : UserControl
{
    public DeckBar(AppModel app, string id)
    {
        IsTabStop = false;
        var deck = app.Deck(id);
        if (deck.Ids.Count <= 1 || !deck.ShowsBar || deck.Title is not { } title) return;
        // On a numbered list, the number the row shows, out of the list's count.
        var counter = deck.Counter(id) ?? (1, deck.Ids.Count);
        var words = Ui.Text(Line(counter.Place, counter.Count, title, app.BackTitle), 12, Palette.Label2, FontWeights.Medium);
        words.MaxLines = 1;
        // Words only: a double-click on them goes to the title bar behind.
        words.IsHitTestVisible = false;
        words.Margin = new Thickness(0, 0, 8, 0);
        words.VerticalAlignment = VerticalAlignment.Center;

        var back = Ui.Image("chevron.left", 11, Palette.Label2);
        var previous = new OpenGrindButton(Ui.Row(5, back, OpenGrindButton.Words("Previous", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { IsEnabled = deck.Before(id) is not null };
        previous.Click += (_, _) => { if (deck.Before(id) is { } target) app.OpenQuestion(target); };
        previous.Help("Previous question (Ctrl+Alt+←)");
        AutomationProperties.SetName(previous, "Previous question");
        previous.KeyboardAccelerators.Add(new KeyboardAccelerator { Key = VirtualKey.Left, Modifiers = VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu });

        var done = deck.After(id) is null;
        var forward = Ui.Image("chevron.right", 11, Palette.Label2);
        var next = new OpenGrindButton(Ui.Row(5, OpenGrindButton.Words(done ? "Done" : "Next", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), forward),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            // Flush at the trailing edge: the words stop on the page's margin.
            Margin = new Thickness(0, 0, -OpenGrindButton.Inset(OpenGrindButton.Size.Small), 0),
        };
        next.Click += (_, _) => { if (deck.After(id) is { } target) app.OpenQuestion(target); else app.Back(); };
        next.Help(done ? $"Back to {app.BackTitle}" : "Next question (Ctrl+Alt+→)");
        AutomationProperties.SetName(next, done ? $"Done, back to {app.BackTitle}" : "Next question");
        next.KeyboardAccelerators.Add(new KeyboardAccelerator { Key = VirtualKey.Right, Modifiers = VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu });
        Content = Ui.Row(4, words, previous, next);
    }

    /// "Question 2 of 7 · Phone screen", without the name when Back beside it already says it.
    public static string Line(int position, int count, string title, string backTitle)
    {
        var place = $"Question {position} of {count}";
        return title == backTitle ? place : $"{place} · {title}";
    }
}
