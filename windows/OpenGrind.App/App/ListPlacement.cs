using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A question in a list with the groups it sits under ("Arrays", "Running extremes").
public sealed record ListPlacement(CatalogLists.Item Item, List<string> Groups)
{
    public bool Equals(ListPlacement? other) => other is not null && Item == other.Item && Groups.SequenceEqual(other.Groups);

    public override int GetHashCode() => HashCode.Combine(Item, Groups.Count == 0 ? 0 : Groups[0].GetHashCode());
}
