You are given a list `parent` of `n` nodes labelled 0 to n - 1. For each node `i`, `parent[i]` is the label of its parent. Exactly one node has `parent[i] = -1`, and that node is the root.

Build a binary tree on these nodes. The tree node labelled `i` must be the node for label `i`, and each parent must get its children so that:

- A node with two children has the child with the smaller label on its left and the other child on its right.
- A node with one child has that child on its left.

Return the root of the tree.

## Constraints

- `1 <= parent.length <= 10^5`
- `parent[i]` is -1 for exactly one node, and otherwise a label from 0 to n - 1
- every node is the parent of at most two nodes
- the parent links form one tree, with no cycles
