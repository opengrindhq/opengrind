Count the `d`-digit numbers that use only the digits allowed at each position and leave remainder `f` when divided by `e`.

Positions run from `1` (the leftmost digit) to `d`. The digits allowed depend on whether the position itself is a prime number:

- A prime position (2, 3, 5, 7, 11, ...) takes `2`, `3`, `5` or `7`.
- Any other position takes `0`, `1`, `4`, `6`, `8` or `9`. Position 1 is one of these, because 1 is not prime.
- The first digit can't be `0`.

Return the count modulo `10^9 + 7`. If no number fits, return `0`.

The picture shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= d <= 2000`
- `1 <= e <= 100`
- `0 <= f < e`
