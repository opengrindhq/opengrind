Place queens on an `n` by `n` chessboard. Queen `i` stands on row `rows[i]` and column `cols[i]`, both counted from 1. No two queens share a square.

Two queens attack each other when they share a row, a column, or a diagonal. A diagonal runs from upper-left to lower-right, and an anti-diagonal runs from upper-right to lower-left. Other queens do not block an attack.

Count the pairs of queens that attack each other. Each pair is counted once. Return that count modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 10^6`
- `1 <= rows.length <= 10^5`, and `cols` has the same length as `rows`
- `1 <= rows[i], cols[i] <= n`
- No two queens share a square.
