There are `n` children standing in a queue. Child `i` has happiness `happiness[i]`. You want to choose `k` of them, one per turn, over `k` turns.

On each turn you pick one child who has not been picked yet. The picked child's happiness is what you collect for that child. Then every child who is still not picked loses 1 happiness. A child's happiness never drops below 0, so a child at 0 stays at 0.

Return the largest total happiness you can collect from the `k` picks.

## Constraints

- `1 <= n == happiness.length <= 2 * 10^5`
- `1 <= k <= n`
- `1 <= happiness[i] <= 10^8`
