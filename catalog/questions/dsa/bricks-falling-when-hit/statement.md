You have a grid of cells. A cell holding `1` is a brick, and a cell holding `0` is empty. Row 0 is the top row. Every brick in the grid starts out stable.

A brick is stable when it touches the top row directly, or when at least one of its four neighbours (up, down, left or right) is a stable brick. Otherwise it is unstable.

You also get a list of hits, applied in order. A hit names a cell. If that cell holds a brick, the brick is removed. Right after that, every brick that is no longer stable falls, and falling bricks are removed at once. A falling brick does not hold up any other brick. A hit on an empty cell does nothing.

For each hit, in order, return how many bricks fell because of that hit.

## Constraints

- `m == grid.length`, `n == grid[i].length`
- `1 <= m, n <= 200`
- Each `grid[i][j]` is 0 or 1.
- Every brick in the starting grid is stable.
- `1 <= hits.length <= 4 * 10^4`
- Each hit is `[row, col]` with `0 <= row < m` and `0 <= col < n`.
- All hits are different cells.
