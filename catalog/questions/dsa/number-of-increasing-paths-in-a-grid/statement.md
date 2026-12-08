You are given a grid of whole numbers with `m` rows and `n` columns. From any cell, a step can go to one of its four neighbours: up, down, left or right.

A path is increasing when every cell on it holds a bigger number than the cell before it. A path can start and end on any cells. A single cell on its own also counts as a path.

Return how many increasing paths the grid has, modulo 10^9 + 7. Two paths are different when they visit a different sequence of cells.

## Constraints

- `1 <= m, n <= 1000`
- `1 <= m * n <= 10^5`
- `1 <= grid[i][j] <= 10^5`
