using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// What help knows of a question answered in words alone: a Fundamentals card, with its model answer, or
/// a Behavioural story question, with its follow-ups and what a strong answer shows. Help is the only session on one.
public sealed record TalkNotes
{
    [JsonConverter(typeof(RawEnum<KindType>))]
    public enum KindType { Card, Story }

    [JsonRequired] public KindType Kind { get; set; }
    /// A card's model answer, which the person sees only once they reveal it. Empty for a story question.
    [JsonRequired] public string Answer { get; set; }
    [JsonRequired] public List<string> Points { get; set; }
    /// A story question's follow-ups. Empty for a card.
    [JsonRequired] public List<FollowUp> FollowUps { get; set; }
    /// What a strong story shows. Empty for a card.
    [JsonRequired] public List<RubricRow> Rubric { get; set; }

    public TalkNotes(KindType kind, string answer, List<string> points, List<FollowUp> followUps, List<RubricRow> rubric)
    {
        Kind = kind; Answer = answer; Points = points; FollowUps = followUps; Rubric = rubric;
    }

    public sealed record FollowUp
    {
        [JsonRequired] public string Ask { get; set; }
        [JsonRequired] public string ListenFor { get; set; }
        public FollowUp(string ask, string listenFor) { Ask = ask; ListenFor = listenFor; }
    }

    public sealed record RubricRow
    {
        [JsonRequired] public string Skill { get; set; }
        [JsonRequired] public string Strong { get; set; }
        [JsonRequired] public string Weak { get; set; }
        public RubricRow(string skill, string strong, string weak) { Skill = skill; Strong = strong; Weak = weak; }
    }

    public static TalkNotes Card(string answer, List<string> points) => new(KindType.Card, answer, points, [], []);

    public static TalkNotes Story(List<FollowUp> followUps, List<RubricRow> rubric) => new(KindType.Story, "", [], followUps, rubric);

    /// A story as its fields hold it, labelled as the page labels them: what help's engine is fed as the work, in place of code.
    /// Empty when nothing is written.
    public static string StoryText(string title, string situation, string action, string result)
    {
        (string Label, string Text)[] parts = [("What was happening", situation), ("What you did", action), ("What came of it", result)];
        if (new[] { title }.Concat(parts.Select(p => p.Text)).All(t => t.Trimmed.Length == 0)) return "";
        var name = title.Trimmed.Length == 0 ? new List<string>() : [$"Name: {title.Trimmed}"];
        return string.Join("\n\n", name.Concat(parts.Select(p => $"{p.Label}:\n{(p.Text.Trimmed.Length == 0 ? "(empty)" : p.Text.Trimmed)}")));
    }
}

/// A card or story question set up for anything but help: there is no lesson or interview on one.
public sealed class TalkIsHelpOnly() : Exception("Cards and story questions have help only: no lesson or interview.")
{
    public override bool Equals(object? obj) => obj is TalkIsHelpOnly;
    public override int GetHashCode() => 0;
}

public static class TalkNotesExtensions
{
    extension(ProblemDossier)
    {
        /// A card or story question as help's engine takes it: the question and its notes, nothing to run (Swift's `.talk(…)`).
        public static ProblemDossier ForTalk(string id, string title, Difficulty difficulty, string statement, TalkNotes notes,
                                             List<string>? topics = null) =>
            new ProblemDossier(
                id: id, title: title, difficulty: difficulty, topics: topics ?? [], statement: statement, examples: [], constraints: [],
                // The engine and the session store want a signature; nothing ever calls it.
                signature: new Signature.Function(new FunctionSignature(name: "talk", @params: [], returns: new ValueType.Void())),
                clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [], tests: [], followUps: [],
                timePlan: new TimePlan(intro: 1, clarify: 1, approach: 10, coding: 10, testing: 1, followUps: 1, wrapUp: 1), rubric: [],
                neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "catalog")
            { Talk = notes };
    }
}
