You are given a grid of `m` rows and `n` columns. Each cell holds `0` for safe or `1` for unsafe. You are also given your starting `health`.

You start on the top-left cell and want to reach the bottom-right cell. Each step moves you up, down, left or right to a neighbouring cell.

<figure data-figure="question"></figure>

Each time you step onto a cell, your health drops by that cell's value. The top-left cell counts too: if it is unsafe, you lose health before your first step. Your health must stay at least `1` for the whole walk.

Return `true` if you can reach the bottom-right cell with at least `1` health left, and `false` otherwise.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 50`
- `2 <= m * n`
- `1 <= health <= m + n`
- Each `grid[i][j]` is `0` or `1`.
