## Copy every cell and sort

Every row and every column is in order, but the grid as a whole is not. The next value after a cell may be to its right, below it, or somewhere else entirely.

The simplest way is to forget the rows. Put every cell into one list, sort it, and read place `k`. The picture below does this on the last example.

<figure data-figure="sort-cells"></figure>

It is correct, but the list holds all `n × n` cells. That is O(n²) space, which the question rules out, and O(n² log n) time. It also sorts cells that were already in order along each row.

## Merge the rows with a heap

We don't need all the cells in order, only the first `k`. Call the first cell not yet taken in a row its front. A row is sorted, so its front is the smallest cell it has left. That means the smallest cell left in the whole grid is one of the fronts.

So keep only the fronts. A min-heap is a structure that hands back its smallest item quickly. Take the smallest front, then put the next cell of that row in its place. The k-th cell taken is the answer. The picture below runs this; watch the blue cells move right.

<figure data-figure="merge-rows"></figure>

Forgetting to put the next cell in loses the rest of the row. On `negative-grid` that mistake returns -7, but the answer is -8.

The heap never holds more than `n` cells, so space is O(n). Building it takes O(n) time and each of the `k` steps takes O(log n), so the time is O(n + k log n). But `k` can be as large as `n²`, so we may still take every cell.

## Search over the values

Instead of finding which cell is the answer, guess its value. Say the guess is 7. Count the cells that are 7 or less. The count tells us which side of the guess the answer is on.

The count is cheap, because the grid is sorted both ways. Start at the top right. If a cell is too big, so is everything below it, and the column is done for every later row. If it is small enough, so is everything to its left, and the row is counted. The picture below counts for the guess 7.

<figure data-figure="one-count"></figure>

A bigger guess never counts fewer cells. The picture below shows the count at every guess. Watch where the columns first reach the top of the orange band.

<figure data-figure="count-grows"></figure>

We want the first guess whose count reaches `k`, and we don't need all those counts to find it. Keep two values, `lo` and `hi`, with the answer always between them. Start them at the smallest cell, top left, and the largest, bottom right. Then count at the middle value, `mid`.

- If the count reaches `k`, the answer is `mid` or less. Move `hi` onto `mid`, which may be the answer.
- If the count is too small, the answer is above `mid`. Move `lo` to `mid + 1`.

Stop when `lo` and `hi` meet. The picture below runs this on the same example.

<figure data-figure="halve-values"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why the answer is in the grid

A guess need not be in any cell, but the final value always is. It is the first value whose count reaches `k`. A count only goes up at a value some cell holds.

So a count of exactly `k` is no reason to stop early. In the example, 7 counts 5 cells and `k` is 5, yet no cell holds 7. The answer is 6.

### Cost

One count moves left at most `n` times and down `n` times, so it takes O(n) time. Each count halves the range of values, and the widest range, two billion, takes about 31 counts. That is O(n log(max − min)) time. Only a few numbers are kept, so space is O(1).
