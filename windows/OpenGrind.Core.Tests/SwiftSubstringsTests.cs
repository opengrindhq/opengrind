namespace OpenGrind.Core.Tests;

/// `SwiftSubstrings` (Platform/SwiftSubstrings.cs) against Foundation's `enumerateSubstrings` with `.bySentences` and `.byWords`:
/// each case is what that call returned for the text on a Mac (UTF-16 ranges "start-end"), made by running it, not by hand. What it doesn't match is Chinese, Japanese and Thai, which Apple cuts with a dictionary.
public class SwiftSubstringsTests
{
    [Theory]
    [InlineData("Can k be zero? I think it can.", "0-15,15-30", "0-3,4-5,6-8,9-13,15-16,17-22,23-25,26-29")]
    [InlineData("I'll keep a set of what I've seen.", "0-34", "0-4,5-9,10-11,12-15,16-18,19-23,24-28,29-33")]
    [InlineData("Sentence 1 of mine. And another one, number 1.", "0-20,20-46", "0-8,9-10,11-13,14-18,20-23,24-31,32-35,37-43,44-45")]
    [InlineData("Dr. Smith went to the U.S. yesterday. He liked it.", "0-4,4-38,38-50", "0-2,4-9,10-14,15-17,18-21,22-25,27-36,38-40,41-46,47-49")]
    [InlineData("The value is 3.5 and then 4.25. Next, we sort it.", "0-32,32-49", "0-3,4-9,10-12,13-16,17-20,21-25,26-30,32-36,38-40,41-45,46-48")]
    [InlineData("e.g. a list, i.e. an array. Then done.", "0-28,28-38", "0-3,5-6,7-11,13-16,18-20,21-26,28-32,33-37")]
    [InlineData("Wait... what? No way! Really?!  Yes.", "0-14,14-22,22-32,32-36", "0-4,8-12,14-16,17-20,22-28,32-35")]
    [InlineData("He said \"hello there.\" Then he left.", "0-23,23-36", "0-2,3-7,9-14,15-20,23-27,28-30,31-35")]
    [InlineData("He said \"hello there!\" and left. Okay.", "0-23,23-33,33-38", "0-2,3-7,9-14,15-20,23-26,27-31,33-37")]
    [InlineData("First line\nSecond line\n\nThird paragraph here.", "0-11,11-23,23-24,24-45", "0-5,6-10,11-17,18-22,24-29,30-39,40-44")]
    [InlineData("I use node.next and then x.y.z to walk. Fine.", "0-40,40-45", "0-1,2-5,6-15,16-19,20-24,25-30,31-33,34-38,40-44")]
    [InlineData("so I loop over nums, and for each x I check x - k. Then I add x. That's it", "0-51,51-65,65-74", "0-2,3-4,5-9,10-14,15-19,21-24,25-28,29-33,34-35,36-37,38-43,44-45,48-49,51-55,56-57,58-61,62-63,65-71,72-74")]
    [InlineData("It costs $3.50. That's cheap. Is it 5 p.m. now? I think so.", "0-16,16-30,30-48,48-59", "0-2,3-8,10-14,16-22,23-28,30-32,33-35,36-37,38-41,43-46,48-49,50-55,56-58")]
    [InlineData("Okay. So the idea is, um, hash it. And then, uh, look it up.", "0-6,6-35,35-60", "0-4,6-8,9-12,13-17,18-20,22-24,26-30,31-33,35-38,39-43,45-47,49-53,54-56,57-59")]
    [InlineData("(This is aside.) Then the main point. [Another one.] End.", "0-17,17-38,38-53,53-57", "1-5,6-8,9-14,17-21,22-25,26-30,31-36,39-46,47-50,53-56")]
    [InlineData("Step 1. Do this. Step 2. Do that.", "0-8,8-17,17-25,25-33", "0-4,5-6,8-10,11-15,17-21,22-23,25-27,28-32")]
    [InlineData("It runs in O(n). Then O(n log n). Then more.", "0-17,17-34,34-44", "0-2,3-7,8-10,11-12,13-14,17-21,22-23,24-25,26-29,30-31,34-38,39-43")]
    [InlineData("a. b. c. d", "0-10", "0-1,3-4,6-7,9-10")]
    [InlineData("Hello?  \n  World.", "0-9,9-17", "0-5,11-16")]
    [InlineData("OK.So no space.Then more", "0-24", "0-5,6-8,9-19,20-24")]
    [InlineData("I don't know... maybe? Let me think.  Yes \u2014 a set!", "0-23,23-38,38-50", "0-1,2-7,8-12,16-21,23-26,27-29,30-35,38-41,44-45,46-49")]
    [InlineData("the end. and lowercase start. Then Upper.", "0-30,30-41", "0-3,4-7,9-12,13-22,23-28,30-34,35-40")]
    [InlineData("1. First 2. Second. 3. Third.", "0-3,3-12,12-20,20-23,23-29", "0-1,3-8,9-10,12-18,20-21,23-28")]
    [InlineData("Mr. Jones and Mrs. Smith. Ms. Lee too.", "0-4,4-19,19-26,26-30,30-38", "0-2,4-9,10-13,14-17,19-24,26-28,30-33,34-37")]
    [InlineData("word1 word2 snake_case don't 1.5 3,000 state-of-the-art node.next a:b e-mail x_1 can't.stop", "0-91", "0-5,6-11,12-22,23-28,29-32,33-38,39-44,45-47,48-51,52-55,56-65,66-67,68-69,70-71,72-76,77-80,81-91")]
    [InlineData("Hello, world! This is 25% done; 10:30 sharp.", "0-14,14-44", "0-5,7-12,14-18,19-21,22-24,26-30,32-34,35-37,38-43")]
    [InlineData("see example.com for more. Thanks a lot", "0-26,26-38", "0-3,4-15,16-19,20-24,26-32,33-34,35-38")]
    [InlineData("what? yes. really! no", "0-6,6-19,19-21", "0-4,6-9,11-17,19-21")]
    [InlineData("It was good... but then it wasn't. OK.", "0-35,35-38", "0-2,3-6,7-11,15-18,19-23,24-26,27-33,35-37")]
    [InlineData("Version v1.2.3 is out. 2.5x faster.", "0-23,23-35", "0-7,8-14,15-17,18-21,23-27,28-34")]
    [InlineData("Line one\tTabbed. Next one\r\nCRLF line. Last", "0-17,17-27,27-38,38-42", "0-4,5-8,9-15,17-21,22-25,27-31,32-36,38-42")]
    [InlineData("Nice \uD83D\uDE00 job. Great \uD83D\uDC4D\uD83C\uDFFD work! Bye", "0-13,13-30,30-33", "0-4,8-11,13-18,24-28,30-33")]
    [InlineData("He said, \"Stop.\" She said \"Go.\" They went.", "0-17,17-32,32-42", "0-2,3-7,10-14,17-20,21-25,27-29,32-36,37-41")]
    [InlineData("e.g. this. Or i.e. that. Fine", "0-11,11-25,25-29", "0-3,5-9,11-13,14-17,19-23,25-29")]
    [InlineData("Is x < y? Then x. Else y.", "0-10,10-18,18-25", "0-2,3-4,7-8,10-14,15-16,18-22,23-24")]
    [InlineData("ok so first I sort. then I two-pointer. and so on.", "0-50", "0-2,3-5,6-11,12-13,14-18,20-24,25-26,27-30,31-38,40-43,44-46,47-49")]
    [InlineData("A. B. C. Then D", "0-3,3-6,6-9,9-15", "0-1,3-4,6-7,9-13,14-15")]
    [InlineData("I think; um, maybe: a set. Right?", "0-27,27-33", "0-1,2-7,9-11,13-18,20-21,22-25,27-32")]
    [InlineData("O(n) time, O(1) space. I'd say that's optimal! Agreed?", "0-23,23-47,47-54", "0-1,2-3,5-9,11-12,13-14,16-21,23-26,27-30,31-37,38-45,47-53")]
    [InlineData("  leading spaces. trailing spaces   ", "0-36", "2-9,10-16,18-26,27-33")]
    [InlineData("\u00DCn\u00EFc\u00F6d\u00E9 w\u00F6rds, na\u00EFve caf\u00E9. D\u00E9j\u00E0 vu!", "0-27,27-35", "0-7,8-13,15-20,21-25,27-31,32-34")]
    [InlineData("hello_world foo__bar 12_34 a1b2 3a", "0-34", "0-11,12-20,21-26,27-31,32-34")]
    [InlineData("'quoted' and \"double\" it's rock'n'roll 5'6\"", "0-43", "1-7,9-12,14-20,22-26,27-38,39-42")]
    [InlineData("x.y x. y a.b.c 1.2.3 1,2,3 1;2", "0-30", "0-3,4-5,7-8,9-14,15-20,21-26,27-30")]
    public void MatchesFoundation(string text, string sentences, string words)
    {
        static string Show(List<(int Start, int End)> ranges) => string.Join(",", ranges.Select(r => $"{r.Start}-{r.End}"));
        Assert.Equal(sentences, Show(SwiftSubstrings.Sentences(text, 0, text.Length)));
        Assert.Equal(words, Show(SwiftSubstrings.Words(text, 0, text.Length)));
    }

    [Fact]
    public void HanAndHiraganaAreAWordEach()
    {
        // Apple's dictionary joins "今日" and "です"; without one each character is a word, so a long unspaced line still cuts.
        var words = SwiftSubstrings.Words("今日は", 0, 3);
        Assert.Equal(3, words.Count);
    }
}
