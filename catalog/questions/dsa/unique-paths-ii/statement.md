A robot starts in the top-left cell of a grid with `m` rows and `n` columns and must reach the bottom-right cell. Each move takes it one cell right or one cell down.

A cell that holds `0` is free. A cell that holds `1` is blocked, and no route may use it.

Return how many different routes there are. If the start or the finish is blocked, the answer is `0`. A grid of one free cell has one route: the robot is already at the finish.

<figure data-figure="question"></figure>

## Constraints

- `m == obstacle_grid.length`
- `n == obstacle_grid[i].length`
- `1 <= m, n <= 100`
- `obstacle_grid[i][j]` is `0` or `1`.
- The answer is at most `2 * 10^9`.
