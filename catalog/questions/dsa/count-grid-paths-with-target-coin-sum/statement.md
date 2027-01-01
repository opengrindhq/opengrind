You are given `grid`, where each cell holds a number of coins, and a target `k`.

A path starts in the top-left cell and ends in the bottom-right cell. Each step moves one cell right or one cell down. The path collects the coins of every cell it visits, including the first and the last.

<figure data-figure="question"></figure>

Return how many paths collect exactly `k` coins in total. The count can be very large, so return it modulo 1000000007. If no path collects exactly `k`, return 0.

## Constraints

- `grid` has `n` rows and `m` columns, with `1 <= n, m <= 60`.
- `0 <= grid[i][j] <= 50` for every cell.
- `0 <= k <= 500`.
