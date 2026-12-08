A row of `n` bits is numbered from 1 to `n`, and every bit starts at 0. The array `flips` lists the bits in the order they are switched on: at step `i`, the bit at position `flips[i - 1]` turns to 1. A bit never turns back to 0.

After a step, the row is lined up when its first `i` bits are all 1 and every bit after them is 0, where `i` is the number of steps taken so far.

Return how many steps leave the row lined up.

## Constraints

- `n == flips.length`
- `1 <= n <= 5 * 10^4`
- Every value from 1 to `n` appears in `flips` exactly once.
