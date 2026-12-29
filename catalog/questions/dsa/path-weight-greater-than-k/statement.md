You are given a graph with `n` vertices, numbered from 0 to `n - 1`. Each `edges[i]` is `[a, b, length]`: an edge between vertices `a` and `b` that can be used in both directions.

A path starts at vertex `s` and moves along edges. It never visits the same vertex twice, and it may end at any vertex. Its length is the sum of the lengths of its edges.

Return true if some path from `s` is longer than `k`. Otherwise return false. A path of length exactly `k` is not enough.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10`
- `1 <= edges.length <= n * (n - 1) / 2`
- `0 <= a, b <= n - 1` and `a != b`
- No two edges join the same pair of vertices
- `0 <= s <= n - 1`
- `1 <= length <= 1000000`
- `1 <= k <= 1000000`

Some vertices may not be reachable from `s`.
