A directed graph has `V` nodes, numbered from `0` to `V - 1`. Node `i` has an arrow to each node listed in `adj[i]`.

Return `true` if the graph contains a cycle. A cycle is a walk along arrows that starts and ends at the same node and uses at least one arrow. A node with an arrow to itself is a cycle. Otherwise return `false`.

## Constraints

- `1 <= V <= 10^4`
- The total number of arrows is between `1` and `10^4`.
- Each entry in `adj` is a node number from `0` to `V - 1`.
