Design a double-ended queue, or deque, that holds at most `k` integers. Items join and leave at either end. The front is the first item and the rear is the last one.

Build a class `MyCircularDeque` that takes the capacity `k` when it is made, and provides these methods:

- `insert_front(value)`: add `value` at the front. Return `true` if it was added, or `false` if the deque is full.
- `insert_last(value)`: add `value` at the rear. Return `true` if it was added, or `false` if the deque is full.
- `delete_front()`: remove the front item. Return `true` if an item was removed, or `false` if the deque is empty.
- `delete_last()`: remove the rear item. Return `true` if an item was removed, or `false` if the deque is empty.
- `get_front()`: return the front item, or `-1` if the deque is empty.
- `get_rear()`: return the rear item, or `-1` if the deque is empty.
- `is_empty()`: return `true` if the deque has no items.
- `is_full()`: return `true` if the deque holds `k` items.

## Constraints

- `1 <= k <= 1000`
- `0 <= value <= 1000`
- At most 2000 calls will be made to `insert_front`, `insert_last`, `delete_front`, `delete_last`, `get_front`, `get_rear`, `is_empty` and `is_full` together.
