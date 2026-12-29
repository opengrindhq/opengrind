A grid has `w` columns and `h` rows. Columns are numbered 0 to `w - 1` from left to right. Rows are numbered 0 to `h - 1` from bottom to top. The cell in column `x` and row `y` is `(x, y)`.

A path starts at `(0, 0)` and ends at `(w - 1, 0)`. Each step moves one column to the right. The row stays the same, goes up by one or goes down by one. A path never leaves the grid.

Return a list of two counts, `[total, through]`:

- `total` is the number of paths.
- `through` is the number of paths that visit the cell `(a, b)`. The first and last cells of a path count as visited.

Give both counts modulo 1000000007.

The picture shows one path of the third example, which visits the cell `(2, 1)`.

<figure data-figure="question"></figure>

## Constraints
- `1 <= w <= 1000`
- `1 <= h <= 300`
- `0 <= a < w`
- `0 <= b < h`
