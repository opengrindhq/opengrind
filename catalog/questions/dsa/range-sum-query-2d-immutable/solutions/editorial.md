## Add up the cells on every query

One sum is easy. The hard part is that thousands of queries ask about the same grid, and their rectangles overlap.

The simplest way is to keep the grid and wait. When a query comes, loop over the rows and columns of its rectangle and add each cell.

The picture below answers two queries on a small grid, one call per step. Watch the orange cells in the second query: the first query had already added them.

<figure data-figure="every-cell"></figure>

It is correct, because each query reads exactly its own cells. But one query can cover the whole grid, so it takes O(m · n) time. On a 200 by 200 grid that is 40,000 additions, and 10,000 such queries make 400 million. The only space used is the grid itself.

## Precompute running totals from the top-left corner

The grid never changes, so a sum worked out once stays right. We can't cheaply store the sum of every rectangle, since a 200 by 200 grid has about 400 million of them. But rectangles that start at the top-left corner of the grid are few: one for each cell they can end at. Those turn out to be enough.

Let `sums[r][c]` be the total of every cell above row `r` and left of column `c`. Row 0 and column 0 of `sums` are all zeros, because nothing lies above or left of the grid's edge. So `sums` has one more row and one more column than the grid.

The picture below fills `sums` once, when the object is made. Each new total uses three that are already there. Watch the pink cells: they are inside both the total above and the total to the left, so one copy is taken away.

<figure data-figure="build"></figure>

A query works the same way in reverse. Start with the total that ends at the rectangle's bottom-right cell, which is `sums[row2 + 1][col2 + 1]`. It holds the rectangle, plus a strip above it and a strip to its left. Each strip is a stored total too, so take both away. The two strips share a corner, and that corner has now been taken away twice. Add it back once.

The picture below answers the same two queries. Step through the first one and watch the pink corner. The second starts in row 0, so the border zeros do their work.

<figure data-figure="four-parts"></figure>

These stored totals are called 2D prefix sums. Adding back what was removed twice is called inclusion-exclusion.

### Why it's correct

Count how often each cell is added. A cell in the rectangle is in the first total only, so it counts once. A cell in just one strip is added once and taken away once. A cell in the shared corner is added once, taken away twice and added back once, so it cancels too. A cell below or right of the rectangle is in none of the four totals. Negative values change nothing, because the counts don't depend on the values.

Forgetting the corner is the usual mistake. On the grid of 1 to 9, the rectangle from `(1, 1)` to `(2, 2)` adds up to 28. Without the corner's 1, the code returns 27. It is easy to miss, because a rectangle that starts in row 0 or column 0 has no such corner and still comes out right.

Mixing up rows and columns is the other trap. On a grid of 2 rows and 3 columns, a swapped index runs off the end of `sums`.

### Cost

Building visits each cell once and does a few additions, so it takes O(m · n) time. `sums` takes O(m · n) space. Each query reads four totals, however large its rectangle is, so it is O(1).
