You are given a grid of integers with `m` rows and `n` columns. Values may repeat.

A diagonal runs from cell to cell, one row down and one column right each time, until it reaches the edge of the grid. Every cell lies on exactly one diagonal, and splits it into two sides:

- `up` is the number of distinct values above and to the left of the cell, on its diagonal.
- `down` is the number of distinct values below and to the right of the cell, on its diagonal.

The cell itself is on neither side. A side with no cells has 0 distinct values.

<figure data-figure="question"></figure>

The answer for a cell is the absolute difference of `up` and `down`. Return the grid of answers, the same size as the input.

## Constraints

- `1 <= m, n <= 50`, where `m` is the number of rows and `n` is the number of columns
- `1 <= grid[i][j] <= 50`
