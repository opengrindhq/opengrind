You do not know the cells of a matrix of non-negative integers. You only know the total of each row, `row_sum`, and the total of each column, `col_sum`.

Return any matrix of non-negative integers with those row and column totals. The matrix has one row per entry of `row_sum` and one column per entry of `col_sum`: row `i` must add up to `row_sum[i]`, and column `j` must add up to `col_sum[j]`. A valid matrix is guaranteed to exist. Any valid matrix is accepted.

## Constraints

- `1 <= row_sum.length, col_sum.length <= 500`
- `0 <= row_sum[i], col_sum[i] <= 10^8`
- `sum(row_sum) == sum(col_sum)`
