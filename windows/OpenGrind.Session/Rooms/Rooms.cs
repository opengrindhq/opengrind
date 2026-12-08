// `RoomsCatalog` (a folder of files, for tests, read through `ProblemLibrary`) has no twin: Windows reads catalog.db, and its tests build one.
using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Dossier;

namespace OpenGrind.Session;

/// A story question as published: the prompt, follow-ups and rubric.
public sealed record StoryQuestion
{
    public sealed record FollowUp(string Ask, string ListenFor);
    public sealed record RubricRow(string Skill, string Strong, string Weak);

    public string Id { get; set; }
    public string Title { get; set; }
    public string Statement { get; set; }
    public List<string> Themes { get; set; }
    public List<FollowUp> FollowUps { get; set; }
    public List<RubricRow> Rubric { get; set; }
    public Difficulty Difficulty { get; set; }

    public StoryQuestion(string id, string title, string statement, List<string> themes, List<FollowUp> followUps, List<RubricRow> rubric, Difficulty difficulty)
    {
        Id = id; Title = title; Statement = statement; Themes = themes; FollowUps = followUps; Rubric = rubric; Difficulty = difficulty;
    }

    public bool Equals(StoryQuestion? other) =>
        other is not null && Id == other.Id && Title == other.Title && Statement == other.Statement && Themes.SequenceEqual(other.Themes) &&
        FollowUps.SequenceEqual(other.FollowUps) && Rubric.SequenceEqual(other.Rubric) && Difficulty == other.Difficulty;

    public override int GetHashCode() => HashCode.Combine(Id, Title, Statement, Difficulty);
}

/// A card as published. The card's panel shows the answer only after Reveal.
public sealed record Card(string Id, string Title, string Statement, string Answer, List<string> Points, string Theme, Difficulty Difficulty);

public static class RoomsDossierExtensions
{
    extension(ProblemDossier)
    {
        /// A card as help's engine takes it: its question, with the model answer and key points for the mentors.
        public static ProblemDossier CardOf(Card card, List<string>? topics = null) =>
            ProblemDossier.ForTalk(card.Id, card.Title, card.Difficulty, card.Statement, TalkNotes.Card(card.Answer, card.Points), topics);

        /// A story question as help's engine takes it: its prompt, with the follow-ups and what a strong answer shows.
        public static ProblemDossier StoryOf(StoryQuestion question, List<string>? topics = null) =>
            ProblemDossier.ForTalk(question.Id, question.Title, question.Difficulty, question.Statement,
                TalkNotes.Story(question.FollowUps.Select(f => new TalkNotes.FollowUp(f.Ask, f.ListenFor)).ToList(),
                                question.Rubric.Select(r => new TalkNotes.RubricRow(r.Skill, r.Strong, r.Weak)).ToList()), topics);
    }
}

/// Where the rooms read their questions: the catalog database in the app, a folder of files in tests.
public interface IRoomsSource
{
    StoryQuestion Story(string id);
    Card Card(string id);
}

public sealed partial class CatalogRepository : IRoomsSource
{
    public StoryQuestion Story(string id)
    {
        if (Page(id) is not { } page) throw new ProblemLibraryError.NotFound(id);
        return JsonSerializer.Deserialize(page, SessionJson.Default.StoryQuestion) ?? throw new ProblemLibraryError.NotFound(id);
    }

    public Card Card(string id)
    {
        if (Page(id) is not { } page) throw new ProblemLibraryError.NotFound(id);
        return JsonSerializer.Deserialize(page, SessionJson.Default.Card) ?? throw new ProblemLibraryError.NotFound(id);
    }
}
