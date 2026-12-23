Build a stack of integers out of queues. A stack is last in, first out: the value pushed most recently comes out first.

Store the values only in queues. On a queue you may add to the back, read or remove the front, ask how many values it holds, and ask whether it is empty. If your language has no queue, use a list or a deque with only those operations.

Implement the `MyStack` class:

- `MyStack()` creates an empty stack.
- `push(x)` puts `x` on top of the stack.
- `pop()` removes the top value and returns it.
- `top()` returns the top value without removing it.
- `empty()` returns `true` if the stack holds no values, and `false` otherwise.

The picture shows the calls of the first example, with the value each `push` adds and what the other calls return.

<figure data-figure="question"></figure>

The same value may be pushed more than once. `pop` and `top` are called only when the stack holds at least one value.

## Constraints

- `1 <= x <= 9`
- At most `100` calls are made to `push`, `pop`, `top` and `empty` in total.
