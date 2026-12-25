Design a stack that can also add a number to its bottom items in one call.

Write the class `CustomStack`:

- `CustomStack(max_size)` makes an empty stack that can hold at most `max_size` items.
- `push(x)` puts `x` on top. If the stack is full, nothing happens.
- `pop()` removes the top item and returns it. If the stack is empty, it returns `-1`.
- `increment(k, val)` adds `val` to each of the bottom `k` items. If there are fewer than `k` items, it adds `val` to all of them.

The bottom item is the one that has been in the stack the longest.

<figure data-figure="question"></figure>

## Constraints

- `1 <= max_size <= 1000`
- `1 <= x <= 1000`
- `1 <= k <= 1000`
- `0 <= val <= 100`
- `push`, `pop` and `increment` are each called at most 1000 times.
