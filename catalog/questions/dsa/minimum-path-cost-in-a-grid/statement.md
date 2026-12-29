You get a grid with `m` rows and `n` columns. Its cells hold every whole number from `0` to `m * n - 1`, each exactly once. You also get `move_cost`, a table with the price of each step.

A walk starts on any cell of the top row. Each step goes down one row and may land in any column. The walk ends when it reaches the bottom row.

A walk pays for two things:

- **Each cell it visits** costs its value.
- **Each step** has a price. Leaving a cell with value `v` and landing in column `j` of the next row costs `move_cost[v][j]`.

<figure data-figure="question"></figure>

Return the smallest total cost of any walk.

## Constraints

- `2 <= m <= 50`
- `2 <= n <= 50`
- Every value from `0` to `m * n - 1` appears exactly once in `grid`
- `move_cost` has `m * n` rows, and each row has `n` numbers
- `1 <= move_cost[i][j] <= 100`
