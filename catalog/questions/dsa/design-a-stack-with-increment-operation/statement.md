Design a stack whose items can be raised in bulk from the bottom.

Implement the class `CustomStack`:

- `CustomStack(max_size)` creates an empty stack that holds at most `max_size` items.
- `push(x)` puts `x` on top of the stack. If the stack already holds `max_size` items, nothing happens.
- `pop()` removes the top item and returns it. If the stack is empty, it returns `-1`.
- `increment(k, val)` adds `val` to each of the bottom `k` items. If the stack holds fewer than `k` items, it adds `val` to every item.

The bottom item is the first one pushed that is still in the stack.

## Constraints

- `1 <= max_size <= 1000`
- `1 <= x <= 1000` and `1 <= k <= 1000`
- `0 <= val <= 100`
- Each method is called at most 1000 times.
