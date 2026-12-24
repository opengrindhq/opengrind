## Pattern

Simulation: follow the walk one step at a time, with a clear rule for when to turn and what to keep.

## Key insight

Each leg ends just past the cells already walked, so the lengths go 1, 1, 2, 2, 3, 3. The grid's edges never steer the walk. They only decide which cells are kept.

## Questions that lead there

1. Show `question`. Where does the walk go after its first step, and why is the next cell not in the grid?
2. Does the edge of the grid change where the walk goes? What does it change?
3. In what order do the directions come, and when do they repeat?
4. Show `legs`, still at its start. How far east must the first leg go to get past the start?
5. Step through `legs`. Before each leg, how many columns or rows do the tinted cells span? How long is the leg?
6. Why do two legs in a row have the same length?
7. Now show `walk`, then step through it. What happens to a step that lands outside the grid? Does it count towards its leg?
8. Can the walk step on the same cell twice? So how do you know when every cell has been reached?
9. In the worst case, how many steps does the walk take for a single row of 100 cells?

## Traps

- **Stopping at the edge.** Ask: "What happens to the walk after its first step outside?" Let them run `one-row-exit-trap`.
- **A longer leg at every turn.** Ask: "How long is the second leg, when the first is one step?" Let them run `legs-trap`.
- **Leaving out the start.** Ask: "Is the cell you start on part of the grid?" Let them run `single-cell`.

## Prerequisites

- Row and column numbers of a grid, with rows counted downward.
- A loop inside a loop, and counting steps.
