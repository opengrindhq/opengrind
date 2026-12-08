Given a matrix of positive integers with `m` rows and `n` columns, find the cells that hold a special value.

Rows and columns are numbered from 0, starting at the top row and the left column. A value is special when it equals the total of the cubes of its own digits. For each special cell in row `i` and column `j`, add `i * i + j * j` to the answer.

Return the total. If no cell is special, return -1.

## Constraints

- `1 <= m <= 100`
- `1 <= n <= 50`
- `1 <= matrix[i][j] <= 10^9`
