You are given the root of a binary tree and an integer `limit`. Remove every node that is insufficient, as defined below, and return the root of the tree that is left.

A leaf is a node with no children. A root-to-leaf path starts at the root and ends at a leaf. Its total is the sum of the values on it, the root and the leaf included.

A node is insufficient when every root-to-leaf path through it has a total strictly less than `limit`. The paths are those of the tree as given, before anything is removed.

<figure data-figure="question"></figure>

Removing a node also removes everything below it. If the root is insufficient, return an empty tree.

## Constraints

- The tree has between `1` and `5000` nodes.
- `-10^5 <= Node.val <= 10^5`
- `-10^9 <= limit <= 10^9`
