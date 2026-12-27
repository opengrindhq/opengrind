A wall of bricks is drawn on a grid. A cell holding `1` is a brick, and a cell holding `0` is empty. Row 0 is the top row.

A brick is stable when it is in the top row, or when a chain of bricks joins it to the top row. Each brick in the chain touches the next one up, down, left or right. Every brick in the starting grid is stable.

You also get `hits`, a list of cells hit one after another. Each hit is `[row, col]`:

- If the cell holds a brick, that brick is removed. Every brick that is no longer stable then falls, and leaves the grid at once.
- If the cell is empty, nothing happens. It may never have held a brick, or its brick may have fallen already.

Return a list with the number of bricks that fell because of each hit, in order. The brick that was hit is removed, not fallen, so it is not counted.

The picture below shows the first example, with what its first hit does.

<figure data-figure="question"></figure>

## Constraints

- `m == grid.length`, `n == grid[i].length`
- `1 <= m, n <= 200`
- Each `grid[i][j]` is 0 or 1.
- `1 <= hits.length <= 4 * 10^4`
- Each hit is `[row, col]` with `0 <= row < m` and `0 <= col < n`.
- All hits are different cells.
