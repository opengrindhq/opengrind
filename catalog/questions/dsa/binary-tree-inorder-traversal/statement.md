A binary tree is made of nodes. Each node holds a value and may have a left child and a right child, each of which is a node or nothing.

Visit the tree in this order: for every node, first everything in its left subtree, then the node itself, then everything in its right subtree.

Given the root of a tree, return the values in the order they are visited. An empty tree gives an empty list.

## Constraints

- The number of nodes is in the range `[0, 100]`.
- Each value is in the range `[-100, 100]`.
