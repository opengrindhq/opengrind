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

/// System design practice: the question on the left and the whiteboard on the right. The solution is closed until the person opens it, and
/// then reads across the whole room, with Back to the board. There is no score, no timer, no editor and no model; the room is the Board and
/// something to read.
public sealed partial class SystemDesignScreen : UserControl
{
    private const string QuestionWidthKey = "systemDesign.questionWidth";
    private const double QuestionWidthDefault = 500;
    private const double LeftMin = 380;
    private const double BoardMin = 420;

    private readonly SystemDesignPractice model;
    private readonly AppModel app;
    private readonly ContentPresenter topRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    /// The solution read across the whole window, over the room.
    private readonly ContentPresenter solutionLayer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid room = new();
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

    public SystemDesignScreen(SystemDesignPractice model, AppModel app)
    {
        this.model = model;
        this.app = app;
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
            if (liveWidth is { } live) Store(QuestionWidthKey, live);
            liveWidth = null;
            dragStart = null;
            Lay();
        };
        handle.Reset += () =>
        {
            Store(QuestionWidthKey, QuestionWidthDefault);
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
        room.Children.Add(root);
        room.Children.Add(solutionLayer);
        Content = room;
        IsTabStop = false;
        DrawTopRow();
        DrawFinish();
        ShowSolution();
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

    /// Ctrl+plus (or Ctrl+=), Ctrl+minus and Ctrl+0 zoom the board, the keys the solution's figure uses, whichever part of the room has the keyboard. With the
    /// board holding the keyboard the page answers them itself and these do nothing (`ZoomKey`).
    private void ZoomKeys()
    {
        // The question's page, with the keyboard, keeps the keys from the room and hands them on.
        void PageKey(int code)
        {
            if (!BoardShown || model.Expanded is not null || PageKeys.ZoomStep(code) is not { } step) return;
            model.Board.ZoomKey(step > 0 ? BoardZoom.ZoomIn : step < 0 ? BoardZoom.ZoomOut : BoardZoom.Reset);
        }
        Loaded += (_, _) => WebPage.PageZoomKeyPressed += PageKey;
        Unloaded += (_, _) => WebPage.PageZoomKeyPressed -= PageKey;
        void Key(VirtualKey key, BoardZoom zoom, VirtualKeyModifiers modifiers = VirtualKeyModifiers.Control)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = modifiers };
            accelerator.Invoked += (_, args) =>
            {
                if (!BoardShown || model.Expanded is not null) return;
                model.Board.ZoomKey(zoom);
                args.Handled = true;
            };
            KeyboardAccelerators.Add(accelerator);
        }
        Key((VirtualKey)187, BoardZoom.ZoomIn);
        // Ctrl with + typed as Shift and =, and the keypad's + and −.
        Key((VirtualKey)187, BoardZoom.ZoomIn, VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift);
        Key(VirtualKey.Add, BoardZoom.ZoomIn);
        Key((VirtualKey)189, BoardZoom.ZoomOut);
        Key(VirtualKey.Subtract, BoardZoom.ZoomOut);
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
                ShowSolution();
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

    /// The solution is open, across the whole window: the room waits under it as it was, the board taken off so its web view can't draw over
    /// the reader, its keys off.
    private void ShowSolution()
    {
        var reads = model.SolutionOpen && model.Question?.SolutionKind is not null;
        if (reads == (solutionLayer.Content is not null)) return;
        var root = (FrameworkElement)room.Children[0];
        root.Visibility = reads ? Visibility.Collapsed : Visibility.Visible;
        if (reads && model.Question is { } question && question.SolutionKind is { } kind)
        {
            var solution = new PageSolution(question.Title, "System design", kind, model.SolutionPlace)
            {
                Back = "Back to your board",
            };
            var window = new FullSolutionWindow(app, solution, () => model.SolutionOpen = false) { Opacity = 0 };
            solutionLayer.Content = window;
            Motion.Ease(window, TimeSpan.FromMilliseconds(150));
            window.Opacity = 1;
        }
        else
        {
            solutionLayer.Content = null;
        }
    }

    private void AppearanceChanged() => model.Board.Apply(Palette.IsDark);

    private void Store(string key, double width)
    {
        app.Defaults.Set(key, width.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private double Stored(string key, double fallback) =>
        double.TryParse(app.Defaults.Get(key), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var w) ? w : fallback;

    /// The board is taken off while the solution is read over the room; it stays loaded, so the drawing and its undo history are there when
    /// Back brings it.
    private bool BoardShown => !model.SolutionOpen;

    private (double Width, double Room) Widths()
    {
        var total = columns.ActualWidth;
        var room = Math.Max(LeftMin, total - Metrics.Gutter - BoardMin);
        var stored = liveWidth ?? Stored(QuestionWidthKey, QuestionWidthDefault);
        return (Math.Min(Math.Max(stored, LeftMin), room), room);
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
        if (model.Checkpoints.Count > 0)
        {
            content.Children.Add(new DesignCheckpointsView(model.Checkpoints, model.Checks, model.StepTitle, model.Read,
                app.OffersHelp(model) ? () => app.AskToCheck(model) : null, animates));
        }
        // The checkpoints can make the card taller than the room: then it scrolls inside its own frame.
        UIElement inside = model.Checkpoints.Count > 0
            ? new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }
            : content;
        var box = new Border
        {
            Child = inside, Padding = new Thickness(20, 18, 20, 18), MaxWidth = 600, Margin = new Thickness(32, 110, 32, 0),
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
        var theme = new ThemeSwitchButton(app);
        TopRow.Register(theme);
        var trailing = Ui.Row(8, theme, new QuestionFlagButton(app, QuestionFlagSubject.Of(model.Listing)));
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

/// The left panel: the question (`SystemDesignChapter`), and under it Show solution, which reads it across the room.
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
        if (e.PropertyName is nameof(SystemDesignPractice.Content) or nameof(SystemDesignPractice.SolutionOpen)) Draw();
    }

    private void Draw()
    {
        // Once seen, the foot's line goes.
        var key = (model.Content, model.SolutionOpenedAt is null);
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
        var page = QuestionPage(question);
        Grid.SetRow(page, 1);
        grid.Children.Add(page);
        if (question.Chapter is not null)
        {
            // Show solution opens it again where it was left.
            var foot = new ChapterShowSolutionFooter(model.SolutionOpenedAt is null ? "Draw it first, then compare." : "", () => model.SolutionOpen = true);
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
