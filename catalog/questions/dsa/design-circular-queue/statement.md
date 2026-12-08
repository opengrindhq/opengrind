Build a first-in, first-out queue with a fixed capacity `k`. Its slots form a circle: once the last slot is in use, a new item goes into any slot freed at the front, so no space is wasted.

Implement the class `MyCircularQueue` with these methods:

- `MyCircularQueue(k)` makes an empty queue that holds up to `k` items.
- `en_queue(value)` adds `value` at the back. It returns `true` if the item was added, and `false` if the queue is full.
- `de_queue()` removes the front item. It returns `true` if an item was removed, and `false` if the queue is empty.
- `front()` returns the front item, or `-1` if the queue is empty.
- `rear()` returns the item at the back of the queue (the one added most recently that is still in it), or `-1` if the queue is empty.
- `is_empty()` returns whether the queue has no items.
- `is_full()` returns whether the queue holds `k` items.

Do not use a built-in queue type.

## Constraints

- `1 <= k <= 1000`
- `0 <= value <= 1000`
- At most `3000` calls are made to `en_queue`, `de_queue`, `front`, `rear`, `is_empty` and `is_full` in total.
