// Ported in part: what a tour asks of a question's page (`QuestionTabRequest`). Missing: the screens tour itself, its steps and checks, and
// its sample share draft (opened on the Asked step), which the shared tour (`SharedTour`, its share stops) stands in for on Windows so far.
namespace OpenGrind.App;

/// Which tab the question page shows, set by a tour (the page reads it on appear and when it changes). Null leaves the page on the user's
/// choice.
public sealed class QuestionTabRequest : Observable
{
    public enum Tab { Problem, AskedAt, Solutions, Attempts }

    public static QuestionTabRequest Shared { get; } = new();

    private Tab? tab;
    public Tab? TabValue
    {
        get => tab;
        set => Set(ref tab, value);
    }

    private bool showsTapSheet;
    /// The "I was asked this too" sheet is open.
    public bool ShowsTapSheet
    {
        get => showsTapSheet;
        set => Set(ref showsTapSheet, value);
    }

    private bool showsFlagSheet;
    /// The flag sheet is open on whatever page or room is on screen.
    public bool ShowsFlagSheet
    {
        get => showsFlagSheet;
        set => Set(ref showsFlagSheet, value);
    }

    private bool revealsSolutions;
    /// The Solutions tab shows its solutions without the reveal.
    public bool RevealsSolutions
    {
        get => revealsSolutions;
        set => Set(ref revealsSolutions, value);
    }

    private bool opensFullWindow;
    /// The solution shown opens across the whole window.
    public bool OpensFullWindow
    {
        get => opensFullWindow;
        set => Set(ref opensFullWindow, value);
    }

    private int? solutionStep;
    /// The step a question page's solution shows.
    public int? SolutionStep
    {
        get => solutionStep;
        set => Set(ref solutionStep, value);
    }

    private double? scrollsAllTo;
    /// The reader shows every step, scrolled this far down its page (0 to 1).
    public double? ScrollsAllTo
    {
        get => scrollsAllTo;
        set => Set(ref scrollsAllTo, value);
    }

    public static List<Tab> AllCases => [Tab.Problem, Tab.AskedAt, Tab.Solutions, Tab.Attempts];

    /// The raw value a page's memo keeps.
    public static string RawValue(Tab tab) => tab switch
    {
        Tab.Problem => "problem",
        Tab.AskedAt => "askedAt",
        Tab.Solutions => "solutions",
        _ => "attempts",
    };

    public static Tab? Parse(string? raw) => AllCases.Cast<Tab?>().FirstOrDefault(t => RawValue(t!.Value) == raw);
}
