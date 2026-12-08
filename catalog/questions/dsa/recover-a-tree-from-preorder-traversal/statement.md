A binary tree was written out by a depth-first walk. The walk visits each node before its children, and it finishes the left child's whole subtree before it starts the right one.

Each node is written as a run of dashes followed by its value. The number of dashes is the node's depth, which is its number of steps below the root. The root has depth 0, so it has no dashes. A node one level down has one dash, a node two levels down has two, and so on. Values are whole numbers written with no spaces.

A node with only one child has that child as its left child.

The string `traversal` is this written walk. Rebuild the tree it came from and return its root.

## Constraints

- `1 <= number of nodes <= 1000`
- `1 <= node value <= 10^9`
- `traversal` contains only digits and dashes, and it is a valid walk of some binary tree.
