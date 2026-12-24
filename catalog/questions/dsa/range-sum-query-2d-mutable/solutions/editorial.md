## Add up the rectangle on every query

The grid changes between the sums, so any total we keep can go out of date.

The simplest answer is to keep nothing but the grid. An update writes one cell. A sum adds every cell of its rectangle.

The picture below runs one update and two sums on a three by three grid, one call per step. Watch how many cells each call colours.

<figure data-figure="every-cell"></figure>

It is correct, because every sum reads the grid as it is now. An update is O(1), but a sum can take O(mn). At the limits, 5,000 sums over 40,000 cells are 200 million additions. The grid takes O(mn) space.

## Rebuild the prefix totals after each update

Now make sums cheap. Let `prefix[i][j]` hold the sum of every cell above row `i` and left of column `j`. These totals are called prefix sums.

A rectangle is then four of them. Take everything up to its last cell. Take away the part above and the part to the left. The corner in both parts was taken away twice, so add it back once.

The picture below does this for the same two sums. Watch the pink corner.

<figure data-figure="four-corners"></figure>

A sum now reads four numbers. But what does an update cost? The picture below runs the same calls again.

<figure data-figure="fix-totals"></figure>

One cell is counted in every total below and to the right of it. The code rebuilds them all, which is O(mn) for each update. A sum is O(1), and the grid and its totals take O(mn) space.

Fixing only the total at the changed cell looks tempting. The picture below runs that mistake on a two by two grid.

<figure data-figure="fix-one-total"></figure>

## Two-dimensional binary indexed tree

The totals fail because one cell sits in too many of them. So store the sums of smaller blocks. Each cell should be in only a few blocks, and a few blocks should still make any of the four totals.

Count rows and columns from 1. Block `(i, j)` ends at row `i` and column `j`. Its height is the smallest power of two in `i`: since 6 = 4 + 2, a block ending at row 6 is two rows tall. In code that is `i & -i`, the lowest set bit. Its width comes from `j` in the same way.

The picture below shows the cells each block adds up.

<figure data-figure="block-shapes"></figure>

- **To read** the first `i` rows and `j` columns, add block `(i, j)`. Step left by its width until the columns run out. Then step up by the height, and start again from column `j`.
- **To change** a cell, fix the block that ends at it. Step right by the width until past the last column. Then step down by the height, and start again from the cell's column.

A sum is still four reads. An update adds the change, `val` minus the old value, to each block it reaches.

The picture below answers the fourth example this way.

<figure data-figure="with-blocks"></figure>

The update changed four block sums. In this grid, that cell is counted in nine prefix totals. This is a two-dimensional binary indexed tree, also called a Fenwick tree.

### Why it's correct

Look at the rows alone. A read steps up by exactly the rows it just added, so no row is missed or counted twice. A change steps from one block that holds the row to the next one that does, and skips none. Columns follow the same rule, so the two together cover exactly the right cells.

Adding `val` itself would leave the old value counted. A cell set to 5, then -2, then 9 would count as 12, not 9.

### Cost

A read or a change visits about log₂ m rows of blocks at most, and about log₂ n blocks in each. On a 200 by 200 grid, an update touches at most 8 × 8 = 64 blocks. The four reads of a sum touch at most 4 × 7 × 7 = 196. So both calls take O(log m × log n) time.

Making the object takes O(mn) time, because the starting block sums come from prefix totals. The blocks and the grid take O(mn) space.
