## Pattern

One pass that keeps a stack you never pop: every positive integer so far, plus a count of the `-1`s in a row.

## Key insight

A positive integer starts the count again, but it never removes an older positive. So the list only grows, and each `-1` is one lookup counted from its newest end.

## Questions that lead there

1. Show `question`. Why do two `-1`s next to each other get different answers?
2. The second `-1` is answered with `-1`. What was missing?
3. With nothing remembered, how would you answer one `-1` by looking left? Show `walk-back`, then step through it.
4. In the last three steps, which values does each walk pass again?
5. Which two facts was every walk looking for?
6. When a positive integer arrives, what happens to the count of `-1`s?
7. What happens to the older positives? Could a later `-1` still need one?
8. If the newest positive is at the end of the list, which index does the `k`-th `-1` read?
9. How do you know that the list is too short? Show `one-pass`, then step through it. Before each step, say the count and the answer.
10. What goes wrong if the count is never set back? Show `never-reset`, then step through it.
11. How much work does each value cost now?

## Traps

- **Never starting the count again.** Ask what the count should be right after a positive integer. Let them run `dash-run-broken`.
- **Clearing the list with the count.** Ask whether an older positive can still be an answer after a new one arrives. Let them run `mixed-short`.
- **Removing a positive once it is read.** Ask whether the same positive can answer two different `-1`s. Let them run `short-after-reset`.
- **Counting from the oldest end.** Ask which end of the list holds the latest value. Let them run `rising-then-dashes`.
- **No check for a short list.** In Python a negative index reads from the other end and gives a wrong value with no error. Let them run `max-value-then-dashes`.

## Prerequisites

- Adding to the end of a list and reading it by index.
- Keeping a counter that goes back to 0 when something happens.
