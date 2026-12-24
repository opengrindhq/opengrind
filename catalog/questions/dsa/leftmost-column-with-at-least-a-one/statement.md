A grid called `matrix` holds only zeros and ones. In every row, all the zeros come before all the ones. Your code can't see the grid. It can only call two methods on it:

- `dimensions()` returns the number of rows and the number of columns, in that order.
- `get(row, col)` returns the value of one cell. Rows and columns are numbered from 0.

Return the number of the leftmost column that holds at least one `1`. If the grid has no `1`, return `-1`.

<figure data-figure="question"></figure>

You may call `get` at most 1000 times.

## Constraints

- The grid has between 1 and 100 rows, and between 1 and 100 columns.
- Every row has the same length.
- Each cell is `0` or `1`.
