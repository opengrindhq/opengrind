You are given a grid with `m` rows and `n` columns, numbered from 0. Each cell holds a whole number, 0 or more: the longest jump you may make from that cell.

You start at the top-left cell and want to reach the bottom-right cell. From a cell holding `v`, one move takes you to any cell in the same row up to `v` columns to the right, or to any cell in the same column up to `v` rows below. The cells you jump over don't matter. A cell holding 0 cannot be left.

<figure data-figure="question"></figure>

Return the fewest cells on a path from the start to the finish, counting both ends. If the finish cannot be reached, return -1.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- `0 <= grid[i][j] < m * n`
- `grid[m - 1][n - 1] == 0`
