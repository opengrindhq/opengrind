## Compare every window

A pattern can sit anywhere in the word, so one look at the front of the word isn't enough.

No pattern's answer depends on another's. So we can take them one at a time and ask where this one could start.

Suppose the pattern has `m` letters. A window is a piece of the word with `m` letters. We try each start in turn and compare the window there with the pattern. If they are equal, we add one to the count and stop looking for that pattern.

The window has to fit, so the last start is the word's length minus `m`. A pattern longer than the word has no start at all. The loop never runs, and the pattern adds nothing.

The picture below runs this on the first example. Watch each row. It ends at a green window, or with every window crossed out.

<figure data-figure="all-windows"></figure>

### Why nothing is missed

If a pattern is in the word, its letters fill one window of `m` letters. Every such window is in the row. So we reach it, unless an earlier one was already equal. And we count only after a whole window is equal, so nothing is counted wrongly.

Two slips break this:

- Stopping one start early misses a pattern at the very end, such as `ello` in `hello`.
- Going on after a match can add two for one pattern. `go` is in `gogo` twice.

### Cost

Call the number of patterns P, the word's length W and the longest pattern's length L. Each pattern has at most W windows, and comparing one reads at most L letters. That is O(P · W · L) time.

At the limits it is at most about 255,000 letter comparisons, which is quick. The code copies out one window at a time, so it uses O(L) extra space.

## One question per pattern

The inner loop answers one question: is this pattern anywhere in the word? Whether a pattern counts depends on nothing else. Most languages have that question built in, such as `p in word` in Python. So we ask it once for each pattern and count the yes answers.

The picture below runs it on the second example, where one pattern is listed twice.

<figure data-figure="each-pattern"></figure>

It is correct for the same reason as before. The built-in check says yes exactly when some window equals the pattern.

### Looking only at the front

Asking whether the word starts with the pattern is a different question. The picture below asks it with the word `abcd`.

<figure data-figure="front-only"></figure>

It tries start 0 and no other, so it misses `bc` and `cd`.

### Skipping repeats

It is tempting to put the patterns in a set first. The picture below does the same job, by skipping any pattern it has already seen.

<figure data-figure="skip-repeats"></figure>

The question counts the patterns in the list, not the different ones. A repeat has to add its own one.

### Cost

The built-in check may still compare every window, so the bound is the same: O(P · W · L) time. What we save is code, and the two slips above. It keeps only the count, which is O(1) extra space.

A much longer word would need more than this. Then one pass that follows all the patterns together, with the Aho-Corasick algorithm, avoids reading the word again for each pattern.
