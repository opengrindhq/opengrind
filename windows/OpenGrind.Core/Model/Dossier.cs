using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Everything the interviewer knows about one problem, prepared before the interview. The talker and thinker read it from a
/// cached prompt prefix; the runner reads the signature and tests.
public sealed partial record ProblemDossier
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public int SchemaVersion { get; set; }
    [JsonRequired] public string Title { get; set; } = "";
    [JsonRequired] public Difficulty Difficulty { get; set; }
    [JsonRequired] public List<string> Topics { get; set; } = [];

    /// What the candidate sees (Markdown). Never contains hints.
    [JsonRequired] public string Statement { get; set; } = "";
    [JsonRequired] public List<Example> Examples { get; set; } = [];
    [JsonRequired] public List<string> Constraints { get; set; } = [];
    /// Diagrams shown with the statement (after the examples). Optional so dossiers written before figures existed still load;
    /// read them through `StatementFigures`.
    public List<StatementFigure>? Figures { get; set; }

    [JsonRequired] public Signature Signature { get; set; } = null!;
    [JsonRequired] public CompareMode Compare { get; set; } = null!;

    [JsonRequired] public List<Clarification> Clarifications { get; set; } = [];
    [JsonRequired] public List<SolutionStep> SolutionLadder { get; set; } = [];
    [JsonRequired] public List<WrongApproach> WrongApproaches { get; set; } = [];
    [JsonRequired] public List<Hint> Hints { get; set; } = [];
    [JsonRequired] public List<TestCase> Tests { get; set; } = [];
    [JsonRequired] public List<FollowUp> FollowUps { get; set; } = [];
    [JsonRequired] public TimePlan TimePlan { get; set; } = null!;
    [JsonRequired] public List<RubricItem> Rubric { get; set; } = [];
    /// Phrases that would give the key insight away; the output filter blocks them until the hint ladder has reached the
    /// matching level.
    [JsonRequired] public List<string> NeverReveal { get; set; } = [];
    /// Terms to bias speech recognition toward (identifiers, algorithm names).
    [JsonRequired] public List<string> Vocabulary { get; set; } = [];
    /// Free-form notes for the interviewer: common pitfalls, what a strong candidate does.
    [JsonRequired] public string InterviewerNotes { get; set; } = "";
    /// Where this dossier came from (e.g. "bundled", "generated:claude-opus-5-5 2026-10-29").
    [JsonRequired] public string Provenance { get; set; } = "";
    /// What Learn's teacher uses beyond the interview's notes. Null in every dossier written before Learn: the
    /// teacher then works from the solution ladder, the wrong approaches and the hints.
    public TeachingNotes? Teaching { get; set; }
    /// A system design question: nothing to run, a board instead of an editor. Null for every coding problem.
    public DesignNotes? Design { get; set; }
    /// A SQL question: the answer is one query, run on a dataset per test. Null for every other problem.
    public SQLTask? Sql { get; set; }
    /// A low-level design question converted to a blueprint. Null for every other problem.
    public BuildBlueprint? Build { get; set; }
    /// A Build Interview or Learn session: the round's format and what the interviewer pushes on. Null in
    /// Practice and for every other problem.
    public BuildRoundNotes? BuildRound { get; set; }
    /// Words to use in place of a held-back phrase. Null for a question written before it.
    public List<SafeWord>? SafeWords { get; set; }
    /// A Fundamentals card or a Behavioural story question, which only help runs on. Null for every other problem.
    public TalkNotes? Talk { get; set; }
    /// A Codebase Interview: the format, its phases, the dossier and what the room holds back. Null in Practice
    /// and for every other problem.
    public CodebaseRoundNotes? CodebaseRound { get; set; }
    /// The written solution users read from Solution on its page (`solutions/editorial.md`), which a walkthrough's teacher explains
    /// from. Null for a question without one, SQL's included, and in a dossier saved before it.
    public string? Editorial { get; set; }

    /// System design with design notes, Build for a Build Interview or Learn round, otherwise coding. A Build
    /// question in Practice stays coding: tests judge it and there is no voice.
    [JsonIgnore]
    public SessionFormat Format
    {
        get
        {
            if (Talk is { } talk) return talk.Kind == TalkNotes.KindType.Card ? SessionFormat.Card : SessionFormat.Story;
            if (CodebaseRound is not null) return SessionFormat.Codebase;
            return Design is not null ? SessionFormat.SystemDesign : BuildRound is not null ? SessionFormat.Build : SessionFormat.Coding;
        }
    }

    [JsonIgnore] public bool IsDesign => Design is not null;
    /// Talk only: no code, no tests, no board.
    [JsonIgnore] public bool IsTalk => Talk is not null;
    /// The kind of system design round; HLD's for anything else, which never reads it.
    [JsonIgnore] public DesignRound DesignRound => DesignRound.Of(Design?.TrackID);
    [JsonIgnore] public bool IsBuild => Build is not null;

    public ProblemDossier(
        string id, string title, Difficulty difficulty, List<string> topics, string statement, List<Example> examples,
        List<string> constraints, Signature signature, List<Clarification> clarifications, List<SolutionStep> solutionLadder,
        List<WrongApproach> wrongApproaches, List<Hint> hints, List<TestCase> tests, List<FollowUp> followUps, TimePlan timePlan,
        List<RubricItem> rubric, List<string> neverReveal, List<string> vocabulary, string interviewerNotes, string provenance,
        int schemaVersion = 1, CompareMode? compare = null)
    {
        Id = id; SchemaVersion = schemaVersion; Title = title; Difficulty = difficulty;
        Topics = topics; Statement = statement; Examples = examples; Constraints = constraints;
        Signature = signature; Compare = compare ?? new CompareMode.Exact(); Clarifications = clarifications;
        SolutionLadder = solutionLadder; WrongApproaches = wrongApproaches; Hints = hints;
        Tests = tests; FollowUps = followUps; TimePlan = timePlan; Rubric = rubric;
        NeverReveal = neverReveal; Vocabulary = vocabulary; InterviewerNotes = interviewerNotes;
        Provenance = provenance;
    }

    [JsonConstructor] internal ProblemDossier() { }

    /// The dossier as a finished session keeps it (`report-input.json`): without each wrong idea's Python, which only a try in
    /// the live session reads, and without the editorial and the reference code by language, which only a walkthrough's teacher
    /// and its room read. History, the report and its retry never read them.
    [JsonIgnore]
    public ProblemDossier SavedForHistory => this with
    {
        WrongApproaches = WrongApproaches.Select(w => w with { ReferencePython = null }).ToList(),
        SolutionLadder = SolutionLadder.Select(s => s with { ReferenceCode = null }).ToList(),
        Editorial = null,
    };
}

/// The dossier's teaching fields, for Learn. Every field reads as empty when missing, so a partly written block still decodes.
/// The older analogies, step-by-step pictures and practice variants are not read: the board can't draw the pictures, and a lesson
/// replaces them.
public sealed record TeachingNotes
{
    /// The path to the key insight as a teacher tells it: the brute force a learner would write, why it is slow (the wasted
    /// work), and the realisation that removes the waste.
    public string Intuition { get; set; } = "";
    /// Concepts to have first ("what a heap's top is", "prefix sums").
    public List<string> Prerequisites { get; set; } = [];
    /// The order a design lesson takes, a step for each question the design answers. Empty for a question
    /// written before it.
    public List<LessonStep> Lesson { get; set; } = [];
    /// A written lesson's recap (a story question's `lesson.yaml`), said in order at the end. Null for a dossier's lesson.
    public List<StoryBeat>? Recap { get; set; }
    /// The words a written lesson teaches, each in its step, and the ones an interviewer holds back (`terms.yaml`). Null for a
    /// dossier's lesson.
    public List<StoryTerm>? Terms { get; set; }

    public TeachingNotes(string intuition, List<string>? prerequisites = null, List<LessonStep>? lesson = null, List<StoryBeat>? recap = null,
                         List<StoryTerm>? terms = null)
    {
        Intuition = intuition; Prerequisites = prerequisites ?? []; Lesson = lesson ?? []; Recap = recap; Terms = terms;
    }

    [JsonConstructor] internal TeachingNotes() { }

    [JsonIgnore] public bool IsEmpty => Intuition.Trim().Length == 0 && Prerequisites.Count == 0 && Lesson.Count == 0;

    /// A written lesson: every step is a story's, written to be taught as it stands (`StoryStep`), not a goal to unpack.
    [JsonIgnore] public bool IsStory => Lesson.Count > 0 && Lesson.All(s => s.Story != null);

    /// One step of a lesson: the question that opens it, what the learner can say or do before the lesson moves on (an exit
    /// test, not a script), and the figures that go up in it, by id or id:group, as their groups' roles allow.
    public sealed record LessonStep
    {
        [JsonRequired] public string Ask { get; set; } = "";
        [JsonRequired] public string Goal { get; set; } = "";
        public List<string>? Figures { get; set; }
        /// The step as a story question's lesson writes it. Null in a dossier's lesson.
        public StoryStep? Story { get; set; }

        public LessonStep(string ask, string goal, List<string>? figures = null, StoryStep? story = null)
        {
            Ask = ask; Goal = goal; Figures = figures; Story = story;
        }

        [JsonConstructor] internal LessonStep() { }
    }
}

/// One step of a written lesson (a story question's `lesson.yaml`, its numbers filled in): the step as its writer means it to be
/// taught. The teacher frames it, asks its question, takes the answer by what the step expects, says its beats in order with their
/// board moves and notes, and checks its exit. Figures are named as the board's menu names them (`id` or `id:group`).
public sealed record StoryStep
{
    /// The outline's step id, and the step's title as the page heads it.
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    /// The problem this step solves, said before its question.
    [JsonRequired] public string Frame { get; set; } = "";
    /// What a right answer says, in a few words each.
    [JsonRequired] public List<string> Right { get; set; } = [];
    /// The wrong answers the writer expects, each with what breaks it and the figure that shows it.
    [JsonRequired] public List<StoryWrongAnswer> Wrong { get; set; } = [];
    /// The one hint for a learner who is stuck.
    [JsonRequired] public string Hint { get; set; } = "";
    [JsonRequired] public List<StoryBeat> Beats { get; set; } = [];
    /// The check-yourself question the step ends on. Null when the page has none for it.
    public string? Exit { get; set; }
    /// The word this step teaches, if any.
    public StoryTerm? Term { get; set; }
    /// The growing map's stage beside this step (`diagram:<group>`); null before the map has a stage.
    public string? Map { get; set; }
    /// A Build question's stage this step teaches (`BuildStage.Id`): the room's spec shows the stages up to it. Null when the step takes none.
    public string? Stage { get; set; }

    public StoryStep(string id, string title, string frame, List<string> right, List<StoryWrongAnswer>? wrong = null, string hint = "",
                     List<StoryBeat>? beats = null, string? exit = null, StoryTerm? term = null, string? map = null, string? stage = null)
    {
        Id = id; Title = title; Frame = frame; Right = right; Wrong = wrong ?? []; Hint = hint;
        Beats = beats ?? []; Exit = exit; Term = term; Map = map; Stage = stage;
    }

    [JsonConstructor] internal StoryStep() { }
}

/// A wrong answer a written lesson expects: what the learner says, why it breaks, and the figure that shows it breaking.
public sealed record StoryWrongAnswer
{
    [JsonRequired] public string Says { get; set; } = "";
    [JsonRequired] public string Breaks { get; set; } = "";
    public string? Shows { get; set; }

    public StoryWrongAnswer(string says, string breaks, string? shows = null) { Says = says; Breaks = breaks; Shows = shows; }

    [JsonConstructor] internal StoryWrongAnswer() { }
}

/// One beat of a written lesson: a stretch to say, the board move that goes with it, and the note it writes.
public sealed record StoryBeat
{
    [JsonRequired] public string Say { get; set; } = "";
    public string? Board { get; set; }
    public string? Note { get; set; }

    public StoryBeat(string say, string? board = null, string? note = null) { Say = say; Board = board; Note = note; }

    [JsonConstructor] internal StoryBeat() { }
}

/// A word a story question teaches: its standard name, its meaning in a few words, the step that teaches it, and for one the
/// interviewer holds back, what to say instead.
public sealed record StoryTerm
{
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public string Plain { get; set; } = "";
    /// The outline step id (or scope, numbers, a deep dive's id) that teaches it.
    [JsonRequired] public string Step { get; set; } = "";
    public List<string>? Also { get; set; }
    public bool? HeldBack { get; set; }
    public string? SayInstead { get; set; }

    public StoryTerm(string name, string plain, string step, List<string>? also = null, bool? heldBack = null, string? sayInstead = null)
    {
        Name = name; Plain = plain; Step = step; Also = also; HeldBack = heldBack; SayInstead = sayInstead;
    }

    [JsonConstructor] internal StoryTerm() { }
}

/// Words for a held-back phrase that name the thing without giving it away, for when the talk has to name it
/// before the learner has found it.
public sealed record SafeWord
{
    /// A phrase of `NeverReveal`.
    [JsonRequired, JsonPropertyName("for")] public string Phrase { get; set; } = "";
    /// What to say instead.
    [JsonRequired] public string Say { get; set; } = "";

    public SafeWord(string phrase, string say)
    {
        Phrase = phrase; Say = say;
    }

    [JsonConstructor] internal SafeWord() { }
}

/// What a SQL dossier has that a coding one doesn't. Its tests carry the dataset's `INSERT` statements as their
/// one argument and the expected table, `{"columns": [...], "rows": [[...]]}`, as the answer.
public sealed record SQLTask
{
    /// The `CREATE TABLE` statements the candidate sees; run before every dataset.
    [JsonRequired] public string Schema { get; set; } = "";
    /// The result's columns in order. A candidate's names must match them, case aside.
    [JsonRequired] public List<string> Columns { get; set; } = [];
    /// The statement fixes the row order, so rows must come in it. Otherwise they are compared as a bag.
    [JsonRequired] public bool Ordered { get; set; }
    /// Relative tolerance for numbers.
    [JsonRequired] public double Tolerance { get; set; }
    /// The tables' columns, for the statement to draw; null from a build before it worked them out.
    public List<SQLSchemaTable>? Tables { get; set; }

    public SQLTask(string schema, List<string> columns, bool ordered, double tolerance = 1e-9, List<SQLSchemaTable>? tables = null)
    {
        Schema = schema; Columns = columns; Ordered = ordered; Tolerance = tolerance; Tables = tables;
    }

    [JsonConstructor] internal SQLTask() { }

    /// The statement's section on the tables: the definitions in full, as prompts read them. The statement page draws it as
    /// tables.
    public static string TablesBlock(string schema) => $"## Tables\n\n```sql\n{schema.Trim()}\n```";
}

/// One table of a SQL question's schema, as the build reads it from the engine.
public sealed record SQLSchemaTable
{
    public sealed record Column
    {
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public string Type { get; set; } = "";
        /// What the schema declares, in its words: PRIMARY KEY, NOT NULL…
        public string? Constraints { get; set; }
        /// The schema's own comment on the column.
        public string? Note { get; set; }

        public Column(string name, string type, string? constraints = null, string? note = null)
        {
            Name = name; Type = type; Constraints = constraints; Note = note;
        }

        [JsonConstructor] internal Column() { }
    }

    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public List<Column> Columns { get; set; } = [];

    public SQLSchemaTable(string name, List<Column> columns)
    {
        Name = name; Columns = columns;
    }

    [JsonConstructor] internal SQLSchemaTable() { }
}

/// Rows of a table: what an example puts in one, or the result it should give.
public sealed record SQLRows
{
    public string? Name { get; set; }
    [JsonRequired] public List<string> Columns { get; set; } = [];
    [JsonRequired] public List<List<JSONValue>> Rows { get; set; } = [];

    public SQLRows(List<string> columns, List<List<JSONValue>> rows, string? name = null)
    {
        Name = name; Columns = columns; Rows = rows;
    }

    [JsonConstructor] internal SQLRows() { }

    /// A value as a table shows it: NULL spelled out, a whole real with its point, so 2.0 doesn't read as the integer 2.
    public static string Text(JSONValue value) => value switch
    {
        JSONValue.Null => "NULL",
        JSONValue.String s => s.Value,
        JSONValue.Int i => i.Value.ToString(CultureInfo.InvariantCulture),
        JSONValue.Double d => d.Value == Math.Round(d.Value, MidpointRounding.AwayFromZero) && Math.Abs(d.Value) < 1e15
            ? d.Value.ToString("F1", CultureInfo.InvariantCulture)
            : SwiftDouble.Description(d.Value),
        JSONValue.Bool b => b.Value ? "1" : "0",
        _ => value.CompactText,
    };

    public static bool IsNumber(JSONValue value) => value is JSONValue.Int or JSONValue.Double;

    /// Whether a column reads as numbers, for lining it up on the right: every value is one, or NULL.
    public bool IsNumeric(int column) =>
        Rows.Count > 0 && Rows.All(row => column < row.Count && (IsNumber(row[column]) || row[column] is JSONValue.Null));
}

/// What a system design dossier has that a coding one doesn't.
public sealed record DesignNotes
{
    /// The level as the question states it ("expert"): `Difficulty` has only three.
    [JsonRequired] public string Level { get; set; } = "";
    /// The track's name ("High-level design").
    [JsonRequired] public string Track { get; set; } = "";
    /// The whole reference design as plain text, for the second interviewer and the report. The voices never see it: a design in
    /// their context gets read out.
    [JsonRequired] public string ReferenceDesign { get; set; } = "";
    /// The numbers to answer scale questions with, so the interviewer gives one set of them.
    [JsonRequired] public List<string> Scale { get; set; } = [];
    /// What to push on in the deep dive, in order of how much each one tells.
    [JsonRequired] public List<FollowUp> DeepDives { get; set; } = [];
    /// The track's id in the catalog ("hld", "ml"), which picks the kind of round. Null in a session saved
    /// before.
    [JsonPropertyName("trackID")] public string? TrackID { get; set; }

    public DesignNotes(string level, string track, string referenceDesign = "", List<string>? scale = null, List<FollowUp>? deepDives = null,
        string? trackID = null)
    {
        Level = level; Track = track; ReferenceDesign = referenceDesign; Scale = scale ?? []; DeepDives = deepDives ?? [];
        TrackID = trackID;
    }

    [JsonConstructor] internal DesignNotes() { }
}

[JsonConverter(typeof(RawEnum<Difficulty>))]
public enum Difficulty { Easy, Medium, Hard }

public sealed record Example
{
    [JsonRequired] public string Input { get; set; } = "";
    [JsonRequired] public string Output { get; set; } = "";
    public string? Explanation { get; set; }
    /// A SQL question's example, for the statement to draw as tables; `Input` and `Output` are the same as text, for prompts.
    public List<SQLRows>? InputTables { get; set; }
    public SQLRows? OutputTable { get; set; }
    /// A Build question's example: the stage it belongs to.
    public string? Stage { get; set; }

    public Example(
        string input, string output, string? explanation = null, List<SQLRows>? inputTables = null, SQLRows? outputTable = null,
        string? stage = null)
    {
        Input = input; Output = output; Explanation = explanation;
        InputTables = inputTables; OutputTable = outputTable; Stage = stage;
    }

    [JsonConstructor] internal Example() { }
}

/// How the candidate's code is called. `Function` covers most problems; `Design` covers "implement this class" problems (LRU
/// cache etc.), driven by an op list. Written as `{"kind": "function", "function": {...}}`.
[JsonConverter(typeof(Coding))]
public abstract record Signature
{
    private Signature() { }

    public sealed record Function(FunctionSignature Value) : Signature;
    public sealed record Design(DesignSignature Value) : Signature;

    public sealed class Coding : JsonConverter<Signature>
    {
        public override Signature Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new JsonException("Expected a signature object.");
            var kind = SwiftEnum.Get<string>(root, "kind", options);
            return kind switch
            {
                "function" => new Function(SwiftEnum.Get<FunctionSignature>(root, "function", options)),
                "design" => new Design(SwiftEnum.Get<DesignSignature>(root, "design", options)),
                _ => throw new JsonException($"Unknown signature kind {kind}"),
            };
        }

        public override void Write(Utf8JsonWriter writer, Signature value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            switch (value)
            {
                case Function f:
                    writer.WriteString("kind", "function");
                    SwiftEnum.Field(writer, "function", f.Value, options);
                    break;
                case Design d:
                    writer.WriteString("kind", "design");
                    SwiftEnum.Field(writer, "design", d.Value, options);
                    break;
            }
            writer.WriteEndObject();
        }
    }
}

public sealed record FunctionSignature
{
    /// Function name in snake_case; harnesses convert to camelCase for Java/JavaScript.
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public List<Param> Params { get; set; } = [];
    [JsonRequired] public ValueType Returns { get; set; } = null!;
    /// For "modify in place" problems: index of the argument whose value after the call is the answer (counting parameters that
    /// aren't passed).
    public int? InPlaceArgument { get; set; }
    /// The function returns one node of an argument; the answer is where it is, `"root[3]"`.
    public bool? ReturnsNode { get; set; }
    /// The returned structure must be made of new nodes, none of the arguments' (a deep copy).
    public bool? ReturnsCopy { get; set; }

    public FunctionSignature(string name, List<Param> @params, ValueType returns, int? inPlaceArgument = null,
        bool? returnsNode = null, bool? returnsCopy = null)
    {
        Name = name; Params = @params; Returns = returns; InPlaceArgument = inPlaceArgument;
        ReturnsNode = returnsNode; ReturnsCopy = returnsCopy;
    }

    [JsonConstructor] internal FunctionSignature() { }

    /// The parameters the function itself takes.
    [JsonIgnore] public List<Param> PassedParams => Params.Where(p => p.IsPassed).ToList();
}

public sealed record DesignSignature
{
    [JsonRequired] public string ClassName { get; set; } = "";
    [JsonRequired] public List<Param> Constructor { get; set; } = [];
    [JsonRequired] public List<Method> Methods { get; set; } = [];

    public sealed record Method
    {
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public List<Param> Params { get; set; } = [];
        [JsonRequired] public ValueType Returns { get; set; } = null!;

        public Method(string name, List<Param> @params, ValueType returns)
        {
            Name = name; Params = @params; Returns = returns;
        }

        [JsonConstructor] internal Method() { }
    }

    public DesignSignature(string className, List<Param> constructor, List<Method> methods)
    {
        ClassName = className; Constructor = constructor; Methods = methods;
    }

    [JsonConstructor] internal DesignSignature() { }
}

public sealed record Param
{
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public ValueType Type { get; set; } = null!;
    /// False for a value the harness builds but doesn't pass: the list a given node belongs to, or the bad version behind a
    /// provided `isBadVersion`.
    public bool? Passed { get; set; }
    /// The most calls the code may make to this API or provided global.
    public int? MaxCalls { get; set; }

    public Param(string name, ValueType type, bool? passed = null, int? maxCalls = null)
    {
        Name = name; Type = type; Passed = passed; MaxCalls = maxCalls;
    }

    [JsonConstructor] internal Param() { }

    [JsonIgnore] public bool IsPassed => Passed != false;
}

/// Type grammar shared by every language harness. Encoded as a string: `int`, `long`, `double`, `bool`, `string`, `char`,
/// `void`, `list<T>`, `ListNode`, `TreeNode`, or a kind's name (`graph`, `nested`, `mountain` …). `ListNode` is serialized as a
/// JSON array of values; `TreeNode` as a level-order array with nulls. `ToString()` is Swift's `description`.
[JsonConverter(typeof(Coding))]
public abstract record ValueType
{
    private ValueType() { }

    public sealed record Int : ValueType;
    public sealed record Long : ValueType;
    public sealed record Double : ValueType;
    public sealed record Bool : ValueType;
    public sealed record String : ValueType;
    public sealed record Char : ValueType;
    public sealed record Void : ValueType;
    public sealed record List(ValueType Value) : ValueType;
    public sealed record ListNode : ValueType;
    public sealed record TreeNode : ValueType;
    public sealed record Kind(KindType Value) : ValueType;

    /// Structures, APIs and provided globals every harness builds.
    /// Swift's `ValueType.Kind`; the case that holds it keeps that name.
    [JsonConverter(typeof(RawEnum<KindType>))]
    public enum KindType
    {
        Graph, Narytree, Randomlist, Nexttree, Multilevel, Dlist, Treelist, Quadtree, Nested, Employee,
        Mountain, Master, Formula, Iterator,
        Matrix, Pages, Reader, Sea, Gridmaster, Robot, Readbuf,
        Badversion, Guessgame, Rand7, Read4,
    }

    public string Description => this switch
    {
        Int => "int",
        Long => "long",
        Double => "double",
        Bool => "bool",
        String => "string",
        Char => "char",
        Void => "void",
        List l => $"list<{l.Value.Description}>",
        ListNode => "ListNode",
        TreeNode => "TreeNode",
        Kind k => RawEnum.Of(k.Value),
        _ => throw new InvalidOperationException(),
    };

    public sealed override string ToString() => Description;

    public static ValueType Parse(string text)
    {
        var t = text.Trim(' ', '\t');
        switch (t)
        {
            case "int": return new Int();
            case "long": return new Long();
            case "double" or "float": return new Double();
            case "bool" or "boolean": return new Bool();
            case "string" or "str": return new String();
            case "char": return new Char();
            case "void" or "none": return new Void();
            case "ListNode": return new ListNode();
            case "TreeNode": return new TreeNode();
            default:
                if (RawEnum.Parse<KindType>(t) is { } kind) return new Kind(kind);
                if (t.StartsWith("list<", StringComparison.Ordinal) && t.EndsWith('>')) return new List(Parse(t[5..^1]));
                throw new ValueTypeError.Unknown(t);
        }
    }

    public sealed class Coding : JsonConverter<ValueType>
    {
        public override ValueType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.String ? Parse(reader.GetString()!) : throw new JsonException("Expected a type name.");

        public override void Write(Utf8JsonWriter writer, ValueType value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.Description);
    }
}

public static class ValueTypeKindExtensions
{
    extension(ValueType.KindType kind)
    {
        /// The class candidates use. The node kinds are all `Node`, as interviews call them; only one is defined for a question.
        public string ClassName => kind switch
        {
            ValueType.KindType.Graph or ValueType.KindType.Narytree or ValueType.KindType.Randomlist or ValueType.KindType.Nexttree
                or ValueType.KindType.Multilevel or ValueType.KindType.Dlist or ValueType.KindType.Treelist
                or ValueType.KindType.Quadtree => "Node",
            ValueType.KindType.Nested => "NestedInteger",
            ValueType.KindType.Employee => "Employee",
            ValueType.KindType.Mountain => "MountainArray",
            ValueType.KindType.Master => "Master",
            ValueType.KindType.Formula => "CustomFunction",
            ValueType.KindType.Iterator => "Iterator",
            ValueType.KindType.Matrix => "BinaryMatrix",
            ValueType.KindType.Pages => "HtmlParser",
            ValueType.KindType.Reader => "ArrayReader",
            ValueType.KindType.Sea => "Sea",
            ValueType.KindType.Gridmaster => "GridMaster",
            ValueType.KindType.Robot => "Robot",
            ValueType.KindType.Readbuf => "char[]",
            ValueType.KindType.Badversion => "VersionControl",
            ValueType.KindType.Guessgame => "GuessGame",
            ValueType.KindType.Rand7 => "Rand7",
            ValueType.KindType.Read4 => "Reader4",
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };

        /// Not a value the code receives: a function the harness provides for the test (Java: a class the solution extends).
        public bool IsGlobal => kind is ValueType.KindType.Badversion or ValueType.KindType.Guessgame or ValueType.KindType.Rand7
            or ValueType.KindType.Read4;
    }
}

public abstract class ValueTypeError : Exception
{
    private ValueTypeError(string message) : base(message) { }

    public sealed class Unknown(string value) : ValueTypeError($"Unknown type {value}")
    {
        public string Value { get; } = value;
        public override bool Equals(object? obj) => obj is Unknown o && o.Value == Value;
        public override int GetHashCode() => Value.GetHashCode();
    }
}

/// How a returned value is checked against the expected value. Written as `{"mode": "float", "tolerance": 1e-6}`.
[JsonConverter(typeof(Coding))]
public abstract record CompareMode
{
    private CompareMode() { }

    public sealed record Exact : CompareMode;
    /// Top-level list order does not matter.
    public sealed record UnorderedList : CompareMode;
    /// List of lists where neither level's order matters (e.g. grouping problems).
    public sealed record UnorderedNested : CompareMode;
    /// Numbers compared with an absolute tolerance.
    public sealed record Float(double Tolerance) : CompareMode;
    /// A Python function `check(args, expected, actual) -> bool` decides.
    public sealed record Custom(string PythonChecker) : CompareMode;

    public sealed class Coding : JsonConverter<CompareMode>
    {
        public override CompareMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new JsonException("Expected a compare object.");
            var mode = SwiftEnum.Get<string>(root, "mode", options);
            return mode switch
            {
                "exact" => new Exact(),
                "unorderedList" => new UnorderedList(),
                "unorderedNested" => new UnorderedNested(),
                "float" => new Float(SwiftEnum.OptionalValue<double>(root, "tolerance", options) ?? 1e-6),
                "custom" => new Custom(SwiftEnum.Get<string>(root, "pythonChecker", options)),
                _ => throw new JsonException($"Unknown compare mode {mode}"),
            };
        }

        public override void Write(Utf8JsonWriter writer, CompareMode value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            switch (value)
            {
                case Exact: writer.WriteString("mode", "exact"); break;
                case UnorderedList: writer.WriteString("mode", "unorderedList"); break;
                case UnorderedNested: writer.WriteString("mode", "unorderedNested"); break;
                case Float f:
                    writer.WriteString("mode", "float");
                    writer.WriteNumber("tolerance", f.Tolerance);
                    break;
                case Custom c:
                    writer.WriteString("mode", "custom");
                    writer.WriteString("pythonChecker", c.PythonChecker);
                    break;
            }
            writer.WriteEndObject();
        }
    }
}

public sealed record Clarification
{
    /// The kind of question a candidate might ask ("Can the array be empty?").
    [JsonRequired] public string Question { get; set; } = "";
    /// What the interviewer answers.
    [JsonRequired] public string Answer { get; set; } = "";
    /// True if the interviewer should state this without being asked (it is in the statement's spirit).
    [JsonRequired] public bool Volunteer { get; set; }
    /// Example groups that may go up with the answer, by id or id:group.
    public List<string>? Figures { get; set; }

    public Clarification(string question, string answer, bool volunteer = false, List<string>? figures = null)
    {
        Question = question; Answer = answer; Volunteer = volunteer; Figures = figures;
    }

    [JsonConstructor] internal Clarification() { }
}

public sealed record SolutionStep
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public string Idea { get; set; } = "";
    [JsonRequired] public string TimeComplexity { get; set; } = "";
    [JsonRequired] public string SpaceComplexity { get; set; } = "";
    [JsonRequired] public bool Optimal { get; set; }
    [JsonRequired] public string KeyInsight { get; set; } = "";
    /// The reference code: Python for a DSA question, the query for a SQL one (the name predates SQL). Verified by the runner.
    public string? ReferencePython { get; set; }
    [JsonRequired] public List<string> CommonBugs { get; set; } = [];
    /// The reference code in every language the catalog has it in, by `CodeLanguage` raw value (`python`, `cpp`, `java`,
    /// `javascript`, `sql`): an optimal DSA approach has all four. Null in a dossier saved before it; read it through `Code(in:)`.
    public Dictionary<string, string>? ReferenceCode { get; set; }

    public SolutionStep(
        string id, string name, string idea, string timeComplexity, string spaceComplexity, bool optimal, string keyInsight,
        string? referencePython = null, List<string>? commonBugs = null)
    {
        Id = id; Name = name; Idea = idea; TimeComplexity = timeComplexity;
        SpaceComplexity = spaceComplexity; Optimal = optimal; KeyInsight = keyInsight;
        ReferencePython = referencePython; CommonBugs = commonBugs ?? [];
    }

    [JsonConstructor] internal SolutionStep() { }

    /// The reference code in a language: `ReferenceCode`'s, else `ReferencePython` for Python, or for SQL on a SQL question,
    /// whose `ReferencePython` holds the query.
    public string? Code(CodeLanguage language)
    {
        if (ReferenceCode is { } all && all.TryGetValue(language.Id, out var code) && code.Trim().Length > 0) return code;
        if (language is not (CodeLanguage.Python or CodeLanguage.Sql) || ReferencePython is not { } python || python.Trim().Length == 0)
            return null;
        return python;
    }
}

public sealed record WrongApproach
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Idea { get; set; } = "";
    [JsonRequired] public string WhyWrong { get; set; } = "";
    /// A concrete input that breaks it, phrased so the interviewer can say it aloud.
    [JsonRequired] public string Counterexample { get; set; } = "";
    /// A question that lets the candidate discover the flaw themselves.
    [JsonRequired] public string Probe { get; set; } = "";
    /// The wrong idea's code in Python, which fails its counterexample: what a try on its run records. Null in a
    /// dossier saved before, and for a question whose wrong ideas are no Python.
    public string? ReferencePython { get; set; }
    /// The figures that show the case breaking it, by id or id:group.
    public List<string>? Figures { get; set; }
    /// The id of the test it fails, one of `Tests`: the counterexample's input and its right answer. Null in a dossier saved
    /// before, and for a SQL question.
    public string? Test { get; set; }

    public WrongApproach(string id, string idea, string whyWrong, string counterexample, string probe, string? referencePython = null,
                         string? test = null)
    {
        Id = id; Idea = idea; WhyWrong = whyWrong; Counterexample = counterexample; Probe = probe;
        ReferencePython = referencePython; Test = test;
    }

    [JsonConstructor] internal WrongApproach() { }
}

public sealed record Hint
{
    /// 1 = gentlest nudge. Higher levels give more away.
    [JsonRequired] public int Level { get; set; }
    [JsonRequired] public string Text { get; set; } = "";
    /// When this hint is appropriate, as a situation ("has the brute force and doesn't see how to beat it"), never minutes: how
    /// long to wait belongs to the interviewer's style.
    [JsonRequired] public string When { get; set; } = "";

    public Hint(int level, string text, string when)
    {
        Level = level; Text = text; When = when;
    }

    [JsonConstructor] internal Hint() { }
}

public sealed record TestCase
{
    [JsonRequired] public string Id { get; set; } = "";
    /// Positional arguments for `Function`; for `Design`, `[ops, opArgs]` as in the usual op-list format.
    [JsonRequired] public List<JSONValue> Args { get; set; } = [];
    [JsonRequired] public JSONValue Expected { get; set; } = null!;
    [JsonRequired] public CategoryType Category { get; set; }
    /// Visible tests are the statement examples; hidden ones are only reported as pass/fail counts.
    [JsonRequired] public bool Visible { get; set; }
    public string? Note { get; set; }
    /// A Build question's test: the stage it belongs to.
    public string? Stage { get; set; }
    /// A Codebase large test's own limit, timed as the harness times a test: the calls only. Null for every
    /// other test, which gets the runner's usual limit.
    public TestTimeLimit? TimeMs { get; set; }
    /// The Java worker stack this test runs on, in MB: a Codebase phase's `stackMb`. Null is the harness's own stack.
    public int? StackMb { get; set; }

    [JsonConverter(typeof(RawEnum<CategoryType>))]
    public enum CategoryType { Basic, Edge, Large }

    public TestCase(
        string id, List<JSONValue> args, JSONValue expected, CategoryType category = CategoryType.Basic, bool visible = false,
        string? note = null, string? stage = null, TestTimeLimit? timeMs = null, int? stackMb = null)
    {
        Id = id; Args = args; Expected = expected; Category = category;
        Visible = visible; Note = note; Stage = stage; TimeMs = timeMs; StackMb = stackMb;
    }

    [JsonConstructor] internal TestCase() { }
}

/// A test's own time limit: one for every language, or one per language (`{"python": 9000, "java": 3000}`).
[JsonConverter(typeof(Coding))]
public abstract record TestTimeLimit
{
    private TestTimeLimit() { }

    public sealed record All(int Value) : TestTimeLimit;

    public sealed record PerLanguage(Dictionary<string, int> Value) : TestTimeLimit
    {
        public bool Equals(PerLanguage? other) =>
            other is not null && Value.Count == other.Value.Count
            && Value.All(pair => other.Value.TryGetValue(pair.Key, out var ms) && ms == pair.Value);

        public override int GetHashCode() => Value.Count;
    }

    /// The limit in `language`; null when a per-language limit names none for it.
    public int? Milliseconds(CodeLanguage language) => this switch
    {
        All a => a.Value,
        PerLanguage p => p.Value.TryGetValue(RawEnum.Of(language), out var ms) ? ms : null,
        _ => null,
    };

    public sealed class Coding : JsonConverter<TestTimeLimit>
    {
        public override TestTimeLimit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // A whole number, as Swift reads an `Int` (`3.0` included); otherwise a limit per language.
            if (reader.TokenType == JsonTokenType.Number)
            {
                var number = new JSONValue.Coding().Read(ref reader, typeof(JSONValue), options);
                return number is JSONValue.Int { Value: >= int.MinValue and <= int.MaxValue } ms
                    ? new All((int)ms.Value)
                    : throw new JsonException("A time limit is a whole number of milliseconds.");
            }
            return new PerLanguage(JsonSerializer.Deserialize(ref reader, CoreJson.Default.DictionaryStringInt32)
                ?? throw new JsonException("Expected a time limit."));
        }

        public override void Write(Utf8JsonWriter writer, TestTimeLimit value, JsonSerializerOptions options)
        {
            switch (value)
            {
                case All a: writer.WriteNumberValue(a.Value); break;
                case PerLanguage p: JsonSerializer.Serialize(writer, p.Value, CoreJson.Default.DictionaryStringInt32); break;
            }
        }
    }
}

public sealed record FollowUp
{
    [JsonRequired] public string Question { get; set; } = "";
    [JsonRequired] public string GoodAnswer { get; set; } = "";
    /// The figures that go up with it, by id or id:group, as their groups' roles allow.
    public List<string>? Figures { get; set; }
    /// A deep dive's second push: what to ask when the first answer stays at the surface.
    public string? Push { get; set; }

    public FollowUp(string question, string goodAnswer, List<string>? figures = null, string? push = null)
    {
        Question = question; GoodAnswer = goodAnswer; Figures = figures; Push = push;
    }

    [JsonConstructor] internal FollowUp() { }
}

/// Minutes per phase for a reference 45-minute interview; scaled to the configured length.
public sealed record TimePlan
{
    [JsonRequired] public double Intro { get; set; }
    [JsonRequired] public double Clarify { get; set; }
    [JsonRequired] public double Approach { get; set; }
    [JsonRequired] public double Coding { get; set; }
    [JsonRequired] public double Testing { get; set; }
    [JsonRequired] public double FollowUps { get; set; }
    [JsonRequired] public double WrapUp { get; set; }

    [JsonConstructor]
    public TimePlan(double intro, double clarify, double approach, double coding, double testing, double followUps, double wrapUp)
    {
        Intro = intro; Clarify = clarify; Approach = approach; Coding = coding;
        Testing = testing; FollowUps = followUps; WrapUp = wrapUp;
    }

    /// A new value each time: a record is a reference, and Swift's `static let` a value.
    public static TimePlan Standard45 => new(intro: 2, clarify: 4, approach: 9, coding: 18, testing: 6, followUps: 4, wrapUp: 2);

    [JsonIgnore] public double Total => Intro + Clarify + Approach + Coding + Testing + FollowUps + WrapUp;

    public double Minutes(Phase phase) => phase switch
    {
        Phase.Intro => Intro,
        Phase.Clarify => Clarify,
        Phase.Approach => Approach,
        Phase.Coding => Coding,
        Phase.Testing => Testing,
        Phase.FollowUps => FollowUps,
        Phase.WrapUp => WrapUp,
        _ => 0,
    };

    /// The same proportions stretched or squeezed to `totalMinutes`.
    public TimePlan Scaled(double totalMinutes)
    {
        var f = totalMinutes / Math.Max(Total, 1);
        return new TimePlan(intro: Intro * f, clarify: Clarify * f, approach: Approach * f, coding: Coding * f,
            testing: Testing * f, followUps: FollowUps * f, wrapUp: WrapUp * f);
    }
}

public sealed record RubricItem
{
    [JsonRequired] public RubricDimension Dimension { get; set; }
    [JsonRequired] public string Strong { get; set; } = "";
    [JsonRequired] public string Weak { get; set; } = "";

    public RubricItem(RubricDimension dimension, string strong, string weak)
    {
        Dimension = dimension; Strong = strong; Weak = weak;
    }

    [JsonConstructor] internal RubricItem() { }
}

[JsonConverter(typeof(RawEnum<RubricDimension>))]
public enum RubricDimension
{
    ProblemSolving, Coding, Communication, Testing, Complexity,
    // System design; communication is shared.
    Requirements, Estimation, Architecture, DeepDive, Tradeoffs,
    // Build; testing and communication are shared.
    Modelling, Extensibility, Correctness, CodeQuality,
    // An ML system design round; communication is shared.
    Framing, DataAndFeatures, ModelChoice, Evaluation, ServingAndMonitoring,
}

public static class RubricDimensionExtensions
{
    extension(RubricDimension)
    {
        /// What a session of this format is judged on, in the order every screen shows them. A system design session's depend on
        /// its kind of round.
        public static List<RubricDimension> Dimensions(SessionFormat format, DesignRound round = DesignRound.Hld) => format switch
        {
            SessionFormat.Coding => [RubricDimension.ProblemSolving, RubricDimension.Coding, RubricDimension.Testing, RubricDimension.Complexity,
                RubricDimension.Communication],
            SessionFormat.SystemDesign => round.Dimensions,
            SessionFormat.Build => [RubricDimension.Modelling, RubricDimension.Extensibility, RubricDimension.Correctness,
                RubricDimension.CodeQuality, RubricDimension.Testing, RubricDimension.Communication],
            // Help on a card or a story writes no report; its notes say whether what was said is right and well told.
            SessionFormat.Card => [RubricDimension.Correctness, RubricDimension.Communication],
            SessionFormat.Story => [RubricDimension.Communication],
            // A Codebase Interview is judged on its own six dimensions (`CodebaseDimension`), not these.
            SessionFormat.Codebase => [RubricDimension.ProblemSolving, RubricDimension.Communication],
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };
    }
}

/// What kind of interview a dossier is for: code that runs against tests, a system drawn on a board and talked through, or
/// classes designed and built. The engine, voices and report are shared.
[JsonConverter(typeof(RawEnum<SessionFormat>))]
public enum SessionFormat
{
    Coding, SystemDesign, Build,
    /// A Fundamentals card and a Behavioural story question: talk only, and only in help.
    Card, Story,
    /// A Codebase Interview: a project someone else wrote, its phases opened by passing runs, with or without the
    /// assistant in the room.
    Codebase,
}

public static class SessionFormatExtensions
{
    extension(SessionFormat format)
    {
        public bool IsTalk => format is SessionFormat.Card or SessionFormat.Story;
        /// The candidate's code is a project of files, written as one text (`BuildProjectText`).
        public bool IsProject => format is SessionFormat.Build or SessionFormat.Codebase;
    }
}
