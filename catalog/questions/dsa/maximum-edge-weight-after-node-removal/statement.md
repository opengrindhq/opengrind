A weighted graph has `node_count` nodes, numbered from `0` to `node_count - 1`. Edge `i` joins the nodes `from_nodes[i]` and `to_nodes[i]`, and has weight `weights[i]`.

Remove the node `removed`. Deleting a node also deletes every edge that touches it. Return the largest weight among the edges that remain. If no edges remain, return `0`.

## Constraints

- `2 <= node_count <= 10^5`
- `from_nodes`, `to_nodes` and `weights` have the same length, which is at most `10^5` (it can be `0`)
- `0 <= from_nodes[i], to_nodes[i] < node_count`, and the two ends of each edge differ
- `0 <= weights[i] <= 10^4`
- `0 <= removed < node_count`
