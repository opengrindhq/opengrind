## Keep removing matched pairs

Any adjacent pair `()`, `[]` or `{}` can be deleted without changing whether the rest is valid. So keep deleting them until none is left. If the string is empty at the end, it was valid.

Each pass over the string can remove many pairs, but a deeply nested string needs many passes. In the worst case that is O(n²) time. The space is O(n) for the copies.

## One pass with a pile of open brackets

Walk the string once and keep a pile of the open brackets. An opening bracket goes on the pile. A closing bracket must match the top of the pile, and then that top is removed. If the pile is empty, or the top is the wrong kind, the answer is false. At the end the pile must be empty, otherwise some brackets were never closed.

On the first example, `s = "{[()]}"`:

| Character | Action | Pile after |
|---|---|---|
| `{` | push | `{` |
| `[` | push | `{ [` |
| `(` | push | `{ [ (` |
| `)` | top is `(`, matches; pop | `{ [` |
| `]` | top is `[`, matches; pop | `{` |
| `}` | top is `{`, matches; pop | empty |

The pile is empty at the end, so the answer is true. Each character is pushed at most once and popped at most once: O(n) time and O(n) space in the worst case, when every bracket is open.
