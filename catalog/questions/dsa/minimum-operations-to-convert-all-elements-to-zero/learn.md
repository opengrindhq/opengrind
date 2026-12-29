## Pattern

A stack of values that are still open, rising from bottom to top. Each new number closes the larger ones, then joins an open copy of itself or opens a new one.

## Key insight

Two equal numbers can share an operation exactly when nothing smaller stands between them. So count how many times a value has to be opened.

## Questions that lead there

1. Show `question`. The blue part held a 3, a 1 and a 2. Which number changed, and why did the last 1 stay?
2. What does an operation do to a part of the row that already holds a 0?
3. In 3, 1, 2, 1, what goes wrong if you clear the 3 and the 2 first? Which value should go first?
4. Show `bar-by-bar`, then step through it. Why is one operation a flat bar? What do the new zeros do to the row?
5. How much gets read again when the row only climbs?
6. Show `share-or-split` with the row only. Which of the three 3s can go together? Show the two that share, then ask about the last one before you show it.
7. So what must you remember about the numbers already read? When can you forget one?
8. Show `left-to-right`, then step through it. Before each step, ask which bars end and whether the count goes up.
9. After the 3 and the 2 are closed, why does the second 1 cost nothing?
10. Why is one pass linear, when one number can close many?

## Traps

- **Counting the distinct values.** Ask whether two 1s with a 0 between them can go together. Let them run `split-by-zeros`.
- **Skipping a zero too early.** A 0 costs nothing, but it must close the open values first. Let them run `split-by-zeros`.
- **Counting an equal number again.** If the same value is on top, it shares that operation. Let them run `all-equal`.
- **Closing only one larger value.** A small number can end several bars at once. Let them run `mixed-values`.
- **Clearing the largest first.** The zeros it leaves split the smaller values. Let them work through `example-1` by hand.

## Prerequisites

- Arrays and a single pass over them.
- A stack: adding, removing and reading at one end.
