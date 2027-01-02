You are given an n by n grid. A `0` is an empty cell and a `1` is a blocked cell. A snake covers two cells. It starts flat in the top row, on `(0, 0)` and `(0, 1)`. The goal is for it to lie flat on the last two cells of the bottom row, `(n - 1, n - 2)` and `(n - 1, n - 1)`.

<figure data-figure="question"></figure>

Each of these counts as one move. The snake never leaves the grid.
- **Slide right** by one cell, flat or upright. Every cell it newly covers must be empty.
- **Slide down** by one cell, flat or upright. Every cell it newly covers must be empty.
- **Turn clockwise,** from flat to upright. The upper-left cell stays covered, and the other half swings to the cell below it. Both cells under the flat snake must be empty.
- **Turn counterclockwise,** from upright to flat. The upper cell stays covered, and the other half swings to the cell on its right. Both cells to the right of the upright snake must be empty.

Return the fewest moves that take the snake to the goal, or `-1` if it can't get there.

## Constraints
- `2 <= n <= 100`
- Each entry of `grid` is `0` or `1`, and `grid` is n by n.
- The two cells where the snake starts are empty. The goal's cells may be blocked.
