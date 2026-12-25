## Pattern

Undo moves from the target, because each point has only one possible last move. Then take a whole run of equal undos in one jump, with a remainder.

## Key insight

The larger coordinate is the one the last move changed. While both coordinates are above their starts, the smaller one can only shrink after the larger drops below it. So the larger must lose every copy that fits, which is one remainder. Once one coordinate is at its start, the other's gap must be a whole number of steps.

## Questions that lead there

1. Show `question`. From (2, 3), what are the two points one move can give?
2. How many orders of moves are there after 30 moves? Could you try them all?
3. Look at the target, (5, 8). Which of the two moves came last? How can you be sure?
4. What was the point just before it? Show `one-at-a-time`, then step through it.
5. When can you stop and say no?
6. How many undos does that take from (1, 1) to a billion and 1?
7. In `one-at-a-time`, 3 was cut off y twice in a row. What single operation does both?
8. Both rows are still above their starts. Why can't the jump skip the start? Show `in-one-jump`, then step through it.
9. Now y is at its start. Why must the jumps stop, and what must be true of the gap on x?
10. What if the steps don't fill the gap? Show `gap-too-uneven`, then step through it.

## Traps

- **Trusting a matching coordinate.** Ask: "Does the other one land exactly on its start?" Let them run `gap-not-multiple`.
- **Jumping once too often.** Taking the remainder when the other coordinate is already at its start jumps past the answer. Let them run `stop-before-wrapping`.
- **Undoing one move at a time.** Ask: "How many undos is that when the smaller coordinate is 2?" Let them run `long-way-down`.

## Prerequisites

- Division and remainder: why repeated subtraction of the same number ends at the remainder.
- A loop with a clear stopping condition.
