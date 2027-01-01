Split `n` identical items among three people, numbered 1, 2 and 3. Each person must get at least one item, and all `n` items must be handed out.

A split is the three counts in order, `(a, b, c)`. So `(1, 2, 3)` and `(3, 2, 1)` are two different splits. A split counts only when one person alone holds the largest count: the other two must each hold strictly less.

<figure data-figure="question"></figure>

Return how many splits count. When `n` is too small to give everyone an item, return 0.

## Constraints

- `0 <= n <= 1000000`
- The answer fits in a 64-bit integer.
