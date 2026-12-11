using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.TextFormatting;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Text as the summary sets it: line spacing added on top of the face's own line height.
internal static class SummaryText
{
    public static TextBlock Wrapped(string text, double size, IBrush color, FontWeight? weight = null, double lineSpacing = 0, bool selectable = true) =>
        ReportText.Wrapped(text, size, color, weight, lineSpacing, selectable);
}

/// The top of the summary: the pattern in large type where an interview's verdict goes, the key insight beside it with the
/// headline's first sentence under it, and the first three next steps as numbered cards.
public sealed class LearnSummaryTop : UserControl
{
    private readonly LearnSummary summary;
    private readonly ReportActions actions;
    private (bool Stacked, bool Columns) mode = (false, true);

    public LearnSummaryTop(LearnSummary summary, ReportActions actions)
    {
        this.summary = summary;
        this.actions = actions;
        Focusable = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Content = Build(mode.Stacked, mode.Columns);
        SizeChanged += (_, e) =>
        {
            var next = (e.NewSize.Width < 820, e.NewSize.Width >= 640);
            if (next == mode) return;
            mode = next;
            Content = Build(next.Item1, next.Item2);
        };
    }

    private Control Build(bool stacked, bool columns)
    {
        var name = Ui.Text(summary.Pattern.Name.Length == 0 ? "Learned" : summary.Pattern.Name, 34, Palette.Label);
        Font.Display(name, 34);
        name.TextWrapping = TextWrapping.Wrap;
        name.Margin = new Thickness(0, 6, 0, 0);
        var pattern = Ui.Column(0, new SectionLabel("The pattern"), name);
        if (summary.Pattern.Explanation.Length > 0) pattern.Children.Add(new FoldedText(summary.Pattern.Explanation, 2, 12.5) { Margin = new Thickness(0, 8, 0, 0) });
        pattern.MaxWidth = stacked ? Metrics.ReadingWidth : 340;
        pattern.HorizontalAlignment = HorizontalAlignment.Left;
        pattern.VerticalAlignment = VerticalAlignment.Top;

        Control? headline = null;
        if (summary.KeyInsight.Length > 0 || summary.Headline.Length > 0)
        {
            var side = Ui.Column(12);
            if (summary.KeyInsight.Length > 0) side.Children.Add(new KeyInsightCard(summary.KeyInsight));
            if (summary.Headline.Length > 0)
            {
                var first = CodebaseAttemptReview.FirstSentence(summary.Headline);
                var text = Ui.Column(6, SummaryText.Wrapped(first, 15, Palette.Label, FontWeight.Medium, 3));
                var rest = summary.Headline.Trim()[first.Length..].Trim();
                if (rest.Length > 0) text.Children.Add(new FoldedText(rest, 1, 13));
                side.Children.Add(text);
            }
            side.MaxWidth = Metrics.ReadingWidth;
            side.HorizontalAlignment = HorizontalAlignment.Stretch;
            side.VerticalAlignment = VerticalAlignment.Top;
            headline = side;
        }

        Control layout;
        if (stacked || headline is null)
        {
            var column = Ui.Column(14, pattern);
            if (headline is not null) column.Children.Add(headline);
            layout = column;
        }
        else
        {
            var grid = new Grid { ColumnSpacing = 40 };
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            grid.Children.Add(pattern);
            Grid.SetColumn(headline, 1);
            grid.Children.Add(headline);
            layout = grid;
        }

        var outer = Ui.Column(18, layout);
        if (summary.NextSteps.Count == 0)
        {
            outer.Children.Add(Ui.Text("Practice it again in a day or two, then try it as an interview.", 13, Palette.Label2));
        }
        else
        {
            var shown = summary.NextSteps.Take(3).ToList();
            Panel cards = columns ? new EqualColumns(shown.Count, 12) : new StackPanel { Spacing = 10 };
            for (var i = 0; i < shown.Count; i++) cards.Children.Add(new NextTimeCard(i + 1, shown[i].Text, NextStepWords.Eyebrow(shown[i]), NextStepButton.Make(shown[i], actions)));
            outer.Children.Add(cards);
        }
        return outer;
    }
}

internal static class NextStepButton
{
    public static Control? Make(LearnSummary.NextStep step, ReportActions actions)
    {
        if (step.Kind == LearnSummary.NextStep.KindType.Practise && actions.PractiseAgain is { } practise)
            return Padded(SessionKindButton.Make(SessionKind.Practice, practise));
        if (step.Kind == LearnSummary.NextStep.KindType.Interview && actions.InterviewOnThis is { } interview)
            return Padded(SessionKindButton.Make(SessionKind.Interview, interview));
        return null;
    }

    private static Control Padded(Control button)
    {
        button.Margin = new Thickness(0, 2, 0, 0);
        return button;
    }
}

/// The lesson's stages as small boards, each as it stood when its stage ended, with the numbers of the wrong turns made in it.
public sealed class LearnStepBoards : UserControl
{
    private readonly List<LearnStep> steps;
    private readonly List<LearnSummary.MistakeType> mistakes;
    private bool isOpen;

    public static event Action<bool>? TourOpen;
    public static void RaiseTourOpen(bool open) => TourOpen?.Invoke(open);

    private static Action<bool>? closeOpen;

    public LearnStepBoards(List<LearnStep> steps, IReadOnlyDictionary<string, Bitmap>? images, List<LearnSummary.MistakeType> mistakes)
    {
        this.steps = steps;
        this.mistakes = mistakes;
        Focusable = false;
        var grid = new AdaptiveGrid(170, 12, 12);
        foreach (var step in steps)
        {
            Bitmap? image = null;
            images?.TryGetValue(step.Id, out image);
            var thumbnail = new StepThumbnail(step, image) { HorizontalAlignment = HorizontalAlignment.Stretch };
            var button = new PlainButton
            {
                Content = thumbnail,
                IsEnabled = step.HasPicture,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Top,
            };
            button.Help(step.HasPicture ? $"Show the board as {step.Title} ended" : "Nothing on the board yet");
            AutomationProperties.SetName(button, StepThumbnail.Spoken(step));
            AutomationProperties.SetHelpText(button, step.HasPicture ? "Opens this board larger" : "");
            var captured = step;
            button.Click += (_, _) => _ = OpenAsync(captured);
            grid.Children.Add(button);
        }
        Content = Ui.Column(12, new SectionLabel("The board, step by step"), grid);
        AttachedToVisualTree += (_, _) => { TourOpen -= Tour; TourOpen += Tour; };
        DetachedFromVisualTree += (_, _) => TourOpen -= Tour;
    }

    public LearnStepBoards(List<LearnStep> steps, List<LearnSummary.MistakeType> mistakes) : this(steps, null, mistakes) { }

    private void Tour(bool open)
    {
        if (!open) { closeOpen?.Invoke(true); return; }
        var step = steps.FirstOrDefault(s => s.HasPicture && s.Pins.Count > 0) ?? steps.FirstOrDefault(s => s.HasPicture);
        if (step is not null) _ = OpenAsync(step);
    }

    public static Bitmap? Decode(byte[] png)
    {
        try
        {
            using var stream = new MemoryStream(png, writable: false);
            return new Bitmap(stream);
        }
        catch (Exception ex)
        {
            Log.Error($"Couldn't decode step board image: {ex.Message}");
            return null;
        }
    }

    private async Task OpenAsync(LearnStep step)
    {
        var host = this.FindAncestorOfType<RootView>()?.SheetLayer;
        if (isOpen || host is null) return;
        isOpen = true;
        try
        {
            var topSize = TopLevel.GetTopLevel(this)?.Bounds.Size ?? new Size(1280, 820);
            var dialog = new SheetDialog(host);
            var sheet = new StepBoardSheet(step, mistakes, dialog.Hide, topSize);
            dialog.Present(sheet);
            closeOpen = _ => dialog.Hide();
            await dialog.ShowAsync();
        }
        catch (Exception ex)
        {
            Log.Error($"Opening step board sheet failed: {ex.Message}");
        }
        finally
        {
            closeOpen = null;
            isOpen = false;
        }
    }
}

public static class LearnStepExtensions
{
    extension(LearnStep step)
    {
        public bool HasPicture => step.Board is LearnStep.BoardType.Picture;
    }
}

internal sealed class StepThumbnail : UserControl
{
    private readonly LearnStep step;
    private readonly Border frame;
    private readonly Image? imageView;
    private Bitmap? ownedBitmap;

    public static string Spoken(LearnStep step)
    {
        var words = $"{step.Title}, {Format.Clock(step.Start)} to {Format.Clock(step.End)}";
        switch (step.Board)
        {
            case LearnStep.BoardType.None: words += ", nothing drawn yet"; break;
            case LearnStep.BoardType.Cleared: words += ", the board was cleared"; break;
            case LearnStep.BoardType.Picture { Unchanged: true }: words += ", the board didn't change"; break;
        }
        if (step.Pins.Count > 0) words += ", wrong turn " + string.Join(" and ", step.Pins.Select(p => p.Number));
        return words;
    }

    public StepThumbnail(LearnStep step, Bitmap? externalImage)
    {
        this.step = step;
        Focusable = false;
        var overlay = new Grid { Height = 112 };
        if (externalImage is not null)
        {
            overlay.Children.Add(Picture(new Image { Source = externalImage, Stretch = Stretch.Uniform }));
        }
        else if (step.Board is LearnStep.BoardType.Picture picture)
        {
            ownedBitmap = LearnStepBoards.Decode(picture.Png);
            if (ownedBitmap is not null)
            {
                imageView = new Image { Source = ownedBitmap, Stretch = Stretch.Uniform };
                overlay.Children.Add(Picture(imageView));
                AttachedToVisualTree += (_, _) =>
                {
                    if (ownedBitmap is null && imageView is not null)
                    {
                        ownedBitmap = LearnStepBoards.Decode(picture.Png);
                        imageView.Source = ownedBitmap;
                    }
                };
                DetachedFromVisualTree += (_, _) =>
                {
                    if (imageView is not null) imageView.Source = null;
                    ownedBitmap?.Dispose();
                    ownedBitmap = null;
                };
            }
            else
            {
                overlay.Children.Add(Empty("No picture"));
            }
        }
        else
        {
            overlay.Children.Add(Empty("No picture"));
        }
        if (step.Pins.Count > 0)
        {
            var pins = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 3,
                Margin = new Thickness(6),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
            };
            foreach (var pin in step.Pins) pins.Children.Add(PinNumber.Make(pin.Number, picked: true, labelled: false));
            overlay.Children.Add(pins);
        }
        frame = new Border
        {
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            BorderBrush = Palette.Line,
            ClipToBounds = true,
            Child = overlay,
        };
        var caption = Ui.Text(Caption, 11.5, Palette.Label3);
        caption.MaxLines = 1;
        caption.TextTrimming = TextTrimming.CharacterEllipsis;
        Content = Ui.Column(8, frame, Ui.Column(2, Ui.Text(step.Title, 12.5, Palette.Label, FontWeight.SemiBold), caption));
        Hover.Track(this, (hovering, _) => frame.BorderBrush = hovering && step.HasPicture ? Palette.Line2 : Palette.Line);
    }

    private string Caption
    {
        get
        {
            var time = $"{Format.Clock(step.Start)}–{Format.Clock(step.End)}";
            return step.Board is LearnStep.BoardType.Picture { Unchanged: true } ? $"{time} · unchanged" : time;
        }
    }

    private static Control Picture(Image image) => new Border
    {
        Background = Brushes.White,
        Padding = new Thickness(8),
        CornerRadius = new CornerRadius(7),
        Child = image,
    };

    private static Control Empty(string words)
    {
        var text = Ui.Text(words, 11.5, Palette.Label3);
        text.HorizontalAlignment = HorizontalAlignment.Center;
        text.VerticalAlignment = VerticalAlignment.Center;
        return new Border { Background = Palette.Sunken, CornerRadius = new CornerRadius(7), Child = text };
    }
}

internal sealed class StepBoardSheet : UserControl, ISheetView
{
    private readonly Action close;

    public StepBoardSheet(LearnStep step, List<LearnSummary.MistakeType> mistakes, Action close, Size window)
    {
        this.close = close;
        var title = Ui.Text(step.Title, 17, Palette.Label, FontWeight.SemiBold);
        title.TextWrapping = TextWrapping.Wrap;
        var time = Ui.Text($"{Format.Clock(step.Start)}–{Format.Clock(step.End)}", 12, Palette.Label3, mono: true);
        time.VerticalAlignment = VerticalAlignment.Center;
        title.VerticalAlignment = VerticalAlignment.Center;
        var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
        done.Click += (_, _) => close();
        done.VerticalAlignment = VerticalAlignment.Center;
        var header = new Grid { ColumnSpacing = 10 };
        header.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        header.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        header.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        header.Children.Add(title);
        Grid.SetColumn(time, 1);
        header.Children.Add(time);
        Grid.SetColumn(done, 2);
        header.Children.Add(done);

        var column = Ui.Column(16, header);
        if (step.Board is LearnStep.BoardType.Picture picture)
        {
            if (picture.Unchanged)
                column.Children.Add(SummaryText.Wrapped("Nothing was drawn in this step; the board is as the step before left it.", 12.5, Palette.Label2, selectable: false));
            column.Children.Add(new BoardPicture(picture.Png, $"The board as {step.Title} ended"));
        }
        foreach (var pin in step.Pins)
        {
            LearnSummary.MistakeType? mistake = null;
            if (pin.Id.StartsWith("mistake-", StringComparison.Ordinal) && int.TryParse(pin.Id["mistake-".Length..], out var index) && index >= 0 && index < mistakes.Count)
                mistake = mistakes[index];
            var words = Ui.Column(3, SummaryText.Wrapped(mistake?.Mistake ?? pin.Text, 13.5, Palette.Label, FontWeight.SemiBold));
            if (mistake?.Lesson is { Length: > 0 } lesson) words.Children.Add(SummaryText.Wrapped(lesson, 13, Palette.Label2, lineSpacing: 3));
            var number = PinNumber.Make(pin.Number);
            number.VerticalAlignment = VerticalAlignment.Top;
            number.Margin = new Thickness(0, 1, 0, 0);
            var row = new Grid { ColumnSpacing = 10 };
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.Children.Add(number);
            Grid.SetColumn(words, 1);
            row.Children.Add(words);
            column.Children.Add(row);
        }
        var scroller = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = column,
            MaxHeight = Math.Max(300, window.Height - 120),
        };
        Content = new Border { Padding = new Thickness(24), Background = Palette.Panel, Child = scroller };
        MinWidth = 560;
        MaxWidth = 880;
        Width = Math.Clamp(window.Width - 80, 560, 880);
    }

    public void Cancel() => close();
    public void Confirm() => close();
    public void Opened() { }
}

internal static class PinNumber
{
    public static Control Make(int number, bool picked = false, bool labelled = true)
    {
        var text = Ui.Text(number.ToString(), 10.5, picked ? Palette.OnAccent : Palette.AccentText, FontWeight.Bold);
        text.HorizontalAlignment = HorizontalAlignment.Center;
        text.VerticalAlignment = VerticalAlignment.Center;
        var circle = new Border
        {
            Width = 18,
            Height = 18,
            CornerRadius = new CornerRadius(9),
            Background = picked ? Palette.AccentColor : Palette.AccentTint,
            Child = text,
            VerticalAlignment = VerticalAlignment.Center,
        };
        if (labelled) AutomationProperties.SetName(circle, $"Wrong turn {number}");
        return circle;
    }
}

/// Text cut to a few lines, with More to read the rest in place. Text that fits is shown whole, with no button.
public sealed class FoldedText : UserControl
{
    public static string Opening(string text)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", words.Take(5)) + (words.Length > 5 ? "…" : "");
    }

    private readonly string text;
    private readonly int lines;
    private readonly TextBlock body;
    private readonly PlainButton toggle;
    private readonly TextBlock toggleWords;
    private bool open, cut;

    public FoldedText(string text, int lines = 2, double size = 13.5)
    {
        this.text = text;
        this.lines = lines;
        Focusable = false;
        body = SummaryText.Wrapped(text, size, Palette.Label2, lineSpacing: size >= 14 ? 6 : 4);
        body.TextTrimming = TextTrimming.CharacterEllipsis;
        body.MaxLines = lines;
        body.SizeChanged += (_, e) =>
        {
            if (open || e.NewSize.Width <= 0) return;
            using var full = new TextLayout(
                text,
                new Typeface(body.FontFamily, body.FontStyle, body.FontWeight),
                body.FontSize,
                body.Foreground,
                TextAlignment.Left,
                TextWrapping.Wrap,
                maxWidth: e.NewSize.Width,
                lineHeight: body.LineHeight);
            var trimmed = full.TextLines.Count > lines;
            if (trimmed == cut) return;
            cut = trimmed;
            Sync();
        };
        toggleWords = Ui.Text("More", 12, Palette.AccentText, FontWeight.Medium);
        toggle = new PlainButton
        {
            Content = toggleWords,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            IsVisible = false,
        };
        toggle.Click += (_, _) =>
        {
            open = !open;
            body.MaxLines = open ? 0 : lines;
            Sync();
        };
        Hover.Track(toggle, (hovering, pressed) => toggleWords.Opacity = pressed ? 0.6 : hovering ? 0.85 : 1);
        Content = Ui.Column(4, body, toggle);
    }

    private void Sync()
    {
        toggle.IsVisible = cut || open;
        toggleWords.Text = open ? "Less" : "More";
        AutomationProperties.SetName(toggle, $"{(open ? "Less" : "More")} of “{Opening(text)}”");
    }
}

/// Below the pictures: how it works, the wrong turns with their numbers on the timeline, and the solution behind a disclosure.
public sealed class LearnSummaryBlocks : UserControl
{
    private readonly LearnSummary summary;
    private readonly ReportActions actions;
    private readonly List<SessionTimeline.Pin> pins;
    private readonly Action<double> jump;
    private readonly StackPanel main;

    private const double SideMinimum = 292;
    private const double Gap = 48;
    private bool HasSide => summary.Connections.Count > 0 || summary.NextSteps.Count > 3;

    public LearnSummaryBlocks(LearnSummary summary, ReportActions actions, List<SessionTimeline.Pin> pins, Action<double> jump)
    {
        this.summary = summary;
        this.actions = actions;
        this.pins = pins;
        this.jump = jump;
        Focusable = false;
        main = Ui.Column(34);
        main.HorizontalAlignment = HorizontalAlignment.Left;
        main.VerticalAlignment = VerticalAlignment.Top;
        if (summary.HowItWorks.Length > 0)
            main.Children.Add(Ui.Column(10, new SectionLabel("How it works"), new FoldedText(summary.HowItWorks, 2, 14)));
        if (summary.Covered is { Count: > 0 } covered) main.Children.Add(new CoveredList(covered));
        if (summary.Questions is { Count: > 0 } questions) main.Children.Add(new QuestionList(questions, jump));
        main.Children.Add(new MistakeList(summary.Mistakes, pins, jump));
        if (summary.SolutionCode is { } code) main.Children.Add(Solution(code));

        var grid = new Grid { ColumnSpacing = Gap, Margin = new Thickness(0, 34, 0, 0) };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.Children.Add(main);
        if (HasSide)
        {
            var masonry = new PageMasonry(SideMinimum, 34) { VerticalAlignment = VerticalAlignment.Top };
            if (summary.NextSteps.Count > 3) masonry.Children.Add(new MoreNextSteps(summary.NextSteps.Skip(3).ToList(), actions));
            if (summary.Connections.Count > 0) masonry.Children.Add(Connections());
            Grid.SetColumn(masonry, 1);
            grid.Children.Add(masonry);
        }
        else
        {
            grid.ColumnSpacing = 0;
        }
        Content = grid;
        SizeChanged += (_, e) => Fit(e.NewSize.Width);
        main.MaxWidth = Metrics.ReadingWidth;
    }

    private void Fit(double width)
    {
        main.Width = HasSide ? Math.Min(Metrics.ReadingWidth, Math.Max(0, width - Gap - SideMinimum)) : Math.Min(Metrics.ReadingWidth, width);
    }

    private Control Connections()
    {
        var column = Ui.Column(12, new SectionLabel("Connects to"));
        foreach (var connection in summary.Connections)
        {
            var icon = Ui.Image("point.3.connected.trianglepath.dotted", 11, Palette.Label3);
            icon.VerticalAlignment = VerticalAlignment.Top;
            icon.Margin = new Thickness(0, 3, 0, 0);
            var row = new Grid { ColumnSpacing = 10 };
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.Children.Add(icon);
            var text = SummaryText.Wrapped(connection, 13, Palette.Label, lineSpacing: 4);
            Grid.SetColumn(text, 1);
            row.Children.Add(text);
            column.Children.Add(row);
        }
        return column;
    }

    private static Control Solution(string code)
    {
        var (chevron, rotation) = ReportText.Chevron(10, Palette.Label, FontWeight.SemiBold);
        var words = Ui.Text("The solution, to revise from", 14, Palette.Label, FontWeight.SemiBold);
        var button = new PlainButton { Content = Ui.Row(8, chevron, words), HorizontalAlignment = HorizontalAlignment.Left, HorizontalContentAlignment = HorizontalAlignment.Left };
        var block = new CodeBlock(code) { IsVisible = false };
        button.Click += (_, _) =>
        {
            var shown = !block.IsVisible;
            block.IsVisible = shown;
            rotation.Angle = shown ? 90 : 0;
        };
        return Ui.Column(12, button, block);
    }
}

internal sealed class KeyInsightCard : UserControl
{
    private readonly LinearGradientBrush rule = new()
    {
        StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new GradientStop(Colors.Transparent, 0), new GradientStop(Colors.Transparent, 1) },
    };

    public KeyInsightCard(string text)
    {
        Focusable = false;
        Tint();
        var capsule = new Border { Width = 3, CornerRadius = new CornerRadius(1.5), Background = rule };
        var words = SummaryText.Wrapped(text, 17, Palette.Label, FontWeight.Medium, 7);
        words.LetterSpacing = -0.2;
        var column = Ui.Column(8, new SectionLabel("Key insight", Palette.AccentText), words);
        var grid = new Grid { ColumnSpacing = 16, Margin = new Thickness(18) };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.Children.Add(capsule);
        Grid.SetColumn(column, 1);
        grid.Children.Add(column);
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Content = new Border
        {
            CornerRadius = new CornerRadius(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = grid,
        };
        AttachedToVisualTree += (_, _) => { Palette.Changed -= Tint; Palette.Changed += Tint; Tint(); };
        DetachedFromVisualTree += (_, _) => Palette.Changed -= Tint;
    }

    private void Tint()
    {
        rule.GradientStops[0].Color = Palette.AccentColor.Color;
        rule.GradientStops[1].Color = Palette.Accent2.Color;
    }
}

internal sealed class CoveredList : UserControl
{
    public CoveredList(List<string> covered)
    {
        Focusable = false;
        var column = Ui.Column(10, new SectionLabel("What the lesson covered"));
        for (var index = 0; index < covered.Count; index++)
        {
            var number = Ui.Text($"{index + 1}", 11.5, Palette.Label3, FontWeight.SemiBold, mono: true);
            number.Width = 18;
            number.TextAlignment = TextAlignment.Right;
            number.VerticalAlignment = VerticalAlignment.Top;
            number.Margin = new Thickness(0, 1, 0, 0);
            var line = SummaryText.Wrapped(covered[index], 13.5, Palette.Label, lineSpacing: 4);
            var row = new Grid { ColumnSpacing = 10 };
            row.ColumnDefinitions.Add(new ColumnDefinition(18, GridUnitType.Pixel));
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.Children.Add(number);
            Grid.SetColumn(line, 1);
            row.Children.Add(line);
            column.Children.Add(row);
        }
        Content = column;
    }
}

internal sealed class QuestionList : UserControl
{
    public QuestionList(List<LearnSummary.QuestionType> questions, Action<double> jump)
    {
        Focusable = false;
        var column = Ui.Column(0, new SectionLabel("Your questions") { Margin = new Thickness(0, 0, 0, 8) });
        for (var index = 0; index < questions.Count; index++)
        {
            var question = questions[index];
            var title = SummaryText.Wrapped(question.Question, 14, Palette.Label, FontWeight.SemiBold);
            var head = new Grid { ColumnSpacing = 8 };
            head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            head.Children.Add(title);
            if (question.Minute is { } minute)
            {
                var clock = Ui.Text(Format.Clock(minute * 60), 11.5, Palette.AccentText, FontWeight.SemiBold, mono: true);
                clock.VerticalAlignment = VerticalAlignment.Center;
                var chip = new Border
                {
                    Height = 20,
                    Padding = new Thickness(6, 0, 6, 0),
                    CornerRadius = new CornerRadius(5),
                    Background = Palette.AccentTint,
                    Child = clock,
                    VerticalAlignment = VerticalAlignment.Top,
                };
                var button = new PlainButton { Content = chip, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top };
                button.Help("Show this moment in the transcript");
                AutomationProperties.SetName(button, $"Show {Format.Clock(minute * 60)} in the transcript");
                var captured = minute;
                button.Click += (_, _) => jump(captured);
                Grid.SetColumn(button, 1);
                head.Children.Add(button);
            }
            var body = Ui.Column(5, head);
            if (question.Answer.Length > 0) body.Children.Add(new FoldedText(question.Answer, 2, 13.5));
            body.Margin = new Thickness(0, 12, 0, 12);
            column.Children.Add(body);
            if (index < questions.Count - 1) column.Children.Add(Hairline.Make());
        }
        Content = column;
    }
}

internal sealed class MistakeList : UserControl
{
    public MistakeList(List<LearnSummary.MistakeType> mistakes, List<SessionTimeline.Pin> pins, Action<double> jump)
    {
        Focusable = false;
        var column = Ui.Column(0);
        column.Children.Add(new SectionLabel("Along the way") { Margin = new Thickness(0, 0, 0, 8) });
        if (mistakes.Count == 0) column.Children.Add(Ui.Text("No wrong turns worth noting.", 13, Palette.Label3));
        for (var index = 0; index < mistakes.Count; index++)
        {
            var mistake = mistakes[index];
            var number = new Grid { Width = 18, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 0, 0) };
            if (pins.FirstOrDefault(p => p.Id == LearnStep.PinID(index)) is { } pin) number.Children.Add(PinNumber.Make(pin.Number));

            var title = SummaryText.Wrapped(mistake.Mistake, 14, Palette.Label, FontWeight.SemiBold);
            var head = new Grid { ColumnSpacing = 8 };
            head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            head.Children.Add(title);
            if (mistake.Minute is { } minute)
            {
                var clock = Ui.Text(Format.Clock(minute * 60), 11.5, Palette.AccentText, FontWeight.SemiBold, mono: true);
                clock.VerticalAlignment = VerticalAlignment.Center;
                var chip = new Border
                {
                    Height = 20,
                    Padding = new Thickness(6, 0, 6, 0),
                    CornerRadius = new CornerRadius(5),
                    Background = Palette.AccentTint,
                    Child = clock,
                    VerticalAlignment = VerticalAlignment.Top,
                };
                var button = new PlainButton { Content = chip, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top };
                button.Help("Show this moment in the transcript");
                AutomationProperties.SetName(button, $"Show {Format.Clock(minute * 60)} in the transcript");
                var captured = minute;
                button.Click += (_, _) => jump(captured);
                Grid.SetColumn(button, 1);
                head.Children.Add(button);
            }
            var body = Ui.Column(5, head);
            if (mistake.Lesson.Length > 0) body.Children.Add(new FoldedText(mistake.Lesson, 2, 13.5));

            var row = new Grid { ColumnSpacing = 10, Margin = new Thickness(0, 12, 0, 12) };
            row.ColumnDefinitions.Add(new ColumnDefinition(18, GridUnitType.Pixel));
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.Children.Add(number);
            Grid.SetColumn(body, 1);
            row.Children.Add(body);
            column.Children.Add(row);
            if (index < mistakes.Count - 1) column.Children.Add(Hairline.Make());
        }
        Content = column;
    }
}

internal sealed class MoreNextSteps : UserControl
{
    public MoreNextSteps(List<LearnSummary.NextStep> steps, ReportActions actions)
    {
        Focusable = false;
        var column = Ui.Column(0, new SectionLabel("Also next") { Margin = new Thickness(0, 0, 0, 10) });
        for (var index = 0; index < steps.Count; index++)
        {
            var step = steps[index];
            var head = Ui.Row(7, Ui.Image(NextStepWords.Symbol(step.Kind), 11, Palette.Label2), Ui.Text(NextStepWords.Eyebrow(step), 12.5, Palette.Label, FontWeight.SemiBold));
            var item = Ui.Column(6, head, SummaryText.Wrapped(step.Text, 13, Palette.Label2, lineSpacing: 4));
            if (NextStepButton.Make(step, actions) is { } button) item.Children.Add(button);
            item.Margin = new Thickness(0, 12, 0, 12);
            column.Children.Add(item);
            if (index < steps.Count - 1) column.Children.Add(Hairline.Make());
        }
        Content = column;
    }
}

/// How a next step is named: "Practice it · tomorrow".
public static class NextStepWords
{
    public static string Eyebrow(LearnSummary.NextStep step) =>
        string.Join(" · ", new[] { Title(step.Kind), step.InDays is { } days ? When(days) : null }.OfType<string>());

    public static string Symbol(LearnSummary.NextStep.KindType kind) => kind switch
    {
        LearnSummary.NextStep.KindType.Practise => SessionKindTiles.Symbol(SessionKind.Practice),
        LearnSummary.NextStep.KindType.Interview => SessionKindTiles.Symbol(SessionKind.Interview),
        LearnSummary.NextStep.KindType.Variant => "arrow.triangle.branch",
        _ => "square.on.square",
    };

    public static string Title(LearnSummary.NextStep.KindType kind) => kind switch
    {
        LearnSummary.NextStep.KindType.Practise => "Practice it",
        LearnSummary.NextStep.KindType.Interview => "Interview on it",
        LearnSummary.NextStep.KindType.Variant => "A variant",
        _ => "A related problem",
    };

    public static string When(int days) => days switch
    {
        < 1 => "today",
        1 => "tomorrow",
        _ => $"in {days} days",
    };
}

/// No summary yet: the end screen's Write-or-Skip question when Ask is waiting on it, else why, and Write summary when inputs exist.
public sealed class MissingSummary : UserControl
{
    private readonly ReportDocument document;
    private readonly ReportActions actions;

    public MissingSummary(ReportDocument document, ReportActions actions)
    {
        this.document = document;
        this.actions = actions;
        Focusable = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        if (actions.FailureCard is { } failure && document.CanWriteReport) { Content = failure; return; }
        if (actions.ChoiceCard is { } choice && document.CanWriteReport) { Content = choice; return; }

        var reason = SummaryText.Wrapped(Reason, 14, Palette.Label2);
        reason.MaxWidth = 620;
        reason.HorizontalAlignment = HorizontalAlignment.Left;
        var title = Ui.Text("No summary yet", 26, Palette.Label, FontWeight.Bold);
        var column = Ui.Column(10, new SectionLabel("Summary"), title, reason);
        if (actions.WriteReport is { } write && document.CanWriteReport)
        {
            var button = new OpenGrindButton(
                OpenGrindButton.Words(actions.IsWritingReport ? "Writing…" : actions.Estimate?.ButtonTitle("Write summary") ?? "Write summary", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Large),
                OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Large) { IsEnabled = !actions.IsWritingReport };
            button.Click += (_, _) => _ = RunWriteAsync(write);
            var row = Ui.Row(10, button);
            if (actions.IsWritingReport) row.Children.Add(Ui.Spinner(16));
            row.Margin = new Thickness(0, 6, 0, 0);
            column.Children.Add(row);
            if (actions.Estimate is { } estimate) column.Children.Add(new ReportEstimateLine(estimate));
        }
        if (actions.WriteProblem is { } problem) column.Children.Add(SummaryText.Wrapped(problem, 12.5, Palette.Negative));
        Content = column;
    }

    private static async Task RunWriteAsync(Func<Task> write)
    {
        try { await write(); }
        catch (Exception ex) { Log.Error($"WriteSummary failed: {ex.Message}"); }
    }

    private string Reason
    {
        get
        {
            if (actions.MissingReason is { } reason) return reason;
            if (document.Outcome?.ReportError is { } error) return error.Replace("report", "summary").Replace("Report", "Summary");
            if (document.Outcome is null)
            {
                return document.CanWriteReport
                    ? "The app quit before the summary was written. Everything it needs was saved."
                    : "The session was interrupted before it was saved, so there's nothing to write a summary from.";
            }
            return "The summary was skipped when the session ended. Everything it needs was saved.";
        }
    }
}
