Write a class `ZigzagIterator` that returns the values of two integer lists, `v1` and `v2`, one at a time, taking turns between them.

- `ZigzagIterator(v1, v2)` makes the iterator for the two lists.
- `next()` returns the next value and moves past it.
- `has_next()` returns true if at least one value is left to return, and false otherwise. It moves nothing.

The first value comes from `v1`, the second from `v2`, the third from `v1`, and so on. Each list gives its values in order. When one list has no values left, the rest come from the other list. Either list may be empty from the start, but not both.

A test's first call makes the `ZigzagIterator`. Then it calls its methods in order and checks what each call returns. It calls `next` only when a value is left. The picture below shows the two lists of the first example, and a box for the value each call of `next` returns.

<figure data-figure="question"></figure>

## Constraints

- `0 <= v1.length, v2.length <= 1000`
- `1 <= v1.length + v2.length <= 2000`
- `-2147483648 <= v1[i], v2[i] <= 2147483647`
