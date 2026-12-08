A grid has `rows` rows and `cols` columns. Rows and columns are counted from 0. You are given the position of a center cell, `r_center` and `c_center`.

The distance between two cells is the number of steps needed to walk from one to the other, moving one cell up, down, left or right at a time. So the distance from `(r1, c1)` to `(r2, c2)` is the row gap plus the column gap.

Return every cell of the grid as a pair `[row, col]`, ordered by distance from the center, nearest first. Cells at the same distance may appear in any order.

## Constraints

- `1 <= rows, cols <= 100`
- `0 <= r_center < rows`
- `0 <= c_center < cols`
