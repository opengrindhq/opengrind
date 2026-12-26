You get an `m x n` grid of integers `mat`. A diagonal starts at a cell in the first row or the first column. It steps one row down and one column to the right each time, until it leaves the grid.

Sort the values on every diagonal, so that they never go down from its top-left end to its bottom-right end. Equal values stay next to each other. Every value stays on its own diagonal.

<figure data-figure="question"></figure>

Return the resulting grid.

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 100`
- `1 <= mat[i][j] <= 100`
