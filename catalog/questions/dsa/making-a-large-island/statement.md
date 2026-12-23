You are given a square grid of size n by n, where every cell holds a 0 or a 1. You may change at most one 0 to a 1.

An island is a group of 1s that touch each other up, down, left or right. Cells that touch only at a corner are not connected.

<figure data-figure="question"></figure>

Return the size of the largest island the grid can have after that change. If the grid has no 0s, the whole grid is one island, so return its size.

## Constraints

- `n == grid.length`
- `n == grid[i].length`
- `1 <= n <= 500`
- `grid[i][j]` is `0` or `1`.
