// Ported in part: every piece but Ask Sam in the question's foot (AskTeacherButton comes with help when stuck, in the rooms).
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using OpenGrind.Dossier;

namespace OpenGrind.App;

/// One step of a solution read a step at a time: a system design chapter's phase, or a part of a Build chapter.
/// `Detail` is what the full window's list says under the title: "3 hints", "O(n) time · best", "0–5 min".
public sealed record ChapterStep(int Number, string Title, string Help, string? Detail = null)
{
    public int Id => Number;
}

public static class ChapterStepsExtensions
{
    extension(SystemDesignChapterHTML chapter)
    {
        /// The five phases, as the step bar names them.
        public List<ChapterStep> ReaderSteps => [.. chapter.Steps.Select(s => new ChapterStep(s.StepNumber, s.Title, $"{s.Title} · {s.Minutes}", s.Minutes))];
    }
}

/// The foot of the question: "Draw it first, then compare." with Show solution. Ask Sam isn't on Windows yet. With nothing to show there
/// is no foot.
public sealed partial class ChapterShowSolutionFooter : StackPanel
{
    public ChapterShowSolutionFooter(string line, Action? show, bool disabled = false)
    {
        Children.Add(Hairline.Make());
        var row = new Grid { Height = 54, Padding = new Thickness(20, 0, 20, 0) };
        var words = Ui.Text(line, 12.5, Palette.Label2);
        words.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(words);
        if (show is not null)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words("Show solution", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium)
            {
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, IsEnabled = !disabled,
            };
            button.Click += (_, _) => show();
            row.Children.Add(button);
        }
        Children.Add(row);
    }
}
