// Ported in part: the question's foot has no Ask Sam (`ChapterShowSolutionFooter` has no help yet).
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Dossier;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// System design practice: the question on the left and the whiteboard on the right. The solution is closed until the person opens it. There
/// is no score, no timer, no editor and no model; the room is the Board and something to read.
public sealed partial class SystemDesignScreen : UserControl
{
    private const string QuestionWidthKey = "systemDesign.questionWidth";
    private const string ReaderWidthKey = "systemDesign.readerWidth";
    private const string ShowsBoardKey = "systemDesign.showsBoard";
    private const double QuestionWidthDefault = 500;
    private const double ReaderWidthDefault = 760;
    private const double LeftMin = 380;
    private const double BoardMin = 420;

    private readonly SystemDesignPractice model;
    private readonly AppModel app;
    private readonly ContentPresenter topRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid columns = new();
    private readonly ColumnDefinition leftColumn = new();
    private readonly ColumnDefinition handleColumn = new() { Width = new GridLength(Metrics.Gutter) };
    private readonly ColumnHandle handle = new("Drag to resize · double-click to reset");
    private readonly Border boardPanel;
    private readonly ContentPresenter glow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter finishLayer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly BoardWebView boardView;
    private double? liveWidth;
    private double? dragStart;
    private bool showsBoard;

    public SystemDesignScreen(SystemDesignPractice model, AppModel app)
    {
        this.model = model;
        this.app = app;
        showsBoard = app.Defaults.Get(ShowsBoardKey) != "false";
        columns.ColumnDefinitions.Add(leftColumn);
        columns.ColumnDefinitions.Add(handleColumn);
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        columns.Margin = new Thickness(Metrics.Gutter, 0, Metrics.Gutter, Metrics.Gutter);
        var left = PanelLook.Panel(new SystemDesignLeftPanel(model, app));
        left.Padding = new Thickness(1);
        columns.Children.Add(left);
        Grid.SetColumn(handle, 1);
        columns.Children.Add(handle);
        boardView = new BoardWebView(model.Board) { SaveProblem = model.SaveProblem };
        boardPanel = PanelLook.Panel(boardView);
        boardPanel.Padding = new Thickness(1);
        Grid.SetColumn(boardPanel, 2);
        columns.Children.Add(boardPanel);
        Grid.SetColumn(finishLayer, 2);
        columns.Children.Add(finishLayer);
        handle.Changed += translation =>
        {
            var (width, room) = Widths();
            var start = dragStart ?? width;
            dragStart = start;
            liveWidth = Math.Min(Math.Max(start + translation, LeftMin), room);
            Lay();
        };
        handle.Ended += () =>
        {
            if (liveWidth is { } live) Store(model.SolutionOpen ? ReaderWidthKey : QuestionWidthKey, live);
            liveWidth = null;
            dragStart = null;
            Lay();
        };
        handle.Reset += () =>
        {
            if (model.SolutionOpen) Store(ReaderWidthKey, ReaderWidthDefault); else Store(QuestionWidthKey, QuestionWidthDefault);
            Lay();
        };
        var root = new Grid { Background = Palette.Base };
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(Metrics.ToolbarHeight) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.Children.Add(glow);
        root.Children.Add(topRow);
        Grid.SetRow(columns, 1);
        root.Children.Add(columns);
        Grid.SetRowSpan(over, 2);
        root.Children.Add(over);
        Content = root;
        IsTabStop = false;
        DrawTopRow();
        DrawFinish();
        columns.SizeChanged += (_, _) => Lay();
        model.PropertyChanged += Changed;
        app.PropertyChanged += AppChanged;
        Palette.Changed += AppearanceChanged;
        // The pen is under the first key as the room opens.
        Loaded += (_, _) => _ = model.Board.FocusWhenReady();
        ZoomKeys();
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
            Palette.Changed -= AppearanceChanged;
        };
    }

    /// Ctrl+plus, Ctrl+minus and Ctrl+0 zoom the board, the keys the solution's figure uses, whichever part of the room has the keyboard. With the
    /// board holding the keyboard the page answers them itself and these do nothing (`ZoomKey`).
    private void ZoomKeys()
    {
        void Key(VirtualKey key, BoardZoom zoom)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = VirtualKeyModifiers.Control };
            accelerator.Invoked += (_, args) =>
            {
                if (!BoardShown || model.Expanded is not null) return;
                model.Board.ZoomKey(zoom);
                args.Handled = true;
            };
            KeyboardAccelerators.Add(accelerator);
        }
        Key((VirtualKey)187, BoardZoom.ZoomIn);
        Key((VirtualKey)189, BoardZoom.ZoomOut);
        Key(VirtualKey.Number0, BoardZoom.Reset);
        // Ctrl+. is Finish practice, and Ctrl+Right the card's next question while it is up (the Mac's Interview and Go menus).
        var finish = new KeyboardAccelerator { Key = (VirtualKey)190, Modifiers = VirtualKeyModifiers.Control };
        finish.Invoked += (sender, args) =>
        {
            if (model.Finished is not null || model.Question is null) return;
            _ = app.FinishSystemDesign();
            args.Handled = true;
        };
        KeyboardAccelerators.Add(finish);
        var next = new KeyboardAccelerator { Key = VirtualKey.Right, Modifiers = VirtualKeyModifiers.Control };
        next.Invoked += (_, args) =>
        {
            if (!model.FinishCardUp || app.DesignCard(model)?.Next is null) return;
            app.DesignGoNext();
            args.Handled = true;
        };
        KeyboardAccelerators.Add(next);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(SystemDesignPractice.SolutionOpen):
                DrawTopRow();
                Lay();
                break;
            case nameof(SystemDesignPractice.Content):
                DrawTopRow();
                break;
            case nameof(SystemDesignPractice.Finished):
                DrawTopRow();
                DrawFinish();
                break;
            case nameof(SystemDesignPractice.ShowsFinish):
            case nameof(SystemDesignPractice.FinishPicture):
                DrawTopRow();
                DrawFinish();
                Lay();
                break;
            case nameof(SystemDesignPractice.SaveProblem):
                boardView.SaveProblem = model.SaveProblem;
                break;
            case nameof(SystemDesignPractice.Expanded):
                over.Content = model.Expanded is { } figure ? new ExpandedFigureView(figure, () => model.Expanded = null) : null;
                // A web view would draw over the modal.
                Lay();
                break;
        }
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.RoomLeave) or nameof(AppModel.HelpStart)) DrawTopRow();
    }

    private void AppearanceChanged() => model.Board.Apply(Palette.IsDark);

    private void Store(string key, double width)
    {
        app.Defaults.Set(key, width.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private double Stored(string key, double fallback) =>
        double.TryParse(app.Defaults.Get(key), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var w) ? w : fallback;

    /// The Board can step aside to read; it stays loaded, so the drawing and its undo history are there when it comes back.
    /// The finished card sits in the board's column, so the column comes back while the card is up, even with the board stepped aside.
    private bool BoardShown => showsBoard || !model.SolutionOpen || model.ShowsFinish;

    private (double Width, double Room) Widths()
    {
        var total = columns.ActualWidth;
        var room = Math.Max(LeftMin, total - Metrics.Gutter - BoardMin);
        var stored = liveWidth ?? (model.SolutionOpen ? Stored(ReaderWidthKey, ReaderWidthDefault) : Stored(QuestionWidthKey, QuestionWidthDefault));
        return (BoardShown ? Math.Min(Math.Max(stored, LeftMin), room) : total, room);
    }

    private void Lay()
    {
        if (columns.ActualWidth <= 0) return;
        var shown = BoardShown;
        leftColumn.Width = new GridLength(Widths().Width);
        handleColumn.Width = new GridLength(shown ? Metrics.Gutter : 0);
        handle.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
        // A web view would draw over the modal, and over the finished card, so it is taken off, not faded: the card shows the drawing as a
        // faded picture instead.
        boardPanel.Visibility = shown && model.Expanded is null && !model.ShowsFinish ? Visibility.Visible : Visibility.Collapsed;
        finishLayer.Visibility = shown && model.ShowsFinish ? Visibility.Visible : Visibility.Collapsed;
        boardPanel.IsHitTestVisible = shown;
        if (boardPanel.Visibility == Visibility.Visible) model.Board.EnsureStarted();
    }

    /// Finish practice's card over the faded drawing. A click around it puts it away and the board comes back; Finished brings it again.
    private void DrawFinish()
    {
        var card = model.ShowsFinish ? app.DesignCard(model) : null;
        glow.Content = card is not null ? new SolveGlow(Motion.Enabled && !model.FinishDrawn) : null;
        if (card is null)
        {
            finishLayer.Content = null;
            return;
        }
        var animates = Motion.Enabled && !model.FinishDrawn;
        var layer = new Grid { Background = Palette.Panel, CornerRadius = new CornerRadius(Metrics.PanelRadius) };
        if (model.FinishPicture is { } picture)
        {
            layer.Children.Add(new Image
            {
                Source = LearnStepBoards.Decode(picture.Png), Stretch = Microsoft.UI.Xaml.Media.Stretch.Uniform, Margin = new Thickness(40), Opacity = 0.3,
            });
        }
        var catcher = new Border { Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        catcher.Tapped += (_, _) => model.ShowsFinish = false;
        layer.Children.Add(catcher);
        var content = Ui.Column(14, new SolveHeadline(card.Headline, null, animates),
            new SolveCardView(card, animates, false, app.DesignGoNext, model.Compare, app.DesignCardQuiet));
        var box = new Border
        {
            Child = content, Padding = new Thickness(20, 18, 20, 18), MaxWidth = 600, Margin = new Thickness(32, 110, 32, 0),
            VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Stretch,
            Background = Palette.Panel, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
            Shadow = new Microsoft.UI.Xaml.Media.ThemeShadow(), Translation = new System.Numerics.Vector3(0, 0, 24),
        };
        layer.Children.Add(box);
        finishLayer.Content = layer;
        model.FinishDrawn = true;
    }

    /// Back, then the room's own controls on the right, Finish practice last. Nothing here is graded or saved to History, and the drawing is
    /// kept as it is drawn: Finish shows what this visit did, and then it is a quiet Finished.
    private void DrawTopRow()
    {
        var symbol = Ui.Image(SessionKindTiles.Symbol(SessionKind.Practice), 11.5, Palette.Label2);
        symbol.FontWeight = FontWeights.Medium;
        var kind = Ui.Text(SessionKindTiles.Title(SessionKind.Practice), 12, Palette.Label2, FontWeights.SemiBold);
        var quiet = Ui.Text("nothing is graded", 12, Palette.Label3);
        kind.VerticalAlignment = quiet.VerticalAlignment = VerticalAlignment.Center;
        var pill = new Border
        {
            Height = 30, Padding = new Thickness(12, 0, 12, 0), CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = Ui.Row(7, symbol, kind, quiet),
            // Words only: a press on it goes to the title bar behind.
            IsHitTestVisible = false,
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(pill, "Practice, nothing is graded");
        var trailing = Ui.Row(8, new QuestionFlagButton(app, QuestionFlagSubject.Of(model.Listing)));
        if (model.SolutionOpen)
        {
            var board = new OpenGrindButton(OpenGrindButton.Words(showsBoard ? "Hide board" : "Show board", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            board.Click += (_, _) =>
            {
                showsBoard = !showsBoard;
                app.Defaults.Set(ShowsBoardKey, showsBoard ? "true" : "false");
                if (!app.Options.IsTour) app.Defaults.Save();
                DrawTopRow();
                Lay();
            };
            TopRow.Register(board);
            trailing.Children.Add(board);
        }
        if (model.Listing.HasRooms)
        {
            // The board is this screen's work, so neither way out of it is the filled button.
            var learn = SessionKindButton.Make(SessionKind.Learn, () => app.StartSystemDesignSession(model.Listing.Id, SessionKind.Learn), size: OpenGrindButton.Size.Small);
            learn.Help("Learn it with a mentor, at the board");
            var interview = SessionKindButton.Make(SessionKind.Interview, () => app.StartSystemDesignSession(model.Listing.Id, SessionKind.Interview), size: OpenGrindButton.Size.Small);
            interview.Help("A mock interview on it");
            foreach (var button in new[] { learn, interview })
            {
                button.VerticalAlignment = VerticalAlignment.Center;
                TopRow.Register(button);
                trailing.Children.Add(button);
            }
        }
        trailing.Children.Add(FinishButton());
        foreach (var child in trailing.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        topRow.Content = new RoomTopRow(new RoomBackLink(app), pill, trailing, leadingToggle: false);
    }

    private OpenGrindButton FinishButton()
    {
        if (model.Finished is null)
        {
            var flag = Ui.Image("flag.checkered", 11.5, Palette.OnAccent);
            var label = Ui.Row(7, flag, OpenGrindButton.Words("Finish practice", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
                new KeyHint(KeyHint.Windows("⌘."), KeyHint.StyleKind.OnAccent));
            var finish = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { IsEnabled = model.Question is not null };
            finish.Click += async (_, _) => await app.FinishSystemDesign();
            finish.Help("See what this practice did. Your drawing is kept (Ctrl+.)");
            TopRow.Register(finish);
            return finish;
        }
        var check = Ui.Image("checkmark", 11, Palette.Positive);
        check.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text("Finished", 13, Palette.Positive, FontWeights.Medium);
        var finished = new OpenGrindButton(Ui.Row(6, check, words), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        finished.Click += async (_, _) =>
        {
            if (model.ShowsFinish) model.ShowsFinish = false; else await app.FinishSystemDesign();
        };
        finished.Help(model.ShowsFinish ? "Put the card away" : "Show what this practice did");
        TopRow.Register(finished);
        return finished;
    }
}

/// The left panel: the question, and the solution once it has been opened. Each is a page to read (`SystemDesignChapter`); the rest is how to
/// move between them.
public sealed partial class SystemDesignLeftPanel : UserControl
{
    private readonly SystemDesignPractice model;
    private readonly AppModel app;
    private object? drawnFor;

    public SystemDesignLeftPanel(SystemDesignPractice model, AppModel app)
    {
        this.model = model;
        this.app = app;
        IsTabStop = false;
        Draw();
        model.PropertyChanged += Changed;
        Unloaded += (_, _) => model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(SystemDesignPractice.Content) or nameof(SystemDesignPractice.SolutionOpen) or nameof(SystemDesignPractice.Page)) Draw();
    }

    private void Draw()
    {
        var key = (model.Content, model.SolutionOpen, model.Page);
        if (Equals(key, drawnFor)) return;
        drawnFor = key;
        Content = model.Content switch
        {
            SystemDesignPractice.ContentType.Failed failed => new EmptyNote("exclamationmark.triangle", "This question didn't open", failed.Message)
            {
                VerticalAlignment = VerticalAlignment.Center,
            },
            SystemDesignPractice.ContentType.Ready ready => Page(ready.Question),
            _ => new LoadingSkeleton(LoadingSkeleton.ShapeType.Page, inset: false) { Margin = new Thickness(22, 20, 22, 0) },
        };
    }

    private FrameworkElement Page(SystemDesignQuestion question)
    {
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        if (model.SolutionOpen && question.Chapter is { } chapter)
        {
            grid.Children.Add(Ui.Column(0, new ChapterTabs("Question", model.Page == SystemDesignPractice.PageType.Solution,
                reads => model.Page = reads ? SystemDesignPractice.PageType.Solution : SystemDesignPractice.PageType.Question,
                () =>
                {
                    model.SolutionOpen = false;
                    model.Page = SystemDesignPractice.PageType.Question;
                }), Hairline.Make()));
            FrameworkElement shown;
            if (model.Page == SystemDesignPractice.PageType.Solution)
            {
                var reader = new SolutionReader(chapter.ReaderSteps, model.Step, model.ShowsAllSteps,
                    step => model.Cached($"step-{step ?? 0}", () => SystemDesignChapter.SolutionPage(chapter, step)), figure => model.Expanded = figure);
                reader.PlaceChanged += (step, all) =>
                {
                    model.Step = step;
                    model.ShowsAllSteps = all;
                };
                shown = reader;
            }
            else
            {
                shown = QuestionPage(question);
            }
            Grid.SetRow(shown, 1);
            grid.Children.Add(shown);
            return grid;
        }
        var page = QuestionPage(question);
        Grid.SetRow(page, 1);
        grid.Children.Add(page);
        if (question.Chapter is not null)
        {
            var foot = new ChapterShowSolutionFooter("Draw it first, then compare.", () =>
            {
                model.SolutionOpen = true;
                model.Page = SystemDesignPractice.PageType.Solution;
                model.Step = 1;
            });
            Grid.SetRow(foot, 2);
            grid.Children.Add(foot);
        }
        return grid;
    }

    /// The same pieces as a DSA question's header: the difficulty pill, then tags, then the title.
    private FrameworkElement QuestionPage(SystemDesignQuestion question)
    {
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var tags = new HeaderTags(new DifficultyPill(question.Difficulty), new Tag(app.SystemDesign.ShownTrackName(question.Track)),
            new Tag(app.SystemDesign.CategoryName(model.Listing)));
        var title = new TextBlock { Text = question.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Display(title, 30, FontWeights.Bold);
        // On the statement's left edge and measure (its page is `bare`), so the header doesn't sit centred over left-set text.
        var head = Ui.Column(12, tags, title);
        head.Padding = new Thickness(Metrics.PageMargin, 26, Metrics.PageMargin, 0);
        head.MaxWidth = Metrics.ReadingWidth + 2 * Metrics.PageMargin;
        head.HorizontalAlignment = HorizontalAlignment.Left;
        grid.Children.Add(head);
        var page = new SystemDesignPageView(model.Cached("question", () => SystemDesignChapter.QuestionPage(question)), onExpand: figure => model.Expanded = figure);
        Grid.SetRow(page, 1);
        grid.Children.Add(page);
        return grid;
    }

    /// The pill and the two tags on one line when they fit; else the category goes under the other two (SwiftUI's `ViewThatFits`).
    private sealed partial class HeaderTags : Panel
    {
        private const double Gap = 8;
        private const double LineGap = 6;
        private bool wraps;

        public HeaderTags(params UIElement[] parts)
        {
            foreach (var part in parts) Children.Add(part);
        }

        protected override Windows.Foundation.Size MeasureOverride(Windows.Foundation.Size available)
        {
            double width = 0, height = 0;
            foreach (var child in Children)
            {
                child.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
                width += child.DesiredSize.Width;
                height = Math.Max(height, child.DesiredSize.Height);
            }
            width += Gap * (Children.Count - 1);
            wraps = width > available.Width && Children.Count > 2;
            if (!wraps) return new Windows.Foundation.Size(width, height);
            var last = Children[^1].DesiredSize;
            return new Windows.Foundation.Size(Math.Min(available.Width, width - last.Width - Gap), height + LineGap + last.Height);
        }

        protected override Windows.Foundation.Size ArrangeOverride(Windows.Foundation.Size final)
        {
            double x = 0, line = 0;
            for (var i = 0; i < Children.Count; i++)
            {
                var child = Children[i];
                var size = child.DesiredSize;
                if (wraps && i == Children.Count - 1)
                {
                    child.Arrange(new Windows.Foundation.Rect(0, line + LineGap, size.Width, size.Height));
                    continue;
                }
                child.Arrange(new Windows.Foundation.Rect(x, 0, size.Width, size.Height));
                x += size.Width + Gap;
                line = Math.Max(line, size.Height);
            }
            return final;
        }
    }
}
