## Compare each column with its sorted copy

The words arrive as rows, but the rule is about columns. No word on its own can tell you anything. So take the grid one column at a time. Deleting one column never changes another, so each gets its own answer.

The plainest test uses the rule as it stands. Collect the column's letters, sort a copy, and compare the two. If they match, the column was in order already, so it stays. If any letter had to move, delete the column.

The picture below does this for `bca`, `aab` and `cdd`. Watch for the orange letters.

<figure data-figure="sorted-copies"></figure>

This is correct, but sorting is more work than the question asks for. We only need to know whether a column is in order, not what it would look like if it were.

Sorting n letters takes about n log n steps. With m columns the time is O(m × n log n). The copy of one column takes O(n) space.

## Scan each column once

Say a letter drops when it comes before the letter above it. One drop settles a column. Those two letters stay the wrong way round, whatever comes below them.

So walk down the column and compare each letter with the one above. At the first drop, count the column and move on to the next. If you reach the bottom without a drop, the column stays.

Watch the crossed letters in the picture below. They are never read.

<figure data-figure="first-drop"></figure>

### Why it is correct

If the walk finds a drop, the column is out of order by definition. If it finds none, each letter is at least as late as the one above. That one is at least as late as the letter above it, and so on to the top. So no letter further up can be later either.

With one word there is nothing above any letter. No column can drop, and the answer is 0.

### Reading only the ends is not enough

It is tempting to compare just the top letter with the bottom one. The picture below runs that on the same words.

<figure data-figure="ends-only"></figure>

A column can drop in the middle and still end on a later letter than it began with. The smallest case is `a`, `c`, `b`. The ends look fine, but `b` drops after `c`.

### Equal letters are in order

The other near miss is one character of code: `<=` in place of `<`. The picture below runs it on `ab`, `ac` and `bc`, where the answer is 0.

<figure data-figure="equal-letters"></figure>

A repeated letter doesn't come before the one above it. So it is not a drop, and the column stays.

### Cost

Each letter below the top is compared with the one above at most once, so the time is O(m × n). At these limits that is at most 100,000 letters. A grid with no drops needs all of them, so stopping early helps only when there are drops. What we always save is the sort.

The walk keeps a count, two positions and two letters, so the extra space is O(1).
