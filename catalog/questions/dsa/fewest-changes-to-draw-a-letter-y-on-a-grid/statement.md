You get a square grid with an odd number of rows and columns, `n`. Each cell holds 0, 1 or 2.

Some cells make up a letter Y:

- the cells on the diagonal running from the top-left corner down to the centre cell,
- the cells on the diagonal running from the top-right corner down to the centre cell,
- the cells in the centre column, from the centre cell down to the bottom row.

Every other cell is background.

The letter is written on the grid when all Y cells hold the same value, all background cells hold the same value, and those two values are different.

In one operation you can change any single cell to 0, 1 or 2. Return the smallest count of cell changes that leaves a Y standing on the grid.

## Constraints

- `3 <= n <= 49`, and `n` is odd
- `grid` has `n` rows of `n` values each
- `0 <= grid[r][c] <= 2`
