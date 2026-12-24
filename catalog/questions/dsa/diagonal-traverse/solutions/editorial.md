## Sort every cell by its diagonal and direction

A grid is stored in rows, but we must read it on a slant. So the next value to read is rarely the next one stored.

Every step down and to the left adds one to the row and takes one from the column. So row + column never changes along a diagonal. That sum is the diagonal's number.

Now each cell can say where it belongs. Give it a key with two parts:

1. its diagonal number, row + column;
2. its row on an odd diagonal, or its row negated on an even one.

Sort the cells by that key and read off the values. The first part puts the diagonals in order. The second orders the cells inside one: rows count down the grid on odd diagonals, and up on even ones.

The picture below does this on the first example. The list beside the grid is already sorted. Watch the row keys: 0 then 1 reads diagonal 1 down, and −1 then 0 reads diagonal 2 up.

<figure data-figure="sort-keys"></figure>

### Cost

There are `m × n` cells. Sorting them takes O(mn log(mn)) time, and the list of keys takes O(mn) space. That passes, but the sort works out an order that we could have written down directly.

## Walk each diagonal once in its own direction

If row + column is `d`, then a cell in row `r` must be in column `d − r`. So we don't need a list of cells. We only need to know which rows diagonal `d` passes through.

In an endless grid it would run from row 0, column `d`, down to row `d`, column 0. The edges of the real grid cut it short:

- **At the top.** The column can't pass `n − 1`, so the row must be at least `d − (n − 1)`. That gives `top = max(0, d − (n − 1))`.
- **At the bottom.** The row can't pass `m − 1`. That gives `bottom = min(m − 1, d)`.

Every row between those two has exactly one cell of the diagonal. For odd `d`, read from `top` to `bottom`. For even `d`, read from `bottom` to `top`.

The picture below runs this on the fourth example. Watch `top` and `bottom` as the diagonals first reach the bottom edge, then the right one.

<figure data-figure="walk"></figure>

### Why nothing is missed

Each cell has one row + column, so it lies on one diagonal. The sums run from 0 to `m + n − 2`, and the loop takes them all in order. On each diagonal, `top` and `bottom` leave out only rows whose cell is off the grid. So every cell is read once.

### The traps

The direction must flip. The picture below reads every diagonal down, on the test `wide-two-by-three`. It agrees with the right answer until diagonal 2, the first even one with two cells.

<figure data-figure="one-way"></figure>

The two caps are easy to swap: `m` belongs to rows and `n` to columns. On a square grid a swap goes unseen. The picture below caps `bottom` with `n − 1` on the test `tall-thin`, which has three rows and two columns. The last row is never read.

<figure data-figure="wrong-edge"></figure>

### Cost

Each cell is read once, and finding `top` and `bottom` is constant work for each of the `m + n − 1` diagonals. So the time is O(mn). Apart from the output, we keep only a few numbers, so the extra space is O(1).
