A square grid has `N` rows and `N` columns. Each cell is either flat ground, written 1, or an obstacle, written 0. A robot starts at the top-left cell, row 0 and column 0. It moves one cell down or one cell right at a time. It may never enter an obstacle or leave the grid.

You are given a target cell `(x, y)`, where `x` is the row and `y` is the column. Return true if the robot can get from the start to the target, and false otherwise. If the target is the start, the answer is true. If the target is an obstacle, the answer is false.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 100`, and `grid` has `N` rows of `N` values each
- Each value in `grid` is 0 (obstacle) or 1 (flat)
- `grid[0][0]` is always 1
- `0 <= x < N` and `0 <= y < N`
