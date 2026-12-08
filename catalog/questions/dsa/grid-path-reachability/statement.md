A square grid has `N` rows and `N` columns. Each cell is either an obstacle, written 0, or flat ground, written 1. A robot starts at the top-left cell, row 0 and column 0, and it can only move one cell down or one cell right at a time. It may never enter an obstacle or leave the grid.

Given a target cell `(x, y)`, where `x` is the row and `y` is the column, return true if the robot can reach that cell from the start, and false otherwise.

## Constraints

- `1 <= N <= 100`, and `grid` has `N` rows of `N` values each
- Each value in `grid` is 0 (obstacle) or 1 (flat)
- `grid[0][0]` is always 1
- `0 <= x < N` and `0 <= y < N`
