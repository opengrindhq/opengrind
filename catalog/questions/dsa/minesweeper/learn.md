## Pattern

A reveal that spreads from one spot through connected cells on a grid. The same shape shows up in flood fill, region marking and island counting.

## Key insight

Only blanks spread the reveal. A cell with a digit stops it, and a mine never opens. Once you see that, the spread is a plain walk over the grid that visits each cell once.

## Questions that lead there

- Which cells does a clicked blank expose, and which cells does a digit expose?
- After a blank opens, do the cells it exposed open too? When do they stop?
- What stops you from looking at the same cell twice, and what does a cell do when you reach it again?

## Traps

- Counting only the cells that share an edge: `diagonal-only-mine`.
- Clicking a mine and leaving it as M instead of marking it X: `one-mine-cell`.

## Prerequisites

- Grids and neighbour offsets
- Breadth-first search with a queue
- Recursion and its depth limit
