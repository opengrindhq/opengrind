You are given a grid. Each cell holds `X`, `Y` or `.`.

Count the submatrices that meet all three rules:

- it contains the top-left cell, `grid[0][0]`
- it holds as many `X` cells as `Y` cells
- it holds at least one `X`

A submatrix is a solid block of neighbouring rows and columns, down to a single cell. Return the count, which is 0 when no submatrix fits.

The picture shows every submatrix of the first example that contains the top-left cell.

<figure data-figure="question"></figure>

## Constraints

- The grid has 1 to 1000 rows and 1 to 1000 columns, and every row has the same length.
- Each cell is `X`, `Y` or `.`.
