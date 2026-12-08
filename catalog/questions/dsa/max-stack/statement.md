Design a stack of integers that can also report and remove its largest value. Implement the class `MaxStack`.

- `MaxStack()` creates an empty stack.
- `push(x)` puts `x` on the top of the stack.
- `pop()` removes the value on the top and returns it.
- `top()` returns the value on the top without removing it.
- `peekMax()` returns the largest value in the stack without removing it.
- `popMax()` removes the largest value and returns it. If several entries share that largest value, remove the one nearest the top.

Every `top` call must take constant time. Every other call must take at most `O(log n)` time, where `n` is the number of values in the stack.

## Constraints

- `-10^7 <= x <= 10^7`.
- At most `10^5` calls in total are made to `push`, `pop`, `top`, `peekMax` and `popMax`.
- `pop`, `top`, `peekMax` and `popMax` are only called when the stack holds at least one value.
