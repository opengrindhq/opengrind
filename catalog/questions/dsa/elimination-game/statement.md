Write the whole numbers from `1` to `n` in a row, in order. Then make passes over the row until one number is left:

- The first pass goes left to right. It removes the first number, then every other number after it.
- The next pass goes right to left. It removes the last number, then every other number before it.
- The passes keep taking turns, left to right and then right to left. Each one works on the numbers that are left.

<figure data-figure="question"></figure>

Return the number that is left at the end. When `n` is `1`, no pass is needed and the answer is `1`.

## Constraints

- `1 <= n <= 10^9`
