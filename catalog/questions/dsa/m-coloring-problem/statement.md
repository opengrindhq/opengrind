You are given an undirected graph with `n` vertices, numbered from 0 to `n - 1`, and `m` colors. Each entry `[a, b]` of `edges` joins vertices `a` and `b`.

Give every vertex one color. Two vertices joined by an edge must not have the same color. You don't have to use every color.

Return `true` if this can be done, and `false` if it can't. You don't return the coloring.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 20`
- `0 <= edges.length <= n * (n - 1) / 2`
- `1 <= m <= n`
- `edges[i] = [a, b]`, with `0 <= a, b < n` and `a != b`
- No two vertices are joined by more than one edge.
