You get a binary grid with `m` rows and `n` columns. Each cell holds 0 or 1. A row or a column is palindromic when it reads the same forwards and backwards. A line of one cell always does.

One flip changes one cell, from 0 to 1 or from 1 to 0.

<figure data-figure="question"></figure>

Return the fewest flips that make every row palindromic or every column palindromic. Only one of the two has to hold, so choose the one that needs fewer flips.

## Constraints

- `1 <= m * n <= 2 * 10^5`
- `m == grid.length` and `n == grid[i].length`
- `0 <= grid[i][j] <= 1`
