Each node of a tree holds an integer value. Values may repeat. The tree has `n` nodes, numbered from 0 to n - 1. `values[i]` is the value of node `i`, and `parent[i]` is the parent of node `i`. Exactly one node, the root, has parent -1. It can be any node, not only node 0.

<figure data-figure="question"></figure>

A node's descendants are all the nodes below it in the tree, not counting the node itself. A leaf is a node with no descendants.

A node is stable when its value is strictly greater than the average value of its descendants. An equal average is not enough. A leaf is always stable.

Return "STABLE" if every node is stable. Otherwise return "UNSTABLE".

## Constraints

- `1 <= values.length <= 10^5`
- `parent.length` equals `values.length`
- `-10^9 <= values[i] <= 10^9`
- Exactly one entry of `parent` is -1, and every other entry is a valid node number, so the parents form a single tree.
