A grid has `m` rows, numbered from `0` to `m - 1`, and `n` columns, numbered from `0` to `n - 1`. Some cells are black and the rest are white. The black cells are given as a list `coordinates`, where `[x, y]` is the black cell in row `x` and column `y`.

A block is a 2 by 2 square of cells. Each block is named by its top-left cell `[x, y]`. That row can run from `0` up to `m - 2`, and that column from `0` up to `n - 2`. The block covers rows `x` and `x + 1`, and columns `y` and `y + 1`.

For each count `i` from 0 to 4, count the blocks that contain exactly `i` black cells. Return the five counts as an array `arr`, where `arr[i]` is the number of blocks with `i` black cells.

## Constraints

- `2 <= m <= 10^5`
- `2 <= n <= 10^5`
- `0 <= coordinates.length <= 10^4`
- Each `coordinates[i]` is `[x, y]` with `0 <= x < m` and `0 <= y < n`.
- All the cells in `coordinates` are distinct.
