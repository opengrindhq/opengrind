using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// Every prompt the app renders, pinned byte for byte by digest. The digests are `shared/fixtures/prompts/prompt-snapshot.json`,
/// recorded by the Mac's test (`OPENGRIND_RECORD_PROMPT_SNAPSHOT=1 swift test --filter PromptSnapshotTests`); this test reads the
/// same file, so when it passes the Windows prompts are the Mac's bytes. A prompt change is made in the Swift first and recorded
/// there, and its notes are in the Swift test.
/// Since 7 Dec the design keys (`talker.hld.*`, `talker.ml.*`) carry the question as a lesson's first step, so a design lesson's
/// numbered steps start with "The question".
/// Since 15 Dec a Build lesson whose first step names one group of the class picture opens on that group (`talker.build.walk`, `.steps`).
///
/// `OPENGRIND_PROMPT_SNAPSHOT_DUMP=<folder>` writes every text there, to diff two trees. On a mismatch each text of that key is
/// written to a temporary folder, named in the failure.
public class PromptSnapshotTests
{
    // MARK: - What is pinned

    internal enum Kind { Coding, Sql, Hld, Ml, BuildStaged, BuildClassic }

    internal static string Name(Kind kind) => RawEnum.Of(kind);

    internal static ProblemDossier DossierOf(Kind kind) => kind switch
    {
        Kind.Coding => Fixtures.Dossier,
        Kind.Sql => Fixtures.SqlDossier,
        Kind.Hld => Fixtures.DesignDossier,
        Kind.Ml => Fixtures.MlDossier,
        Kind.BuildStaged => Fixtures.BuildDossier(BuildFormat.Implementation),
        Kind.BuildClassic => Fixtures.BuildDossier(BuildFormat.Classic),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    internal static readonly (string Name, IOMode Mode, List<string> Dictionary)[] Modes =
    [
        ("voice", IOMode.Voice, []), ("voiceWithWords", IOMode.Voice, ["Dijkstra", "memoise"]),
        ("typedVoiceOut", IOMode.TextInVoiceOut, []), ("text", IOMode.Text, []),
    ];

    internal static List<PriorProblem> Prior => [new PriorProblem("Stock Span", ["stacks"], ["learned", "practiced"])];

    internal sealed record Entry(string Key, List<(string Name, string Text)> Variants);

    private static string Attempt(Func<string> make)
    {
        try { return make(); }
        catch (Exception error) { return $"ERROR: {error}"; }
    }

    /// Each key and its texts: one text, or a group of variants by name.
    internal static List<Entry> Texts()
    {
        var output = new List<Entry>();
        void One(string key, string text) => output.Add(new Entry(key, [("text", text)]));

        One("boardNote.none", Attempt(() => TalkerPrompt.BoardNote(new InterviewConfig(Fixtures.Dossier))));
        foreach (var m in Modes)
        {
            foreach (var person in new[] { "candidate", "learner" })
            {
                One($"modeNote.{m.Name}.{person}", Attempt(() => TalkerPrompt.ModeNote(m.Mode, Fixtures.Dossier, m.Dictionary, person)));
            }
        }
        foreach (var s in RawEnum.AllCases<Strictness>()) One($"strictnessNote.{RawEnum.Of(s)}", Attempt(() => TalkerPrompt.StrictnessNote(s)));
        One("priorProblems.none", Attempt(() => TalkerPrompt.PriorProblemsNote([])));
        One("priorProblems.some", Attempt(() => TalkerPrompt.PriorProblemsNote(Prior)));
        One("likelyMishearings", Attempt(() => TalkerPrompt.LikelyMishearings(Fixtures.Dossier)));

        foreach (var kind in RawEnum.AllCases<Kind>())
        {
            var dossier = DossierOf(kind);
            foreach (var purpose in RawEnum.AllCases<SessionPurpose>())
            {
                var talker = new List<(string Name, string Text)>();
                var thinker = new List<(string Name, string Text)>();
                foreach (var drawing in new BoardDrawingPolicy?[] { null }.Concat(RawEnum.AllCases<BoardDrawingPolicy>().Select(d => (BoardDrawingPolicy?)d)))
                {
                    foreach (var m in Modes)
                    {
                        foreach (var strictness in RawEnum.AllCases<Strictness>())
                        {
                            foreach (var priorProblems in new[] { new List<PriorProblem>(), Prior })
                            {
                                var config = new InterviewConfig(
                                    dossier, language: kind == Kind.Sql ? CodeLanguage.Sql : CodeLanguage.Python, interviewerName: "Sam",
                                    candidateName: "Ada", mode: m.Mode, strictness: strictness, speechDictionary: m.Dictionary,
                                    boardDrawing: drawing, purpose: purpose, priorProblems: priorProblems);
                                var name = $"{(drawing is { } d ? RawEnum.Of(d) : "default")}.{m.Name}.{RawEnum.Of(strictness)}.{(priorProblems.Count == 0 ? "none" : "prior")}";
                                talker.Add((name, Attempt(() => new TalkerPrompt(config).SystemPrompt)));
                                thinker.Add((name, Attempt(() => new ThinkerSession(config).SystemPrompt)));
                            }
                        }
                    }
                }
                output.Add(new Entry($"talker.{Name(kind)}.{RawEnum.Of(purpose)}", talker));
                output.Add(new Entry($"thinker.{Name(kind)}.{RawEnum.Of(purpose)}", thinker));
            }
            var report = new InterviewConfig(dossier, language: kind == Kind.Sql ? CodeLanguage.Sql : CodeLanguage.Python, strictness: Strictness.Standard);
            var input = ReportInput(report);
            One($"report.system.{Name(kind)}", Attempt(() => string.Concat(new ReportGenerator().Request(input).System.Select(b => b.Text))));
            var learning = report with { Purpose = SessionPurpose.Learn };
            One($"learnSummary.system.{Name(kind)}", Attempt(() =>
                string.Concat(new LearnSummaryGenerator().Request(ReportInput(learning)).System.Select(b => b.Text))));
        }
        // Help on a card or a story: help only, on its own prompts, which read neither the strictness
        // nor a drawing policy.
        foreach (var (name, dossier) in new[] { ("card", HelpTalkTests.Card), ("story", HelpTalkTests.Story) })
        {
            var talker = new List<(string Name, string Text)>();
            var thinker = new List<(string Name, string Text)>();
            foreach (var m in Modes)
            {
                var config = new InterviewConfig(dossier, language: CodeLanguage.Python, interviewerName: "Sam", candidateName: "Ada", mode: m.Mode,
                                                 speechDictionary: m.Dictionary, purpose: SessionPurpose.Help)
                {
                    Help = new HelpSeed(code: "", talk: new HelpSeed.TalkAttempt(lastMark: "Partly", timesMarked: 2, storyAttached: true)),
                };
                talker.Add((m.Name, Attempt(() => new TalkerPrompt(config).SystemPrompt)));
                thinker.Add((m.Name, Attempt(() => new ThinkerSession(config).SystemPrompt)));
            }
            output.Add(new Entry($"talker.{name}.help", talker));
            output.Add(new Entry($"thinker.{name}.help", thinker));
        }
        // A system design walkthrough: its teacher in every mode, with and without earlier systems, and its summary. Its
        // dossier has a lesson, so the steps it numbers are pinned too.
        foreach (var kind in new[] { Kind.Hld, Kind.Ml })
        {
            var talker = new List<(string Name, string Text)>();
            foreach (var m in Modes)
            {
                foreach (var priorProblems in new[] { new List<PriorProblem>(), Prior })
                {
                    var walking = new InterviewConfig(
                        WalkDossier(DossierOf(kind)), language: CodeLanguage.Python, interviewerName: "Sam", candidateName: "Ada", mode: m.Mode,
                        speechDictionary: m.Dictionary, purpose: SessionPurpose.Learn, priorProblems: priorProblems)
                    {
                        TeachingStyle = TeachingStyle.Walkthrough,
                    };
                    talker.Add(($"{m.Name}.{(priorProblems.Count == 0 ? "none" : "prior")}", Attempt(() => new TalkerPrompt(walking).SystemPrompt)));
                }
            }
            output.Add(new Entry($"talker.{Name(kind)}.walk", talker));
            var summarised = new InterviewConfig(WalkDossier(DossierOf(kind)), language: CodeLanguage.Python, strictness: Strictness.Standard,
                                                 purpose: SessionPurpose.Learn)
            {
                TeachingStyle = TeachingStyle.Walkthrough,
            };
            One($"learnSummary.system.{Name(kind)}.walk", Attempt(() =>
                string.Concat(new LearnSummaryGenerator().Request(ReportInput(summarised)).System.Select(b => b.Text))));
        }
        // A DSA, a SQL and a Build walkthrough: the same, on dossiers whose outline is built by code.
        foreach (var (name, dossier, language) in new[] { ("coding", Fixtures.CodingWalkDossier, CodeLanguage.Python), ("sql", Fixtures.SqlWalkDossier, CodeLanguage.Sql),
                                                          ("build", Fixtures.BuildWalkDossier, CodeLanguage.Python) })
        {
            var talker = new List<(string Name, string Text)>();
            foreach (var m in Modes)
            {
                foreach (var priorProblems in new[] { new List<PriorProblem>(), Prior })
                {
                    var walking = new InterviewConfig(
                        dossier, language: language, interviewerName: "Sam", candidateName: "Ada", mode: m.Mode,
                        speechDictionary: m.Dictionary, purpose: SessionPurpose.Learn, priorProblems: priorProblems)
                    {
                        TeachingStyle = TeachingStyle.Walkthrough,
                    };
                    talker.Add(($"{m.Name}.{(priorProblems.Count == 0 ? "none" : "prior")}", Attempt(() => new TalkerPrompt(walking).SystemPrompt)));
                }
            }
            output.Add(new Entry($"talker.{name}.walk", talker));
            var summarised = new InterviewConfig(dossier, language: language, strictness: Strictness.Standard, purpose: SessionPurpose.Learn)
            {
                TeachingStyle = TeachingStyle.Walkthrough,
            };
            One($"learnSummary.system.{name}.walk", Attempt(() =>
                string.Concat(new LearnSummaryGenerator().Request(ReportInput(summarised)).System.Select(b => b.Text))));
        }
        // A Socratic lesson on the same outlines goes by its steps: its teacher in every mode, its second mentor and its summary.
        // (The coding kind's `*.learn` keys above are one too: `Fixtures.Dossier` has an outline.)
        foreach (var (name, dossier, language) in new[] { ("hld", WalkDossier(Fixtures.DesignDossier), CodeLanguage.Python),
                                                          ("ml", WalkDossier(Fixtures.MlDossier), CodeLanguage.Python), ("sql", Fixtures.SqlWalkDossier, CodeLanguage.Sql),
                                                          ("build", Fixtures.BuildWalkDossier, CodeLanguage.Python) })
        {
            var talker = new List<(string Name, string Text)>();
            var thinker = new List<(string Name, string Text)>();
            foreach (var m in Modes)
            {
                foreach (var priorProblems in new[] { new List<PriorProblem>(), Prior })
                {
                    var config = new InterviewConfig(
                        dossier, language: language, interviewerName: "Sam", candidateName: "Ada", mode: m.Mode,
                        speechDictionary: m.Dictionary, purpose: SessionPurpose.Learn, priorProblems: priorProblems)
                    {
                        TeachingStyle = TeachingStyle.Socratic,
                    };
                    var variant = $"{m.Name}.{(priorProblems.Count == 0 ? "none" : "prior")}";
                    talker.Add((variant, Attempt(() => new TalkerPrompt(config).SystemPrompt)));
                    thinker.Add((variant, Attempt(() => new ThinkerSession(config).SystemPrompt)));
                }
            }
            output.Add(new Entry($"talker.{name}.steps", talker));
            output.Add(new Entry($"thinker.{name}.steps", thinker));
            var summarised = new InterviewConfig(dossier, language: language, strictness: Strictness.Standard, purpose: SessionPurpose.Learn)
            {
                TeachingStyle = TeachingStyle.Socratic,
            };
            One($"learnSummary.system.{name}.steps", Attempt(() =>
                string.Concat(new LearnSummaryGenerator().Request(ReportInput(summarised)).System.Select(b => b.Text))));
        }
        var learn = new InterviewConfig(Fixtures.Dossier, language: CodeLanguage.Python) { Purpose = SessionPurpose.Learn, PriorProblems = Prior };
        One("learnSummary.user.coding", Attempt(() =>
            string.Concat(new LearnSummaryGenerator().Request(ReportInput(learn)).Messages.Select(m => m.Text))));
        return output;
    }

    /// A design dossier with a lesson of two steps, one naming figures, for the walkthrough's keys.
    internal static ProblemDossier WalkDossier(ProblemDossier dossier)
    {
        var d = dossier;
        d.Teaching = new TeachingNotes(intuition: "Start from one box.", prerequisites: ["What a queue is"], lesson:
        [
            new("What must the system keep?", "Names what is stored and why.", ["parts", "parts:store"]),
            new("What breaks at peak?", "Works out the peak rate and what it decides."),
        ]);
        return d;
    }

    /// A session with a run that passed some tests, one that did not compile and one that timed out.
    internal static ReportInput ReportInput(InterviewConfig config)
    {
        var compile = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], message: "SyntaxError: invalid syntax", wallTimeMs: 5);
        var timeout = new RunResult(RunResult.StatusType.Timeout, CodeLanguage.Python,
        [
            new CaseResult("ex1", passed: true, visible: true, args: [new JSONValue.Array([new JSONValue.Array([1, 5, 3]), 2])], expected: true, actual: true),
        ], wallTimeMs: 2000);
        return new ReportInput(
            config,
            transcript:
            [
                new TranscriptEntry(Speaker.Interviewer, "Hi, the problem is on your screen.", 2, end: 8),
                new TranscriptEntry(Speaker.Candidate, "Can k be zero? I think so. Then two equal values count.", 40, end: 46),
                new TranscriptEntry(Speaker.Interviewer, "", 47, plannedText: "Never heard.", interrupted: true),
                new TranscriptEntry(Speaker.Event, "[ran the tests: 1/2 passed]", 1500),
            ],
            codeTimeline: [new CodeSnapshot(900, "def f():\n    pass"), new CodeSnapshot(1400, "def f():\n    return True")],
            testRuns:
            [
                new TestRunRecord(1300, "def f(:\n", compile),
                new TestRunRecord(1400, "def f():\n    while True: pass", timeout),
                new TestRunRecord(1500, "def f():\n    return True", Fixtures.PassingRun),
            ],
            evidence: [new Notebook.EvidenceNote(0.7, RubricDimension.Communication, Notebook.EvidenceNote.PolarityType.Positive, "Asked about k = 0", "Can k be zero?")],
            finalNotebook: Fixtures.Notebook(), phaseTimeline: [new PhaseMark(Phase.Intro, 0), new PhaseMark(Phase.Clarify, 30)],
            hintLevelGiven: 1, endReason: EndReason.TimeUp, elapsed: 2700);
    }

    // MARK: - Digests

    internal static string Digest(List<(string Name, string Text)> variants)
    {
        using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        long length = 0;
        foreach (var v in variants)
        {
            hasher.AppendData(Encoding.UTF8.GetBytes($"\u0001{v.Name}\u0002"));
            var bytes = Encoding.UTF8.GetBytes(v.Text);
            hasher.AppendData(bytes);
            length += bytes.Length;
        }
        return $"{Convert.ToHexStringLower(hasher.GetHashAndReset())[..24]} {length}";
    }

    private static void Dump(string key, List<(string Name, string Text)> variants, string folder)
    {
        var directory = System.IO.Path.Combine(folder, key);
        Directory.CreateDirectory(directory);
        foreach (var v in variants) File.WriteAllBytes(System.IO.Path.Combine(directory, v.Name + ".txt"), Encoding.UTF8.GetBytes(v.Text));
    }

    private static string Fixture([CallerFilePath] string file = "") =>
        System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(file)!, "..", "..", "shared", "fixtures", "prompts", "prompt-snapshot.json"));

    /// Every prompt renders to the bytes recorded.
    [Fact]
    public void EveryPromptMatchesItsSnapshot()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Fixture()));
        var expected = document.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!);
        var all = Texts();
        if (Environment.GetEnvironmentVariable("OPENGRIND_PROMPT_SNAPSHOT_DUMP") is { } folder)
        {
            foreach (var entry in all) Dump(entry.Key, entry.Variants, folder);
        }
        var mismatchFolder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "opengrind-prompt-snapshot-windows");
        Assert.True(all.Select(e => e.Key).ToHashSet().SetEquals(expected.Keys), "keys differ from the recorded table");
        var mismatches = new List<string>();
        foreach (var entry in all)
        {
            var got = Digest(entry.Variants);
            if (got != expected.GetValueOrDefault(entry.Key))
            {
                Dump(entry.Key, entry.Variants, mismatchFolder);
                mismatches.Add($"{entry.Key}: {got}, recorded {expected.GetValueOrDefault(entry.Key) ?? "nothing"}; texts in {mismatchFolder}/{entry.Key}");
            }
        }
        Assert.True(mismatches.Count == 0, string.Join("\n", mismatches));
    }
}
