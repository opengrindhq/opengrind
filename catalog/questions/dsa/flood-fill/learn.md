## Pattern

Grow a region outward from one cell, looking round each cell it gains exactly once.

## Key insight

A cell can only join the region by sharing a side with a cell already in it. So keep the cells whose neighbours are still unchecked, and check each one's four sides. Recolouring a cell as it goes on the list also marks it, so it can't go on twice.

## Questions that lead there

1. Show `question`. Which 1s change, and which two stay? Why?
2. With no cleverness at all, how could you find the region by scanning the grid? Show `sweep`, then step through it.
3. Why do the later scans add only one cell each? How much of the grid does each still look at?
4. When a cell joins the region, which cells could join because of it?
5. How do you remember the cells you haven't looked round yet? Show `walk`, then step through it.
6. How do you stop a cell from going on the stack twice?
7. When the stack is empty, why can't a cell of the region be left out?
8. What happens when the starting cell already has the new colour?

## Traps

- **Only some directions.** Looking only right and down misses the cells above and to the left. Let them run `start-in-middle`.
- **Diagonal steps.** Cells that touch only at a corner are not joined. Let them run `diagonal-only`.
- **Start already has the new colour.** Recolouring then marks nothing, so the walk never ends. Let them run `example-3`.
- **Recolouring when a cell comes off the stack.** Two neighbours can both add it first. Ask what a cell waiting on the stack looks like to its other neighbours.

## Prerequisites

- Two-dimensional arrays and their bounds.
- A stack: the last item put on is the first taken off.
