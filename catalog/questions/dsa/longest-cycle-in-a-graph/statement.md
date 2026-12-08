You are given a directed graph with `n` nodes, numbered from `0` to `n - 1`. Every node has at most one edge leaving it.

The graph is given as an array `edges`. Node `i` has its one outgoing arrow pointing at node `edges[i]`. A node with no arrow out holds `-1` in its slot.

A cycle is a route that starts at some node, follows edges, and comes back to that same node. Nodes that lead into a cycle without being part of it don't count toward the cycle.

Return the number of edges in the longest cycle in the graph. If the graph has no cycle, return `-1`.

## Constraints

- The array holds between `2` and `10^5` entries.
- Each entry is either `-1` or a valid node number, and no entry points back at its own position.
