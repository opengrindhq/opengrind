A grid has `m` rows, numbered from `0` to `m - 1`, and `n` columns, numbered from `0` to `n - 1`. Some cells are black and the rest are white. The black cells are given as a list `coordinates`, where `[x, y]` is the black cell in row `x` and column `y`.

A block is a 2 by 2 square of cells that lies fully inside the grid. Blocks may overlap. Each block is named by its top-left cell: block `[x, y]` covers rows `x` and `x + 1`, and columns `y` and `y + 1`. So `x` runs from `0` to `m - 2`, and `y` from `0` to `n - 2`.

<figure data-figure="question"></figure>

Return an array `arr` of five counts, where `arr[i]` is the number of blocks that hold exactly `i` black cells, for `i` from 0 to 4.

## Constraints

- `2 <= m <= 10^5`
- `2 <= n <= 10^5`
- `0 <= coordinates.length <= 10^4`
- Each `coordinates[i]` is `[x, y]` with `0 <= x < m` and `0 <= y < n`.
- All the cells in `coordinates` are distinct.
