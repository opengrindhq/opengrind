Multiply the matrix `mat1` by the matrix `mat2`, and return the matrix you get.

`mat1` has `m` rows and `k` columns. `mat2` has `k` rows and `n` columns. The answer has `m` rows and `n` columns.

The cell in row `i` and column `j` of the answer comes from row `i` of `mat1` and column `j` of `mat2`. Multiply the first number of that row by the first number of that column, the second by the second, and so on. The cell is the sum of those products.

The matrices are sparse: usually, most of their entries are zero. The sizes always fit, so you don't need to check them.

<figure data-figure="question"></figure>

## Constraints

- `m`, `n` and `k` are each from 1 to 100.
- Every entry is an integer from -100 to 100.
