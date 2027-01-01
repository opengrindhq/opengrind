You are given `matrix`, a grid of `m` rows and `n` columns. Each cell holds a coin (`1`) or nothing (`0`).

You can collect any coin on the outer boundary: the first row, the last row, the first column or the last column. After that, you can also collect any coin directly above, below, left or right of a coin you have already collected. Coins that touch only at a corner don't count as next to each other. Keep collecting for as long as you can.

Return the most coins you can collect. If you can't collect any, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `m == matrix.length`
- `n == matrix[r].length`
- `1 <= m, n <= 400`
- `matrix[r][c]` is `0` or `1`.
