A square grid has `N` rows and `N` columns of non-negative integers, where `N` is odd. Its center cell is at row `N // 2` and column `N // 2`.

A path starts on one of the four corner cells and then makes jumps. From a cell holding the value `v`, one jump moves exactly `v` cells up, down, left or right. A jump must stay inside the grid. Cells passed over during a jump don't count. A cell holding 0 can't be left.

A path may never land on the same cell twice, and the starting corner counts as landed on. A path ends as soon as it lands on the center cell, so it can't jump on from there.

Return the number of paths that start on any corner and end on the center cell.

## Constraints

- `N` is odd, and `3 <= N <= 5`
- `0 <= grid[i][j] <= 9`
