A table starts with the single symbol `0` in row 1. Each later row is made from the row above it, by replacing every `0` with `01` and every `1` with `10`.

Given two integers `n` and `k`, return the symbol at position `k` of row `n`, which is `0` or `1`. Rows and positions are both counted from 1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 30`
- `1 <= k <= 2^(n-1)`, the length of row `n`
