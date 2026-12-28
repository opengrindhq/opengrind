There are `n` movies, numbered from 0 to `n - 1`. Movie `i` has the rating `ratings[i]`.

Each entry of `edges` is a pair `[a, b]`: movies `a` and `b` are similar, in both directions. Similarity carries over. If `a` is similar to `b`, and `b` is similar to `c`, then `a` is similar to `c`, even when no pair lists them together.

Return the `k` highest-rated movies that are similar to the movie `target`, highest rating first. If two movies have the same rating, the smaller number comes first. Never include `target` itself.

If fewer than `k` movies are similar to `target`, return all of them. If there are none, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100000`, where `n` is the length of `ratings`
- `0 <= ratings[i] <= 10000`
- `0 <= edges.length <= 100000`
- each edge is `[a, b]` with `0 <= a, b < n` and `a != b`; the same pair may appear more than once
- `0 <= target < n`
- `1 <= k <= n`
