## Binary search each row

The answer is easy to spot when you can see the grid. Here you can only ask for one cell at a time. A 100 by 100 grid has 10,000 cells, and you may read 1000 of them. So most cells must be settled without a read.

The order inside a row makes that possible. If a cell is 0, every cell to its left is 0 too. If a cell is 1, every cell to its right is 1.

So a binary search finds the first one of a row. Read the middle of the cells still open, then drop the half that the read settles.

Rows also help each other. Once some row has a one in column 4, a later row matters only if it has a one further left. So search each row only in the columns left of the best so far.

The picture below runs this on the fourth example. Each question mark is a cell the code hasn't read. Watch how few are still open in the lower rows.

<figure data-figure="search-rows"></figure>

Ten reads settle all 24 cells.

### The trap: a row with no ones left of the best

Such a row finds nothing, and that must not change the best. Code that copies each row's result into `best` loses the answer. On `staircase-tail`, the last row finds nothing left of column 1, so that code returns -1 when the answer is 1.

### Cost

Each of the `m` rows takes about log n reads, where `n` is the number of columns. That is O(m log n) time and O(1) space. With 100 columns a row needs at most 7 reads, so 100 rows need at most 700. That is within the limit, but each row starts its search afresh.

## Walk from the top right

We can carry our place from one row to the next, so no row needs a search of its own.

Read the last cell of the top row. Either value settles something:

- **It is 1.** This column has a one, so it is the best so far. The cells below it are in the same column and can't do better. Step left.
- **It is 0.** Every cell to its left is 0 too, so this row can't beat the best. Step down, in the same column.

The next cell gives the same choice, so repeat until you step off the grid. The picture below runs this on the same example. The arrows show the walk, and each read crosses out the cells it settles.

<figure data-figure="walk"></figure>

Eight reads settle the whole grid. The path only goes left and down, like a flight of stairs, so this is called a staircase search.

### Why nothing is missed

A cell is crossed out for one of two reasons. It is a 0, or its column already has a one we recorded. Neither kind can give a better answer. When the walk ends, every cell has been read or is one of these two.

The walk can also end by stepping off the left side. Then column 0 has a one, and no column is further left.

### Two traps

- **Stopping at the first one.** It is only the best so far. On `staircase-tail` the first read is a 1 in column 3, but the answer is 1.
- **Returning a column that was never recorded.** Start the best at -1 and change it only on a one. On `all-zeros-wide` the walk never leaves the last column, and the right answer is -1.

### Cost

Every read uses up a row or a column, so there are at most m + n - 1 of them. That is O(m + n) time, and 199 reads at most here. We store a row, a column and the best, so space is O(1).
