There is a tree with `n` nodes, labelled `0` to `n - 1`. It is joined by `n - 1` edges, so every node can reach every other node along exactly one path. The tree is given as `n` and `edges`, where `edges[i] = [a, b]` means nodes `a` and `b` are joined by an edge.

The distance between two nodes is the number of edges on the path between them.

Build a list of `n` totals. Entry `i` must equal the sum of the distances from node `i` to all the other nodes.

## Constraints

- `1 <= n <= 3 * 10^4`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- The given edges form a valid tree.
