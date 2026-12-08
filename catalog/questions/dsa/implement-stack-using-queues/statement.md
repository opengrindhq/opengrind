Build a stack of integers that gives back the most recently pushed value first. You may hold the values only in a queue, which gives back the oldest value first.

Write a class `MyStack` with these methods:

- `push(x)` puts `x` on top of the stack.
- `pop()` removes the top value and returns it.
- `top()` returns the top value and leaves it in place.
- `empty()` returns true when the stack holds no values, and false otherwise.

You may use only queue operations: add to the back, read or remove the front, get the size, and check whether it is empty. A list or a deque is fine as long as you use it only through those operations.

Every call to `pop` or `top` is made while the stack holds at least one value.

## Constraints

- `1 <= x <= 9`
- At most `100` calls are made to `push`, `pop`, `top` and `empty` in total.
- Every call to `pop` or `top` is valid.
