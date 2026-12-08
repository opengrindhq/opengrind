An undirected graph has `V` nodes, numbered from `0` to `V - 1`. Each edge joins two nodes in both directions. `adj[i]` lists every node joined to node `i`. If `j` is in `adj[i]`, then `i` is in `adj[j]`.

The graph has no edges from a node to itself, and no two nodes are joined by more than one edge.

Return `true` if the graph contains a cycle, which is a path through at least three different nodes that starts and ends at the same node and uses each edge at most once. Otherwise return `false`.

## Constraints

- `1 <= V <= 10^4`
- The number of edges `E` is at most `10^4`.
- There are no self-edges and no repeated edges.
