using System.Text.Json;
using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

// Every file and method a Codebase question's text names is a name that exists in the project of the language the room runs in. The small cases fill a made-up question's markers; the big ones read all of the real
// questions from the built catalog (`scripts/bundle-catalog.sh`) and look at every text a person, the assistant, the interviewer
// and the review read.

/// What the scan below counts as a name: a file with an extension, or a word written like code.
internal static class NameScan
{
    private static readonly Regex File = new(@"(?<![\w./-])((?:[A-Za-z0-9_-]+/)*[A-Za-z0-9_-]+\.(?:py|java|hpp|cpp|js|ts|h))\b");
    private static readonly Regex Word = new(@"[A-Za-z_][A-Za-z0-9_]*");
    /// A member written after a class (`SpanTree.link`) or called on something (`.get(`) is a name however plain it looks.
    private static readonly Regex Member = new(@"\b[A-Z][A-Za-z0-9_]*\.([A-Za-z_][A-Za-z0-9_]*)\b");
    private static readonly Regex Call = new(@"(?<![\w)\]])\.([A-Za-z_][A-Za-z0-9_]*)\(");
    private static readonly Regex CamelInside = new(@"[a-z0-9][A-Z]");
    /// Words that look like names and aren't the project's.
    private static readonly HashSet<string> Plain = ["JavaScript", "TypeScript", "OpenGrind", "GitHub"];

    private static List<string> Matches(Regex rx, string text, int group = 0) =>
        rx.Matches(text).Select(m => m.Groups[group].Value).ToList();

    internal static bool LooksLikeAName(string word)
    {
        var inner = word.Trim('_');
        if (inner.Contains('_')) return true;
        if (CamelInside.IsMatch(inner)) return true;
        if (inner.Length == 0 || !char.IsUpper(inner[0])) return false;
        return inner.Any(char.IsLower) && inner.Skip(1).Any(char.IsUpper);
    }

    /// What `text` names that `files` (path -> source) doesn't have: a file that isn't one of its files, and a name written like
    /// code that none of its files uses.
    internal static List<string> Unknown(string text, Dictionary<string, string> files)
    {
        var bases = files.Keys.Select(k => k[(k.LastIndexOf('/') + 1)..]).ToHashSet();
        var words = files.Values.SelectMany(v => Matches(Word, v)).ToHashSet();
        var @out = new HashSet<string>();
        foreach (var name in Matches(File, text, group: 1))
        {
            if (name.Contains('/') ? !files.ContainsKey(name) : !bases.Contains(name)) @out.Add(name);
        }
        var rest = File.Replace(text, " ");
        foreach (var w in Matches(Word, rest))
            if (LooksLikeAName(w) && !words.Contains(w) && !Plain.Contains(w)) @out.Add(w);
        foreach (var m in Matches(Member, rest, group: 1).Concat(Matches(Call, rest, group: 1)))
            if (!words.Contains(m)) @out.Add(m);
        return @out.Order(StringComparer.Ordinal).ToList();
    }

    /// A chapter's prose: its code blocks (each in its own language, shown for that language only) and its tags left out.
    internal static string Prose(string html)
    {
        var text = Regex.Replace(html, @"(?s)<pre\b.*?</pre>", " ");
        text = Regex.Replace(text, "<[^>]+>", " ");
        foreach (var (entity, character) in new[] { ("&lt;", "<"), ("&gt;", ">"), ("&amp;", "&") }) text = text.Replace(entity, character, StringComparison.Ordinal);
        return text;
    }

    /// Every string of a JSON value but the words held back, which are matched as written in every spelling a name has.
    internal static List<string> Strings(JSONValue value) => value switch
    {
        JSONValue.String s => [s.Value],
        JSONValue.Array a => a.Value.SelectMany(Strings).ToList(),
        JSONValue.Object o => o.Value.Where(p => p.Key != "neverReveal").SelectMany(p => Strings(p.Value)).ToList(),
        _ => [],
    };
}

internal static class CodebaseNameCatalog
{
    /// The ids of the Codebase questions the build wrote, without app tasks: an app's files have one name in every text, so it has no names.
    internal static List<string> Ids
    {
        get
        {
            try
            {
                using var document = JsonDocument.Parse(System.IO.File.ReadAllBytes(Path.Combine(BuiltCatalog.Directory, "codebase.json")));
                return document.RootElement.GetProperty("questions").EnumerateArray().Where(q => !q.TryGetProperty("app", out _)).Select(q => q.GetProperty("id").GetString()!).Order(StringComparer.Ordinal).ToList();
            }
            catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException)
            {
                return [];
            }
        }
    }

    /// Every text of the question that someone reads, as (where, text), filled in for `language`.
    internal static List<(string Where, string Text)> Texts(CodebaseQuestion question, CodebaseHeldBack held, CodeLanguage language)
    {
        var q = question.Rendered(language);
        var h = held.Rendered(language);
        var @out = new List<(string, string)> { ("statement", q.Statement) };
        foreach (var phase in q.Phases)
        {
            @out.Add(($"phase {phase.Id} title", phase.Title));
            @out.Add(($"phase {phase.Id} brief", phase.Brief));
        }
        foreach (var e in q.Explain) @out.Add(($"explain {e.Id}", e.Question));
        foreach (var e in q.Dossier.Examples) if (e.Explanation is { } note) @out.Add(("example", note));
        foreach (var t in q.Dossier.Tests) if (t.Note is { } note) @out.Add(($"test {t.Id}", note));
        foreach (var bug in h.Bugs)
        {
            @out.Add(($"bug {bug.Id} what", bug.What));
            if (bug.Reported is { } reported) @out.Add(($"bug {bug.Id} reported", reported));
        }
        foreach (var k in h.Explain) @out.Add(($"key {k.Id}", k.Key));
        foreach (var w in h.Wrong ?? []) @out.Add(($"wrong {w.Id}", w.Idea));
        foreach (var (format, chapter) in (h.Chapter?.Formats ?? []).OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            foreach (var part in chapter.Parts)
            {
                @out.Add(($"chapter {format} {part.PartName} title", part.Title));
                @out.Add(($"chapter {format} {part.PartName}", NameScan.Prose(part.Html)));
            }
        }
        if (h.Dossier is { } dossier) @out.AddRange(NameScan.Strings(dossier).Select(s => ("dossier", s)));
        return @out;
    }

    /// The language's project: the starting files and the reference's, since a text may name what a strong run adds.
    internal static Dictionary<string, string> Project(CodebaseQuestion question, CodebaseHeldBack held, CodeLanguage language)
    {
        var files = new Dictionary<string, string>(question.Start.GetValueOrDefault(language)?.Files ?? []);
        // A file the reference changes still has the words it started with: a text may name either.
        foreach (var (path, text) in held.Reference.Files.GetValueOrDefault(RawEnum.Of(language)) ?? [])
            files[path] = (files.TryGetValue(path, out var started) ? started + "\n" : "") + text;
        return files;
    }
}

// Codebase: names in every language.
public class CodebaseNamesTests
{
    internal static readonly CodebaseNames Names = new(
        folder: "zones",
        files: new Dictionary<string, CodebaseNames.File>
        {
            ["service"] = new(new Dictionary<string, string> { ["java"] = "DeliveryZones.java" }),
            ["zone"] = new(new Dictionary<string, string> { ["java"] = "Zone.java" }),
        },
        ids: new Dictionary<string, Dictionary<string, string>> { ["size"] = new() { ["java"] = "area" } },
        calls: new Dictionary<string, List<string>> { ["zone_at"] = ["x", "y"], ["add_zone"] = ["zone", "corners"] });

    [Fact]
    public void MarkersAreFilledInForEachLanguage()
    {
        var text = "Open {{path:service}} or {{file:zone}}, then call `{{sig:add_zone}}` and `{{id:zone_at}}`.";
        Assert.Equal("Open zones/service.py or zone.py, then call `add_zone(zone, corners)` and `zone_at`.", Names.Fill(text, CodeLanguage.Python));
        Assert.Equal("Open DeliveryZones.java or Zone.java, then call `addZone(zone, corners)` and `zoneAt`.", Names.Fill(text, CodeLanguage.Java));
        Assert.Equal("Open zones/service.hpp or zone.hpp, then call `addZone(zone, corners)` and `zoneAt`.", Names.Fill(text, CodeLanguage.Cpp));
        Assert.Equal("Open zones/service.js or zone.js, then call `addZone(zone, corners)` and `zoneAt`.", Names.Fill(text, CodeLanguage.JavaScript));
    }

    [Fact]
    public void ANameThatIsNotThePlainCamelCaseIsWrittenOutOnce()
    {
        Assert.Equal("area", Names.Fill("{{id:size}}", CodeLanguage.Java));
        Assert.Equal("size", Names.Fill("{{id:size}}", CodeLanguage.Python));
        Assert.Equal("unitCost", Names.Fill("{{id:unit_cost}}", CodeLanguage.JavaScript));
    }

    [Fact]
    public void AMarkerTheNamesDontCoverStaysAsWrittenForTheChecksToCatch()
    {
        var text = "{{file:geometry}} and {{sig:orders_in}}";
        Assert.Equal(text, Names.Fill(text, CodeLanguage.Java));  // Java files are named one by one
        Assert.True(CodebaseNames.HasMarker(Names.Fill(text, CodeLanguage.Java)));
        Assert.Equal("{{fig:order}}", Names.Fill("{{fig:order}}", CodeLanguage.Java));  // a chapter's figure marker is not a name
    }

    [Fact]
    public void FillingTwiceChangesNothing()
    {
        var once = Names.Fill("{{id:zone_at}} in {{path:service}}", CodeLanguage.Java);
        Assert.Equal(once, Names.Fill(once, CodeLanguage.Python));
    }

    /// The table jobs/verify/test_codebase.py fills with its own fill: the two must read every case the same way.
    [Fact]
    public void TheSwiftFillAgreesWithThePythonFillOnTheSharedTable()
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(BuiltCatalog.Root, "jobs", "verify", "fixtures", "codebase-names.json")));
        var names = JsonSerializer.Deserialize(document.RootElement.GetProperty("names").GetRawText(), CoreJson.Default.CodebaseNames)!;
        var cases = document.RootElement.GetProperty("cases").EnumerateArray().ToList();
        Assert.True(cases.Count >= 6);
        foreach (var c in cases)
        {
            var text = c.GetProperty("text").GetString()!;
            Assert.True(names.Fill(text, CodeLanguage.Python) == c.GetProperty("python").GetString(), $"{text} in Python");
            Assert.True(names.Fill(text, CodeLanguage.Java) == c.GetProperty("java").GetString(), $"{text} in Java");
            Assert.True(names.Fill(text, CodeLanguage.Cpp) == c.GetProperty("cpp").GetString(), $"{text} in C++");
            Assert.True(names.Fill(text, CodeLanguage.JavaScript) == c.GetProperty("javascript").GetString(), $"{text} in JavaScript");
        }
    }

    [Fact]
    public void AMemberAfterAClassOrACallIsANameEvenWhenPlain()
    {
        var java = new Dictionary<string, string> { ["SpanTree.java"] = "final class SpanTree { void link() {} }" };
        Assert.Equal(["add", "walk"], NameScan.Unknown("`SpanTree.link` and `SpanTree.walk` and `.add(`", java));
        Assert.Empty(NameScan.Unknown("No dots here, and e.g. a sentence.Then more", java));
    }

    [Fact]
    public void TheScanFindsAFileOrAMethodTheProjectLacks()
    {
        var java = new Dictionary<string, string> { ["DeliveryZones.java"] = "class DeliveryZones { void addZone() {} }" };
        Assert.Empty(NameScan.Unknown("`addZone(zone, corners)` in `DeliveryZones.java`", java));
        Assert.Equal(["add_zone", "zones/service.py"], NameScan.Unknown("`add_zone(zone, corners)` in `zones/service.py`", java));
        Assert.Empty(NameScan.Unknown("plain words and JavaScript are fine", java));
    }

    // MARK: - All of the questions

    [Fact]
    public void TheBuiltCatalogHasAllTenQuestions()
    {
        BuiltCatalog.Need();
        Assert.True(CodebaseNameCatalog.Ids.Count == 10, "stale catalog? rebuild it with mac/scripts/bundle-catalog.sh");
    }

    public static TheoryData<string> QuestionIds => new(CodebaseNameCatalog.Ids is { Count: > 0 } ids ? ids : ["none"]);

    [Theory, MemberData(nameof(QuestionIds))]
    public void EveryNameAPersonReadsExistsInThatLanguage(string id)
    {
        BuiltCatalog.Need();
        var library = BuiltCatalog.Library();
        var question = library.CodebaseQuestion(id);
        var held = Assert.IsType<CodebaseHeldBack>(library.CodebaseHeldBack(id));
        Assert.True(question.Names is not null && held.Names is not null
            && JsonSerializer.Serialize(held.Names, CoreJson.Default.CodebaseNames) == JsonSerializer.Serialize(question.Names, CoreJson.Default.CodebaseNames),
            "the page and the held-back part carry the same names");
        Assert.NotEmpty(question.Languages);
        var problems = new List<string>();
        foreach (var language in question.Languages)
        {
            var files = CodebaseNameCatalog.Project(question, held, language);
            foreach (var (where_, text) in CodebaseNameCatalog.Texts(question, held, language))
            {
                if (CodebaseNames.HasMarker(text)) problems.Add($"{RawEnum.Of(language)}: {where_} has a marker no name fills");
                foreach (var name in NameScan.Unknown(text, files)) problems.Add($"{RawEnum.Of(language)}: {where_} names {name}, which the project lacks");
            }
        }
        Assert.True(problems.Count == 0, $"{id}: {string.Join("; ", problems.Take(8))}");
        // What the card shows is not filled in per language, so it names nothing.
        Assert.Empty(NameScan.Unknown(question.Summary, []));
    }

    /// The same question in two languages reads differently exactly where it names the project.
    [Fact]
    public void TheStatementOfDeliveryZonesNamesEachLanguagesOwnFiles()
    {
        BuiltCatalog.Need();
        var q = BuiltCatalog.Library().CodebaseQuestion("delivery-zones");
        Assert.True(q.Statement.Contains("{{", StringComparison.Ordinal), "the page keeps the markers");
        CodebaseQuestion java = q.Rendered(CodeLanguage.Java), cpp = q.Rendered(CodeLanguage.Cpp), python = q.Rendered(CodeLanguage.Python), js = q.Rendered(CodeLanguage.JavaScript);
        Assert.True(java.Statement.Contains("`DeliveryZones.java`", StringComparison.Ordinal) && java.Statement.Contains("`zoneAt(x, y)`", StringComparison.Ordinal)
            && !java.Statement.Contains("zone_at", StringComparison.Ordinal));
        Assert.True(cpp.Statement.Contains("`zones/service.hpp`", StringComparison.Ordinal) && cpp.Statement.Contains("`placeOrder(order, x, y)`", StringComparison.Ordinal));
        Assert.True(js.Statement.Contains("`zones/service.js`", StringComparison.Ordinal) && js.Statement.Contains("`ordersIn(zone)`", StringComparison.Ordinal));
        Assert.True(python.Statement.Contains("`zones/service.py`", StringComparison.Ordinal) && python.Statement.Contains("`zone_at(x, y)`", StringComparison.Ordinal));
        Assert.True(java.Phases.Last().Brief.Contains("zoneAt", StringComparison.Ordinal) && java.Phases.First().Brief.Contains("ZoneRegistry.java", StringComparison.Ordinal));
        Assert.All(java.Explain, e => Assert.DoesNotContain("zone_at", e.Question));
    }

    // MARK: - What the room, the assistant, the interviewer and the review get

    [Fact]
    public async Task TheAssistantAndTheRoomReadTheNamesOfTheRoomsLanguage()
    {
        BuiltCatalog.Need();
        var q = BuiltCatalog.Library().CodebaseQuestion("delivery-zones");
        var model = new CodebaseFakeModel("Start with the registry.");
        var session = new CodebaseSession(q, CodebaseFormat.CodeReading, CodeLanguage.Java, new CodebaseFakeRunner(), assistant: CodebasePages.Assistant(model));
        Assert.True(session.Question.Statement.Contains("zoneAt(x, y)", StringComparison.Ordinal) && !CodebaseNames.HasMarker(session.Question.Statement));
        _ = await session.Ask("Where does a point get its zone?");
        var system = string.Join("\n", model.Requests.First().System.Select(s => s.Text));
        Assert.True(system.Contains("zoneAt(x, y)", StringComparison.Ordinal) && system.Contains("DeliveryZones.java", StringComparison.Ordinal));
        Assert.True(!system.Contains("zone_at", StringComparison.Ordinal) && !system.Contains("zones/service.py", StringComparison.Ordinal) && !CodebaseNames.HasMarker(system));
        // Starting over in another language starts from the question as given, not from the Java text.
        var cpp = session.Fresh(CodeLanguage.Cpp);
        Assert.True(cpp.Question.Statement.Contains("zones/service.hpp", StringComparison.Ordinal) && !cpp.Question.Statement.Contains("DeliveryZones.java", StringComparison.Ordinal));
        var python = cpp.Fresh(CodeLanguage.Python);
        Assert.Contains("zone_at(x, y)", python.Question.Statement);
    }

    [Fact]
    public void TheInterviewerAndTheReviewReadTheNamesOfTheRoomsLanguage()
    {
        BuiltCatalog.Need();
        var library = BuiltCatalog.Library();
        var q = library.CodebaseQuestion("delivery-zones");
        var held = Assert.IsType<CodebaseHeldBack>(library.CodebaseHeldBack("delivery-zones"));
        var dossier = Assert.IsType<ProblemDossier>(q.InterviewDossier(CodebaseFormat.CodeReading, held, CodeLanguage.Java));
        var round = Assert.IsType<CodebaseRoundNotes>(dossier.CodebaseRound);
        Assert.Contains("zoneAt(x, y)", dossier.Statement);
        Assert.True(round.Dossier.Orientation.Contains("ZoneRegistry.java", StringComparison.Ordinal) && !round.Dossier.Orientation.Contains(".py", StringComparison.Ordinal));
        Assert.All(round.Explain, e => Assert.True(!e.Question.Contains("zone_at", StringComparison.Ordinal) && !CodebaseNames.HasMarker(e.Question)));
        Assert.All(round.ExplainKeys, k => Assert.True(!k.Key.Contains("twice_area", StringComparison.Ordinal) && !CodebaseNames.HasMarker(k.Key)));
        Assert.True(!CodebaseNames.HasMarker(round.Chapter) && !round.Chapter.Contains("zone.py", StringComparison.Ordinal));
        Assert.All(round.Dossier.Probes.Values.SelectMany(p => p), p => Assert.False(CodebaseNames.HasMarker(p.Ask + p.Listen)));

        var session = new CodebaseSession(q, CodebaseFormat.CodeReading, CodeLanguage.JavaScript, new CodebaseFakeRunner(), assistant: CodebasePages.Assistant(new CodebaseFakeModel("ok")));
        var attempt = session.Attempt();
        var input = new CodebaseReportInput(CodebaseReportKind.Review, q, CodebaseFormat.CodeReading, held, attempt);
        Assert.True(input.Statement.Contains("zones/service.js", StringComparison.Ordinal) && input.Statement.Contains("placeOrder", StringComparison.Ordinal));
        Assert.All(input.Explain, e => Assert.DoesNotContain("zone_at", e.Question));
        Assert.All(input.HeldBack.Explain, k => Assert.True(!k.Key.Contains("on_border", StringComparison.Ordinal) && !CodebaseNames.HasMarker(k.Key)));
        Assert.True(input.HeldBack.InterviewDossier?.Orientation.Contains("registry.js", StringComparison.Ordinal));
    }
}
