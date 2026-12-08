Build a first-in, first-out queue. Values leave in the order they arrived. The queue may store its values only with the standard operations of a stack: push onto the top, read or remove the top, check how many values are held, and check whether it is empty. A list or deque counts as a stack, as long as only those operations are used.

Implement the `MyQueue` class:

- `MyQueue()` creates an empty queue.
- `push(x)` adds `x` to the back of the queue.
- `pop()` removes the value at the front of the queue and returns it.
- `peek()` returns the value at the front of the queue without removing it.
- `empty()` returns `true` if the queue holds no values, and `false` otherwise.

Every call to `pop` and `peek` is made while the queue holds at least one value.

## Constraints

- `1 <= x <= 9`
- At most `100` calls are made to `push`, `pop`, `peek` and `empty` in total.
