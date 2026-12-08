A board has `n` rows and `n` columns, numbered from 0 to `n - 1`. Two rooks attack each other if they share a row or a column.

Some rooks are already on the board. `rooks[i]` is `[row, col]`, the cell of the i-th rook. No two of these rooks share a row or a column.

Place as many new rooks as you can on empty cells so that no two rooks on the board attack each other, old or new. Return the cells of the new rooks, sorted by row and then by column. If more than one placement uses the most new rooks, return the one whose sorted list of cells is smallest in lexicographic order. A cell `(a, b)` comes before `(c, d)` if `a < c`, or if `a = c` and `b < d`.

## Constraints

- `1 <= n <= 10^5`
- `0 <= rooks.length <= n`
- `0 <= row, col < n` for every rook
- No two rooks share a row or a column
