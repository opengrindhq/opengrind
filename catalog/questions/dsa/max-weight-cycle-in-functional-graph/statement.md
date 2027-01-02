You are given a directed graph with `n` nodes, numbered from `0` to `n - 1`. Each node has exactly one edge leaving it. The edge from node `i` goes to node `target[i]` and has weight `weight[i]`.

A cycle is a route that starts at a node, follows edges, and comes back to that node without passing any node twice. A node that points to itself is a cycle of one edge. Nodes that only lead into a cycle are not part of it.

The total weight of a cycle is the sum of the weights of its edges. Return the largest total weight of any cycle in the graph. Weights can be negative, so the answer can be negative too.

Every node has an edge out, so there is always at least one cycle. The graph may be in several separate pieces.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= target.length <= 10^5`
- `weight.length == target.length`
- `0 <= target[i] < target.length`
- `-10^4 <= weight[i] <= 10^4`
