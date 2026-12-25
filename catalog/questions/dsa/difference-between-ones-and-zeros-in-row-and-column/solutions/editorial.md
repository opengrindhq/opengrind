## Recount the row and column for every cell

One cell can't tell you its score. The score depends on every other cell in its row and in its column.

Call a row or a column a line. The simplest way is to go and count. For each cell, count the ones in its two lines. The zeros need no counting: they are the length of the line minus its ones.

The score adds four numbers, but they pair up. The row's ones minus its zeros is the row's part. The column's ones minus its zeros is the column's part. The score is the two parts added together.

The picture below does this for the first example. Watch the two grids of counts fill in.

<figure data-figure="recount"></figure>

It is correct, because it follows the rule word for word. But the counts repeat. Every cell in a row makes the same row count, and every cell in a column makes the same column count.

There are `mn` cells, and each one reads `m + n` cells. That is O(mn(m + n)) time and O(1) space beyond the answer. A single row of 100,000 cells would need about 10 billion reads, which is far too slow.

## Work out each line once, then combine

All cells of a row share the same count of ones. So count each line once, keep the number, and let every cell read it.

One pass over the grid makes every count. A one adds to its row's count and to its column's count. A zero adds to neither.

<figure data-figure="count-once"></figure>

A second pass scores the cells. Each one reads two kept counts, however long its lines are. Watch the small table: as the cell moves along a row, the row's part stays the same.

<figure data-figure="combine"></figure>

Working out something shared before the main loop, then reading it back, is called precomputing.

### Why it is correct

The first pass visits every cell once, so each count holds exactly the ones on its line. Every cell is 0 or 1, so the rest of the line must be zeros. The second pass then uses the same four numbers as the rule. A cell that counts itself is no special case, because it sits in both of its lines.

### The trap: two different lengths

A row has `n` cells, one for each column. A column has `m` cells, one for each row. It is easy to use `m` for both. The picture below runs that mistake on `wide-grid-trap`, which has two rows and three columns.

<figure data-figure="wrong-length"></figure>

On a square grid the two lengths are equal, so the mistake passes. Always try a grid that isn't square.

### Cost

Both passes visit each cell once, with constant work, so the time is O(mn). The answer itself has `mn` cells, so no method can take fewer steps. We keep one count for each line, so the space is O(m + n) beyond the answer.
