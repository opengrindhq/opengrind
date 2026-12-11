using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static class PracticeDefaultsKeys
{
    public const string ShowFileTreeKey = "build.showFileTree";
    /// How wide the person dragged the file tree, one for a project's and one for an app task's (0: never dragged).
    public const string FileTreeWidthKey = "build.fileTreeWidth";
    public const string AppFileTreeWidthKey = "build.appFileTreeWidth";
}

/// The code pane of a Build or Codebase room: the file tree, the open files' tabs and the editor. The editor's web view is placed once; the tree
/// and the tabs are drawn again as the project changes. In a Codebase room the tree also lists the tests view, which takes the editor's place
/// while it is open.
public sealed class BuildCodePane : UserControl
{
    /// Plugged in by Task 5's Codebase & project search/changes views.
    internal static Func<PracticeModel, ProjectFinder, Action, (Control View, Action FilesChanged)>? MakeSearchPanel { get; set; }
    internal static Func<PracticeModel, ProjectFinder, Action, (Control View, Action Draw)>? MakeChangesPanel { get; set; }
    internal static Func<PracticeModel, ProjectFinder, Control>? MakeQuickOpen { get; set; }
    internal static Func<CodebaseRoom, Control>? MakeTestsView { get; set; }
    internal static Func<PracticeModel, CodebaseRoom, Control>? MakeSelectionRow { get; set; }

    private readonly PracticeModel model;
    private readonly AppModel app;
    private readonly CodebaseRoom? codebase;
    private readonly ColumnDefinition treeColumn = new(RoomColumnLayout.FileTreeWidth, GridUnitType.Pixel);
    private readonly ColumnDefinition ruleColumn = new(1, GridUnitType.Pixel);
    private readonly ContentPresenter tree = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter tabs = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly BuildFileTree fileTree;
    private readonly EditorWebView editor;
    private readonly ContentPresenter testsOver = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private (Control View, Action FilesChanged)? searchPanel;
    private (Control View, Action Draw)? changesPanel;
    private string? drawnChangesFor;
    private readonly Grid quickOpenLayer = new() { IsVisible = false };
    private bool showTree;
    private bool treeWhenNarrow;
    private double width;

    private bool IsNarrow => codebase is not null && RoomColumnLayout.HidesFileTree(width, TreeWidth);
    private double TreeWidth => model.Finder.Column != ProjectFinder.ColumnType.Files ? ProjectFinder.SearchWidth
        : liveTreeWidth ?? RoomColumnLayout.FileTreeWidthWanted(StoredTreeWidth(), IsApp, width);
    private bool IsApp => codebase?.Session.Question.IsApp == true;
    private double? liveTreeWidth;
    private double? treeDragStart;
    private readonly ColumnHandle treeHandle = new("Drag to resize the files · double-click to reset", thin: true)
    {
        HorizontalAlignment = HorizontalAlignment.Right,
    };

    private string TreeWidthKey => IsApp ? PracticeDefaultsKeys.AppFileTreeWidthKey : PracticeDefaultsKeys.FileTreeWidthKey;

    private double? StoredTreeWidth() =>
        double.TryParse(app.Defaults.Get(TreeWidthKey), NumberStyles.Float, CultureInfo.InvariantCulture, out var w) ? w : null;

    private void StoreTreeWidth(double value)
    {
        app.Defaults.Set(TreeWidthKey, value.ToString(CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private bool TreeShown => showTree && (!IsNarrow || treeWhenNarrow);

    public BuildCodePane(PracticeModel model, BuildRoom? build, AppModel app, CodebaseRoom? codebase = null)
    {
        this.model = model;
        this.app = app;
        this.codebase = codebase;
        showTree = app.Defaults.Get(PracticeDefaultsKeys.ShowFileTreeKey) != "false";
        fileTree = new BuildFileTree(model, codebase, ColumnChanged);
        tree.Content = fileTree;

        var grid = new Grid();
        grid.ColumnDefinitions.Add(treeColumn);
        grid.ColumnDefinitions.Add(ruleColumn);
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.Children.Add(tree);

        treeHandle.Changed += translation =>
        {
            var start = treeDragStart ?? TreeWidth;
            treeDragStart = start;
            liveTreeWidth = RoomColumnLayout.Clamp(start + translation, RoomColumnLayout.FileTreeMin, RoomColumnLayout.FileTreeDragLimit(width));
            Lay();
        };
        treeHandle.Ended += () =>
        {
            if (liveTreeWidth is { } live) StoreTreeWidth(live);
            liveTreeWidth = null;
            treeDragStart = null;
            Lay();
        };
        treeHandle.Reset += () =>
        {
            StoreTreeWidth(0);
            Lay();
        };
        grid.Children.Add(treeHandle);

        var rule = new Rectangle { Fill = Palette.Line, Width = 1 };
        Grid.SetColumn(rule, 1);
        grid.Children.Add(rule);

        var code = new Grid();
        code.RowDefinitions.Add(new RowDefinition(34, GridUnitType.Pixel));
        code.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        code.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        code.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        code.Children.Add(tabs);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        code.Children.Add(line);
        editor = new EditorWebView(model.Editor);
        Grid.SetRow(editor, 2);
        code.Children.Add(editor);
        Grid.SetRow(testsOver, 2);
        code.Children.Add(testsOver);

        if (codebase is not null && MakeSelectionRow is not null)
        {
            var selected = MakeSelectionRow(model, codebase);
            Grid.SetRow(selected, 3);
            code.Children.Add(selected);
        }

        quickOpenLayer.Background = Brushes.Transparent;
        quickOpenLayer.PointerPressed += (_, e) => { if (ReferenceEquals(e.Source, quickOpenLayer)) model.CloseQuickOpen(); };
        Grid.SetRowSpan(quickOpenLayer, 4);
        code.Children.Add(quickOpenLayer);

        Grid.SetColumn(code, 2);
        grid.Children.Add(code);
        Content = grid;
        Focusable = false;

        if (build is not null) build.PropertyChanged += Changed;
        if (codebase is not null) codebase.PropertyChanged += Changed;
        model.Finder.PropertyChanged += FinderChanged;
        model.PropertyChanged += ModelChanged;
        SizeChanged += (_, e) =>
        {
            width = e.NewSize.Width;
            if (!RoomColumnLayout.HidesFileTree(width, TreeWidth)) treeWhenNarrow = false;
            Lay();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            if (build is not null) build.PropertyChanged -= Changed;
            if (codebase is not null) codebase.PropertyChanged -= Changed;
            model.Finder.PropertyChanged -= FinderChanged;
            model.PropertyChanged -= ModelChanged;
        };

        Lay();
        if (model.ProjectFiles is { } initial) DrawTabs(initial);
        ShowTests();
        FinderChanged(this, new PropertyChangedEventArgs(nameof(ProjectFinder.QuickOpenShown)));
    }

    private string? drawnTabsFor;

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.MarkdownPreviews) && model.ProjectFiles is { } files) DrawTabs(files);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(BuildRoom.Files) or nameof(CodebaseRoom.ShowsTests) or nameof(CodebaseRoom.Session))) return;
        if (e.PropertyName == nameof(CodebaseRoom.Session) && codebase is not null) ShowTests();
        if (model.ProjectFiles is not { } files) return;
        var key = $"{string.Join("|", files.OpenFiles)}|{files.ActiveFile}|{codebase?.ShowsTests}|{codebase?.VisibleExamples.Count}|{string.Join(",", files.Project.Files.Keys.Order(StringComparer.Ordinal))}";
        searchPanel?.FilesChanged();
        if (e.PropertyName is nameof(BuildRoom.Files) && ChangesKey() is var changes && changes != drawnChangesFor)
        {
            drawnChangesFor = changes;
            changesPanel?.Draw();
            if (key == drawnTabsFor) fileTree.Draw();
        }
        if (key == drawnTabsFor) return;
        DrawTabs(files);
        fileTree.Draw();
        ShowTests();
    }

    private void ShowTests()
    {
        var shows = codebase?.ShowsTests == true;
        editor.IsVisible = !shows;
        testsOver.Content = shows && codebase is not null && MakeTestsView is not null
            ? (testsOver.Content ?? MakeTestsView(codebase))
            : null;
    }

    private void FinderChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ProjectFinder.Column):
                ColumnChanged();
                break;
            case nameof(ProjectFinder.DiffPath):
                changesPanel?.Draw();
                if (model.Finder.Column == ProjectFinder.ColumnType.Files) fileTree.Draw();
                break;
            case nameof(ProjectFinder.RevertAsked):
                if (model.Finder.RevertAsked is { } path) _ = AskRevert(path);
                break;
            case nameof(ProjectFinder.RevertProblem):
                if (model.Finder.RevertProblem is { } problem) _ = SayRevertProblem(problem);
                break;
            case nameof(ProjectFinder.FocusRequest):
                if (IsNarrow) treeWhenNarrow = true;
                showTree = true;
                ColumnChanged();
                break;
            case nameof(ProjectFinder.QuickOpenShown):
                quickOpenLayer.Children.Clear();
                if (model.Finder.QuickOpenShown && MakeQuickOpen is not null)
                {
                    var palette = MakeQuickOpen(model, model.Finder);
                    palette.HorizontalAlignment = HorizontalAlignment.Center;
                    palette.VerticalAlignment = VerticalAlignment.Top;
                    palette.Margin = new Thickness(16, 46, 16, 0);
                    quickOpenLayer.Children.Add(palette);
                }
                quickOpenLayer.IsVisible = model.Finder.QuickOpenShown && quickOpenLayer.Children.Count > 0;
                break;
        }
    }

    private void ColumnChanged()
    {
        switch (model.Finder.Column)
        {
            case ProjectFinder.ColumnType.Search when MakeSearchPanel is not null:
                searchPanel ??= MakeSearchPanel(model, model.Finder, ColumnChanged);
                tree.Content = searchPanel.Value.View;
                break;
            case ProjectFinder.ColumnType.Changes when MakeChangesPanel is not null:
                changesPanel ??= MakeChangesPanel(model, model.Finder, ColumnChanged);
                changesPanel.Value.Draw();
                tree.Content = changesPanel.Value.View;
                break;
            default:
                tree.Content = fileTree;
                fileTree.Draw();
                break;
        }
        Lay();
    }

    private string ChangesKey() =>
        string.Join("|", model.ProjectChanges?.Files.Select(f => $"{f.Path}:{f.Status}:{f.Added}:{f.Removed}") ?? []);

    private async Task AskRevert(string path)
    {
        if (app.SheetHost is not { } host || model.ProjectChanges?.Status(path) is not { } status)
        {
            model.Finder.RevertAsked = null;
            return;
        }
        var question = new RevertQuestion(path, status);
        var confirmed = await AccountSheets.ConfirmDialog(host, question.Title, question.Message, question.Action, "Cancel", primaryIsDefault: false);
        if (confirmed) model.RevertFile(path); else model.Finder.RevertAsked = null;
    }

    private async Task SayRevertProblem(string problem)
    {
        if (app.SheetHost is { } host)
            await AccountSheets.ConfirmDialog(host, "Revert couldn't be done", problem, primaryText: null, closeText: "OK", primaryIsDefault: false);
        model.Finder.RevertProblem = null;
    }

    private void Lay()
    {
        var shown = TreeShown;
        treeColumn.Width = new GridLength(shown ? TreeWidth : 0, GridUnitType.Pixel);
        ruleColumn.Width = new GridLength(shown ? 1 : 0, GridUnitType.Pixel);
        tree.IsVisible = shown;
        treeHandle.IsVisible = shown && model.Finder.Column == ProjectFinder.ColumnType.Files;
    }

    private void Toggle()
    {
        if (IsNarrow)
        {
            treeWhenNarrow = !treeWhenNarrow;
            if (treeWhenNarrow)
            {
                showTree = true;
                app.Defaults.Set(PracticeDefaultsKeys.ShowFileTreeKey, "true");
            }
        }
        else
        {
            showTree = !showTree;
            app.Defaults.Set(PracticeDefaultsKeys.ShowFileTreeKey, showTree ? "true" : "false");
        }
        if (!app.Options.IsTour) app.Defaults.Save();
        Lay();
        if (model.ProjectFiles is { } files) DrawTabs(files);
    }

    private void DrawTabs(BuildFiles files)
    {
        drawnTabsFor = $"{string.Join("|", files.OpenFiles)}|{files.ActiveFile}|{codebase?.ShowsTests}|{codebase?.VisibleExamples.Count}|{string.Join(",", files.Project.Files.Keys.Order(StringComparer.Ordinal))}";
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var toggle = new IconButton("sidebar.left", TreeShown ? "Hide the files" : "Show the files", Toggle, size: 26, iconSize: 12)
        {
            Margin = new Thickness(4, 0, 4, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        row.Children.Add(toggle);
        var list = Ui.Row(0);
        if (codebase is not null && !codebase.Session.Question.IsApp)
            list.Children.Add(BuildFileTab.Make("Tests", codebase.ShowsTests, codebase.ShowsTests, () => model.ShowCodebaseTests(true), () => model.ShowCodebaseTests(false)));
        foreach (var path in files.OpenFiles)
        {
            var p = path;
            list.Children.Add(BuildFileTab.Make(path, path == files.ActiveFile && codebase?.ShowsTests != true, files.OpenFiles.Count > 1, () => model.ShowFile(p), () => model.CloseTab(p)));
        }
        var scroller = new ScrollViewer
        {
            Content = list,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        Grid.SetColumn(scroller, 1);
        row.Children.Add(scroller);
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        if (model.OffersMarkdownPreview)
        {
            var reading = model.ShowsMarkdownPreview;
            var preview = new IconButton(reading ? "chevron.left.forwardslash.chevron.right" : "eye", reading ? "Show the source" : "Show as formatted text",
                model.ToggleMarkdownPreview, help: reading ? "Show the source, to edit it" : "Show as formatted text", size: 26, iconSize: 12)
            {
                Margin = new Thickness(4, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(preview, 2);
            row.Children.Add(preview);
        }
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var find = new IconButton("magnifyingglass", "Find in file", model.OpenFind, help: "Find in file (Ctrl+F)", size: 26, iconSize: 12)
        {
            Margin = new Thickness(4, 0, 4, 0),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(find, 3);
        row.Children.Add(find);
        tabs.Content = row;
    }
}

/// A file's tab, made one way for every row of them.
public static class BuildFileTab
{
    public static Control Make(string path, bool selected, bool canClose, Action select, Action close, Action? rename = null, Action? delete = null)
    {
        var name = Ui.Text(Name(path), 12, selected ? Palette.Label : Palette.Label3, selected ? FontWeight.Medium : FontWeight.Normal, mono: true);
        name.MaxLines = 1;
        name.VerticalAlignment = VerticalAlignment.Center;
        var x = Ui.Image("xmark", 8.5, Palette.Label3);
        x.FontWeight = FontWeight.SemiBold;
        x.HorizontalAlignment = HorizontalAlignment.Center;
        x.VerticalAlignment = VerticalAlignment.Center;
        var closer = new PlainButton
        {
            Content = new Grid { Width = 14, Height = 14, Children = { x } },
            Width = 14,
            Height = 14,
            Opacity = 0,
            IsEnabled = canClose,
            VerticalAlignment = VerticalAlignment.Center,
        };
        closer.Click += (_, _) => close();
        AutomationProperties.SetName(closer, $"Close {path}");

        var underline = new Rectangle
        {
            Height = 2,
            RadiusX = 1,
            RadiusY = 1,
            Fill = Palette.AccentColor,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(8, 0, 8, 0),
            IsVisible = selected,
        };
        var face = new Border
        {
            Padding = new Thickness(12, 0, 6, 0),
            Background = Brushes.Transparent,
            Child = Ui.Row(6, name, closer),
        };
        var frame = new Grid();
        frame.Children.Add(face);
        frame.Children.Add(underline);
        frame.Tapped += (_, _) => select();
        Hover.Track(frame, (hovering, _) =>
        {
            closer.Opacity = canClose && hovering ? 1 : 0;
            face.Background = hovering && !selected ? Palette.Fill : Brushes.Transparent;
        });
        if (rename is not null || delete is not null)
        {
            var menu = new ContextMenu();
            if (rename is not null)
            {
                var item = new MenuItem { Header = $"Rename {Name(path)}…" };
                item.Click += (_, _) => rename();
                menu.Items.Add(item);
            }
            if (delete is not null)
            {
                var item = new MenuItem { Header = $"Delete {Name(path)}" };
                item.Click += (_, _) => delete();
                menu.Items.Add(item);
            }
            frame.ContextMenu = menu;
        }
        frame.Help(path);
        AutomationProperties.SetName(frame, path);
        return frame;
    }

    public static string Name(string path) => path.Split('/').Last();
}

/// The project's files and folders. Names are typed in place, and a refused name says why in place.
public sealed class BuildFileTree : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom? codebase;
    private readonly StackPanel rows = new() { Spacing = 1 };
    private abstract record Naming
    {
        public sealed record NewFile(string? Folder) : Naming;
        public sealed record NewFolder(string? Parent) : Naming;
        public sealed record Rename(string Path) : Naming;
    }
    private Naming? naming;
    private string text = "";
    private string? problem;
    private readonly HashSet<string> collapsed = [];
    private readonly HashSet<string> opened = [];
    private string? confirmingDelete;

    private BuildFiles Files => model.ProjectFiles!;

    public BuildFileTree(PracticeModel model, CodebaseRoom? codebase = null, Action? columnChanged = null)
    {
        this.model = model;
        this.codebase = codebase;
        var headGrid = new Grid { Height = 34, ColumnSpacing = 2 };
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var switchBox = ProjectColumnSwitch.Make(model.Finder, columnChanged ?? (() => { }));
        headGrid.Children.Add(switchBox);
        var label = new SectionLabel("Files") { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0), SingleLine = true };
        Grid.SetColumn(label, 1);
        headGrid.Children.Add(label);
        var buttons = Ui.Row(2, new IconButton("doc.badge.plus", "New file", () => Begin(new Naming.NewFile(null)), size: 24, iconSize: 12));
        if (Files.AllowsFolders) buttons.Children.Add(new IconButton("folder.badge.plus", "New folder", () => Begin(new Naming.NewFolder(null)), size: 24, iconSize: 12));
        buttons.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(buttons, 2);
        headGrid.Children.Add(buttons);
        var head = new Border { Padding = new Thickness(6, 0, 4, 0), Child = headGrid };
        var labelWidth = 0.0;
        head.SizeChanged += (_, e) =>
        {
            if (label.IsVisible)
            {
                label.Measure(Size.Infinity);
                labelWidth = label.DesiredSize.Width;
            }
            switchBox.Measure(Size.Infinity);
            buttons.Measure(Size.Infinity);
            var needed = head.Padding.Left + head.Padding.Right + switchBox.DesiredSize.Width + buttons.DesiredSize.Width + labelWidth + 2 * headGrid.ColumnSpacing + 4;
            label.IsVisible = e.NewSize.Width >= needed;
            head.Padding = label.IsVisible ? new Thickness(6, 0, 4, 0) : new Thickness(6, 0, 2, 0);
        };

        var grid = new Grid { Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.Children.Add(head);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        var scroller = new ScrollViewer { Content = new Border { Padding = new Thickness(5, 6, 5, 6), Child = rows } };
        Grid.SetRow(scroller, 2);
        grid.Children.Add(scroller);
        Content = grid;
        Focusable = false;
        Draw();
    }

    public void Draw()
    {
        rows.Children.Clear();
        var files = Files;
        if (naming is Naming.NewFile { Folder: null } or Naming.NewFolder { Parent: null }) rows.Children.Add(Field(0));
        var changes = model.ProjectChanges;
        foreach (var node in files.Tree) Rows(node, 0, files, changes);
        if (changes?.Files.Where(f => f.Status == ProjectChanges.File.StatusType.Removed).ToList() is { Count: > 0 } deleted) rows.Children.Add(DeletedRows(deleted));
        if (codebase is not null && !ClosedByDefault) rows.Children.Add(TestsRow(codebase));
    }

    private Control DeletedRows(List<ProjectChanges.File> deleted)
    {
        var column = Ui.Column(1, new SectionLabel("Deleted") { Margin = new Thickness(7, 14, 0, 4) });
        foreach (var file in deleted) column.Children.Add(DeletedRow(file.Path));
        return column;
    }

    private Control DeletedRow(string path)
    {
        var selected = model.Finder.DiffPath == path;
        var canRevert = model.CanRevert(path);
        var icon = Ui.Image("doc", 10.5, Palette.Glyph3);
        icon.Width = 12;
        icon.TextAlignment = TextAlignment.Center;
        var name = Ui.Text(LastName(path), 12, Palette.Label3, mono: true);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.TextDecorations = TextDecorations.Strikethrough;
        var letter = Ui.Text("D", 10.5, Palette.Negative, FontWeight.SemiBold, mono: true);
        var line = new Grid { Height = 24, ColumnSpacing = 5 };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var cells = new Control[] { icon, name, letter };
        for (var i = 0; i < cells.Length; i++)
        {
            cells[i].VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(cells[i], i);
            line.Children.Add(cells[i]);
        }
        var back = new Border { CornerRadius = new CornerRadius(5), Padding = new Thickness(5, 0, 6, 0), Child = line, Background = Brushes.Transparent };
        RowBackground.Paint(back, selected, false);
        Hover.Track(back, (hovering, _) => RowBackground.Paint(back, selected, hovering));
        back.Tapped += (_, _) => model.OpenDiff(path);
        var menu = new ContextMenu();
        menu.Items.Add(Item("Show Changes", () => model.OpenDiff(path)));
        if (canRevert) menu.Items.Add(Item("Bring Back…", () => model.AskRevert(path)));
        back.ContextMenu = menu;
        back.Help($"{path}, deleted: click to see what it held");
        AutomationProperties.SetName(back, $"{path}, deleted");
        return back;
    }

    private Control TestsRow(CodebaseRoom room)
    {
        var count = room.VisibleExamples.Count;
        var section = new SectionLabel("Tests") { Margin = new Thickness(7, 14, 0, 4) };
        var icon = Ui.Image("checklist", 10.5, Palette.Glyph3);
        icon.Width = 12;
        icon.TextAlignment = TextAlignment.Center;
        var name = Ui.Text("Examples", 12, room.ShowsTests ? Palette.Label : Palette.Label2, room.ShowsTests ? FontWeight.Medium : FontWeight.Normal, mono: true);
        var number = Ui.Text(count.ToString(CultureInfo.InvariantCulture), 11, Palette.Label3, mono: true);
        number.HorizontalAlignment = HorizontalAlignment.Right;
        var line = new Grid { Height = 24, ColumnSpacing = 5 };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        foreach (var part in new Control[] { icon, name, number }) part.VerticalAlignment = VerticalAlignment.Center;
        line.Children.Add(icon);
        Grid.SetColumn(name, 1);
        line.Children.Add(name);
        Grid.SetColumn(number, 2);
        line.Children.Add(number);
        var back = new Border { CornerRadius = new CornerRadius(5), Padding = new Thickness(5, 0, 6, 0), Child = line, Background = Brushes.Transparent };
        RowBackground.Paint(back, room.ShowsTests, false);
        Hover.Track(back, (hovering, _) => RowBackground.Paint(back, room.ShowsTests, hovering));
        back.Tapped += (_, _) => model.ShowCodebaseTests(true);
        back.Help("The open phases' example tests, read-only");
        AutomationProperties.SetName(back, "Examples");
        return Ui.Column(2, section, back);
    }

    private void Rows(BuildTreeNode node, int depth, BuildFiles files, ProjectChanges? changes)
    {
        node = Compacted(node);
        if (naming is Naming.Rename r && r.Path == node.Path) rows.Children.Add(Field(depth));
        else if (confirmingDelete == node.Path) rows.Children.Add(DeleteConfirmation(node, depth, files));
        else rows.Children.Add(Row(node, depth, files, changes));
        if (!node.IsFolder || !IsExpanded(node, files)) return;
        if (naming is Naming.NewFile nf && nf.Folder == node.Path || naming is Naming.NewFolder nd && nd.Parent == node.Path) rows.Children.Add(Field(depth + 1));
        foreach (var child in node.Children) Rows(child, depth + 1, files, changes);
    }

    private bool IsLocked(BuildTreeNode node, BuildFiles files) =>
        ReadOnly.Prepend(files.Entry).Any(p => p == node.Path || p.StartsWith(node.Path + "/", StringComparison.Ordinal));

    private List<string> ReadOnly => codebase is null ? [] : [.. codebase.Session.ReadOnly];

    private bool ClosedByDefault => codebase?.Session.Question.IsApp == true;

    private BuildTreeNode Compacted(BuildTreeNode node)
    {
        if (!ClosedByDefault || !node.IsFolder) return node;
        var shown = node;
        while (shown.Children.Count == 1 && shown.Children[0] is { IsFolder: true } only)
            shown = new BuildTreeNode(only.Path, shown.Name + "/" + only.Name, true, only.Children);
        return shown;
    }

    private static string LastName(string path) => path.Split('/')[^1];

    private bool IsExpanded(BuildTreeNode node, BuildFiles files)
    {
        if (files.ActiveFile.StartsWith(node.Path + "/", StringComparison.Ordinal) && !collapsed.Contains(node.Path)) return true;
        return ClosedByDefault ? opened.Contains(node.Path) : !collapsed.Contains(node.Path);
    }

    private void Toggle(BuildTreeNode node, BuildFiles files)
    {
        if (IsExpanded(node, files))
        {
            opened.Remove(node.Path);
            collapsed.Add(node.Path);
        }
        else
        {
            collapsed.Remove(node.Path);
            opened.Add(node.Path);
        }
    }

    private Control Row(BuildTreeNode node, int depth, BuildFiles files, ProjectChanges? changes)
    {
        var selected = node.Path == files.ActiveFile && codebase?.ShowsTests != true;
        var locked = IsLocked(node, files);
        var readOnly = ReadOnly.Contains(node.Path);
        var icon = Ui.Image(node.IsFolder ? (IsExpanded(node, files) ? "chevron.down" : "chevron.right") : "doc", node.IsFolder ? 8.5 : 10.5, Palette.Glyph3);
        icon.Width = 12;
        icon.TextAlignment = TextAlignment.Center;
        icon.VerticalAlignment = VerticalAlignment.Center;
        var change = node.IsFolder ? null : changes?.Status(node.Path);
        var holdsChanges = node.IsFolder && changes?.Touches(node.Path) == true;
        var canRevert = !node.IsFolder && model.CanRevert(node.Path);
        var name = Ui.Text(node.Name, 12, change?.Ink ?? (selected ? Palette.Label : Palette.Label2), selected ? FontWeight.Medium : FontWeight.Normal, mono: true);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;

        Control? changeMark = null;
        if (change is { } status)
        {
            var letter = Ui.Text(status.Letter, 10.5, status.Ink, FontWeight.SemiBold, mono: true);
            AutomationProperties.SetName(letter, status.Word);
            changeMark = letter;
        }
        else if (holdsChanges)
        {
            changeMark = new Ellipse { Width = 5, Height = 5, Fill = Palette.Warning, Margin = new Thickness(0, 0, 2, 0) };
            AutomationProperties.SetName(changeMark, "Holds changes");
        }
        if (changeMark is not null) changeMark.VerticalAlignment = VerticalAlignment.Center;

        var actions = Ui.Row(0);
        actions.IsVisible = false;
        actions.VerticalAlignment = VerticalAlignment.Center;
        var mark = Ui.Image("lock", 9.5, Palette.Glyph3);
        mark.VerticalAlignment = VerticalAlignment.Center;
        mark.IsVisible = readOnly;
        AutomationProperties.SetName(mark, "Read-only");
        if (!locked)
        {
            actions.Children.Add(RowButton("pencil", $"Rename {node.Name}", () => { text = LastName(node.Path); Begin(new Naming.Rename(node.Path), keepText: true); }));
            actions.Children.Add(RowButton("trash", $"Delete {node.Name}", () => { problem = null; confirmingDelete = node.Path; Draw(); }));
        }

        var line = new Grid { Height = 24, ColumnSpacing = 5 };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.Children.Add(icon);
        Grid.SetColumn(name, 1);
        line.Children.Add(name);
        var end = Ui.Row(0, mark, actions);
        if (changeMark is not null) end.Children.Insert(0, changeMark);
        end.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(end, 2);
        line.Children.Add(end);

        var back = new Border { CornerRadius = new CornerRadius(5), Padding = new Thickness(5 + depth * 12, 0, 4, 0), Child = line, Background = Brushes.Transparent };
        RowBackground.Paint(back, selected, false);
        Hover.Track(back, (hovering, _) =>
        {
            RowBackground.Paint(back, selected, hovering);
            actions.IsVisible = hovering && !locked;
            if (change is not null && changeMark is not null) changeMark.IsVisible = !hovering;
        });
        back.Tapped += (_, _) =>
        {
            if (node.IsFolder)
            {
                Toggle(node, files);
                Draw();
            }
            else model.ShowFile(node.Path);
        };

        var menu = new ContextMenu();
        if (node.IsFolder)
        {
            menu.Items.Add(Item("New File", () => Begin(new Naming.NewFile(node.Path))));
            if (files.AllowsFolders) menu.Items.Add(Item("New Folder", () => Begin(new Naming.NewFolder(node.Path))));
        }
        if (change is not null)
        {
            menu.Items.Add(Item("Show Changes", () => model.OpenDiff(node.Path)));
            if (canRevert && change == ProjectChanges.File.StatusType.Changed) menu.Items.Add(Item("Revert File…", () => model.AskRevert(node.Path)));
        }
        if (!locked)
        {
            menu.Items.Add(Item("Rename", () => { text = LastName(node.Path); Begin(new Naming.Rename(node.Path), keepText: true); }));
            menu.Items.Add(Item("Delete", () => { problem = null; confirmingDelete = node.Path; Draw(); }));
        }
        if (menu.Items.Count > 0) back.ContextMenu = menu;
        back.Help(readOnly ? $"{node.Path}, read-only: the task's tests, which Run runs"
            : node.Path == files.Entry && !ClosedByDefault ? "The tests load this file" : node.Path);
        AutomationProperties.SetName(back, node.IsFolder ? $"Folder {node.Name}" : node.Name);
        return back;
    }

    private static MenuItem Item(string title, Action action)
    {
        var item = new MenuItem { Header = title };
        item.Click += (_, _) => action();
        return item;
    }

    private static Control RowButton(string systemImage, string label, Action action)
    {
        var glyph = Ui.Image(systemImage, 10, Palette.Label3);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var button = new PlainButton { Content = new Grid { Width = 18, Height = 18, Children = { glyph } }, Width = 18, Height = 18 };
        button.Click += (_, _) => action();
        button.Help(label);
        AutomationProperties.SetName(button, label);
        return button;
    }

    private Control Field(int depth)
    {
        var placeholder = naming switch
        {
            Naming.NewFolder => "folder name",
            Naming.Rename => "new name",
            _ => Files.Language == CodeLanguage.Java ? "ClassName" : "file name",
        };
        var field = new PromptedField(placeholder, placeholder, well: false);
        field.Box.Text = text;
        field.Box.FontFamily = Typefaces.Mono;
        field.Box.FontSize = 12;
        field.Box.TextChanged += (_, _) => text = field.Box.Text ?? "";
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { e.Handled = true; Commit(); }
            else if (e.Key == Key.Escape) { e.Handled = true; Cancel(); }
        };
        field.Box.LostFocus += (_, _) => { if (problem is null && naming is not null) Cancel(); };
        field.AttachedToVisualTree += (_, _) =>
        {
            field.Box.Focus();
            field.Box.SelectAll();
        };
        var box = new Border
        {
            Height = 24,
            Padding = new Thickness(6, 0, 6, 0),
            CornerRadius = new CornerRadius(5),
            Background = Palette.Raised,
            Child = field,
            BorderBrush = problem is null ? Palette.AccentColor : Palette.Negative,
            BorderThickness = new Thickness(1),
        };
        var column = Ui.Column(3, box);
        if (problem is not null)
        {
            var words = Ui.Text(problem, 11, Palette.Negative);
            words.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(words);
        }
        column.Margin = new Thickness(depth * 12, 1, 0, 1);
        return column;
    }

    private Control DeleteConfirmation(BuildTreeNode node, int depth, BuildFiles files)
    {
        var question = Ui.Text(DeleteQuestion(node, files), 11.5, Palette.Label);
        question.TextWrapping = TextWrapping.Wrap;
        var keep = new OpenGrindButton(OpenGrindButton.Words("Keep", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        keep.Click += (_, _) => { confirmingDelete = null; Draw(); };
        var delete = new OpenGrindButton(OpenGrindButton.Words("Delete", OpenGrindButton.Kind.Danger, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Danger, OpenGrindButton.Size.Small);
        delete.Click += (_, _) =>
        {
            problem = model.DeleteItem(node.Path);
            confirmingDelete = null;
            Draw();
        };
        return new Border
        {
            Padding = new Thickness(8 + depth * 12, 8, 8, 8),
            Background = Palette.Raised,
            CornerRadius = new CornerRadius(6),
            Child = Ui.Column(6, question, Ui.Row(6, keep, delete)),
        };
    }

    private static string DeleteQuestion(BuildTreeNode node, BuildFiles files)
    {
        if (!node.IsFolder) return $"Delete {node.Name}?";
        var inside = files.Project.Files.Keys.Count(k => k.StartsWith(node.Path + "/", StringComparison.Ordinal));
        return inside == 0 ? $"Delete {node.Name}?" : $"Delete {node.Name} and its {Format.Count(inside, "file")}?";
    }

    private void Begin(Naming what, bool keepText = false)
    {
        if (!keepText) text = "";
        problem = null;
        confirmingDelete = null;
        naming = what;
        if (what is Naming.NewFile { Folder: { } folder }) { collapsed.Remove(folder); opened.Add(folder); }
        if (what is Naming.NewFolder { Parent: { } parent }) { collapsed.Remove(parent); opened.Add(parent); }
        Draw();
    }

    private void Commit()
    {
        if (naming is null) return;
        var refused = naming switch
        {
            Naming.NewFile f => model.CreateFile(text, f.Folder),
            Naming.NewFolder f => model.CreateFolder(text, f.Parent),
            Naming.Rename r => model.RenameItem(r.Path, text),
            _ => null,
        };
        if (refused is not null) problem = refused;
        else
        {
            naming = null;
            problem = null;
        }
        Draw();
    }

    private void Cancel()
    {
        naming = null;
        problem = null;
        Draw();
    }
}
