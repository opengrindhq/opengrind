You are given `preorder`, the preorder listing of a binary search tree's values. Rebuild the tree and return its root.

A preorder listing has the root first, then its whole left subtree, then its whole right subtree. Each subtree is listed the same way.

In a binary search tree, every value in a node's left subtree is smaller than the node's value. Every value in its right subtree is larger.

<figure data-figure="question"></figure>

The listing always comes from a real binary search tree, and only one tree fits it. No value repeats, and the listing is never empty.

## Constraints

- `1 <= preorder.length <= 100`
- `1 <= preorder[i] <= 1000`
- All values in `preorder` are different.
