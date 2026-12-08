You are given an `n` by `n` grid of whole numbers. Row `i` is the list of numbers in the `i`th row, read from left to right. Column `j` is the list of numbers in the `j`th column, read from top to bottom.

A row and a column form a pair when they hold the same numbers in the same order.

Return the number of row and column pairs that are equal. A pair is a choice of one row and one column, so rows with identical contents count separately, and so do columns.

## Constraints

- `n == grid.length == grid[i].length`
- `1 <= n <= 200`
- `1 <= grid[i][j] <= 10^5`
