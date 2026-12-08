## Pattern

Trace each ball on its own, one row at a time, stopping as soon as it gets stuck.

## Key insight

A ball's next move depends only on the cell it is in. A move is safe only when the mirror in the cell it enters points the same way as the mirror it just used. Otherwise that mirror sends the ball straight back and it is stuck.

## Questions that lead there

1. Pick one ball. What decides where it goes after its first mirror?
2. What do you need to know about the ball as it moves from one row to the next?
3. List every way a ball can stop early. Which of them need a look at a cell you haven't reached yet?
4. What does the mirror beside a landing cell do to a ball that arrives from the other side?
5. How many rows can one ball pass through at most?

## Traps

- **Missing the V.** Ask: "What does the mirror beside the landing cell do to the ball?" Let them run `v-pair`.
- **Stopping one row early.** Ask: "Does a ball that lands in the bottom row still have a mirror to check?" Let them run `v-at-bottom-row`.
- **Off the left edge.** Ask: "What is column -1 in your code?" Let them run `left-wall-wrap`.

## Prerequisites

- Two-dimensional arrays and index bounds.
- Breaking out of a loop as soon as the answer is known.
