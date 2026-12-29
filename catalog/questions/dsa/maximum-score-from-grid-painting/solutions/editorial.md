## Column heights with dynamic programming over neighbouring pairs

Painting a cell black can earn points on both sides, but it gives up the cell's own number. So we can't choose one column without looking at the columns beside it.

Every move paints from the top. So a column always ends as one black block at the top, with white below. One number describes it: its height, the count of black cells, from 0 to `n`.

We could try every height for every column. With `n` columns that is `(n + 1)ⁿ` paintings. A grid 100 wide has far too many.

### What one column scores

Look at one column and its two neighbours. A white cell scores when at least one neighbour is black in that row. The picture below paints the neighbours of the middle column in the fourth example, one at a time.

<figure data-figure="who-scores"></figure>

So a column's score depends on three heights: its own, the left one and the right one. The white cells score down to the height of the taller neighbour. Cells further down score nothing.

### Remember two heights

Go through the columns from left to right. A column can be scored once we choose the height of the next one. After that, nothing further right can change it.

So we need only the best total for each pair of heights: this column's and the next one's. To extend a pair, choose one more height, score the column in the middle, and keep the best over its left neighbour's heights.

The picture below fills one table for each column. In the code, a table is `best[b][a]`: `b` is the height of the column still to be scored, and `a` the height of the one before it.

<figure data-figure="settle"></figure>

Keeping the best answer for each state, and building the next from it, is called dynamic programming.

To score a column quickly, first add up its cells from the top. These are prefix sums. The white cells from height `b` down to height `h` then sum to `prefix[h] - prefix[b]`. The code calls this `gain[h]`, and it is 0 when `h` is not below `b`.

### Two scans instead of every left height

Each box still tries every left height. That is `n` columns, about `n²` pairs and `n` left heights, or 100 million sums when `n` is 100.

Most of that work repeats. If the left neighbour is taller, the right one changes nothing. If the right one is at least as tall, the left one changes nothing in this column. The picture below shows both cases for the middle column at height 1.

<figure data-figure="two-scans"></figure>

In the code, `taller` keeps the largest total for the first case, with the gain already added. `shorter` keeps the largest total before this column for the second, and the gain is added after. Each list takes one pass. The better of the two gives 7, 7, 8 and 12, the boxes for height 1 in the table of column 1 above.

### Why nothing is missed

Every painting gives each column one height, and every height is tried. Two paintings with the same last two heights score the same from there on. So only the better one needs to be kept.

The edges need care. Nothing is left of the first column, so its left height is 0. Nothing is right of the last, so only next height 0 counts. If you take the largest number in the whole last table, `example-4` gives 13. The answer is 12.

### Cost

There are `n` columns and `n + 1` heights for each. Each of those takes a few passes over `n + 1` heights, so the time is O(n³). That is a few million steps for the largest grid.

We keep two tables of `(n + 1) × (n + 1)` totals, so the space is O(n²). A total can reach 6,600,000,000,000, so use 64-bit integers.
