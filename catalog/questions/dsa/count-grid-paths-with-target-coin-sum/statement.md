Walk a grid of coin counts from the top-left cell to the bottom-right cell.
Each step moves one cell right or one cell down.
Every cell the walk visits, including the first and the last, adds its coins to the total.

Count the walks whose total is exactly `k`. Return that count modulo 1000000007, since it can be very large.

## Constraints

- `grid` has `n` rows and `m` columns, with `1 <= n, m <= 60`.
- `0 <= grid[i][j] <= 50` for every cell.
- `0 <= k <= 500`.
- Return the count modulo 1000000007.
