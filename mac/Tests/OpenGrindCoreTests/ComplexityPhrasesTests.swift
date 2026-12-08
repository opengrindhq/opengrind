import Testing
@testable import OpenGrindCore

/// "O of n" heard as "often": from recorded interviews and the speech bench.
@Suite struct ComplexityPhrasesTests {
    @Test(arguments: [
        // Heard in recorded interviews.
        ("Whatever time complexity is often squared.", "Whatever time complexity is O(n²)."),
        ("Time complexity is often", "Time complexity is O(n)"),
        ("But the space complexity is often.", "But the space complexity is O(n)."),
        ("Time complexity and space complexity is of one.", "Time complexity and space complexity is O(1)."),
        ("complexities often", "complexities O(n)"),
        // Said right, written as notation.
        ("I said time complexity is O of N and space complexity is O of 1.", "I said time complexity is O(n) and space complexity is O(1)."),
        ("Sorting first costs O of n log n, and then the scan is linear.", "Sorting first costs O(n log n), and then the scan is linear."),
        ("Each add is O of log k.", "Each add is O(log k)."),
        ("It's big O of n squared.", "It's O(n²)."),
        ("so the brute force is often squared", "so the brute force is O(n²)"),
        ("the whole thing is often log k", "the whole thing is O(n log k)"),
        ("It runs in O of n times k time.", "It runs in O(n·k) time."),
        ("Space is O1.", "Space is O(1)."),
        ("time complexity is OFN", "time complexity is O(n)"),
        // Heard on the bench (tools/stt-bench, 30 Oct).
        ("The time complexity is over 1 and the space complexity is over 1.", "The time complexity is O(1) and the space complexity is O(1)."),
        ("Space complexity is OO1 no extra space used.", "Space complexity is O(1) no extra space used."),
        ("The arrays take O of an extra space.", "The arrays take O(n) extra space."),
        ("Is Oven log an acceptable for the time limit?", "Is O(n log n) acceptable for the time limit?"),
        ("Each pop from the heap is login, so the time is fine.", "Each pop from the heap is O(log n), so the time is fine."),
        // "n login" is n log n anywhere (a recorded Learn session, and the bench's Tara).
        ("Uh node cost of n login", "Uh node cost O(n log n)"),
        ("Then sorting it is n login.", "Then sorting it is n log n."),
        ("So we get n log in overall.", "So we get n log n overall."),
        ("Each ad would cost an login because I sought again.", "Each ad would cost n log n because I sought again."),
        ("N login.", "N log n."),
        // Cost, per, each and operation make the line about complexity.
        ("Each pop from the heap is login.", "Each pop from the heap is O(log n)."),
        ("With the heap it's login per operation.", "With the heap it's O(log n) per operation."),
        ("It costs of one.", "It costs O(1)."),
        ("O of log in for the heap.", "O(log n) for the heap."),
    ])
    func rewrites(_ heard: String, _ meant: String) {
        #expect(ComplexityPhrases.rewrite(heard) == meant)
    }

    /// "often" as a word stays a word.
    @Test(arguments: [
        "I often forget the base case, so let me write it first.",
        "I often spend too much time on the first idea.",
        "How often should I run the tests while coding?",
        "That happens often when the input is sorted.",
        "Can we do better than n squared here?",
        "One of one hundred cases fails.",
        "The square of n is what we need.",
        "My laptop logged me out, give me a second to log in again.",
        "Let me login again, give me a second.",
        "We iterate over n elements once.",
        "I'll go over an example first.",
        "Each time I log in, the login page is slow.",
        "It takes time to log in on this laptop.",
        "Sign up and log in each time, that's the cost.",
        "Let me log in again, it costs nothing.",
    ])
    func leaves(_ text: String) {
        #expect(ComplexityPhrases.rewrite(text) == text)
    }

    /// An answer to an interviewer who asked what something costs is about complexity.
    @Test(arguments: [
        ("And with the heap, what does each add cost?", "Login, because the heap only keeps k elements.", "O(log n), because the heap only keeps k elements."),
        ("What would each add cost?", "Uh, login I think.", "Uh, log n I think."),
        ("What's the time complexity of each pop?", "log in", "O(log n)"),
        ("How fast is that?", "It's log in.", "It's O(log n)."),
        ("And the space complexity?", "Of one.", "O(1)."),
        ("Can we beat O(n log n) here?", "I think so, it's often.", "I think so, it's O(n)."),
        ("How much time does each lookup take?", "Login per lookup.", "O(log n) per lookup."),
    ])
    func readsTheQuestion(_ question: String, _ heard: String, _ meant: String) {
        #expect(ComplexityPhrases.rewrite(heard, after: question) == meant)
        #expect(ComplexityPhrases.rewrite(heard) != meant)
    }

    /// "log in" that is a sign-in stays one, even right after a cost question.
    @Test(arguments: [
        ("What would each add cost?", "Sorry, the app logged me out, give me a second to log in again."),
        ("What would each add cost?", "Hold on, I'll log in and check."),
        ("How fast does the login page need to be?", "I'd log in once and keep the session, so the login page is only hit once."),
        ("What's the time complexity?", "My laptop wants me to login, one second."),
        ("Take your time with this one.", "Login, sorry, I meant to say the heap."),
        ("Take your time.", "It's often like that for me."),
    ])
    func keepsSignIns(_ question: String, _ text: String) {
        #expect(ComplexityPhrases.rewrite(text, after: question) == text)
    }

    @Test(arguments: [
        ("What would each add cost?", true),
        ("And the time complexity?", true),
        ("How slow is that for ten to the five?", true),
        ("Is O(n log n) acceptable?", true),
        ("What's the big O?", true),
        ("Take your time.", false),
        ("Walk me through the example.", false),
        ("Last time you used a heap, right?", false),
    ])
    func asksAboutCost(_ line: String, _ asks: Bool) {
        #expect(ComplexityPhrases.asksAboutCost(line) == asks)
    }
}
