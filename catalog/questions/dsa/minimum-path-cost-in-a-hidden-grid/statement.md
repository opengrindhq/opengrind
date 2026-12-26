You stand on a cell of a hidden grid with `n` rows and `m` columns. You can't see the grid, and you aren't told its size or where in it you stand. A cell of value 0 is a wall you can't enter. Any other value is the cost of entering that cell, each time you step into it.

You get a `GridMaster` object, `master`, with three methods:

- `canMove(direction)` returns true if the next cell in that direction is inside the grid and not a wall. The directions are `U`, `D`, `L` and `R`, for up, down, left and right.
- `move(direction)` steps into that cell and returns its cost. If you can't enter it, it returns -1 and you stay where you are.
- `isTarget()` returns true when you stand on the target cell.

In Python the names are `can_move`, `move` and `is_target`.

The cost of a route is the sum of the costs of the cells it enters. The cell you start on doesn't count. Return the lowest cost of a route from the start to the target. Moves you make to explore are free: only the route you choose counts.

If the start is the target, return 0. If the target can't be reached, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, m <= 100`
- `0 <= grid[i][j] <= 100`
- The start and the target are not walls.
- There is exactly one target cell.
