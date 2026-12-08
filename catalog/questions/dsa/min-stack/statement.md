Build a stack class that supports four calls. `push(val)` puts a value on top. `pop()` removes the top value. `top()` returns the top value. `get_min()` returns the smallest value in the stack right now.

Each call must take O(1) time, no matter how many values the stack holds.

## Constraints

- `-2^31 <= val <= 2^31 - 1`
- At most `3 * 10^4` calls are made in total.
- `pop()`, `top()` and `get_min()` are only called when the stack is not empty.
