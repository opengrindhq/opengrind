An undirected graph has `V` nodes, numbered from `0` to `V - 1`. `adj[i]` lists the nodes joined to node `i` by an edge, in any order. An edge works both ways: if `j` is in `adj[i]`, then `i` is in `adj[j]`.

<figure data-figure="question"></figure>

A cycle is a route along edges that visits at least three different nodes, then returns to the node it started from. It visits no other node twice.

Return `true` if the graph has a cycle, and `false` if it doesn't.

The graph may be in several separate parts, and a node may have no edges.

## Constraints

- `1 <= V <= 10^4`
- There are at most `10^4` edges.
- No edge joins a node to itself, and no two nodes are joined by more than one edge.
