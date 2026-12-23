using OpenGrind.Session;

namespace OpenGrind.App;

/// The name New list is filling in. It is the suggested one, which follows the picks, until the person types their own. A value, so that is
/// tested without a window.
public sealed record ListNameDraft
{
    public string Name { get; private set; } = "";
    private string suggested = "";
    private bool isOwn;

    /// What the empty field says: the name the list gets if nothing is typed, or that one is needed.
    public string Prompt => suggested.Length == 0 ? "Name your list" : suggested;

    /// The field's text. Emptied, the name goes back to following the picks.
    public void Type(string text)
    {
        isOwn = text.Trim().Length > 0;
        Name = isOwn ? text : suggested;
    }

    public void Suggest(string text)
    {
        suggested = text;
        if (!isOwn) Name = text;
    }
}

public static class ListNameWords
{
    public const string Taken = "Another list has this name.";

    /// The line above a sheet's name field. A space when the name is free, which keeps the line's height so the field doesn't move. An empty name needs no
    /// note: the field's prompt says it.
    public static string Note(bool isTaken) => isTaken ? Taken : " ";
}

/// Return with words in a sheet's search box is part of searching: it can't make the list or the goal. Anywhere else in the sheet, an empty search box
/// included, it confirms. Picking a row ends that search, so Return is then the main button, with the box still ready for the next search.
public static class SheetKeys
{
    public static bool Confirm(bool searchHasFocus, string query, bool rowPicked) =>
        !(searchHasFocus && !rowPicked && query.Trim().Length != 0);
}

/// What New list and Bring in another list say of the picks.
public sealed partial class CombineListsSheet
{
    /// The line under the lists: how many questions the picks come to, each counted once, and what happens to those in more than one of
    /// them. `held` is how many of them the list being added to already has.
    public static (string Lead, string Remainder) TallyWords(int questions, int repeats, int picks, bool adding, int held = 0)
    {
        if (picks == 0) return ("", adding ? "Pick at least one list." : "Nothing picked. It starts empty.");
        if (adding)
        {
            if (questions == 0) return ("Nothing new to add.", "Your list already has these.");
            return ($"{questions:N0} to add.", held == 0 ? "" : held == 1 ? "1 is there already." : $"{held:N0} are there already.");
        }
        var lead = Format.Count(questions, "question") + ".";
        // One list alone has nothing to appear twice in.
        if (repeats == 0) return (lead, picks > 1 ? "None appear twice." : "");
        // In three lists or more a question can be there three times, so "twice" would be wrong.
        if (picks > 2) return (lead, $"{Format.Count(repeats, "repeat")}, each kept once.");
        return (lead, repeats == 1 ? "1 appears twice and is kept once." : $"{repeats:N0} appear twice and are kept once.");
    }

    /// What is said of the new list. A list being added to is no copy, and its sheet already says that questions are copied.
    public static string? CopyNote(List<string> picks, bool adding)
    {
        if (adding || picks.Count == 0) return null;
        return ListMaking.CopyNote(picks.Count == 1 ? picks[0] : "these lists");
    }

    /// Over the lists to pick from.
    public static string PicksHeading(string? into) => into is null ? "Start from other lists" : $"Their questions are copied into {into}";
}
