Build a family of binary strings, one per round. The first string, `T1`, is `"0"`. Each later string `Ti` is made from the one before it, `T(i-1)`: write `T(i-1)`, then a single `"1"`, then a copy of `T(i-1)` read backwards with every bit flipped: `0` becomes `1` and `1` becomes `0`.

Given `n` and `k`, return the bit at position `k` of `Tn`. Positions count from 1 at the left. Return the bit as the one-character string `"0"` or `"1"`. The position always exists.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 20`
- `1 <= k <= 2^n - 1`
