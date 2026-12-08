You are given the root of a binary tree with `N` nodes. Every node holds a different integer.

Change the values so the tree becomes a binary search tree: for every node, each value in its left subtree is smaller than its value, and each value in its right subtree is larger. The shape must stay the same. Every node keeps its left and right children, and only the values change.

Return the root of the converted tree.

## Constraints

- `1 <= N <= 10^5`
- `-10^9 <= value of each node <= 10^9`
- All node values are distinct.
