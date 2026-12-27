## Count inside each query's range

A range can be 100,000 cells long, and there can be 100,000 queries. The hard part is to count a value without reading the whole range each time.

The simplest way does read it. Walk from `left` to `right` and add one for every cell that holds `value`. The picture below runs the third example, one call per step. Watch the grid fill with every index the scan had to read.

<figure data-figure="scan"></figure>

It is correct, because no cell in the range is skipped. But one query over 100,000 cells costs 100,000 reads, even when the value is not there at all. Over 100,000 such queries that is 10 billion reads. A query takes O(n) time. The object keeps the array, so the space is O(n).

## Positions per value, then two binary searches

Most of those reads land on other values. So for each value, keep only the positions where it appears. A hash map leads from each value to its own list.

We fill the lists in one pass, before any query. The picture below builds them for the same array. Watch where each new position goes.

<figure data-figure="collect"></figure>

The pass moves left to right, so every list comes out in increasing order. That order is what makes a query quick: the positions inside a range sit side by side in the list. Some may come before them, and some after.

So we don't have to count the inside directly. Count the positions up to `right`, then take away the ones before `left`. The picture below does this for each query, on the lists alone.

<figure data-figure="subtract"></figure>

Both counts ask the same thing: how many positions are below some limit? For the ones before the range, the limit is `left`. For the ones up to `right`, it is `right + 1`.

Because the list is sorted, one look at its middle position settles a whole side. If the middle is below the limit, so is everything to its left. If not, nothing to its right is below it either. Halving a sorted list like this is called binary search.

The picture below runs both searches. Watch the blank cells shrink. When none is left, the blue cells that aren't crossed out are the answer.

<figure data-figure="halve"></figure>

### Why it is correct

In the code, every position before `lo` is below the limit, and every position from `hi` on is not. Each look moves one of them and keeps both facts true. When they meet, `lo` is the number of positions below the limit.

A position inside the range is at most `right` and not before `left`. The subtraction keeps exactly those.

The ends are where near-misses break. Use `right` as the second limit instead of `right + 1`, and a position exactly at `right` is lost. On the test `trap-right-end`, the array is 5, 5 and the query covers both. That version returns 1, but the answer is 2.

A value that isn't in the array has no list. Treat it as an empty one, and both counts are 0.

Most languages have this search built in. Python's `bisect_left` and C++'s `lower_bound` find the same place as `count_below`.

### Cost

Building looks at each cell once, so it takes O(n) time. Every position is in exactly one list, so the lists take O(n) space together.

Each look halves the positions left, so a query takes O(log n) time. Even if one value fills all 100,000 cells, that is at most 17 looks for each search.
