You are given two strings, `start` and `result`, of the same length. They hold only the characters `L`, `R` and `X`.

One move swaps two neighbouring characters of `start`. Only two swaps are allowed:

- `XL` becomes `LX`, so the `L` moves one place to the left.
- `RX` becomes `XR`, so the `R` moves one place to the right.

<figure data-figure="question"></figure>

Return `true` if some number of moves turns `start` into `result`, and `false` otherwise. If the two strings are already the same, no move is needed, so the answer is `true`.

## Constraints

- `1 <= start.length <= 10^4`
- `start.length == result.length`
- `start[i]` and `result[i]` are each one of `'L'`, `'R'` or `'X'`
