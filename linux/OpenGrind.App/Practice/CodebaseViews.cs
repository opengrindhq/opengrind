using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A reply's text cut into prose and code blocks, the blocks numbered as `CodebaseReply.CodeBlocks` numbers them.
public abstract record CodebaseReplySegments
{
    private CodebaseReplySegments() { }

    public sealed record Text(string Value) : CodebaseReplySegments;
    public sealed record Code(string Value, int Index) : CodebaseReplySegments;

    public static List<CodebaseReplySegments> Split(string text)
    {
        var output = new List<CodebaseReplySegments>();
        var prose = new List<string>();
        var code = new List<string>();
        string? fence = null;
        var index = 0;
        void FlushProse()
        {
            var joined = string.Join("\n", prose).Trim('\n');
            if (joined.Length > 0) output.Add(new Text(joined));
            prose = [];
        }
        foreach (var line in text.Split('\n'))
        {
            var trimmed = line.TrimStart(' ');
            if (fence is { } open)
            {
                if (trimmed.StartsWith(open, StringComparison.Ordinal))
                {
                    output.Add(new Code(string.Join("\n", code), index));
                    index += 1;
                    code = [];
                    fence = null;
                }
                else code.Add(line);
            }
            else if (trimmed.StartsWith("```", StringComparison.Ordinal) || trimmed.StartsWith("~~~", StringComparison.Ordinal))
            {
                FlushProse();
                fence = trimmed[..3];
            }
            else prose.Add(line);
        }
        if (fence is not null) output.Add(new Code(string.Join("\n", code), index)); else FlushProse();
        return output;
    }
}

/// The open phases' example tests, read-only, where the editor is. Hidden and large tests never appear.
public sealed class CodebaseTestsView : UserControl
{
    private readonly CodebaseRoom codebase;
    private string? drawnFor;

    public CodebaseTestsView(CodebaseRoom codebase)
    {
        this.codebase = codebase;
        Background = Palette.Panel;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) => { codebase.PropertyChanged -= Changed; codebase.PropertyChanged += Changed; Draw(); };
        DetachedFromVisualTree += (_, _) => codebase.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var phases = string.Join(", ", codebase.Session.Progress.Open.Where(p => p.Kind.HasTests).Select(p => p.Title));
        var markdown = $"Example tests of {(phases.Length == 0 ? "the open phases" : phases)}. Read-only: they are what Run checks, with a "
            + "scale phase's large tests. Finish also judges the hidden tests.";
        var examples = codebase.VisibleExamples;
        var key = markdown + "|" + string.Join(",", examples.Select(e => e.Input));
        if (key == drawnFor) return;
        drawnFor = key;
        Content = new StatementView(new StatementContent(markdown: markdown) { Examples = examples }, StatementHTML.Style.Pane);
    }
}

/// The task column. While the question has explain questions it has two tabs, The brief and the questions.
public sealed class CodebaseTaskContent : UserControl
{
    public static string TabTitle(CodebaseTaskTab tab, CodebaseRoom codebase) =>
        CodebaseExplain.TabTitle(tab, codebase.AnsweredCount, codebase.QuestionCount, codebase.AnswersDue);

    public static string FirstLine(string brief)
    {
        var line = brief.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? brief;
        return line.Trim(' ', '\t');
    }

    public static (string Title, string Line)? NextCard(CodebaseRoom codebase)
    {
        if (!codebase.AnswersDue || CodebaseExplain.Step(codebase.Session.Progress) is not { } step || codebase.Session.Progress.Current is not { } current) return null;
        var files = CodebaseExplain.FilesNamed(current.Brief, codebase.Session.Project.Files.Keys);
        return CodebaseExplain.NextCard(step, codebase.QuestionCount, files);
    }

    public static string Markdown(CodebaseRoom codebase)
    {
        var progress = codebase.Session.Progress;
        var parts = new List<string>();
        if (progress.Current is { } current) parts.Add($"## {current.Title}\n\n{current.Brief}");
        foreach (var earlier in progress.Open.SkipLast(1).Reverse()) parts.Add($"### Earlier: {earlier.Title}\n\n{earlier.Brief}");
        parts.Add("### The project\n\n" + codebase.Question.Statement);
        return string.Join("\n\n", parts);
    }

    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly ContentPresenter trackHost = new() { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(20, 0, 20, 10) };
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid tabbed = new();
    private CodebaseExplainAnswers? answers;
    private string? drawnFor;
    private string? trackFor;
    private string? bodyFor;

    public CodebaseTaskContent(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        Focusable = false;
        tabbed.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        tabbed.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        tabbed.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        tabbed.Children.Add(trackHost);
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        tabbed.Children.Add(rule);
        Grid.SetRow(body, 2);
        tabbed.Children.Add(body);
        Draw();
        AttachedToVisualTree += (_, _) => { codebase.PropertyChanged -= Changed; codebase.PropertyChanged += Changed; Draw(); };
        DetachedFromVisualTree += (_, _) => codebase.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var markdown = Markdown(codebase);
        if (codebase.QuestionCount == 0)
        {
            if (drawnFor == markdown) return;
            drawnFor = markdown;
            trackFor = bodyFor = null;
            Content = new StatementView(new StatementContent(markdown: markdown, overview: model.Overview), StatementHTML.Style.Pane);
            return;
        }
        if (drawnFor != "tabbed")
        {
            drawnFor = "tabbed";
            Content = tabbed;
        }
        var tab = codebase.TaskTab;
        var trackKey = $"{TabTitle(CodebaseTaskTab.Brief, codebase)}|{TabTitle(CodebaseTaskTab.Questions, codebase)}|{tab}";
        if (trackKey != trackFor)
        {
            trackFor = trackKey;
            trackHost.Content = ChoiceTrack.Make([CodebaseTaskTab.Brief, CodebaseTaskTab.Questions], tab, codebase.ChooseTab, t => TabTitle(t, codebase));
        }
        var card = NextCard(codebase);
        var bodyKey = tab == CodebaseTaskTab.Brief ? $"brief|{markdown}|{card?.Title}|{card?.Line}" : "questions";
        if (bodyKey == bodyFor) return;
        bodyFor = bodyKey;
        if (tab == CodebaseTaskTab.Questions)
        {
            body.Content = answers ??= new CodebaseExplainAnswers(model, codebase);
            return;
        }
        var brief = new Grid();
        brief.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        brief.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        brief.Children.Add(new StatementView(new StatementContent(markdown: markdown, overview: model.Overview), StatementHTML.Style.Pane));
        if (card is { } next)
        {
            var row = Ui.Column(0, Hairline.Make(), NextCardRow(next.Title, next.Line));
            Grid.SetRow(row, 1);
            brief.Children.Add(row);
        }
        body.Content = brief;
    }

    private Control NextCardRow(string title, string line)
    {
        var heading = Ui.Text(title, 13, Palette.Label, FontWeight.SemiBold);
        heading.TextWrapping = TextWrapping.Wrap;
        var words = Ui.Text(line, 12, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        var arrow = Ui.Image("arrow.right", 10.5, Palette.OnAccent);
        var go = new OpenGrindButton(Ui.Row(6, OpenGrindButton.Words("Go to the questions", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small), arrow),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small)
        {
            VerticalAlignment = VerticalAlignment.Center,
        };
        go.Click += (_, _) => codebase.ChooseTab(CodebaseTaskTab.Questions);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(Ui.Column(3, heading, words));
        Grid.SetColumn(go, 1);
        row.Children.Add(go);
        return new Border { Padding = new Thickness(20, 12, 20, 12), Background = Palette.Raised, Child = row };
    }
}

/// The explain questions as numbered cards, one open at a time, under a banner while the answers are due and over a footer with Submit.
public sealed class CodebaseExplainAnswers : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly StackPanel column = new() { Spacing = 10 };
    private readonly ContentPresenter footer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private string? drawnFor;
    private string? footerFor;
    private TextBox? box;
    private string? boxFor;
    private ContentPresenter? chipsHost;
    private string? chipsFor;
    private OpenGrindButton? citeButton;
    private Action? syncSave;

    public CodebaseExplainAnswers(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.Children.Add(new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(16), Child = column },
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        });
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        grid.Children.Add(rule);
        Grid.SetRow(footer, 2);
        grid.Children.Add(footer);
        Content = grid;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            Draw();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.IsFinished)) Draw();
    }

    private void Draw()
    {
        var ids = codebase.QuestionIDs;
        var answered = codebase.AnsweredIDs.ToHashSet();
        var due = codebase.AnswersDue;
        var open = codebase.OpenQuestion;
        var texts = codebase.AnswerTexts;
        var saved = codebase.Session.Progress.Answers;
        var step = CodebaseExplain.Step(codebase.Session.Progress);
        var key = string.Join("|", ids.Select(id => id == open
                ? $"{id}:open:{saved.GetValueOrDefault(id)}:{codebase.Session.RevealedKeys.GetValueOrDefault(id)}:{(due ? CodebaseExplain.Next(id, ids, answered) : null)}"
                : $"{id}:{texts.GetValueOrDefault(id)}"))
            + $"|{due}|{codebase.KeyProblem}|{model.IsFinished}|{step?.Number}";
        if (key != drawnFor)
        {
            var hadFocus = box is { IsFocused: true };
            drawnFor = key;
            column.Children.Clear();
            box = null;
            boxFor = null;
            chipsHost = null;
            chipsFor = null;
            citeButton = null;
            syncSave = null;
            if (due && step is not null) column.Children.Add(Banner(step, ids.Count));
            var questions = codebase.Session.OpenQuestions;
            for (var i = 0; i < questions.Count; i++)
            {
                var question = questions[i];
                column.Children.Add(question.Id == open ? OpenCard(question, i + 1, due, ids, answered) : ClosedCard(question, i + 1, answered.Contains(question.Id)));
            }
            if (codebase.KeyProblem is { } problem)
            {
                var words = Ui.Text(problem, 12, Palette.Negative);
                words.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(words);
            }
            if (hadFocus && box is { } next) next.AttachedToVisualTree += (_, _) => next.Focus();
        }
        Refresh(ids, answered, due, step);
    }

    private void Refresh(List<string> ids, HashSet<string> answered, bool due, CodebaseExplain.StepType? step)
    {
        if (citeButton is not null) Sheet.Enable(citeButton, codebase.Selection is not null && !model.IsFinished);
        if (box is { } field && boxFor is { } id)
        {
            var text = codebase.AnswerTexts.GetValueOrDefault(id) ?? "";
            if ((field.Text ?? "") != text)
            {
                field.Text = text;
                field.CaretIndex = text.Length;
            }
            var citations = codebase.Citations(id);
            var chipsKey = string.Join(",", citations.Select(c => $"{c.Path} {c.First}-{c.Last}"));
            if (chipsHost is not null && chipsKey != chipsFor)
            {
                chipsFor = chipsKey;
                chipsHost.Content = citations.Count == 0 ? null : Chips(citations);
                chipsHost.IsVisible = citations.Count > 0;
            }
            syncSave?.Invoke();
        }
        var footerKey = $"{string.Join(",", ids.Select(answered.Contains))}|{due}|{model.IsFinished}|{step?.Number}";
        if (footerKey == footerFor) return;
        footerFor = footerKey;
        footer.Content = Footer(due, ids, answered, step);
    }

    private static Control Banner(CodebaseExplain.StepType step, int questions)
    {
        var (lead, words) = CodebaseExplain.Banner(step, questions);
        var text = Ui.Text("", 12.5, Palette.Label);
        text.TextWrapping = TextWrapping.Wrap;
        text.Inlines?.Add(new Run(lead) { FontWeight = FontWeight.SemiBold });
        text.Inlines?.Add(new Run(" " + words));
        if (step.Minutes is { } pace) text.Inlines?.Add(new Run("  " + pace) { FontFamily = Typefaces.Mono, FontSize = 11, Foreground = Palette.AccentText });
        return new Border { Padding = new Thickness(12, 10, 12, 10), CornerRadius = new CornerRadius(10), Background = Palette.AccentTint, Child = text };
    }

    private static Control Marker(int number, bool answered, bool open)
    {
        var circle = new Border { Width = 18, Height = 18, CornerRadius = new CornerRadius(9), VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 0, 0) };
        Control mark;
        if (open)
        {
            circle.Background = Palette.AccentColor;
            mark = Ui.Text($"{number}", 10.5, Palette.OnAccent, FontWeight.SemiBold, mono: true);
        }
        else if (answered)
        {
            circle.Background = Palette.PositiveFill;
            var check = Ui.Image("checkmark", 9, Palette.Positive);
            check.FontWeight = FontWeight.Bold;
            mark = check;
        }
        else
        {
            circle.BorderBrush = Palette.Line2;
            circle.BorderThickness = new Thickness(1.5);
            mark = Ui.Text($"{number}", 10, Palette.Label3, FontWeight.SemiBold, mono: true);
        }
        mark.HorizontalAlignment = HorizontalAlignment.Center;
        mark.VerticalAlignment = VerticalAlignment.Center;
        circle.Child = mark;
        return circle;
    }

    private Control ClosedCard(CodebaseExplainQuestion question, int number, bool answered)
    {
        var title = Ui.Text(question.Question, 12.5, answered ? Palette.Label : Palette.Label2, answered ? FontWeight.SemiBold : FontWeight.Medium);
        title.TextWrapping = TextWrapping.Wrap;
        var head = new Grid { ColumnSpacing = 9 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.Children.Add(Marker(number, answered, open: false));
        Grid.SetColumn(title, 1);
        head.Children.Add(title);
        if (!answered)
        {
            var notStarted = Ui.Text("Not started", 11, Palette.Label3);
            Grid.SetColumn(notStarted, 2);
            head.Children.Add(notStarted);
        }
        var parts = Ui.Column(6, head);
        if (answered)
        {
            var text = Ui.Text((codebase.AnswerTexts.GetValueOrDefault(question.Id) ?? "").Trim(), 12.5, Palette.Label2);
            text.TextWrapping = TextWrapping.Wrap;
            text.MaxLines = 2;
            text.TextTrimming = TextTrimming.CharacterEllipsis;
            text.Margin = new Thickness(27, 0, 0, 0);
            parts.Children.Add(text);
            var citations = codebase.Citations(question.Id);
            if (citations.Count > 0)
            {
                var chips = Chips(citations);
                chips.Margin = new Thickness(27, 0, 0, 0);
                parts.Children.Add(chips);
            }
        }
        var card = new Border
        {
            Padding = new Thickness(12, 10, 12, 10),
            CornerRadius = new CornerRadius(10),
            Background = answered ? Palette.Raised : Palette.Panel,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = parts,
        };
        card.Tapped += (_, _) => codebase.OpenCard(question.Id);
        card.Help(answered ? "Open this answer" : "Answer this question");
        AutomationProperties.SetName(card, $"Question {number}, {(answered ? "answered" : "not started")}: {question.Question}");
        return card;
    }

    private Control OpenCard(CodebaseExplainQuestion question, int number, bool due, List<string> ids, HashSet<string> answered)
    {
        var saved = codebase.Session.Progress.Answers.GetValueOrDefault(question.Id);
        string Draft() => codebase.AnswerDrafts.GetValueOrDefault(question.Id) ?? saved ?? "";
        var label = Ui.Text(question.Question, 13, Palette.Label, FontWeight.SemiBold);
        label.TextWrapping = TextWrapping.Wrap;
        var head = new Grid { ColumnSpacing = 9 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.Children.Add(Marker(number, answered: false, open: true));
        Grid.SetColumn(label, 1);
        head.Children.Add(label);

        var field = new PromptedField(question.Question, "A few sentences in your own words", well: false);
        var input = field.Box;
        input.AcceptsReturn = true;
        input.TextWrapping = TextWrapping.Wrap;
        input.MinHeight = 5 * 17;
        input.MaxHeight = 14 * 17;
        input.Text = Draft();
        input.IsEnabled = !model.IsFinished;
        box = input;
        boxFor = question.Id;
        var well = new Border { Padding = new Thickness(10, 8, 10, 8), CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = field };
        input.GotFocus += (_, _) => { well.BorderBrush = Palette.AccentColor; well.BorderThickness = new Thickness(1.5); };
        input.LostFocus += (_, _) => { well.BorderBrush = Palette.Line; well.BorderThickness = new Thickness(1); };
        input.TextChanged += (_, _) => { codebase.SetDraft(question.Id, input.Text ?? ""); model.ScheduleCodebaseKeep(); };
        input.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key != Key.Enter || !e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
            e.Handled = true;
            model.ExplainCommandReturn(question.Id);
        }, RoutingStrategies.Tunnel);

        chipsHost = new ContentPresenter { HorizontalContentAlignment = HorizontalAlignment.Left, IsVisible = false };
        var plus = Ui.Image("plus", 10, Palette.Label2);
        var cite = new OpenGrindButton(Ui.Row(6, plus, OpenGrindButton.Words("Cite the selected lines", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), new KeyHint(KeyHint.Windows("⌘L"))),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        cite.Click += (_, _) => model.CiteSelection();
        cite.Help("Select lines in the code, then cite them in this answer (Ctrl+L)");
        citeButton = cite;
        var parts = Ui.Column(9, well, chipsHost, cite);
        if (due && CodebaseExplain.Next(question.Id, ids, answered) is { } next)
        {
            var chevron = Ui.Image("chevron.right", 10, Palette.Label2);
            var go = new OpenGrindButton(Ui.Row(5, OpenGrindButton.Words("Next question", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), chevron),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Right,
            };
            go.Click += (_, _) => codebase.OpenCard(next);
            go.Help("Open the next question (Ctrl+Enter in the box goes to the next one with no answer)");
            parts.Children.Add(go);
        }
        if (!due) parts.Children.Add(SaveRow(question, saved, Draft));
        if (codebase.Session.RevealedKeys.GetValueOrDefault(question.Id) is { } key)
        {
            var text = new SelectableTextBlock { Text = key, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
            Font.Ui(text, 12.5);
            parts.Children.Add(new Border
            {
                Padding = new Thickness(12),
                CornerRadius = new CornerRadius(8),
                Background = Palette.Raised,
                Child = Ui.Column(4, new SectionLabel("A good answer"), text),
            });
        }
        parts.Margin = new Thickness(27, 0, 0, 0);
        return new Border
        {
            Padding = new Thickness(12),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Panel,
            BorderBrush = Palette.AccentRing,
            BorderThickness = new Thickness(1.5),
            Child = Ui.Column(9, head, parts),
        };
    }

    private Control SaveRow(CodebaseExplainQuestion question, string? saved, Func<string> draft)
    {
        var save = new OpenGrindButton(OpenGrindButton.Words(saved is null ? "Save answer" : "Save changes", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        save.Click += (_, _) => model.SaveExplainAnswer(question.Id);
        save.Help("Save this answer (Ctrl+Enter in the box)");
        var tick = Ui.Row(5, Ui.Image("checkmark", 10, Palette.Label3), Ui.Text("Saved", 11.5, Palette.Label3));
        tick.VerticalAlignment = VerticalAlignment.Center;
        syncSave = () =>
        {
            var changed = draft() != (saved ?? "");
            Sheet.Enable(save, !(model.IsFinished || (!changed && saved is not null) || draft().Trim().Length == 0));
            tick.IsVisible = saved is not null && !changed;
        };
        syncSave();
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(save);
        Grid.SetColumn(tick, 1);
        row.Children.Add(tick);
        if (codebase.Format == CodebaseFormat.OnYourOwn && saved is not null && !codebase.Session.RevealedKeys.ContainsKey(question.Id))
        {
            var reveal = new OpenGrindButton(OpenGrindButton.Words("Reveal", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            reveal.Click += (_, _) => model.RevealExplainKey(question.Id);
            reveal.Help("Show a good answer, now that you have written yours");
            Grid.SetColumn(reveal, 3);
            row.Children.Add(reveal);
        }
        return row;
    }

    private Control Chips(List<CodebaseLines> citations)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var lines in citations)
        {
            var words = Ui.Text(lines.Reference, 11, Palette.AccentText, FontWeight.Medium, mono: true);
            words.VerticalAlignment = VerticalAlignment.Center;
            var chip = new PlainButton
            {
                Content = new Border { Height = 20, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(6), Background = Palette.AccentTint, Child = words },
            };
            var target = lines;
            chip.Click += (_, _) => model.OpenCitation(target);
            chip.Tapped += (_, e) => e.Handled = true;
            chip.Help($"Open {lines.Path} at {lines.Span}");
            row.Children.Add(chip);
        }
        return new ScrollViewer
        {
            Content = row,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
    }

    private Control Footer(bool due, List<string> ids, HashSet<string> answered, CodebaseExplain.StepType? step)
    {
        var segments = new Grid { ColumnSpacing = 4, VerticalAlignment = VerticalAlignment.Center };
        for (var i = 0; i < ids.Count; i++)
        {
            segments.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var bar = new Border
            {
                Height = 5,
                CornerRadius = new CornerRadius(2.5),
                Background = answered.Contains(ids[i]) ? (due ? Palette.AccentColor : Palette.Positive) : Palette.FillStrong,
            };
            Grid.SetColumn(bar, i);
            segments.Children.Add(bar);
        }
        var count = Ui.Text(CodebaseExplain.ProgressLine(answered.Count, ids.Count), 12, Palette.Label2, FontWeight.Medium);
        count.VerticalAlignment = VerticalAlignment.Center;
        var top = new Grid { ColumnSpacing = 10 };
        top.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        top.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        top.Children.Add(segments);
        Grid.SetColumn(count, 1);
        top.Children.Add(count);
        var parts = Ui.Column(9, top);
        if (due)
        {
            var label = Ui.Row(8, OpenGrindButton.Words(CodebaseExplain.SubmitTitle(step, ids.Count), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
                new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent));
            var submit = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
            };
            submit.Click += (_, _) => model.SubmitExplainAnswers();
            submit.Help("Save every answer and go on (Ctrl+Enter in an answer once each has one)");
            Sheet.Enable(submit, answered.Count == ids.Count && !model.IsFinished);
            parts.Children.Add(submit);
        }
        var note = Ui.Text(CodebaseExplain.Footnote(ids.Count - answered.Count, due), 11.5, Palette.Label3);
        note.TextWrapping = TextWrapping.Wrap;
        note.TextAlignment = TextAlignment.Center;
        note.HorizontalAlignment = HorizontalAlignment.Center;
        parts.Children.Add(note);
        return new Border { Padding = new Thickness(16, 12, 16, 14), Child = parts };
    }
}

/// Under the code while lines are selected: Cite in question (Ctrl+L) and With AI Ask the assistant (Ctrl+K).
public sealed class CodebaseSelectionRow : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private string? drawnFor;

    public CodebaseSelectionRow(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            Draw();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= Changed;
        };
    }

    public static bool Shows(PracticeModel model, CodebaseRoom codebase) =>
        codebase.Selection is not null && !codebase.ShowsTests && !model.IsFinished && (codebase.CanCite || codebase.Format.WithAI);

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var shows = Shows(model, codebase);
        var key = shows ? $"{codebase.Selection}|{codebase.CanCite}|{codebase.OpenQuestionNumber}" : "";
        if (key == drawnFor) return;
        drawnFor = key;
        if (!shows || codebase.Selection is not { } lines)
        {
            Content = null;
            IsVisible = false;
            return;
        }
        IsVisible = true;
        var link = Ui.Image("link", 11, Palette.Label3);
        link.FontWeight = FontWeight.SemiBold;
        var words = Ui.Text(CodebaseExplain.SelectionLine(lines), 12, Palette.Label2);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { Height = 40, ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(link);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        if (codebase.CanCite && codebase.OpenQuestionNumber is { } number)
        {
            var cite = new OpenGrindButton(Ui.Row(6, OpenGrindButton.Words($"Cite in question {number}", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                new KeyHint(KeyHint.Windows("⌘L"))), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                VerticalAlignment = VerticalAlignment.Center,
            };
            cite.Click += (_, _) => model.CiteSelection();
            cite.Help($"Add {lines.Reference} to your answer to question {number}");
            Grid.SetColumn(cite, 2);
            row.Children.Add(cite);
        }
        if (codebase.Format.WithAI)
        {
            var sparkles = Ui.Image("sparkles", 10.5, Palette.Violet);
            sparkles.FontWeight = FontWeight.SemiBold;
            var askWords = OpenGrindButton.Words("Ask the assistant", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            askWords.Foreground = Palette.Violet;
            var ask = new OpenGrindButton(Ui.Row(6, sparkles, askWords, new KeyHint(KeyHint.Windows("⌘K"), color: Palette.Violet)),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                VerticalAlignment = VerticalAlignment.Center,
            };
            ask.Click += (_, _) => model.AskAboutSelection();
            ask.Help($"Ask the assistant about {lines.Reference}");
            Grid.SetColumn(ask, 3);
            row.Children.Add(ask);
        }
        Content = Ui.Column(0, Hairline.Make(), new Border { Padding = new Thickness(14, 0, 14, 0), Background = Palette.Sunken, Child = row });
    }
}

/// Codebase problem panel: format pill, difficulty, Read toggle, CodebaseTaskContent, and optional Help footer.
public sealed class CodebaseTaskPane : UserControl
{
    public CodebaseTaskPane(PracticeModel model, CodebaseRoom codebase, AppModel app, RoomLayoutState? layout)
    {
        var headGrid = new Grid { ColumnSpacing = 8 };
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var solved = new ContentControl { Focusable = false };
        void ShowSolved() => solved.Content = model.ShowsSolved ? new SolvedPill() : null;
        ShowSolved();
        var lead = Ui.Row(8, new DifficultyPill(codebase.Question.Difficulty), solved, Ui.Text(codebase.Format.Title, 12, Palette.Label3, FontWeight.Medium));
        foreach (var child in lead.Children) child.VerticalAlignment = VerticalAlignment.Center;
        headGrid.Children.Add(lead);
        if (layout is not null)
        {
            var read = new ReadToggle(layout);
            Grid.SetColumn(read, 2);
            headGrid.Children.Add(read);
        }
        var head = new Border { Padding = new Thickness(20, 14, 20, 10), Child = headGrid };
        var page = new Grid();
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.Children.Add(head);
        var task = new CodebaseTaskContent(model, codebase);
        Grid.SetRow(task, 1);
        page.Children.Add(task);
        var foot = new ContentPresenter { HorizontalContentAlignment = HorizontalAlignment.Stretch };
        Grid.SetRow(foot, 2);
        page.Children.Add(foot);
        void DrawFoot()
        {
            if (!app.OffersHelp(model))
            {
                foot.Content = null;
                return;
            }
            var stuck = Ui.Text("Stuck? A teacher can look at your work.", 12.5, Palette.Label2);
            stuck.MaxLines = 1;
            stuck.VerticalAlignment = VerticalAlignment.Center;
            var ask = new AskTeacherButton(() => app.AskForHelp(model)) { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            var row = new Grid { Height = 54, ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.Children.Add(stuck);
            Grid.SetColumn(ask, 1);
            row.Children.Add(ask);
            foot.Content = Ui.Column(0, Hairline.Make(), new Border { Padding = new Thickness(20, 0, 20, 0), Child = row });
        }
        DrawFoot();
        void RoomChanged(object? sender, PropertyChangedEventArgs e)
        {
            DrawFoot();
            if (e.PropertyName == nameof(PracticeModel.Solved)) ShowSolved();
        }
        AttachedToVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= RoomChanged;
            codebase.PropertyChanged += RoomChanged;
            model.PropertyChanged -= RoomChanged;
            model.PropertyChanged += RoomChanged;
            DrawFoot();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= RoomChanged;
            model.PropertyChanged -= RoomChanged;
        };
        Content = page;
        Focusable = false;
    }
}

/// With AI's right column: assistant header, sight line, chat stream, context chips, @ mention picker, and prompt input.
public sealed class CodebaseAssistantPanel : UserControl
{
    public static string SightLine(string? interviewer) => interviewer is null
        ? "It sees the code and what you attach, not runs or test results unless you attach them."
        : $"Sees the code and what you attach, not runs or test results unless you attach them. {interviewer} sees what you ask here.";

    public static string RightsLine(CodebaseFormat format)
    {
        const string basis = "The assistant looks things up in the files as they are now and can't edit them. Copy what you want and paste it yourself.";
        return format.Assistant?.CodeBlockLines is { } lines ? $"{basis} In an assessment it explains and gives hints, never the fix, and its code is syntax of at most {lines} lines." : basis;
    }

    public static readonly List<DropdownItem> ModelItems =
    [
        new(CodebaseAssistantModel.Fast, "Fast"),
        new(CodebaseAssistantModel.Strong, "Strong", Subtitle: "Uses more of the plan, or of your key's spend."),
    ];

    private const double ChipText = 190;

    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly AppModel app;
    private readonly Action relayout;
    private readonly Func<bool>? folded;
    private readonly Action<bool>? setFolded;
    private readonly ContentPresenter header = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly StackPanel chat = new() { Spacing = 14 };
    private readonly ScrollViewer scroller;
    private readonly ContentPresenter prompt = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter sendHost = new();
    private readonly TextBlock problemLine = Ui.Text("", 12, Palette.Negative);
    private readonly ContentPresenter chipsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(10, 8, 6, 0) };
    private string? chipFor;
    private readonly ContentPresenter mentionHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private string? mentionFor;
    private readonly Grid body = new();
    private readonly Dictionary<int, CodebaseChatTurnView> turns = [];
    private readonly TextBlock rights;
    private TextBox? promptBox;
    private string? headerFor;
    private int lastLength = -1;

    public CodebaseAssistantPanel(PracticeModel model, CodebaseRoom codebase, AppModel app, Action relayout, Func<bool>? folded = null, Action<bool>? setFolded = null)
    {
        this.model = model;
        this.codebase = codebase;
        this.app = app;
        this.relayout = relayout;
        this.folded = folded;
        this.setFolded = setFolded;
        rights = Ui.Text(RightsLine(codebase.Format), 12, Palette.Label3);
        rights.TextWrapping = TextWrapping.Wrap;
        chat.Children.Add(rights);
        scroller = new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(16), Child = chat },
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        body.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        body.Children.Add(header);
        var sight = new Border { Padding = new Thickness(16, 7, 16, 7), Child = Wrapped(SightLine(model.CodebaseInterview?.Name)) };
        var sightColumn = Ui.Column(0, Hairline.Make(), sight, Hairline.Make());
        Grid.SetRow(sightColumn, 1);
        body.Children.Add(sightColumn);
        Grid.SetRow(scroller, 2);
        body.Children.Add(scroller);
        Grid.SetRow(prompt, 3);
        body.Children.Add(prompt);
        prompt.Content = PromptRow();
        Content = body;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            Draw();
            TakeFocusIfAsked();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private static TextBlock Wrapped(string text)
    {
        var words = Ui.Text(text, 11.5, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        return words;
    }

    private bool IsFolded => folded?.Invoke() == true;

    public void FoldChanged()
    {
        headerFor = null;
        Draw();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CodebaseRoom.WantsPromptFocus)) TakeFocusIfAsked();
        Draw();
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.IsFinished)) Draw();
    }

    private async void TakeFocusIfAsked()
    {
        try
        {
            if (!codebase.WantsPromptFocus) return;
            codebase.WantsPromptFocus = false;
            if (IsFolded) setFolded?.Invoke(false);
            await Task.Delay(150);
            promptBox?.Focus();
        }
        catch (Exception ex) { Log.Error($"Assistant focus failed: {ex.Message}"); }
    }

    private void Draw()
    {
        var key = $"{codebase.Session.Model}|{codebase.Session.IsAsking}|{model.IsFinished}|{IsFolded}|{IsFolded && codebase.HasUnread()}";
        if (key != headerFor)
        {
            headerFor = key;
            header.Content = Header();
            var open = !IsFolded;
            for (var row = 1; row < 4; row++)
                foreach (var child in body.Children.Where(c => Grid.GetRow(c) == row))
                    child.IsVisible = open;
        }
        DrawChat();
        RefreshPrompt();
    }

    private Control Header()
    {
        var row = new Grid { Height = 44, ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var sparkles = Ui.Image("sparkles", 12, Palette.Violet);
        sparkles.FontWeight = FontWeight.SemiBold;
        sparkles.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(sparkles);
        var name = Ui.Text("Assistant", 13, Palette.Label, FontWeight.SemiBold);
        name.MaxLines = 1;
        name.VerticalAlignment = VerticalAlignment.Center;
        var title = Ui.Row(8, name);
        if (codebase.Format.Assistant?.CodeBlockLines is not null)
        {
            var hints = Ui.Text("Hints only", 10.5, Palette.Label2, FontWeight.SemiBold);
            title.Children.Add(new Border
            {
                Padding = new Thickness(6, 2, 6, 2),
                CornerRadius = new CornerRadius(4),
                Background = Palette.FillStrong,
                Child = hints,
                VerticalAlignment = VerticalAlignment.Center,
            });
        }
        Grid.SetColumn(title, 1);
        Grid.SetColumnSpan(title, 2);
        row.Children.Add(title);
        if (IsFolded && codebase.HasUnread())
        {
            var news = Ui.Row(5, new Ellipse { Width = 6, Height = 6, Fill = Palette.Violet, VerticalAlignment = VerticalAlignment.Center },
                Ui.Text("New reply", 11.5, Palette.Violet, FontWeight.Medium));
            news.VerticalAlignment = VerticalAlignment.Center;
            news.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(news, 2);
            row.Children.Add(news);
        }
        if (codebase.OffersStrong)
        {
            var menu = new Dropdown("The assistant's model", ModelItems, codebase.Session.Model, id => model.ChooseAssistantModel((CodebaseAssistantModel)id!),
                listWidth: 260, filterable: false)
            {
                VerticalAlignment = VerticalAlignment.Center,
            };
            var menuOn = !(codebase.Session.IsAsking || model.IsFinished);
            menu.IsHitTestVisible = menuOn;
            menu.Opacity = menuOn ? 1 : 0.5;
            Grid.SetColumn(menu, 3);
            row.Children.Add(menu);
        }
        if (setFolded is not null)
        {
            var chevron = new IconButton(IsFolded ? "chevron.down" : "chevron.up", IsFolded ? "Open the assistant" : "Fold the assistant", () => setFolded(!IsFolded), size: 24, iconSize: 10)
            {
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(chevron, 4);
            row.Children.Add(chevron);
        }
        else
        {
            var narrow = new IconButton("arrow.right.to.line", "Narrow the assistant to a strip", () =>
            {
                Remember(RoomDefaults.OpenWidthKey(RoomDefaults.AssistantWidthKey), Stored(RoomDefaults.AssistantWidthKey));
                Remember(RoomDefaults.AssistantWidthKey, RoomColumnLayout.StripWidth);
                relayout();
            }, help: "Narrow the assistant to a strip (Ctrl+Alt+I hides it)", size: 24, iconSize: 11)
            {
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(narrow, 4);
            row.Children.Add(narrow);
        }
        return new Border { Padding = new Thickness(16, 0, 10, 0), Child = row };
    }

    private double Stored(string key) =>
        double.TryParse(app.Defaults.Get(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) ? width : RoomColumnLayout.InterviewerDefault;

    private void Remember(string key, double width)
    {
        app.Defaults.Set(key, width.ToString(CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private void DrawChat()
    {
        var added = false;
        foreach (var turn in codebase.Session.Chat)
        {
            if (!turns.TryGetValue(turn.Id, out var view))
            {
                view = new CodebaseChatTurnView(model, codebase);
                turns[turn.Id] = view;
                chat.Children.Add(view);
                added = true;
            }
            view.Show(turn);
        }
        var length = (codebase.Session.Chat.LastOrDefault()?.Reply.Text.Length ?? 0) + (codebase.Session.Chat.LastOrDefault()?.Lookups.Count ?? 0);
        if (added || length != lastLength)
        {
            lastLength = length;
            Dispatcher.UIThread.Post(() => scroller.Offset = new Vector(0, scroller.ScrollBarMaximum.Y));
        }
    }

    private void RefreshPrompt()
    {
        problemLine.Text = codebase.AskProblem ?? "";
        problemLine.IsVisible = codebase.AskProblem is not null;
        if (promptBox is { } box)
        {
            box.IsEnabled = !model.IsFinished;
            if ((box.Text ?? "") != codebase.Prompt)
            {
                box.Text = codebase.Prompt;
                box.CaretIndex = codebase.Prompt.Length;
            }
        }
        sendHost.Content = SendButton(!codebase.Session.IsAsking && !model.IsFinished && codebase.Prompt.Trim().Length > 0);
        var offers = codebase.Context.OffersOpenFile(codebase.ActiveFile, codebase.Session.Project);
        var chip = $"{codebase.PromptLines}|{codebase.OpenFileChip}|{string.Join(",", codebase.Context.Files)}|{codebase.Context.Failure}|{offers}";
        if (chip != chipFor)
        {
            chipFor = chip;
            var shows = codebase.PromptLines is not null || codebase.OpenFileChip is not null || codebase.Context.Files.Count > 0 || codebase.Context.Failure is not null || offers;
            chipsHost.Content = shows ? Chips(offers) : null;
            chipsHost.IsVisible = shows;
        }
        var picks = model.IsFinished ? null : codebase.MentionPicks;
        var mention = picks is null ? "" : $"{string.Join(",", picks)}|{codebase.MentionPick}|{codebase.Context.CanAddFile}";
        if (mention != mentionFor)
        {
            mentionFor = mention;
            mentionHost.Content = picks is null ? null : MentionPicker(picks);
            mentionHost.IsVisible = picks is not null;
        }
    }

    private Control Chips(bool offersOpenFile)
    {
        var flow = new ChipFlow(6);
        if (codebase.PromptLines is { } lines) flow.Children.Add(LinesChip(lines));
        if (codebase.OpenFileChip is { } open)
            flow.Children.Add(FileChip(open, "The open file goes with your question. × leaves it out of this question.", () => codebase.ChangeContext(c => c.FollowsOpenFile = false)));
        foreach (var path in codebase.Context.Files) flow.Children.Add(FileChip(path, path, () => codebase.ChangeContext(c => c.Remove(path))));
        if (codebase.Context.Failure is { } failure) flow.Children.Add(FailureChip(failure));
        if (offersOpenFile)
        {
            var add = new PlainButton { Content = new Grid { Height = 22, Children = { Centered(Ui.Text("+ Current file", 11, Palette.Label3, FontWeight.Medium)) } } };
            add.Click += (_, _) => codebase.ChangeContext(c => c.FollowsOpenFile = true);
            add.Help("Send the open file with your question again");
            flow.Children.Add(add);
        }
        return flow;
    }

    private static TextBlock Centered(TextBlock text)
    {
        text.VerticalAlignment = VerticalAlignment.Center;
        return text;
    }

    private static Control FileChip(string path, string help, Action remove)
    {
        var name = path.Split('/')[^1];
        var icon = Ui.Image("doc.text", 10, Palette.Label2);
        icon.VerticalAlignment = VerticalAlignment.Center;
        var words = Centered(Ui.Text(name, 11, Palette.Label2, FontWeight.Medium, mono: true));
        words.MaxLines = 1;
        words.MaxWidth = ChipText;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        var chip = new Border
        {
            Height = 22,
            Padding = new Thickness(7, 0, 7, 0),
            CornerRadius = new CornerRadius(6),
            Background = Palette.FillStrong,
            Child = Ui.Row(5, icon, words, RemoveButton($"Remove {name}", Palette.Label2, remove)),
        };
        chip.Help(help);
        return chip;
    }

    private Control FailureChip(CodebaseFailureNote note)
    {
        var icon = Ui.Image("xmark.circle", 10, Palette.Negative);
        icon.FontWeight = FontWeight.SemiBold;
        icon.VerticalAlignment = VerticalAlignment.Center;
        var words = Centered(Ui.Text(note.Test, 11, Palette.Negative, FontWeight.Medium, mono: true));
        words.MaxLines = 1;
        words.MaxWidth = ChipText;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        var chip = new Border
        {
            Height = 22,
            Padding = new Thickness(7, 0, 7, 0),
            CornerRadius = new CornerRadius(6),
            Background = Palette.NegativeFill,
            Child = Ui.Row(5, icon, words, RemoveButton("Remove the failing test", Palette.Negative, () => codebase.ChangeContext(c => c.Failure = null))),
        };
        chip.Help($"The failing test goes with your question: its name, what it said{(note.Place is { } place ? $" and {place}" : "")}");
        return chip;
    }

    private static PlainButton RemoveButton(string label, IBrush color, Action action)
    {
        var cross = Ui.Image("xmark", 8.5, color);
        cross.FontWeight = FontWeight.Bold;
        var remove = new PlainButton { Content = new Grid { Width = 12, Height = 12, Children = { cross } }, VerticalAlignment = VerticalAlignment.Center };
        remove.Click += (_, _) => action();
        remove.Help(label);
        AutomationProperties.SetName(remove, label);
        return remove;
    }

    private Control MentionPicker(List<string> picks)
    {
        var pick = Math.Min(codebase.MentionPick, Math.Max(picks.Count - 1, 0));
        var column = Ui.Column(2);
        var title = Ui.Text(codebase.Context.CanAddFile ? "Attach a file" : "Three files at most. Take one off to add another.", 11, Palette.Label3, FontWeight.SemiBold);
        title.Margin = new Thickness(8, 4, 8, 2);
        title.TextWrapping = TextWrapping.Wrap;
        column.Children.Add(title);
        if (codebase.Context.CanAddFile)
        {
            if (picks.Count == 0)
            {
                var none = Ui.Text("No file matches", 12, Palette.Label3);
                none.Margin = new Thickness(8, 4, 8, 4);
                column.Children.Add(none);
            }
            for (var index = 0; index < picks.Count; index++)
            {
                var path = picks[index];
                var row = new Grid { Height = 24, ColumnSpacing = 6 };
                row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                var icon = Ui.Image("doc.text", 10.5, Palette.Label3);
                icon.VerticalAlignment = VerticalAlignment.Center;
                row.Children.Add(icon);
                var name = Centered(Ui.Text(path.Split('/')[^1], 11.5, Palette.Label, FontWeight.Medium, mono: true));
                Grid.SetColumn(name, 1);
                row.Children.Add(name);
                var where = Centered(Ui.Text(path, 11, Palette.Label3));
                where.TextTrimming = TextTrimming.CharacterEllipsis;
                where.MaxLines = 1;
                Grid.SetColumn(where, 2);
                row.Children.Add(where);
                var lit = new Border { CornerRadius = new CornerRadius(5), Padding = new Thickness(8, 0, 8, 0), Background = index == pick ? Palette.VioletFill : Brushes.Transparent, Child = row };
                var button = new PlainButton { Content = lit, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch };
                button.Click += (_, _) => model.AttachMention(path);
                AutomationProperties.SetName(button, $"Attach {path}");
                column.Children.Add(button);
            }
        }
        return new Border
        {
            Padding = new Thickness(4),
            CornerRadius = new CornerRadius(9),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = column,
        };
    }

    private void Submit()
    {
        if (codebase.MentionPicks is { } picks)
        {
            if (!codebase.Context.CanAddFile || picks.Count == 0) return;
            model.AttachMention(picks[Math.Min(codebase.MentionPick, picks.Count - 1)]);
            if (promptBox is { } box) { box.Text = codebase.Prompt; box.CaretIndex = codebase.Prompt.Length; }
        }
        else
        {
            model.AskAssistant();
        }
    }

    private bool MoveMentionPick(int step)
    {
        if (codebase.MentionPicks is not { Count: > 0 } picks) return false;
        codebase.MentionPick = (Math.Min(codebase.MentionPick, picks.Count - 1) + step + picks.Count) % picks.Count;
        return true;
    }

    private Control LinesChip(CodebaseLines lines)
    {
        var words = Ui.Text(lines.Reference, 11, Palette.Violet, FontWeight.Medium, mono: true);
        words.VerticalAlignment = VerticalAlignment.Center;
        var cross = Ui.Image("xmark", 8.5, Palette.Violet);
        cross.FontWeight = FontWeight.Bold;
        var remove = new PlainButton { Content = new Grid { Width = 12, Height = 12, Children = { cross } }, VerticalAlignment = VerticalAlignment.Center };
        remove.Click += (_, _) => codebase.PromptLines = null;
        remove.Help("Remove the attached lines");
        AutomationProperties.SetName(remove, "Remove the attached lines");
        return new Border
        {
            Height = 22,
            Padding = new Thickness(7, 0, 7, 0),
            CornerRadius = new CornerRadius(6),
            Background = Palette.VioletFill,
            Child = Ui.Row(5, words, remove),
        };
    }

    private Control PromptRow()
    {
        var field = new PromptedField("Ask the assistant", "Ask about the code, @ to attach a file…", well: false) { VerticalAlignment = VerticalAlignment.Center };
        var box = field.Box;
        promptBox = box;
        box.AcceptsReturn = true;
        box.TextWrapping = TextWrapping.Wrap;
        box.MaxHeight = 6 * Math.Round(13 * 1.19) + 4;
        box.Text = codebase.Prompt;
        var well = new Border { MinHeight = 36, CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1) };
        box.TextChanged += (_, _) =>
        {
            var current = box.Text ?? "";
            if (codebase.Prompt == current) return;
            codebase.Prompt = current;
            if (codebase.MentionPicks is null) codebase.MentionPick = 0;
            sendHost.Content = SendButton(!codebase.Session.IsAsking && !model.IsFinished && current.Trim().Length > 0);
        };
        box.AddHandler(KeyDownEvent, (_, e) =>
        {
            switch (e.Key)
            {
                case Key.Down: e.Handled = MoveMentionPick(1); return;
                case Key.Up: e.Handled = MoveMentionPick(-1); return;
                case Key.Escape when codebase.MentionPicks is not null:
                    e.Handled = true;
                    codebase.Prompt = CodebasePromptContext.DroppingMention(codebase.Prompt);
                    box.Text = codebase.Prompt;
                    box.CaretIndex = codebase.Prompt.Length;
                    return;
                case Key.Enter:
                    if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) return;
                    e.Handled = true;
                    Submit();
                    return;
            }
        }, RoutingStrategies.Tunnel);
        box.GotFocus += (_, _) => { well.BorderBrush = Palette.AccentColor; well.BorderThickness = new Thickness(1.5); };
        box.LostFocus += (_, _) => { well.BorderBrush = Palette.Line; well.BorderThickness = new Thickness(1); };
        var inner = new Grid { ColumnSpacing = 6 };
        inner.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inner.Children.Add(field);
        sendHost.VerticalAlignment = VerticalAlignment.Bottom;
        Grid.SetColumn(sendHost, 1);
        inner.Children.Add(sendHost);
        well.Child = Ui.Column(0, chipsHost, new Border { Padding = new Thickness(10, 8, 6, 6), Child = inner });
        problemLine.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(6, problemLine, mentionHost, well);
        RefreshPrompt();
        return new Border { Padding = new Thickness(12), Child = column };
    }

    private Control SendButton(bool canSend)
    {
        var glyph = Ui.Image(codebase.Session.IsAsking ? "ellipsis" : "arrow.up", 10.5, canSend ? Palette.OnAccent : Palette.Label3);
        glyph.FontWeight = FontWeight.Bold;
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var circle = new Border { Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Child = glyph, Background = canSend ? Palette.BrandGradient : Palette.FillStrong };
        var button = new PlainButton { Content = circle, IsEnabled = canSend, Width = 22, Height = 22 };
        button.Click += (_, _) => model.AskAssistant();
        button.Help("Send (Enter)");
        AutomationProperties.SetName(button, "Send");
        return button;
    }
}

public sealed class CodebaseChatTurnView : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private string? drawnFor;

    public CodebaseChatTurnView(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        Focusable = false;
    }

    public void Show(CodebaseChatTurn turn)
    {
        var copiedHere = codebase.Copied is { } c && c.Turn == turn.Id ? c.Block : -1;
        var last = codebase.Session.Chat.LastOrDefault()?.Id == turn.Id;
        var key = $"{turn.Attached.Count}|{turn.Lookups.Count}|{turn.Reply.Text.Length}|{turn.State}|{turn.Cut}|{copiedHere}|{last}|{codebase.OffersContinue(turn)}|{model.IsFinished}";
        if (key == drawnFor) return;
        drawnFor = key;
        Content = Draw(turn, copiedHere, last);
    }

    private Control Draw(CodebaseChatTurn turn, int copiedBlock, bool isLast)
    {
        var column = Ui.Column(8);
        var prompt = new SelectableTextBlock { Text = turn.Prompt, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Ui(prompt, 13);
        var bubble = new Border
        {
            Padding = new Thickness(12, 8, 12, 8),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Raised,
            Child = prompt,
            HorizontalAlignment = HorizontalAlignment.Right,
            MaxWidth = 520,
        };
        column.Children.Add(bubble);
        foreach (var attached in turn.Attached)
        {
            var line = Ui.Row(6, Ui.Image(attached.Kind == CodebaseAttached.KindType.Failure ? "xmark.circle" : "paperclip", 11.5, Palette.Label3), Ui.Text(attached.Summary, 11.5, Palette.Label3));
            foreach (var part in line.Children) part.VerticalAlignment = VerticalAlignment.Center;
            line.HorizontalAlignment = HorizontalAlignment.Right;
            line.Help(attached.Target);
            column.Children.Add(line);
        }
        if (turn.Model == CodebaseAssistantModel.Strong) column.Children.Add(Ui.Text("Strong", 10.5, Palette.Label3, FontWeight.SemiBold));
        var files = codebase.Session.Project.Files.Keys.ToList();
        Action? Open(string link) => CodebaseCitation.Of(link) is { } citation ? () => model.OpenAssistantCitation(citation)
            : CodebaseCitation.SearchPattern(link) is { } pattern ? () => model.ShowAssistantSearch(pattern) : null;
        foreach (var lookup in turn.Lookups)
        {
            var said = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Palette.Label3, VerticalAlignment = VerticalAlignment.Center };
            Font.Ui(said, 11.5);
            foreach (var run in InlineMarkdown.Runs(CodebaseCitation.LinkedSummary(lookup, files), Palette.Label3, Open, Palette.Violet)) said.Inlines?.Add(run);
            column.Children.Add(Ui.Row(6, Ui.Image(Symbol(lookup), 11.5, Palette.Label3), said));
        }
        foreach (var segment in CodebaseReplySegments.Split(turn.Reply.Text))
        {
            switch (segment)
            {
                case CodebaseReplySegments.Text text:
                    var words = new SelectableTextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Palette.Label };
                    Font.Ui(words, 13);
                    foreach (var run in InlineMarkdown.Runs(CodebaseCitation.Linked(text.Value, files), Palette.Label, Open, Palette.Violet)) words.Inlines?.Add(run);
                    column.Children.Add(words);
                    break;
                case CodebaseReplySegments.Code code:
                    column.Children.Add(CodeBlock(turn, code.Value, code.Index, copiedBlock == code.Index));
                    break;
            }
        }
        if (turn.Cut is not null && turn.State is CodebaseChatTurn.StateType.Done) column.Children.Add(CutLine(turn, isLast));
        switch (turn.State)
        {
            case CodebaseChatTurn.StateType.Streaming when turn.Reply.Text.Length == 0:
                var spin = Ui.Spinner(16);
                spin.HorizontalAlignment = HorizontalAlignment.Left;
                column.Children.Add(spin);
                break;
            case CodebaseChatTurn.StateType.Failed failed:
                var warning = Ui.Row(6, Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative));
                var reason = Ui.Text(failed.Message, 12, Palette.Negative);
                reason.TextWrapping = TextWrapping.Wrap;
                warning.Children.Add(reason);
                column.Children.Add(warning);
                break;
        }
        return column;
    }

    public static string Symbol(CodebaseLookup lookup) => lookup.Request.Tool == CodebaseLookup.Tool.Read ? "doc.text" : "magnifyingglass";

    private Control CutLine(CodebaseChatTurn turn, bool isLast)
    {
        var line = Ui.Text(turn.Cut?.Line ?? "", 11.5, Palette.Label3);
        line.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(8, line);
        if (isLast)
        {
            var carry = new OpenGrindButton(OpenGrindButton.Words("Continue", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            carry.Click += (_, _) => model.ContinueAssistant();
            Sheet.Enable(carry, codebase.OffersContinue(turn) && !model.IsFinished);
            carry.Help("Ask the assistant to carry on from where it stopped");
            row.Children.Add(carry);
        }
        return row;
    }

    private Control CodeBlock(CodebaseChatTurn turn, string code, int index, bool copied)
    {
        var copy = new OpenGrindButton(OpenGrindButton.Label(copied ? "checkmark" : "doc.on.doc", copied ? "Copied" : "Copy", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        copy.Click += (_, _) => model.CopyFromAssistant(turn.Id, index);
        Sheet.Enable(copy, turn.State is CodebaseChatTurn.StateType.Done);
        copy.Help("Copy this code, then paste it where you want it");
        var text = new SelectableTextBlock { Text = code, Foreground = Palette.Label };
        Font.Mono(text, 12);
        var scroll = new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(12, 0, 12, 10), Child = text },
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        var inside = Ui.Column(0, new Border { Padding = new Thickness(4, 2, 4, 0), Child = copy }, scroll);
        return new Border
        {
            CornerRadius = new CornerRadius(8),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = inside,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
    }
}

/// Under the editor in a Codebase room: Result tab, run headline, phase rows, app run Tests/Console, and SolveMoment.
public sealed partial class CodebaseOutput : UserControl
{
    public const int LinesPerPhase = 4;

    public static bool HasNews(bool isRunningCode, CodebaseRoom codebase) =>
        isRunningCode || codebase.Session.LastRun is not null || codebase.Session.Submission is not null || codebase.SubmitProblem is not null;

    public static List<CodebaseOutputRow.Test> Failing(CodebaseOutputRow row) =>
        row.Tests.Where(t => t.Kind != CodebaseOutputRow.Test.KindType.Hidden && !t.Passed).ToList();

    public static List<CodebaseOutputRow.Test> PassedLarge(CodebaseOutputRow row) =>
        row.Tests.Where(t => t.Kind == CodebaseOutputRow.Test.KindType.Large && t.Passed).ToList();

    public static List<CodebaseOutputRow.Test> PassedExamples(CodebaseOutputRow row) =>
        row.Tests.Where(t => t.Kind == CodebaseOutputRow.Test.KindType.Example && t.Passed).ToList();

    public static List<string> ExampleLines(CodebaseOutputRow.Test test)
    {
        var lines = new List<string> { test.Name + (test.Failure is { } failure ? $" · {failure.Label}" : "") };
        if (test.Example is { } example)
        {
            lines.Add($"input    {example.Input}");
            lines.Add($"expected {example.Output}");
        }
        if (test.Actual is { } actual) lines.Add($"got      {actual}");
        if (test.Error is { } error) lines.Add(error);
        return lines;
    }

    public static string? HiddenLine(CodebaseOutputRow row)
    {
        var hidden = row.Tests.Where(t => t.Kind == CodebaseOutputRow.Test.KindType.Hidden).ToList();
        return hidden.Count == 0 ? null : $"Hidden tests: {hidden.Count(t => t.Passed)} of {hidden.Count} passed";
    }

    public static string LargeLine(CodebaseOutputRow.Test test)
    {
        if (!test.Passed) return $"{test.Name} · {Reason(test)}";
        return Time(test) is { } time ? $"{test.Name} · {time}" : test.Name;
    }

    public static string Reason(CodebaseOutputRow.Test test)
    {
        var why = test.Failure ?? (test.TimedOut ? CodebaseTestFailure.Slow : CodebaseTestFailure.Wrong);
        if (test.Kind != CodebaseOutputRow.Test.KindType.Large) return why.Label;
        var limit = test.LimitMs is { } l ? Seconds(l) : null;
        var took = test.TimeMs is { } t && t > 0 ? Seconds(t) : null;
        if (why == CodebaseTestFailure.Slow)
        {
            if (limit is null) return why.Label;
            var over = test.TimeMs is { } ms && ms > (test.LimitMs ?? 0);
            return $"{why.Label} · " + (over ? $"{took ?? ""}, over {limit}" : $"over {limit}");
        }
        if (took is null) return why.Label;
        return $"{why.Label} · {took}" + (limit is null ? "" : $" of {limit}");
    }

    public static string? Time(CodebaseOutputRow.Test test)
    {
        if (test.TimeMs is not { } ms) return null;
        var limit = test.LimitMs is { } l ? $" of {Seconds(l)}" : "";
        return test.TimedOut ? $"ran out of time{(limit.Length == 0 ? "" : $" ({Seconds(test.LimitMs ?? 0)})")}" : $"{Seconds(ms)}{limit}";
    }

    public static string Seconds(double ms) =>
        ms >= 10_000 ? string.Create(CultureInfo.InvariantCulture, $"{ms / 1000:0} s") : string.Create(CultureInfo.InvariantCulture, $"{ms / 1000:0.0} s");

    public static string Headline(CodebaseRoom codebase, CodebaseRun run, int passed, int total)
    {
        switch (run.Result.Status)
        {
            case RunResult.StatusType.CompileError: return "The project didn't compile or load.";
            case RunResult.StatusType.Unavailable: return run.Result.Message ?? "This language can't run here.";
            case RunResult.StatusType.InternalError: return run.Result.Message ?? "The run didn't finish.";
        }
        var line = $"{passed} of {Format.Count(total, "test")} passed";
        if (codebase.Question.TestsMissing)
            line += ". The hidden and large tests aren't downloaded yet, so Finish can't judge them.";
        else if (codebase.JustOpened is { } opened)
            line += $". {opened.Title} is open.";
        else if (codebase.Session.Progress.IsComplete && codebase.Format != CodebaseFormat.Assessment)
            line += ". Every phase is open. Finish runs the hidden tests.";
        else if (codebase.Session.Progress.IsComplete)
            line += ". Submit when you're ready.";
        return line;
    }

    public static List<string> DrawnText(CodebaseRoom codebase, CodebaseRun run)
    {
        var rows = CodebaseRoom.Rows(run, codebase.Question, codebase.Session.Language);
        var text = new List<string> { Headline(codebase, run, rows.Sum(r => r.Passed), rows.Sum(r => r.Tests.Count)) };
        foreach (var row in rows)
        {
            text.Add($"{row.Title} {row.Passed}/{row.Tests.Count}");
            foreach (var test in Failing(row).Take(LinesPerPhase))
                text.AddRange(test.Kind == CodebaseOutputRow.Test.KindType.Large ? [LargeLine(test)] : ExampleLines(test));
            if (HiddenLine(row) is { } hidden) text.Add(hidden);
            text.AddRange(PassedLarge(row).Select(LargeLine));
        }
        var printed = CodebaseRoom.Printed(run);
        if (printed.Length > 0) text.Add(printed);
        return text;
    }

    public static string SubmissionLine(CodebaseRun submission)
    {
        var hidden = submission.Dossier.Tests.Where(t => !t.Visible).Select(t => t.Id).ToHashSet();
        var cases = submission.Result.TestedCases.Where(c => hidden.Contains(c.TestID)).ToList();
        var passed = cases.Count(c => c.Passed);
        return submission.Result.Status.RanTests
            ? $"Submitted: {passed} of {Format.Count(cases.Count, "hidden test")} passed."
            : $"Submitted: the project didn't run. {submission.Result.Message ?? ""}";
    }

    public static string OutputLabel(string output)
    {
        var lines = output.Split('\n');
        var cut = lines[^1].StartsWith("[… ", StringComparison.Ordinal);
        var count = lines.Length - (cut ? 1 : 0);
        return $"Output ({count}{(cut ? "+" : "")} {(count == 1 && !cut ? "line" : "lines")})";
    }

    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private bool showsPrinted;
    private readonly HashSet<string> showsPassed = [];
    private readonly HashSet<string> showsAllFailed = [];
    private string? copied;
    private string? drawnFor;
    private readonly ResultsPanel panel;
    private SolveSlot? solve;
    private bool played;

    public SolveSlot? Solve
    {
        get => solve;
        set
        {
            var changed = (solve?.Card is null) != (value?.Card is null) || solve?.Card?.Next != value?.Card?.Next || solve?.IsOpening != value?.IsOpening;
            solve = value;
            if (changed) Draw(force: true);
        }
    }

    public CodebaseOutput(PracticeModel model, CodebaseRoom codebase, LocalDefaults defaults, ResultsRoom resultsRoom)
    {
        this.model = model;
        this.codebase = codebase;
        panel = new ResultsPanel(defaults, resultsRoom);
        Content = panel;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            Draw();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PracticeModel.IsRunningCode) or nameof(PracticeModel.IsFinished)) Draw();
    }

    private void Draw(bool force = false)
    {
        var session = codebase.Session;
        var key = $"{model.IsRunningCode}|{codebase.IsSubmitting}|{codebase.IsJudging}|{Identity(session.LastRun)}|{Identity(session.Submission)}|{codebase.SubmitProblem}|{codebase.JustOpened?.Id}|{codebase.ShowsConsole}|{string.Join(",", codebase.OpenOutputs.Order(StringComparer.Ordinal))}|{showsPrinted}|{copied}|{string.Join(",", showsPassed)}|{string.Join(",", showsAllFailed)}|{session.Progress.IsComplete}";
        if (key == drawnFor && !force) return;
        drawnFor = key;
        var column = Ui.Column(12);
        Control? extra = null;
        if (solve is { Card: { } card } && !model.IsRunningCode)
        {
            var animates = solve.Animates && !played;
            column.Children.Add(SolveMoment(card, animates));
            solve.Drawn();
            panel.Show(Head(null), new Border { Padding = new Thickness(16, 14, 16, 14), Child = column }, true, glow: (true, animates));
            played = true;
            return;
        }
        if (model.IsRunningCode)
        {
            var words = Ui.Text(codebase.IsSubmitting ? "Judging every hidden test…" : codebase.IsJudging ? "Judging every test…" : RunningWords, 12.5, Palette.Label2, FontWeight.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            var wait = Ui.Row(8, Ui.Spinner(14), words);
            if (session.Framework is not null) wait.Children.Add(new CodebaseRunClock { VerticalAlignment = VerticalAlignment.Center });
            column.Children.Add(wait);
        }
        else if (session.LastRun is { Report: { } report } appRun)
        {
            extra = AppRunView(column, appRun, report);
        }
        else if (session.LastRun is { } run)
        {
            extra = RunView(column, run);
        }
        if (!model.IsRunningCode && session.Submission is { } submission)
        {
            var line = Ui.Text(SubmissionLine(submission), 12.5, Palette.Label, FontWeight.Medium);
            line.TextWrapping = TextWrapping.Wrap;
            line.VerticalAlignment = VerticalAlignment.Center;
            column.Children.Add(Ui.Row(8, Ui.Image("paperplane.fill", 11, Palette.Label3), line));
        }
        if (codebase.SubmitProblem is { } problem)
        {
            var words = Ui.Text(problem, 12, Palette.Negative);
            words.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(words);
        }
        var hasNews = HasNews(model.IsRunningCode, codebase);
        panel.Show(Head(extra), new Border { Padding = new Thickness(16, 14, 16, 14), Child = column }, hasNews);
    }

    private Control SolveMoment(SolveCard card, bool animates)
    {
        var tasks = codebase.Session.Progress.Phases;
        var tested = codebase.Session.Verdict?.Result.TestedCases ?? [];
        var quiet = new List<string>();
        if (tested.Count > 0) quiet.Add($"{tested.Count(t => t.Passed)} of {Format.Count(tested.Count, "test")}");
        quiet.Add(Format.Count(tasks.Count, "task"));
        var ticks = new ChipFlow(18) { Margin = new Thickness(10, 0, 0, 0) };
        foreach (var phase in tasks)
        {
            var tick = Ui.Image("checkmark", 11, Palette.Label2);
            tick.VerticalAlignment = VerticalAlignment.Center;
            var words = Ui.Text(phase.Title, 12, Palette.Label2, FontWeight.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            ticks.Children.Add(Ui.Row(6, tick, words));
        }
        return Ui.Column(14, new SolveHeadline(card.Headline, string.Join(" · ", quiet), animates),
            new SolveCardView(card, animates, solve!.IsOpening, solve.GoNext, solve.Compare, solve.Quiet), ticks);
    }

    private Control Head(Control? extra)
    {
        var head = new Grid { Height = 40, ColumnSpacing = 10 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var words = Ui.Text("Result", 12.5, Palette.Label, FontWeight.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        var title = Ui.Row(5, words);
        title.VerticalAlignment = VerticalAlignment.Center;
        var lastRun = model.IsRunningCode ? null : codebase.Session.LastRun;
        if (lastRun is not null)
        {
            var passed = lastRun.Result.Status == RunResult.StatusType.Passed;
            title.Children.Add(new Ellipse { Width = 5, Height = 5, Fill = passed ? Palette.Positive : Palette.Negative, VerticalAlignment = VerticalAlignment.Center });
        }
        var tab = new Grid();
        tab.Children.Add(new Border { Padding = new Thickness(2, 0, 2, 0), Child = title });
        tab.Children.Add(new Rectangle { Height = 2, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom });
        head.Children.Add(tab);
        if (extra is not null)
        {
            extra.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(extra, 2);
            head.Children.Add(extra);
        }
        if (lastRun is not null)
        {
            var time = Ui.Text(string.Create(CultureInfo.InvariantCulture, $"{lastRun.Result.WallTimeMs / 1000:0.0} s"), 11, Palette.Label3, mono: true);
            time.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(time, 3);
            head.Children.Add(time);
        }
        return head;
    }

    private static TextBlock VerdictLine(string text, bool passed)
    {
        var line = Ui.Text(text, 17, passed ? Palette.Positive : Palette.Negative, FontWeight.SemiBold);
        line.LetterSpacing = -0.2;
        line.TextWrapping = TextWrapping.Wrap;
        return line;
    }

    private string RunningWords => codebase.Session.Framework is { } framework ? $"Starting {framework.Title} and running the tests…" : "Running the tests…";

    private Control? AppRunView(StackPanel column, CodebaseRun run, AppReport report)
    {
        var lines = CodebaseAppRun.Output(report, run.Dossier.Tests.Where(t => t.Visible).ToList(), codebase.Session.Language);
        var passed = lines.Count(l => l.Kind == CodebaseAppRun.Line.KindType.Passed);
        var console = CodebaseAppRun.Console(report, run.Dossier.Tests);
        column.Children.Add(VerdictLine(CodebaseAppRun.Headline(run.Result.Status, passed, run.Dossier.Tests.Count(t => t.Visible)),
            run.Result.Status == RunResult.StatusType.Passed));
        Control? head = null;
        if (console is not null)
        {
            head = ChoiceTrack.Make([false, true], codebase.ShowsConsole, shows => codebase.ShowsConsole = shows, shows => shows ? "Console" : "Tests",
                help: shows => shows ? "Everything the run printed, as a terminal shows it" : "Each test's result", compact: true);
        }
        if (console is not null && codebase.ShowsConsole)
        {
            var text = new SelectableTextBlock { Text = console, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(10) };
            Font.Mono(text, 11.5);
            column.Children.Add(new Border
            {
                Background = Palette.Panel,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Child = text,
            });
            return head;
        }
        var list = Ui.Column(6);
        foreach (var line in lines) list.Children.Add(AppLine(line));
        column.Children.Add(list);
        return head;
    }

    private void PrintedOutput(StackPanel column, CodebaseAppRun.Line line)
    {
        if (line.Output is not { } output) return;
        var open = codebase.OpenOutputs.Contains(line.Title);
        var label = Ui.Row(4, Ui.Image(open ? "chevron.down" : "chevron.right", 9, Palette.Label2), Ui.Text(OutputLabel(output), 11.5, Palette.Label2, FontWeight.Medium));
        foreach (var part in label.Children) part.VerticalAlignment = VerticalAlignment.Center;
        var button = new PlainButton { Content = label, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(16, 0, 0, 0) };
        button.Help(open ? "Hide what this test printed" : "Show what the code printed while this test ran");
        button.Click += (_, _) =>
        {
            var next = new HashSet<string>(codebase.OpenOutputs);
            if (!next.Remove(line.Title)) next.Add(line.Title);
            codebase.OpenOutputs = next;
        };
        column.Children.Add(button);
        if (!open) return;
        var text = new SelectableTextBlock { Text = output, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(8) };
        Font.Mono(text, 11.5);
        column.Children.Add(new Border
        {
            Background = Palette.Panel,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Margin = new Thickness(16, 0, 0, 0),
            Child = text,
        });
    }

    private Control AppLine(CodebaseAppRun.Line line)
    {
        switch (line.Kind)
        {
            case CodebaseAppRun.Line.KindType.Compile or CodebaseAppRun.Line.KindType.Stopped:
                var text = new SelectableTextBlock { Text = line.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
                Font.Mono(text, 11.5);
                return text;
            case CodebaseAppRun.Line.KindType.Failed:
                var top = Ui.Row(6, Ui.Image("xmark", 10, Palette.Negative), Ui.Text(line.Title, 12, Palette.Label, FontWeight.Medium, mono: true));
                foreach (var part in top.Children) part.VerticalAlignment = VerticalAlignment.Center;
                if (line.Place is { } place) top.Children.Add(PlaceButton(place));
                if (AskButton(CodebaseFailureNote.Of(line)) is { } ask) top.Children.Add(ask);
                var failed = Ui.Column(2, top);
                if (line.Message is { } message)
                {
                    var why = new SelectableTextBlock { Text = message, Foreground = Palette.Label2, TextWrapping = TextWrapping.Wrap, MaxLines = 6, Margin = new Thickness(16, 0, 0, 0) };
                    Font.Mono(why, 11.5);
                    failed.Children.Add(why);
                }
                PrintedOutput(failed, line);
                return failed;
            default:
                var passed = Ui.Column(2, Ui.Row(6, Ui.Image("checkmark", 10, Palette.Positive), Ui.Text(line.Title, 12, Palette.Label2, mono: true)));
                PrintedOutput(passed, line);
                return passed;
        }
    }

    private Control PlaceButton(string place)
    {
        var parts = place.Split(':');
        int? line = parts.Length > 1 && int.TryParse(parts[^1], CultureInfo.InvariantCulture, out var n) ? n : null;
        var path = line is null ? place : string.Join(":", parts[..^1]);
        var name = path.Split('/')[^1];
        var shown = line is { } at ? $"{name}:{at}" : name;
        var words = OpenGrindButton.Words(shown, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        Font.Mono(words, 11.5);
        var button = new OpenGrindButton(words, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            IsEnabled = line is not null && codebase.Session.Project.Files.ContainsKey(path),
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Help(place);
        button.Click += (_, _) => { if (line is { } atLine) model.OpenLocation(new BuildErrorLocation(path, atLine)); };
        return button;
    }

    private static int Identity(object? value) => value is null ? 0 : RuntimeHelpers.GetHashCode(value);

    private Control? RunView(StackPanel column, CodebaseRun run)
    {
        var rows = CodebaseRoom.Rows(run, codebase.Question, codebase.Session.Language);
        var passed = rows.Sum(r => r.Passed);
        var total = rows.Sum(r => r.Tests.Count);
        column.Children.Add(VerdictLine(Headline(codebase, run, passed, total), run.Result.Status == RunResult.StatusType.Passed));
        Control? head = null;
        if (model.CodebaseErrorLocation is { } location)
        {
            var where = new OpenGrindButton(OpenGrindButton.Label("arrow.up.forward.square", $"{location.Path}:{location.Line}", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            where.Click += (_, _) => model.OpenLocation(location);
            head = where;
        }
        if (total == 0 && run.Result.Message is { } message)
        {
            var text = new SelectableTextBlock { Text = message, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
            Font.Mono(text, 12);
            column.Children.Add(text);
        }
        var phases = Ui.Column(8);
        foreach (var row in rows) phases.Children.Add(PhaseRow(row));
        var printed = CodebaseRoom.Printed(run);
        if (printed.Length > 0)
        {
            var toggle = new OpenGrindButton(OpenGrindButton.Words(showsPrinted ? "Hide printed output" : "Show printed output", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            toggle.Click += (_, _) => { showsPrinted = !showsPrinted; Draw(); };
            phases.Children.Add(toggle);
            if (showsPrinted)
            {
                var text = new SelectableTextBlock { Text = printed, Foreground = Palette.Label2, TextWrapping = TextWrapping.Wrap };
                Font.Mono(text, 11.5);
                phases.Children.Add(text);
            }
        }
        column.Children.Add(phases);
        return head;
    }

    private Control PhaseRow(CodebaseOutputRow row)
    {
        var failing = Failing(row);
        var allFailed = showsAllFailed.Contains(row.Id);
        var passedExamples = PassedExamples(row);
        var column = Ui.Column(6);
        var title = Ui.Text(row.Title, 12, Palette.Label2, FontWeight.Medium);
        title.MaxLines = 1;
        var count = Ui.Text($"{row.Passed}/{row.Tests.Count}", 11, Palette.Label3, mono: true);
        var capsules = Ui.Row(2);
        foreach (var test in row.Tests) capsules.Children.Add(new Border { Width = 3, Height = 12, CornerRadius = new CornerRadius(1.5), Background = test.Passed ? Palette.Positive : Palette.Negative });
        var head = Ui.Row(8, title, count, capsules);
        foreach (var child in head.Children) child.VerticalAlignment = VerticalAlignment.Center;
        column.Children.Add(head);

        var grid = new AdaptiveColumns { MinColumnWidth = 320, ColumnSpacing = 24, RowSpacing = 10 };
        foreach (var test in allFailed ? failing : failing.Take(LinesPerPhase).ToList()) grid.Children.Add(TestLine(test, row));
        column.Children.Add(grid);
        if (failing.Count > LinesPerPhase)
        {
            var more = new OpenGrindButton(OpenGrindButton.Words(allFailed ? "Show fewer" : $"Show {failing.Count - LinesPerPhase} more", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            more.Click += (_, _) =>
            {
                if (!showsAllFailed.Remove(row.Id)) showsAllFailed.Add(row.Id);
                Draw();
            };
            column.Children.Add(more);
        }
        if (HiddenLine(row) is { } hidden) column.Children.Add(CountLine(hidden, row.Tests.All(t => t.Kind != CodebaseOutputRow.Test.KindType.Hidden || t.Passed)));
        foreach (var test in PassedLarge(row)) column.Children.Add(CopyableLine(LargeLine(test), test, row));
        if (passedExamples.Count > 0)
        {
            var open = showsPassed.Contains(row.Id);
            var label = OpenGrindButton.Label(open ? "chevron.down" : "chevron.right", open ? "Hide the passed examples" : $"{Format.Count(passedExamples.Count, "example")} passed",
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            var toggle = new OpenGrindButton(label, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
            toggle.Click += (_, _) =>
            {
                if (!showsPassed.Remove(row.Id)) showsPassed.Add(row.Id);
                Draw();
            };
            column.Children.Add(toggle);
            if (open) foreach (var test in passedExamples) column.Children.Add(CopyableLine(test.Name, test, row));
        }
        return column;
    }

    private Control CopyableLine(string text, CodebaseOutputRow.Test test, CodebaseOutputRow row)
    {
        var grid = new Grid { ColumnSpacing = 8 };
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.Children.Add(CountLine(text, passed: true));
        var copy = CopyButton(test, row);
        Grid.SetColumn(copy, 1);
        grid.Children.Add(copy);
        return grid;
    }

    private static Control CountLine(string text, bool passed)
    {
        var mark = Ui.Image(passed ? "checkmark" : "xmark", 9, passed ? Palette.Positive : Palette.Negative);
        mark.FontWeight = FontWeight.Bold;
        mark.VerticalAlignment = VerticalAlignment.Center;
        var words = Ui.Text(text, 12, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        words.VerticalAlignment = VerticalAlignment.Center;
        return Ui.Row(6, mark, words);
    }

    private Control? AskButton(CodebaseFailureNote note)
    {
        if (!codebase.Format.WithAI || model.IsFinished) return null;
        var button = new OpenGrindButton(OpenGrindButton.Label("sparkles", "Ask", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Click += (_, _) => model.AskAboutFailure(note);
        button.Help("Ask the assistant about this failure: it goes with your question");
        AutomationProperties.SetName(button, $"Ask the assistant about {note.Test}");
        return button;
    }

    private Control CopyButton(CodebaseOutputRow.Test test, CodebaseOutputRow row)
    {
        var key = $"{row.Id}/{test.Id}";
        var done = copied == key;
        var button = new OpenGrindButton(OpenGrindButton.Label(done ? "checkmark" : "doc.on.doc", done ? "Copied" : "Copy", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Click += async (_, _) =>
        {
            try
            {
                if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
                    await clipboard.SetTextAsync(test.CopyText);
                copied = key;
                Draw();
                await Task.Delay(TimeSpan.FromSeconds(1.6));
                if (copied == key)
                {
                    copied = null;
                    Draw();
                }
            }
            catch (Exception ex) { Log.Error($"Copy test failed: {ex.Message}"); }
        };
        button.Help("Copy this test: its name, input, expected and actual output");
        AutomationProperties.SetName(button, $"Copy {test.Name}");
        return button;
    }

    private Control TestLine(CodebaseOutputRow.Test test, CodebaseOutputRow row)
    {
        var column = Ui.Column(3);
        var head = new Grid { ColumnSpacing = 6 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var mark = Ui.Image(test.Passed ? "checkmark" : "xmark", 9, test.Passed ? Palette.Positive : Palette.Negative);
        mark.FontWeight = FontWeight.Bold;
        mark.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(mark);
        var name = test.Kind == CodebaseOutputRow.Test.KindType.Large ? Ui.Text(test.Name, 12, Palette.Label) : Ui.Text(test.Name, 11.5, Palette.Label, FontWeight.Medium, mono: true);
        name.MaxLines = 2;
        name.TextWrapping = TextWrapping.Wrap;
        name.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(name, 1);
        head.Children.Add(name);
        var copy = CopyButton(test, row);
        var actions = !test.Passed && AskButton(CodebaseRoom.FailureNote(test)) is { } ask ? Ui.Row(0, ask, copy) : copy;
        Grid.SetColumn(actions, 2);
        head.Children.Add(actions);
        column.Children.Add(head);
        if (!test.Passed)
        {
            var why = Ui.Text(Reason(test), 11.5, Palette.Negative, FontWeight.SemiBold);
            why.Margin = new Thickness(15, 0, 0, 0);
            why.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(why);
        }
        if (test.Kind == CodebaseOutputRow.Test.KindType.Large && !test.Passed)
        {
            var kept = Ui.Text("What it was given is a large file, kept back.", 11.5, Palette.Label3);
            kept.Margin = new Thickness(15, 0, 0, 0);
            kept.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(kept);
        }
        if (test.Example is { } example && !test.Passed)
        {
            var lines = Ui.Column(0);
            lines.Margin = new Thickness(15, 0, 0, 0);
            lines.Children.Add(Mono($"input    {example.Input}"));
            if (test.ExpectedValue is { } expected && test.ActualValue is { } actual)
            {
                var comparison = ValueComparison.Compare(expected, actual);
                lines.Children.Add(Compared("expected ", comparison.Expected, Palette.Label2, null));
                lines.Children.Add(Compared("got      ", comparison.Got, Palette.Label2, Palette.Negative));
            }
            else
            {
                lines.Children.Add(Mono($"expected {example.Output}"));
                if (test.Actual is { } got) lines.Children.Add(Mono($"got      {got}"));
            }
            if (test.Error is { } error)
            {
                var text = Mono(error);
                text.Foreground = Palette.Negative;
                lines.Children.Add(text);
            }
            column.Children.Add(lines);
        }
        return column;
    }

    private static SelectableTextBlock Mono(string text)
    {
        var words = new SelectableTextBlock { Text = text, Foreground = Palette.Label2, MaxLines = 2, TextWrapping = TextWrapping.Wrap };
        Font.Mono(words, 11.5);
        return words;
    }

    private static SelectableTextBlock Compared(string label, List<ValueComparison.Part> parts, IBrush color, IBrush? differs)
    {
        var words = new SelectableTextBlock { Foreground = color, MaxLines = 2, TextWrapping = TextWrapping.Wrap };
        Font.Mono(words, 11.5);
        words.Inlines?.Add(new Run(label));
        foreach (var part in parts)
        {
            words.Inlines?.Add(new Run(part.Text)
            {
                FontFamily = Typefaces.Mono,
                FontSize = 11.5,
                FontWeight = part.Differs ? FontWeight.Bold : FontWeight.Normal,
                Foreground = part.Differs ? differs ?? color : color,
            });
        }
        return words;
    }
}

/// Adaptive multi-column layout panel: as many columns as fit at least `MinColumnWidth` wide, sharing the width.
public sealed class AdaptiveColumns : Panel
{
    public double MinColumnWidth { get; set; } = 320;
    public double ColumnSpacing { get; set; }
    public double RowSpacing { get; set; }

    private int ColumnsFor(double width)
    {
        if (double.IsInfinity(width) || width <= 0) return 1;
        return Math.Max(1, (int)Math.Floor((width + ColumnSpacing) / (MinColumnWidth + ColumnSpacing)));
    }

    protected override Size MeasureOverride(Size available)
    {
        var columns = Math.Min(ColumnsFor(available.Width), Math.Max(1, Children.Count));
        var cell = double.IsInfinity(available.Width) ? MinColumnWidth : (available.Width - ColumnSpacing * (columns - 1)) / columns;
        double height = 0, rowHeight = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Measure(new Size(cell, double.PositiveInfinity));
            rowHeight = Math.Max(rowHeight, Children[i].DesiredSize.Height);
            if (i % columns == columns - 1 || i == Children.Count - 1)
            {
                height += rowHeight + (i == Children.Count - 1 ? 0 : RowSpacing);
                rowHeight = 0;
            }
        }
        return new Size(double.IsInfinity(available.Width) ? cell : available.Width, height);
    }

    protected override Size ArrangeOverride(Size final)
    {
        var columns = Math.Min(ColumnsFor(final.Width), Math.Max(1, Children.Count));
        var cell = (final.Width - ColumnSpacing * (columns - 1)) / columns;
        double y = 0, rowHeight = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            var column = i % columns;
            Children[i].Arrange(new Rect(column * (cell + ColumnSpacing), y, cell, Children[i].DesiredSize.Height));
            rowHeight = Math.Max(rowHeight, Children[i].DesiredSize.Height);
            if (column == columns - 1)
            {
                y += rowHeight + RowSpacing;
                rowHeight = 0;
            }
        }
        return final;
    }
}

/// The seconds a run has taken, while an app task's framework starts and runs.
public sealed class CodebaseRunClock : UserControl
{
    private readonly DateTimeOffset started = DateTimeOffset.Now;
    private readonly TextBlock text = Ui.Text("0 s", 11.5, Palette.Label3, mono: true);
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };

    public CodebaseRunClock()
    {
        Content = text;
        Focusable = false;
        timer.Tick += (_, _) => text.Text = $"{(int)(DateTimeOffset.Now - started).TotalSeconds} s";
        AttachedToVisualTree += (_, _) => timer.Start();
        DetachedFromVisualTree += (_, _) => timer.Stop();
    }
}
