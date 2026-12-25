## Pattern

Simulation: play out the rule for one ball, one row at a time, and stop as soon as it gets stuck.

## Key insight

A ball gets through a row only when the column it is sent to is inside the box and the mirror there points the same way as the one it landed on. A mirror that points the other way makes a V and sends the ball straight back.

## Questions that lead there

1. Show `question`. Drop a ball in column 1. Which way does the first mirror send it, and into which column?
2. It is now beside the mirror in that column. Does that mirror let it through or send it back? How can you tell from the two numbers?
3. Now drop a ball in column 0. What stops it?
4. And the ball in column 2? What do its two mirrors look like together?
5. So what are all the ways one row can stop a ball? Say them as one check.
6. If the ball gets through, which row and column is it in next? Show `each-ball`, then step through it.
7. Balls 2 and 3 stop in the same place. Does either one need to know about the other?
8. What if the code checks only the walls? Show `walls-only`, then step through it.
9. How many rows can one ball pass through at most? So what does the whole box cost?

## Traps

- **Missing the V.** Ask: "What does the mirror beside the ball do to it?" Let them run `v-pair`.
- **Stopping one row early.** Ask: "Does a ball that lands in the bottom row still have a mirror to get past?" Let them run `v-at-bottom-row`.
- **Off the left edge.** Ask: "Which cell does your code read for column -1?" Python reads the last cell of the row. Let them run `left-wall-wrap`.
- **Keeping the last column of a stuck ball.** Ask: "What should the answer be for a ball that never leaves?" Let them run `one-cell`.

## Prerequisites

- Two-dimensional arrays and index bounds.
- Leaving a loop as soon as the answer is known.
