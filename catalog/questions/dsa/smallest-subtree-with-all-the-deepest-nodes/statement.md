You are given the root of a binary tree. No two nodes have the same value.

The depth of a node is the number of edges on the path from the root down to it. A node is one of the deepest nodes if no other node has a greater depth. There may be one deepest node or several.

The subtree of a node is that node with everything below it. Its size is the number of nodes in it.

<figure data-figure="question"></figure>

Find the smallest subtree that contains every deepest node, and return its root.

Trees are written in level order: the root, then each level from left to right, with `null` for a missing child. Trailing `null`s are dropped. The node you return is shown as its whole subtree, written the same way.

## Constraints

- The number of nodes is between 1 and 500.
- Every node value is an integer between 0 and 500.
