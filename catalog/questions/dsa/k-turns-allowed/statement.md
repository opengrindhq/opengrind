You are given the size of a grid: `n` rows and `m` columns, and a limit `k`.

Count the paths from the top-left cell to the bottom-right cell. A path may only move one cell right or one cell down at a time, and it must stay inside the grid.

A turn is a change of direction at a cell along the path: the path arrives at the cell moving right and leaves moving down, or arrives moving down and leaves moving right. Only paths with at most `k` turns count.

<figure data-figure="question"></figure>

Return the number of such paths, modulo 1000000007. If the grid is one cell, the path that stays on that cell is the only path, and it makes no turns.

## Constraints

- `1 <= n <= 50`
- `1 <= m <= 50`
- `1 <= k <= 100`
