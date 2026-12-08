## Pattern

A grid where each cell's best total depends only on the cells just above it. Keep the best totals for one row, then build the next row from them.

## Key insight

The cheapest path that ends at a cell is the cell's value plus the cheapest path into any one of the three cells above it. That fact is all a row needs from the rows before it. So one row of best totals is enough, and the work is one pass per row.

## Questions that lead there

1. From one top cell, how many paths can you follow down 100 rows?
2. If you did not know which path is best, what could you still know about each cell?
3. A cell in the bottom row: which cells in the row above can it be reached from?
4. Once you know the cheapest total for each cell in one row, do you need the rows above it?
5. What happens at the left and right edges of the grid?
6. Is the cheapest cell in a row always on the cheapest path?

## Traps

- **Stepping to the cheapest cell in reach.** Ask: "The cheapest cell below you leads to expensive cells. What do the next rows cost?" Let them run `greedy-trap`.
- **Forgetting the diagonal steps.** Ask: "From a cell, which cells below can the path reach?" Let them run `diagonal-trap`.
- **Reading past the edge of the grid.** Ask: "A cell in the left column has no cell up and to the left. What does your code read there?" Let them run `edge-wrap-trap`.
- **Taking the smallest value of the first row.** Ask: "Where does the path end?" Let them run `rising-rows`.

## Prerequisites

- Two-dimensional lists and indexing them safely at the edges.
- Recursion, and why repeating the same work is wasteful.
- Keeping one row of values while building the next.
