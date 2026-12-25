A gold mine is a grid, `mine`, with `N` rows and `M` columns. Cell `mine[r][c]` holds the gold in row `r`, column `c`, a whole number of kilograms. It can be 0.

A miner starts at any cell of the first column. Each step takes him to the next column, and his row stays the same or changes by one: he goes right-up, straight right or right-down. He can't leave the grid. He stops in the last column.

<figure data-figure="question"></figure>

He collects the gold of every cell on his path, the starting cell included. Return the most gold he can collect.

## Constraints

- `1 <= N <= 100`
- `1 <= M <= 100`
- `0 <= mine[r][c] <= 10^5`
