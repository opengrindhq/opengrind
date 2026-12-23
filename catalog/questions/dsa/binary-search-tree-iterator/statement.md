Build a class `BSTIterator` that returns the values of a binary search tree one at a time, in ascending order.

In a binary search tree, every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger.

- `BSTIterator(root)` takes the root of the tree.
- `next()` returns the smallest value not returned yet. It is only called when a value is left.
- `has_next()` returns `true` if a value is left, and `false` otherwise.

The picture shows the first example: the tree, and what each call returns.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `1` and `10^5` nodes, and all values are different.
- `-10^6 <= Node.val <= 10^6`
- There are at most `10^5` calls to `next` and `has_next` together.
- Aim for O(1) time per call on average, and O(h) extra memory, where h is the height of the tree.
