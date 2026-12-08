using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What a Practice room holds for a Codebase question: the session, which keeps the project, the phases, the
/// assistant and the work log, and the room's own view state. `PracticeModel+Codebase.cs` keeps the session in step with the
/// editor page, so every open, edit, paste and copy reaches the work log.
///
/// The room shows only what `CodebaseSession` says it may: the open phases' example tests in full, and of a large test only its
/// number, whether it passed and how long it took. A run of the round judges no hidden edge test, so none reaches a view before
/// Finish; Finish's verdict is shown in History, as counts per phase.
///
/// The session is a plain class (it knows no view), so `Touch` is what tells the views it moved: a run, a reply that grows, a
/// phase that opens. SwiftUI's observation does that on the Mac.
public sealed partial class CodebaseRoom : Observable
{
    public CodebaseSession Session { get; }
    /// The project as the tree and the tabs show it. Its texts follow the session's; the session's are what runs.
    private BuildFiles files;
    public BuildFiles Files { get => files; set { files = value; Changed(nameof(Files)); } }
    /// The files as the round started, which the tree's change marks and the Changes list compare with.
    public Dictionary<string, string> Start { get; }
    /// The read-only view of the open phases' example tests is on screen in place of the editor.
    private bool showsTests;
    public bool ShowsTests { get => showsTests; set => Set(ref showsTests, value); }
    /// What is typed to the assistant and not sent yet.
    private string prompt = "";
    public string Prompt { get => prompt; set => Set(ref prompt, value); }
    /// Why the last prompt failed, said under the field.
    private string? askProblem;
    public string? AskProblem { get => askProblem; set => Set(ref askProblem, value); }
    /// The typed answers to explain questions: drafts until Submit saves them all. After it, an edited one is saved on its own. Changed
    /// through `SetDraft`, which tells the views.
    public Dictionary<string, string> AnswerDrafts { get; private set; } = [];
    /// The task column's tab as chosen, and how many phases were open then: a phase that opens after it puts The brief back on screen
    /// (`CodebaseExplain.Tab`). It opens on The brief.
    private CodebaseTaskTab chosenTab = CodebaseTaskTab.Brief;
    private int tabChosenAt = 1;
    /// The explain question whose card was opened; null leaves it to `CodebaseExplain.OpenQuestion`.
    private string? chosenQuestion;
    /// The editor's selection while it spans text: what Ctrl+L cites and Ctrl+K asks about.
    private CodebaseLines? selection;
    public CodebaseLines? Selection { get => selection; set => Set(ref selection, value); }
    /// The chips in the assistant's field: the open file, Ctrl+K's lines, @ files and a failing test (`CodebasePromptContext`). Changed
    /// through `ChangeContext`, which tells the views.
    public CodebasePromptContext Context { get; private set; } = new();
    /// The lines the next prompt to the assistant is about (Ctrl+K): a chip in its field until the prompt is sent or the chip removed.
    public CodebaseLines? PromptLines { get => Context.Lines; set => ChangeContext(c => c.Lines = value); }
    /// The row the @ picker has picked, from 0, moved with the arrow keys.
    private int mentionPick;
    public int MentionPick { get => mentionPick; set => Set(ref mentionPick, value); }
    /// Keys shown so far, by question id (On your own only), and why one couldn't be shown.
    private string? keyProblem;
    public string? KeyProblem { get => keyProblem; set => Set(ref keyProblem, value); }
    /// The phase the last run opened, for the line that says so, until the next run.
    private CodebasePhase? justOpened;
    public CodebasePhase? JustOpened { get => justOpened; set => Set(ref justOpened, value); }
    /// Copy was just pressed on this turn's block, for the button's tick.
    private (int Turn, int Block)? copied;
    public (int Turn, int Block)? Copied { get => copied; set { copied = value; Changed(nameof(Copied)); } }
    /// Continue was pressed and the reply has not started again: set before the first await, so a second click finds it.
    private bool isContinuing;
    public bool IsContinuing { get => isContinuing; set => Set(ref isContinuing, value); }
    /// Submit in an assessment is under way.
    private bool isSubmitting;
    public bool IsSubmitting { get => isSubmitting; set => Set(ref isSubmitting, value); }
    /// Why Submit couldn't judge.
    private string? submitProblem;
    public string? SubmitProblem { get => submitProblem; set => Set(ref submitProblem, value); }
    /// Finish's judge is running every test of the open phases.
    private bool isJudging;
    public bool IsJudging { get => isJudging; set => Set(ref isJudging, value); }
    /// The question as help's teacher works from it: On your own Practice only, set once what the room holds back
    /// is loaded. Null means no Ask Sam.
    private ProblemDossier? helpRound;
    public ProblemDossier? HelpRound { get => helpRound; set => Set(ref helpRound, value); }
    /// What the right column's full panel has shown: a reply or an interviewer's line it hasn't is unread, for the hidden column's
    /// tile and the strip. In memory only: a room opened again starts with everything seen.
    public CodebaseSeen Seen { get; private set; } = new();
    /// The strip's Ask, or a click on it, opened the column: the full panel puts the cursor in its field when it appears.
    private bool wantsPromptFocus;
    public bool WantsPromptFocus { get => wantsPromptFocus; set => Set(ref wantsPromptFocus, value); }
    /// The kickoff card (the plan) is on screen in the editor's place: set as a fresh room opens, and by the step bar's Plan. The
    /// editor stays loaded underneath, as it does under the tests view.
    private bool showsKickoff;
    public bool ShowsKickoff { get => showsKickoff; set => Set(ref showsKickoff, value); }
    /// The person closed the kickoff card once: the round is under way, so Plan draws the card from their progress.
    public bool KickoffClosed { get; set; }
    /// The phase that just opened, for the "Step N is open" row, until it is closed, a Run starts or about 8 seconds pass.
    private CodebasePhase? openedStep;
    public CodebasePhase? OpenedStep { get => openedStep; set => Set(ref openedStep, value); }
    /// An app task's run output shows the whole run's console (what a terminal shows) in place of its list of tests.
    private bool showsConsole;
    public bool ShowsConsole { get => showsConsole; set => Set(ref showsConsole, value); }
    /// The tests, by id, whose printed output is open under them in an app task's run output. Replaced, never changed in place, so a
    /// change is seen.
    private HashSet<string> openOutputs = [];
    public HashSet<string> OpenOutputs { get => openOutputs; set => Set(ref openOutputs, value); }

    public CodebaseRoom(CodebaseSession session)
    {
        Session = session;
        var project = session.Project;
        var first = ClassFile(project, session.Question.Dossier.Signature) ?? project.Entry;
        files = new BuildFiles(project, [first], first);
        // The round's own start, not the files now: a resumed practice's project is already changed. A copy: the session changes its
        // files in place.
        Start = new Dictionary<string, string>(session.Original.Start.GetValueOrDefault(session.Language)?.Files ?? project.Files);
        tabChosenAt = session.Progress.OpenCount;
    }

    /// A kept practice's own state, as `resume.json` has it: its tabs and the file on screen (those still in the project), the
    /// answers typed and not submitted, and whether the plan's card was closed.
    public void Restore(CodebaseResume resume)
    {
        var project = Session.Project;
        var open = resume.OpenFiles.Where(project.Files.ContainsKey).ToList();
        var active = project.Files.ContainsKey(resume.ActiveFile) ? resume.ActiveFile : open.LastOrDefault() ?? files.ActiveFile;
        Files = new BuildFiles(project, open.Contains(active) ? open : [.. open, active], active);
        var asked = Session.Question.Explain.Select(q => q.Id).ToHashSet();
        AnswerDrafts = resume.AnswerDrafts.Where(d => asked.Contains(d.Key)).ToDictionary(d => d.Key, d => d.Value);
        KickoffClosed = resume.KickoffClosed;
        tabChosenAt = Session.Progress.OpenCount;
    }

    /// The session moved (a reply grew, a run came back, a phase opened): the views read it again.
    public void Touch() => Changed("Session");

    /// The file that holds the class the tests call (`class Sheet` in `sheet/sheet.py`), which the room opens on: the entry file is
    /// often a two-line shim that only imports it.
    public static string? ClassFile(BuildProject project, Signature signature)
    {
        if (signature is not Signature.Design design) return null;
        var pattern = new Regex($@"\bclass\s+{Regex.Escape(design.Value.ClassName)}\b");
        return project.Files.Keys.Order(StringComparer.Ordinal).FirstOrDefault(path =>
            path != project.Entry && project.Files.TryGetValue(path, out var text) && pattern.IsMatch(text));
    }

    public CodebaseFormat Format => Session.Format;
    public CodebaseQuestion Question => Session.Question;

    /// The open phases' examples, as the tests view shows them: inputs and expected values the room may show.
    public List<Example> VisibleExamples
    {
        get
        {
            var open = Session.Progress.Open.Select(p => p.Id).ToHashSet();
            return Question.Dossier.Examples.Where(e => e.Stage is { } stage && open.Contains(stage)).ToList();
        }
    }

    /// Continue is on offer under this turn: it ended cut, it is the newest, and no reply is on its way.
    public bool OffersContinue(CodebaseChatTurn turn) =>
        turn.Cut is not null && turn.State is CodebaseChatTurn.StateType.Done && Session.Chat.LastOrDefault()?.Id == turn.Id && !Session.IsAsking && !IsContinuing;

    /// The model a strong pick is allowed: Inherited project only, and only once the assistant has a strong model.
    public bool OffersStrong => Session.Rights?.StrongOnRequest == true;

    /// Replies the assistant has finished, the failed ones included: one still being written isn't read yet.
    public int FinishedReplies => Session.Chat.Count(t => t.State is not CodebaseChatTurn.StateType.Streaming);

    /// A finished reply, or one of the interviewer's `said` lines, that the full panel hasn't shown.
    public bool HasUnread(int said = 0) => Seen.HasUnread(FinishedReplies, said);

    /// The full panel is on screen with the assistant open: every finished reply is seen.
    public void RepliesSeen()
    {
        var replies = FinishedReplies;
        if (replies > Seen.Replies) Seen = Seen.Mark(replies: replies);
    }

    /// The full panel is on screen with the interviewer open: their `said` lines so far are seen.
    public void SaidSeen(int said)
    {
        if (said > Seen.Said) Seen = Seen.Mark(said: said);
    }

    /// Something worth a History row: an edit, a paste, a copy, a prompt, a run, a Submit or an answer, typed or saved. Opening files
    /// isn't.
    public bool HasWork
    {
        get
        {
            var kinds = new HashSet<string> { "edit", "rename", "paste", "copy", "prompt", "run" };
            return Session.Log.Lines.Any(l => kinds.Contains(l.Action.Kind)) || Session.Submission is not null || Session.Progress.Answers.Count > 0
                || AnsweredIDs.Count > 0;
        }
    }

    // MARK: - The explain step

    /// The tab on screen while the question has explain questions.
    public CodebaseTaskTab TaskTab => CodebaseExplain.Tab(chosenTab, tabChosenAt, Session.Progress.OpenCount);

    public void ChooseTab(CodebaseTaskTab tab)
    {
        chosenTab = tab;
        tabChosenAt = Session.Progress.OpenCount;
        Changed(nameof(TaskTab));
    }

    /// A typed answer, kept as a draft. The card typed in stays open: the rule's own pick would move on once it has text.
    public void SetDraft(string id, string text)
    {
        chosenQuestion ??= id;
        if (AnswerDrafts.TryGetValue(id, out var old) && old == text) return;
        AnswerDrafts[id] = text;
        Changed(nameof(AnswerDrafts));
    }

    /// Submit: every answer saved at once, in order, which opens the next phase. The drafts go, and no card is open.
    public void SubmitAnswers()
    {
        var texts = AnswerTexts;
        foreach (var id in QuestionIDs) Session.Answer(id, texts.GetValueOrDefault(id) ?? "");
        AnswerDrafts = [];
        OpenCard(null);
        Touch();
    }

    /// The open explain questions' ids, in order.
    public List<string> QuestionIDs => Session.OpenQuestions.Select(q => q.Id).ToList();
    /// What each answer reads now: its draft, else what was saved.
    public Dictionary<string, string> AnswerTexts => CodebaseExplain.Texts(Session.Progress.Answers, AnswerDrafts);
    /// The open explain questions with text, saved or drafted, in order.
    public List<string> AnsweredIDs => CodebaseExplain.Answered(QuestionIDs, AnswerTexts);
    /// How many open explain questions have text, saved or drafted, of `QuestionCount`: the step bar's "1/3 answered".
    public int AnsweredCount => AnsweredIDs.Count;
    public int QuestionCount => QuestionIDs.Count;
    /// The explain step waits for Submit.
    public bool AnswersDue => CodebaseExplain.IsDue(Session.Progress);

    /// The round is under way: the card was closed once, or a step past the first is open, or an answer or a run was made. Plan then
    /// draws the card from the step bar's states, with a way back, rather than as the fresh plan.
    public bool HasStarted => KickoffClosed || Session.Progress.OpenCount > 1 || AnsweredCount > 0 || Session.LastRun is not null;

    /// The question whose card is open.
    public string? OpenQuestion => CodebaseExplain.OpenQuestion(chosenQuestion, QuestionIDs, [.. AnsweredIDs], AnswersDue);

    /// Opens a question's card (closing the one open); null leaves it to the rule.
    public void OpenCard(string? id)
    {
        chosenQuestion = id;
        Changed(nameof(OpenQuestion));
    }

    /// The open question's number, for "Cite in question 3".
    public int? OpenQuestionNumber => OpenQuestion is { } id && QuestionIDs.IndexOf(id) is >= 0 and var index ? index + 1 : null;

    /// Ctrl+L has somewhere to go: lines are selected and a question's card is open.
    public bool CanCite => Selection is not null && OpenQuestion is not null;

    /// The file the open file's chip names: the editor's active tab while the code is on screen, none over the tests view.
    public string? ActiveFile => ShowsTests ? null : Files.ActiveFile;

    /// The open file's chip, when it shows.
    public string? OpenFileChip => Context.OpenFile(ActiveFile, Session.Project);

    /// The @ picker's rows while an @ ends the prompt; null when it is closed.
    public List<string>? MentionPicks
    {
        get
        {
            if (CodebasePromptContext.Mention(Prompt) is not { } query) return null;
            // The open tabs first, as Go to file lists them.
            var all = Session.Project.Files.Keys.Order(StringComparer.Ordinal).ToList();
            return Context.Picks(query, [.. Files.OpenFiles.Where(all.Contains), .. all.Where(p => !Files.OpenFiles.Contains(p))]);
        }
    }

    /// A change to the chips, told to the views (SwiftUI's observation does this on the Mac).
    public void ChangeContext(Action<CodebasePromptContext> change)
    {
        change(Context);
        Changed(nameof(Context));
        Changed(nameof(PromptLines));
    }

    /// An answer's citations, as its chips show them: only the project's files count.
    public List<CodebaseLines> Citations(string id) => CodebaseExplain.Citations(AnswerTexts.GetValueOrDefault(id) ?? "", Session.Project.Files.Keys);
}

/// How much of the right column the person has seen: finished replies and interviewer lines, as counts (both only grow).
public sealed record CodebaseSeen
{
    public int Replies { get; private init; }
    public int Said { get; private init; }

    public bool HasUnread(int replies, int said) => replies > Replies || said > Said;

    public CodebaseSeen Mark(int? replies = null, int? said = null) =>
        new() { Replies = replies is { } r ? Math.Max(Replies, r) : Replies, Said = said is { } s ? Math.Max(Said, s) : Said };
}

/// One phase's line in the output: its tests in order, and for each only what the room may show.
public sealed record CodebaseOutputRow(string Id, string Title, List<CodebaseOutputRow.Test> Tests)
{
    public sealed record Test
    {
        public enum KindType { Example, Hidden, Large }

        /// An example's own id; a hidden or large test's place in its phase ("hidden-2"), never its real id, which names the edge it checks.
        public string Id { get; init; } = "";
        public KindType Kind { get; init; } = KindType.Example;
        /// What the output calls it: an example's id, or "Large test 2". A hidden test is never named, only counted.
        public string Name { get; init; } = "";
        public bool Passed { get; init; }
        /// An example's input, expected and actual; null for a hidden or large test, whose values stay held back.
        public Example? Example { get; init; }
        public string? Actual { get; init; }
        /// An example's expected and actual values, for the output to print the same way with what differs in bold.
        public JSONValue? ExpectedValue { get; init; }
        public JSONValue? ActualValue { get; init; }
        public string? Error { get; init; }
        /// A large test's time taken and its limit, in milliseconds.
        public double? TimeMs { get; init; }
        public int? LimitMs { get; init; }
        public bool TimedOut { get; init; }
        /// Why it failed: a wrong answer is not a slow one. Null for a test that passed.
        public CodebaseTestFailure? Failure { get; init; }
        /// What its Copy puts on the pasteboard: the name, input, expected and actual output as labelled plain text, with a large
        /// test's input left out (it is held back) and said so.
        public string CopyText { get; init; } = "";
    }

    public int Passed => Tests.Count(t => t.Passed);
}

public sealed partial class CodebaseRoom
{
    /// The run as the output shows it, phase by phase in the question's order. What a hidden test held is dropped here, so no
    /// view can show it: a hidden test is its id, its verdict and, when it is large, its time.
    public static List<CodebaseOutputRow> Rows(CodebaseRun run, CodebaseQuestion question, CodeLanguage language)
    {
        var tests = new Dictionary<string, TestCase>();
        foreach (var test in run.Dossier.Tests) tests.TryAdd(test.Id, test);
        var examples = new Dictionary<string, Example>();
        foreach (var (id, example) in question.Dossier.Tests.Where(t => t.Visible).Select(t => t.Id).Zip(question.Dossier.Examples)) examples.TryAdd(id, example);
        var rows = new List<CodebaseOutputRow>();
        foreach (var phase in question.Phases)
        {
            var cases = run.Result.TestedCases.Where(c => tests.GetValueOrDefault(c.TestID)?.Stage == phase.Id).ToList();
            if (cases.Count == 0) continue;
            int hidden = 0, large = 0;
            var shown = new List<CodebaseOutputRow.Test>();
            foreach (var result in cases)
            {
                var test = tests.GetValueOrDefault(result.TestID);
                var timeOut = result.Outcome == CaseResult.OutcomeType.Timeout;
                CodebaseTestFailure? failure = result.Passed ? null : CodebaseTestFailure.Of(result.Status);
                if (test?.TimeMs is { } limit)
                {
                    large += 1;
                    var one = new CodebaseOutputRow.Test
                    {
                        Id = $"large-{large}", Kind = CodebaseOutputRow.Test.KindType.Large, Name = $"Large test {large}", Passed = result.Passed, TimeMs = result.TimeMs,
                        LimitMs = limit.Milliseconds(language), TimedOut = timeOut, Failure = failure,
                    };
                    shown.Add(one with { CopyText = CopyText(one) });
                    continue;
                }
                if (test?.Visible != true)
                {
                    hidden += 1;
                    shown.Add(new CodebaseOutputRow.Test
                    {
                        Id = $"hidden-{hidden}", Kind = CodebaseOutputRow.Test.KindType.Hidden, Passed = result.Passed, TimedOut = timeOut, Failure = failure,
                    });
                    continue;
                }
                var example = new CodebaseOutputRow.Test
                {
                    Id = result.TestID, Kind = CodebaseOutputRow.Test.KindType.Example, Name = result.TestID, Passed = result.Passed, Example = examples.GetValueOrDefault(result.TestID),
                    Actual = result.Actual is { } actual ? Render(actual) : null, ExpectedValue = test?.Expected ?? result.Expected, ActualValue = result.Actual,
                    Error = result.Error, TimedOut = timeOut, Failure = failure,
                };
                shown.Add(example with { CopyText = CopyText(example) });
            }
            rows.Add(new CodebaseOutputRow(phase.Id, phase.Title, shown));
        }
        return rows;
    }

    /// A failing test as its Ask attaches it: its name, and what Copy would give but the name, so the assistant reads the same
    /// labelled input, expected and actual output the person sees. A large test's input stays held back.
    public static CodebaseFailureNote FailureNote(CodebaseOutputRow.Test test) =>
        new(test.Name, string.Join("\n", CopyText(test).Split('\n').Skip(1)));

    /// One test as labelled plain text for Copy: the name, then the input, expected and actual output (an example's own values; a
    /// large test's input stays held back and the text says so), so a person pasting it elsewhere never pairs one test's input with
    /// another's output.
    public static string CopyText(CodebaseOutputRow.Test test)
    {
        var lines = new List<string> { $"Test: {test.Name}", "Result: " + (test.Failure?.Label ?? "passed") };
        switch (test.Kind)
        {
            case CodebaseOutputRow.Test.KindType.Example:
                lines.Add("Input: " + (test.Example?.Input ?? "(not shown)"));
                lines.Add("Expected: " + (test.ExpectedValue is { } expected ? Render(expected) : test.Example?.Output ?? "(not shown)"));
                lines.Add("Actual: " + (test.Actual ?? "(nothing returned)"));
                if (test.Error is { Length: > 0 } error) lines.Add($"Error: {error}");
                break;
            case CodebaseOutputRow.Test.KindType.Large:
                lines.Add("Input: a large file the room keeps back; it is not shown");
                if (CodebaseOutput.Time(test) is { } time) lines.Add($"Time: {time}");
                break;
        }
        return string.Join("\n", lines);
    }

    /// The printed output of the example tests only: a hidden test's printing could carry its input.
    public static string Printed(CodebaseRun run)
    {
        var visible = run.Dossier.Tests.Where(t => t.Visible && t.TimeMs is null).Select(t => t.Id).ToHashSet();
        return string.Join("\n\n", run.Result.TestedCases.Where(c => visible.Contains(c.TestID) && c.Stdout.Length > 0)
            .Select(c => $"{c.TestID}\n{c.Stdout.Trim('\n', '\r')}"));
    }

    /// A value as the question's examples print it (`[null, null, "2"]`): expected and got must read the same way, or a test that
    /// failed on one value looked as if it failed on the spacing (21 Nov).
    public static string Render(JSONValue value) => CatalogQuestion.Render(value);
}

/// Expected and got, each cut into the parts the output prints, with the parts that differ marked: for two lists, the items that
/// aren't the same at the same place (an item one list lacks counts); for two texts, the characters between what they share at the
/// start and at the end; for anything else, the whole value. Parts are compared as printed, so 2 and 2.0 differ as they read.
public sealed record ValueComparison(List<ValueComparison.Part> Expected, List<ValueComparison.Part> Got)
{
    public sealed record Part(string Text, bool Differs = false);

    public static ValueComparison Compare(JSONValue expected, JSONValue got)
    {
        if (expected is not JSONValue.Array wanted || got is not JSONValue.Array had)
        {
            var e = CatalogQuestion.Render(expected);
            var g = CatalogQuestion.Render(got);
            if (e != g && expected is JSONValue.String && got is JSONValue.String) return Characters(e, g);
            return new ValueComparison([new Part(e, e != g)], [new Part(g, e != g)]);
        }
        var eItems = wanted.Value.Select(CatalogQuestion.Render).ToList();
        var gItems = had.Value.Select(CatalogQuestion.Render).ToList();
        static List<Part> Parts(List<string> items, List<string> other)
        {
            var parts = new List<Part> { new("[") };
            for (var index = 0; index < items.Count; index++)
            {
                if (index > 0) parts.Add(new Part(", "));
                parts.Add(new Part(items[index], index >= other.Count || other[index] != items[index]));
            }
            parts.Add(new Part("]"));
            return parts;
        }
        return new ValueComparison(Parts(eItems, gItems), Parts(gItems, eItems));
    }

    /// Two texts: what they share at the start and at the end plain, the middle marked. Counted in text elements, as Swift counts characters.
    public static ValueComparison Characters(string expected, string got)
    {
        var wanted = TextElements(expected);
        var had = TextElements(got);
        var start = 0;
        while (start < wanted.Count && start < had.Count && wanted[start] == had[start]) start++;
        var end = 0;
        while (end < wanted.Count - start && end < had.Count - start && wanted[wanted.Count - 1 - end] == had[had.Count - 1 - end]) end++;
        List<Part> Cut(List<string> text) => [.. new List<Part>
        {
            new(string.Concat(text.Take(start))),
            new(string.Concat(text.Skip(start).Take(text.Count - end - start)), true),
            new(string.Concat(text.Skip(text.Count - end))),
        }.Where(p => p.Text.Length > 0)];
        return new ValueComparison(Cut(wanted), Cut(had));
    }

    private static List<string> TextElements(string text)
    {
        var parts = new List<string>();
        var enumerator = System.Globalization.StringInfo.GetTextElementEnumerator(text);
        while (enumerator.MoveNext()) parts.Add(enumerator.GetTextElement());
        return parts;
    }
}
