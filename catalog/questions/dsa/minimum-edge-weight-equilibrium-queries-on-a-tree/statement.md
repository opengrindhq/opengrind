A tree has `n` nodes, numbered from `0` to `n - 1`. Each entry `[u, v, w]` of `edges` is an edge that joins nodes `u` and `v` and has weight `w`.

Each query `[a, b]` asks about the path from `a` to `b`. Find the fewest edges whose weight must change so that every edge on that path has the same weight. One change sets one edge to any weight you like.

The changes are only counted, never made: every query starts from the original tree. When `a` equals `b`, the path has no edges and the answer is 0.

The picture shows the first example.

<figure data-figure="question"></figure>

Return the answers in the same order as the queries.

## Constraints

- `2 <= n <= 10^4`
- `edges` has `n - 1` entries and together they form a tree
- `1 <= w <= 26` for every edge weight
- `1 <= queries.length <= 2 * 10^4`
- `0 <= a, b < n` for every query
