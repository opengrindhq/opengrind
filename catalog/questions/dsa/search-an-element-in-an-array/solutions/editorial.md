## Scan the whole array for each query

A query's value could be in any cell, or in none. To answer 0, you have to be sure about every cell.

The simplest way is to go through the array from the front. Stop at a match and answer 1. If the array ends first, answer 0. The picture below does this for the three queries of the first example.

<figure data-figure="scan"></figure>

Every cell is looked at until a match, so the answers are right. It would even work on an unsorted array.

But each miss rules out only one cell. With `N` values and `Q` queries, that is O(N * Q) time. At the limits it is up to 100,000 looks for each of 10,000 queries: a billion looks. The extra space is O(1), not counting the answers.

## Look at the middle, rule out a side

The scan never uses the fact that the array is sorted. In a sorted array, one look can tell you about cells you haven't looked at.

Take query 7. The picture below draws each value at its height, with a teal line at 7. Watch what one look at the middle settles.

<figure data-figure="one-look"></figure>

A middle that is too big works the other way. Everything after it is at least as big, so that side goes too.

So look at the middle, cross out one side, and repeat on what is left. This is called binary search. Two positions, `lo` and `hi`, mark the first and last cells that could still hold the query. Each query starts again with the whole array.

Step through the same three queries below. Compare the crosses with the scan's: many now fall on cells nobody looked at.

<figure data-figure="middle-first"></figure>

Six looks replace the scan's twelve. On a long array the gap is far wider.

### Why it's correct

A cell is crossed out only when its value is known to be too small or too big. So the query's value, if it is there, is always between `lo` and `hi`. When `lo` passes `hi`, no cell is left, and 0 is certain.

Equal values cause no trouble. We only need to know that the value is there, so any copy will do.

### Traps

**Starting one cell short.** `hi` must start at the last position, `N - 1`. The picture below starts it one cell earlier, on the test `last-element-query`.

<figure data-figure="one-short"></figure>

**Keeping the middle.** After a miss, move to `mid + 1` or `mid - 1`, never to `mid` itself. On `gap-miss`, the array is `[1, 5]` and the query is 3. The middle is the first cell, so `lo = mid` changes nothing and the loop never ends.

**Trusting the two ends.** On the same test, 3 lies between the smallest and largest values. It is still not in the array.

### Cost

Each look leaves at most half of the cells. So 100,000 cells are down to none after at most 17 looks. That is O(log N) for one query and O(Q log N) for all of them. At the limits it is at most 170,000 looks, not a billion.

We keep only a few positions, so the extra space is O(1), not counting the answers.
