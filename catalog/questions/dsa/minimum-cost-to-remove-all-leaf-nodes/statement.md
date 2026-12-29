You are given a binary tree. The value in each node, except the root, is the cost of cutting the edge between that node and its parent. The root has no edge above it, so its value is never paid.

<figure data-figure="question"></figure>

Cutting an edge removes the node below it and everything under that node. You can cut as many edges as you like.

A leaf is a node, other than the root, that has no children in the tree you are given. A node does not become a leaf when its children are cut off.

Return the smallest total cost of cuts that leaves no leaf connected to the root. If the tree is only the root, there are no leaves, so return 0.

The tree is written in level order, with `null` for a missing child.

## Constraints

- The tree has from 1 to `10^5` nodes.
- Every node value is an integer from 0 to `10^4`, the root's included. Values can repeat.
