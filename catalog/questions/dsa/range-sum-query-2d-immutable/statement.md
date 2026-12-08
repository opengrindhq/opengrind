You get a grid of integers that never changes. Answer many questions about it, each asking for the total of the values inside a rectangle.

Implement the class `NumMatrix`:

- `NumMatrix(matrix, matrix_row_size, matrix_col_size)` stores the grid. The grid has `matrix_row_size` rows and `matrix_col_size` columns.
- `sum_region(row1, col1, row2, col2)` returns the total of the values in the rectangle whose top-left corner is at row `row1`, column `col1`, and whose bottom-right corner is at row `row2`, column `col2`. Both corners are included.

Each `sum_region` call must run in O(1) time.

## Constraints

- `1 <= matrix_row_size, matrix_col_size <= 200`
- `-10^4 <= matrix[i][j] <= 10^4`
- `0 <= row1 <= row2 < matrix_row_size`
- `0 <= col1 <= col2 < matrix_col_size`
- At most `10^4` calls are made to `sum_region`.
