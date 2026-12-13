namespace OpenGrind.Core.Tests;

public class SpokenTextNormalizerTests
{
    private readonly SpokenTextNormalizer n = new();

    /// Every example of how numbers and code are spoken.
    [Theory]
    [InlineData("O(n log n)", "O of n log n")]
    [InlineData("n^2", "n squared")]
    [InlineData("arr[i]", "arr of i")]
    [InlineData("i++", "i plus plus")]
    [InlineData("a != b", "a not equal to b")]
    [InlineData("a -> b", "a arrow b")]
    [InlineData("nums[i] + nums[j]", "nums of i plus nums of j")]
    [InlineData("10^9", "ten to the ninth")]
    [InlineData("1e9+7", "ten to the ninth plus seven")]
    [InlineData("max_profit", "max profit")]
    [InlineData("maxProfit", "max profit")]
    public void BehaviourSpecExamples(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("That's O(n).", "That's O of n.")]
    [InlineData("It's O(1) space.", "It's O of 1 space.")]
    [InlineData("O(n^2) is too slow.", "O of n squared is too slow.")]
    [InlineData("O(n*m) overall", "O of n times m overall")]
    [InlineData("O(V + E)", "O of V plus E")]
    [InlineData("O(log n)", "O of log n")]
    [InlineData("O(n log(n))", "O of n log n")]
    [InlineData("O(2^n)", "O of two to the n")]
    [InlineData("O(n!)", "O of n factorial")]
    [InlineData("Θ(n)", "theta of n")]
    [InlineData("O(n/k)", "O of n over k")]
    public void Complexity(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("10^5", "ten to the fifth")]
    [InlineData("10^18", "ten to the eighteenth")]
    [InlineData("2^10", "two to the tenth")]
    [InlineData("n^3", "n cubed")]
    [InlineData("n^k", "n to the k")]
    [InlineData("2**31", "two to the thirty-first")]
    [InlineData("10^9 + 7", "ten to the ninth plus seven")]
    [InlineData("1e-6", "ten to the minus six")]
    [InlineData("2.5e5", "2.5 times ten to the fifth")]
    [InlineData("x²", "x squared")]
    public void PowersAndScientificNotation(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("arr[i+1]", "arr of i plus 1")]
    [InlineData("dp[i-1]", "dp of i minus 1")]
    [InlineData("grid[r][c]", "grid of r, c")]
    [InlineData("dp[i][j-1]", "dp of i, j minus 1")]
    [InlineData("nums[n-1]", "nums of n minus 1")]
    [InlineData("a[b[i]]", "a of b of i")]
    [InlineData("int[]", "int array")]
    public void Indexing(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("len(nums)", "length of nums")]
    [InlineData("max(a, b)", "max of a and b")]
    [InlineData("sqrt(n)", "square root of n")]
    [InlineData("log(n)", "log n")]
    [InlineData("abs(x - y)", "absolute value of x minus y")]
    [InlineData("helper(a, b, c)", "helper of a, b, and c")]
    [InlineData("reset()", "reset")]
    [InlineData("Check the item(s) first.", "Check the items first.")]
    public void Calls(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("i--", "i minus minus")]
    [InlineData("if x == y", "if x equals y")]
    [InlineData("x <= y", "x less than or equal to y")]
    [InlineData("x >= y", "x greater than or equal to y")]
    [InlineData("a && b", "a and b")]
    [InlineData("a || b", "a or b")]
    [InlineData("count += 1", "count plus equals 1")]
    [InlineData("total -= x", "total minus equals x")]
    [InlineData("x = 5", "x equals 5")]
    [InlineData("x < y", "x less than y")]
    [InlineData("i % 2", "i mod 2")]
    [InlineData("50% of the time", "50 percent of the time")]
    [InlineData("n/2", "n over 2")]
    [InlineData("n - 1", "n minus 1")]
    [InlineData("mid-1", "mid minus 1")]
    [InlineData("x ≤ y", "x less than or equal to y")]
    [InlineData("a ≠ b", "a not equal to b")]
    [InlineData("x << 1", "x shift left 1")]
    [InlineData("C++ or C#", "C plus plus or C sharp")]
    [InlineData("return -1", "return minus 1")]
    [InlineData("the # of pairs", "the number of pairs")]
    public void Operators(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("two_sum", "two sum")]
    [InlineData("MAX_N", "MAX N")]
    [InlineData("isValidBST", "is valid BST")]
    [InlineData("TreeNode", "tree node")]
    [InlineData("LRUCache", "L R U cache")]
    [InlineData("node.next", "node dot next")]
    [InlineData("node.next.val", "node dot next dot val")]
    [InlineData("has_pair_with_gap(nums, k)", "has pair with gap of nums and k")]
    public void Identifiers(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    /// Ordinary speech must come through untouched.
    [Theory]
    [InlineData("Okay. What happens if the list is empty?")]
    [InlineData("Can you walk me through the first example?")]
    [InlineData("We're about out of time. Any questions for me?")]
    [InlineData("Use a two-pointer idea, e.g. one at each end.")]
    [InlineData("That's a well-known trick, i.e. the usual one.")]
    [InlineData("Take your time. What are you thinking?")]
    [InlineData("It's a 1-indexed list.")]
    [InlineData("Is the k-th element unique?")]
    [InlineData("The iPhone and JavaScript and GitHub stay as they are.")]
    [InlineData("Are the URLs unique?")]
    [InlineData("Version 2.5 is fine.")]
    public void ProseIsUntouched(string line) => Assert.Equal(line, n.Normalize(line));

    /// No voice says "Hmm" as a thinking sound (docs/mac/modules/audio.md), so it isn't said.
    [Theory]
    [InlineData("Hmm. What does the sort cost?", "What does the sort cost?")]
    [InlineData("Hmm, what does the sort cost?", "What does the sort cost?")]
    [InlineData("Hmm… let me look at that loop.", "Let me look at that loop.")]
    [InlineData("Hmmm — and if the array is empty?", "And if the array is empty?")]
    [InlineData("hm, and then?", "And then?")]
    [InlineData("Okay, hmm, so the window shrinks?", "Okay, so the window shrinks?")]
    [InlineData("That's odd, hmm.", "That's odd.")]
    [InlineData("So hmm what about duplicates?", "So what about duplicates?")]
    [InlineData("I see. Hmm, and the space?", "I see. And the space?")]
    [InlineData("Hmm, nums[i] is the price?", "Nums of i is the price?")]
    [InlineData("Hmm.", "")]
    [InlineData("Hmm?", "")]
    [InlineData("Hmm hmm.", "")]
    public void HmmIsLeftUnsaid(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("Mm-hm. Go on.", "Okay. Go on.")]
    [InlineData("Mm-hmm, and then?", "Okay, and then?")]
    [InlineData("Mhm.", "Okay.")]
    [InlineData("Mm. Go on.", "Okay. Go on.")]
    [InlineData("Uh-huh. Keep going.", "Okay. Keep going.")]
    [InlineData("Right, mm-hm, so the window shrinks?", "Right, okay, so the window shrinks?")]
    public void HumsAreSaidAsOkay(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("Make it 5 mm wide.")]
    [InlineData("MMR is a metric.")]
    [InlineData("Mmap the file.")]
    public void WordsLikeHumsStay(string line) => Assert.Equal(line, n.Normalize(line));

    [Theory]
    [InlineData("The HM is the heap's maximum.")]
    [InlineData("Ohm's law, hmmer and Hmmo stay.")]
    public void OtherWordsWithHmStay(string line) => Assert.Equal(line, n.Normalize(line));
    [Fact]
    public void RangesInProseReadAsTo()
    {
        Assert.Equal("Give it 2 to 3 minutes.", n.Normalize("Give it 2-3 minutes."));
    }

    [Fact]
    public void EmptyLiterals()
    {
        Assert.Equal("It returns an empty list here.", n.Normalize("It returns [] here."));
        Assert.Equal("Start with an empty map and fill it.", n.Normalize("Start with {} and fill it."));
    }

    /// Swift's `numberWords`: a member can't share its name with the class `NumberWords` it tests in C#.
    [Fact]
    public void NumberWordsAreSpelled()
    {
        Assert.Equal("zero", NumberWords.Cardinal(0));
        Assert.Equal("twenty-one", NumberWords.Cardinal(21));
        Assert.Equal("one hundred five", NumberWords.Cardinal(105));
        Assert.Equal("first", NumberWords.Ordinal(1));
        Assert.Equal("ninth", NumberWords.Ordinal(9));
        Assert.Equal("twelfth", NumberWords.Ordinal(12));
        Assert.Equal("twentieth", NumberWords.Ordinal(20));
        Assert.Equal("twenty-third", NumberWords.Ordinal(23));
        Assert.Null(NumberWords.Ordinal(1000));
    }
}

/// formats/pronunciation.json: what voices get wrong, said the way an engineer says it.
public class PronunciationTests
{
    private readonly SpokenTextNormalizer n = new();

    /// "read" is said "reed" unless its neighbours make it past tense: the voices say it "red" as written.
    [Theory]
    [InlineData("Add a read replica.", "Add a reed replica.")]
    [InlineData("It handles 10k reads per second.", "It handles 10 thousand reeds per second.")]
    [InlineData("The read path is cheap.", "The reed path is cheap.")]
    [InlineData("Keep it read-heavy.", "Keep it reed-heavy.")]
    [InlineData("We read the row once.", "We reed the row once.")]
    [InlineData("Read the log first.", "Reed the log first.")]
    [InlineData("Clients can only read from replicas.", "Clients can only reed from replicas.")]
    [InlineData("The row was read twice.", "The row was read twice.")]
    [InlineData("It's already read.", "It's already read.")]
    [InlineData("Every row we've read is cached.", "Every row we've read is cached.")]
    [InlineData("The rows read by the worker are cached.", "The rows read by the worker are cached.")]
    [InlineData("I read your answer.", "I read your answer.")]
    [InlineData("Then read the next value.", "Then reed the next value.")]
    [InlineData("Count the letters and read them back.", "Count the letters and reed them back.")]
    [InlineData("What does a page read?", "What does a page reed?")]
    [InlineData("Keep the prefix read so far.", "Keep the prefix read so far.")]
    [InlineData("The value it read earlier is stale.", "The value it read earlier is stale.")]
    public void Read(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("Store the user ID.", "Store the user eye dee.")]
    [InlineData("Keyed by the request id.", "Keyed by the request eye dee.")]
    [InlineData("All the IDs are unique.", "All the eye dees are unique.")]
    [InlineData("user_id", "user eye dee")]
    [InlineData("requestId", "request eye dee")]
    [InlineData("An API call costs 5 ms.", "An API call costs 5 milliseconds.")]
    [InlineData("Call the api.", "Call the API.")]
    [InlineData("Use a NoSQL store.", "Use a no sequel store.")]
    [InlineData("Write the SQL query and send JSON.", "Write the sequel query and send Jason.")]
    [InlineData("Sign in with OAuth over gRPC.", "Sign in with oh auth over gee R P C.")]
    [InlineData("Run it on k8s.", "Run it on kubernetes.")]
    [InlineData("Take the XOR of both.", "Take the ex or of both.")]
    [InlineData("It needs ACID transactions.", "It needs acid transactions.")]
    [InlineData("Store it in the DB.", "Store it in the database.")]
    [InlineData("Disk I/O is slow.", "Disk I O is slow.")]
    [InlineData("Evict with LRU and ask the LLM for a UUID.", "Evict with L R U and ask the L L M for a U-U-I-D.")]
    public void Acronyms(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    [Theory]
    [InlineData("We serve 10k QPS.", "We serve 10 thousand QPS.")]
    [InlineData("It peaks at 2.4K writes/s.", "It peaks at 2.4 thousand writes per second.")]
    [InlineData("That's 200M users.", "That's 200 million users.")]
    [InlineData("It is 2x faster.", "It is 2 times faster.")]
    [InlineData("It takes 300ms, or 1 ms warm.", "It takes 300 milliseconds, or 1 millisecond warm.")]
    [InlineData("A 30s TTL.", "A 30 seconds TTL.")]
    [InlineData("Each takes 3µs.", "Each takes 3 microseconds.")]
    [InlineData("We store 2 TB/day.", "We store 2 terabytes per day.")]
    [InlineData("A 5 GB index at 10 Gbps.", "A 5 gigabytes index at 10 gigabits per second.")]
    [InlineData("It serves 50k req/s.", "It serves 50 thousand requests per second.")]
    public void NumbersWithUnits(string input, string expected) => Assert.Equal(expected, n.Normalize(input));

    /// Left as written: nothing decides them, or they only look like a unit.
    [Theory]
    [InlineData("Watch the p99 latency.")]
    [InlineData("The lead engineer decides.")]
    [InlineData("Shift live traffic.")]
    [InlineData("Where does the data live?")]
    [InlineData("Back in the 1990s it was slow.")]
    [InlineData("There are 10s of replicas.")]
    [InlineData("Seats 2A and 2B are taken.")]
    [InlineData("A 3x3 grid.")]
    [InlineData("The IDE shows it.")]
    public void LeftAlone(string line) => Assert.Equal(line, n.Normalize(line));

    [Fact]
    public void ASingleLetterOverAUnitIsStillDivision() => Assert.Equal("Is it n over s?", n.Normalize("Is it n/s?"));

    [Fact]
    public void EveryRespellingIsAWholeWordAndChangesSomething()
    {
        var file = Pronunciation.Shared.File;
        foreach (var (written, said) in file.Words)
        {
            Assert.NotEqual(written, said);
            Assert.NotEmpty(said);
            Assert.Equal(said, Pronunciation.Shared.Respelled(said));
        }
        foreach (var h in file.Homographs) Assert.Equal(h.Word.ToLowerInvariant(), h.Word);
    }
}
