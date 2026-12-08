namespace OpenGrind.Core.Tests;

/// "O of n" heard as "often": from recorded interviews and the speech bench.
public class ComplexityPhrasesTests
{
    [Theory]
    // Heard in recorded interviews.
    [InlineData("Whatever time complexity is often squared.", "Whatever time complexity is O(n²).")]
    [InlineData("Time complexity is often", "Time complexity is O(n)")]
    [InlineData("But the space complexity is often.", "But the space complexity is O(n).")]
    [InlineData("Time complexity and space complexity is of one.", "Time complexity and space complexity is O(1).")]
    [InlineData("complexities often", "complexities O(n)")]
    // Said right, written as notation.
    [InlineData("I said time complexity is O of N and space complexity is O of 1.", "I said time complexity is O(n) and space complexity is O(1).")]
    [InlineData("Sorting first costs O of n log n, and then the scan is linear.", "Sorting first costs O(n log n), and then the scan is linear.")]
    [InlineData("Each add is O of log k.", "Each add is O(log k).")]
    [InlineData("It's big O of n squared.", "It's O(n²).")]
    [InlineData("so the brute force is often squared", "so the brute force is O(n²)")]
    [InlineData("the whole thing is often log k", "the whole thing is O(n log k)")]
    [InlineData("It runs in O of n times k time.", "It runs in O(n·k) time.")]
    [InlineData("Space is O1.", "Space is O(1).")]
    [InlineData("time complexity is OFN", "time complexity is O(n)")]
    // Heard on the bench (tools/stt-bench, 30 Oct).
    [InlineData("The time complexity is over 1 and the space complexity is over 1.", "The time complexity is O(1) and the space complexity is O(1).")]
    [InlineData("Space complexity is OO1 no extra space used.", "Space complexity is O(1) no extra space used.")]
    [InlineData("The arrays take O of an extra space.", "The arrays take O(n) extra space.")]
    [InlineData("Is Oven log an acceptable for the time limit?", "Is O(n log n) acceptable for the time limit?")]
    [InlineData("Each pop from the heap is login, so the time is fine.", "Each pop from the heap is O(log n), so the time is fine.")]
    // "n login" is n log n anywhere (a recorded Learn session, and the bench's Tara).
    [InlineData("Uh node cost of n login", "Uh node cost O(n log n)")]
    [InlineData("Then sorting it is n login.", "Then sorting it is n log n.")]
    [InlineData("So we get n log in overall.", "So we get n log n overall.")]
    [InlineData("Each ad would cost an login because I sought again.", "Each ad would cost n log n because I sought again.")]
    [InlineData("N login.", "N log n.")]
    // Cost, per, each and operation make the line about complexity.
    [InlineData("Each pop from the heap is login.", "Each pop from the heap is O(log n).")]
    [InlineData("With the heap it's login per operation.", "With the heap it's O(log n) per operation.")]
    [InlineData("It costs of one.", "It costs O(1).")]
    [InlineData("O of log in for the heap.", "O(log n) for the heap.")]
    public void Rewrites(string heard, string meant)
    {
        Assert.Equal(meant, ComplexityPhrases.Rewrite(heard));
    }

    /// "often" as a word stays a word.
    [Theory]
    [InlineData("I often forget the base case, so let me write it first.")]
    [InlineData("I often spend too much time on the first idea.")]
    [InlineData("How often should I run the tests while coding?")]
    [InlineData("That happens often when the input is sorted.")]
    [InlineData("Can we do better than n squared here?")]
    [InlineData("One of one hundred cases fails.")]
    [InlineData("The square of n is what we need.")]
    [InlineData("My laptop logged me out, give me a second to log in again.")]
    [InlineData("Let me login again, give me a second.")]
    [InlineData("We iterate over n elements once.")]
    [InlineData("I'll go over an example first.")]
    [InlineData("Each time I log in, the login page is slow.")]
    [InlineData("It takes time to log in on this laptop.")]
    [InlineData("Sign up and log in each time, that's the cost.")]
    [InlineData("Let me log in again, it costs nothing.")]
    public void Leaves(string text)
    {
        Assert.Equal(text, ComplexityPhrases.Rewrite(text));
    }

    /// An answer to an interviewer who asked what something costs is about complexity.
    [Theory]
    [InlineData("And with the heap, what does each add cost?", "Login, because the heap only keeps k elements.", "O(log n), because the heap only keeps k elements.")]
    [InlineData("What would each add cost?", "Uh, login I think.", "Uh, log n I think.")]
    [InlineData("What's the time complexity of each pop?", "log in", "O(log n)")]
    [InlineData("How fast is that?", "It's log in.", "It's O(log n).")]
    [InlineData("And the space complexity?", "Of one.", "O(1).")]
    [InlineData("Can we beat O(n log n) here?", "I think so, it's often.", "I think so, it's O(n).")]
    [InlineData("How much time does each lookup take?", "Login per lookup.", "O(log n) per lookup.")]
    public void ReadsTheQuestion(string question, string heard, string meant)
    {
        Assert.Equal(meant, ComplexityPhrases.Rewrite(heard, after: question));
        Assert.NotEqual(meant, ComplexityPhrases.Rewrite(heard));
    }

    /// "log in" that is a sign-in stays one, even right after a cost question.
    [Theory]
    [InlineData("What would each add cost?", "Sorry, the app logged me out, give me a second to log in again.")]
    [InlineData("What would each add cost?", "Hold on, I'll log in and check.")]
    [InlineData("How fast does the login page need to be?", "I'd log in once and keep the session, so the login page is only hit once.")]
    [InlineData("What's the time complexity?", "My laptop wants me to login, one second.")]
    [InlineData("Take your time with this one.", "Login, sorry, I meant to say the heap.")]
    [InlineData("Take your time.", "It's often like that for me.")]
    public void KeepsSignIns(string question, string text)
    {
        Assert.Equal(text, ComplexityPhrases.Rewrite(text, after: question));
    }

    [Theory]
    [InlineData("What would each add cost?", true)]
    [InlineData("And the time complexity?", true)]
    [InlineData("How slow is that for ten to the five?", true)]
    [InlineData("Is O(n log n) acceptable?", true)]
    [InlineData("What's the big O?", true)]
    [InlineData("Take your time.", false)]
    [InlineData("Walk me through the example.", false)]
    [InlineData("Last time you used a heap, right?", false)]
    public void AsksAboutCost(string line, bool asks)
    {
        Assert.Equal(asks, ComplexityPhrases.AsksAboutCost(line));
    }
}
