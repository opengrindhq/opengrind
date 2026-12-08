You get a grid of `0`s and `1`s. A `0` is land and a `1` is water.

Two land cells belong to the same island when you can move from one to the other by steps up, down, left or right, staying on land. Diagonal steps do not count.

An island is closed when none of its cells sits on the outer edge of the grid, so it is completely surrounded by water.

Return the number of closed islands.

## Constraints

- `1 <= grid.length, grid[0].length <= 100`
- Every `grid[i][j]` is `0` or `1`.
