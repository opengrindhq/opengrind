Picture an endless row of plate stacks, numbered from `0` on the left. Every stack holds at most `capacity` plates. Build a class `DinnerPlates` with these calls.

- `DinnerPlates(capacity)` starts with no stacks at all. Every stack it creates has the same limit, `capacity`.
- `push(val)` puts a plate with value `val` on the leftmost stack that still has room. When every existing stack is full, a new stack is added at the right end of the row and the plate goes on it.
- `pop()` removes the top plate of the rightmost stack that holds any plates, and returns its value. If every stack is empty, it returns `-1`.
- `pop_at_stack(index)` removes the top plate of the stack numbered `index` and returns its value. If that stack holds no plates, or does not exist yet, it returns `-1` and changes nothing.

A stack that becomes empty is not removed. It stays in its place in the row, so an empty stack can sit between full ones, or at the far right.

## Constraints

- `1 <= capacity <= 2 * 10^4`
- `1 <= val <= 2 * 10^4`
- `0 <= index <= 10^5`
- At most `2 * 10^5` calls are made to `push`, `pop` and `pop_at_stack` in total.
