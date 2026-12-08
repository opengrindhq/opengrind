Build a queue of integers. Values leave in first-in, first-out order, so the value added first is removed first.

No value may be in the queue twice at the same time. The class `OrderedQueue` has three methods:

- `enqueue(value)`: add `value` at the back. Return true if it was added. If `value` is already in the queue, leave the queue as it is and return false.
- `dequeue()`: remove the value at the front and return it. If the queue is empty, return -1.
- `contains(value)`: return true if `value` is in the queue, otherwise false.

Each method must take constant time on average, so `contains` must not scan the queue.

## Constraints

- The test calls at most 100,000 methods in total, counting the constructor.
- `0 <= value <= 10^9` for every call that takes a value.
