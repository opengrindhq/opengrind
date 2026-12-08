## Pattern

Count one thing per cell, and let neighbouring cells cancel the parts that do not show on the outline.

## Key insight

A side between two land cells is not on the outline, so it counts for neither cell. So each land cell only needs its own four neighbours. Each neighbour that is water, or lies off the grid, adds one side. Adding these up gives the outline length without walking around it.

## Questions that lead there

1. For a single land cell, how many sides can face the outline?
2. When two land cells touch, what happens to the side between them?
3. Does a side on the edge of the grid count? Why?
4. Can you get each cell's contribution by looking only at its four neighbours?
5. Why is there no need to trace the whole outline?

## Traps

- **Counting every side.** Ask: "What happens to a side that two land cells share?" Let them run `touch-trap`.
- **Ignoring the grid's edge.** Ask: "Is the edge of the grid part of the outline?" Let them run `edge-trap`.

## Prerequisites

- Two-dimensional arrays and their neighbours.
- Checking that an index is inside the grid before reading it.
