You get a `grid` of integers with `m` rows and `n` columns.

A block of `k` rows and `k` columns is a **magic square** when every row, every column and both diagonals of the block have the same sum. Numbers may repeat. A single cell is always a magic square, with `k = 1`.

A block takes `k` rows and `k` columns that are next to each other, exactly as they stand in the grid. You can't rotate it, flip it or move its numbers.

<figure data-figure="question"></figure>

Return the largest `k` for which the grid holds a magic square of `k` rows and `k` columns.

## Constraints

- `1 <= m, n <= 50`
- `1 <= grid[i][j] <= 10^6`
