You are given a grid of whole numbers `mat` with `m` rows and `n` columns, and a whole number `k`.

For each cell `(i, j)`, take the block of cells that reaches `k` rows up and down and `k` columns left and right of it. The block always includes the cell itself. Only cells that lie inside the grid belong to the block. The value for `(i, j)` is the sum of every number in its block.

Return a new grid with the same size, where cell `(i, j)` holds that value.

## Constraints

- `1 <= m, n <= 100`
- `1 <= k <= 100`
- `1 <= mat[i][j] <= 100`
