There are queens on an `n` by `n` chessboard. Queen `i` stands on row `rows[i]` and column `cols[i]`, both counted from 1. No two queens share a square.

Two queens attack each other when they stand on the same row, the same column or the same slanted line. Slanted lines run both ways: down to the right (a diagonal) and down to the left (an anti-diagonal). A queen standing between two others does not block them.

Count the pairs of queens that attack each other, each pair once. Return the count modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^6`
- `1 <= rows.length <= 10^5`, and `cols` has the same length as `rows`
- `1 <= rows[i], cols[i] <= n`
