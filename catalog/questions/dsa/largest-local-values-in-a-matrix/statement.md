You are given an `n x n` square table of integers, `grid`.

Form a new `(n - 2) x (n - 2)` matrix called `result` where each entry `result[r][c]` equals the maximum number found in the `3 x 3` subgrid of `grid` whose top-left corner is at row `r` and column `c` (spanning rows `r` to `r + 2` and columns `c` to `c + 2`).

Return the computed `(n - 2) x (n - 2)` matrix.

## Constraints

- `n == grid.length == grid[i].length`
- `3 <= n <= 100`
- `1 <= grid[i][j] <= 100`
