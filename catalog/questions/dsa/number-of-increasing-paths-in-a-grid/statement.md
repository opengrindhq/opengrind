You are given a grid of whole numbers, `grid`, with `m` rows and `n` columns. A path starts at any cell and can end at any cell. Each step moves one cell up, down, left or right, to a strictly bigger number.

<figure data-figure="question"></figure>

A single cell on its own also counts as a path. A step to an equal number isn't allowed. Two paths are different when they visit a different sequence of cells.

Return how many such paths the grid has. The count can be huge, so return it modulo 10^9 + 7.

## Constraints

- `1 <= m, n <= 1000`
- `1 <= m * n <= 10^5`
- `1 <= grid[i][j] <= 10^5`
