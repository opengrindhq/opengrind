## Evaluate the innermost groups, then repeat

A group whose arguments are only `t`, `f` and commas has no group inside it. Evaluate every such group, replace it with `t` or `f`, and repeat. Each pass peels off one level of nesting, so the string shrinks until one letter is left.

Each pass scans the whole string. With deep nesting there can be as many passes as there are levels, so the time is O(n²) in the worst case. The space is O(n) for the string.

## Track open groups on a stack

Read the expression once, from left to right:

- An operator (`&`, `|` or `!`) opens a group. Remember its operator, and start an empty list of values for it.
- A `t` or `f` is a finished value. Add it to the list of the group that is open now.
- A `)` closes the most recent open group. Combine its values with its operator, then add the result to the group around it. If no group is left open, the result is the answer.
- A `(` or a `,` changes nothing.

The most recent open group is always the first one to close, so a stack is enough to keep them in order.

Walk the first example, `|(&(t,f),t)`:

| Read | Action | Open groups (operator: values) |
|---|---|---|
| `\|` | open an OR group | OR: [] |
| `&` | open an AND group | OR: [], AND: [] |
| `t`, `f` | add to the AND group | AND: [t, f] |
| `)` | close AND: all of [t, f] is false; add it to OR | OR: [false] |
| `,` | nothing | OR: [false] |
| `t` | add to OR | OR: [false, t] |
| `)` | close OR: any of [false, t] is true; no group is left | answer: true |

Each character is handled once, so O(n) time. The stack holds at most one entry per open group, so O(n) space in the worst case.
