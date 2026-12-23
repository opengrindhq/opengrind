You are given `grid`, a grid of `m` rows and `n` columns. Each cell is `0` for sea or `1` for land.

A walk moves from a land cell to the land cell directly above, below, left or right of it. It never moves diagonally. From a land cell on the outer edge, a walk can also step off the grid.

Return how many land cells have no walk that leaves the grid. If every land cell has one, or there is no land, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `m == grid.length`
- `n == grid[r].length`
- `1 <= m, n <= 500`
- `grid[r][c]` is `0` or `1`.
