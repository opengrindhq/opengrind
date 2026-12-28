You get a grid `matrix` of 0s and 1s with `m` rows and `n` columns.

You may put the columns in any order you like. A column moves as a whole, and the rows stay where they are.

After reordering, find a rectangle that holds only 1s. Its sides run along the rows and columns. Return the largest area such a rectangle can have, which is the number of cells it covers. If the grid has no 1, return 0.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m * n <= 10^5`
- `matrix[i][j]` is 0 or 1.
