A binary matrix has `N` rows and `M` columns. Every cell holds 0 or 1. You are given the matrix as a list of rows, all of the same length.

The coverage of a zero is the number of 1s that sit directly next to it, above, below, left or right. Cells outside the matrix don't count.

Return the sum of the coverage of every zero in the matrix. If the matrix has no zeros, return 0.

## Constraints

- `1 <= N, M <= 1000`
- Each element is 0 or 1
