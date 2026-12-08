You are given a binary matrix. Every cell holds a 0 or a 1, and every row is sorted, so its zeros come before its ones. You cannot see the matrix. You can use only two methods on it:

- `dimensions()` returns the number of rows and the number of columns, in that order.
- `get(row, col)` returns the value of one cell, 0 or 1. Rows and columns are numbered from 0.

Return the index of the leftmost column that holds at least one 1. If no cell holds a 1, return -1.

Your solution may call `get` at most 1000 times.

## Constraints

- The matrix has at least one row and at least one column, and at most 100 of each.
- Each cell is 0 or 1.
- Each row is sorted, with its zeros before its ones.
- `get` is called at most 1000 times.
