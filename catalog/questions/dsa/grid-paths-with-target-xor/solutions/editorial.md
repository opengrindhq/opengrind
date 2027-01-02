## Walk every path

Whether a path counts depends on the XOR of all its numbers. We don't know that until the last cell. So we can't tell early which paths will count.

The simplest way is to walk them all. Carry the XOR along each path, and count the path if it ends equal to `k`.

The picture below does this on a three by three grid with `k = 3`. Green rows have the value 3, so they count.

<figure data-figure="every-path"></figure>

It is correct, because no path is skipped. But the number of paths explodes. This grid has 6, and a 20 by 20 grid has about 35 billion. A path has up to `m + n` cells, so the time is at most the number of paths times `m + n`. The space is O(m + n), for the path being walked.

## Count paths for each value

Look at the values in that list: 3, 1, 3, 3, 1 and 0. They repeat, and on a big grid they must. Every number is below 16, so it fits in four binary digits. XOR works on each digit separately, so it can't make a fifth one. However many paths there are, they can only have the values 0 to 15.

What do two paths with the same value have in common? The picture below follows two of them through a shared cell.

<figure data-figure="same-value"></figure>

From that cell on, the same numbers are open to both, so their values always match. **Paths that reach a cell with the same value can be counted together.** We don't need to know which cells they passed.

So each cell keeps 16 counts: how many paths reach it with value 0, with value 1, and so on up to 15.

To fill a cell, we ask what a path's value was one cell earlier. XORing the same number twice undoes it. So a path that has value `x` here, after this cell's number, had value `x XOR number` before it. Look up that count above and to the left, and add the two.

In the picture below, each cell holds its counts for values 0, 1, 2 and 3, in that order. The list under the grids works out the green cell. Watch the last cell of the middle row: the two paths from the picture above arrive there, and become one count of 2.

<figure data-figure="fill"></figure>

The answer is the count for value `k` in the last cell, 3. This is dynamic programming: each cell is worked out from cells already filled.

### Why it's correct

Every path into a cell comes through exactly one neighbour, above or left. So adding the two counts misses no path and counts none twice. The first cell starts it off with one path, whose value is that cell's own number.

Three slips break this:

- **Starting the first cell at value 0.** Its own number is then lost. On the first example the code returns 0, but the answer is 1.
- **Keeping only yes or no for each value.** Two paths that share a value then look like one. On the second example the code returns 1, not 2.
- **Leaving out the modulo.** A 40 by 40 grid of zeros has about 2.7 × 10²² paths. That overflows a 64-bit integer, so take the modulo after every addition.

### Cost

Each of the `m × n` cells fills 16 counts, with one addition each. The time is O(m · n · 16), about 1.4 million additions for the largest grid. The 16 is fixed, so this is O(m · n).

A cell looks only at the row above and at the cell to its left. So the code keeps one finished row and the row being filled, with 16 counts for each column. The space is O(n · 16).
