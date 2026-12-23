## Count every stretch

A stretch can look hopeless for a long time and then balance. In `[1, 1, 1, 0, 0, 0]` the counts stay uneven until the very last value. So we can't give up on a start early.

The simplest way is to try every stretch. Fix a start, then take in one value at a time, counting the 1s and the 0s. Each time the two counts are equal, compare the stretch's length with the best so far.

The picture below runs this on the second example, `[1, 1, 1, 0]`. The grid beside the list has a cell for every stretch: the row is its start, the column its end. Each step fills one cell with its two counts, and equal counts turn green.

<figure data-figure="every-stretch"></figure>

It is correct, because no stretch is skipped. But 100,000 values make about 5 billion stretches. That is O(n²) time and O(1) space, which is too slow. Every row counts again what the row above already counted.

## Remember the first place each total appeared

Only the difference between the two counts matters. So count each `1` as +1 and each `0` as −1, and keep one running total from the front of the list.

Draw that total as a line. It goes up for a 1 and down for a 0. When the line comes back to a height it had before, the ups and downs in between cancel out. So the values in between hold as many 1s as 0s.

A height may come up many times. The first time is the one to remember, because it is the furthest back and gives the longest stretch.

Keep a table from each total to the first position where it came up. It starts with total 0 at position −1, for stretches that start at the front. For each value:

1. Add +1 or −1 to the running total.
2. If the table has this total, the stretch's length is this position minus the stored one. Keep the longest.
3. If it doesn't, store the total with this position.

The picture below runs this on the first example, `[1, 1, 0, 0, 1]`. Watch the last step: the line has been at that height twice before, and the table points at the earlier time.

<figure data-figure="heights"></figure>

A running total like this is called a prefix sum. The table is a hash map.

### Why nothing is missed

A balanced stretch goes up as often as it goes down. So the total at its end equals the total just before its start. When we reach that end, the table already has that total, at its first position. That gives the longest balanced stretch with this end. The best over all ends is the answer.

### Two slips to avoid

Storing the latest position of a total loses the longest stretch. The picture below shows it on `[1, 0, 1, 0]`, where the answer is 4.

<figure data-figure="latest-trap"></figure>

The other slip is leaving out total 0 at position −1. On `[1, 0]` the total is 0 at the end, but the table has no 0, so the code returns 0. The answer is 2.

### Cost

Each value costs one lookup and at most one new entry, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different totals, when every value is the same, so it is O(n) space.
