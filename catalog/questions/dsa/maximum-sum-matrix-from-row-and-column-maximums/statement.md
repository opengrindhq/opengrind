You are given two lists, `row_max` and `col_max`. `row_max[i]` is the largest value that must appear in row `i` of a matrix, and `col_max[j]` is the largest value that must appear in column `j`. The matrix has `len(row_max)` rows and `len(col_max)` columns. Every cell is a non-negative integer.

Return the largest possible sum of all cells over all matrices that match both lists exactly. If no matrix matches both lists, return `-1`.

## Constraints

- `1 <= len(row_max), len(col_max) <= 10^5`
- `0 <= row_max[i] <= 10^4` and `0 <= col_max[j] <= 10^4`
