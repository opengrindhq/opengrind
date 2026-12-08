A robot starts in the top-left corner of a grid with `m` rows and `n` columns. It wants to reach the bottom-right corner. Each move takes it one cell to the right or one cell down.

Some cells are blocked. The robot cannot step onto a blocked cell, and it cannot start on one.

Count the routes that take the robot from the top-left corner to the bottom-right corner without touching a blocked cell, and return that count. The answer is always at most 2 * 10^9.

## Constraints

- `m == obstacle_grid.length`
- `n == obstacle_grid[i].length`
- `1 <= m, n <= 100`
- `obstacle_grid[i][j]` is `0` for a free cell or `1` for a blocked cell.
