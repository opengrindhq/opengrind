## Pattern

Flood fill each island once, and turn its shape into a key that is the same wherever the island sits.

## Key insight

Sliding an island changes every position but no distance between its cells. Measure each cell from the island's first cell, the one a row by row scan meets first. Equal shapes then give equal lists of offsets, and a set counts the different lists.

## Questions that lead there

1. Show `question`. How many islands are there, and which of them match?
2. How would you find each island once, without counting any cell twice?
3. Two islands match, but they are in different places. What changes when an island slides, and what stays the same?
4. Pick one cell of an island to measure from. Which cell can you pick so that every copy picks the matching one?
5. Show `slide` at its start. Where will the second island's cells land on the small board? Step through it.
6. The last island is a copy of the first. How does the code know that without comparing pairs of islands?
7. Show `offsets`, then step through it. Before each step, ask for the cell's row and column from the first cell. What does a minus mean?
8. Why sort the offsets before looking them up?
9. Sorting puts a log factor in the time. Where does the rest of the time go?

## Traps

- **Comparing real positions.** Ask what happens to two copies of one shape in different places. Let them run `same-shape-twice`.
- **Comparing island sizes.** Ask whether two islands of four cells must match. Let them run `rotated-shapes`.
- **Counting islands instead of shapes.** Ask whether three separate islands must be three shapes. Let them run `single-shape-many-islands`.
- **Measuring from a corner of the grid.** That is the real position again. Ask which cell belongs to the island itself.

If they ask whether the sort is needed: here every copy is walked in the same order from the same cell, so even the unsorted lists match. Sorting makes the key safe whatever order the walk takes.

## Prerequisites

- Grid neighbours, bounds checks, and a stack or queue for a flood fill.
- Sets, and sorting pairs of numbers.
