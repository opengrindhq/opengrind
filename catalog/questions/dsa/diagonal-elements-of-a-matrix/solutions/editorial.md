## Test every cell

The rule is easy to check for one cell: is its row number equal to its column number? The work is in finding those cells, and in knowing where they end when the grid isn't square.

The simplest way is to test them all. Go through the grid row by row, compare `r` with `c`, and keep the value when they are equal. Rows are visited from the top, so the answer comes out in the right order.

The picture below runs this on a grid of four rows and three columns. Each step tests one row. Watch how many cells are crossed out for each one kept.

<figure data-figure="scan"></figure>

It is correct, because no cell is skipped. But it compares 12 pairs of numbers to find 3 cells. That is O(rows × cols) time. The output holds at most one value for each row and each column, so the space is O(min(rows, cols)).

On the largest grid, 400 by 400, it tests 160,000 cells to keep 400.

## Read the matching cells

In row `i`, only column `i` can match. We know that before reading anything, so we can go straight to `grid[i][i]`.

One question is left: how far does `i` go? It is tempting to use every row. But on the grid above, row 3 would ask for column 3, and there is no such cell. In Python and Java the read raises an error. In C++ it reads memory outside the row, and in JavaScript it gives `undefined`.

The cell `(i, i)` needs a row `i` and a column `i`. So `i` must stay below the number of rows and below the number of columns. Both hold exactly when `i` is below the smaller of the two, `min(rows, cols)`.

Now the walk stops in time. In the picture below, watch the gray cells: they are never read. The last step points at the cell that isn't there.

<figure data-figure="walk"></figure>

The same bound works when the grid is wide. This time the rows run out first, and column 3 is left without a match.

<figure data-figure="wide"></figure>

These cells form the main diagonal of the grid: start at the top-left corner, then go one down and one right each time.

### Why nothing is missed

A cell counts only when its row and column numbers are the same number `i`. The loop visits every `i` for which the cell exists, once each. And `i` only grows, so the values come out from the top row down.

Using only one side as the bound breaks on one shape of grid. Looping over the rows fails on `tall-trap`, the grid above with four rows and three columns. Looping over the columns fails on `example-4`, the wide one.

### Cost

There is one read for each value of `i`, so the time is O(min(rows, cols)). The output holds that many values, so the space is O(min(rows, cols)) too. Beyond the output, only a few numbers are stored. The answer itself has `min(rows, cols)` values, so no approach can do less work.
