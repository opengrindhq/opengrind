using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// What is on the board, from the page (`formats/board.schema.json` report). `text` is built by the page from
/// `formats/sheet.json`'s report words alone, at most 400 characters; C# passes it to a model and never rebuilds it.
public sealed record BoardReport
{
    /// The last cue seq applied; 0 after open.
    [JsonRequired] public int Through { get; set; }
    public string? Focus { get; set; }
    /// Oldest first.
    [JsonRequired] public List<Figure> Figures { get; set; }
    [JsonRequired] public string Text { get; set; }

    /// The marks the last reply took off for age (`formats/figure.json` marks.ageing); the text names them too.
    public List<AgedType>? Aged { get; set; }
    /// The run on the board, when one is (`formats/board.schema.json` report.run): the page builds its line from
    /// `formats/sheet.json` report.run, and it goes to the model after `text`.
    public RunType? Run { get; set; }

    public BoardReport(int through = 0, string? focus = null, List<Figure>? figures = null, string text = "", List<AgedType>? aged = null,
                       RunType? run = null)
    {
        Through = through; Focus = focus; Figures = figures ?? []; Text = text; Aged = aged; Run = run;
    }

    /// What a model was last told of the board: the seq applied, the text and the run line, since a reply's ageing changes the
    /// text alone and a step changes the run line.
    [JsonIgnore] public string Told => $"{Through}\n{Text}" + (Run is { } run ? "\n" + run.Text : "");

    /// The run on the board. `text` is at most `formats/sheet.json` report.runMost code points.
    public sealed record RunType
    {
        [JsonRequired] public string Solution { get; set; }
        [JsonRequired] public string Test { get; set; }
        /// The step shown; 0 is the start.
        [JsonRequired] public int Step { get; set; }
        /// The last step.
        [JsonRequired] public int Last { get; set; }
        [JsonRequired] public string Text { get; set; }

        public RunType(string solution, string test, int step, int last, string text)
        {
            Solution = solution; Test = test; Step = step; Last = last; Text = text;
        }
    }

    public sealed record AgedType
    {
        [JsonRequired] public string Figure { get; set; }
        [JsonRequired] public string Id { get; set; }

        public AgedType(string figure, string id)
        {
            Figure = figure; Id = id;
        }
    }

    public sealed record Figure
    {
        [JsonRequired] public string Id { get; set; }
        [JsonRequired] public string Form { get; set; }
        public string? Style { get; set; }
        [JsonRequired] public string Title { get; set; }
        [JsonRequired] public string Made { get; set; }
        public bool? Illustration { get; set; }
        /// The learner erased all its ink.
        public bool? Gone { get; set; }
        /// A scene's figures by id, in order; nil for a figure that is no scene. An address may name a member before its colon,
        /// so the host counts each as on the board (`formats/cues.json` reading.shown).
        public List<string>? Members { get; set; }
        [JsonRequired] public List<Group> Groups { get; set; }
        [JsonRequired] public List<Mark> Marks { get; set; }

        public Figure(string id, string form, string title, string made, string? style = null, bool? illustration = null, bool? gone = null,
                          List<string>? members = null, List<Group>? groups = null, List<Mark>? marks = null)
        {
            Id = id; Form = form; Style = style; Title = title; Made = made;
            Illustration = illustration; Gone = gone; Members = members; Groups = groups ?? []; Marks = marks ?? [];
        }
    }

    public sealed record Group
    {
        [JsonRequired] public string Id { get; set; }
        public string? Label { get; set; }
        [JsonRequired] public bool Shown { get; set; }
        [JsonRequired] public int Parts { get; set; }
        [JsonRequired] public int PartsShown { get; set; }

        public Group(string id, bool shown, int parts, int partsShown, string? label = null)
        {
            Id = id; Label = label; Shown = shown; Parts = parts; PartsShown = partsShown;
        }
    }

    public sealed record Mark
    {
        [JsonRequired] public string Id { get; set; }
        [JsonRequired] public string Kind { get; set; }
        [JsonRequired] public List<string> At { get; set; }
        public string? Words { get; set; }
        public string? Tone { get; set; }
        [JsonRequired] public bool Hidden { get; set; }

        public Mark(string id, string kind, List<string> at, string? words = null, string? tone = null, bool hidden = false)
        {
            Id = id; Kind = kind; At = at; Words = words; Tone = tone; Hidden = hidden;
        }
    }
}
