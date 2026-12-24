You get a grid of integers that never changes. Answer many queries about it. Each query names a rectangle and asks for the sum of the values inside it.

Implement the class `NumMatrix`:

- `NumMatrix(matrix, matrix_row_size, matrix_col_size)` stores the grid, which has `matrix_row_size` rows and `matrix_col_size` columns.
- `sum_region(row1, col1, row2, col2)` returns the sum of a rectangle. Its top-left corner is at row `row1`, column `col1`. Its bottom-right corner is at row `row2`, column `col2`. Both corners are included, so a rectangle can be a single cell.

Rows and columns are counted from 0. Each `sum_region` call must run in O(1) time.

The picture below shows the first example, with the rectangle each call asks about.

<figure data-figure="question"></figure>

## Constraints

- `1 <= matrix_row_size, matrix_col_size <= 200`
- `-10^4 <= matrix[i][j] <= 10^4`
- `0 <= row1 <= row2 < matrix_row_size`
- `0 <= col1 <= col2 < matrix_col_size`
- At most `10^4` calls are made to `sum_region`.
