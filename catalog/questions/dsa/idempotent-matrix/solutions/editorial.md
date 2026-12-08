## Multiply and compare

Compute the product of `matrix` with itself and compare it with `matrix` entry by entry. Entry (i, j) of the product is the sum over k of `matrix[i][k]` times `matrix[k][j]`. This is correct and the code is short, but the full product takes N cubed multiplications: O(n^3) time and O(1) extra space, since each entry is summed on its own.

## Skip zeros, one row at a time

Build the product one row at a time. For row i, add `matrix[i][k]` times row k of the matrix into a running row, for each k. When `matrix[i][k]` is zero its term is zero, so skip that k. Once row i is finished, compare it with `matrix[i]`. If they differ, return false straight away. If every row matches, return true.

This is still O(n^3) time in the worst case, but zero entries cost nothing, so sparse matrices run fast, and a matrix that is not idempotent usually fails on row 0. The extra space is O(n) for one row of the product.

Walkthrough on example-2, `matrix = [[2, 1], [1, 2]]`:

- Row 0 starts at [0, 0]. For k = 0, `matrix[0][0]` is 2, so add 2 times [2, 1] to get [4, 2]. For k = 1, `matrix[0][1]` is 1, so add [1, 2] to get [5, 4].
- Row 0 of the product is [5, 4], but `matrix[0]` is [2, 1]. They differ, so return false.
