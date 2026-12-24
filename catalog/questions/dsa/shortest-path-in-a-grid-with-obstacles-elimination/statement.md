You are given a grid with `m` rows and `n` columns. Each cell is empty (`0`) or an obstacle (`1`).

You start at the top-left cell and want to reach the bottom-right cell. Each step goes up, down, left or right to a neighbouring cell. You may step onto an obstacle by removing it, which uses one of your `k` removals. That step counts like any other.

<figure data-figure="question"></figure>

Return the fewest steps needed, using at most `k` removals. If you can't reach the bottom-right cell, return `-1`. In a grid of one cell you are already there, so the answer is `0`.

## Constraints

- `1 <= m, n <= 40`
- `1 <= k <= m * n`
- Each `grid[i][j]` is `0` or `1`.
- `grid[0][0] = 0` and `grid[m - 1][n - 1] = 0`
