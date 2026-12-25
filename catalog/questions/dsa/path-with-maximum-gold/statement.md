A gold mine is a grid. Each cell holds some gold, or none.

Choose any cell with gold and start walking there. Each step goes to a neighbouring cell: up, down, left or right. You may only step onto cells that hold gold, and you may never visit the same cell twice. You may stop whenever you like.

You collect all the gold in every cell you visit, the first one included.

<figure data-figure="question"></figure>

Return the most gold one walk can collect. If no cell holds gold, return 0.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 15`
- `0 <= grid[i][j] <= 100`
- At most 25 cells hold gold.
