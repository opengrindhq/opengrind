You are dropped into a hidden grid with `n` rows and `m` columns. You cannot see it. Each cell holds a value. A value of 0 is a wall you cannot enter. Any other value is the cost of stepping into that cell.

You only get a `GridMaster` object with three methods:

- `canMove(direction)` returns true if the cell next to you in that direction is open and inside the grid. Otherwise it returns false. The directions are `U`, `D`, `L` and `R`.
- `move(direction)` steps in that direction and returns the cost of the cell you entered. If the step is not possible, it returns -1 and you stay where you are.
- `isTarget()` returns true when you stand on the target cell.

You begin on an open cell. Find the least total cost of a route from where you start to the target. The cost of a route is the sum of the costs of the cells it enters. The cell you start on does not count.

Return -1 if the target cannot be reached.

## Constraints

- `1 <= n, m <= 100`
- `0 <= grid[i][j] <= 100`
- There is exactly one target cell.
