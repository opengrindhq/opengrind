You are given an integer `n` and a count `k`. Write `n` in binary. Toggle its rightmost `k` bits: each 0 among them becomes 1, and each 1 becomes 0. Bits that are not toggled stay as they are.

The rightmost bit is the least significant one. A position above the top bit of `n` counts as a 0, so it gets toggled too when `k` reaches it.

Return the integer that results.

## Constraints

- `1 <= n <= 10^9`
- `1 <= k <= 31`
