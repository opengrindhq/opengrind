You are given a square grid of integers `grid`, with `n` rows and `n` columns.

A diagonal starts in the first row or the first column. It goes one row down and one column right at each step, until it leaves the grid. The main diagonal starts in the top-left corner and ends in the bottom-right corner.

Sort the values on every diagonal:

- On the main diagonal and every diagonal below it, the values never increase as you go down and to the right.
- On every diagonal above the main diagonal, the values never decrease as you go down and to the right.

Every value stays on its own diagonal. Values can repeat.

<figure data-figure="question"></figure>

Return the resulting grid.

## Constraints

- `grid.length == grid[i].length == n`
- `1 <= n <= 10`
- `-10^5 <= grid[i][j] <= 10^5`
