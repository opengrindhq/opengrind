You get a nested list. Each item in it is either an integer or another list, which can hold integers and lists in the same way. In code, each item is an object that can tell you which of the two it is.

Build a class `NestedIterator` that returns the integers one at a time, in the order you read them from left to right.

- `NestedIterator(nestedList)` starts the iterator on the given list.
- `next()` returns the next integer. It is only called when one is left.
- `has_next()` returns `true` if an integer is left, and `false` otherwise. It can be called several times in a row.

A list can be empty. An empty list holds no integer, so the iterator goes past it.

The picture shows the first example: the nested list, and what each call returns.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nestedList.length <= 500`
- Every integer is between `-10^6` and `10^6`.
- The lists nest at most `100` levels deep, counting the outer list.
