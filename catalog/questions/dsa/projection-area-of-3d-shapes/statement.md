You are given an `n` by `n` grid of towers. Cell `(i, j)` holds `grid[i][j]` unit cubes stacked on top of each other. A cell with `0` holds no cubes.

Light the whole figure from three directions, and each direction casts a flat shadow:

- From above, every cell that holds at least one cube shows one unit square.
- From the front, each row of the grid shows one strip. Its height is the tallest tower in that row.
- From the side, each column of the grid shows one strip. Its height is the tallest tower in that column.

Return the total area of the three shadows added together.

## Constraints

- `grid` is square: every row has `n` cells, where `n` is `grid.length`
- `1 <= n <= 50`
- `0 <= grid[i][j] <= 50`
