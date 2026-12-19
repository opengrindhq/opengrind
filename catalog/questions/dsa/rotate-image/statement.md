You are given an `n` by `n` grid of integers. Row 0 is the top row and column 0 is the left column. Values may repeat.

Turn the grid a quarter turn clockwise. The left column, read from the bottom up, becomes the top row, so the value in the bottom-left corner ends up in the top-left corner.

<figure data-figure="question"></figure>

Change the grid you were given and return nothing. Do not build a second grid to hold the result.

## Constraints

- `n == matrix.length == matrix[i].length`
- `1 <= n <= 20`
- `-1000 <= matrix[i][j] <= 1000`
