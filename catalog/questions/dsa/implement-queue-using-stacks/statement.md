Build a queue out of stacks. A queue is first in, first out: values leave in the order they arrived.

Store the values only in stacks. On a stack you may push onto the top, read or remove the top, ask how many values it holds, and ask whether it is empty. If your language has no stack, use a list or a deque with only those operations.

Implement the `MyQueue` class:

- `MyQueue()` creates an empty queue.
- `push(x)` adds `x` to the back of the queue.
- `pop()` removes the value at the front of the queue and returns it.
- `peek()` returns the value at the front without removing it.
- `empty()` returns `true` if the queue holds no values, and `false` otherwise.

The picture shows the calls of the first example, with the value each `push` adds.

<figure data-figure="question"></figure>

The same value may be pushed more than once. `pop` and `peek` are called only when the queue holds at least one value.

## Constraints

- `1 <= x <= 9`
- At most `100` calls are made to `push`, `pop`, `peek` and `empty` in total.
