You are given an iterator over integers. It offers two methods: `has_next` (`hasNext` in JavaScript, Java and C++) tells you whether any values are left, and `next` returns the next value and moves past it.

Design a class `PeekingIterator` that wraps such an iterator and adds one more operation:

- `PeekingIterator(iterator)` wraps the given iterator.
- `next()` returns the next value and moves past it.
- `has_next()` returns whether any values are left.
- `peek()` returns the next value without moving past it.

Calls to `next` and `peek` are only made when a value is left.

## Constraints

- `1 <= length <= 1000`
- `1 <= value <= 1000` for every value in the iterator
- All calls to `next` and `peek` are valid.
- At most 1000 calls are made to `next`, `has_next` and `peek` combined.
