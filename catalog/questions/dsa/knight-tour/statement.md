A knight stands on the top-left square of a board with `n` rows and `m` columns. Rows are numbered from 0 to `n - 1` and columns from 0 to `m - 1`, so the knight starts at `(0, 0)`.

In one jump, a knight moves 2 squares along a row or a column, and then 1 square to the side. It must land on the board. The squares it passes over don't count as visited.

Find a path of jumps that visits every square exactly once. Write a label on each square: 1 on the start, 2 on the square after it, and so on up to `n * m`.

Return the labels as `n` rows of `m` integers. Any valid path is accepted. If no path from `(0, 0)` visits every square, return `n` rows of `m` integers that are all -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 8`
- `1 <= m <= 8`
