Build a queue that holds at most `k` items. A queue is first in, first out: items leave in the order they arrived.

Its slots form a circle. When an item leaves the front, a later item can use its slot, so no space is wasted.

Implement the `MyCircularQueue` class:

- `MyCircularQueue(k)` makes an empty queue with room for `k` items.
- `en_queue(value)` adds `value` at the back and returns `true`. If the queue is full, it changes nothing and returns `false`.
- `de_queue()` removes the front item and returns `true`. If the queue is empty, it returns `false`.
- `front()` returns the front item, or `-1` if the queue is empty.
- `rear()` returns the back item, the one added last, or `-1` if the queue is empty.
- `is_empty()` returns `true` if the queue holds no items, and `false` otherwise.
- `is_full()` returns `true` if the queue holds `k` items, and `false` otherwise.

The picture shows the calls of the first example, with the capacity or the added value under each call that takes one.

<figure data-figure="question"></figure>

Values may repeat. Do not use a built-in queue type.

## Constraints

- `1 <= k <= 1000`
- `0 <= value <= 1000`
- At most `3000` calls are made to `en_queue`, `de_queue`, `front`, `rear`, `is_empty` and `is_full` in total.
