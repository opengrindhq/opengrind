using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

public class StackTests
{
    [Fact]
    public void TheAppKnowsTheThreeStacks()
    {
        Assert.Equal(["django", "express", "spring-boot"], Stacks.All.Select(s => s.Id).Order(StringComparer.Ordinal));
        var spring = Stacks.Named("spring-boot");
        Assert.NotNull(spring);
        Assert.Equal(CodeLanguage.Java, spring.Language);
        Assert.Contains(spring.Packages, p => p.Name == "org.junit.platform:junit-platform-console-standalone");
        Assert.True(Stacks.Named("express")?.Packages.All(p => p.Path is not null));
        Assert.True(Stacks.Named("django")?.Packages.Any(p => p.Name.Equals("django", StringComparison.OrdinalIgnoreCase)));
    }

    /// The same hash jobs/verify/apps_run.py makes, so the two share one package folder.
    [Fact]
    public void ListHashIsVerifysToo()
    {
        var stack = Stack(packages:
        [
            new() { Name = "a", Version = "1", File = "a-1.jar", Size = 1, Sha256 = new string('a', 64), Upstream = "https://x/a-1.jar" },
            new() { Name = "b", Version = "1", File = "b-1.tgz", Size = 1, Sha256 = new string('b', 64), Upstream = "https://x/b-1.tgz", Path = "node_modules/b" },
        ]);
        Assert.Equal("e455237f5c1daefe906955d89a7c0c60e8f4fe404d9f623e779e32e22b8016a4", stack.ListHash);
    }

    [Fact]
    public void AcceptsARuntimeAtOrPastItsMinimum()
    {
        var java = Stack(CodeLanguage.Java, "17");
        Assert.True(java.Accepts(new Toolchain(CodeLanguage.Java, "Java 26.0.2.1", "/j")));
        Assert.True(java.Accepts(new Toolchain(CodeLanguage.Java, "Java 17", "/j")));
        Assert.False(java.Accepts(new Toolchain(CodeLanguage.Java, "Java 11.0.2", "/j")));
        Assert.False(java.Accepts(new Toolchain(CodeLanguage.Java, "Java 1.8.0_402", "/j")));
        Assert.False(java.Accepts(new Toolchain(CodeLanguage.Python, "Python 3.14.7", "/p")));
        var python = Stack(CodeLanguage.Python, "3.10");
        Assert.True(python.Accepts(new Toolchain(CodeLanguage.Python, "Python 3.14.7", "/p")));
        Assert.True(python.Accepts(new Toolchain(CodeLanguage.Python, "Python 3.10.0", "/p")));
        Assert.False(python.Accepts(new Toolchain(CodeLanguage.Python, "Python 3.9.18", "/p")));
        Assert.False(python.Accepts(new Toolchain(CodeLanguage.Python, "Python", "/p")));
    }

    [Fact]
    public void ExpressNeedsANodeThatCanRequireModules()
    {
        var express = Stacks.Named("express")!;
        Assert.True(express.Accepts(new Toolchain(CodeLanguage.JavaScript, "Node 26.13.1", "/n")));
        Assert.True(express.Accepts(new Toolchain(CodeLanguage.JavaScript, "Node 22.12.0", "/n")));
        Assert.False(express.Accepts(new Toolchain(CodeLanguage.JavaScript, "Node 22.11.0", "/n")));
        Assert.False(express.Accepts(new Toolchain(CodeLanguage.JavaScript, "Node 20.17.0", "/n")));
    }

    internal static Stack Stack(CodeLanguage language = CodeLanguage.Java, string runtime = "17", List<Stack.Package>? packages = null) => new()
    {
        Id = "test", Name = "Test", Language = language, Version = "1", Runtime = runtime,
        Limits = new() { CompileMs = 60_000, RunMs = 60_000, MemoryMB = 512 }, Packages = packages ?? [],
    };
}
