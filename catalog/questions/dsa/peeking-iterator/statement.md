You are given an iterator over integers. It only moves forward. Its `has_next` says whether any values are left, and its `next` returns the next value and moves past it.

Design a class `PeekingIterator` that wraps this iterator and adds one operation, `peek`:

- `PeekingIterator(iterator)` wraps the given iterator.
- `peek()` returns the next value without moving past it.
- `next()` returns the next value and moves past it.
- `has_next()` returns whether any values are left.

`has_next` is spelled `hasNext` in Java, JavaScript and C++, on the given iterator and on your class.

Values can repeat. `peek` and `next` are only called when a value is left. `has_next` can be called at any time.

<figure data-figure="question"></figure>

## Constraints

- `1 <= length <= 1000`, where `length` is how many values the iterator holds at the start
- `1 <= value <= 1000` for every value in the iterator
- At most 1000 calls are made to `peek`, `next` and `has_next` combined.
