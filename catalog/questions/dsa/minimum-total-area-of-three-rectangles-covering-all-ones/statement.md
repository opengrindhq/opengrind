You are given a grid of 0s and 1s, with `grid.length` rows and `grid[i].length` columns.

Choose three rectangles whose sides run straight up-down or left-right. Each rectangle must cover at least one cell. No cell may belong to two rectangles, but the rectangles may touch along an edge.

Every 1 in the grid must lie inside one of the three rectangles. Return the smallest possible sum of the three rectangles' areas.

The grid always contains at least three 1s.

## Constraints

- `1 <= grid.length, grid[i].length <= 30`
- Each value in `grid` is `0` or `1`.
- The grid holds at least three 1s.
