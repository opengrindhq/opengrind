Picture a tree where each node stores a number and may have up to two children, a left one and a right one. A child can be missing.

Visit the whole tree in this order. For every node, first visit everything in its left subtree, then everything in its right subtree, and last the node itself.

Given the root of a tree, return the values in the order they are visited. An empty tree gives an empty list.

## Constraints

- The number of nodes is in the range `[0, 100]`.
- Each value is in the range `[-100, 100]`.
