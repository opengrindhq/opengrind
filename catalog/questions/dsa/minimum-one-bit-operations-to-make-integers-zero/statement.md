Given an integer `n`, written in binary with bit 0 as the rightmost bit, turn it into 0 by making moves. Each move is one of these:

- Flip bit 0.
- Flip bit `i`, for some `i` from 1 up, when bit `i - 1` is 1 and every bit below bit `i - 1` is 0.

Return the fewest moves that turn `n` into 0.

## Constraints

- `0 <= n <= 10^9`
