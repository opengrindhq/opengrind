A binary search tree holds distinct integers. Every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger.

Given the root of such a tree and an integer `key`, remove the node whose value is `key`, and return the root of the resulting tree. If no node holds `key`, the tree stays as it is.

Removing a node follows these rules:

- A node with no children is simply removed.
- A node with one child is replaced by that child.
- A node with two children is replaced by the smallest node of its right subtree. That node is taken out of the right subtree in its place.

The tree may be empty. The result must still be a valid binary search tree.

## Constraints

- The tree has between `0` and `10^4` nodes.
- `-10^5 <= Node.val <= 10^5`
- Every node value is distinct.
- `root` is a valid binary search tree.
- `-10^5 <= key <= 10^5`
