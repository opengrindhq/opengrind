## Check every group

A long word looks tempting, but it may block two shorter words that are longer together. We can't tell which words to take by looking at one of them.

So try every group. Each word is either in or out, so `n` words make 2ⁿ groups. Join each group and collect its different letters. If there are as many different letters as letters, nothing repeats, and the length is a candidate.

The picture below does this for `["abc", "ad", "be"]`. Watch the boxes that hold both `abc` and `ad`.

<figure data-figure="every-group"></figure>

This is correct, because no group is skipped. With 16 words there are 65,536 groups. Each may hold every letter of the list, `L` in all, so the time is O(2ⁿ · L). The joined text takes O(L) space.

The waste is easy to see. `abc` and `ad` share an `a`, and we still joined all three words to find out that a letter repeats.

## Search with letter flags

A repeated letter never goes away when more words are added. So once two words clash, every group that holds both can be thrown out at once.

### Drop the words that can't be used

The same is true inside one word. `ee` repeats a letter by itself, so no group can use it. Drop such words first.

To spot a repeat, give each letter a flag, up or down. A letter that finds its own flag up is a repeat. The flags fit in one whole number, one bit for each letter, which is called a bitmask. The picture below reads the fourth example.

<figure data-figure="letter-flags"></figure>

### Cut on a clash

Now build groups one word at a time, always adding a word from later in the list. Keep the flags of the letters taken in `used`. Before adding a word, compute `used & bits`: the flags that are up in both. If any is up, pass over the word.

The picture below runs this on the words that were kept. Watch the crosses. The box with all three words is ruled out without being joined.

<figure data-figure="cut-search"></figure>

Building a choice step by step, and backing out to try the next one, is called backtracking.

### Why nothing is missed

Every group has one path from the top, adding its words in list order. A path is cut only when two of its words share a letter, and no group below that point can be good. So every good group is reached and measured.

Both checks matter:

- Taking each word that fits, in list order, returns 3 on `["abc", "ad", "be"]`. It never tries leaving out `abc`. The answer is 4.
- Without the check inside a word, `["aa", "bb"]` returns 4. Both words repeat a letter, so the answer is 0.

### Cost

If no words clash, nothing is cut, so the worst case is still O(2ⁿ) groups. Trying a word is now one `&` and one addition, however long the text is. The first pass reads each letter at most once. The flags, the kept words and the calls in progress take O(n) space.
