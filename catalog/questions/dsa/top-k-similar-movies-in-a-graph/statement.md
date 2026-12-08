Movies are numbered from 0 to `n - 1`, and movie `i` has rating `ratings[i]`. Some pairs of movies are linked. Each link is a pair `[a, b]`, and links work both ways. Each pair of movies appears in the list at most once, in either order.

Given a movie id `target` and a number `k`, return the ids of up to `k` movies linked directly to `target`, ordered by rating from highest to lowest. Two movies with the same rating are ordered by smaller id first. If `target` has fewer than `k` links, return all of them. A movie linked only through another movie is not part of the answer.

## Constraints

- `2 <= n <= 100000`, where `n` is the length of `ratings`
- `0 <= ratings[i] <= 1000000`
- `0 <= edges.length <= 200000`; each edge is `[a, b]` with `0 <= a, b < n` and `a != b`
- No two edges link the same pair of movies
- `0 <= target < n`
- `1 <= k <= 100000`
