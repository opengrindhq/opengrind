namespace OpenGrind.Core.Tests;

/// The places an assistant reply points at, found in its text and made links that open the file at those lines.
public class CodebaseCitationTests
{
    internal static List<string> Files => ["clinic/views/appointments.py", "clinic/services/appointments.py", "clinic/urls.py", "src/Makefile", "README.md", "src/__init__.py"];

    internal static List<CodebaseCitation> Found(string text) => CodebaseCitation.Find(text, Files);

    [Fact]
    public void APathWithALineOrARangeInEachFormIsACitation()
    {
        var text = "See clinic/urls.py:14, clinic/services/appointments.py:19-31 and clinic/services/appointments.py:40–44, "
            + "then clinic/urls.py#L3-L5, clinic/urls.py line 7, clinic/urls.py, lines 8–9 and clinic/urls.py (lines 10-12).";
        Assert.Equal(
            [
                new CodebaseCitation("clinic/urls.py", 14, 14, "clinic/urls.py:14"),
                new CodebaseCitation("clinic/services/appointments.py", 19, 31, "clinic/services/appointments.py:19-31"),
                new CodebaseCitation("clinic/services/appointments.py", 40, 44, "clinic/services/appointments.py:40–44"),
                new CodebaseCitation("clinic/urls.py", 3, 5, "clinic/urls.py#L3-L5"),
                new CodebaseCitation("clinic/urls.py", 7, 7, "clinic/urls.py line 7"),
                new CodebaseCitation("clinic/urls.py", 8, 9, "clinic/urls.py, lines 8–9"),
                new CodebaseCitation("clinic/urls.py", 10, 12, "clinic/urls.py (lines 10-12)"),
            ],
            Found(text));
    }

    [Fact]
    public void ACitationInBackticksKeepsThemAndAFileAloneHasNoLines()
    {
        Assert.Equal(
            [
                new CodebaseCitation("clinic/views/appointments.py", 9, 12, "`clinic/views/appointments.py:9-12`"),
                new CodebaseCitation("clinic/urls.py", 3, 4, "`urls.py` lines 3–4"),
                new CodebaseCitation("README.md", written: "README.md"),
            ],
            Found("The view, `clinic/views/appointments.py:9-12`, and `urls.py` lines 3–4; see README.md."));
        Assert.Equal(["src/Makefile"], Found("src/Makefile:2").Select(c => c.Path));
    }

    [Fact]
    public void ANameTwoFilesShareOrNoFileHasStaysPlain()
    {
        Assert.Equal(["views/appointments.py:3"],
            Found("appointments.py:12, views/appointments.py:3, nothing.py:4, Makefile, e.g. this, 0.5 and v1.2").Select(c => c.Written));
    }

    [Fact]
    public void CodeSpansWithMoreThanACitationLinksAndFencedBlocksAreLeftAlone()
    {
        var text = """
            Run `python clinic/urls.py:3` or read [the urls](clinic/urls.py) first.
            ```
            # clinic/urls.py:14
            ```
            Then clinic/urls.py:14.
            """;
        Assert.Equal(["clinic/urls.py:14"], Found(text).Select(c => c.Written));
        Assert.Equal("""
            Run `python clinic/urls.py:3` or read [the urls](clinic/urls.py) first.
            ```
            # clinic/urls.py:14
            ```
            Then [clinic/urls.py:14](opengrind-cite:clinic/urls.py#L14).
            """, CodebaseCitation.Linked(text, Files));
    }

    [Fact]
    public void AReplyIsLinkedWithItsWordsAsWritten()
    {
        var text = "The service, `clinic/services/appointments.py:19-31`, checks the slot (clinic/urls.py line 14).";
        Assert.Equal(
            "The service, [`clinic/services/appointments.py:19-31`](opengrind-cite:clinic/services/appointments.py#L19-31), checks the slot "
            + "([clinic/urls.py line 14](opengrind-cite:clinic/urls.py#L14)).",
            CodebaseCitation.Linked(text, Files));
        // A reply still streaming: the range not all there yet still links what is.
        Assert.Equal("See [clinic/urls.py:1](opengrind-cite:clinic/urls.py#L1)", CodebaseCitation.Linked("See clinic/urls.py:1", Files));
        Assert.Equal("No citations here.", CodebaseCitation.Linked("No citations here.", Files));
    }

    [Fact]
    public void APathsMarkdownCharactersAreEscapedInTheLinkText()
    {
        Assert.Equal("See [src/\\_\\_init\\_\\_.py:3](opengrind-cite:src/__init__.py#L3) and [`src/__init__.py:4`](opengrind-cite:src/__init__.py#L4).",
            CodebaseCitation.Linked("See src/__init__.py:3 and `src/__init__.py:4`.", Files));
    }

    [Fact]
    public void ALineNumberTooLargeIsNoLineNumber()
    {
        Assert.Equal(
            [
                new CodebaseCitation("clinic/urls.py", written: "clinic/urls.py:99999999999999999999"),
                new CodebaseCitation("clinic/urls.py", 3, 3, "clinic/urls.py:3-99999999999999999999"),
            ],
            Found("clinic/urls.py:99999999999999999999 and clinic/urls.py:3-99999999999999999999"));
    }

    [Fact]
    public void ALinkReadsBackAsItsCitation()
    {
        var cited = new CodebaseCitation("src/my file.py", 12, 40);
        Assert.Equal("opengrind-cite:src/my%20file.py#L12-40", cited.Link);
        Assert.Equal(new CodebaseCitation("src/my file.py", 12, 40), CodebaseCitation.Of(cited.Link));
        Assert.Equal(new CodebaseCitation("a.py", 7, 7), CodebaseCitation.Of("opengrind-cite:a.py#L7"));
        Assert.Equal(new CodebaseCitation("a.py"), CodebaseCitation.Of("opengrind-cite:a.py"));
        Assert.Null(CodebaseCitation.Of("https://example.com/a.py"));
        Assert.Null(CodebaseCitation.Of("opengrind-cite:a.py#L0"));
        Assert.Equal(new CodebaseLines("a.py", 4, 9), new CodebaseCitation("a.py", 9, 4).Lines);
    }

    [Fact]
    public void AReadLookupsLineLinksToTheLinesItRead()
    {
        var text = string.Join("\n", Enumerable.Range(1, 40).Select(n => $"line {n}"));
        var project = new BuildProject(CodeLanguage.Python, Files.ToDictionary(f => f, _ => text), "clinic/urls.py");
        var read = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("services/appointments.py", 19, 31), project, readLines: 200);
        Assert.Equal("Read [appointments.py, lines 19–31](opengrind-cite:clinic/services/appointments.py#L19-31)", CodebaseCitation.LinkedSummary(read, Files));
        var search = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("line", null), project, readLines: 200);
        Assert.StartsWith("Searched for [`line`](opengrind-search:line)", CodebaseCitation.LinkedSummary(search, Files));
        var missing = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("nothing.py", null, null), project, readLines: 200);
        Assert.Equal(missing.Summary, CodebaseCitation.LinkedSummary(missing, Files));
    }

    [Fact]
    public void ASearchLookupsPatternLinksToASearchForIt()
    {
        var project = new BuildProject(CodeLanguage.Python, Files.ToDictionary(f => f, _ => "total = 1"), "clinic/urls.py");
        var plain = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("total", null), project, readLines: 200);
        Assert.Equal("Searched for [`total`](opengrind-search:total)" + plain.Summary["Searched for `total`".Length..], CodebaseCitation.LinkedSummary(plain, Files));
        var scoped = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("def \\w+\\(\\)", "*.py"), project, readLines: 200);
        Assert.StartsWith("Searched for [`def \\w+\\(\\)`](opengrind-search:def%20%5Cw%2B%5C%28%5C%29) in `*.py` · ", CodebaseCitation.LinkedSummary(scoped, Files));
        Assert.Equal("def \\w+\\(\\)", CodebaseCitation.SearchPattern(CodebaseCitation.SearchLink(scoped) ?? ""));
        var bracket = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("[a-z]+", null), project, readLines: 200);
        Assert.Equal("[a-z]+", CodebaseCitation.SearchPattern(CodebaseCitation.SearchLink(bracket) ?? ""));
    }

    [Fact]
    public void ASearchPatternThatCannotSitInACodeSpanStaysPlain()
    {
        var project = new BuildProject(CodeLanguage.Python, new Dictionary<string, string> { ["a.py"] = "x" }, "a.py");
        var ticks = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("a`b", null), project, readLines: 200);
        Assert.Null(CodebaseCitation.SearchLink(ticks));
        Assert.Equal(ticks.Summary, CodebaseCitation.LinkedSummary(ticks, ["a.py"]));
        var read = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("a.py", null, null), project, readLines: 200);
        Assert.Null(CodebaseCitation.SearchLink(read));
        Assert.Null(CodebaseCitation.SearchPattern("opengrind-search:"));
        Assert.Null(CodebaseCitation.SearchPattern("opengrind-cite:a.py"));
        Assert.Null(CodebaseCitation.Of("opengrind-search:total"));
    }

    [Fact]
    public void AClickedLookupTurnsRegexOnAndLeavesTheOtherTogglesAlone()
    {
        Assert.Equal(new ProjectSearch.Options(false, false, true), new ProjectSearch.Options().ForAssistantPattern);
        Assert.Equal(new ProjectSearch.Options(true, true, true), new ProjectSearch.Options(true, true, false).ForAssistantPattern);
        Assert.Equal(new ProjectSearch.Options(true, false, true), new ProjectSearch.Options(true, false, true).ForAssistantPattern);
    }
}
