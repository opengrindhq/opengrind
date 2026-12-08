A kitchen tray holds a grid of cells. Each cell is one of three things:

- `0`: an empty cell,
- `1`: a fresh orange,
- `2`: a rotten orange.

Every minute, each fresh orange that shares an edge with a rotten orange goes rotten. All the changes in one minute happen together, so an orange that rots during a minute only passes the rot on in the next minute.

Return how many minutes pass until no fresh orange is left. If there are no fresh oranges to begin with, return `0`. If some fresh orange can never be reached by the rot, return `-1`.

## Constraints

- `m == grid.length` and `n == grid[i].length`
- `1 <= m, n <= 10`
- Each `grid[i][j]` is `0`, `1` or `2`.
