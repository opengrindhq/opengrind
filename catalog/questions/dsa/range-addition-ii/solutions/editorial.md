## Add every operation to a grid

Many cells may share the largest value, and overlapping operations make it hard to see which ones.

The simplest way is to do what the rules say. Start with a grid of zeros. For each operation `[a, b]`, add 1 to every cell in the first `a` rows of the first `b` columns. Then find the largest value and count the cells that hold it.

The picture below does this on the third example. Watch the top-left corner, and the green cells that hold as much as it does.

<figure data-figure="add-each"></figure>

This is correct, but look at the limits. A grid of 40,000 by 40,000 has 1.6 billion cells, which doesn't fit in memory. With `k` operations, the time is O(k · m · n) and the space is O(m · n).

## Keep the smallest a and the smallest b

Every operation starts at the top-left corner, so cell `(0, 0)` gains 1 every time. No cell can gain more than that. So the corner always holds the largest value.

Another cell ties with the corner only if every operation covers it. A cell `(r, c)` is in the operation `[a, b]` when `r < a` and `c < b`. To be in all of them, its row number must be less than the smallest `a`, and its column number less than the smallest `b`.

So we don't need the values, or the grid. We need two limits: the smallest `a` and the smallest `b`. The picture below reads the same operations again. Watch which limit each one lowers, and which cells it rules out.

<figure data-figure="two-limits"></figure>

The green cells always form a rectangle from the corner. The answer is its area, the smallest `a` times the smallest `b`. The cells shared by several rectangles are called their **intersection**.

### Why it is correct

A cell inside both limits is inside every operation, so it holds the same value as the corner. A cell outside a limit is missed by the operation that set that limit. It ends at least 1 behind.

The limits start at `m` and `n`, the whole grid. With no operations they never move, and the answer is `m × n`. That is right, because every cell still holds 0.

### The near misses

- **Returning the smallest operation's area.** The smallest `a` and the smallest `b` can come from different operations. The picture below shows it going wrong on the third example. On `independent-min-coords`, with `[2, 10]` and `[10, 2]`, it returns 20. The answer is 4.

<figure data-figure="smallest-area"></figure>

- **Starting the limits from the first operation.** On `empty-ops` there is no first operation, so the code crashes. Start from `m` and `n`.

### Cost

We read each of the `k` operations once and do constant work on it, so the time is O(k). The size of the grid doesn't matter. Two numbers are stored, so the space is O(1).
