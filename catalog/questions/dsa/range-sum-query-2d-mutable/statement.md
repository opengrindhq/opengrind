You are given a grid of integers with `m` rows and `n` columns, and its cells change over time. Build a class `NumMatrix` that supports two operations:

- `update(row, col, val)` sets the cell at `row` and `col` to `val`. It replaces the old value; it does not add to it.
- `sum_region(row1, col1, row2, col2)` returns the sum of all cells in the rectangle whose top left corner is `(row1, col1)` and whose bottom right corner is `(row2, col2)`. Both corners are included.

The constructor takes the starting grid. Updates and queries can come in any mix, so both operations must stay quick even after many calls.

## Constraints

- `1 <= m, n <= 200`
- `-1000 <= matrix[i][j] <= 1000` for the starting grid
- `0 <= row < m` and `0 <= col < n` for `update`
- `-1000 <= val <= 1000` for `update`
- `0 <= row1 <= row2 < m` and `0 <= col1 <= col2 < n` for `sum_region`
- At most `5000` calls in total are made to `update` and `sum_region`.
