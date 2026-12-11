using Avalonia.Controls;
using Avalonia.Layout;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A project room's Search view and Go to file state (full `ProjectSearchPanel` and `QuickOpenPalette` expand in Task 5).
public sealed class ProjectFinder : Observable
{
    public enum ColumnType { Files, Search, Changes }

    private ColumnType column = ColumnType.Files;
    private string? diffPath;
    private string? revertAsked;
    private string? revertProblem;
    private ProjectSearch.Results results = new();
    private int focusRequest;
    private string? usagesOf;
    private int queryRequest;
    private bool quickOpenShown;

    public ColumnType Column { get => column; set => Set(ref column, value); }
    public bool ShowsSearch { get => Column == ColumnType.Search; set => Column = value ? ColumnType.Search : ColumnType.Files; }
    public string? DiffPath { get => diffPath; set => Set(ref diffPath, value); }
    public string? RevertAsked { get => revertAsked; set => Set(ref revertAsked, value); }
    public string? RevertProblem { get => revertProblem; set => Set(ref revertProblem, value); }
    public string Query { get; set; } = "";
    public ProjectSearch.Options Options { get; set; } = new();
    public ProjectSearch.Results Results { get => results; private set => Set(ref results, value); }
    public HashSet<string> Folded { get; } = [];
    public string? Opened { get; set; }
    public int FocusRequest { get => focusRequest; set => Set(ref focusRequest, value); }
    public string? UsagesOf { get => usagesOf; private set => Set(ref usagesOf, value); }
    public int QueryRequest { get => queryRequest; set => Set(ref queryRequest, value); }
    public bool QuickOpenShown { get => quickOpenShown; set => Set(ref quickOpenShown, value); }
    public string QuickQuery { get; set; } = "";
    public int QuickSelection { get; set; }

    public const double SearchWidth = 272;
    private int searchID;

    public async Task Search(Dictionary<string, string> files)
    {
        if (UsagesOf is not null) return;
        searchID += 1;
        var id = searchID;
        var query = Query;
        var options = Options;
        var found = await Task.Run(() => ProjectSearch.Run(query, options, files));
        if (id == searchID) Results = found;
    }

    public void ShowUsages(string name, ProjectSearch.Results found)
    {
        searchID += 1;
        Folded.Clear();
        Opened = null;
        UsagesOf = name;
        Results = found;
    }

    public void CloseUsages()
    {
        if (UsagesOf is null) return;
        UsagesOf = null;
        Results = new ProjectSearch.Results();
    }

    public List<string> QuickList(BuildFiles files)
    {
        var all = files.Project.Files.Keys.Order(StringComparer.Ordinal).ToList();
        var open = files.OpenFiles.Where(files.Project.Files.ContainsKey).ToList();
        return QuickOpen.Rank(QuickQuery, [.. open, .. all.Where(p => !open.Contains(p))]);
    }
}

/// The column's switch: Files, Search or Changes, as an editor's side bar has them.
public static class ProjectColumnSwitch
{
    public static Control Make(ProjectFinder finder, Action changed)
    {
        var files = new IconButton("doc.on.doc", "Files", () => { finder.Column = ProjectFinder.ColumnType.Files; changed(); }, help: "Files",
            isOn: finder.Column == ProjectFinder.ColumnType.Files, size: 24, iconSize: 11.5);
        var search = new IconButton("magnifyingglass", "Search", () =>
        {
            finder.ShowsSearch = true;
            finder.FocusRequest += 1;
            changed();
        }, help: "Search in files (Ctrl+Shift+F)", isOn: finder.Column == ProjectFinder.ColumnType.Search, size: 24, iconSize: 11.5);
        var changes = new IconButton("plusminus", "Changes", () => { finder.Column = ProjectFinder.ColumnType.Changes; changed(); },
            help: "Your changes since the start", isOn: finder.Column == ProjectFinder.ColumnType.Changes, size: 24, iconSize: 11.5);
        var row = Ui.Row(2, files, search, changes);
        row.VerticalAlignment = VerticalAlignment.Center;
        return row;
    }
}
