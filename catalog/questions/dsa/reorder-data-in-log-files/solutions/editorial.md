## Split the lines, then sort the word lines

Every log line starts with its identifier, but the identifier is the last thing that should decide the order. And only some of the lines should be sorted at all.

### Two groups, two rules

Word lines must be put in order. Number lines must stay as they came. So we first separate them.

To tell them apart, skip the identifier and look at the first character of the text. A digit means a number line. A letter means a word line. One character is enough, because a line never mixes the two kinds.

The picture below runs this on the first example. Watch the number lines: each one joins behind those that came earlier, so that group is in its final order already.

<figure data-figure="split"></figure>

### Why not sort the word lines as they are?

It is tempting to hand the word lines straight to a sort. But a sort compares strings from the left, and on the left of every line is its identifier.

<figure data-figure="whole-line"></figure>

The line `b9 red sun` goes first because `b` comes before `k` and `z`. Its text should have put it last.

### Put the text in front

The rule says text first, then identifier. So we give each word line a sort key, the value a sort compares in place of the line. The key is the pair (text, identifier). Two pairs are compared by their first parts. The second parts count only when the first parts are equal.

The picture below makes one key a step, then sorts once. Watch the two `cat hat` lines, where the texts tie.

<figure data-figure="keys"></figure>

### Why it is correct

The key holds both rules for word lines, in the order they apply. Identifiers are unique, so no two keys are equal and only one order is possible. Number lines join their group in input order, and nothing moves them after that.

Leaving the identifier out of the key is a near miss. On `["zz x", "aa x", "mm x"]` all three texts tie, and the sort has nothing left to compare. The lines can stay as they were, but the answer is `["aa x", "mm x", "zz x"]`.

The kind of a line comes from its text, never its identifier. The line `8w word` starts with a digit, and it is still a word line.

### Cost

Say there are `n` lines and the longest has `L` characters. Splitting reads each line once, which is O(n · L). The sort makes O(n log n) comparisons, and each one may read a whole line. So the total is O(n · L log n) time.

The groups, and the keys the sort compares, hold at most a few copies of every line. So the space is O(n · L). With 100 lines of 100 characters, both are tiny.
