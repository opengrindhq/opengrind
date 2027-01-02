## Try every place and mark its cells

A stamp is easy to place. The hard part is knowing that no empty cell is left out, because stamps overlap and occupied cells block many places.

One thing helps. Copies are free and may overlap, so we never choose between places. Put a stamp everywhere it fits. An empty cell that is still bare can't be covered at all.

So try every place inside the grid. If every cell under the stamp is empty, mark those cells as covered. The picture below does this on the fourth example, with a 2 by 2 stamp. Watch the bottom-right cell.

<figure data-figure="every-place"></figure>

It is correct, but it visits every cell of every stamp. A grid with 447 rows and columns and a 100 by 100 stamp has about 121,000 places of 10,000 cells each. That is over a billion visits. The time is O((m − h + 1) × (n − w + 1) × h × w), for a stamp `h` tall and `w` wide. The marks take O(m × n) space.

## Count occupied cells and coverage with sweeps

The slow way loops over the stamp's cells twice: once to test a place, once to mark it. Each loop can become a few steps, whatever the stamp's size.

### Test a place with four lookups

To test a place, we only need how many occupied cells lie under the stamp. So store totals first. The entry `occ[i][j]` counts the occupied cells above row `i` and left of column `j`.

Each total is built from three totals that are already stored.

<figure data-figure="totals"></figure>

Now any rectangle is four of these totals. Start with everything down to its bottom-right corner. Take away what lies above it, and what lies to its left. The part in both went twice, so add it back once.

<figure data-figure="test-places"></figure>

Totals like these are called 2D prefix sums.

### Mark a place with four writes

We could write 1 in every cell under the stamp. But a whole rectangle gets the same 1, so write the rectangle down once and fill it in later.

Let a mark count in its own cell and in every cell below it, right of it, or both. The picture below builds one 2 by 2 stamp from such marks.

<figure data-figure="four-marks"></figure>

Every place that fits adds its four marks to one grid, `diff`.

<figure data-figure="write-marks"></figure>

Two stamps can need a mark in the same cell. So add to a mark, never overwrite it. A grid of marks like this is called a 2D difference array.

### Add up the marks once

The number of stamps over a cell is the sum of every mark that reaches it. That is the sum we built for `occ`, now over `diff`. So one more sweep gives every count. An empty cell with a count of 0 means the answer is `false`.

<figure data-figure="add-up"></figure>

### Why it's correct

A place is used exactly when its count of occupied cells is 0, so no stamp breaks a rule. Its four marks add up to 1 under the stamp and to 0 everywhere else. So a cell's count is the number of fitting stamps over it. We used every stamp that fits, so a cell counted 0 can't be covered.

Two mistakes are easy to make. Reading `occ` one row and one column short misses an occupied cell on the stamp's edge. The test `one-row-with-occupied-end` catches it: the answer comes out `true`. A stamp larger than the grid has no place at all, as in `stamp-too-tall`. Then no mark is written, and any empty cell makes the answer `false`.

### Cost

There are three sweeps, and each does constant work per cell. That is O(m × n) time, at most 600,000 small steps here. The three extra grids take O(m × n) space.
