Build a queue of integers. Values leave in first-in, first-out order: the value that has waited longest leaves first. No value may be in the queue twice at the same time.

The class `OrderedQueue` starts empty and has three methods:

- `enqueue(value)`: add `value` at the back and return true. If `value` is already in the queue, change nothing and return false.
- `dequeue()`: remove the value at the front and return it. If the queue is empty, return -1.
- `contains(value)`: return true if `value` is in the queue now, otherwise false.

A value that has left the queue may be added again. It then joins at the back.

Each method must take constant time on average, so no method may search the whole queue.

The picture shows the calls of the third example.

<figure data-figure="question"></figure>

## Constraints

- A test makes at most 100,000 calls, counting the constructor.
- `0 <= value <= 10^9` for every call that takes a value.
