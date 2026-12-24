You are given an `n` by `n` grid of whole numbers. Read a row from left to right, and a column from top to bottom.

A row and a column form an equal pair when they hold the same numbers in the same order. Any row can pair with any column.

<figure data-figure="question"></figure>

Return the number of equal pairs. Each pair is one row and one column, so two identical rows count separately, and so do two identical columns. If nothing matches, return `0`.

## Constraints

- `n == grid.length == grid[i].length`
- `1 <= n <= 200`
- `1 <= grid[i][j] <= 10^5`
