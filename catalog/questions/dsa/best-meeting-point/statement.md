You have a grid of `m` rows and `n` columns. A `1` is a cell with one friend's home, and a `0` is an empty cell.

<figure data-figure="question"></figure>

The friends want to meet in one cell. It can be any cell of the grid, a home or an empty one. Each friend walks there one cell at a time, moving up, down, left or right. They can walk through any cell, so the distance is the difference in rows plus the difference in columns.

Return the smallest possible total distance: the sum of every friend's distance to the meeting cell.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 200`
- `grid[i][j]` is `0` or `1`.
- There are at least two friends in the grid.
