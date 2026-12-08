In a binary search tree, every number in a node's left subtree is smaller than the node, and every number in its right subtree is larger.

A preorder listing writes a node first, then everything in its left subtree, then everything in its right subtree.

Given a list `preorder` of distinct numbers, return `true` if it could be the preorder listing of some binary search tree that holds exactly these numbers, and `false` otherwise.

## Constraints

- `1 <= preorder.length <= 10^4`
- `1 <= preorder[i] <= 10^4`
- All the numbers in `preorder` are distinct.
