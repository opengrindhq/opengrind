You are given an `n` by `n` grid of 0s and 1s. Rows and columns are numbered from 0.

In one step you may swap two neighbouring rows: row `i` with row `i + 1`, for any `i` from 0 to `n - 2`.

The grid is in order when every cell above the main diagonal holds a 0. The main diagonal runs from the top-left cell to the bottom-right cell. A cell in row `r` and column `c` lies above it when `c > r`. The other cells may hold anything.

The picture shades the cells above the main diagonal in the first example.

<figure data-figure="question"></figure>

Return the fewest steps needed to put the grid in order, or -1 if no number of steps can do it.

## Constraints

- `n == grid.length == grid[i].length`
- `1 <= n <= 200`
- `grid[i][j]` is 0 or 1
