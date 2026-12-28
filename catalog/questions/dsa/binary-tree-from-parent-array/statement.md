A binary tree has `n` nodes, labelled 0 to n - 1. You are given a list `parent`, where `parent[i]` is the label of node `i`'s parent. The root has no parent, so its entry is -1.

Build the tree and return its root. The value of each node is its label. The labels decide the sides:

- If a node has two children, the one with the smaller label is on the left and the other is on the right.
- If a node has one child, that child is on the left.

<figure data-figure="question"></figure>

## Constraints

- `1 <= parent.length <= 10^5`, and `n` is `parent.length`
- `parent[i]` is -1 for exactly one node. For every other node it is a label from 0 to n - 1.
- Every node is the parent of at most two nodes.
- The parent links form one tree, with no cycles.
