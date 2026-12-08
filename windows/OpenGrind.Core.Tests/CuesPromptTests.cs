using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Core.Tests;

/// The prompts of a session with board data: the board part of its room with the session sheet filled in, and
/// their sizes. Its own snapshots; PromptSnapshotTests pins every prompt of a question with no board data.
/// A design walkthrough's teacher lists the question's picture from this board's menu in its first step (7 Dec).
public class CuesPromptTests
{
    /// The digests recorded, in `shared/fixtures/prompts/cues-snapshot.json`, by the Mac's test (`OPENGRIND_RECORD_CUES_SNAPSHOT=1
    /// swift test --filter CuesPromptTests`); this test reads the same file, so when it passes the Windows prompts are the Mac's bytes.
    private static string Fixture([System.Runtime.CompilerServices.CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", "..", "shared", "fixtures", "prompts", "cues-snapshot.json"));

    /// Facts made up for the snapshots, in neutral words: no question's names or values, so the snapshots move only when the
    /// prompts or the sheet's rules do.
    private static SheetFacts Facts => new(JSONValue.Parse("""
        {
          "kind": "function",
          "params": [{
            "name": "a", "type": "list<int>", "passed": true, "drawn": "drawn as a row", "draw": {"form": "row"}, "figure": "a",
            "values": "1 2", "one": "0", "pair": ["0", "1"]
          }],
          "class": null, "tables": [], "example": null,
          "tests": ["t-a", "t-b"], "solutions": ["s-a"], "wrong": [["w-a", "t-b"]],
          "assumptions": [], "formulas": [], "stages": [],
          "figures": [{"id": "f-a", "parts": ["p-a", "p-b"], "groups": ["g-a"]}],
          "pictures": [], "views": {"run": ["row"], "norun": ["row"]},
          "see": "a", "put": ["a", "1 2"], "data": ["a", "a", "0", ["0", "1"]],
          "has": {"tests": true, "estimates": false, "figures": true, "stages": false}
        }
        """));

    internal static BoardData Board => new(Facts.Json);

    /// The same facts with two runs listed (facts.runs), so the lesson's part holds how to walk one.
    private static SheetFacts FactsWithRuns
    {
        get
        {
            var json = new Dictionary<string, JSONValue>(Facts.Json.ObjectValue!)
            {
                ["runs"] = JSONValue.Parse("""
                    [{"solution": "s-a", "test": "t-a", "steps": 4, "by": "loop", "shows": ["a", "variables"]},
                     {"solution": "w-a", "test": "t-b", "steps": 3, "by": "call", "fn": "f", "shows": ["a", "calls"], "wrong": true}]
                    """),
            };
            return new SheetFacts(new JSONValue.Object(json));
        }
    }

    private static InterviewConfig Config(PromptSnapshotTests.Kind kind, SessionPurpose purpose, BoardDrawingPolicy? drawing, Strictness strictness, BoardData? board) =>
        new(PromptSnapshotTests.DossierOf(kind), language: kind == PromptSnapshotTests.Kind.Sql ? CodeLanguage.Sql : CodeLanguage.Python,
            interviewerName: "Sam", candidateName: "Ada", mode: IOMode.Voice, strictness: strictness, boardDrawing: drawing, purpose: purpose, board: board);

    private static IEnumerable<BoardDrawingPolicy?> Drawings => new BoardDrawingPolicy?[] { null }.Concat(RawEnum.AllCases<BoardDrawingPolicy>().Select(d => (BoardDrawingPolicy?)d));

    private static string Kinds(PromptSnapshotTests.Kind kind) => PromptSnapshotTests.Name(kind);

    // MARK: - Snapshots

    private static List<PromptSnapshotTests.Entry> Texts()
    {
        var output = new List<PromptSnapshotTests.Entry>();
        string Attempt(Func<string> make)
        {
            try { return make(); }
            catch (Exception error) { return $"ERROR: {error}"; }
        }
        foreach (var room in new[] { BoardRoom.Lesson, BoardRoom.Interview })
        {
            foreach (var (name, verbs, when) in new (string, List<string>, SheetWhen)[]
            {
                ("always", ClientInfo.UnrecordedVerbs, SheetWhen.Always), ("asked", ClientInfo.UnrecordedVerbs, SheetWhen.Asked), ("off", [], SheetWhen.Always),
            })
            {
                var sheet = new SessionSheet(Facts, room, verbs, when);
                output.Add(new($"cuesPart.{RawEnum.Of(room)}.{name}", [("text", Attempt(() => TalkerPrompt.CuesPart(sheet)))]));
            }
        }
        var walked = new SessionSheet(FactsWithRuns, BoardRoom.Lesson, ClientInfo.UnrecordedVerbs, SheetWhen.Always);
        output.Add(new("cuesPart.lesson.runs", [("text", Attempt(() => TalkerPrompt.CuesPart(walked)))]));
        var walking = new SessionSheet(Facts, BoardRoom.Lesson, ClientInfo.UnrecordedVerbs, SheetWhen.Always, walks: true);
        output.Add(new("cuesPart.lesson.walk", [("text", Attempt(() => TalkerPrompt.CuesPart(walking)))]));
        foreach (var kind in new[] { PromptSnapshotTests.Kind.Hld, PromptSnapshotTests.Kind.Ml, PromptSnapshotTests.Kind.Coding })
        {
            var config = Config(kind, SessionPurpose.Learn, null, Strictness.Standard, Board);
            config.TeachingStyle = TeachingStyle.Walkthrough;
            output.Add(new($"talker.{Kinds(kind)}.walk", [("default", Attempt(() => new TalkerPrompt(config).SystemPrompt))]));
        }
        var build = Config(PromptSnapshotTests.Kind.BuildStaged, SessionPurpose.Learn, null, Strictness.Standard, Board);
        build.Dossier = Fixtures.BuildWalkDossier;
        build.TeachingStyle = TeachingStyle.Walkthrough;
        output.Add(new("talker.build.walk", [("default", Attempt(() => new TalkerPrompt(build).SystemPrompt))]));
        foreach (var kind in RawEnum.AllCases<PromptSnapshotTests.Kind>())
        {
            foreach (var purpose in RawEnum.AllCases<SessionPurpose>())
            {
                var talker = new List<(string Name, string Text)>();
                var thinker = new List<(string Name, string Text)>();
                foreach (var drawing in Drawings)
                {
                    foreach (var strictness in RawEnum.AllCases<Strictness>())
                    {
                        var config = Config(kind, purpose, drawing, strictness, Board);
                        var name = $"{(drawing is { } d ? RawEnum.Of(d) : "default")}.{RawEnum.Of(strictness)}";
                        talker.Add((name, Attempt(() => new TalkerPrompt(config).SystemPrompt)));
                        thinker.Add((name, Attempt(() => new ThinkerSession(config).SystemPrompt)));
                    }
                }
                output.Add(new($"talker.{Kinds(kind)}.{RawEnum.Of(purpose)}", talker));
                output.Add(new($"thinker.{Kinds(kind)}.{RawEnum.Of(purpose)}", thinker));
            }
        }
        return output;
    }

    [Fact]
    public void Snapshots()
    {
        var texts = Texts();
        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Fixture()));
        var expected = document.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!);
        Assert.True(texts.Select(e => e.Key).ToHashSet().SetEquals(expected.Keys), "the keys changed: record again");
        var changed = new List<string>();
        foreach (var (key, variants) in texts)
        {
            foreach (var v in variants) Assert.False(v.Text.StartsWith("ERROR:", StringComparison.Ordinal), $"{key} {v.Name}: {v.Text}");
            if (PromptSnapshotTests.Digest(variants) != expected[key]) changed.Add($"{key} changed");
        }
        Assert.True(changed.Count == 0, string.Join("\n", changed));
    }

    // MARK: - What the session gets

    [Fact]
    public void CuesOnUsesTheRoomsPartAndTheSheet()
    {
        foreach (var kind in RawEnum.AllCases<PromptSnapshotTests.Kind>())
        {
            foreach (var purpose in RawEnum.AllCases<SessionPurpose>())
            {
                foreach (var drawing in Drawings)
                {
                    var config = Config(kind, purpose, drawing, Strictness.Standard, Board);
                    var note = TalkerPrompt.BoardNote(config);
                    var room = CueRights.Room(purpose);
                    Assert.Equal(TalkerPrompt.CuesNote(Facts, room, config.DrawingPolicy), note);
                    Assert.Contains(PromptLibrary.Part(room != BoardRoom.Interview ? "cues-lesson" : "cues-interview",
                        new Dictionary<string, string> { ["SHEET"] = "", ["RUNS"] = "" }), note);
                    var voice = new TalkerPrompt(config).SystemPrompt;
                    Assert.True(voice.Contains(note, StringComparison.Ordinal), $"{kind} {purpose} {(drawing is { } d ? RawEnum.Of(d) : "default")}: the voice lacks the board part");
                    // A lesson's watcher writes ready lines with tags, so it reads the same part and sheet as the voice.
                    var watcherTemplate = PromptLibrary.Template(PromptName.Watcher(config));
                    if (watcherTemplate.Contains("{{BOARD_DRAWING}}", StringComparison.Ordinal))
                    {
                        Assert.Contains(note, new ThinkerSession(config).SystemPrompt);
                    }
                    // Round four: the interview thinker chooses what goes up and writes the tag into the line it prepares, so it
                    // reads the voice's board part and sheet after its own rule for that, before the problem.
                    if (room == BoardRoom.Interview)
                    {
                        var thinker = new ThinkerSession(config).SystemPrompt;
                        var choice = ThinkerSession.BoardChoice(config);
                        Assert.True(choice.Contains(note, StringComparison.Ordinal) && thinker.Contains(choice, StringComparison.Ordinal), $"{kind} {drawing}");
                        Assert.True(thinker.IndexOf("# The board", StringComparison.Ordinal) < thinker.IndexOf("# The problem", StringComparison.Ordinal));
                        // The interviewer's board part comes after its examples, just before the problem.
                        Assert.True(voice.IndexOf(note, StringComparison.Ordinal) > voice.IndexOf("# Examples", StringComparison.Ordinal));
                    }
                }
            }
        }
    }

    /// A walkthrough's sheet is the lesson's, verbs and all, but for its words on when a group goes up and on names of its own;
    /// it reaches the prompt only for a design walkthrough, and help never walks.
    [Fact]
    public void AWalkthroughsSheetChangesOnlyItsWords()
    {
        var menu = Facts.Json;
        if (menu is JSONValue.Object all)
        {
            var copy = new Dictionary<string, JSONValue>(all.Value)
            {
                ["figures"] = JSONValue.Parse("""[{"id": "f-a", "parts": ["p-a", "p-b"], "groups": ["g-a", "g-b"], "roles": [["g-a", "setup", null], ["g-b", "answer", null]]}]"""),
            };
            menu = new JSONValue.Object(copy);
        }
        var facts = new SheetFacts(menu);
        var lesson = new SessionSheet(facts, BoardRoom.Lesson, ClientInfo.UnrecordedVerbs);
        var walk = new SessionSheet(facts, BoardRoom.Lesson, ClientInfo.UnrecordedVerbs, walks: true);
        Assert.Equal(lesson.ListedVerbs, walk.ListedVerbs);
        var a = lesson.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var b = walk.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(a.Length, b.Length);
        var changed = a.Zip(b).Where(pair => pair.First != pair.Second).ToList();
        Assert.True(changed.Count == 2, "the roles line and the own-names line");
        Assert.Contains(changed, pair => pair.Second.Contains("as you pose the question", StringComparison.Ordinal));
        Assert.Contains(changed, pair => pair.Second.Contains("as you explain them", StringComparison.Ordinal));

        var config = Config(PromptSnapshotTests.Kind.Hld, SessionPurpose.Learn, null, Strictness.Standard, Board);
        Assert.False(CueRights.Walks(config));
        config.TeachingStyle = TeachingStyle.Walkthrough;
        Assert.True(CueRights.Walks(config));
        Assert.StartsWith(PromptLibrary.Template("cues-lesson-walk")[..40], TalkerPrompt.BoardNote(config), StringComparison.Ordinal);
        config.Purpose = SessionPurpose.Help;
        Assert.False(CueRights.Walks(config));
        var coding = Config(PromptSnapshotTests.Kind.Coding, SessionPurpose.Learn, null, Strictness.Standard, Board);
        coding.TeachingStyle = TeachingStyle.Walkthrough;
        Assert.True(CueRights.Walks(coding), "a DSA walkthrough has its own prompt");
        Assert.StartsWith(PromptLibrary.Template("cues-lesson-walk")[..40], TalkerPrompt.BoardNote(coding), StringComparison.Ordinal);
        var build = Config(PromptSnapshotTests.Kind.BuildStaged, SessionPurpose.Learn, null, Strictness.Standard, Board);
        build.TeachingStyle = TeachingStyle.Walkthrough;
        Assert.False(CueRights.Walks(build), "a Build walkthrough has no prompt yet, so it is taught as Socratic");
    }

    /// The learn thinker's playbook walks with runs only when the sheet lists them. Without runs its prompt is the
    /// template with the slot left empty, byte for byte what it was before the slot existed.
    [Fact]
    public void TheThinkerWalksWithRunsOnlyWhenTheSheetListsThem()
    {
        var line = PromptLibrary.Part("board-runs-thinker");
        foreach (var kind in RawEnum.AllCases<PromptSnapshotTests.Kind>())
        {
            foreach (var purpose in RawEnum.AllCases<SessionPurpose>())
            {
                foreach (var (board, runs) in new[] { (Board, false), (new BoardData(FactsWithRuns.Json), true) })
                {
                    var config = Config(kind, purpose, BoardDrawingPolicy.Teaching, Strictness.Standard, board);
                    var thinker = new ThinkerSession(config).SystemPrompt;
                    var lists = TalkerPrompt.ListsRuns(config);
                    Assert.True(runs || !lists, $"{kind} {purpose}");
                    if (kind == PromptSnapshotTests.Kind.Coding && purpose == SessionPurpose.Learn) Assert.Equal(runs, lists);
                    var slot = PromptLibrary.Template(PromptName.Watcher(config)).Contains("{{PLAYBOOK_RUNS}}", StringComparison.Ordinal);
                    Assert.True(thinker.Contains(line, StringComparison.Ordinal) == (lists && purpose != SessionPurpose.Interview && slot), $"{kind} {purpose} runs {runs}");
                    if (runs || purpose != SessionPurpose.Learn) continue;
                    var template = PromptLibrary.Template(PromptName.Watcher(config)).Replace("{{PLAYBOOK_RUNS}}", "", StringComparison.Ordinal);
                    Assert.True(thinker == new ThinkerSession(config, template).SystemPrompt, $"{kind}: the prompt without runs moved");
                }
            }
        }
    }

    /// A question with no board data: the voice is told it draws nothing (`board-off.md`), and the interview thinker gets no board part.
    [Fact]
    public void NoBoardDataDrawsNothing()
    {
        var off = PromptLibrary.Part("board-off");
        foreach (var kind in RawEnum.AllCases<PromptSnapshotTests.Kind>())
        {
            foreach (var purpose in RawEnum.AllCases<SessionPurpose>())
            {
                foreach (var drawing in Drawings)
                {
                    var config = Config(kind, purpose, drawing, Strictness.Standard, null);
                    Assert.Equal(off, TalkerPrompt.BoardNote(config));
                    Assert.True(new TalkerPrompt(config).SystemPrompt.Contains(off, StringComparison.Ordinal), $"{kind} {purpose}");
                    Assert.Equal("", ThinkerSession.BoardChoice(config));
                }
            }
        }
    }

    /// A help room's sheet is fixed for the session, so what opens when the solution is shown is one line made by code: the
    /// solutions' runs the lesson lists and the help room did not, try, every group of a figure, and a worked number with its
    /// working; nothing for a session with none of them.
    [Fact]
    public void WhatTheBoardOpensOnceTheSolutionIsShown()
    {
        var facts = new SheetFacts(JSONValue.Parse("""
            {"has": {"tests": true, "estimates": false, "figures": true, "stages": false},
             "figures": [{"id": "f", "parts": ["a"], "groups": ["g"]}],
             "runs": [{"solution": "one-pass", "test": "t", "steps": 3, "by": "loop", "shows": ["a"]},
                      {"solution": "greedy", "test": "trap", "steps": 2, "by": "loop", "shows": ["a"], "wrong": true}]}
            """));
        var line = SessionSheet.OpenedLine(facts, ["try"], ["show", "add", "run", "step", "try"]) ?? "";
        Assert.True(line.Contains("one-pass", StringComparison.Ordinal) && !line.Contains("greedy", StringComparison.Ordinal)
            && line.Contains("try", StringComparison.Ordinal) && line.Contains("group", StringComparison.Ordinal));
        Assert.Null(SessionSheet.OpenedLine(new SheetFacts(JSONValue.Parse("""{"has": {"tests": false}}""")), [], ["clear"]));
        // A help room reads no worked number until then (cues.json rights.takes worked), so a note's working opens with it.
        Assert.True(SessionSheet.OpenedLine(new SheetFacts(JSONValue.Parse("""{"has": {"tests": false}}""")), [], ["note"])?.Contains("working", StringComparison.Ordinal) == true);
    }

    /// The sheet and the cue reader take a drawing policy through one mapping, `CueRights` (R16): the sheet lists exactly the
    /// verbs the reader allows for the room, the question and the policy, and says "asked" exactly when the policy holds verbs on
    /// a turn that asks for no drawing.
    [Fact]
    public void TheSheetListsWhatTheReaderAllows()
    {
        var files = CueConformanceTests.Files("sheets");
        Assert.NotEmpty(files);
        foreach (var path in files)
        {
            var facts = new SheetFacts(CueConformanceTests.Json(path)["facts"]!);
            foreach (var room in RawEnum.AllCases<BoardRoom>())
            {
                foreach (var policy in RawEnum.AllCases<BoardDrawingPolicy>())
                {
                    var sheet = TalkerPrompt.CuesSheet(facts, room, policy);
                    // R9 of round three: an interview on a question with nothing to put lists no put (sheet.json build.verbs).
                    var json = facts.Json;
                    var puttable = room != BoardRoom.Interview || (json["params"]?.ArrayValue ?? []).Any(p => p["passed"]?.BoolValue == true)
                        || (json["tables"]?.ArrayValue ?? []).Count > 0;
                    // build.verbs: run and step are left out when the facts list no run; a help room lists only the
                    // wrong ideas' runs (build.runs).
                    var walkable = (json["runs"]?.ArrayValue ?? []).Any(r => room != BoardRoom.Help || r["wrong"]?.BoolValue == true);
                    // build.verbs: a room that takes no answers (formats/cues.json rights.takes: an interview, help) shows only example
                    // groups, so with no figure that starts with one, no show or add.
                    var showable = room == BoardRoom.Lesson || room == BoardRoom.Debrief || (json["figures"]?.ArrayValue ?? []).Any(f =>
                        f["roles"]?.ArrayValue?.FirstOrDefault()?.ArrayValue?.Skip(1).FirstOrDefault()?.StringValue == "example");
                    var allowed = CueRights.Verbs(room, facts.Has, policy)
                        .Where(v => (v != "put" || puttable) && (walkable || (v != "run" && v != "step")) && (showable || (v != "show" && v != "add"))).ToHashSet();
                    var label = $"{System.IO.Path.GetFileName(path)} {RawEnum.Of(room)} {RawEnum.Of(policy)}";
                    Assert.True(sheet.ListedVerbs.ToHashSet().SetEquals(allowed), label);
                    Assert.True(sheet.When == CueRights.When(room), label);
                    Assert.Equal(TalkerPrompt.CuesPart(sheet), TalkerPrompt.CuesNote(facts, room, policy));
                }
            }
        }
    }

    /// `opengrind dev sheet` renders through `SessionSheet.lines`: every conformance question's facts on one line each, in
    /// every room, give the reference's texts in input order.
    [Fact]
    public void DevSheetLinesRenderEveryConformanceQuestion()
    {
        var files = CueConformanceTests.Files("sheets");
        Assert.NotEmpty(files);
        var input = new StringBuilder("\n");
        var want = new List<SessionSheet.Line>();
        var rooms = Enum.GetValues<BoardRoom>().ToList();
        foreach (var path in files)
        {
            var file = CueConformanceTests.Json(path);
            var id = Path.GetFileNameWithoutExtension(path);
            var verbs = file["sets"]!["client"]!.ArrayValue!.Select(v => v.StringValue!).ToList();
            var cases = file["cases"]!.ArrayValue!;
            input.Append(new JSONValue.Object(new Dictionary<string, JSONValue> { ["id"] = id, ["facts"] = file["facts"]! }).CompactText).Append("\n\n");
            foreach (var room in rooms)
            {
                var index = cases.FindIndex(c => c["room"]?.StringValue == RawEnum.Of(room) && c["set"]?.StringValue == "client" && c["when"]?.StringValue == "always");
                Assert.True(index >= 0);
                var c = cases[index];
                while (c["text"] is null) c = cases[(int)c["as"]!.IntValue!.Value];
                want.Add(new SessionSheet.Line(id, RawEnum.Of(room), verbs, "always", c["text"]!.StringValue!));
            }
        }
        var have = SessionSheet.Lines(input.ToString(), rooms, ClientInfo.Current.Verbs, SheetWhen.Always);
        Assert.Equal(want.Count, have.Count);
        for (var i = 0; i < have.Count; i++)
        {
            var h = have[i];
            var w = want[i];
            Assert.True(h.Id == w.Id && h.Room == w.Room && h.When == w.When && h.Text == w.Text, $"{w.Id} {w.Room}");
        }
        Assert.Throws<SessionSheet.LineError>(() => SessionSheet.Lines("\n{\"id\": \"x\"}", [BoardRoom.Lesson], [], SheetWhen.Always));
        Assert.Throws<SessionSheet.LineError>(() => SessionSheet.Lines("not json", [BoardRoom.Lesson], [], SheetWhen.Always));
    }

    // MARK: - Sizes

    private static int Scalars(string text) => text.EnumerateRunes().Count();

    /// What the board part costs every turn of a session (plan S2): each part alone, and with the sheet of every conformance
    /// question, given this build's verbs, at the when the app gives that room (`CueRights.when`): an interview's sheet always
    /// names the moments and a lesson's never does, so a lesson with the asked line is no session's cost. The Mac's test holds the
    /// notes on how each limit was set (CuesPromptTests.swift).
    [Fact]
    public void SizesStayInTheirBudgets()
    {
        (BoardRoom Room, string Part, int Alone, int WithSheet)[] budgets =
        [
            (BoardRoom.Lesson, "cues-lesson", 2830, 15160), (BoardRoom.Interview, "cues-interview", 1960, 7160),
        ];
        // How to walk a run (board-runs.md) joins a lesson's part only when its sheet lists runs, so a question
        // without runs pays nothing.
        const int runsAlone = 880, withRuns = 15930;
        Assert.True(Scalars(PromptLibrary.Template("board-runs")) <= runsAlone);
        // A lesson that records the learner's runs adds the rules for theirs (board-runs-yours.md), and its sheet
        // lists try, and run and step with no stored runs.
        const int yoursAlone = 630, recording = 16710;
        Assert.True(Scalars(PromptLibrary.Template("board-runs-yours")) <= yoursAlone);
        var @long = Enumerable.Range(0, 4).Select(i => (JSONValue)new JSONValue.Object(new Dictionary<string, JSONValue>
        {
            ["solution"] = "one-pass-lowest-price", ["test"] = "example-2", ["steps"] = 12, ["by"] = "call", ["fn"] = "walk-the-grid",
            ["shows"] = new List<JSONValue> { "temperatures", "answer", "stack", "variables" }, ["wrong"] = i == 3,
        })).ToList();
        var files = CueConformanceTests.Files("sheets");
        Assert.NotEmpty(files);
        foreach (var budget in budgets)
        {
            var alone = Scalars(PromptLibrary.Template(budget.Part));
            Assert.True(alone <= budget.Alone, $"{budget.Part} is {alone} characters");
            foreach (var path in files)
            {
                var json = CueConformanceTests.Json(path)["facts"]!;
                if (json.ObjectValue is not { } fields) continue;
                var plain = new Dictionary<string, JSONValue>(fields);
                plain.Remove("runs");
                var walked = new Dictionary<string, JSONValue>(plain) { ["runs"] = new JSONValue.Array(@long) };
                foreach (var (facts, hasRuns) in new[] { ((JSONValue)new JSONValue.Object(plain), false), (new JSONValue.Object(walked), true) })
                {
                    var sheet = new SessionSheet(new SheetFacts(facts), budget.Room, ClientInfo.UnrecordedVerbs, CueRights.When(budget.Room));
                    var part = TalkerPrompt.CuesPart(sheet);
                    var size = Scalars(part);
                    var limit = hasRuns && budget.Room == BoardRoom.Lesson ? withRuns : budget.WithSheet;
                    var name = System.IO.Path.GetFileName(path);
                    Assert.True(size <= limit, $"{budget.Part} with the sheet of {name}{(hasRuns ? " and runs" : "")} is {size} characters");
                    // The walking rules come with runs and only with them; an interview never has them.
                    Assert.True(part.Contains("RUNS.", StringComparison.Ordinal) == (hasRuns && sheet.ListedVerbs.Contains("run")), $"{budget.Part} {name}");
                    Assert.True(budget.Room == BoardRoom.Lesson || !part.Contains("RUNS.", StringComparison.Ordinal));
                    if (budget.Room != BoardRoom.Lesson) continue;
                    var records = new SessionSheet(new SheetFacts(facts), budget.Room, ClientInfo.Current.Verbs, CueRights.When(budget.Room), records: true);
                    var recordingSize = Scalars(TalkerPrompt.CuesPart(records));
                    Assert.True(recordingSize <= recording, $"{name} recording{(hasRuns ? " with runs" : "")} is {recordingSize}");
                }
            }
        }
    }

    // MARK: - Templates

    private static string Prompts([System.Runtime.CompilerServices.CallerFilePath] string file = "") =>
        Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(file)))!, "mac", "Sources", "OpenGrindCore", "Resources", "Prompts");

    /// Every tag a template or a board part writes is a cue or the literal form: no template teaches another grammar.
    [Fact]
    public void EveryTagInAPromptIsACueOrItsForm()
    {
        var names = Directory.GetFiles(Prompts()).Where(f => f.EndsWith(".md", StringComparison.Ordinal)).Select(Path.GetFileNameWithoutExtension).OfType<string>().ToList();
        var grammar = new CueGrammar();
        var failures = new List<string>();
        foreach (var name in names.Where(n => n != "cues-lesson" && n != "cues-lesson-walk" && n != "cues-interview"))
        {
            foreach (var tag in grammar.Tags(PromptLibrary.Template(name)))
            {
                if (!(grammar.IsValid(tag) || grammar.IsForm(tag))) failures.Add($"{name}: {tag} is neither a cue nor its form");
            }
        }
        foreach (var (part, slots) in new[] { ("cues-lesson", new[] { "RUNS", "SHEET" }), ("cues-lesson-walk", new[] { "RUNS", "SHEET" }), ("cues-interview", new[] { "SHEET" }) })
        {
            var text = PromptLibrary.Template(part);
            Assert.Equal(slots, PromptLibrary.Placeholders(text));
            Assert.EndsWith("{{SHEET}}", text.Trim(), StringComparison.Ordinal);
            foreach (var tag in grammar.Tags(text)) if (!grammar.IsForm(tag)) failures.Add($"{part}: {tag}");
        }
        Assert.Empty(failures);
    }

    /// The cue grammar as formats/cues.json states it (tag.wrapper, tag.split and each verb's pattern with its tokens filled in), for
    /// telling a tag that is no cue from a cue. The reader itself is CueReader's; this is the grammar alone.
    private sealed class CueGrammar
    {
        private readonly Regex wrapper;
        private readonly Dictionary<string, Regex> patterns = [];

        public CueGrammar()
        {
            var cues = JSONValue.Parse(BoardFormats.Data("cues"));
            var figure = JSONValue.Parse(BoardFormats.Data("figure"));
            var tokens = new Dictionary<string, string>();
            foreach (var (key, value) in figure["address"]?["tokens"]?.ObjectValue ?? []) if (value.StringValue is { } text) tokens[key] = text;
            foreach (var (key, value) in cues["tokens"]?.ObjectValue ?? []) if (value.StringValue is { } text) tokens[key] = text;
            if (figure["sketch"]?["num"]?.StringValue is { } num) tokens["num"] = num;
            string Expand(string pattern)
            {
                var output = pattern;
                for (var pass = 0; pass < 8; pass++)
                {
                    var next = new StringBuilder();
                    var rest = output;
                    int open, close;
                    while ((open = rest.IndexOf('<')) >= 0 && (close = rest.IndexOf('>', open)) >= 0)
                    {
                        var name = rest[(open + 1)..close];
                        next.Append(rest, 0, open);
                        if (name.Length > 0 && name.All(c => c is >= 'a' and <= 'z') && tokens.TryGetValue(name, out var token)) next.Append(token);
                        else next.Append(rest, open, close - open + 1);
                        rest = rest[(close + 1)..];
                    }
                    next.Append(rest);
                    if (next.ToString() == output) break;
                    output = next.ToString();
                }
                return output;
            }
            wrapper = new Regex("^" + (cues["tag"]?["wrapper"]?.StringValue ?? "") + "$", RegexOptions.CultureInvariant);
            foreach (var (verb, value) in cues["verbs"]?.ObjectValue ?? [])
            {
                if (value["pattern"]?.StringValue is not { } pattern) continue;
                patterns[verb] = new Regex("^(?:" + Expand(pattern) + ")$", RegexOptions.CultureInvariant);
            }
        }

        /// Each [BOARD …] written in a text, the literal "[BOARD …]" that names the form aside.
        public List<string> Tags(string text) =>
            Regex.Matches(text, @"\[BOARD[^\]\n]*\]").Select(m => m.Value).Where(t => t != "[BOARD …]").ToList();

        /// The tag's cues: split at ; outside double quotes and trimmed, or null when the tag itself is no tag.
        private List<string>? Cues(string tag)
        {
            if (!wrapper.IsMatch(tag)) return null;
            var inner = tag["[BOARD ".Length..^1];
            var output = new List<string>();
            var current = new StringBuilder();
            var quoted = false;
            foreach (var c in Characters.Of(inner))
            {
                if (c == "\"") quoted = !quoted;
                if (c == ";" && !quoted) { output.Add(current.ToString()); current.Clear(); continue; }
                current.Append(c);
            }
            output.Add(current.ToString());
            var trimmed = output.Select(c => c.Trim(' ', '\t')).ToList();
            return quoted || trimmed.Any(c => c.Length == 0) ? null : trimmed;
        }

        /// Whether every cue of the tag matches its verb's pattern whole.
        public bool IsValid(string tag)
        {
            if (Cues(tag) is not { } cues) return false;
            return cues.All(cue =>
            {
                var verb = cue.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
                return verb is not null && patterns.TryGetValue(verb, out var pattern) && pattern.IsMatch(cue);
            });
        }

        private static bool Uppercase(int scalar) =>
            Rune.IsValid(scalar) && Rune.GetUnicodeCategory(new Rune(scalar)) is UnicodeCategory.UppercaseLetter or UnicodeCategory.TitlecaseLetter;

        /// Whether the tag shows a cue's form only: each cue a verb of the format followed by meta-names in capitals, the format's
        /// own small words (to, as, named, all) and punctuation, with no name or value of anyone's.
        public bool IsForm(string tag)
        {
            if (Cues(tag) is not { } cues) return tag == "[BOARD CUE]" || tag == "[BOARD CUE; CUE]";
            return cues.All(cue =>
            {
                var words = cue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 0 || !patterns.ContainsKey(words[0])) return Characters.Of(cue).All(c => Characters.IsUppercase(c) || c == " ");
                return words.Skip(1).All(word =>
                    new[] { "to", "as", "named", "all", "=", "|", "...", "[", "]" }.Contains(word)
                    || CueScalars.Of(word).All(s => Uppercase(s) || (s < 128 && ":#.,[]|".Contains((char)s))));
            });
        }
    }
}
