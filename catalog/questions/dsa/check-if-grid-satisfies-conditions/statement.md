You get a rectangle of digits, `grid`, with `m` rows and `n` columns. Rows and columns are numbered from 0, starting at the top left.

The grid is valid when both rules hold for every cell:

- It equals the cell directly below it, if there is one.
- It differs from the cell directly to its right, if there is one.

Return `true` if the grid is valid, and `false` otherwise.

The picture below shows the first example, with the two rules for one of its cells.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10`
- `0 <= grid[i][j] <= 9`
