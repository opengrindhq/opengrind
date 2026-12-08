You get a square grid of integers, `matrix`, with `n` rows and `n` columns.

A falling path starts on any cell in the top row. From each cell it steps down to the next row: straight below, or diagonally down and to the left or right. A path must stay inside the grid. Its sum is the total of the values of the cells it visits, one cell per row.

Return the smallest sum of any falling path.

## Constraints

- `n == matrix.length == matrix[i].length`
- `1 <= n <= 100`
- `-100 <= matrix[i][j] <= 100`
