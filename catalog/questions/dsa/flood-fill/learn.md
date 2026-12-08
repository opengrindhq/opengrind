## Pattern

Grow a region outward from one cell, visiting each neighbour once.

## Key insight

Every cell that changes is reached from a cell that already changed. So if you keep a list of cells still to visit, and check each one's four neighbours, you reach the whole region exactly once.

## Questions that lead there

1. Which cells can the starting cell reach by one step? And by two steps?
2. How do you stop from visiting the same cell twice?
3. Where do you keep the cells you still have to look at?
4. Which four directions should a neighbour check cover?
5. What happens when the starting cell already has the new colour?

## Traps

- **Only some directions.** Looking only right and down misses the cells above and to the left. Let them run `start-in-middle`.
- **Diagonal steps.** Cells that touch only at a corner are not part of the region. A walk that also steps diagonally recolours too much. Let them run `diagonal-only`.

## Prerequisites

- Two-dimensional arrays and their bounds.
- Walking a graph with a list of cells still to visit.
