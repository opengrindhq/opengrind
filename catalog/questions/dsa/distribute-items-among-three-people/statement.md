Split `n` identical items among three people, numbered 1, 2 and 3. Every person must get at least one item, and all `n` items must be handed out.

A split is the triple of counts (a, b, c). It counts only when exactly one person holds the largest count: the other two must each hold strictly less. Ordered splits differ when the counts sit in a different order, so (1, 2, 3) and (3, 2, 1) are two different splits.

Return how many splits count.

## Constraints

- `0 <= n <= 1000000`
- The answer fits in a 64-bit integer.
