namespace OpenGrind.App;

/// Where the library is: a section, the pages pushed in it, the report open in History, the Settings pane, and what the page on top had chosen (its
/// tab, its level, its filters). Treated as a value: a change is a copy (`with`), with any list it changes copied too.
public sealed record LibraryPlace
{
    public AppModel.Section Section { get; init; }
    public List<AppModel.Route> Path { get; init; }
    /// History's open reports, the last on screen. Only History has them.
    public List<string> Reports { get; init; }
    /// Only Settings has one.
    public SettingsPane? SettingsPane { get; init; }
    /// What the page on top had chosen, so coming back finds it as it was. Not part of which place it is.
    public Dictionary<string, string> Memo { get; init; }
    /// Explore's list as this place left it. Explore's own pages always have it; another page only when a card opened from it changed the list.
    public ExploreChoices? Explore { get; init; }

    public LibraryPlace(AppModel.Section section, List<AppModel.Route>? path = null, List<string>? reports = null, SettingsPane? settingsPane = null,
                        Dictionary<string, string>? memo = null, ExploreChoices? explore = null)
    {
        Section = section;
        Path = path is null ? [] : [.. path];
        Reports = section == AppModel.Section.History && reports is not null ? [.. reports] : [];
        SettingsPane = section == AppModel.Section.Settings ? settingsPane : null;
        Memo = memo is null ? [] : new Dictionary<string, string>(memo);
        Explore = explore;
    }

    /// The same place with the lists copied, for a change to one of them.
    public LibraryPlace Copy() => new(Section, Path, Reports, SettingsPane, Memo, Explore);

    /// Whether two places show the same page, whatever was chosen on it. Explore showing another list isn't the same page: Back returns to the list you left.
    public bool IsSame(LibraryPlace other) =>
        Section == other.Section && Path.SequenceEqual(other.Path) && Reports.SequenceEqual(other.Reports) && SettingsPane == other.SettingsPane && !ShowsAnotherList(other);

    /// Whether both places are one section's first page, whatever is chosen or open on it: moving between them leaves the page on screen.
    public bool IsSameFirstPage(LibraryPlace other) =>
        Section == other.Section && Path.Count == 0 && other.Path.Count == 0 && Reports.Count == 0 && other.Reports.Count == 0;

    private bool ShowsAnotherList(LibraryPlace other) =>
        Section == AppModel.Section.Explore && Path.Count == 0 && Explore is { } explore && other.Explore is { } theirs && !explore.IsSameList(theirs);

    /// The page on screen at this place: the last pushed page, else the open report.
    public AppModel.Route? Top => Path.Count > 0 ? Path[^1] : null;

    /// Everything, the memo and Explore's list included: what `==` means for the Mac's value.
    public bool Equals(LibraryPlace? other) =>
        other is not null && Section == other.Section && Path.SequenceEqual(other.Path) && Reports.SequenceEqual(other.Reports) && SettingsPane == other.SettingsPane
        && Memo.Count == other.Memo.Count && Memo.All(m => other.Memo.TryGetValue(m.Key, out var v) && v == m.Value) && Equals(Explore, other.Explore);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Section);
        foreach (var route in Path) hash.Add(route);
        foreach (var report in Reports) hash.Add(report);
        hash.Add(SettingsPane);
        return hash.ToHashCode();
    }
}

/// The way back and the way forward through the library. Every move records where the person was; Back returns there exactly, and
/// Forward undoes a Back. A move from the sidebar starts a new trail. Pure, so its rules are tested without a window.
public sealed class NavigationTrail
{
    /// Enough for any session; the oldest steps go first.
    public const int Limit = 64;

    private readonly List<LibraryPlace> back = [];
    private readonly List<LibraryPlace> forward = [];

    public IReadOnlyList<LibraryPlace> Back => back;
    public IReadOnlyList<LibraryPlace> Forward => forward;

    public LibraryPlace? Previous => back.Count > 0 ? back[^1] : null;
    public LibraryPlace? Next => forward.Count > 0 ? forward[^1] : null;

    /// A move from `here` to `there`: `here` goes on the way back and the way forward is dropped, as in a browser. Staying on the same page records
    /// nothing.
    public void Move(LibraryPlace here, LibraryPlace there)
    {
        if (here.IsSame(there)) return;
        back.Add(here);
        if (back.Count > Limit) back.RemoveRange(0, back.Count - Limit);
        forward.Clear();
    }

    /// The place to show for Back, with `here` kept for Forward; null when there is no way back.
    public LibraryPlace? StepBack(LibraryPlace here)
    {
        if (back.Count == 0) return null;
        var target = back[^1];
        back.RemoveAt(back.Count - 1);
        forward.Add(here);
        return target;
    }

    /// The place to show for Forward, with `here` kept for Back; null when nothing was undone.
    public LibraryPlace? StepForward(LibraryPlace here)
    {
        if (forward.Count == 0) return null;
        var target = forward[^1];
        forward.RemoveAt(forward.Count - 1);
        back.Add(here);
        return target;
    }

    /// The page a room over `place` was started from, when starting it put the question's page on top and that page is still Back's step
    /// (`AppModel.RoomOrigin`). Null when the room was opened on `place` itself.
    public LibraryPlace? RoomOrigin(LibraryPlace? startedFrom, LibraryPlace place) =>
        startedFrom is not null && place.Top is { IsAnsweredPage: true } && Previous is { } previous && previous.IsSame(startedFrom) ? previous : null;

    /// Where Back goes from a room over `place`, whatever room it is.
    public LibraryPlace UnderRoom(LibraryPlace? startedFrom, LibraryPlace place) => RoomOrigin(startedFrom, place) ?? place;

    public void Clear()
    {
        back.Clear();
        forward.Clear();
    }

    /// Changes every recorded place (a post that got its server id, a page that is gone), then drops places that became the page next to them or the one
    /// on screen (`current`), so Back never lands on the page it leaves.
    public void Rewrite(LibraryPlace current, Func<LibraryPlace, LibraryPlace> change)
    {
        var newBack = Collapsed([.. back.Select(p => change(p.Copy())), current]);
        var newForward = Collapsed([.. forward.Select(p => change(p.Copy())), current]);
        back.Clear();
        back.AddRange(newBack.Take(newBack.Count - 1));
        forward.Clear();
        forward.AddRange(newForward.Take(newForward.Count - 1));
    }

    /// Takes a page that is gone (a deleted list or post) out of every recorded place: a place that showed it shows what was under it.
    public void Remove(AppModel.Route route, LibraryPlace current) => Rewrite(current, place =>
    {
        var index = place.Path.IndexOf(route);
        return index < 0 ? place : place with { Path = [.. place.Path.Take(index)] };
    });

    /// Takes a report that is gone out of every recorded place.
    public void RemoveReport(string id, LibraryPlace current) => Rewrite(current, place =>
    {
        var index = place.Reports.IndexOf(id);
        return index < 0 ? place : place with { Reports = [.. place.Reports.Take(index)] };
    });

    /// Neighbours that are the same page become one; the last of a run is kept, with its memo.
    private static List<LibraryPlace> Collapsed(List<LibraryPlace> places)
    {
        var output = new List<LibraryPlace>();
        foreach (var place in places)
        {
            if (output.Count > 0 && output[^1].IsSame(place)) output[^1] = place; else output.Add(place);
        }
        return output;
    }

    public bool Equals(NavigationTrail? other) => other is not null && back.SequenceEqual(other.back) && forward.SequenceEqual(other.forward);
    public override bool Equals(object? obj) => Equals(obj as NavigationTrail);
    public override int GetHashCode() => HashCode.Combine(back.Count, forward.Count);
}
