You get a square grid of integers, `matrix`, with `n` rows and `n` columns. Values can be negative.

A falling path starts at any cell in the top row and takes one cell from each row, down to the bottom row. Each step goes to the next row, either straight down or diagonally, one column to the left or right. The path must stay inside the grid.

<figure data-figure="question"></figure>

The sum of a path is the total of its cells. Return the smallest sum of any falling path.

## Constraints

- `n == matrix.length == matrix[i].length`
- `1 <= n <= 100`
- `-100 <= matrix[i][j] <= 100`
