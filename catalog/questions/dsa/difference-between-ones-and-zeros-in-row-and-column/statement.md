You are given a grid with `m` rows and `n` columns. Every cell holds a 0 or a 1.

Give each cell a score. The score is the number of ones in its row, plus the number of ones in its column, minus the number of zeros in its row, minus the number of zeros in its column. The cell itself counts in both its row and its column.

<figure data-figure="question"></figure>

Return the grid of scores, which can be negative, with the same number of rows and columns as the input.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- Every cell is 0 or 1.
