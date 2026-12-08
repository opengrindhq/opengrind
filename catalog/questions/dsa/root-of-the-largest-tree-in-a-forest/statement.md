A forest is a set of rooted trees. Its nodes are numbered from `0` to `n - 1`, and every node belongs to exactly one tree. For each node `i`, `parent[i]` is the node directly above it. A root has no parent, so its entry is `-1`.

A tree's size is its number of nodes.

Return the root of the tree with the largest size. If several trees have the same size, return the smallest root number.

## Constraints

- `1 <= parent.length <= 10^5`, where `n` is the length of `parent`.
- Each `parent[i]` is `-1` or a node number from `0` to `n - 1`.
- The input is a forest: following parents from any node always reaches a root, and never loops.
