A graph has `node_count` nodes, numbered from `0` to `node_count - 1`. Edge `i` joins the nodes `from_nodes[i]` and `to_nodes[i]`, in no particular direction, and has weight `weights[i]`.

The node `removed` is taken out of the graph. Every edge that has it at one end is deleted too. All other edges stay as they are.

The picture shows the fourth example.

<figure data-figure="question"></figure>

Return the largest weight among the edges that are left. If no edge is left, return `0`.

The edges come in any order, and two nodes may be joined by more than one edge.

## Constraints

- `2 <= node_count <= 10^5`
- `from_nodes`, `to_nodes` and `weights` have the same length, from `0` to `10^5`
- `0 <= from_nodes[i], to_nodes[i] < node_count`, and the two ends of an edge are different nodes
- `0 <= weights[i] <= 10^4`, and every weight is an integer
- `0 <= removed < node_count`
