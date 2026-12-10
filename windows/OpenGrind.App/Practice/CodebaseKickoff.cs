using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
#endif

namespace OpenGrind.App;

// The card that opens a Codebase round (the Codebase room's designs, 2 Dec): the steps, what opens each one, what this room has and
// doesn't. It takes the editor's place, so nothing is drawn over the web view. What it says is `CodebaseKickoffPlan`, outside any view,
// so it is tested; the view only draws it.

/// What the kickoff card says for one room: its eyebrow and title, a row per phase, the last row, and the fact tiles that are true of
/// this room only.
public sealed record CodebaseKickoffPlan(
    string Eyebrow, string Title, List<CodebaseKickoffPlan.Row> Rows, string Finish, string? FinishMinutes, List<CodebaseKickoffPlan.Fact> Facts,
    string? Note, string Start)
{
    /// `Sentence` is the first sentence of the phase's brief; `Minutes` is "10 min", when the phase's pacing is known for the format. `Opens`
    /// is the line under the step. A fresh card: what opens the next step (null on the last step). A card drawn from progress: a locked
    /// step says what opens it, and any other step has none. `State` is where the person is in the step: a fresh card draws step 1 as
    /// current and the rest as open, a card drawn from progress takes each from the step bar. `Progress` is the current step's count, as
    /// the step bar says it ("1/3 answered"), null for any other step.
    public sealed record Row(
        int Number, string Title, string Sentence, string? Minutes, string? Opens,
        CodebaseStep.StateType State = CodebaseStep.StateType.Open, string? Progress = null);

    public sealed record Fact(string Label, string Text);

    /// Where the card is: a practice, an Interview, or an online assessment's card between the parts.
    public enum Setting { Practice, Interview, Assessment }

    /// How the person talks to an interviewer: aloud, or by typing.
    public enum Talk { Voice, Typed }

    /// `steps` are the step bar's states (`CodebaseRoom.Steps`) and `started` is whether the round is under way. A card that has
    /// started is drawn from them, and its button takes the person back to where they were. A fresh card, and an assessment's card
    /// between the parts, ignore both.
    ///
    /// `minutes` is the round's length; `roundMinutes` an Interview's own plan (intro, each phase by id, "wrap-up"), which wins over the
    /// phase's pacing. `holdKey` is the talk key's name when hold to talk is on; `muteKey` is how the room names its mute key.
    public static CodebaseKickoffPlan Make(
        CodebaseQuestion question, CodebaseFormat format, Setting setting, int minutes, Dictionary<string, double>? roundMinutes = null,
        string interviewerName = "Sam", Talk talk = Talk.Voice, string? holdKey = null, string muteKey = "⌘M",
        List<CodebaseStep>? steps = null, bool started = false)
    {
        roundMinutes ??= [];
        var phases = question.PhasesFor(format);
        var drawn = started && setting != Setting.Assessment && steps is not null && steps.Count == phases.Count ? steps : [];
        var rows = new List<Row>();
        for (var index = 0; index < phases.Count; index++)
        {
            var phase = phases[index];
            double? paced = null;
            if (roundMinutes.TryGetValue(phase.Id, out var own)) paced = own;
            else if (phase.Minutes is { } pacing && pacing.TryGetValue(RawEnum.Of(format), out var known)) paced = known;
            var row = new Row(
                index + 1, phase.Title, CodebaseProgress.FirstSentence(phase.Brief), MinutesText(paced),
                index + 1 < phases.Count ? Opens(phase, index + 2, question.ExplainQuestions(phase.Id).Count) : null,
                index == 0 ? CodebaseStep.StateType.Current : CodebaseStep.StateType.Open);
            if (index < drawn.Count)
            {
                var step = drawn[index];
                row = row with { State = step.State, Progress = step.Progress, Opens = step.State == CodebaseStep.StateType.Locked ? step.OpensWhen : null };
            }
            rows.Add(row);
        }
        var facts = new List<Fact>();
        if (setting == Setting.Interview)
        {
            facts.Add(talk == Talk.Voice
                ? new Fact("Talking", holdKey is not null ? $"Hold {holdKey} to talk. Mute with {muteKey}" : $"Open mic. Mute with {muteKey}")
                : new Fact("Talking", "Type to the interviewer"));
        }
        if (format.WithAI) facts.Add(new Fact("Assistant", format == CodebaseFormat.Assessment ? "Hints only" : "Reads the files. Can't edit them."));
        if (setting == Setting.Interview) facts.Add(new Fact($"{interviewerName} sees", format.WithAI ? "Your edits, runs and prompts" : "Your edits and runs"));
        string eyebrow, finish;
        string? note;
        switch (setting)
        {
            case Setting.Interview:
                eyebrow = $"Your round · {minutes} minutes";
                finish = $"Finish runs the hidden tests, and {interviewerName} writes your report.";
                note = "The clock is running. Plan, in the top row, shows this again.";
                break;
            case Setting.Assessment:
                eyebrow = $"Assessment · {minutes} minutes";
                finish = "Submit runs the hidden tests.";
                note = null;
                break;
            default:
                eyebrow = "Your project";
                finish = "Finish runs the hidden tests.";
                note = drawn.Count == 0 ? "Plan, in the top row, shows this again." : "Your files are as you left them.";
                break;
        }
        double? wrapUp = roundMinutes.TryGetValue("wrap-up", out var wrap) ? wrap : null;
        return new CodebaseKickoffPlan(
            eyebrow, TitleFor(phases.Count), rows, finish, setting == Setting.Interview ? MinutesText(wrapUp) : null,
            facts, note, setting == Setting.Assessment ? "Start part 2" : StartWords(drawn));
    }

    /// The button: "Start step 1" on a fresh card, else the way back to where the person was.
    public static string StartWords(List<CodebaseStep> steps)
    {
        if (steps.Count == 0) return "Start step 1";
        if (steps.All(s => s.State == CodebaseStep.StateType.Done)) return "Back to the round";
        var there = steps.FirstOrDefault(s => s.State == CodebaseStep.StateType.Current)
            ?? steps.FirstOrDefault(s => s.State == CodebaseStep.StateType.Open)
            ?? steps.FirstOrDefault(s => s.State != CodebaseStep.StateType.Done);
        return $"Back to step {there?.Number ?? 1}";
    }

    /// "Three steps. Each one opens the next."
    public static string TitleFor(int steps)
    {
        if (steps <= 1) return "One step, then you finish.";
        var word = Word(steps);
        return $"{char.ToUpperInvariant(word[0])}{word[1..]} steps. Each one opens the next.";
    }

    private static string Word(int count)
    {
        string[] words = ["two", "three", "four", "five", "six", "seven", "eight", "nine"];
        return count is >= 2 and <= 9 ? words[count - 2] : count.ToString(CultureInfo.InvariantCulture);
    }

    private static string Opens(CodebasePhase phase, int next, int questions) => phase.Kind switch
    {
        CodebasePhaseKind.Explain => $"Opens step {next} when you submit {(questions == 1 ? "your answer" : questions == 2 ? "both" : $"all {Word(questions)}")}",
        CodebasePhaseKind.Fix or CodebasePhaseKind.Build => $"Opens step {next} when one Run passes every example",
        _ => $"Opens step {next} when one Run passes every test a Run judges",
    };

    private static string? MinutesText(double? minutes)
    {
        if (minutes is not { } value || value <= 0) return null;
        return value == Math.Round(value) ? $"{(int)value} min" : $"{value.ToString(CultureInfo.InvariantCulture)} min";
    }
}

#if !OG_PURE

/// The card, in the editor's place. Return and the button close it (an online assessment's own card keeps its button apart from Return, so
/// a Return typed as part 1's clock ends doesn't start part 2's).
public sealed partial class CodebaseKickoffView : UserControl
{
    /// `returnStarts`: Return starts too, the room's card; the between card's button is never the default action. `lead` is a line above the
    /// eyebrow, for the between card ("Part 1 handed in.").
    public CodebaseKickoffView(CodebaseKickoffPlan plan, Action start, bool returnStarts = true, string? lead = null)
    {
        var head = Ui.Column(6);
        if (lead is not null)
        {
            var tick = Ui.Image("checkmark.circle", 13, Palette.Label3);
            head.Children.Add(Ui.Row(6, tick, Ui.Text(lead, 12.5, Palette.Label3)));
        }
        head.Children.Add(new SectionLabel(plan.Eyebrow, Palette.AccentText));
        var title = Ui.Text(plan.Title, 22, Palette.Label, FontWeights.Bold);
        Font.Display(title, 22, FontWeights.Bold);
        title.TextWrapping = TextWrapping.Wrap;
        head.Children.Add(title);

        var steps = Ui.Column(0);
        foreach (var row in plan.Rows)
        {
            steps.Children.Add(StepRow(row));
            steps.Children.Add(Hairline.Make());
        }
        steps.Children.Add(FinishRow(plan));

        var card = Ui.Column(16, head, steps);
        if (plan.Facts.Count > 0) card.Children.Add(Tiles(plan.Facts));

        var button = new OpenGrindButton(
            Ui.Row(8, OpenGrindButton.Words(plan.Start, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
                returnStarts ? new KeyHint(KeyHint.Windows("↩"), KeyHint.StyleKind.OnAccent) : new Grid()),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Right };
        button.Click += (_, _) => start();
        if (returnStarts)
        {
            var accelerator = new KeyboardAccelerator { Key = VirtualKey.Enter };
            accelerator.Invoked += (_, e) =>
            {
                // A Return typed into a field is the field's.
                if (FocusManager.GetFocusedElement(XamlRoot) is TextBox or RichEditBox or PasswordBox) return;
                e.Handled = true;
                start();
            };
            button.KeyboardAccelerators.Add(accelerator);
        }
        var foot = new Grid { ColumnSpacing = 10 };
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (plan.Note is { } note)
        {
            var words = Ui.Text(note, 12, Palette.Label3);
            words.TextWrapping = TextWrapping.Wrap;
            words.VerticalAlignment = VerticalAlignment.Center;
            foot.Children.Add(words);
        }
        Grid.SetColumn(button, 1);
        foot.Children.Add(button);
        card.Children.Add(foot);

        var frame = new Border
        {
            MaxWidth = 620, Margin = new Thickness(24), Padding = new Thickness(26, 24, 26, 20), CornerRadius = new CornerRadius(16),
            Background = Palette.Card, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), Child = card,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        Content = new Grid { Background = Palette.Panel, Children = { new ScrollViewer { Content = frame, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } } };
        IsTabStop = false;
    }

    private static FrameworkElement StepRow(CodebaseKickoffPlan.Row row)
    {
        var current = row.State == CodebaseStep.StateType.Current;
        var done = row.State == CodebaseStep.StateType.Done;
        FrameworkElement face;
        switch (row.State)
        {
            case CodebaseStep.StateType.Done:
                var tick = Ui.Image("checkmark", 10, Palette.Positive);
                tick.FontWeight = FontWeights.Bold;
                face = tick;
                break;
            case CodebaseStep.StateType.Locked:
                face = Ui.Image("lock", 10, Palette.Label3);
                break;
            default:
                var number = Ui.Text(row.Number.ToString(CultureInfo.InvariantCulture), 11, current ? Palette.OnAccent : Palette.Label2, FontWeights.Bold, mono: true);
                face = number;
                break;
        }
        face.HorizontalAlignment = HorizontalAlignment.Center;
        face.VerticalAlignment = VerticalAlignment.Center;
        var badge = new Border
        {
            Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Child = face, VerticalAlignment = VerticalAlignment.Top,
            Background = row.State switch { CodebaseStep.StateType.Done => Palette.PositiveFill, CodebaseStep.StateType.Current => Palette.AccentColor, _ => null },
            BorderBrush = row.State == CodebaseStep.StateType.Locked ? Palette.Line : Palette.Line2,
            BorderThickness = new Thickness(current || done ? 0 : 1.5),
        };
        var text = Ui.Column(2, Ui.Text(row.Title, 14, done ? Palette.Label2 : Palette.Label, FontWeights.SemiBold));
        var sentence = Ui.Text(row.Sentence, 12.5, done ? Palette.Label3 : Palette.Label2);
        sentence.TextWrapping = TextWrapping.Wrap;
        text.Children.Add(sentence);
        if (row.Progress is { } progress) text.Children.Add(Ui.Text(progress, 11.5, Palette.AccentText, mono: true));
        if (row.Opens is { } opens)
        {
            var line = Ui.Text(opens, 12, current ? Palette.AccentText : Palette.Label2, current ? FontWeights.SemiBold : FontWeights.Medium);
            line.TextWrapping = TextWrapping.Wrap;
            text.Children.Add(line);
        }
        return Row(badge, text, row.Minutes, done);
    }

    private static FrameworkElement FinishRow(CodebaseKickoffPlan plan)
    {
        var flag = Ui.Image("flag.checkered", 12, Palette.Label2);
        flag.Width = 22;
        flag.VerticalAlignment = VerticalAlignment.Top;
        var words = Ui.Text(plan.Finish, 12.5, Palette.Label2);
        words.TextWrapping = TextWrapping.Wrap;
        return Row(flag, words, plan.FinishMinutes);
    }

    /// A glyph or number at the left, the words, and the minutes at the right, with the row's own padding.
    private static FrameworkElement Row(FrameworkElement lead, FrameworkElement words, string? minutes, bool quiet = false)
    {
        var row = new Grid { ColumnSpacing = 12, Padding = new Thickness(0, 10, 0, 10) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(lead);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        if (minutes is not null)
        {
            var time = Ui.Text(minutes, 12, quiet ? Palette.Label3 : Palette.Label2, mono: true);
            time.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetColumn(time, 2);
            row.Children.Add(time);
        }
        return row;
    }

    private static FrameworkElement Tiles(List<CodebaseKickoffPlan.Fact> facts)
    {
        var grid = new Grid { ColumnSpacing = 8 };
        for (var index = 0; index < facts.Count; index++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var value = Ui.Text(facts[index].Text, 12.5, Palette.Label, FontWeights.Medium);
            value.TextWrapping = TextWrapping.Wrap;
            var tile = new Border
            {
                Padding = new Thickness(12, 10, 12, 10), CornerRadius = new CornerRadius(10), Background = Palette.Fill, VerticalAlignment = VerticalAlignment.Top,
                Child = Ui.Column(3, Ui.Text(facts[index].Label, 11, Palette.Label3, FontWeights.SemiBold), value),
            };
            Grid.SetColumn(tile, index);
            grid.Children.Add(tile);
        }
        return grid;
    }
}

public static class CodebaseKickoffExtensions
{
    extension(PracticeModel model)
    {
        /// What the kickoff says for this room, from what the room already has: the format, an Interview's talk mode and round plan, and
        /// whether hold to talk is on. Null outside a Codebase room.
        public CodebaseKickoffPlan? KickoffPlan(OpenGrindSettings settings)
        {
            if (model.Codebase is not { } room) return null;
            var minutes = (int)SessionStore.CodebaseMinutes;
            var steps = room.Steps;
            var started = room.HasStarted;
            if (model.CodebaseInterview is not { } link)
                return CodebaseKickoffPlan.Make(
                    room.Session.Question, room.Format, CodebaseKickoffPlan.Setting.Practice, minutes, steps: steps, started: started);
            var setup = link.Interview.Setup;
            var hears = setup.Mode.HearsSpeech;
            return CodebaseKickoffPlan.Make(
                room.Session.Question, room.Format, CodebaseKickoffPlan.Setting.Interview, minutes, setup.Problem.CodebaseRound?.Minutes, setup.InterviewerName,
                hears ? CodebaseKickoffPlan.Talk.Voice : CodebaseKickoffPlan.Talk.Typed, hears && settings.Hearing.HoldToTalk ? settings.Hearing.TalkKey.Symbol : null,
                muteKey: KeyHint.Windows("⌘M"), steps: steps, started: started);
        }
    }
}

#endif
