Build a stack that can also tell you its smallest value.

Write a class `MinStack`:

- `MinStack()` starts empty.
- `push(val)` puts the integer `val` on top and returns nothing. Values can be negative and can repeat.
- `pop()` removes the top value and returns nothing.
- `top()` returns the top value without removing it.
- `get_min()` returns the smallest value on the stack right now, without removing it.

Each call must take O(1) time, however many values the stack holds.

A test's first call makes the `MinStack`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `-2^31 <= val <= 2^31 - 1`
- At most `3 * 10^4` calls are made in total.
- `pop()`, `top()` and `get_min()` are only called when the stack is not empty.
