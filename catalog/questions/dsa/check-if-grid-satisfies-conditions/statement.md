You get a rectangle of digits, `grid`, with `m` rows and `n` columns. Rows and columns are numbered from 0, starting at the top left.

Each cell must pass two checks:

- If a cell sits directly above another cell, the two must hold the same value.
- If a cell sits directly to the left of another cell, the two must hold different values.

A cell on the bottom row has no cell below it, so only the second check applies to it there. A cell in the last column has no cell to its right, so only the first check applies to it there.

Return true if every cell passes its checks, and false otherwise.

## Constraints

- `1 <= m, n <= 10`
- `0 <= grid[i][j] <= 9`
