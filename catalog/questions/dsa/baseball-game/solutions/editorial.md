## Keep the record as a stack

The record only ever changes at its end. A new score goes on the end, a `C` takes the score off the end, and `D` and `+` read the last one or two scores. That is exactly how a stack works, so keep the record in one.

For each operation:

- A number: push it.
- `C`: pop the top score.
- `D`: push double the top score.
- `+`: push the sum of the top two scores.

When every operation is done, add up what is left on the stack.

Walk through `["10", "-4", "C", "D", "+"]`:

| Operation | Action | Stack after |
|---|---|---|
| `10` | push 10 | `[10]` |
| `-4` | push -4 | `[10, -4]` |
| `C` | pop -4 | `[10]` |
| `D` | push 2 × 10 = 20 | `[10, 20]` |
| `+` | push 10 + 20 = 30 | `[10, 20, 30]` |

The total is 10 + 20 + 30 = 60.

Each operation touches only the top of the stack, so the work is O(1) per operation and O(n) overall. The stack can hold at most one score per operation: O(n) space.
