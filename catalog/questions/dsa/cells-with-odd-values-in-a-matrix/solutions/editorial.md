## Add every pick to the grid

One pick changes a whole row and a whole column. Picks overlap, so you can't tell at a glance which cells end odd.

The simplest way is to do what the rules say. Start with a grid of zeros. For each pick, add 1 to every cell in its row, then 1 to every cell in its column. After the last pick, count the odd cells.

The picture below does this on the first example. Watch the cell on both the row and the column: it gets 1 twice.

<figure data-figure="add-each-pick"></figure>

With `k` picks, that is `k(m + n)` additions, then `mn` cells to read. The time is O(k(m + n) + mn), and the grid takes O(mn) space.

At the limits this is about 10,000 additions and 2,500 reads, so it passes easily. But we store a whole grid only to ask one yes or no question about each cell.

## Skip the grid

A cell gains 1 for each pick on its row and 1 for each pick on its column. Nothing else changes it. So its final value is a sum of two counts: its row's picks plus its column's picks.

That means we need only one count for each row and one for each column. A pick then raises two counts instead of touching `m + n` cells.

<figure data-figure="two-parts"></figure>

We don't even need the sums. We only ask whether each one is odd, and a sum of two numbers is odd when exactly one of them is odd. Step through the columns and watch which cells turn green.

<figure data-figure="tally"></figure>

So the odd cells are where an odd row meets an even column, or an even row meets an odd column. Multiply and add:

`odd rows × even columns + even rows × odd columns`

Whether a number is odd or even is called its **parity**. The method keeps the parity of each count and drops the rest.

### Why it is correct

Adding is the same in any order, so the order of the picks doesn't matter. Every cell sits in exactly one row and one column. So it falls in exactly one of four pairings: odd or even row, with odd or even column. Two of the pairings give odd sums, and the formula counts just those two, once each.

### The near misses

- **Calling every picked row or column odd.** A second pick on the same row makes its count even again. The picture below runs `twice-same-pick`.

<figure data-figure="same-pick-twice"></figure>

- **Counting all of every odd row and every odd column.** On `single-cross`, a 5 by 5 grid has one pick. That gives 5 + 5 = 10. But the cell on both the row and the column holds 2, which is even, and it was counted twice. The answer is 8.
- **Counting only odd rows with even columns.** On `skewed-column`, the only column has 3 picks, so there is no even column. This version returns 0. The 47 even rows each hold an odd cell, so the answer is 47.

### Cost

Counting the picks takes one pass over `k` picks. Finding the odd rows and columns reads `m + n` counts. The time is O(m + n + k), and the counts take O(m + n) space.

On a 50 by 50 grid you won't notice the difference. On a grid of a million cells you would, because the grid is never built.
