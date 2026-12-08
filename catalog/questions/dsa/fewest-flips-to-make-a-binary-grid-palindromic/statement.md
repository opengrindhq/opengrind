You get a binary grid with `m` rows and `n` columns. Each cell holds 0 or 1. A row or a column is palindromic when it reads the same forwards and backwards.

You may flip any cells, changing a 0 to a 1 or a 1 to a 0. Return the fewest flips needed to make every row palindromic, or to make every column palindromic. Choose whichever of the two needs fewer flips.

## Constraints

- `1 <= m * n <= 2 * 10^5`
- `m == grid.length` and `n == grid[i].length`
- `0 <= grid[i][j] <= 1`
