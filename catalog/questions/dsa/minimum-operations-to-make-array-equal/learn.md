## Pattern

Count what has to move, not the moves themselves. The total is fixed, so you know where every box ends before the first move. Adding up the fixed amounts then gives a closed form, a formula with no loop.

## Key insight

Every box ends on `n`. A box above `n` must lose everything above it, and one move takes one unit from one box. So the number of moves is the total excess above `n`.

## Questions that lead there

1. Show `question`. What can you do in one move, and what never changes?
2. How would you level the row with no cleverness at all? Show `one-unit`, then step through it.
3. How many boxes does each move look at? What does that cost for 10,000 boxes?
4. What do the first and the last box hold together? And the second and the second to last?
5. So what number must every box end on? Show `give-away` at its start.
6. Which boxes must lose units? Can one move lower two boxes at once?
7. So how many moves does each box above the line need? Step through `give-away`.
8. Why don't we count the short boxes too?
9. With eight boxes, the tall ones give away 1, 3, 5 and 7. Can you add those without a loop? Show `even-row`, one stage at a time.
10. What changes when `n` is odd? Show `odd-row`, one stage at a time.

## Traps

- **Squaring half of the row length.** Ask what happens to the square when the row length is odd. Let them run `seven-boxes`.
- **Counting the short boxes as well.** Ask how many moves it takes for one unit to leave a box and reach another. Let them run `example-2`.

## Prerequisites

- Integer arithmetic, including rounding down.
- The average of a list as its total shared out equally.
