You are given the root of a binary tree and an integer `limit`. Remove every insufficient node from the tree, all at once, and return the root of what is left.

A leaf is a node with no children. A root-to-leaf path runs from the root down to a leaf. The total of a path is the sum of the values on it, the root and the leaf included.

A node is insufficient when every root-to-leaf path through that node has a total strictly less than `limit`. Removing a node also removes everything below it. If every node is removed, return nothing.

## Constraints

- The tree has between `1` and `5000` nodes.
- `-10^5 <= Node.val <= 10^5`
- `-10^9 <= limit <= 10^9`
