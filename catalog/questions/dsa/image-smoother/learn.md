## Pattern

Compute a local average over a small window around each cell of a grid, with the window cut short at the edges.

## Key insight

Each output depends only on the input near it, so the results can all be written to a separate grid. The divisor is not always nine: it is the number of cells that really exist around each pixel.

## Questions that lead there

1. Which cells touch a pixel in the middle, and which touch one in a corner?
2. If you write a result into the grid you are reading from, what can go wrong?
3. What should the divisor be for an edge pixel?
4. How many cells do you have to look at for each output?

## Traps

- **Rounding up.** Ask: "What is the average of the grid of 1s and 2s?" Let them run `rounding-down`.
- **Leaving the edges alone.** Ask: "Does a corner pixel have neighbours?" Let them run `skips-border`.

## Prerequisites

- Two nested loops over a grid.
- Bounds checks for a row and a column index.
