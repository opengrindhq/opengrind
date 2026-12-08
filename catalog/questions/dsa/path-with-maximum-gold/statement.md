A gold mine is a grid. Each cell holds some gold, and some cells hold none.

You may start in any cell that holds gold. From your current cell you may step to one of the four neighbouring cells: up, down, left or right. Every cell you step onto gives you its gold. You may never step onto a cell with no gold, and you may never visit the same cell twice. You may stop whenever you like.

Return the most gold you can collect. If no cell holds gold, return 0.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 15`
- `0 <= grid[i][j] <= 100`
- There are at most 25 cells that hold gold.
