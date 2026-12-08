// Ported whole: a Build or Codebase room's code pane (the file tree, the open files' tabs and the editor), a Codebase room's tests view and its
// narrow-pane rule.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;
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
public sealed partial class BuildCodePane : UserControl
{
    private readonly PracticeModel model;
    private readonly AppModel app;
    private readonly CodebaseRoom? codebase;
    private readonly ColumnDefinition treeColumn = new() { Width = new GridLength(RoomColumnLayout.FileTreeWidth) };
    private readonly ColumnDefinition ruleColumn = new() { Width = new GridLength(1) };
    private readonly ContentPresenter tree = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter tabs = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly BuildFileTree fileTree;
    private readonly EditorWebView editor;
    private readonly ContentPresenter testsOver = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    /// The Search view, made the first time the column shows it.
    private ProjectSearchPanel? searchPanel;
    /// The Changes view, made the first time the column shows it.
    private ProjectChangesPanel? changesPanel;
    /// What the tree's marks and the Changes view were last drawn for: each changed file and how.
    private string? drawnChangesFor;
    /// Go to file, over the code under the tabs.
    private readonly Grid quickOpenLayer = new() { Visibility = Visibility.Collapsed };
    private bool showTree;
    /// The person showed the tree while the pane was too narrow for it; it stays until the pane is wide again.
    private bool treeWhenNarrow;
    private double width;

    /// A Codebase room's pane too narrow for the tree and the least code beside it (the Codebase room's designs, 21 Nov): the tree steps aside on
    /// its own, before the code drops below `RoomColumnLayout.CodeBesideTreeMin`.
    private bool IsNarrow => codebase is not null && RoomColumnLayout.HidesFileTree(width, TreeWidth);
    /// The column's width: the tree's, or the Search view's, which is wider for its lines.
    private double TreeWidth => model.Finder.Column != ProjectFinder.ColumnType.Files ? ProjectFinder.SearchWidth
        : liveTreeWidth ?? RoomColumnLayout.FileTreeWidthWanted(StoredTreeWidth(), IsApp, width);
    private bool IsApp => codebase?.Session.Question.IsApp == true;
    /// The tree's width while its handle is held; stored when it is let go.
    private double? liveTreeWidth;
    private double? treeDragStart;
    private readonly ColumnHandle treeHandle = new("Drag to resize the files · double-click to reset", thin: true)
        { HorizontalAlignment = HorizontalAlignment.Right };

    private string TreeWidthKey => IsApp ? PracticeDefaultsKeys.AppFileTreeWidthKey : PracticeDefaultsKeys.FileTreeWidthKey;

    private double? StoredTreeWidth() =>
        double.TryParse(app.Defaults.Get(TreeWidthKey), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var w) ? w : null;

    private void StoreTreeWidth(double value)
    {
        app.Defaults.Set(TreeWidthKey, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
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
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(tree);
        // On the tree's right edge: a drag sets the width, which is kept for the next room of its kind, and a double-click goes back to the default.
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
        code.RowDefinitions.Add(new RowDefinition { Height = new GridLength(34) });
        code.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        code.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        code.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        code.Children.Add(tabs);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        code.Children.Add(line);
        editor = new EditorWebView(model.Editor);
        Grid.SetRow(editor, 2);
        code.Children.Add(editor);
        // The tests view covers the editor, which stays loaded underneath with its undo and cursor.
        Grid.SetRow(testsOver, 2);
        code.Children.Add(testsOver);
        // The selected lines' row: under the code, never over it.
        if (codebase is not null)
        {
            var selected = new CodebaseSelectionRow(model, codebase);
            Grid.SetRow(selected, 3);
            code.Children.Add(selected);
        }
        // Go to file, over the code under the tabs; a click beside it closes it.
        quickOpenLayer.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        quickOpenLayer.Tapped += (_, e) => { if (e.OriginalSource == quickOpenLayer) model.CloseQuickOpen(); };
        Grid.SetRowSpan(quickOpenLayer, 4);
        code.Children.Add(quickOpenLayer);
        Grid.SetColumn(code, 2);
        grid.Children.Add(code);
        Content = grid;
        IsTabStop = false;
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
        Unloaded += (_, _) =>
        {
            if (build is not null) build.PropertyChanged -= Changed;
            if (codebase is not null) codebase.PropertyChanged -= Changed;
            model.Finder.PropertyChanged -= FinderChanged;
            model.PropertyChanged -= ModelChanged;
        };
        Lay();
        DrawTabs(model.ProjectFiles!);
        ShowTests();
        // Go to file may already be asked for when the view is built (a room drawn again, the tour): draw it as it stands.
        FinderChanged(this, new PropertyChangedEventArgs(nameof(ProjectFinder.QuickOpenShown)));
    }

    private string? drawnTabsFor;

    /// A Markdown file switched between formatted text and source: the tab row's switch says which.
    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.MarkdownPreviews) && model.ProjectFiles is { } files) DrawTabs(files);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(BuildRoom.Files) or nameof(CodebaseRoom.ShowsTests) or nameof(CodebaseRoom.Session))) return;
        if (e.PropertyName == nameof(CodebaseRoom.Session) && codebase is not null) ShowTests();
        if (model.ProjectFiles is not { } files) return;
        // A reply that streams touches the room many times a second; the tabs and the tree change only with the files or the tests view.
        var key = $"{string.Join("|", files.OpenFiles)}|{files.ActiveFile}|{codebase?.ShowsTests}|{codebase?.VisibleExamples.Count}|{string.Join(",", files.Project.Files.Keys.Order(StringComparer.Ordinal))}";
        searchPanel?.FilesChanged();
        // An edit changes no tab, but may change a file's mark and its counts.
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

    /// The tests view, in the editor's place while it is open.
    private void ShowTests()
    {
        var shows = codebase?.ShowsTests == true;
        editor.Visibility = shows ? Visibility.Collapsed : Visibility.Visible;
        testsOver.Content = shows && codebase is not null ? (testsOver.Content as CodebaseTestsView ?? new CodebaseTestsView(codebase)) : null;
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
                // Search in files shows the column even where it had stepped aside.
                if (IsNarrow) treeWhenNarrow = true;
                showTree = true;
                ColumnChanged();
                break;
            case nameof(ProjectFinder.QuickOpenShown):
                quickOpenLayer.Children.Clear();
                if (model.Finder.QuickOpenShown)
                {
                    quickOpenLayer.Children.Add(new QuickOpenPalette(model, model.Finder)
                    {
                        HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(16, 46, 16, 0),
                    });
                }
                quickOpenLayer.Visibility = model.Finder.QuickOpenShown ? Visibility.Visible : Visibility.Collapsed;
                break;
        }
    }

    /// The column shows the files, the Search view or the Changes view.
    private void ColumnChanged()
    {
        switch (model.Finder.Column)
        {
            case ProjectFinder.ColumnType.Search:
                tree.Content = searchPanel ??= new ProjectSearchPanel(model, model.Finder, ColumnChanged);
                break;
            case ProjectFinder.ColumnType.Changes:
                changesPanel ??= new ProjectChangesPanel(model, model.Finder, ColumnChanged);
                changesPanel.Draw();
                tree.Content = changesPanel;
                break;
            default:
                tree.Content = fileTree;
                fileTree.Draw();
                break;
        }
        Lay();
    }

    /// Each changed file and how, for knowing when the marks need drawing again.
    private string ChangesKey() =>
        string.Join("|", model.ProjectChanges?.Files.Select(f => $"{f.Path}:{f.Status}:{f.Added}:{f.Removed}") ?? []);

    /// Revert, from the tree, the Changes list or the diff, asks first.
    private async Task AskRevert(string path)
    {
        if (XamlRoot is null || model.ProjectChanges?.Status(path) is not { } status)
        {
            model.Finder.RevertAsked = null;
            return;
        }
        var question = new RevertQuestion(path, status);
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot, Title = question.Title, Content = question.Message, PrimaryButtonText = question.Action, CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        ContentDialogResult answer;
        try { answer = await dialog.ShowAsync(); } catch { answer = ContentDialogResult.None; }
        if (answer == ContentDialogResult.Primary) model.RevertFile(path); else model.Finder.RevertAsked = null;
    }

    /// A Revert the project's rules refused says why.
    private async Task SayRevertProblem(string problem)
    {
        if (XamlRoot is null)
        {
            model.Finder.RevertProblem = null;
            return;
        }
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot, Title = "Revert couldn't be done", Content = problem, CloseButtonText = "OK", DefaultButton = ContentDialogButton.Close,
            RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        try { await dialog.ShowAsync(); } catch { }
        model.Finder.RevertProblem = null;
    }

    private void Lay()
    {
        var shown = TreeShown;
        treeColumn.Width = new GridLength(shown ? TreeWidth : 0);
        ruleColumn.Width = new GridLength(shown ? 1 : 0);
        tree.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
        // The Search view and the Changes list are fixed in width: only the tree is dragged.
        treeHandle.Visibility = shown && model.Finder.Column == ProjectFinder.ColumnType.Files ? Visibility.Visible : Visibility.Collapsed;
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

    /// The open files, as tabs. A tab's name is the file's own; hovering says where it lives.
    private void DrawTabs(BuildFiles files)
    {
        drawnTabsFor = $"{string.Join("|", files.OpenFiles)}|{files.ActiveFile}|{codebase?.ShowsTests}|{codebase?.VisibleExamples.Count}|{string.Join(",", files.Project.Files.Keys.Order(StringComparer.Ordinal))}";
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var toggle = new IconButton("sidebar.left", TreeShown ? "Hide the files" : "Show the files", Toggle, size: 26, iconSize: 12) { Margin = new Thickness(4, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(toggle);
        var list = Ui.Row(0);
        // An app task's tests are files in the tree, so it has no Tests tab.
        if (codebase is not null && !codebase.Session.Question.IsApp)
            list.Children.Add(BuildFileTab.Make("Tests", codebase.ShowsTests, codebase.ShowsTests, () => model.ShowCodebaseTests(true), () => model.ShowCodebaseTests(false)));
        foreach (var path in files.OpenFiles)
        {
            var p = path;
            list.Children.Add(BuildFileTab.Make(path, path == files.ActiveFile && codebase?.ShowsTests != true, files.OpenFiles.Count > 1, () => model.ShowFile(p), () => model.CloseTab(p)));
        }
        var scroller = new ScrollViewer
        {
            Content = list, HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollMode = ScrollMode.Enabled, VerticalScrollMode = ScrollMode.Disabled,
        };
        Grid.SetColumn(scroller, 1);
        row.Children.Add(scroller);
        // A Markdown file reads as formatted text or shows its source, as the candidate chooses.
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (model.OffersMarkdownPreview)
        {
            var reading = model.ShowsMarkdownPreview;
            var preview = new IconButton(reading ? "chevron.left.forwardslash.chevron.right" : "eye", reading ? "Show the source" : "Show as formatted text",
                model.ToggleMarkdownPreview, help: reading ? "Show the source, to edit it" : "Show as formatted text", size: 26, iconSize: 12)
                { Margin = new Thickness(4, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(preview, 2);
            row.Children.Add(preview);
        }
        // The editor's own find panel, which Ctrl+F opens too: nothing else on screen says it is there.
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var find = new IconButton("magnifyingglass", "Find in file", model.OpenFind, help: "Find in file (Ctrl+F)", size: 26, iconSize: 12)
            { Margin = new Thickness(4, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(find, 3);
        row.Children.Add(find);
        tabs.Content = row;
    }
}

/// A file's tab, made one way for every row of them.
public static class BuildFileTab
{
    /// One file's tab: its name, a close mark on hover, and a rule under it while it is the one shown. The Build practice room's open files and an
    /// interview's files are tabs of this one kind, so a row of them scrolls, shows and menus the same way. `rename` and `delete` make the tab's menu
    /// (the practice room's are in its file tree).
    public static FrameworkElement Make(string path, bool selected, bool canClose, Action select, Action close, Action? rename = null, Action? delete = null)
    {
        var name = Ui.Text(Name(path), 12, selected ? Palette.Label : Palette.Label3, selected ? FontWeights.Medium : FontWeights.Normal, mono: true);
        name.MaxLines = 1;
        name.VerticalAlignment = VerticalAlignment.Center;
        var x = Ui.Image("xmark", 8.5, Palette.Label3);
        x.FontWeight = FontWeights.SemiBold;
        var closer = new PlainButton { Content = new Grid { Width = 14, Height = 14, Children = { x } }, Width = 14, Height = 14, Opacity = 0, IsEnabled = canClose,
            VerticalAlignment = VerticalAlignment.Center };
        x.HorizontalAlignment = HorizontalAlignment.Center;
        x.VerticalAlignment = VerticalAlignment.Center;
        closer.Click += (_, _) => close();
        AutomationProperties.SetName(closer, $"Close {path}");
        var underline = new Rectangle { Height = 2, RadiusX = 1, RadiusY = 1, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(8, 0, 8, 0),
            Visibility = selected ? Visibility.Visible : Visibility.Collapsed };
        var face = new Grid { Padding = new Thickness(12, 0, 6, 0), Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        face.Children.Add(Ui.Row(6, name, closer));
        var frame = new Grid();
        frame.Children.Add(face);
        frame.Children.Add(underline);
        frame.Tapped += (_, _) => select();
        Hover.Track(frame, (hovering, _) =>
        {
            closer.Opacity = canClose && hovering ? 1 : 0;
            face.Background = hovering && !selected ? Palette.Fill : new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        });
        if (rename is not null || delete is not null)
        {
            var menu = new MenuFlyout();
            if (rename is not null)
            {
                var item = new MenuFlyoutItem { Text = $"Rename {Name(path)}…" };
                item.Click += (_, _) => rename();
                menu.Items.Add(item);
            }
            if (delete is not null)
            {
                var item = new MenuFlyoutItem { Text = $"Delete {Name(path)}" };
                item.Click += (_, _) => delete();
                menu.Items.Add(item);
            }
            frame.ContextFlyout = menu;
        }
        ToolTipService.SetToolTip(frame, path);
        AutomationProperties.SetName(frame, path);
        return frame;
    }

    /// A file's own name, which a tab shows; hovering says where it lives.
    public static string Name(string path) => path.Split('/').Last();
}

/// The project's files and folders. Names are typed in place, and a refused name says why in place.
public sealed partial class BuildFileTree : UserControl
{
    private readonly PracticeModel model;
    /// A Codebase room: the tree also lists the tests view, which takes the editor's place while it is open.
    private readonly CodebaseRoom? codebase;
    private readonly StackPanel rows = new() { Spacing = 1, Padding = new Thickness(5, 6, 5, 6) };
    private abstract record Naming
    {
        public sealed record NewFile(string? Folder) : Naming;
        public sealed record NewFolder(string? Parent) : Naming;
        public sealed record Rename(string Path) : Naming;
    }
    /// What is being named at the moment.
    private Naming? naming;
    private string text = "";
    private string? problem;
    private readonly HashSet<string> collapsed = [];
    /// An app task's folders start closed: those opened.
    private readonly HashSet<string> opened = [];
    private string? confirmingDelete;

    private BuildFiles Files => model.ProjectFiles!;

    /// `columnChanged` is told when the column's switch turns to Search.
    public BuildFileTree(PracticeModel model, CodebaseRoom? codebase = null, Action? columnChanged = null)
    {
        this.model = model;
        this.codebase = codebase;
        var head = new Grid { Height = 34, Padding = new Thickness(6, 0, 4, 0), ColumnSpacing = 2 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(ProjectColumnSwitch.Make(model.Finder, columnChanged ?? (() => { })));
        var label = new SectionLabel("Files") { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0), SingleLine = true };
        Grid.SetColumn(label, 1);
        head.Children.Add(label);
        var buttons = Ui.Row(2, new IconButton("doc.badge.plus", "New file", () => Begin(new Naming.NewFile(null)), size: 24, iconSize: 12));
        if (Files.AllowsFolders) buttons.Children.Add(new IconButton("folder.badge.plus", "New folder", () => Begin(new Naming.NewFolder(null)), size: 24, iconSize: 12));
        buttons.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(buttons, 2);
        head.Children.Add(buttons);
        // The label goes first when the row is short: a tree dragged narrow keeps all its icons.
        var labelWidth = 0.0;
        head.SizeChanged += (_, e) =>
        {
            if (label.Visibility == Visibility.Visible)
            {
                label.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
                labelWidth = label.DesiredSize.Width;
            }
            var switchBox = head.Children[0];
            switchBox.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
            buttons.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
            // Both icon groups, the spacing, the padding, the label's own margin and the least gap before the buttons.
            var needed = head.Padding.Left + head.Padding.Right + switchBox.DesiredSize.Width + buttons.DesiredSize.Width + labelWidth + 2 * head.ColumnSpacing + 4;
            label.Visibility = e.NewSize.Width >= needed ? Visibility.Visible : Visibility.Collapsed;
            head.Padding = label.Visibility == Visibility.Visible ? new Thickness(6, 0, 4, 0) : new Thickness(6, 0, 2, 0);
        };
        var grid = new Grid { Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(head);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        var scroller = new ScrollViewer { Content = rows };
        Grid.SetRow(scroller, 2);
        grid.Children.Add(scroller);
        Content = grid;
        IsTabStop = false;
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
        // An app task's tests are files in the tree, marked read-only.
        if (codebase is not null && !ClosedByDefault) rows.Children.Add(TestsRow(codebase));
    }

    /// The files deleted since the start, which the tree no longer has: struck through, a click shows what they held.
    private FrameworkElement DeletedRows(List<ProjectChanges.File> deleted)
    {
        var column = Ui.Column(1, new SectionLabel("Deleted") { Margin = new Thickness(7, 14, 0, 4) });
        foreach (var file in deleted) column.Children.Add(DeletedRow(file.Path));
        return column;
    }

    private FrameworkElement DeletedRow(string path)
    {
        var selected = model.Finder.DiffPath == path;
        var canRevert = model.CanRevert(path);
        var icon = Ui.Image("doc", 10.5, Palette.Glyph3);
        icon.Width = 12;
        icon.TextAlignment = TextAlignment.Center;
        // Its own name; the tooltip has where it was.
        var name = Ui.Text(LastName(path), 12, Palette.Label3, mono: true);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.TextDecorations = Windows.UI.Text.TextDecorations.Strikethrough;
        var letter = Ui.Text("D", 10.5, Palette.Negative, FontWeights.SemiBold, mono: true);
        var line = new Grid { Height = 24, Padding = new Thickness(5, 0, 6, 0), ColumnSpacing = 5 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var cells = new FrameworkElement[] { icon, name, letter };
        for (var i = 0; i < cells.Length; i++)
        {
            cells[i].VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(cells[i], i);
            line.Children.Add(cells[i]);
        }
        var back = new Border { CornerRadius = new CornerRadius(5), Child = line, Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        RowBackground.Paint(back, selected, false);
        Hover.Track(back, (hovering, _) => RowBackground.Paint(back, selected, hovering));
        back.Tapped += (_, _) => model.OpenDiff(path);
        var menu = new MenuFlyout();
        menu.Items.Add(Item("Show Changes", () => model.OpenDiff(path)));
        if (canRevert) menu.Items.Add(Item("Bring Back…", () => model.AskRevert(path)));
        back.ContextFlyout = menu;
        ToolTipService.SetToolTip(back, $"{path}, deleted: click to see what it held");
        AutomationProperties.SetName(back, $"{path}, deleted");
        return back;
    }

    /// The open phases' example tests, read-only, under the files.
    private FrameworkElement TestsRow(CodebaseRoom room)
    {
        var count = room.VisibleExamples.Count;
        var section = new SectionLabel("Tests") { Margin = new Thickness(7, 14, 0, 4) };
        var icon = Ui.Image("checklist", 10.5, Palette.Glyph3);
        icon.Width = 12;
        icon.TextAlignment = TextAlignment.Center;
        var name = Ui.Text("Examples", 12, room.ShowsTests ? Palette.Label : Palette.Label2, room.ShowsTests ? FontWeights.Medium : FontWeights.Normal, mono: true);
        var number = Ui.Text(count.ToString(System.Globalization.CultureInfo.InvariantCulture), 11, Palette.Label3, mono: true);
        number.HorizontalAlignment = HorizontalAlignment.Right;
        var line = new Grid { Height = 24, Padding = new Thickness(5, 0, 6, 0), ColumnSpacing = 5 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foreach (var part in new FrameworkElement[] { icon, name, number }) part.VerticalAlignment = VerticalAlignment.Center;
        line.Children.Add(icon);
        Grid.SetColumn(name, 1);
        line.Children.Add(name);
        Grid.SetColumn(number, 2);
        line.Children.Add(number);
        var back = new Border { CornerRadius = new CornerRadius(5), Child = line, Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) };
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

    /// The entry file, an app task's visible test files, and any folder they sit in, can't be renamed or deleted.
    private bool IsLocked(BuildTreeNode node, BuildFiles files) =>
        ReadOnly.Prepend(files.Entry).Any(p => p == node.Path || p.StartsWith(node.Path + "/", StringComparison.Ordinal));

    /// The files the candidate reads and never changes: an app task's visible test files.
    private List<string> ReadOnly => codebase is null ? [] : [.. codebase.Session.ReadOnly];

    /// An app task's folders keep closed until opened, as an app's 50-odd files would fill the tree; a project's start open. The folders of
    /// the file on screen are open either way.
    private bool ClosedByDefault => codebase?.Session.Question.IsApp == true;

    /// An app task's folder that holds one folder and nothing else is one row with it (`java/com/example/clinic`), so a framework's
    /// deep packages don't push the names out of the tree. The row stands for the deepest folder.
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

    private FrameworkElement Row(BuildTreeNode node, int depth, BuildFiles files, ProjectChanges? changes)
    {
        var selected = node.Path == files.ActiveFile && codebase?.ShowsTests != true;
        var locked = IsLocked(node, files);
        var readOnly = ReadOnly.Contains(node.Path);
        var icon = Ui.Image(node.IsFolder ? (IsExpanded(node, files) ? "chevron.down" : "chevron.right") : "doc", node.IsFolder ? 8.5 : 10.5, Palette.Glyph3);
        icon.Width = 12;
        icon.TextAlignment = TextAlignment.Center;
        icon.VerticalAlignment = VerticalAlignment.Center;
        // How the file differs from its start: its name takes the colour and its row the letter; a folder holding a change, a dot.
        var change = node.IsFolder ? null : changes?.Status(node.Path);
        var holdsChanges = node.IsFolder && changes?.Touches(node.Path) == true;
        var canRevert = !node.IsFolder && model.CanRevert(node.Path);
        var name = Ui.Text(node.Name, 12, change?.Ink ?? (selected ? Palette.Label : Palette.Label2), selected ? FontWeights.Medium : FontWeights.Normal, mono: true);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;
        FrameworkElement? changeMark = null;
        if (change is { } status)
        {
            var letter = Ui.Text(status.Letter, 10.5, status.Ink, FontWeights.SemiBold, mono: true);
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
        actions.Visibility = Visibility.Collapsed;
        actions.VerticalAlignment = VerticalAlignment.Center;
        var mark = Ui.Image("lock", 9.5, Palette.Glyph3);
        mark.VerticalAlignment = VerticalAlignment.Center;
        mark.Visibility = readOnly ? Visibility.Visible : Visibility.Collapsed;
        AutomationProperties.SetName(mark, "Read-only");
        if (!locked)
        {
            actions.Children.Add(RowButton("pencil", $"Rename {node.Name}", () => { text = LastName(node.Path); Begin(new Naming.Rename(node.Path), keepText: true); }));
            actions.Children.Add(RowButton("trash", $"Delete {node.Name}", () => { problem = null; confirmingDelete = node.Path; Draw(); }));
        }
        var line = new Grid { Height = 24, Padding = new Thickness(5 + depth * 12, 0, 4, 0), ColumnSpacing = 5 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.Children.Add(icon);
        Grid.SetColumn(name, 1);
        line.Children.Add(name);
        var end = Ui.Row(0, mark, actions);
        if (changeMark is not null) end.Children.Insert(0, changeMark);
        end.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(end, 2);
        line.Children.Add(end);
        var back = new Border { CornerRadius = new CornerRadius(5), Child = line, Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        RowBackground.Paint(back, selected, false);
        Hover.Track(back, (hovering, _) =>
        {
            RowBackground.Paint(back, selected, hovering);
            actions.Visibility = hovering && !locked ? Visibility.Visible : Visibility.Collapsed;
            // A file's letter makes room for its buttons, as the Mac's does.
            if (change is not null && changeMark is not null) changeMark.Visibility = hovering ? Visibility.Collapsed : Visibility.Visible;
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
        var menu = new MenuFlyout();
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
        if (menu.Items.Count > 0) back.ContextFlyout = menu;
        ToolTipService.SetToolTip(back, readOnly ? $"{node.Path}, read-only: the task's tests, which Run runs"
            : node.Path == files.Entry && !ClosedByDefault ? "The tests load this file" : node.Path);
        AutomationProperties.SetName(back, node.IsFolder ? $"Folder {node.Name}" : node.Name);
        return back;
    }

    private static MenuFlyoutItem Item(string title, Action action)
    {
        var item = new MenuFlyoutItem { Text = title };
        item.Click += (_, _) => action();
        return item;
    }

    private static FrameworkElement RowButton(string systemImage, string label, Action action)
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

    private FrameworkElement Field(int depth)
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
        field.Box.TextChanged += (_, _) => text = field.Box.Text;
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key == Windows.System.VirtualKey.Enter) { e.Handled = true; Commit(); }
            else if (e.Key == Windows.System.VirtualKey.Escape) { e.Handled = true; Cancel(); }
        };
        field.Box.LostFocus += (_, _) => { if (problem is null && naming is not null) Cancel(); };
        field.Loaded += (_, _) =>
        {
            field.Box.Focus(FocusState.Programmatic);
            field.Box.SelectAll();
        };
        var box = new Border
        {
            Height = 24, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), Background = Palette.Raised, Child = field,
            BorderBrush = problem is null ? Palette.AccentColor : Palette.Negative, BorderThickness = new Thickness(1),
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

    private FrameworkElement DeleteConfirmation(BuildTreeNode node, int depth, BuildFiles files)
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
            Padding = new Thickness(8 + depth * 12, 8, 8, 8), Background = Palette.Raised, CornerRadius = new CornerRadius(6),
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
        // A collapsed folder opens so the new row can be seen.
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
