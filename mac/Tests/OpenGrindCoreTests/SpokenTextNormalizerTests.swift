import Testing
@testable import OpenGrindCore

@Suite struct SpokenTextNormalizerTests {
    let n = SpokenTextNormalizer()

    /// Every example of how numbers and code are spoken.
    @Test(arguments: [
        ("O(n log n)", "O of n log n"),
        ("n^2", "n squared"),
        ("arr[i]", "arr of i"),
        ("i++", "i plus plus"),
        ("a != b", "a not equal to b"),
        ("a -> b", "a arrow b"),
        ("nums[i] + nums[j]", "nums of i plus nums of j"),
        ("10^9", "ten to the ninth"),
        ("1e9+7", "ten to the ninth plus seven"),
        ("max_profit", "max profit"),
        ("maxProfit", "max profit"),
    ])
    func behaviourSpecExamples(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("That's O(n).", "That's O of n."),
        ("It's O(1) space.", "It's O of 1 space."),
        ("O(n^2) is too slow.", "O of n squared is too slow."),
        ("O(n*m) overall", "O of n times m overall"),
        ("O(V + E)", "O of V plus E"),
        ("O(log n)", "O of log n"),
        ("O(n log(n))", "O of n log n"),
        ("O(2^n)", "O of two to the n"),
        ("O(n!)", "O of n factorial"),
        ("Θ(n)", "theta of n"),
        ("O(n/k)", "O of n over k"),
    ])
    func complexity(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("10^5", "ten to the fifth"),
        ("10^18", "ten to the eighteenth"),
        ("2^10", "two to the tenth"),
        ("n^3", "n cubed"),
        ("n^k", "n to the k"),
        ("2**31", "two to the thirty-first"),
        ("10^9 + 7", "ten to the ninth plus seven"),
        ("1e-6", "ten to the minus six"),
        ("2.5e5", "2.5 times ten to the fifth"),
        ("x²", "x squared"),
    ])
    func powersAndScientificNotation(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("arr[i+1]", "arr of i plus 1"),
        ("dp[i-1]", "dp of i minus 1"),
        ("grid[r][c]", "grid of r, c"),
        ("dp[i][j-1]", "dp of i, j minus 1"),
        ("nums[n-1]", "nums of n minus 1"),
        ("a[b[i]]", "a of b of i"),
        ("int[]", "int array"),
    ])
    func indexing(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("len(nums)", "length of nums"),
        ("max(a, b)", "max of a and b"),
        ("sqrt(n)", "square root of n"),
        ("log(n)", "log n"),
        ("abs(x - y)", "absolute value of x minus y"),
        ("helper(a, b, c)", "helper of a, b, and c"),
        ("reset()", "reset"),
        ("Check the item(s) first.", "Check the items first."),
    ])
    func calls(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("i--", "i minus minus"),
        ("if x == y", "if x equals y"),
        ("x <= y", "x less than or equal to y"),
        ("x >= y", "x greater than or equal to y"),
        ("a && b", "a and b"),
        ("a || b", "a or b"),
        ("count += 1", "count plus equals 1"),
        ("total -= x", "total minus equals x"),
        ("x = 5", "x equals 5"),
        ("x < y", "x less than y"),
        ("i % 2", "i mod 2"),
        ("50% of the time", "50 percent of the time"),
        ("n/2", "n over 2"),
        ("n - 1", "n minus 1"),
        ("mid-1", "mid minus 1"),
        ("x ≤ y", "x less than or equal to y"),
        ("a ≠ b", "a not equal to b"),
        ("x << 1", "x shift left 1"),
        ("C++ or C#", "C plus plus or C sharp"),
        ("return -1", "return minus 1"),
        ("the # of pairs", "the number of pairs"),
    ])
    func operators(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("two_sum", "two sum"),
        ("MAX_N", "MAX N"),
        ("isValidBST", "is valid BST"),
        ("TreeNode", "tree node"),
        ("LRUCache", "L R U cache"),
        ("node.next", "node dot next"),
        ("node.next.val", "node dot next dot val"),
        ("has_pair_with_gap(nums, k)", "has pair with gap of nums and k"),
    ])
    func identifiers(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    /// Ordinary speech must come through untouched.
    @Test(arguments: [
        "Okay. What happens if the list is empty?",
        "Can you walk me through the first example?",
        "We're about out of time. Any questions for me?",
        "Use a two-pointer idea, e.g. one at each end.",
        "That's a well-known trick, i.e. the usual one.",
        "Take your time. What are you thinking?",
        "It's a 1-indexed list.",
        "Is the k-th element unique?",
        "The iPhone and JavaScript and GitHub stay as they are.",
        "Are the URLs unique?",
        "Version 2.5 is fine.",
    ])
    func proseIsUntouched(line: String) {
        #expect(n.normalize(line) == line)
    }

    /// No voice says "Hmm" as a thinking sound (docs/mac/modules/audio.md), so it isn't said.
    @Test(arguments: [
        ("Hmm. What does the sort cost?", "What does the sort cost?"),
        ("Hmm, what does the sort cost?", "What does the sort cost?"),
        ("Hmm… let me look at that loop.", "Let me look at that loop."),
        ("Hmmm — and if the array is empty?", "And if the array is empty?"),
        ("hm, and then?", "And then?"),
        ("Okay, hmm, so the window shrinks?", "Okay, so the window shrinks?"),
        ("That's odd, hmm.", "That's odd."),
        ("So hmm what about duplicates?", "So what about duplicates?"),
        ("I see. Hmm, and the space?", "I see. And the space?"),
        ("Hmm, nums[i] is the price?", "Nums of i is the price?"),
        ("Hmm.", ""),
        ("Hmm?", ""),
        ("Hmm hmm.", ""),
    ])
    func hmmIsLeftUnsaid(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("Mm-hm. Go on.", "Okay. Go on."),
        ("Mm-hmm, and then?", "Okay, and then?"),
        ("Mhm.", "Okay."),
        ("Mm. Go on.", "Okay. Go on."),
        ("Uh-huh. Keep going.", "Okay. Keep going."),
        ("Right, mm-hm, so the window shrinks?", "Right, okay, so the window shrinks?"),
    ])
    func humsAreSaidAsOkay(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: ["Make it 5 mm wide.", "MMR is a metric.", "Mmap the file."])
    func wordsLikeHumsStay(line: String) {
        #expect(n.normalize(line) == line)
    }

    @Test(arguments: ["The HM is the heap's maximum.", "Ohm's law, hmmer and Hmmo stay."])
    func otherWordsWithHmStay(line: String) {
        #expect(n.normalize(line) == line)
    }

    @Test func rangesInProseReadAsTo() {
        #expect(n.normalize("Give it 2-3 minutes.") == "Give it 2 to 3 minutes.")
    }

    @Test func emptyLiterals() {
        #expect(n.normalize("It returns [] here.") == "It returns an empty list here.")
        #expect(n.normalize("Start with {} and fill it.") == "Start with an empty map and fill it.")
    }

    @Test func numberWords() {
        #expect(NumberWords.cardinal(0) == "zero")
        #expect(NumberWords.cardinal(21) == "twenty-one")
        #expect(NumberWords.cardinal(105) == "one hundred five")
        #expect(NumberWords.ordinal(1) == "first")
        #expect(NumberWords.ordinal(9) == "ninth")
        #expect(NumberWords.ordinal(12) == "twelfth")
        #expect(NumberWords.ordinal(20) == "twentieth")
        #expect(NumberWords.ordinal(23) == "twenty-third")
        #expect(NumberWords.ordinal(1000) == nil)
    }
}

/// formats/pronunciation.json: what voices get wrong, said the way an engineer says it.
@Suite struct PronunciationTests {
    let n = SpokenTextNormalizer()

    @Test(arguments: [
        // "read" is said "reed" unless its neighbours make it past tense: the voices say it "red" as written.
        ("Add a read replica.", "Add a reed replica."),
        ("It handles 10k reads per second.", "It handles 10 thousand reeds per second."),
        ("The read path is cheap.", "The reed path is cheap."),
        ("Keep it read-heavy.", "Keep it reed-heavy."),
        ("We read the row once.", "We reed the row once."),
        ("Read the log first.", "Reed the log first."),
        ("Clients can only read from replicas.", "Clients can only reed from replicas."),
        ("The row was read twice.", "The row was read twice."),
        ("It's already read.", "It's already read."),
        ("Every row we've read is cached.", "Every row we've read is cached."),
        ("The rows read by the worker are cached.", "The rows read by the worker are cached."),
        ("I read your answer.", "I read your answer."),
        ("Then read the next value.", "Then reed the next value."),
        ("Count the letters and read them back.", "Count the letters and reed them back."),
        ("What does a page read?", "What does a page reed?"),
        ("Keep the prefix read so far.", "Keep the prefix read so far."),
        ("The value it read earlier is stale.", "The value it read earlier is stale."),
    ])
    func read(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("Store the user ID.", "Store the user eye dee."),
        ("Keyed by the request id.", "Keyed by the request eye dee."),
        ("All the IDs are unique.", "All the eye dees are unique."),
        ("user_id", "user eye dee"),
        ("requestId", "request eye dee"),
        ("An API call costs 5 ms.", "An API call costs 5 milliseconds."),
        ("Call the api.", "Call the API."),
        ("Use a NoSQL store.", "Use a no sequel store."),
        ("Write the SQL query and send JSON.", "Write the sequel query and send Jason."),
        ("Sign in with OAuth over gRPC.", "Sign in with oh auth over gee R P C."),
        ("Run it on k8s.", "Run it on kubernetes."),
        ("Take the XOR of both.", "Take the ex or of both."),
        ("It needs ACID transactions.", "It needs acid transactions."),
        ("Store it in the DB.", "Store it in the database."),
        ("Disk I/O is slow.", "Disk I O is slow."),
        ("Evict with LRU and ask the LLM for a UUID.", "Evict with L R U and ask the L L M for a U-U-I-D."),
    ])
    func acronyms(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    @Test(arguments: [
        ("We serve 10k QPS.", "We serve 10 thousand QPS."),
        ("It peaks at 2.4K writes/s.", "It peaks at 2.4 thousand writes per second."),
        ("That's 200M users.", "That's 200 million users."),
        ("It is 2x faster.", "It is 2 times faster."),
        ("It takes 300ms, or 1 ms warm.", "It takes 300 milliseconds, or 1 millisecond warm."),
        ("A 30s TTL.", "A 30 seconds TTL."),
        ("Each takes 3µs.", "Each takes 3 microseconds."),
        ("We store 2 TB/day.", "We store 2 terabytes per day."),
        ("A 5 GB index at 10 Gbps.", "A 5 gigabytes index at 10 gigabits per second."),
        ("It serves 50k req/s.", "It serves 50 thousand requests per second."),
    ])
    func numbersWithUnits(input: String, expected: String) {
        #expect(n.normalize(input) == expected)
    }

    /// Left as written: nothing decides them, or they only look like a unit.
    @Test(arguments: [
        "Watch the p99 latency.",
        "The lead engineer decides.",
        "Shift live traffic.",
        "Where does the data live?",
        "Back in the 1990s it was slow.",
        "There are 10s of replicas.",
        "Seats 2A and 2B are taken.",
        "A 3x3 grid.",
        "The IDE shows it.",
    ])
    func leftAlone(line: String) {
        #expect(n.normalize(line) == line)
    }

    @Test func aSingleLetterOverAUnitIsStillDivision() {
        #expect(n.normalize("Is it n/s?") == "Is it n over s?")
    }

    @Test func everyRespellingIsAWholeWordAndChangesSomething() throws {
        let file = Pronunciation.shared.file
        for (written, said) in file.words.say {
            #expect(written != said, "\(written) is respelled as itself")
            #expect(!said.isEmpty)
            #expect(Pronunciation.shared.respelled(said) == said, "\(said) would be respelled again")
        }
        for h in file.homographs.list {
            #expect(h.word == h.word.lowercased())
        }
    }
}
