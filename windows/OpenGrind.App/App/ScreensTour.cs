// Ported in part: what a tour asks of a question's page (`QuestionTabRequest`). Missing: the screens tour itself, its steps and checks, and
// its sample share draft (opened on the Asked step), which the shared tour (`SharedTour`, its share stops) stands in for on Windows so far.
namespace OpenGrind.App;

/// Which tab the question page shows, set by a tour (the page reads it on appear and when it changes). Null leaves the page on the user's
/// choice.
public sealed class QuestionTabRequest : Observable
{
    public enum Tab { Problem, AskedAt, Attempts }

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

    private bool opensSolution;
    /// The question page opens its solution across the whole window, as its Solution tile does. Set after the step or the scroll.
    public bool OpensSolution
    {
        get => opensSolution;
        set => Set(ref opensSolution, value);
    }

    private int? solutionStep;
    /// The step the solution opens at.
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

    public static List<Tab> AllCases => [Tab.Problem, Tab.AskedAt, Tab.Attempts];

    /// The raw value a page's memo keeps.
    public static string RawValue(Tab tab) => tab switch
    {
        Tab.Problem => "problem",
        Tab.AskedAt => "askedAt",
        _ => "attempts",
    };

    public static Tab? Parse(string? raw) => AllCases.Cast<Tab?>().FirstOrDefault(t => RawValue(t!.Value) == raw);
}
