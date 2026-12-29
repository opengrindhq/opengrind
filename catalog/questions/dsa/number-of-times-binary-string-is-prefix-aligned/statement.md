A row has `n` bits, numbered 1 to `n`. Every bit starts at 0.

The array `flips` gives the order in which the bits are switched on. Step `i` turns the bit at position `flips[i - 1]` to 1, for `i` from 1 to `n`. A bit that is on stays on.

The row is lined up after step `i` when its first `i` bits are all 1 and every bit after them is 0.

<figure data-figure="question"></figure>

Return how many steps leave the row lined up.

## Constraints

- `n == flips.length`
- `1 <= n <= 5 * 10^4`
- Every value from 1 to `n` appears in `flips` exactly once.
