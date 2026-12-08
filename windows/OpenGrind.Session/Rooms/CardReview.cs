namespace OpenGrind.Session;

/// Review in Explore's Fundamentals: the cards you have marked, in the order they come back. Didn't know first, then Partly, then the
/// ones you knew. Each group starts with the card marked longest ago.
public static class CardReview
{
    public sealed record Shelf(CardMark Mark, List<string> Ids);

    /// `ids` are the cards the catalog has: a mark left from a card that was removed doesn't come back. A group with nothing in it isn't there.
    public static List<Shelf> Shelves(Dictionary<string, CardMarkRecord> marks, HashSet<string> among)
    {
        var shelves = new List<Shelf>();
        foreach (var mark in new[] { CardMark.Not, CardMark.Partly, CardMark.Knew })
        {
            var found = marks.Values
                .Where(m => m.Mark == mark && among.Contains(m.QuestionID))
                .OrderBy(m => m.At).ThenBy(m => m.QuestionID, StringComparer.Ordinal)
                .Select(m => m.QuestionID).ToList();
            if (found.Count > 0) shelves.Add(new Shelf(mark, found));
        }
        return shelves;
    }
}
