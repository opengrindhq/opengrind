You have an `m` by `n` grid. A `1` marks one friend's home, and a `0` is an empty cell.

The friends want to meet at one cell of the grid. The meeting cell may be any cell, including an empty one. The distance between two cells is the number of steps needed to walk between them, moving only up, down, left or right. That is the difference in rows plus the difference in columns.

Return the smallest total distance, where the total is the sum of every friend's distance to the meeting cell.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 200`
- `grid[i][j]` is `0` or `1`.
- There are at least two friends in the grid.
