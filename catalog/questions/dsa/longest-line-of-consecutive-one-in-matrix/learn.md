## Pattern

Count runs ending at each cell, one table per direction, and build each count from a neighbour that is already done.

## Key insight

A run through a cell is one longer than the run through the neighbour just before it in the same direction. Each cell is handled once, so no line is counted twice and no walk is repeated.

## Questions that lead there

1. From one cell, how far does a walk to the right go, and then how far does a walk from the next cell go?
2. Which steps of the second walk are the same as the first?
3. If you know the run that ends at the cell to the left, what is the run that ends at this cell?
4. Which four directions does a line have, and which neighbour comes just before a cell in each?
5. In what order must the cells be filled so each neighbour is ready before you need it?

## Traps

- **Only across and down.** Ask: "Can a line run down and to the right?" Let them run `diagonal-run`.
- **Forgetting the anti-diagonal.** Ask: "Which way does a line go from the top right corner?" Let them run `anti-diagonal-4`.

## Prerequisites

- Two-dimensional grids and nested loops over rows and columns.
- Dynamic programming on a grid, where each value is built from values already computed.
