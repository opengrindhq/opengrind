A tray of oranges is given as a grid. Each cell is one of three things:

- `0`: an empty cell,
- `1`: a fresh orange,
- `2`: a rotten orange.

Every minute, each fresh orange directly above, below, left or right of a rotten one goes rotten too. All the changes in a minute happen together, so an orange that has just rotted passes the rot on from the next minute.

<figure data-figure="question"></figure>

Return the number of minutes until no fresh orange is left.

- If there are no fresh oranges at the start, return `0`.
- If some fresh orange never rots, return `-1`.

## Constraints

- `m == grid.length` and `n == grid[i].length`
- `1 <= m, n <= 10`
- Each `grid[i][j]` is `0`, `1` or `2`.
