There are `n` children. Child `i` has happiness `happiness[i]`, and two children can have the same happiness. You pick `k` of them, one per turn, in any order you like.

On each turn, pick one child who has not been picked yet and collect that child's happiness as it is now. Then every child who has not been picked loses 1 happiness. A child at 0 stays at 0.

Return the largest total happiness you can collect in `k` turns. The total may not fit in a 32-bit integer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n == happiness.length <= 2 * 10^5`
- `1 <= k <= n`
- `1 <= happiness[i] <= 10^8`
