A binary tree holds an integer in each node. Removing one edge splits the tree into two trees: the part below the edge, and the part that stays attached to the root.

Given the root of the tree, return `true` if you can remove exactly one edge so that the two resulting trees have the same sum of values. Otherwise return `false`.

A tree with a single node has no edge to remove, so it cannot be split.

## Constraints

- The number of nodes is at least 1 and at most 10000.
- `-10^5 <= value <= 10^5` for every node.
