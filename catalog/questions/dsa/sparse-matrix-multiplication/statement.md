Multiply two matrices and return the grid that results. The first matrix has `m` rows and `k` columns, and the second has `k` rows and `n` columns, so the result has `m` rows and `n` columns.

To fill in one cell of the result, take a row of the first matrix and a column of the second. Multiply each pair of values that line up, then add the products together.

Most entries in these inputs are zero, which is why the matrices are described as sparse. The sizes always line up, so you never need to check whether a multiplication is possible.

## Constraints

- The first matrix's row count is `m`, and its column count is `k`.
- The second matrix's row count is `k`, and its column count is `n`.
- Each of `m`, `n` and `k` is at least 1 and at most 100.
- Every entry is an integer from negative 100 to 100.
