using System.Globalization;

namespace OpenGrind.Core;

/// The talker's frozen system prompt and request shape.
///
/// The prompt is rendered once per interview (persona, rules, output rules, control tags,
/// and the dossier) and sent byte-identical on every turn with a cache breakpoint, so each
/// turn after the first pays only for what is new.
public sealed partial record TalkerPrompt
{
    public string SystemPrompt { get; }

    public TalkerPrompt(InterviewConfig config, string template)
    {
        // A card or a story has help only, with its own template.
        if (config.Dossier.IsTalk)
        {
            SystemPrompt = TalkHelp(config, template);
            return;
        }
        // Help in a Codebase room has its own template too.
        if (config.Dossier.IsCodebaseRound && config.IsHelp)
        {
            SystemPrompt = CodebaseHelp(config, template);
            return;
        }
        // A walkthrough has its own template: no stages to move through, no hints and nothing held back. A Socratic lesson on
        // the same outline has its own too, with the same slots and two more.
        if (PromptName.Walks(config) || PromptName.Steps(config))
        {
            SystemPrompt = Walkthrough(config, template);
            return;
        }
        // A system design round's own words for its phases; the other prompts have no such slot.
        var round = config.Dossier.DesignRound;
        var roundValues = config.Dossier.IsDesign ? round.PromptValues(learning: config.IsLearning) : [];
        if (config.IsLearning)
        {
            // The teacher's prompt (learn.md): no clock, no time plan, no strictness.
            SystemPrompt = PromptLibrary.Render(template, PromptName.Speaker(config).RawValue, Merging(roundValues, Merging(Merging(
                new Dictionary<string, string>
                {
                    ["INTERVIEWER_NAME"] = config.InterviewerName,
                    ["CANDIDATE"] = NameNote(config.CandidateName, person: "learner"),
                    ["LANGUAGE"] = config.Language.DisplayName,
                    ["MODE"] = ModeNote(config.Mode, dossier: config.Dossier, dictionary: config.SpeechDictionary, person: "learner"),
                    ["PRIOR_PROBLEMS"] = PriorProblemsNote(config.PriorProblems),
                    ["DOSSIER"] = DossierRenderer.Render(config.Dossier, DossierRenderer.Audience.Teacher),
                    ["BOARD_DRAWING"] = BoardNote(config),
                    ["QUESTIONS"] = QuestionsNote(),
                }, LessonOrHelp(config)), FigureValues(config))));
            return;
        }
        var plan = config.TimePlan;
        var format = config.Dossier.Format;
        var planText = string.Join(", ", Phase.Plannable
            .Select(p => $"{p.Name(format, round)} {Minutes(plan.Minutes(p))}"));
        SystemPrompt = PromptLibrary.Render(template, PromptName.Speaker(config).RawValue, Merging(roundValues, Merging(
            new Dictionary<string, string>
            {
                ["INTERVIEWER_NAME"] = config.InterviewerName,
                ["CANDIDATE"] = NameNote(config.CandidateName, person: "candidate"),
                ["DURATION"] = Minutes(config.DurationMinutes),
                ["LANGUAGE"] = config.Language.DisplayName,
                ["TIME_PLAN"] = planText,
                ["STRICTNESS"] = StrictnessNote(config.Strictness),
                ["MODE"] = ModeNote(config.Mode, dossier: config.Dossier, dictionary: config.SpeechDictionary),
                ["DOSSIER"] = DossierRenderer.Render(config.Dossier, DossierRenderer.Audience.Talker),
                ["BOARD_DRAWING"] = BoardNote(config),
            }, CodebaseValues(config))));
    }

    /// Swift's `merging(_:) { $1 }`: the second's value wins.
    internal static Dictionary<string, string> Merging(Dictionary<string, string> first, Dictionary<string, string> second)
    {
        var merged = new Dictionary<string, string>(first);
        foreach (var (key, value) in second) merged[key] = value;
        return merged;
    }

    /// A walkthrough teacher's prompt (`design-learn-walk.md`, `learn-walk.md`, `build-learn-walk.md`), or a stepped Socratic
    /// one's (`*-learn-steps.md`), which adds how each step goes (`learn-steps-each.md`) and the question test: the lesson's own slots,
    /// its dossier framed for explaining, and its words on figures (`*-walk-figures-*.md`). A DSA or SQL one adds the language, its
    /// kind's part (`learn-walk-kind-dsa.md`, `learn-walk-kind-sql.md`) and the outline built by code, numbered for its step tags;
    /// a Build one the language and its outline.
    internal static string Walkthrough(InterviewConfig config, string template)
    {
        var design = config.Dossier.IsDesign;
        var lesson = design ? null : LessonOutline.Of(config.Dossier, config.Board);
        var values = new Dictionary<string, string>
        {
            ["INTERVIEWER_NAME"] = config.InterviewerName,
            ["CANDIDATE"] = NameNote(config.CandidateName, person: "learner"),
            ["MODE"] = ModeNote(config.Mode, dossier: config.Dossier, dictionary: config.SpeechDictionary, person: "learner"),
            ["PRIOR_PROBLEMS"] = PriorProblemsNote(config.PriorProblems),
            ["DOSSIER"] = DossierRenderer.Render(config.Dossier, DossierRenderer.Audience.Walker, lesson, DossierRenderer.MenuFigures(config.Board)),
            ["BOARD_DRAWING"] = BoardNote(config),
        };
        if (!design)
        {
            values["LANGUAGE"] = config.Language.DisplayName;
        }
        if (!design && !config.Dossier.IsBuildRound)
        {
            values["KIND"] = PromptLibrary.Part(config.Dossier.Sql is not null ? "learn-walk-kind-sql" : "learn-walk-kind-dsa");
        }
        if (PromptName.Steps(config))
        {
            // A written lesson (a story question's) has its own: its steps are taught as written, with an exit check each.
            var written = design && config.Dossier.Teaching?.IsStory == true;
            values["EACH_STEP"] = PromptLibrary.Part(written ? "learn-steps-each-story" : "learn-steps-each");
            values["QUESTIONS"] = QuestionTest(thinker: false);
        }
        return PromptLibrary.Render(template, PromptName.Speaker(config).RawValue, Merging(values, FigureValues(config)));
    }

    /// The test every Socratic question passes (`socratic-questions.md`, the second mentor's `socratic-questions-thinker.md`),
    /// after a blank line, for a prompt's `{{QUESTIONS}}` or `{{QUESTIONS_THINKER}}` slot; empty where the bundle has no such
    /// part.
    internal static string QuestionTest(bool thinker)
    {
        var name = thinker ? "socratic-questions-thinker" : "socratic-questions";
        if (typeof(PromptLibrary).Assembly.GetManifestResourceInfo($"Prompts/{name}.md") is null) return "";
        return "\n\n" + PromptLibrary.Part(name);
    }

    /// A Codebase Interview's slots: the format's part, and the assistant's words where it is in the room. Empty
    /// for every other round, whose templates have no such slots.
    internal static Dictionary<string, string> CodebaseValues(InterviewConfig config)
    {
        if (config.Dossier.CodebaseRound is not { } round) return [];
        var ai = round.WithAI;
        string Part(string name) => ai ? PromptLibrary.Part(name) : "";
        return new Dictionary<string, string>
        {
            ["ROUND"] = PromptLibrary.Part($"codebase-round-{RawEnum.Of(round.Format)}"),
            ["ASSISTANT_PLACE"] = Part("codebase-talker-ai-place"), ["ASSISTANT_EVENTS"] = Part("codebase-talker-ai-events"),
            ["ASSISTANT_CLOSE"] = Part("codebase-talker-ai-close"), ["ASSISTANT_TRUTH"] = Part("codebase-talker-ai-truth"),
            ["ASSISTANT_LOG"] = Part("codebase-thinker-ai-log"),
        };
    }

    public TalkerPrompt(InterviewConfig config) : this(config, PromptLibrary.Template(PromptName.Speaker(config))) { }

    /// The teacher's slots that differ between a lesson and help: a lesson's parts (`learn-*.md`, or a Build
    /// lesson's own `build-learn-*.md` or `design-learn-*.md` where its words differ), or help's (`help-*.md`, a design's own
    /// `design-help-*.md` where they differ) with the attempt it joins. Every lesson's template has these slots.
    internal static Dictionary<string, string> LessonOrHelp(InterviewConfig config)
    {
        var design = config.Dossier.IsDesign;
        if (!config.IsHelp)
        {
            var lesson = config.Dossier.IsBuildRound ? "build-learn" : design ? "design-learn" : "learn";
            return new Dictionary<string, string>
            {
                ["INTRO"] = PromptLibrary.Part($"{lesson}-intro"), ["SOLUTION"] = PromptLibrary.Part($"{lesson}-solution"),
                ["RECAP"] = "\n- " + PromptLibrary.Part($"{lesson}-recap"), ["WRAP_UP"] = PromptLibrary.Part("learn-wrap-up"), ["JOINED"] = "",
            };
        }
        return new Dictionary<string, string>
        {
            ["INTRO"] = PromptLibrary.Part("help-intro"), ["SOLUTION"] = PromptLibrary.Part(design ? "design-help-solution" : "help-solution"),
            ["RECAP"] = "", ["WRAP_UP"] = PromptLibrary.Part("help-wrap-up"),
            ["JOINED"] = "\n\n" + PromptLibrary.Part("help-joined", new Dictionary<string, string>
            {
                ["ATTEMPT"] = AttemptNote(config), ["START"] = PromptLibrary.Part(design ? "design-help-start" : "help-start"),
                // A design has no run of their own to put up.
                ["OWN_RUN"] = design ? "" : "\n- " + PromptLibrary.Part("help-own-run"),
            }),
        };
    }

    /// What happened in the attempt before help joined, for both of help's prompts (`help-attempt.md`). The slots hold the
    /// attempt's own facts, line by line.
    internal static string AttemptNote(InterviewConfig config)
    {
        var seed = config.Help ?? new HelpSeed(code: "");
        Func<double, string> clock = DossierRenderer.Clock;
        var code = new List<string>();
        if (seed.Runs.Count > 0)
        {
            code.Add(seed.Runs[^1].Code == seed.Code ? "The code now is what their last run ran." : "They have changed the code since their last run.");
        }
        var others = seed.Drafts.Where(d => d.Code.Trimmed.Length > 0 && d.Language != config.Language).Select(d => d.Language.DisplayName).ToList();
        if (others.Count > 0) code.Add($"They also have a draft in {string.Join(", ", others)}.");
        code.AddRange(BuildAttemptLines(seed.Build, config.Dossier.Build));
        code.AddRange(DesignAttemptLines(seed.Drawn));
        if (seed.Checkpoints is { Count: > 0 } checkpoints)
        {
            code.Add(PromptLibrary.Part("design-help-checkpoints", new Dictionary<string, string>
            {
                ["CHECKPOINTS"] = string.Join("\n", checkpoints.Select((c, n) => $"{n + 1}. {c}")),
            }));
        }
        var runs = seed.Runs.Select(record =>
        {
            var prints = record.Result.DebugPrintLines(maxCases: 1, maxCharactersPerCase: 300).Select(l => "  " + l);
            return string.Join("\n", new[] { $"- at {clock(record.At)}, {record.Result.Language.DisplayName}: {record.Result.Summary}" }.Concat(prints));
        }).ToList();
        var hints = seed.Hints.Select(h => $"level {h.Level} at {clock(h.At)}").ToList();
        string List(List<string> lines) => lines.Count == 0 ? "none" : string.Join("\n", lines);
        return PromptLibrary.Part("help-attempt", new Dictionary<string, string>
        {
            ["OPEN"] = clock(seed.OpenSeconds), ["CODE"] = code.Count == 0 ? "" : " " + string.Join(" ", code),
            // A design has no runs to list.
            ["RUNS_SECTION"] = config.Dossier.IsDesign ? "" : "\n\n" + PromptLibrary.Part("help-runs", new Dictionary<string, string> { ["RUNS"] = List(runs) }),
            ["HINTS"] = hints.Count == 0 ? "none" : string.Join(", ", hints),
            ["SOLUTION"] = seed.SolutionShownAt is { } shownAt ? $"shown at {clock(shownAt)}" : "not shown",
            ["BEFORE"] = BeforeNote(config, seed),
        });
    }

    /// Earlier help on the question and how they met it before (`help-before.md`), for every kind of help.
    internal static string BeforeNote(InterviewConfig config, HelpSeed seed)
    {
        var earlier = seed.Earlier.TakeLast(3).SelectMany(help =>
        {
            var lines = new List<string>();
            foreach (var entry in help.Transcript.TakeLast(40))
            {
                var text = entry.Text.Trimmed;
                if (text.Length == 0) continue;
                switch (entry.Speaker)
                {
                    case Speaker.Interviewer: lines.Add($"- {config.InterviewerName}: {text}"); break;
                    case Speaker.Candidate: lines.Add($"- Learner: {text}"); break;
                    case Speaker.Event: lines.Add($"- {text}"); break;
                }
            }
            lines.Add("- (help turned off)");
            return lines;
        }).ToList();
        var past = seed.Past.Select(a =>
            "- " + (string.Join(", ", new[] { a.How, a.Outcome }.OfType<string>()) + (a.Date is { } date ? $" ({AbbreviatedDay(date)})" : ""))).ToList();
        string List(List<string> lines) => lines.Count == 0 ? "none" : string.Join("\n", lines);
        return PromptLibrary.Part("help-before", new Dictionary<string, string> { ["EARLIER"] = List(earlier), ["PAST"] = List(past) });
    }

    /// Swift's `Date.FormatStyle(date: .abbreviated, time: .omitted)`: "Nov 18, 2026", in the person's own time zone.
    internal static string AbbreviatedDay(DateTimeOffset date) =>
        date.ToLocalTime().ToString("MMM d, yyyy", CultureInfo.CurrentCulture);

    /// A Build attempt's format and stages, for the attempt note: what help can't read off the project.
    internal static List<string> BuildAttemptLines(HelpSeed.BuildAttempt? attempt, BuildBlueprint? blueprint)
    {
        if (attempt is null || blueprint is null) return [];
        var lines = new List<string>();
        switch (attempt.Format)
        {
            case BuildFormat.Classic:
                var drawn = string.Join(", ", attempt.DrawnOut.Select(d => $"\"{d}\""));
                lines.Add("They were practising the classic round: they talk and sketch the design, and tests don't decide it.");
                lines.Add("Of what an interviewer tells only when asked, they have drawn out " + (drawn.Length == 0 ? "nothing yet." : drawn + "."));
                break;
            case BuildFormat.MachineCoding:
                lines.Add("They were practising machine coding, with every requirement on their screen at once; with you it goes on stage by stage from the stage open.");
                break;
            case BuildFormat.Implementation:
                break;
        }
        var skipped = attempt.Skipped.Select(id => blueprint.Stages.FirstOrDefault(s => s.Id == id)).OfType<BuildStage>()
            .Select(s => BuildSpec.Label(s, blueprint)).ToList();
        if (skipped.Count > 0) lines.Add($"They skipped {string.Join("; ", skipped)}: a skipped stage doesn't hold the next one shut.");
        return lines;
    }

    /// What a system design page had on its board when help was asked for, for the attempt note: the board
    /// itself is the teacher's to see as a picture, so this says only whether there was a drawing to see.
    internal static List<string> DesignAttemptLines(bool? drawn)
    {
        if (drawn is not { } was) return [];
        return [was ? "They had drawn on the board already: it is in front of you." : "They had not drawn anything yet."];
    }

    /// When a Socratic teacher asks and when it tells (`socratic-questions.md`), for the teacher's prompt of a Socratic lesson and
    /// of every kind of help; its second mentor's words on the same test (`socratic-questions-thinker.md`).
    internal static string QuestionsNote() => PromptLibrary.Part("socratic-questions");
    internal static string QuestionsThinkerNote() => PromptLibrary.Part("socratic-questions-thinker");

    /// The person's name, or that it isn't known (`name-known.md`, `name-unknown.md`).
    internal static string NameNote(string? name, string person)
    {
        if (name is null) return PromptLibrary.Part("name-unknown", new Dictionary<string, string> { ["PERSON"] = person });
        return PromptLibrary.Part("name-known", new Dictionary<string, string> { ["PERSON"] = person, ["NAME"] = name });
    }

    /// The learner's earlier problems, for both of Learn's prompts: one line each, newest
    /// first, with how they met it, so the teacher can say "the same idea as the stock problem".
    internal static string PriorProblemsNote(List<PriorProblem> problems)
    {
        if (problems.Count == 0) return PromptLibrary.Part("prior-problems-none");
        return string.Join("\n", problems.Select(p =>
        {
            var topics = p.Topics.Count == 0 ? "" : $" ({string.Join(", ", p.Topics)})";
            var how = p.How.Count == 0 ? "" : ": " + string.Join(", ", p.How);
            return $"- {p.Title}{topics}{how}";
        }));
    }

    /// A talker request: frozen cached system prompt plus the prepared conversation.
    public ChatRequest Request(List<ChatMessage> messages, string model, int maxTokens, Effort? effort, ThinkingMode thinking) =>
        new(model, [new SystemBlock(SystemPrompt, cache: true)], messages, maxTokens, ChatRequest.PurposeType.Talker,
            thinking: thinking, effort: effort);

    /// "45 min", "7.5 min": Swift's `%.1f`, which rounds a tie to the even tenth where .NET rounds it up.
    internal static string Minutes(double m)
    {
        if (Math.Round(m, MidpointRounding.AwayFromZero) == m) return $"{(int)m} min";
        var quarters = m * 4;
        var tie = quarters == Math.Floor(quarters) && quarters % 2 != 0;
        var shown = tie ? Math.Round(m * 10, MidpointRounding.ToEven) / 10 : m;
        return shown.ToString("F1", CultureInfo.InvariantCulture) + " min";
    }

    /// The interviewer's manner at this strictness (`strictness-<level>.md`).
    internal static string StrictnessNote(Strictness s) => PromptLibrary.Part($"strictness-{RawEnum.Of(s)}");

    /// Whether the question's board has figures on the menu: a lesson's prompts teach show and add of them only then, and
    /// otherwise drawing under names of the teacher's own (the session sheet's own line).
    public static bool HasMenu(InterviewConfig config)
    {
        if (!config.UsesCues || config.Board is not { } board) return false;
        return (board.Facts["figures"]?.ArrayValue ?? []).Count > 0;
    }

    /// A help session with a menu whose solution was not shown at the start: its sheet lists only the figures' example groups.
    internal static bool HelpHoldsMenu(InterviewConfig config) =>
        config.IsHelp && !CueRights.SolutionShown(config) && HasMenu(config);

    /// A lesson's words on figures, from the question's facts (`*-figures-menu-*.md` with a menu, `*-figures-own-*.md` without):
    /// the teacher's rule for when to put a figure up, and its examples.
    internal static Dictionary<string, string> FigureValues(InterviewConfig config)
    {
        // A stepped Socratic lesson shows its figures as a walkthrough does, a step's own in that step.
        var lesson = PromptName.Walks(config) || PromptName.Steps(config) ? (config.Dossier.IsDesign ? "design-learn-walk" : config.Dossier.IsBuildRound ? "build-learn-walk" : "learn-walk")
            : config.Dossier.IsBuildRound ? "build-learn" : config.Dossier.IsDesign ? "design-learn" : "learn";
        // Help before the solution shows only a figure's example groups (formats/cues.json reading.help).
        if (HelpHoldsMenu(config))
        {
            return new Dictionary<string, string>
            {
                ["FIGURES_RULE"] = PromptLibrary.Part("help-figures-menu-rule"),
                ["FIGURES_EXAMPLES"] = PromptLibrary.Part($"{lesson}-figures-own-examples"),
            };
        }
        var kind = HasMenu(config) ? "menu" : "own";
        return new Dictionary<string, string>
        {
            ["FIGURES_RULE"] = PromptLibrary.Part($"{lesson}-figures-{kind}-rule"),
            ["FIGURES_EXAMPLES"] = PromptLibrary.Part($"{lesson}-figures-{kind}-examples"),
        };
    }

    /// The board part of a session's prompts: the cue grammar of its room with the session sheet filled in. A
    /// question with no board data gets `board-off.md`: the session draws nothing. The voice and a lesson's watcher take the same text.
    public static string BoardNote(InterviewConfig config)
    {
        if (!config.UsesCues || config.Board is not { } board) return PromptLibrary.Part("board-off");
        return CuesNote(new SheetFacts(board.Facts), CueRights.SheetRoom(config), config.DrawingPolicy, CueRights.Records(config),
                        CueRights.Walks(config));
    }

    /// The cue grammar of a room with the session sheet of a drawing policy. The policy reaches the sheet only through
    /// `CueRights`, the cue reader's own mapping (R16), so the sheet never lists a verb the reader would hold or refuse.
    public static string CuesNote(SheetFacts facts, BoardRoom room, BoardDrawingPolicy policy, bool records = false, bool walks = false) =>
        CuesPart(CuesSheet(facts, room, policy, records, walks));

    /// The session sheet of a drawing policy: the verbs `CueRights` gives the room and the question, and in an interview the
    /// moments it may show something (`CueRights.when`). `records` is the record flag (`CueRights.records`), `walks` the walk
    /// flag (`CueRights.walks`), which changes the sheet's words and never its verbs.
    public static SessionSheet CuesSheet(SheetFacts facts, BoardRoom room, BoardDrawingPolicy policy, bool records = false, bool walks = false)
    {
        var verbs = CueRights.Verbs(room, facts.Has, policy, records: records);
        return new SessionSheet(facts, room, verbs, CueRights.When(room), records, walks);
    }

    /// Whether a session's sheet lists runs: board cues on, and the sheet of its room lists run.
    public static bool ListsRuns(InterviewConfig config) => ListedVerbs(config).Contains("run");

    /// What a help session's board opens once the solution is shown (`formats/sheet.json` session.opened): the lesson's sheet
    /// against the help room's, said in one line made by code. Telling it in the turn state keeps the cached system prompt as it
    /// is, which a new sheet would not, and costs one short line only once the solution is shown.
    public static string? OpenedLine(InterviewConfig config)
    {
        if (!config.UsesCues || config.Board is not { } board) return null;
        var facts = new SheetFacts(board.Facts);
        var records = CueRights.Records(config);
        var help = CuesSheet(facts, BoardRoom.Help, config.DrawingPolicy, records).ListedVerbs;
        var lesson = CuesSheet(facts, BoardRoom.Lesson, config.DrawingPolicy, records).ListedVerbs;
        return SessionSheet.OpenedLine(facts, lesson.Where(v => !help.Contains(v)).ToList(), lesson);
    }

    /// The verbs a session's sheet lists; none with board cues off.
    internal static List<string> ListedVerbs(InterviewConfig config)
    {
        if (!config.UsesCues || config.Board is not { } board) return [];
        var room = CueRights.SheetRoom(config);
        return CuesSheet(new SheetFacts(board.Facts), room, config.DrawingPolicy, CueRights.Records(config)).ListedVerbs;
    }

    /// The learn thinker's line on walking with runs (`board-runs-thinker.md`), for its playbook's `{{PLAYBOOK_RUNS}}` slot: only
    /// when the sheet lists runs, so a question without runs keeps the prompt it had. A session that records the
    /// learner's runs adds the line on theirs (`board-runs-yours-thinker.md`).
    public static string PlaybookRuns(InterviewConfig config)
    {
        if (!ListsRuns(config)) return "";
        var tries = ListedVerbs(config).Contains("try") ? " " + PromptLibrary.Part("board-runs-yours-thinker-try") : "";
        var yours = CueRights.Records(config) ? " " + PromptLibrary.Part("board-runs-yours-thinker") + tries : "";
        return " " + PromptLibrary.Part("board-runs-thinker") + yours;
    }

    /// The cue grammar of the sheet's room (`cues-lesson.md`, `cues-interview.md`) with the sheet in its `{{SHEET}}` slot.
    public static string CuesPart(SessionSheet sheet)
    {
        var text = sheet.Text.TrimEnd('\n');
        if (sheet.Room == BoardRoom.Interview) return PromptLibrary.Part("cues-interview", new Dictionary<string, string> { ["SHEET"] = text });
        // How to walk a run comes only with a sheet that lists runs (it drops run and step when the facts hold none), so a
        // question without runs pays nothing for it.
        // A sheet of a session that records the learner's runs adds the rules for theirs.
        // Trying their values comes only with a sheet that lists try (a help room's lists none).
        var listed = sheet.ListedVerbs;
        var tries = listed.Contains("try") ? "\n" + PromptLibrary.Part("board-runs-yours-try") : "";
        var yours = sheet.Records ? "\n" + PromptLibrary.Part("board-runs-yours") + tries : "";
        var runs = listed.Contains("run") ? "\n\n" + PromptLibrary.Part("board-runs") + yours : "";
        // A walkthrough's own words on choosing what to show: the teacher poses and answers, so nothing waits on the learner.
        return PromptLibrary.Part(sheet.Walks ? "cues-lesson-walk" : "cues-lesson", new Dictionary<string, string> { ["SHEET"] = text, ["RUNS"] = runs });
    }

    /// The words a near-miss in this session most likely means, for both prompts' speech notes
    /// (`speech-mishearings.md`): the question's own `vocabulary` and the complexities its
    /// solutions state, from the dossier, so no prompt carries one kind of question's words. Empty
    /// when the question has none. It follows a sentence, so it starts with the space between them.
    internal static string LikelyMishearings(ProblemDossier dossier)
    {
        var terms = QuestionTerms(dossier);
        if (terms.Count == 0) return "";
        return " " + PromptLibrary.Part("speech-mishearings", new Dictionary<string, string>
        {
            ["TERMS"] = string.Join(", ", terms.Select(t => $"\"{t}\"")),
        });
    }

    /// The question's vocabulary, then each complexity its solutions state, once each.
    internal static List<string> QuestionTerms(ProblemDossier dossier)
    {
        var raw = dossier.Vocabulary.Concat(dossier.SolutionLadder.SelectMany(s => new[] { s.TimeComplexity, s.SpaceComplexity }));
        var seen = new HashSet<string>();
        return raw.Select(t => t.Trimmed).Where(t => t.Length > 0 && seen.Add(t.ToLowerInvariant())).ToList();
    }

    /// The candidate's own words from Settings → Voice, for both prompts' speech notes; empty
    /// when there are none. It follows a sentence, so it starts with the space between them.
    internal static string DictionaryNote(List<string> dictionary)
    {
        if (dictionary.Count == 0) return "";
        return " " + PromptLibrary.Part("speech-dictionary", new Dictionary<string, string>
        {
            ["WORDS"] = string.Join(", ", dictionary.Select(w => $"\"{w}\"")),
        });
    }

    internal static string ModeNote(IOMode mode, ProblemDossier dossier, List<string>? dictionary = null, string person = "candidate")
    {
        dictionary ??= [];
        switch (mode)
        {
            case IOMode.Voice:
                return PromptLibrary.Part("mode-voice", new Dictionary<string, string>
                {
                    ["PERSON"] = person, ["MISHEARINGS"] = LikelyMishearings(dossier), ["DICTIONARY"] = DictionaryNote(dictionary),
                });
            case IOMode.VoiceInTextOut:
                return PromptLibrary.Part("mode-voice-text-out", new Dictionary<string, string>
                {
                    ["PERSON"] = person, ["MISHEARINGS"] = LikelyMishearings(dossier), ["DICTIONARY"] = DictionaryNote(dictionary),
                });
            case IOMode.TextInVoiceOut:
                return PromptLibrary.Part("mode-typed-voice-out", new Dictionary<string, string> { ["PERSON"] = person });
            case IOMode.Text:
                return PromptLibrary.Part("mode-text", new Dictionary<string, string> { ["PERSON"] = person });
            default:
                throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }
}
