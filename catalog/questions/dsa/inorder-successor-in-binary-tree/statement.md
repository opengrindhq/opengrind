You are given the root of a binary tree and the value of one node in it. Every node has a different value. The tree is not a search tree, so values can appear in any order, and nodes have no links to their parents.

Find the node that comes right after the given node in an inorder traversal. An inorder traversal visits the left subtree first, then the node itself, then the right subtree. Return the value of that next node. If the given node is last in the traversal, return -1, since there is no next node.

The given value always belongs to a node in the tree.

## Constraints

- `1 <= number of nodes <= 10^5`
- Node values are unique integers from `1` to `10^9`.
- The target value is the value of a node in the tree.
