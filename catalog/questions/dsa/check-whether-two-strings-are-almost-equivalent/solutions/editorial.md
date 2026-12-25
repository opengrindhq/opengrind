## Count up for word1, down for word2

The rule is about letters, but the words arrive as positions. The same letter can sit anywhere in either word, so comparing the words side by side doesn't answer the question.

The direct way asks about one letter at a time. Count the `a`s in `word1`, count the `a`s in `word2`, and compare. Then do the same for `b`, and so on to `z`. This is correct, but it reads both words 26 times. Two words of 100 letters take 5,200 reads.

One pass over each word can serve all 26 letters at once. We never need the two numbers for a letter, only the **gap** between them. So keep one count for each letter, and let the two words pull it in opposite directions:

1. Start 26 counts at zero.
2. For each letter of `word1`, add one to its count.
3. For each letter of `word2`, take one away.
4. Return true if every count is at most 3 away from zero.

The picture below runs this on `xxyz` and `zzzz`. Watch the count of `z`: up by one, then down four times.

<figure data-figure="tally"></figure>

### Why it is correct

When both words are read, a count is the letter's copies in `word1` minus its copies in `word2`. Its distance from zero is the gap, and its sign says which word has more. Every letter has a count, so no gap is missed.

Check only at the end. After `word1` alone a count may be far past 3, and `word2` can still bring it back.

### The trap: a letter that only word2 has

It is tempting to compare only the letters `word1` uses. The next picture tries that on `abcd` and `eeee`.

<figure data-figure="word1-only"></figure>

Each letter it looks at has a gap of 1, so the shortcut says true. It never asks about `e`. With a count for all 26 letters, `e` can't hide:

<figure data-figure="other-letter"></figure>

The count of `e` ends below zero, at -4. So the check must measure the distance from zero, in either direction. Testing only `count <= 3` would let -4 through.

### The trap: exactly three

"At most three" includes three. A check that asks for less than three gets `aaa` and `bbb` wrong:

<figure data-figure="strict"></figure>

### Cost

Each letter of each word is read once, and then 26 counts are checked. For words of n letters the time is O(n). The direct way is O(n) too, since 26 never grows, but it does about 26 times the reading. The list always has 26 counts, so the extra space is O(1). Keeping a count for each kind of item is called frequency counting.
