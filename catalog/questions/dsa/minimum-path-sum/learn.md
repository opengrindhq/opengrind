## Pattern

A grid where each cell's best total depends only on cells before it. Fill the grid in order, cell by cell.

## Key insight

A cell can only be reached from the cell above or the cell to its left. Once both of those totals are known, the cell's own best total follows directly, so each cell is decided exactly once.

## Questions that lead there

1. What are the two cells you could have come from to reach the bottom-right cell?
2. For any cell, which two cells lead into it?
3. If you knew the cheapest total for those two cells, what would the cheapest total for this cell be?
4. In what order should you visit the cells so that those totals are ready in time?
5. Do you need to keep the whole grid of totals, or only part of it?

## Traps

- **Always taking the cheaper next step.** Ask whether a cheap cell can lead to expensive ones. Let them run `greedy-trap`.
- **Following a fixed route.** Ask whether the best route must go along the top row. Let them run `fixed-route-trap`.
- **Off the edges.** Ask what happens in the first row and the first column. Let them run `one-row`.

## Prerequisites

- Two-dimensional arrays and their indices.
- The idea of building an answer from smaller answers.
