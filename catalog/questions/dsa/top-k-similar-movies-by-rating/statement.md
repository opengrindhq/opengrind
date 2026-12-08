There are `n` movies numbered 0 to n-1, where `n` is `len(ratings)`. Movie `i` has the rating `ratings[i]`.

Each entry of `edges` is a pair `[a, b]` saying that movies `a` and `b` are similar. Similarity carries over: if `a` is similar to `b` and `b` is similar to `c`, then `a` is similar to `c`, even when no pair lists `a` and `c` together.

Given `target`, find every movie other than `target` that is similar to it. Return the `k` of them with the highest ratings, highest rating first. If two movies have the same rating, the one with the smaller number comes first. If fewer than `k` movies are similar to the target, return all of them. If none are, return an empty list.

## Constraints

- `1 <= n <= 100000`
- `0 <= ratings[i] <= 10000`
- `0 <= edges.length <= 100000`, and each edge is `[a, b]` with `0 <= a, b < n` and `a` not equal to `b`. An edge may appear more than once.
- `0 <= target < n`
- `1 <= k <= n`
