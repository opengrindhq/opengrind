You are given a binary matrix `grid` with `m` rows and `n` columns. Rows and columns are numbered from 0. Each cell holds 0 or 1.

A set of rows is chosen by row index. The set is balanced when it is not empty and, for every column, the number of ones in that column across the chosen rows is at most `floor(k / 2)`, where `k` is the number of chosen rows.

Return the row indices of a balanced set, sorted in ascending order. If more than one balanced set exists, any of them is accepted. If no balanced set exists, return an empty list.

Rows that happen to be equal are still separate rows. Each one has its own index.

## Constraints

- `1 <= m <= 10^4`
- `1 <= n <= 5`
- Each `grid[i][j]` is 0 or 1.
