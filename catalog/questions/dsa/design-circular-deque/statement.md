Build a double-ended queue, or deque, that holds at most `k` integers. Items join and leave at either end. The front is the first item and the rear is the last one.

Implement the `MyCircularDeque` class:

- `MyCircularDeque(k)` makes an empty deque with room for `k` items.
- `insert_front(value)` adds `value` at the front and returns `true`. If the deque is full, it changes nothing and returns `false`.
- `insert_last(value)` adds `value` at the rear and returns `true`. If the deque is full, it changes nothing and returns `false`.
- `delete_front()` removes the front item and returns `true`. If the deque is empty, it returns `false`.
- `delete_last()` removes the rear item and returns `true`. If the deque is empty, it returns `false`.
- `get_front()` returns the front item, or `-1` if the deque is empty.
- `get_rear()` returns the rear item, or `-1` if the deque is empty.
- `is_empty()` returns `true` if the deque holds no items, and `false` otherwise.
- `is_full()` returns `true` if the deque holds `k` items, and `false` otherwise.

The picture shows the calls of the first example, with the capacity or the added value under each call that takes one.

<figure data-figure="question"></figure>

Values may repeat.

## Constraints

- `1 <= k <= 1000`
- `0 <= value <= 1000`
- At most `2000` calls are made to `insert_front`, `insert_last`, `delete_front`, `delete_last`, `get_front`, `get_rear`, `is_empty` and `is_full` in total.
