namespace OpenGrind.Core;

/// A place in a project's file: where a jump left from, or went to. The line is 1-based, the column 0-based in UTF-16 units, as the editor
/// page counts them. `Name` is the name that was there, when one was (a jump's ends, a use Find usages listed): if edits move it before the
/// place is opened, the editor finds it again nearby.
public sealed record CodePlace(string Path, int Line, int Column, string? Name = null);

/// Back and Forward through a room's jumps (Go to definition, a Search view or Find usages line clicked), as an IDE keeps them: a jump keeps
/// where it left from and clears what Back had stepped over; Back and Forward each keep where they were, for the other.
public sealed record NavigationHistory
{
    /// The places Back goes to, the most recent last.
    public List<CodePlace> Back { get; private set; } = [];
    /// The places Forward goes to, the next last.
    public List<CodePlace> Forward { get; private set; } = [];

    /// The most places kept each way; the oldest go first.
    public const int Limit = 50;

    public NavigationHistory() { }

    public bool CanGoBack => Back.Count > 0;
    public bool CanGoForward => Forward.Count > 0;

    /// A jump from `from` to `to`. A jump to where it already is keeps nothing.
    public void Jumped(CodePlace from, CodePlace to)
    {
        if (from == to) return;
        Push(from, Back);
        Forward = [];
    }

    /// Where Back goes from `current`, which Forward then comes back to; null when there is nowhere.
    public CodePlace? GoBack(CodePlace current)
    {
        if (Back.Count == 0) return null;
        var place = Back[^1];
        Back.RemoveAt(Back.Count - 1);
        Push(current, Forward);
        return place;
    }

    /// Where Forward goes from `current`, which Back then comes back to; null when there is nowhere.
    public CodePlace? GoForward(CodePlace current)
    {
        if (Forward.Count == 0) return null;
        var place = Forward[^1];
        Forward.RemoveAt(Forward.Count - 1);
        Push(current, Back);
        return place;
    }

    /// A file was deleted: no step goes to it.
    public void Forget(string path)
    {
        Back.RemoveAll(p => p.Path == path);
        Forward.RemoveAll(p => p.Path == path);
    }

    /// A file was renamed: its steps go to its new name.
    public void Renamed(string from, string to)
    {
        Back = [.. Back.Select(p => p.Path == from ? p with { Path = to } : p)];
        Forward = [.. Forward.Select(p => p.Path == from ? p with { Path = to } : p)];
    }

    private static void Push(CodePlace place, List<CodePlace> list)
    {
        if (list.Count > 0 && list[^1] == place) return;
        list.Add(place);
        if (list.Count > Limit) list.RemoveRange(0, list.Count - Limit);
    }
}
