Given a non-negative integer `n` and a bit position `i`. Bit 0 is the least significant bit, the one worth 1.

Return a list of five integers, in this order:
1. `1` if bit `i` of `n` is set, otherwise `0`.
2. `n` with bit `i` set to 1.
3. `n` with bit `i` cleared to 0.
4. `n` with bit `i` flipped.
5. The number of set bits in `n`.

Bits other than bit `i` stay the same in items 2 to 4.

## Constraints

- `0 <= n <= 10^9`
- `0 <= i <= 30`
