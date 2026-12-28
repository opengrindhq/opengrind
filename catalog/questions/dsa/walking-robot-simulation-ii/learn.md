## Pattern

Simulating a walk that repeats: number the places in walking order, keep one step count, and drop the full laps with a remainder.

## Key insight

The robot never leaves the border, and it always goes round it in the same order. So its place is one number: the steps it has taken since it last completed a lap.

## Questions that lead there

1. Show `question`. After the first three steps, where is the robot, and which way does it face?
2. How would you write the walk with no cleverness at all? Show `cell-by-cell`, then step through it.
3. When exactly does the robot turn: when it reaches the corner, or later? Show `early-turn`, then step through it.
4. One call can ask for 100,000 steps, and there can be 10,000 calls. How many moves is that?
5. Which cells did the robot never enter? Can it ever get there?
6. If you number the cells in the order the robot walks them, what does the number tell you? Show `one-loop` up to the bottom side, and ask for the next side before you show it.
7. Which way does the robot face on a corner? And on the start cell, after a full lap?
8. The robot is on cell 5 and takes 12 more steps. Do you need to walk them? Show `drop-laps`, then step through it, asking for the remainder before each step.
9. Now you have only the count. How do you get the cell and the direction back? Show `read-cell`, then step through it.
10. The count is 0. Which two different moments could that be?

## Traps

- **Turning on arrival.** The robot turns when a step is blocked, not when it reaches the corner. Let them run `corner-trap`.
- **Facing East after a full lap.** The robot comes back to the start cell from above, so it faces South. Let them run `example-2`.
- **Always facing South on the start cell.** Before any step, it faces East. Let them run `example-4`.
- **Counting the corners twice.** Width plus height, doubled, is four too many. Let them run `one-lap-plus-one`.
- **Walking every step.** It is correct, but it runs out of time. Let them run `long-steps`.

## Prerequisites

- The remainder operation, `%`.
- A class that keeps its state between calls.
- Coordinates on a grid where y goes up.
