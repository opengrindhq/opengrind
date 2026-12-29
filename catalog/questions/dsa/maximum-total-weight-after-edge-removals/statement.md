A tree has nodes numbered from 0 to `n - 1`. The list `edges` holds its `n - 1` edges, in no particular order. Each edge is `[u, v, w]`: it joins nodes `u` and `v`, and its weight is `w`.

You may remove any number of edges, including none. The edges that remain don't have to connect all the nodes, but every node must touch at most `k` of them.

Return the largest total weight the remaining edges can have.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`, where `n` is the number of nodes, so `edges.length == n - 1`
- `1 <= k <= n - 1`
- `edges[i].length == 3`
- `0 <= u, v <= n - 1`
- `1 <= w <= 10^6`
- The edges form a tree.
