You are given `traversal`, a binary tree written out as a string. Rebuild the tree and return its root.

The tree was written in preorder: each node first, then its whole left subtree, then its whole right subtree.

Each node is written as some dashes followed by its value. The number of dashes is the node's depth, the number of steps down from the root. The root has no dashes, its children have one, their children have two, and so on.

<figure data-figure="question"></figure>

A node with only one child has it on the left. The string always comes from a real tree, and values may repeat.

## Constraints

- `1 <= number of nodes <= 1000`
- `1 <= node value <= 10^9`
- `traversal` holds only digits and dashes.
