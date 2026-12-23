Write a class `MaxStack`: a stack of integers that can also report and remove its largest value.

- `MaxStack()` makes an empty stack.
- `push(x)` puts `x` on top of the stack and returns nothing.
- `pop()` removes the value on top and returns it.
- `top()` returns the value on top and leaves it there.
- `peek_max()` returns the largest value in the stack and leaves it there.
- `pop_max()` removes the largest value and returns it. If the largest value is in the stack more than once, it removes the copy nearest the top.

Values can be negative and can repeat.

Let `n` be the number of values pushed so far. Averaged over all the calls, `top` must take O(1) time, and every other call at most O(log n).

A test's first call makes the `MaxStack`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `-10^7 <= x <= 10^7`
- At most `10^5` calls in total to `push`, `pop`, `top`, `peek_max` and `pop_max`.
- `pop`, `top`, `peek_max` and `pop_max` are only called when the stack holds at least one value.
