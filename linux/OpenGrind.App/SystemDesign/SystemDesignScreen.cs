using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// System design practice: the question on the left and the whiteboard on the right. The solution is closed until the person opens it. There
/// is no score, no timer, no editor and no model; the room is the Board and something to read.
public sealed class SystemDesignScreen : UserControl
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
    private readonly ContentControl topRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid columns = new();
    private readonly ColumnDefinition leftColumn = new();
    private readonly ColumnDefinition handleColumn = new(new GridLength(Metrics.Gutter));
    private readonly ColumnHandle handle = new("Drag to resize · double-click to reset");
    private readonly Border boardPanel;
    private readonly ContentControl glow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch, IsHitTestVisible = false };
    private readonly ContentControl finishLayer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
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
        columns.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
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
        root.RowDefinitions.Add(new RowDefinition(new GridLength(Metrics.ToolbarHeight)));
        root.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        root.Children.Add(glow);
        root.Children.Add(topRow);
        Grid.SetRow(columns, 1);
        root.Children.Add(columns);
        Grid.SetRowSpan(over, 2);
        root.Children.Add(over);
        Content = root;
        Focusable = false;

        DrawTopRow();
        DrawFinish();
        columns.SizeChanged += (_, _) => Lay();
        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Bubble);
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            app.PropertyChanged -= AppChanged;
            app.PropertyChanged += AppChanged;
            DrawTopRow();
            DrawFinish();
            Lay();
            _ = model.Board.FocusWhenReady();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
        };
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled || app.IsSheetUp) return;
        if (e.KeyModifiers != KeyModifiers.Control) return;
        switch (e.Key)
        {
            case Key.OemPlus or Key.Add:
                if (!BoardShown || model.Expanded is not null) return;
                model.Board.ZoomKey(BoardZoom.ZoomIn);
                e.Handled = true;
                break;
            case Key.OemMinus or Key.Subtract:
                if (!BoardShown || model.Expanded is not null) return;
                model.Board.ZoomKey(BoardZoom.ZoomOut);
                e.Handled = true;
                break;
            case Key.D0 or Key.NumPad0:
                if (!BoardShown || model.Expanded is not null) return;
                model.Board.ZoomKey(BoardZoom.Reset);
                e.Handled = true;
                break;
            case Key.OemPeriod:
                if (model.Finished is not null || model.Question is null) return;
                _ = app.FinishSystemDesign();
                e.Handled = true;
                break;
            case Key.Right:
                if (!model.FinishCardUp || app.DesignCard(model)?.Next is null) return;
                app.DesignGoNext();
                e.Handled = true;
                break;
        }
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
                Lay();
                break;
        }
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.RoomLeave) or nameof(AppModel.HelpStart)) DrawTopRow();
    }

    private void Store(string key, double width)
    {
        app.Defaults.Set(key, width.ToString(CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private double Stored(string key, double fallback) =>
        double.TryParse(app.Defaults.Get(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var w) ? w : fallback;

    private bool BoardShown => showsBoard || !model.SolutionOpen || model.ShowsFinish;

    private (double Width, double Room) Widths()
    {
        var total = columns.Bounds.Width;
        var room = Math.Max(LeftMin, total - Metrics.Gutter - BoardMin);
        var stored = liveWidth ?? (model.SolutionOpen ? Stored(ReaderWidthKey, ReaderWidthDefault) : Stored(QuestionWidthKey, QuestionWidthDefault));
        return (BoardShown ? Math.Min(Math.Max(stored, LeftMin), room) : total, room);
    }

    private void Lay()
    {
        if (columns.Bounds.Width <= 0) return;
        var shown = BoardShown;
        leftColumn.Width = new GridLength(Widths().Width);
        handleColumn.Width = new GridLength(shown ? Metrics.Gutter : 0);
        handle.IsVisible = shown;
        boardPanel.IsVisible = shown && model.Expanded is null && !model.ShowsFinish;
        finishLayer.IsVisible = shown && model.ShowsFinish;
        boardPanel.IsHitTestVisible = shown;
        if (boardPanel.IsVisible) model.Board.EnsureStarted();
    }

    private static Bitmap? DecodePng(byte[] png)
    {
        if (png.Length == 0) return null;
        try { using var ms = new MemoryStream(png); return new Bitmap(ms); }
        catch { return null; }
    }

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
        var layer = new Grid { Background = Palette.Panel };
        if (model.FinishPicture is { } picture && DecodePng(picture.Png) is { } bitmap)
        {
            layer.Children.Add(new Image
            {
                Source = bitmap,
                Stretch = Stretch.Uniform,
                Margin = new Thickness(40),
                Opacity = 0.3,
                IsHitTestVisible = false,
            });
        }
        var catcher = new Border { Background = Brushes.Transparent };
        catcher.PointerPressed += (_, _) => model.ShowsFinish = false;
        layer.Children.Add(catcher);
        var content = Ui.Column(14, new SolveHeadline(card.Headline, null, animates),
            new SolveCardView(card, animates, false, app.DesignGoNext, model.Compare, app.DesignCardQuiet));
        var box = new Border
        {
            Child = content,
            Padding = new Thickness(20, 18, 20, 18),
            MaxWidth = 600,
            Margin = new Thickness(32, 110, 32, 0),
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Background = Palette.Panel,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 28, OffsetY = 10, Color = Palette.Rgba(0, 0, 0, 0.16) }),
        };
        layer.Children.Add(box);
        finishLayer.Content = new Border
        {
            CornerRadius = new CornerRadius(Metrics.PanelRadius),
            ClipToBounds = true,
            Child = layer,
        };
        model.FinishDrawn = true;
    }

    private void DrawTopRow()
    {
        var symbol = Ui.Image(SessionKindTiles.Symbol(SessionKind.Practice), 11.5, Palette.Label2);
        symbol.FontWeight = FontWeight.Medium;
        var kind = Ui.Text(SessionKindTiles.Title(SessionKind.Practice), 12, Palette.Label2, FontWeight.SemiBold);
        var quiet = Ui.Text("nothing is graded", 12, Palette.Label3);
        kind.VerticalAlignment = quiet.VerticalAlignment = VerticalAlignment.Center;
        var pill = new Border
        {
            Height = 30,
            Padding = new Thickness(12, 0, 12, 0),
            CornerRadius = new CornerRadius(9),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Row(7, symbol, kind, quiet),
            IsHitTestVisible = false,
        };
        AutomationProperties.SetName(pill, "Practice, nothing is graded");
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
        foreach (var child in trailing.Children) child.VerticalAlignment = VerticalAlignment.Center;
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
            finish.Click += async (_, _) =>
            {
                try { await app.FinishSystemDesign(); }
                catch (Exception ex) { Log.Error($"Finish system design failed: {ex.Message}"); }
            };
            finish.Help("See what this practice did. Your drawing is kept (Ctrl+.)");
            TopRow.Register(finish);
            return finish;
        }
        var check = Ui.Image("checkmark", 11, Palette.Positive);
        check.FontWeight = FontWeight.SemiBold;
        var words = Ui.Text("Finished", 13, Palette.Positive, FontWeight.Medium);
        var finished = new OpenGrindButton(Ui.Row(6, check, words), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        finished.Click += async (_, _) =>
        {
            try
            {
                if (model.ShowsFinish) model.ShowsFinish = false; else await app.FinishSystemDesign();
            }
            catch (Exception ex) { Log.Error($"System design finish toggle failed: {ex.Message}"); }
        };
        finished.Help(model.ShowsFinish ? "Put the card away" : "Show what this practice did");
        TopRow.Register(finished);
        return finished;
    }
}

/// The left panel: the question, and the solution once it has been opened.
public sealed class SystemDesignLeftPanel : UserControl
{
    private readonly SystemDesignPractice model;
    private readonly AppModel app;
    private object? drawnFor;

    public SystemDesignLeftPanel(SystemDesignPractice model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            Draw();
        };
        DetachedFromVisualTree += (_, _) => model.PropertyChanged -= Changed;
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

    private Control Page(SystemDesignQuestion question)
    {
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        if (model.SolutionOpen && question.Chapter is { } chapter)
        {
            grid.Children.Add(Ui.Column(0, new ChapterTabs("Question", model.Page == SystemDesignPractice.PageType.Solution,
                reads => model.Page = reads ? SystemDesignPractice.PageType.Solution : SystemDesignPractice.PageType.Question,
                () =>
                {
                    model.SolutionOpen = false;
                    model.Page = SystemDesignPractice.PageType.Question;
                }), Hairline.Make()));
            Control shown;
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

    private Control QuestionPage(SystemDesignQuestion question)
    {
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        var tags = new HeaderTags(new DifficultyPill(question.Difficulty), new Tag(app.SystemDesign.ShownTrackName(question.Track)),
            new Tag(app.SystemDesign.CategoryName(model.Listing)));
        var title = new TextBlock { Text = question.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Display(title, 30, FontWeight.Bold);
        var head = Ui.Column(12, tags, title);
        head.Margin = new Thickness(Metrics.PageMargin, 26, Metrics.PageMargin, 0);
        head.MaxWidth = Metrics.ReadingWidth;
        head.HorizontalAlignment = HorizontalAlignment.Left;
        grid.Children.Add(head);
        var page = new SystemDesignPageView(model.Cached("question", () => SystemDesignChapter.QuestionPage(question)), onExpand: figure => model.Expanded = figure);
        Grid.SetRow(page, 1);
        grid.Children.Add(page);
        return grid;
    }

    private sealed class HeaderTags : Panel
    {
        private const double Gap = 8;
        private const double LineGap = 6;
        private bool wraps;

        public HeaderTags(params Control[] parts)
        {
            foreach (var part in parts) Children.Add(part);
        }

        protected override Size MeasureOverride(Size available)
        {
            double width = 0, height = 0;
            foreach (var child in Children)
            {
                child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                width += child.DesiredSize.Width;
                height = Math.Max(height, child.DesiredSize.Height);
            }
            width += Gap * Math.Max(0, Children.Count - 1);
            wraps = width > available.Width && Children.Count > 2;
            if (!wraps) return new Size(width, height);
            var last = Children[^1].DesiredSize;
            return new Size(Math.Min(available.Width, Math.Max(0, width - last.Width - Gap)), height + LineGap + last.Height);
        }

        protected override Size ArrangeOverride(Size final)
        {
            double x = 0, line = 0;
            for (var i = 0; i < Children.Count; i++)
            {
                var child = Children[i];
                var size = child.DesiredSize;
                if (wraps && i == Children.Count - 1)
                {
                    child.Arrange(new Rect(0, line + LineGap, size.Width, size.Height));
                    continue;
                }
                child.Arrange(new Rect(x, 0, size.Width, size.Height));
                x += size.Width + Gap;
                line = Math.Max(line, size.Height);
            }
            return final;
        }
    }
}
