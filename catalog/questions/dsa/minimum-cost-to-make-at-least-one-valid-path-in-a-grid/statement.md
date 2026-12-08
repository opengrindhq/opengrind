You are given an `m x n` grid of integers where each cell contains a directional indicator:
- `1`: move to the right neighbor `(r, c + 1)`
- `2`: move to the left neighbor `(r, c - 1)`
- `3`: move to the neighbor below `(r + 1, c)`
- `4`: move to the neighbor above `(r - 1, c)`

Some indicators may point outside the grid boundaries.

You start at the top-left cell `(0, 0)` and want to reach the bottom-right cell `(m - 1, n - 1)`. A route is valid if following the arrows from `(0, 0)` leads to `(m - 1, n - 1)`. You can redirect the indicator in any cell to point to any of its four adjacent neighbors at a cost of `1` per cell changed.

Return the minimum total cost needed to ensure at least one valid route exists from `(0, 0)` to `(m - 1, n - 1)`.

## Constraints

- `m == grid.length`
- `n == grid[0].length`
- `1 <= m, n <= 100`
- `1 <= grid[i][j] <= 4`
