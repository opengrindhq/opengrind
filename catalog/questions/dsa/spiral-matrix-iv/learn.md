## Pattern

Simulating a spiral one ring of the grid at a time.

## Key insight

The outside of the grid is a ring of its own: top row, right side, bottom row, left side. Once it is written, the cells inside form the same problem one ring smaller, so the four edges move inward together.

## Questions that lead there

1. Write the first few cells of a spiral on a 3 by 3 grid. Where does the path turn, and why there?
2. Once the outer ring is written, what does the middle of the grid look like?
3. How many laps does a 3 by 3 grid need? How about a 2 by 6?
4. What do you do with a row or column that is only one cell thick?
5. What should a cell hold when the list ends before it?

## Traps

- **Turning only at the grid's edge.** Ask: "On a 3 by 3 grid, what is the next cell after the walk goes up the left side?" Let them run `square-ramp`.
- **Leaving unused cells at zero.** Ask what the problem says an unused cell holds. Let them run `short-list`.

## Prerequisites

- Two-dimensional arrays and their indexes.
- Walking a linked list once from the head.
