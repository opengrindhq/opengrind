using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// A design question written as a story, as the build publishes it under `story` (`formats/story.schema.json`): the page in
/// sections (the question, scope, the numbers, every step, the final design, the interview, the recap, then the deep dives), with
/// their HTML finished, and the growing map each step is read beside. Null on a question written as a chapter.
public sealed partial record SystemDesignStory
{
    /// One section of the page.
    public sealed record Section
    {
        /// What a section is, which says where it sits and how the reader marks it.
        [JsonConverter(typeof(RawEnum<KindType>))]
        public enum KindType
        {
            Question, Scope, Numbers, Step, Final, Interview, Recap,
            [JsonStringEnumMemberName("go-deeper")] GoDeeper,
            Deeper,
        }

        /// A figure placed in it: its number on the page, and the stage it is shown at (null: every stage).
        public sealed record Figure
        {
            [JsonRequired] public string Id { get; set; } = "";
            public string? Group { get; set; }
            [JsonRequired] public int N { get; set; }

            public Figure(string id, string? group, int n) { Id = id; Group = group; N = n; }

            [JsonConstructor] internal Figure() { }
        }

        /// Its anchor: a fixed id (`question`, `scope`, …), a step's id or a deep dive's.
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public KindType Kind { get; set; }
        /// Its heading as written: "Step 4: Count 2 million views a second".
        [JsonRequired] public string Title { get; set; } = "";
        /// A step's number, from 1.
        public int? Number { get; set; }
        /// Its body, finished, the heading left out. A step's think-first question is `p.think` and what follows it is
        /// `div.after-think`.
        [JsonRequired] public string Html { get; set; } = "";
        /// A step's idea in a sentence, as plain text.
        public string? Idea { get; set; }
        /// A step's think-first question.
        public string? Think { get; set; }
        /// A step's check-yourself question.
        public string? Exit { get; set; }
        /// The map's stage read beside it; null before the map has one.
        public string? Map { get; set; }
        [JsonRequired] public List<Figure> Figures { get; set; } = [];
        /// The formats that show it, in a Build question's story; null for all of them.
        public List<string>? Formats { get; set; }

        public Section(string id, KindType kind, string title, int? number = null, string html = "", string? idea = null, string? think = null, string? exit = null,
                       string? map = null, List<Figure>? figures = null, List<string>? formats = null)
        {
            Id = id; Kind = kind; Title = title; Number = number; Html = html; Idea = idea;
            Think = think; Exit = exit; Map = map; Figures = figures ?? []; Formats = formats;
        }

        [JsonConstructor] internal Section() { }
    }

    /// The growing map: the board's figure, and its stages in order, each named by the step that adds it (or `final`).
    public sealed record MapType
    {
        [JsonRequired] public string Figure { get; set; } = "";
        [JsonRequired] public List<string> Stages { get; set; } = [];
        /// The map drawn once with every stage in it (`svg[data-stages]`, a part shown at some stages only wrapped in
        /// `g[data-in][data-out]`), so a reader shows a stage, and moves between them, without drawing it again.
        public string? Html { get; set; }

        public MapType(string figure, List<string> stages, string? html = null) { Figure = figure; Stages = stages; Html = html; }

        [JsonConstructor] internal MapType() { }
    }

    /// What each level reaches in the interview.
    public sealed record LevelsType
    {
        [JsonRequired] public string Mid { get; set; } = "";
        [JsonRequired] public string Senior { get; set; } = "";
        [JsonRequired] public string Staff { get; set; } = "";

        public LevelsType(string mid, string senior, string staff) { Mid = mid; Senior = senior; Staff = staff; }

        [JsonConstructor] internal LevelsType() { }
    }

    /// The recap's question for a step.
    public sealed record Check
    {
        [JsonRequired] public string Step { get; set; } = "";
        [JsonRequired] public string Question { get; set; } = "";

        public Check(string step, string question) { Step = step; Question = question; }

        [JsonConstructor] internal Check() { }
    }

    [JsonRequired] public int Format { get; set; }
    /// The way into the design, such as `grow-by-pressure`.
    [JsonRequired] public string WayIn { get; set; } = "";
    [JsonRequired] public List<Section> Sections { get; set; } = [];
    public MapType? Map { get; set; }
    public LevelsType? Levels { get; set; }
    [JsonRequired] public List<Check> CheckYourself { get; set; } = [];
    /// What Learn, Interview and Practice read (`SystemDesignStory+Rooms.cs`). Null until the question has them.
    public List<Number>? Numbers { get; set; }
    public List<Term>? Terms { get; set; }
    public LessonType? Lesson { get; set; }
    public InterviewType? Interview { get; set; }
    public PracticeType? Practice { get; set; }

    public SystemDesignStory(int format = 1, string wayIn = "", List<Section>? sections = null, MapType? map = null, LevelsType? levels = null,
                             List<Check>? checkYourself = null, List<Number>? numbers = null, List<Term>? terms = null, LessonType? lesson = null,
                             InterviewType? interview = null, PracticeType? practice = null)
    {
        Format = format; WayIn = wayIn; Sections = sections ?? []; Map = map; Levels = levels; CheckYourself = checkYourself ?? [];
        Numbers = numbers; Terms = terms; Lesson = lesson; Interview = interview; Practice = practice;
    }

    [JsonConstructor] internal SystemDesignStory() { }

    /// The steps, in order.
    [JsonIgnore] public List<Section> Steps => Sections.Where(s => s.Kind == Section.KindType.Step).ToList();

    /// The story as one of a Build question's formats shows it: without the sections other formats keep to themselves.
    public SystemDesignStory Shown(string format) => this with { Sections = [.. Sections.Where(s => s.Formats?.Contains(format) ?? true)] };
}
