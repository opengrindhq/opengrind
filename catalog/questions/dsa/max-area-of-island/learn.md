## Pattern

Treat each island as a region: visit everything joined to a start cell, and count what you visit.

## Key insight

Each land cell belongs to exactly one island. Starting from any unseen land cell and visiting every land cell it can reach gives that island's whole area. Mark each cell as seen when you first find it, and every cell is counted once.

## Questions that lead there

1. From one land cell, which cells can you reach by stepping up, down, left or right?
2. What stops the walk from going round a ring forever or counting a cell twice?
3. When should a cell be marked: when it is added, or when it is taken off the stack?
4. How do you make sure every island is measured, not only the first?
5. How do the grid's edges change the neighbour check?

## Traps

- **Joining diagonal cells.** Ask: "Do two land cells that touch only at a corner share an island?" Let them run `diagonal-touch`.
- **Keeping the first island.** Ask: "Is the first island the scan meets always the biggest?" Let them run `first-found-trap`.

## Prerequisites

- Two-dimensional grids and their bounds.
- Walking a graph with a stack or a queue.
