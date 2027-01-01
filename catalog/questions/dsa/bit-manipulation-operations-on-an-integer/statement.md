You are given a non-negative integer `n` and a bit position `i`. Positions count from the right of `n` in binary: bit 0 is worth 1, bit 1 is worth 2, and bit `i` is worth `2^i`. A bit is set when it is 1. Positions above the highest 1 of `n` hold 0.

<figure data-figure="question"></figure>

Return a list of five integers, in this order:

1. `1` if bit `i` of `n` is set, otherwise `0`.
2. `n` with bit `i` set to 1.
3. `n` with bit `i` cleared to 0.
4. `n` with bit `i` flipped: 0 becomes 1, and 1 becomes 0.
5. The number of set bits in `n`.

Each item starts from the original `n`, and no other bit changes in items 2 to 4.

## Constraints

- `0 <= n <= 10^9`
- `0 <= i <= 30`
