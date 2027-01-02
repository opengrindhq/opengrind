There are `n` movies, with ids from `0` to `n - 1`. Movie `i` has the rating `ratings[i]`.

Some pairs of movies are linked. Each entry of `edges` is one link `[a, b]` between movies `a` and `b`. Links work both ways, so the two ids can be in either order.

Given a movie id `target` and a number `k`, return the ids of up to `k` movies linked directly to `target`, ordered by rating from highest to lowest. If two movies have the same rating, the smaller id comes first. A movie linked to `target` only through another movie doesn't count.

If fewer than `k` movies are linked to `target`, return all of them. If there are none, return an empty list.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100000`, where `n` is the length of `ratings`
- `0 <= ratings[i] <= 1000000`
- `0 <= edges.length <= 200000`; each edge is `[a, b]` with `0 <= a, b < n` and `a != b`
- No two edges link the same pair of movies
- `0 <= target < n`
- `1 <= k <= 100000`
