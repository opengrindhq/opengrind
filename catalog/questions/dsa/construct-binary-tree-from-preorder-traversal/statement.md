You are given the preorder traversal of a full binary tree, where every node has either zero or two children. In preorder, a node is listed first, then its whole left subtree, then its whole right subtree.

You are also given `leaf`, an array the same length as `pre`. `leaf[i]` is true when `pre[i]` is a leaf with no children, and false when it is an internal node with two children.

Build the tree and return its root. Values may repeat, and they are not sorted.

## Constraints

- `1 <= pre.length <= 999`, and the length is odd, since a full binary tree has an odd number of nodes.
- `leaf.length` equals `pre.length`.
- `-10^9 <= pre[i] <= 10^9`
- The two arrays always describe a valid full binary tree.
