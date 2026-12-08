You are given the preorder listing of a binary search tree. A preorder listing takes each node first, then the whole left subtree, then the whole right subtree. Rebuild the tree from this listing and return its root.

The listing always describes a valid binary search tree, so an answer exists. Every value is different.

In a binary search tree, every value in a node's left subtree is smaller than the node, and every value in its right subtree is larger.

## Constraints

- `1 <= preorder.length <= 100`
- `1 <= preorder[i] <= 1000`
- All values in `preorder` are different.
