## Pattern

One walk over a grid. Each cell is compared with its neighbours in fixed directions, and the walk stops at the first match.

## Key insight

Every shared side has a cell on its left or a cell above it. If each cell looks right and looks down, every shared side is checked exactly once, and no cell has to look back.

## Questions that lead there

1. Show `question`. Which cells share a side with the orange one? Why do the corner cells not matter?
2. How would you check the grid with no cleverness at all, standing on each cell in turn?
3. Two cells sit side by side, and each looks at the other. How many times is that side checked?
4. Which one of the two should do it? What about two cells where one is above the other?
5. So which ways does each cell have to look? Show `walk` at its start, ask what the white boxes are, then step through it.
6. What does a cell in the last column still have to do? And one in the bottom row?
7. What should happen at the first match? Show `first-match`, and ask what its white boxes mean.
8. If every row alternates, is the grid valid? Show `rows-only`, and ask before its last step which boxes are still white.

## Traps

- **Checking only inside each row.** Ask what one row tells you about the row below. Let them run `stacked-rows-trap`.
- **Stopping both loops one short.** It stays inside the grid, but the last column never looks down and the bottom row never looks right. A grid of one row is then never checked at all. Let them run `example-3`.
- **Assuming the top-left cell is 0.** Ask whether a chessboard may start with either colour. Let them run `example-1`.
- **Reading off the grid.** Ask what is to the right of the only cell, and what is below it. Let them run `single-cell`.
- **Comparing cells that meet at a corner.** Ask whether those two share a side. In a valid grid they always have the same colour. Let them run `two-by-two`.

## Prerequisites

- Two nested loops over a grid, with row and column numbers.
- Testing that a position is inside the grid before reading it.
