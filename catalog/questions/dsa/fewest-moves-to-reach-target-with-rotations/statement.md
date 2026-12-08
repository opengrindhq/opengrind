You are given an n by n grid. A `0` is an empty cell and a `1` is a blocked cell. A snake covers two cells. It starts flat in the top row, covering `(0, 0)` and `(0, 1)`. The goal is for it to lie flat across the bottom row, filling its two right-hand cells.

Each of these moves counts as one move:
- Slide right by one cell. The cells the snake would newly cover must be empty and inside the grid.
- Slide down by one cell, under the same rule.
- Turn clockwise from flat to upright. The snake keeps its upper-left cell and drops its other cell below that one. Both cells under the flat snake must be empty.
- Turn counterclockwise from upright to flat. The snake keeps its upper-left cell and swings its other cell to the right. Both cells to the right of the upright snake must be empty.

Return the fewest moves that take the snake to the goal, or `-1` if the goal cannot be reached.

## Constraints
- `2 <= n <= 100`
- Each entry of `grid` is `0` or `1`, and `grid` is n by n.
- The two cells where the snake starts are empty.
