You get `n` nodes numbered from 0 to `n - 1` and a list of undirected `edges`, where each edge is a pair `[u, v]`.

The graph is known to be exactly the adjacency of a 2D grid of nodes: every cell holds one node, each node sits in exactly one cell, and two nodes are joined by an edge precisely when their cells touch side by side or one above the other.

Return one valid arrangement as a list of rows, all of the same length. Any valid answer is accepted.

## Constraints

- `2 <= n <= 5 * 10^4`
- `1 <= edges.length <= 10^5`
- `edges[i] = [u, v]` with `0 <= u < v < n`
- All edges are different.
- The input is guaranteed to form such a grid.
