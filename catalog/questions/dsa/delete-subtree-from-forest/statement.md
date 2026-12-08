Nodes are numbered from `0` to `n - 1` and form a forest: each node has at most one parent, and no node is its own ancestor. `parents[i]` is the parent of node `i`, or `-1` if node `i` is a root.

Delete the node `target` together with every node below it: its children, their children, and so on. Return the labels of the nodes that remain, in increasing order. If nothing remains, return an empty list.

## Constraints

- `1 <= n <= 10^5`, where n is the number of nodes
- `-1 <= parents[i] <= n - 1`, and `parents[i]` is never `i`
- `0 <= target <= n - 1`
- Following parents from any node always reaches a root.
