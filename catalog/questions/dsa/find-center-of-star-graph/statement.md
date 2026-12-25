A star graph has one center node. An edge joins the center to every other node, and there are no other edges.

You are given `edges`, the edges of a star graph with `n` nodes labelled 1 to `n`. Each `[u, v]` is an undirected edge between nodes `u` and `v`. The edges come in any order, and the center may be either `u` or `v`.

Return the label of the center node.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `1 <= u, v <= n` and `u != v` for every edge
- The edges always form a valid star graph.
