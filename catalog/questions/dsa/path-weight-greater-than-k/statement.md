You are given a graph with `n` vertices, numbered from 0 to `n - 1`, and a list `edges` of undirected edges. Edge `edges[i]` joins vertices `edges[i][0]` and `edges[i][1]`, and its length is `edges[i][2]`.

A path starts at the source vertex `s`. It moves along edges and never visits the same vertex twice. Its length is the sum of the lengths of the edges it uses.

Return true if some path that starts at `s` has a length greater than `k`. Otherwise return false.

## Constraints

- `2 <= n <= 10`
- `1 <= m <= n * (n - 1) / 2`, where `m` is the length of `edges`
- `0 <= edges[i][0], edges[i][1] <= n - 1`, and the two ends of an edge differ
- No two edges join the same pair of vertices
- `0 <= s <= n - 1`
- `1 <= edges[i][2] <= 1000000`
- `1 <= k <= 1000000`
