## Pattern

Breadth-first search from many starts at once, one ring per minute.

## Key insight

Every rotten orange starts at minute 0, in the same queue. Cells leave the queue in minute order, so the first one to reach a fresh orange gives it its earliest minute. The last minute to leave is the answer.

## Questions that lead there

1. Show `question`. Which fresh oranges rot in the first minute, and which have to wait?
2. How would you find the answer by acting out the minutes? Show `sweep`, then step through it.
3. Why does the sweep collect the oranges first and rot them after?
4. In the second minute, which rotten oranges can still rot something new? What did the sweep look at for nothing?
5. Suppose the search starts from one rotten orange only. Show `one-start`, then step through it. Where do the minutes go wrong?
6. So which cells should be in the queue at minute 0?
7. When a cell comes off, what minute do its fresh neighbours get? Show `spread`, then step through it.
8. Look at the minutes in the queue at any step. Why can no later cell give an orange an earlier minute?
9. The queue is empty. How do you know whether an orange was never reached? Show `cut-off`, then step through it.

## Traps

- **Starting from one rotten orange.** Ask which end is closer to column 5. Let them run `both-ends-rot`.
- **Letting rot pass diagonally.** Rot only goes up, down, left and right. Let them run `diagonal-only`.
- **Forgetting the oranges that never rot.** Ask what is left when the queue empties. Let them run `cut-off-by-empty`.
- **Nothing fresh at the start.** Ask how many minutes have to pass. Let them run `already-clean`.

## Prerequisites

- Reading a grid as cells with four neighbours.
- A queue: cells join at the back and leave from the front.
