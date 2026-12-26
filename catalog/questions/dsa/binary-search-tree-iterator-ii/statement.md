Build a class `BSTIterator` that goes through the values of a binary search tree in increasing order, and can also step back.

In a binary search tree, every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger.

- `BSTIterator(root)` takes the root of the tree. The iterator starts just before the smallest value.
- `has_next()` returns `true` if a value lies after the current position, and `false` otherwise.
- `next()` moves forward one value and returns it.
- `has_prev()` returns `true` if a value lies before the current position, and `false` otherwise.
- `prev()` moves back one value and returns it.

After a move, the position is on the value that was returned. So `prev()` returns the value before that one, never the same value again.

Every call to `next()` has a value to move onto, and so does every call to `prev()`.

The picture shows the first example: the tree, and what each call returns.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `1` and `10^5` nodes, and all values are different.
- `0 <= Node.val <= 10^6`
- There are at most `10^5` calls to `has_next`, `next`, `has_prev` and `prev` in total.
