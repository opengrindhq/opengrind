A gold mine is a grid with `N` rows and `M` columns. Cell `mine[r][c]` holds the gold in row `r`, column `c`, a whole number of kilograms.

A miner starts in the first column, in any row he likes. Each step he moves to the next column, and his row changes by at most one: he goes right-up, straight right, or right-down. He stops once he reaches the last column.

Return the most gold he can collect along one such path, counting every cell he passes through, including the starting cell.

## Constraints

- `1 <= N <= 100`
- `1 <= M <= 100`
- `0 <= mine[r][c] <= 10^5`
