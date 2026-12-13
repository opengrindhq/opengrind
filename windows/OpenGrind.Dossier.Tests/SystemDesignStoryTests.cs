using System.Text;

namespace OpenGrind.Dossier.Tests;

/// A question written as a story, as `q/<id>.json` carries it (`formats/story.schema.json`).
public class SystemDesignStoryTests
{
    private const string Page = """
        {"id": "hld-views", "title": "View Counter", "track": "hld", "category": "counting", "difficulty": "medium",
         "statement": "Count views.",
         "story": {"format": 1, "wayIn": "grow-by-pressure",
           "sections": [
             {"id": "question", "kind": "question", "title": "The question", "html": "<p>Count views.</p>", "figures": []},
             {"id": "one-table", "kind": "step", "title": "Step 1: Count every view", "number": 1, "map": "one-table",
              "think": "What's simplest?", "exit": "Why does it work?",
              "html": "<p class=\"think\"><b>Think first.</b> What's simplest?</p><div class=\"after-think\"><p>One row.</p></div>",
              "figures": [{"id": "diagram", "group": "one-table", "n": 1}]},
             {"id": "final", "kind": "final", "title": "The final design", "map": null, "html": "", "figures": []},
             {"id": "go-deeper", "kind": "go-deeper", "title": "Go deeper", "html": "", "figures": []},
             {"id": "restart", "kind": "deeper", "title": "A server restarts", "html": "<p>Lost a second.</p>", "figures": []}],
           "map": {"figure": "diagram", "stages": ["one-table"]},
           "levels": {"mid": "Counts.", "senior": "Batches.", "staff": "Restarts."},
           "checkYourself": [{"step": "one-table", "question": "Why does it work?"}],
           "numbers": [], "terms": [], "lesson": {"steps": []}}}
        """;

    /// The story decodes beside the question, and what the reader doesn't read is left alone.
    [Fact]
    public void Decodes()
    {
        var q = SystemDesignQuestion.Decode(Encoding.UTF8.GetBytes(Page));
        var story = q.Story!;
        Assert.Null(q.Chapter);
        Assert.Equal([SystemDesignStory.Section.KindType.Question, SystemDesignStory.Section.KindType.Step, SystemDesignStory.Section.KindType.Final,
                      SystemDesignStory.Section.KindType.GoDeeper, SystemDesignStory.Section.KindType.Deeper], story.Sections.Select(s => s.Kind));
        Assert.Equal(["one-table"], story.Steps.Select(s => s.Id));
        Assert.True(story.Steps[0].Number == 1 && story.Steps[0].Map == "one-table");
        Assert.Null(story.Sections[2].Map);
        Assert.Equivalent(new List<SystemDesignStory.Section.Figure> { new("diagram", "one-table", 1) }, story.Steps[0].Figures, strict: true);
        Assert.Equivalent(new SystemDesignStory.MapType("diagram", ["one-table"]), story.Map, strict: true);
        Assert.Equal("Batches.", story.Levels?.Senior);
        Assert.Equivalent(new List<SystemDesignStory.Check> { new("one-table", "Why does it work?") }, story.CheckYourself, strict: true);
    }
}
