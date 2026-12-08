You are given two strings, `start` and `result`, made only of the characters `L`, `R` and `X`. Both strings have the same length.

In one move you may swap two neighbouring characters, but only in these two cases:

- an `X` directly followed by an `L` may swap, so the `L` moves one place to the left;
- an `R` directly followed by an `X` may swap, so the `R` moves one place to the right.

Return `true` if `start` can be turned into `result` by some sequence of moves, and `false` otherwise.

## Constraints

- `1 <= start.length <= 10^4`
- `start.length == result.length`
- `start[i]` and `result[i]` are each one of `'L'`, `'R'` or `'X'`
