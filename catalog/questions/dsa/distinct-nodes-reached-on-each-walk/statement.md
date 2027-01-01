There are `n` nodes, numbered from 0 to `n - 1`. Every node has exactly one outgoing arrow: `edges[i]` is the node that the arrow from node `i` points to. Several arrows may point to the same node, and the nodes may form separate groups.

<figure data-figure="question"></figure>

Pick a starting node and walk along the arrows. Stop as soon as the walk reaches a node it has already visited. The walk's score is the number of different nodes it visited, the starting node included.

Return a list where entry `i` is the score of the walk that starts at node `i`.

## Constraints

- `n == edges.length`
- `2 <= n <= 10^5`
- `0 <= edges[i] <= n - 1`
- `edges[i] != i`
