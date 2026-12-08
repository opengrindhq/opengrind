A square grid has `n` rows and `n` columns. Its two diagonals run from corner to corner: one from the top left to the bottom right, and one from the top right to the bottom left.

The grid has the shape of an X when every cell on either diagonal holds a non-zero number, and every other cell holds 0.

Given `grid`, return `true` if it has the shape of an X. Otherwise return `false`.

## Constraints

- `grid` is square: `n == grid.length == grid[i].length`
- `3 <= n <= 100`
- `0 <= grid[i][j] <= 10^5`
