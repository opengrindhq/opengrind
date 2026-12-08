You are given a list whose items are either integers or lists, and those lists can hold integers or more lists in turn. Build an iterator that returns every integer in the order they appear, reading from left to right and going into a list as soon as you reach it.

Implement the `NestedIterator` class:

- `NestedIterator(nestedList)` starts the iterator on the given list.
- `next()` returns the next integer.
- `has_next()` returns true while at least one integer is still to come, and false once every number has been returned.

Each call to `next()` is preceded by a call to `has_next()` that returned true.

## Constraints

- `1 <= nestedList.length <= 500`
- Every integer is between `-10^6` and `10^6`
- The lists nest at most `100` levels deep
