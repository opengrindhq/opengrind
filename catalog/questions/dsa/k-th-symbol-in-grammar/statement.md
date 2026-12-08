Start with a table whose first row holds the single symbol `0`. Each later row is built from the row above it: every `0` becomes `01`, and every `1` becomes `10`. The table has `n` rows, counted from 1.

Return the symbol in position `k` of row `n`. Positions are also counted from 1.

## Constraints

- `1 <= n <= 30`
- `1 <= k <= 2^(n-1)`
