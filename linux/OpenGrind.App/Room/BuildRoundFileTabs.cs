using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Build round's files, as tabs over the editor: every file of the project, the entry first, a click to show one, and a field
/// to add a file. The tabs are the Build practice room's (`BuildFileTab`), so they look, scroll and menu the same: a file's menu renames or
/// deletes it, and the entry file, which the tests load, stays as it is. A walkthrough's reference project, read
/// only, can be read tab by tab but not changed; in another language than theirs, the row says so.
public sealed class BuildRoundFileTabs : UserControl
{
    private readonly InterviewModel model;
    private readonly StackPanel tabs = new() { Orientation = Orientation.Horizontal };
    private readonly ContentControl trailing = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentControl said = new() { VerticalAlignment = VerticalAlignment.Center };
    private bool adding;
    /// The file being renamed, whose tab is a field while it is.
    private string? renaming;
    private string? refused;

    public BuildRoundFileTabs(InterviewModel model)
    {
        this.model = model;
        Height = 34;
        Focusable = false;
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(new ScrollViewer
        {
            Content = tabs,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Margin = new Thickness(0, 0, 8, 0),
        });
        Grid.SetColumn(said, 1);
        row.Children.Add(said);
        Grid.SetColumn(trailing, 2);
        row.Children.Add(trailing);
        Content = row;
        DrawTabs();
        DrawSaid();
        DrawTrailing();
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            DrawTabs();
            DrawSaid();
            DrawTrailing();
        };
        DetachedFromVisualTree += (_, _) => model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InterviewModel.BuildFiles))
        {
            DrawTabs();
            DrawSaid();
        }
        else if (e.PropertyName is nameof(InterviewModel.SolutionShown) or nameof(InterviewModel.State))
        {
            if (model.SolutionShown is not null || !model.IsLive)
            {
                adding = false;
                renaming = null;
                refused = null;
            }
            DrawTabs();
            DrawSaid();
            if (!adding || model.SolutionShown is not null || !model.IsLive) DrawTrailing();
        }
    }

    private static List<string> Paths(BuildFiles files) =>
        [files.Entry, .. files.Project.Files.Keys.Where(path => path != files.Entry).Order(StringComparer.Ordinal)];

    /// A file can be renamed or deleted unless it is the entry or the project is a walkthrough's read-only reference.
    private bool CanChange(BuildFiles files, string path) => path != files.Entry && model.SolutionShown is null && model.IsLive;

    private static bool NoModifiers(KeyEventArgs e) =>
        (e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt | KeyModifiers.Meta)) == KeyModifiers.None;

    private void DrawTabs()
    {
        tabs.Children.Clear();
        if (model.BuildFiles is not { } files) return;
        foreach (var path in Paths(files))
        {
            var shown = path;
            var change = CanChange(files, path);
            if (renaming == path && change)
            {
                var field = new PromptedField("name", "name", well: false) { Width = 140, Margin = new Thickness(8, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
                field.Box.FontFamily = Typefaces.Mono;
                field.Box.FontSize = 11.5;
                field.Box.Text = BuildFileTab.Name(path);
                field.Box.KeyDown += (_, e) =>
                {
                    if (e.Key == Key.Enter && NoModifiers(e))
                    {
                        e.Handled = true;
                        refused = model.RenameBuildFile(shown, field.Box.Text ?? "");
                        if (refused is null) renaming = null;
                        DrawTabs();
                        DrawSaid();
                    }
                    else if (e.Key == Key.Escape)
                    {
                        e.Handled = true;
                        renaming = null;
                        refused = null;
                        DrawTabs();
                        DrawSaid();
                    }
                };
                field.AttachedToVisualTree += (_, _) =>
                {
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {
                        field.Box.Focus();
                        field.Box.SelectAll();
                    });
                };
                tabs.Children.Add(field);
                continue;
            }
            var tab = BuildFileTab.Make(path, path == files.ActiveFile, canClose: false, select: () => model.ShowBuildFile(shown), close: () => { },
                rename: change ? () =>
                {
                    refused = null;
                    renaming = shown;
                    DrawTabs();
                    DrawSaid();
                } : null,
                delete: change ? () =>
                {
                    refused = model.DeleteBuildFile(shown);
                    DrawSaid();
                } : null);
            tab.Help(path == files.Entry ? $"{path}: the tests load this file" : path);
            tabs.Children.Add(tab);
        }
    }

    /// The refusal of a file name, else the code step's note that the reference is in another language.
    private void DrawSaid()
    {
        var note = refused is null ? model.CodeStepNote : null;
        if ((refused ?? note) is not { } text)
        {
            said.Content = null;
            return;
        }
        var line = Ui.Text(text, 11, refused is null ? Palette.Label3 : Palette.Negative);
        line.MaxLines = 1;
        line.TextTrimming = TextTrimming.CharacterEllipsis;
        line.Margin = new Thickness(0, 0, 8, 0);
        said.Content = line;
    }

    private void DrawTrailing()
    {
        if (model.SolutionShown is not null)
        {
            trailing.Content = null;
            return;
        }
        if (adding)
        {
            var field = new PromptedField("name", "name", well: false) { Width = 140, Margin = new Thickness(0, 0, 8, 0) };
            field.Box.FontFamily = Typefaces.Mono;
            field.Box.FontSize = 11.5;
            field.Box.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter && NoModifiers(e))
                {
                    e.Handled = true;
                    refused = model.CreateBuildFile(field.Box.Text ?? "");
                    DrawSaid();
                    if (refused is null) StopAdding();
                }
                else if (e.Key == Key.Escape)
                {
                    e.Handled = true;
                    refused = null;
                    DrawSaid();
                    StopAdding();
                }
            };
            field.AttachedToVisualTree += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(() => field.Box.Focus());
            trailing.Content = field;
            return;
        }
        var add = new IconButton("plus", "New file", () =>
        {
            refused = null;
            DrawSaid();
            adding = true;
            DrawTrailing();
        }, help: "Add a file to the project", size: 26, iconSize: 12)
        {
            Margin = new Thickness(4, 0, 4, 0),
            IsEnabled = model.IsLive,
        };
        trailing.Content = add;
    }

    private void StopAdding()
    {
        adding = false;
        DrawTrailing();
    }
}
