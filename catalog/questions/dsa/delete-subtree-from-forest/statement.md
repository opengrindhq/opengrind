A forest is a group of separate trees. This one has `n` nodes, numbered from `0` to `n - 1`. `parents[i]` is the parent of node `i`, or `-1` if node `i` is a root, the top of its tree.

Delete the node `target` and every node below it: its children, their children, and so on.

<figure data-figure="question"></figure>

Return the numbers of the nodes that remain, in increasing order. If nothing remains, return an empty list.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `parents`
- `-1 <= parents[i] <= n - 1`
- `0 <= target <= n - 1`
- Following parents up from any node always ends at a root.
- A parent's number can be larger or smaller than its child's.
