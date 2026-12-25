A matrix of non-negative integers is hidden from you. You only know the total of each row, `row_sum`, and the total of each column, `col_sum`.

<figure data-figure="question"></figure>

Return a matrix of non-negative integers with those totals. It has one row for each entry of `row_sum` and one column for each entry of `col_sum`. Row `i` must add up to `row_sum[i]`, and column `j` must add up to `col_sum[j]`.

At least one such matrix always exists. If there are several, return any of them.

## Constraints

- `1 <= row_sum.length, col_sum.length <= 500`
- `0 <= row_sum[i], col_sum[i] <= 10^8`
- `sum(row_sum) == sum(col_sum)`
