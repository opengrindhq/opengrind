You get a grid with `m` rows and `n` columns. Its cells hold every whole number from `0` to `m * n - 1`, each exactly once. You also get `move_cost`, a table that prices each step.

A walk starts on any cell of the top row. From a cell in row `r`, it steps down into row `r + 1` and may land in any column of that row. It stops as soon as it reaches the bottom row, and it cannot step from the bottom row.

The cost of a walk is the sum of the values of the cells it visits, plus the cost of each step. A step off a cell whose value is `v`, landing in column `j` of the next row, costs `move_cost[v][j]`.

Return the smallest cost of any walk.

## Constraints

- `2 <= m <= 50`
- `2 <= n <= 50`
- Every value from `0` to `m * n - 1` appears exactly once in `grid`
- `move_cost` has `m * n` rows, and each row has `n` numbers
- `1 <= move_cost[i][j] <= 100`
