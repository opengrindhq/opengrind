using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

public sealed partial class ProblemLibrary
{
    /// The `board` key of a question's page, for the command line, or null when it has none.
    public BoardData? BoardData(string id)
    {
        if (!DossierInvariants.IsSlug(id) || CatalogFile(id) is not { } file) return null;
        try
        {
            return DossierJson.Read<LibraryBoardPage>(System.IO.File.ReadAllBytes(file)).Board;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            return null;
        }
    }
}

/// A question's page with every key but `board` skipped.
internal sealed record LibraryBoardPage
{
    public BoardData? Board { get; set; }
}
