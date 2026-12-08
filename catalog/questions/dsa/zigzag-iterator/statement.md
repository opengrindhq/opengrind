Given two lists of integers, `v1` and `v2`, build an iterator that returns their values alternately: first from `v1`, then from `v2`, then from `v1` again, and so on.

When one list runs out, the rest of the values come from the other list, in order.

Implement the class `ZigzagIterator`:

- `ZigzagIterator(v1, v2)` sets up the iterator with the two lists.
- `has_next()` returns true if a value is still left to return, and false otherwise.
- `next()` returns the next value and moves the iterator past it.

## Constraints

- `0 <= v1.length, v2.length <= 1000`
- `1 <= v1.length + v2.length <= 2000`
- `-2147483648 <= v1[i], v2[i] <= 2147483647`
