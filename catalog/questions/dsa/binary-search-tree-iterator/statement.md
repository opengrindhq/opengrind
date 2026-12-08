Build a class `BSTIterator` that walks through the values of a binary search tree in ascending order. It is created from the root of the tree, and each call returns one value.

- The constructor takes the root of a binary search tree. The first call to `next` must return the smallest value in the tree.
- `next()` returns the next value in ascending order. It is only called when a value is still left.
- `has_next()` returns `true` if a value is still left, and `false` otherwise.

All node values in the tree are distinct.

## Constraints

- The tree has between `1` and `10^5` nodes.
- `0 <= Node.val <= 10^6`
- The number of calls to `next` and `has_next` together is at most `10^5`.
- Each call to `next` or `has_next` takes average O(1) time.
- Extra memory beyond the tree is O(h), where h is the height of the tree.
