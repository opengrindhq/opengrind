Build a class that goes through the values of a binary search tree in increasing order, and can also step back.

The constructor receives the root of a binary search tree. The iterator starts just before the smallest value. It has four operations:

- `has_next()` returns `true` when a value lies after the current position.
- `next()` moves forward one value and returns it.
- `has_prev()` returns `true` when a value lies before the current position.
- `prev()` moves back one value and returns it.

Every call to `next()` has a value to move onto, and every call to `prev()` has a value to move back to.

## Constraints

- The tree has at least `1` and at most `10^5` nodes.
- Every value is a different whole number from `0` to `10^6`.
- At most `10^5` calls in total are made to `has_next`, `next`, `has_prev` and `prev`.
