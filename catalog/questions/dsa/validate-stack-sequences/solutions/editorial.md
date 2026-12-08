## Walk the pushes with a real stack

Place the values one at a time on a stack. Whenever the top value is the one the popped list wants next, remove it and move on to the next wanted value. Keep doing this while the top matches. After the last push, the answer is true if every wanted value has been removed.

Why is removing early safe? The popped list needs the top value before anything underneath it. If the top is due now, leaving it on the stack only buries whatever sits below it, and nothing gains. So the removal is always right.

On the first example, `pushed = [7, 3, 9, 5]` and `popped = [3, 9, 7, 5]`:

| Step | Action | Stack after | Next wanted |
|---|---|---|---|
| place 7 | none due | [7] | 3 |
| place 3 | remove 3 | [7] | 9 |
| place 9 | remove 9 | [7] | 7 |
| (top is 7) | remove 7 | [] | 5 |
| place 5 | remove 5 | [] | done |

Every value is placed once and removed at most once, so the time is O(n), and the stack holds at most n values, O(n) space.
