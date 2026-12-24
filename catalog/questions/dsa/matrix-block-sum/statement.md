You are given a grid of integers `mat`, with `m` rows and `n` columns, and an integer `k`.

The block of a cell is every cell of the grid that is at most `k` rows and at most `k` columns away from it. The cell itself is in its block. Near an edge, the block stops at the edge of the grid.

Return a new grid of the same size. The value at row `i`, column `j` is the sum of the block of `mat[i][j]`.

The picture below shows one cell of the fourth example, its block, and where the sum goes.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 100`
- `1 <= k <= 100`
- `1 <= mat[i][j] <= 100`
