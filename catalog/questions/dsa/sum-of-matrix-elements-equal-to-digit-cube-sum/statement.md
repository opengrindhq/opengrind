You are given a matrix of positive integers with `m` rows and `n` columns. Some of its cells may be special.

A cell is special when its value equals the sum of the cubes of its own digits. For example, 153 is special, because `1 + 125 + 27 = 153`.

Rows and columns are numbered from 0, starting at the top row and the left column. A special cell in row `i` and column `j` adds `i * i + j * j` to the total. Its value is not added.

Return the total. It can be 0, because a special cell in row 0, column 0 adds 0. If no cell is special, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m <= 100`
- `1 <= n <= 50`
- `1 <= matrix[i][j] <= 10^9`
