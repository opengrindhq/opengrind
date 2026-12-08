A farmer has a rectangular plot of `m` rows and `n` columns, split into unit cells. Each cell is fertile (1) or barren (0). Cells outside the plot count as barren.

A pyramid is a set of at least two cells, all fertile, with an apex at row `r`, column `c` and a height `h`. For each `t` from 0 to `h` - 1, it covers the cells in row `r + t` from column `c - t` to column `c + t`. Its height `h` is the number of rows it covers.

An inverse pyramid is the same shape turned upside down. Its apex is at row `r` and, for each `t` from 0 to `h` - 1, it covers the cells in row `r - t` from column `c - t` to column `c + t`.

Return the number of pyramids plus the number of inverse pyramids that fit in the plot. Count each one by its apex and height.

## Constraints

- 1 <= `m`, `n` <= 1000
- 1 <= `m` * `n` <= 10^5
- Each value of `grid[i][j]` is 0 or 1.
