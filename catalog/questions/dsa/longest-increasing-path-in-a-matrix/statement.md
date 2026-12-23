You are given a grid of integers, `matrix`, with `m` rows and `n` columns. A path starts at any cell. Each step moves one cell up, down, left or right, to a cell with a strictly larger number.

<figure data-figure="question"></figure>

Steps can't be diagonal or go off the edge of the grid. A step to an equal number isn't allowed.

Return the number of cells in the longest path. A single cell counts as a path of length 1.

## Constraints

- `m == matrix.length` and `n == matrix[i].length`
- `1 <= m, n <= 200`
- `0 <= matrix[i][j] <= 2^31 - 1`
