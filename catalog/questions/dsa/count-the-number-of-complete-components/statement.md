You are given a number `n` of vertices, labelled `0` to `n - 1`, and a list `edges` of undirected links. Each link joins two different vertices, and no two links join the same pair of vertices.

<figure data-figure="question"></figure>

Two vertices are in the same group when you can get from one to the other by following links. A group is complete when every pair of its vertices is joined by a link. A lone vertex with no links is a group of its own, and it counts as complete.

Return how many complete groups the graph has.

## Constraints

- `1 <= n <= 50`
- `0 <= edges.length <= n * (n - 1) / 2`
- Each link in `edges` has exactly two vertices, and they are different.
- Every vertex label is between `0` and `n - 1`.
- No pair of vertices is linked more than once, in either direction.
