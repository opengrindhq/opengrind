A grid has `w` columns and `h` rows. Columns are numbered 0 to `w - 1` from left to right, and rows are numbered 0 to `h - 1` from bottom to top. The cell in column `x` and row `y` is `(x, y)`.

A path starts at `(0, 0)` and makes exactly `w - 1` steps. Each step moves one column to the right, and the row either stays the same or changes by one. From `(x, y)` the next cell is `(x + 1, y)`, `(x + 1, y + 1)` or `(x + 1, y - 1)`. Every cell of a path must lie inside the grid. The path must end at `(w - 1, 0)`.

Return a list of two numbers, `[total, through]`. `total` is the number of paths that start at `(0, 0)` and end at `(w - 1, 0)`. `through` is the number of those paths that visit the cell `(a, b)`, including as their first or last cell. Give both counts modulo 1000000007.

## Constraints
- `1 <= w <= 1000`
- `1 <= h <= 300`
- `0 <= a < w`
- `0 <= b < h`
