You get `grid`, a grid of `0`s and `1`s. A `0` is land and a `1` is water.

Land cells that touch side to side or up and down belong to the same island. Cells that touch only at a corner are not joined.

An island is closed when none of its cells is in the first or last row, or the first or last column.

Return the number of closed islands. If there are none, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= grid.length, grid[0].length <= 100`
- Every row has the same length.
- Every `grid[i][j]` is `0` or `1`.
