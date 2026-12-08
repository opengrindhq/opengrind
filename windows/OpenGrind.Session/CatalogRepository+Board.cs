using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session;

public sealed partial class CatalogRepository
{
    /// The `board` key of a question's page, read again and decoded alone, or null when the page has none or holds
    /// board data newer than this app reads. The rest of the page is skipped, so the board never rides on `ProblemDossier`.
    public BoardData? BoardData(string id)
    {
        if (Page(id) is not { } page) return null;
        try
        {
            var parsed = JSONValue.Parse(page);
            if (parsed["board"] is not { } board || board is JSONValue.Null) return null;
            return JsonSerializer.Deserialize(JsonSerializer.SerializeToUtf8Bytes(board, CoreJson.Default.JSONValue), CoreJson.Default.BoardData);
        }
        catch { return null; }
    }
}
