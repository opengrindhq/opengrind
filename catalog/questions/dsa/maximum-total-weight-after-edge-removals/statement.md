A tree has nodes numbered from 0 up to `n - 1`, joined by `n - 1` edges. Each edge is `[u, v, w]`: it joins nodes `u` and `v`, and its weight is `w`. The list `edges` holds all of them, in no particular order.

You may remove any number of edges, including none. After the removals, every node must still touch at most `k` of the edges that remain. Return the largest total weight the remaining edges can have.

## Constraints

- `2 <= n <= 10^5`, where `n` is the number of nodes, so `edges.length == n - 1`
- `1 <= k <= n - 1`
- `edges[i].length == 3`
- `0 <= u, v <= n - 1`
- `1 <= w <= 10^6`
- The edges form a tree.
