## Pick the weakest row k times

The answer is a list of rows, but the grid only gives us cells. We need each row's count of guards, and then an exact order, even when counts tie.

The plainest plan makes `k` rounds. Each round counts the guards in every row not picked yet and picks the row with the fewest. We go through the rows in index order and change our mind only for a smaller count. So on a tie the lower index wins.

The picture below runs the fourth example. Watch the blue: it is all counted in that round.

<figure data-figure="pick-each-round"></figure>

This is correct, but it counts the same rows again and again. Each of the `k` rounds can read the whole grid, so it takes O(k·m·n) time. The list of rows left takes O(m) space.

## Count every row, then sort

A row's count never changes, so we can count each row once and keep the result.

The ranking has two rules: fewer guards first, then the lower index. One key can hold both. Make a pair for each row, with its count first and its index second. Pairs are compared by their first part, and by the second only when the first parts tie.

<figure data-figure="count-and-rank"></figure>

Sorting the pairs puts the rows in exactly the order the question asks for. No two pairs are equal, because every index is different. So the order never depends on how the sort treats ties.

Turning the tie rule around is an easy mistake. On `tie-far-apart`, rows 0, 2 and 4 all have one guard. They must come out in that order.

Counting reads every cell once, which is O(m·n) time. The sort adds O(m log m). The pairs take O(m) space.

## Binary search each row, then sort

Counting still reads every cell, yet we know something about each row. Its 1s come first. So its count is the position where they stop.

Read a cell in the middle of a row. If it is 1, every cell to its left is 1 too. If it is 0, every cell to its right is 0 too. Either way, one read settles a whole side.

So keep a range of cells that are still open, and always read the middle one. Each read leaves at most half of them open. This is a binary search for the first 0.

In the picture below, blue cells were read. Crossed cells were settled without a read.

<figure data-figure="halve-each-row"></figure>

Three reads are enough for any row of 7 cells. The search looks at 12 of the 28 cells and finds the same four counts. The ranking is the same sort as before.

### Why the count is right

Every cell before `lo` is known to be 1, and every cell from `hi` on is known to be 0. Each read keeps both facts true. When `lo` and `hi` meet, no cell is left between them, so `lo` is the number of 1s.

A full row has no 0 to find. Its count is `n`, so the search must start with `hi = n`, not `n - 1`. With `n - 1`, the full row in `full-row-trap` counts 3 guards instead of 4. It then ties with the row below it and wrongly takes its place.

### Cost

Each row takes about log n reads, so the counts take O(m log n) time. The sort adds O(m log m). The counts and the row order take O(m) space.

On the largest grid here, 100 by 100, a row needs at most 7 reads instead of 100. Both of the last two methods are fast at that size. The search matters when the rows are much longer.
