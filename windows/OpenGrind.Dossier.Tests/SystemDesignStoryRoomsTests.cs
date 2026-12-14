using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// What Learn, Interview and Practice read from a story question: its written lesson, interview, practice and words, made into the
/// dossier the engine takes.
public class SystemDesignStoryRoomsTests
{
    private const string Page = """
{"id": "hld-views", "title": "View Counter", "track": "hld", "category": "counting", "difficulty": "medium",
 "statement": "Count views.",
 "story": {"format": 1, "wayIn": "grow-by-pressure",
   "sections": [
     {"id": "question", "kind": "question", "title": "The question", "html": "<p>Count views.</p>", "figures": []},
     {"id": "one-table", "kind": "step", "title": "Step 1: Count every view", "number": 1, "map": "one-table", "idea": "One row per page.",
      "think": "What's simplest?", "exit": "Why does it work?", "html": "<p>One row.</p><figure><svg><text>x</text></svg><figcaption>The map</figcaption></figure>", "figures": []},
     {"id": "batch", "kind": "step", "title": "Step 2: Add up views in memory", "number": 2, "map": "batch",
      "think": "How do we write less?", "exit": "Why fewer writes?", "html": "<p>Add up.</p>", "figures": []},
     {"id": "read-cache", "kind": "step", "title": "Step 3: Serve from a cache", "number": 3, "map": "batch",
      "think": "Every load?", "html": "<table><tr><td>a</td><td>b</td></tr></table>", "figures": []}],
   "map": {"figure": "diagram", "stages": ["one-table", "batch"]},
   "levels": {"mid": "Counts.", "senior": "Batches.", "staff": "Restarts."},
   "checkYourself": [],
   "numbers": [{"id": "peak", "label": "Views at peak", "kind": "assumption", "value": 200000, "text": "200K views/s", "said": "200 thousand views a second", "unit": "views/s"},
               {"id": "writes", "label": "Writes a second", "kind": "formula", "value": 200, "text": "200 writes/s", "unit": "writes/s", "worked": "200K / 1,000"},
               {"id": "extra", "label": "An aside", "kind": "formula", "value": 1, "text": "1", "unit": "", "aside": true}],
   "terms": [{"id": "counter-row", "name": "counter row", "plain": "a row that holds one running count", "step": "one-table"},
             {"id": "batching", "name": "batching", "plain": "adding up before one write", "step": "batch", "also": ["batched writes"], "held_back": true, "say_instead": "writing less often"}],
   "lesson": {"steps": [
       {"step": "one-table", "frame": "Start simple.", "ask": "Simplest way?", "answers": {"right": ["One row per page"]}, "hint": "One row.",
        "beats": [{"say": "Each view adds one.", "board": "map@one-table", "note": "view → +1"}], "term": "counter-row"},
       {"step": "batch", "frame": "Too many writes.", "ask": "Write less?", "answers": {"right": ["Add up"], "wrong": [{"says": "A bigger database", "breaks": "none takes it", "shows": "load"}]},
        "hint": "Wait a second?", "beats": [{"say": "Add up a second.", "board": "map@batch"}, {"say": "Timeline.", "board": "late@two-clocks"}], "term": "batching"},
       {"step": "read-cache", "frame": "Pages are slow.", "ask": "Every load?", "answers": {"right": ["A cache"]}, "hint": "Totals change slowly.",
        "beats": [{"say": "Read a cache.", "board": "map@read-cache"}]}],
     "recap": [{"say": "Added up, then written.", "board": "map@final"}]},
   "interview": {"opening": "Design a view counter.",
     "clarifications": [{"ask": "How fresh?", "answer": "A minute.", "shows": "load"}],
     "path": [{"phase": "Scope", "minutes": 5, "steps": []}, {"phase": "The design", "minutes": 20, "steps": ["one-table", "batch"]}],
     "probes": [{"step": "batch", "first": "What happens at peak?", "push": ["And a crash?", "And a restart?"], "good": "Adds up in memory."}],
     "wrong_roads": [{"says": "One write per view", "exposes": "The database can't keep up.", "shows": "map@batch"}],
     "rubric": [{"dimension": "architecture", "strong": "Adds up.", "weak": "A write per view.", "level": {"senior": "Without a push."}},
                {"dimension": "nonsense", "strong": "x", "weak": "y"}],
     "notes": "Let them size it."},
   "practice": {"brief": "Design a view counter.", "plan": [{"part": "Design", "minutes": 25}],
     "checkpoints": [{"id": "peak", "case": "At peak, 200K views/s arrive.", "passes": "It writes far less.", "steps": ["batch"], "hints": ["Look at the writes.", "Could a server wait?", "Add up, then write."]}],
     "self_check": {"mid": ["I counted."], "senior": [], "staff": []}}}}
""";

    private static SystemDesignQuestion Question() => SystemDesignQuestion.Decode(Encoding.UTF8.GetBytes(Page));

    /// A picture reference names the board's figure, and the map at a step without a stage of its own is the stage before.
    [Fact]
    public void Pictures()
    {
        var story = Question().Story!;
        Assert.True(story.HasRooms);
        Assert.True(story.FigureName("map@one-table") == "diagram:one-table" && story.FigureName("map@read-cache") == "diagram:batch");
        Assert.Equal("diagram:batch", story.FigureName("map@final"));   // no final stage: the last one
        Assert.True(story.FigureName("late@two-clocks") == "late:two-clocks" && story.FigureName("load") == "load");
        Assert.Null(story.FigureName("map@question"));   // before the map has a stage
    }

    /// The written lesson becomes the teacher's notes, each step with its map stage last.
    [Fact]
    public void Lesson()
    {
        var teaching = Question().InterviewDossier()!.Teaching!;
        Assert.True(teaching.IsStory && teaching.Lesson.Count == 3);
        var first = teaching.Lesson[0].Story!;
        Assert.True(first.Title == "Count every view" && first.Frame == "Start simple." && first.Exit == "Why does it work?");
        Assert.True(first.Term?.Name == "counter row" && first.Map == "diagram:one-table");
        Assert.Equal("They can answer: Why does it work?", teaching.Lesson[0].Goal);
        Assert.Equal(["late:two-clocks", "load", "diagram:batch"], teaching.Lesson[1].Figures!);
        Assert.Equivalent(new List<StoryWrongAnswer> { new("A bigger database", "none takes it", "load") }, teaching.Lesson[1].Story!.Wrong, strict: true);
        Assert.True(teaching.Lesson[2].Figures!.SequenceEqual(["diagram:batch"]) && teaching.Lesson[2].Story!.Exit is null && teaching.Lesson[2].Goal == "A cache");
        Assert.Equivalent(new List<StoryBeat> { new("Added up, then written.", "diagram:batch") }, teaching.Recap, strict: true);
        Assert.Equal(["counter row", "batching"], teaching.Terms!.Select(t => t.Name));
    }

    /// The interview, the checkpoints' hints and the words make the interviewer's dossier.
    [Fact]
    public void Interview()
    {
        var d = Question().InterviewDossier("High-level design")!;
        Assert.Equivalent(new List<Clarification> { new("How fresh?", "A minute.", figures: ["load"]) }, d.Clarifications, strict: true);
        Assert.Equal(["Count every view", "Add up views in memory", "Serve from a cache"], d.SolutionLadder.Select(s => s.Name));
        Assert.Equal(["One row per page.", "Too many writes.", "Pages are slow."], d.SolutionLadder.Select(s => s.Idea));
        Assert.Equal([false, false, true], d.SolutionLadder.Select(s => s.Optimal));
        Assert.True(d.WrongApproaches[0].Idea == "One write per view" && d.WrongApproaches[0].Figures!.SequenceEqual(["diagram:batch"]));
        Assert.True(d.Hints.Select(h => h.Level).SequenceEqual([1, 2, 3]) && d.Hints[0].When == "At peak, 200K views/s arrive.");
        Assert.Equal(["batching"], d.NeverReveal);
        Assert.Equivalent(new List<SafeWord> { new("batching", "writing less often") }, d.SafeWords, strict: true);
        Assert.Equal(["counter row", "batching", "batched writes"], d.Vocabulary);
        Assert.Equivalent(new List<RubricItem> { new(RubricDimension.Architecture, "Adds up. Senior: Without a push.", "A write per view.") }, d.Rubric, strict: true);
        Assert.Equal(["Views at peak: 200 thousand views a second"], d.Design!.Scale);
        Assert.Equivalent(new List<FollowUp> { new("What happens at peak?", "Adds up in memory.", push: "And a crash? Then: And a restart?") }, d.Design.DeepDives, strict: true);
        Assert.Equal("High-level design", d.Design.Track);
        var notes = d.InterviewerNotes;
        Assert.StartsWith("Let them size it.\n\nOpen with: Design a view counter.\n\nGive no answer of theirs away", notes, StringComparison.Ordinal);
        Assert.Contains("- Scope, about 5 min\n- The design, about 20 min: Count every view; Add up views in memory", notes, StringComparison.Ordinal);
        Assert.Contains("What each level reaches:\n- Mid: Counts.\n- Senior: Batches.\n- Staff: Restarts.", notes, StringComparison.Ordinal);
        var reference = d.Design.ReferenceDesign;
        Assert.True(reference.Contains("## Step 1: Count every view\nOne row.\nThe map", StringComparison.Ordinal)
                    && !reference.Contains("<svg", StringComparison.Ordinal) && !reference.Contains("x\n", StringComparison.Ordinal));
        Assert.Contains("a | b |", reference, StringComparison.Ordinal);
    }

    /// A story without its lesson and interview has no rooms.
    [Fact]
    public void NoRooms()
    {
        var q = Question();
        q.Story!.Interview = null;
        Assert.True(!q.Story.HasRooms && q.InterviewDossier() is null);
    }
}
