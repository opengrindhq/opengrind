You have an undirected graph of `n` nodes, numbered from `0` to `n - 1`. Each edge is turned into a chain of new nodes, and the number of new nodes can differ from edge to edge. An edge with no new nodes stays as it is.

The edges are given as `[u, v, cnt]`. An edge between `u` and `v` gets `cnt` new nodes placed along it, which splits it into `cnt + 1` pieces, each one step long. Every node of the original graph stays in place, and so do the new nodes, so a new node sits on exactly one original edge.

Starting from node `0`, a node counts as reachable if the shortest route to it through this new graph takes at most `max_moves` steps. Return how many nodes are reachable. Count the original nodes and the new nodes together, and count node `0` itself.

## Constraints

- `1 <= n <= 3000`
- `0 <= edges.length <= min(n * (n - 1) / 2, 10^4)`
- `edges[i].length == 3`
- `0 <= u < v < n` for each edge `[u, v, cnt]`
- No two edges join the same pair of nodes.
- `0 <= cnt <= 10^4`
- `0 <= max_moves <= 10^9`
