// Ported in full, as code-built controls. On Windows "Show in Finder" is "Show in File Explorer".
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Windows.System;
#endif

namespace OpenGrind.App;

/// What a page's Export menu offers: Markdown (when the page has a write-up worth saving) and its folder. Both null: no Export.
public sealed record PageExport(
    /// "Export as Markdown…"; null leaves it out (Practice, Assessment and Progress have no Markdown).
    Action? Markdown = null,
    /// "Show in File Explorer" opens this folder; null leaves it out.
    string? Folder = null)
{
    public bool IsEmpty => Markdown is null && Folder is null;

    public enum Choice { Markdown, Finder }

    /// The menu's rows, by choice and title.
    public List<(Choice Id, string Title, string Symbol)> Items
    {
        get
        {
            var items = new List<(Choice, string, string)>();
            if (Markdown is not null) items.Add((Choice.Markdown, "Export as Markdown…", "doc.text"));
            if (Folder is not null) items.Add((Choice.Finder, "Show in File Explorer", "folder"));
            return items;
        }
    }
}

#if !OG_PURE
/// The bar over every report page: Back on the left; on the right Transcript (only when there is one), Export, then the page's own buttons,
/// the last of them its primary action.
///
///     new PageActions(app.BackTitle, app.Back, transcript: OpenTranscript, export: new PageExport(Folder: entry.Directory),
///         trailing: [SessionKindButton.Make(SessionKind.Practice, again, title: "Practice again", isPrimary: true)])
///
/// It sets its own height and margins; put a hairline under it, as `ReportView` does.
public sealed partial class PageActions : UserControl
{
    private readonly PageExport export;

    public PageActions(string backTitle, Action back, Action? transcript = null, PageExport? export = null, IReadOnlyList<UIElement>? trailing = null)
    {
        this.export = export ?? new PageExport();
        IsTabStop = false;
        var backLink = new BackLink(backTitle, null, back) { VerticalAlignment = VerticalAlignment.Center };
        var right = Ui.Row(8);
        if (transcript is not null)
        {
            var button = new OpenGrindButton(OpenGrindButton.Label("text.bubble", "Transcript"), OpenGrindButton.Kind.Secondary);
            button.Click += (_, _) => transcript();
            button.Help("The whole conversation");
            TopRow.Register(button);
            right.Children.Add(button);
        }
        if (!this.export.IsEmpty) right.Children.Add(ExportMenu());
        foreach (var element in trailing ?? []) right.Children.Add(element);
        right.VerticalAlignment = VerticalAlignment.Center;
        CaptionArea.KeepClear(right);
        var row = new Grid { Height = 48, Padding = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(backLink);
        Grid.SetColumn(right, 2);
        row.Children.Add(right);
        Content = row;
    }

    private FrameworkElement ExportMenu()
    {
        var menu = new Dropdown("Export", new ExportFace(),
            () => export.Items.Select(i => new DropdownItem(i.Id, i.Title, SystemImage: i.Symbol)).ToList(),
            choice => { if (choice is PageExport.Choice c) Chosen(c); }, listWidth: 200);
        menu.Help(export.Markdown is null ? "Show the session's folder" : "Export this page, or show the session's folder");
        AutomationProperties.SetName(menu, "Export page");
        return menu;
    }

    private void Chosen(PageExport.Choice choice)
    {
        switch (choice)
        {
            // After the click that chose it: a save picker runs its own loop, which shouldn't start inside the list's button.
            case PageExport.Choice.Markdown:
                if (export.Markdown is { } markdown) DispatcherQueue.TryEnqueue(() => markdown());
                break;
            case PageExport.Choice.Finder:
                if (export.Folder is { } folder) _ = Launcher.LaunchFolderPathAsync(folder);
                break;
        }
    }
}
#endif
