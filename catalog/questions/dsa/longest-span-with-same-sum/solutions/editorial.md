## Sum every span

A span can look hopeless for a while and then balance. One array may pull ahead early, and the other may catch up at the very last position. So we can't give up on a start early.

The simplest way is to try every span. Fix a start, then take in one position at a time, adding to one sum for each array. Each time the two sums are equal, compare the span's length with the best so far.

The picture below runs this on the fourth example. The grid has a cell for every span: the row is its start, the column its end. Each step fills one cell with its two sums, and equal sums turn green.

<figure data-figure="every-span"></figure>

It is correct, because no span is skipped. But 100,000 positions make about 5 billion spans. That is O(n²) time and O(1) space, which is too slow. Every row adds up again values that the first row already added.

## Remember the first place each total appeared

We don't need both sums. We only need the difference between them. So at each position work out the gain, `a1[k] - a2[k]`, which is 1, 0 or −1. A span is balanced when its gains add up to zero.

Now keep one running total of the gains, from the front of the arrays. Draw it as a line. When the line comes back to a height it had before, the gains in between cancel out. So the positions in between are a balanced span.

A height may come up many times. The first time is the one to remember, because it is the furthest back and gives the longest span.

Keep a table from each total to the first position where it came up. It starts with total 0 at position −1, for spans that start at the front. For each position:

1. Add its gain to the running total.
2. If the table has this total, the span's length is this position minus the stored one. Keep the longest.
3. If it doesn't, store the total with this position.

The picture below runs this on the first example. Watch position 3: the line has been at that height twice before, and the table points at the earlier time.

<figure data-figure="heights"></figure>

A running total like this is called a prefix sum. The table is a hash map.

### Why nothing is missed

The gains of a balanced span add up to zero. So the total at its end equals the total just before its start. When we reach that end, the table already has that total, at its first position. That gives the longest balanced span with this end. The best over all ends is the answer.

### Three slips to avoid

Storing the latest position of a total loses the longest span. The picture below shows it on the fourth example, where the answer is 4.

<figure data-figure="latest-trap"></figure>

The second slip is leaving out total 0 at position −1. Take `a1 = [1, 0]` and `a2 = [0, 1]`. The total ends at 0, but the table has no 0, so the code returns 0. The answer is 2.

The third is skipping positions where the two values are equal. Their gain is 0, but they still make a span longer. With four zeros in each array, that code returns 0 instead of 4.

### Cost

Each position costs one lookup and at most one new entry, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different totals, when `a1` holds 1 and `a2` holds 0 at every position, or the reverse. So it is O(n) space.
