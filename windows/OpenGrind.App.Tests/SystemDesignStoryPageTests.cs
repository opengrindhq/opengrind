using OpenGrind.Dossier;

namespace OpenGrind.App.Tests;

/// A design question written as a story, as the solution reader lists and shows it. The page itself is drawn with the app's
/// stylesheets, so its markup is checked on the Mac (the two write the same page).
public class SystemDesignStoryPageTests
{
    private static readonly SystemDesignStory Story = new(1, "grow-by-pressure",
    [
        new("question", SystemDesignStory.Section.KindType.Question, "The question", html: "<p>Count views.</p>"),
        new("scope", SystemDesignStory.Section.KindType.Scope, "What we build", html: "<p>Views.</p>"),
        new("one-table", SystemDesignStory.Section.KindType.Step, "Step 1: Count every view", 1, "<p>One row.</p>", exit: "Why one row?", map: "one-table"),
        new("batch", SystemDesignStory.Section.KindType.Step, "Step 2: Batch the writes", 2, "<p>Batch.</p>", map: "one-table"),
        new("shards", SystemDesignStory.Section.KindType.Step, "Step 3: Split the counter", 3, "<p>Shards.</p>", map: "shards"),
        new("final", SystemDesignStory.Section.KindType.Final, "The final design"),
        new("recap", SystemDesignStory.Section.KindType.Recap, "Recap", html: "<ol class=\"check-yourself\"><li data-step=\"shards\">Why split?</li></ol>"),
        new("go-deeper", SystemDesignStory.Section.KindType.GoDeeper, "Go deeper"),
        new("restart", SystemDesignStory.Section.KindType.Deeper, "A server restarts", html: "<p>Lost a second.</p>"),
    ], new SystemDesignStory.MapType("diagram", ["one-table", "shards", "final"]));

    /// The reader lists the question, then a page per section; steps keep their number, the rest a dot, and the deep dives a heading.
    [Fact]
    public void Steps()
    {
        var steps = SystemDesignStoryPage.Steps(Story);
        Assert.Equal(["The question", "What we build", "Count every view", "Batch the writes", "Split the counter",
                      "The final design", "Recap", "A server restarts"], steps.Select(s => s.Title));
        Assert.Equal(["Q", "", "1", "2", "3", "", "", ""], steps.Select(s => s.Mark));
        Assert.Equal([null, null, null, null, null, null, null, "Go deeper"], steps.Select(s => s.Heading));
        Assert.Equal("Step 1 of 3 · Count every view", steps[2].Help);
        Assert.Equal(4, SystemDesignStoryPage.PageNumbers(Story)["shards"]);
    }

    /// A Build question's story shows a format its own pages, and the reference project last.
    [Fact]
    public void BuildStoryPages()
    {
        var story = new SystemDesignStory(1, "grow-by-requirement",
        [
            new("question", SystemDesignStory.Section.KindType.Question, "The question", html: "<p>Hang coats.</p>"),
            new("rack", SystemDesignStory.Section.KindType.Step, "Step 1: One rack owns the hooks", 1, "<p>The rack.</p>", map: "rack"),
            new("go-deeper", SystemDesignStory.Section.KindType.GoDeeper, "Go deeper"),
            new("plan", SystemDesignStory.Section.KindType.Deeper, "A two-hour round", html: "<p>The rack first.</p>", formats: ["machine-coding"]),
        ], new SystemDesignStory.MapType("classes-map", ["rack"]));
        var code = new SystemDesignStoryPage.Code("java", new() { ["Rack.java"] = "class Rack {}", ["CoatCheck.java"] = "class CoatCheck {}" }, "CoatCheck.java");
        var steps = SystemDesignStoryPage.Steps(story.Shown("classic"), code);
        Assert.Equal(["The question", "One rack owns the hooks", "Reference code"], steps.Select(s => s.Title));
        Assert.Equal(["The question", "One rack owns the hooks", "A two-hour round", "Reference code"],
            SystemDesignStoryPage.Steps(story.Shown("machine-coding"), code).Select(s => s.Title));
        Assert.Equal(["The question", "One rack owns the hooks"], SystemDesignStoryPage.CardSteps(steps).Select(s => s.Title));
    }

    /// A step shows its own stage of the map or the latest before it; the final design and after, the whole map.
    [Fact]
    public void Stages()
    {
        var at = Story.Sections.ToDictionary(s => s.Id, s =>
        {
            var (index, owns) = SystemDesignStoryPage.Stage(s, Story);
            return $"{index}{(owns ? "+" : "")}";
        });
        Assert.Equivalent(new Dictionary<string, string>
        {
            ["question"] = "-1", ["scope"] = "-1", ["one-table"] = "0+", ["batch"] = "0", ["shards"] = "1+", ["final"] = "2", ["recap"] = "2",
            ["go-deeper"] = "-1", ["restart"] = "2",
        }, at, strict: true);
    }
}
